// CentralizedPlayerController.cs — POWER UNKNOWN
// Unified responsive locomotion controller respecting individual character movement profiles.
// Camera-relative navigation, diagonal normalization, slope handling, and step climbing.

using System;
using UnityEngine;
using CSVS.GodMode.Core;

namespace CSVS.GodMode.Characters
{
    [RequireComponent(typeof(CharacterController))]
    public class CentralizedPlayerController : MonoBehaviour
    {
        [Header("Character Identity")]
        [SerializeField] private PlayableCharacterID characterID;
        public PlayableCharacterID CharacterID => characterID;

        [Header("Locomotion Tuning")]
        [SerializeField] private CharacterMovementProfile movementProfile = new CharacterMovementProfile();

        [Header("State")]
        [SerializeField] private bool isGrounded = true;
        [SerializeField] private float currentSpeed = 0f;
        public float CurrentSpeed => currentSpeed;
        public bool IsGrounded => isGrounded;
        public Vector3 CurrentVelocity => _velocity;
        public float MaxSprintSpeed => movementProfile.SprintSpeed;
        public bool IsSprinting => GameInputManager.IsSprintHeld() && currentSpeed > movementProfile.RunSpeed * 0.9f;

        private CharacterController _cc;
        private Transform _cameraTransform;
        private Vector3 _velocity;
        private float _verticalVelocity = 0f;
        private const float Gravity = -19.62f;

        private void Awake()
        {
            _cc = GetComponent<CharacterController>();
            if (Camera.main != null)
                _cameraTransform = Camera.main.transform;
        }

        private void Start()
        {
            // Sync profile from definition if available
            if (CharacterSwitchManager.Instance != null)
            {
                var def = CharacterSwitchManager.Instance.GetDefinition(characterID);
                if (def != null)
                {
                    movementProfile = def.Movement;
                }
            }
        }

        private void Update()
        {
            // Only update when this character is the active character
            if (CharacterSwitchManager.Instance != null && 
                CharacterSwitchManager.Instance.ActiveCharacterID != characterID)
                return;

            if (_cameraTransform == null && Camera.main != null)
                _cameraTransform = Camera.main.transform;

            UpdateGroundStatus();
            ProcessLocomotion();
        }

        private void UpdateGroundStatus()
        {
            isGrounded = _cc.isGrounded;
            if (isGrounded && _verticalVelocity < 0f)
            {
                _verticalVelocity = -2f; // Slight downward snap to stick to slopes
            }
        }

        private void ProcessLocomotion()
        {
            Vector2 input = GameInputManager.MoveInput;
            bool isSprint = GameInputManager.IsSprintHeld();

            // Determine target speed based on input magnitude and sprint
            float targetSpeed = 0f;
            if (input.sqrMagnitude > 0.01f)
            {
                if (isSprint)
                    targetSpeed = movementProfile.SprintSpeed;
                else if (input.magnitude > 0.7f)
                    targetSpeed = movementProfile.RunSpeed;
                else
                    targetSpeed = movementProfile.WalkSpeed;
            }

            // Smooth acceleration / deceleration
            float accelRate = (targetSpeed > currentSpeed) ? movementProfile.Acceleration : movementProfile.Deceleration;
            currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, accelRate * Time.deltaTime);

            // Camera-relative direction calculation
            Vector3 moveDir = Vector3.zero;
            if (input.sqrMagnitude > 0.01f && _cameraTransform != null)
            {
                Vector3 camForward = _cameraTransform.forward;
                Vector3 camRight = _cameraTransform.right;
                camForward.y = 0f;
                camRight.y = 0f;
                camForward.Normalize();
                camRight.Normalize();

                moveDir = (camForward * input.y + camRight * input.x).normalized;

                // Smooth rotation towards movement direction
                Quaternion targetRot = Quaternion.LookRotation(moveDir);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, movementProfile.RotationSpeed * Time.deltaTime);
            }

            // Jump
            if (isGrounded && GameInputManager.WasJumpTriggered())
            {
                _verticalVelocity = Mathf.Sqrt(movementProfile.JumpForce * -2f * Gravity);
            }

            // Apply gravity
            _verticalVelocity += Gravity * Time.deltaTime;

            // Combined motion vector
            Vector3 finalMotion = (moveDir * currentSpeed) + (Vector3.up * _verticalVelocity);
            _velocity = finalMotion;
            _cc.Move(finalMotion * Time.deltaTime);
        }

        public void SetMovementProfile(CharacterMovementProfile profile)
        {
            movementProfile = profile;
        }
    }
}
