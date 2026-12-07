// CentralizedPlayerController.cs — POWER UNKNOWN
// Unified responsive locomotion controller respecting individual character movement profiles.
// Camera-relative navigation, diagonal normalization, slope handling, and step climbing.

using System;
using UnityEngine;
using CSVS.GodMode.Core;
using CSVS.GodMode.Physics3D;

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
        [SerializeField] private float coyoteTimeDuration = 0.15f;
        [SerializeField] private float jumpBufferDuration = 0.12f;
        [SerializeField] private float airControlFactor = 0.65f;

        [Header("State")]
        [SerializeField] private bool isGrounded = true;
        [SerializeField] private float currentSpeed = 0f;
        public float CurrentSpeed => currentSpeed;
        public bool IsGrounded => isGrounded;
        public Vector3 CurrentVelocity => _velocity;
        public float MaxSprintSpeed => movementProfile.SprintSpeed;
        public bool IsSprinting => GameInputManager.IsSprintHeld() && currentSpeed > movementProfile.RunSpeed * 0.9f;

        private CharacterController _cc;
        private GravityReceiver _gravityReceiver;
        private Transform _cameraTransform;
        private Vector3 _velocity;
        private Vector3 _currentMoveDir;
        private Vector3 _lastSafeGroundedPos;
        private bool _hasSafeGroundedPos = false;
        private bool _wasGrounded = true;
        private float _verticalVelocity = 0f;
        private float _coyoteTimer = 0f;
        private float _jumpBufferTimer = 0f;
        private const float Gravity = -19.62f;

        private void Awake()
        {
            _cc = GetComponent<CharacterController>();
            _gravityReceiver = GetComponent<GravityReceiver>();
            if (Camera.main != null)
                _cameraTransform = Camera.main.transform;
            _lastSafeGroundedPos = transform.position;
            _hasSafeGroundedPos = true;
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
            bool isActive = CharacterSwitchManager.Instance == null ||
                            CharacterSwitchManager.Instance.ActiveCharacterID == characterID;

            if (!isActive)
            {
                // Keep inactive characters grounded so they never float on spawn or after switching
                UpdateGroundStatus();
                if (!isGrounded)
                {
                    _verticalVelocity += Gravity * Time.deltaTime;
                    _cc.Move(Vector3.up * _verticalVelocity * Time.deltaTime);
                }
                else
                {
                    currentSpeed = 0f;
                    _velocity = Vector3.zero;
                }
                return;
            }

            if (_cameraTransform == null && Camera.main != null)
                _cameraTransform = Camera.main.transform;

            UpdateGroundStatus();
            ProcessLocomotion();
        }

        private void UpdateGroundStatus()
        {
            bool prevGrounded = _wasGrounded;
            isGrounded = _cc.isGrounded;
            _wasGrounded = isGrounded;
            if (isGrounded)
            {
                _coyoteTimer = coyoteTimeDuration;
                if (_verticalVelocity < 0f)
                    _verticalVelocity = -2f; // Slight downward snap to stick to slopes
                _lastSafeGroundedPos = transform.position;
                _hasSafeGroundedPos = true;

                if (_gravityReceiver != null)
                    _gravityReceiver.SetMovementState(prevGrounded ? GravityMovementState.Grounded : GravityMovementState.Landing);
            }
            else
            {
                _coyoteTimer = Mathf.Max(0f, _coyoteTimer - Time.deltaTime);
                if (_gravityReceiver != null)
                {
                    if (_gravityReceiver.IsInGravityVolume)
                        _gravityReceiver.SetMovementState(GravityMovementState.GravityAffected);
                    else
                        _gravityReceiver.SetMovementState(_verticalVelocity > 0.1f ? GravityMovementState.Jumping : GravityMovementState.Falling);
                }

                // Safe recovery if character ever falls below playable world bounds
                if (transform.position.y < -25f && _hasSafeGroundedPos)
                {
                    _cc.enabled = false;
                    transform.position = _lastSafeGroundedPos + Vector3.up * 0.25f;
                    _cc.enabled = true;
                    _verticalVelocity = 0f;
                }
            }
        }

        private void ProcessLocomotion()
        {
            Vector2 input = GameInputManager.MoveInput;
            bool isSprint = GameInputManager.IsSprintHeld();

            // Track jump buffering
            if (GameInputManager.WasJumpTriggered())
                _jumpBufferTimer = jumpBufferDuration;
            else
                _jumpBufferTimer = Mathf.Max(0f, _jumpBufferTimer - Time.deltaTime);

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

            // Smooth acceleration / deceleration (attenuated in air for natural air control)
            float accelRate = (targetSpeed > currentSpeed) ? movementProfile.Acceleration : movementProfile.Deceleration;
            if (!isGrounded) accelRate *= airControlFactor;
            currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, accelRate * Time.deltaTime);

            // Camera-relative direction calculation
            if (input.sqrMagnitude > 0.01f && _cameraTransform != null)
            {
                Vector3 camForward = _cameraTransform.forward;
                Vector3 camRight = _cameraTransform.right;
                camForward.y = 0f;
                camRight.y = 0f;
                camForward.Normalize();
                camRight.Normalize();

                Vector3 desiredDir = (camForward * input.y + camRight * input.x).normalized;
                float turnRate = isGrounded ? movementProfile.RotationSpeed : movementProfile.RotationSpeed * airControlFactor;
                _currentMoveDir = Vector3.Slerp(_currentMoveDir.sqrMagnitude > 0.001f ? _currentMoveDir : desiredDir, desiredDir, turnRate * Time.deltaTime).normalized;

                // Smooth rotation towards movement direction
                Quaternion targetRot = Quaternion.LookRotation(_currentMoveDir);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, turnRate * Time.deltaTime);
            }
            else if (currentSpeed < 0.05f)
            {
                _currentMoveDir = transform.forward;
            }

            // Jump (with Coyote Time & Jump Buffering)
            if (_jumpBufferTimer > 0f && _coyoteTimer > 0f)
            {
                _verticalVelocity = Mathf.Sqrt(movementProfile.JumpForce * -2f * Gravity);
                _coyoteTimer = 0f;
                _jumpBufferTimer = 0f;
                isGrounded = false;
            }

            // Apply gravity (respecting per-entity GravityReceiver profile without altering global Physics.gravity)
            float gravMult = _gravityReceiver != null ? _gravityReceiver.ActiveProfile.GravityMultiplier : 1.0f;
            float effGravity = Gravity * gravMult;
            if (gravMult <= 0.001f && _gravityReceiver != null && _gravityReceiver.ActiveProfile.Mode == GravityMode.Zero)
            {
                _verticalVelocity = Mathf.MoveTowards(_verticalVelocity, 0f, _gravityReceiver.ActiveProfile.LinearDamping * 5f * Time.deltaTime);
            }
            else
            {
                _verticalVelocity += effGravity * Time.deltaTime;
            }

            // Combined motion vector
            Vector3 finalMotion = (_currentMoveDir * currentSpeed) + (Vector3.up * _verticalVelocity);
            _velocity = finalMotion;
            _cc.Move(finalMotion * Time.deltaTime);
        }

        public void SetCharacterID(PlayableCharacterID id)
        {
            characterID = id;
        }

        public void ResetMotion()
        {
            currentSpeed = 0f;
            _velocity = Vector3.zero;
            _verticalVelocity = -2f;
            _coyoteTimer = 0f;
            _jumpBufferTimer = 0f;
        }

        public void SetMovementProfile(CharacterMovementProfile profile)
        {
            movementProfile = profile;
        }
    }
}
