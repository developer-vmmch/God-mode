// CharacterAnimationController.cs — POWER UNKNOWN V0.4.0 (Phase 03)
// CSVS IT Tech — Smooth Animator Parameter Integration, Hash Caching & Foot IK Grounding
// Zero-allocation per frame updates for Intel Core i3 / UHD 630 target hardware.

using UnityEngine;
using CSVS.GodMode.Characters;

namespace CSVS.GodMode.Animation
{
    [RequireComponent(typeof(Animator))]
    public class CharacterAnimationController : MonoBehaviour
    {
        [Header("Character Identity")]
        [SerializeField] private PlayableCharacterID characterID;
        [SerializeField] private float locomotionDampTime = 0.08f;

        [Header("Foot IK Grounding & Biomechanics")]
        [SerializeField] private bool enableFootIK = true;
        [SerializeField] private float footRayDistance = 0.45f;
        [SerializeField] private float footSoleOffset = 0.092f;
        [SerializeField] private float ikBlendSpeed = 10f;
        [SerializeField] private float pelvisOffsetSpeed = 8f;
        [SerializeField] private float balanceLeanDegrees = 4.5f;
        [SerializeField] private LayerMask groundLayers = ~0;

        private Animator _animator;
        private CentralizedPlayerController _playerController;
        private float _footIKWeight = 1f;
        private float _lastPelvisOffsetY = 0f;
        private float _combatLayerWeight = 0f;
        private int _currentCombatState = 0;
        private float _lastYaw = 0f;

        // Pre-hashed Animator Parameter IDs (Zero-Allocation)
        public static readonly int HashMoveSpeed       = Animator.StringToHash("MoveSpeed");
        public static readonly int HashMoveX           = Animator.StringToHash("MoveX");
        public static readonly int HashMoveY           = Animator.StringToHash("MoveY");
        public static readonly int HashTurnAngle       = Animator.StringToHash("TurnAngle");
        public static readonly int HashGrounded        = Animator.StringToHash("Grounded");
        public static readonly int HashVerticalVel     = Animator.StringToHash("VerticalVelocity");
        public static readonly int HashSprinting       = Animator.StringToHash("Sprinting");
        public static readonly int HashCombatState     = Animator.StringToHash("CombatState");
        public static readonly int HashCharacterMode   = Animator.StringToHash("CharacterMode");
        public static readonly int HashAbilityState    = Animator.StringToHash("AbilityState");

        private void Awake()
        {
            _animator = GetComponent<Animator>();
            _playerController = GetComponent<CentralizedPlayerController>();
            _lastYaw = transform.eulerAngles.y;

            if (_animator != null)
            {
                // Ensure smooth playback without competing root motion
                _animator.applyRootMotion = false;
            }
        }

        private void Update()
        {
            if (_animator == null || _playerController == null) return;

            UpdateLocomotionParameters();

            // Smoothly blend Foot IK weight down when airborne
            float targetIK = (enableFootIK && _playerController.IsGrounded) ? 1f : 0f;
            _footIKWeight = Mathf.MoveTowards(_footIKWeight, targetIK, ikBlendSpeed * Time.deltaTime);

            // Smoothly blend UpperBodyCombat layer weight only when combat state is active
            if (_animator.layerCount > 1)
            {
                float targetCombatWeight = _currentCombatState > 0 ? 1f : 0f;
                _combatLayerWeight = Mathf.MoveTowards(_combatLayerWeight, targetCombatWeight, 8f * Time.deltaTime);
                _animator.SetLayerWeight(1, _combatLayerWeight);
            }
        }

        private void UpdateLocomotionParameters()
        {
            Vector3 velocity = _playerController.CurrentVelocity;
            Vector3 horizVel = new Vector3(velocity.x, 0f, velocity.z);
            float speed = horizVel.magnitude;

            // Normalized local space move vectors for 2D Freeform Blend Tree
            Vector3 localVel = transform.InverseTransformDirection(horizVel);
            float maxSpeed = Mathf.Max(0.1f, _playerController.MaxSprintSpeed);

            _animator.SetFloat(HashMoveSpeed, speed / maxSpeed, locomotionDampTime, Time.deltaTime);
            _animator.SetFloat(HashMoveX, Mathf.Clamp(localVel.x / maxSpeed, -1f, 1f), locomotionDampTime, Time.deltaTime);
            _animator.SetFloat(HashMoveY, Mathf.Clamp(localVel.z / maxSpeed, -1f, 1f), locomotionDampTime, Time.deltaTime);

            float currentYaw = transform.eulerAngles.y;
            float deltaYaw = Mathf.DeltaAngle(_lastYaw, currentYaw);
            _lastYaw = currentYaw;
            float turnRate = Time.deltaTime > 0.0001f ? Mathf.Clamp(deltaYaw / (180f * Time.deltaTime), -1f, 1f) : 0f;
            _animator.SetFloat(HashTurnAngle, turnRate, locomotionDampTime, Time.deltaTime);

            _animator.SetBool(HashGrounded, _playerController.IsGrounded);
            _animator.SetFloat(HashVerticalVel, velocity.y);
            _animator.SetBool(HashSprinting, _playerController.IsSprinting);
        }

        public void SetCombatState(int combatState)
        {
            _currentCombatState = combatState;
            if (_animator != null)
                _animator.SetInteger(HashCombatState, combatState);
        }

        public void SetCharacterMode(int mode)
        {
            if (_animator != null)
                _animator.SetInteger(HashCharacterMode, mode);
        }

        public void TriggerAbility(int abilityState)
        {
            if (_animator != null)
                _animator.SetInteger(HashAbilityState, abilityState);
        }

        private void OnAnimatorIK(int layerIndex)
        {
            if (!enableFootIK || _animator == null || !_animator.isHuman || _footIKWeight <= 0.01f)
                return;

            float leftOffsetY = SolveFootIK(AvatarIKGoal.LeftFoot);
            float rightOffsetY = SolveFootIK(AvatarIKGoal.RightFoot);

            // Pelvis height correction prevents leg over-stretching on stairs & slopes
            // Also reflects genuine Crouch, Prone, and Sitting postures via IK pelvis drop
            float targetPelvisOffset = Mathf.Min(leftOffsetY, rightOffsetY);
            float postureLean = 0f;
            if (_playerController != null)
            {
                if (_playerController.IsSitting) { targetPelvisOffset = -0.38f; postureLean = -4f; }
                else if (_playerController.IsProne) { targetPelvisOffset = -0.72f; postureLean = 65f; }
                else if (_playerController.IsCrouching) { targetPelvisOffset = Mathf.Min(targetPelvisOffset, -0.34f); postureLean = 12f; }
            }
            targetPelvisOffset = Mathf.Clamp(targetPelvisOffset, -0.80f, 0.02f) * _footIKWeight;
            _lastPelvisOffsetY = Mathf.Lerp(_lastPelvisOffsetY, targetPelvisOffset, Time.deltaTime * pelvisOffsetSpeed);

            Vector3 bodyPos = _animator.bodyPosition;
            bodyPos.y += _lastPelvisOffsetY;
            _animator.bodyPosition = bodyPos;

            // Center-of-mass balance approximation: subtle forward lean on sprint/accel & lateral lean on turns
            if (_playerController != null)
            {
                float speedRatio = Mathf.Clamp01(_playerController.CurrentSpeed / Mathf.Max(0.1f, _playerController.MaxSprintSpeed));
                float turnInput = _animator.GetFloat(HashTurnAngle);
                Quaternion balanceTilt = Quaternion.Euler(speedRatio * balanceLeanDegrees + postureLean, 0f, -turnInput * balanceLeanDegrees * 0.7f);
                _animator.bodyRotation = _animator.bodyRotation * balanceTilt;
            }
        }

        private float SolveFootIK(AvatarIKGoal footGoal)
        {
            Vector3 footPos = _animator.GetIKPosition(footGoal);
            Ray ray = new Ray(footPos + Vector3.up * 0.35f, Vector3.down);

            if (Physics.Raycast(ray, out RaycastHit hit, footRayDistance + 0.35f, groundLayers))
            {
                // Preserve animated foot lift (e.g. during walk/run swing) above the ground surface
                float animHeightAboveRoot = Mathf.Max(0f, footPos.y - transform.position.y);
                float ankleRestHeight = Mathf.Min(animHeightAboveRoot, footSoleOffset);
                Vector3 targetPos = hit.point;
                targetPos.y += Mathf.Max(ankleRestHeight, animHeightAboveRoot > footSoleOffset ? animHeightAboveRoot : footSoleOffset);

                _animator.SetIKPositionWeight(footGoal, _footIKWeight);
                _animator.SetIKRotationWeight(footGoal, _footIKWeight);
                _animator.SetIKPosition(footGoal, targetPos);

                Quaternion targetRot = Quaternion.FromToRotation(Vector3.up, hit.normal) * transform.rotation;
                _animator.SetIKRotation(footGoal, targetRot);

                // Return ground delta relative to character root (without adding footSoleOffset)
                return hit.point.y - transform.position.y;
            }
            else
            {
                _animator.SetIKPositionWeight(footGoal, 0f);
                _animator.SetIKRotationWeight(footGoal, 0f);
                return 0f;
            }
        }
    }
}
