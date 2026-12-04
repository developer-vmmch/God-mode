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

        [Header("Foot IK Grounding")]
        [SerializeField] private bool enableFootIK = true;
        [SerializeField] private float footRayDistance = 0.45f;
        [SerializeField] private float footSoleOffset = 0.08f;
        [SerializeField] private LayerMask groundLayers = ~0;

        private Animator _animator;
        private CentralizedPlayerController _playerController;

        // Pre-hashed Animator Parameter IDs (Zero-Allocation)
        public static readonly int HashMoveSpeed       = Animator.StringToHash("MoveSpeed");
        public static readonly int HashMoveX           = Animator.StringToHash("MoveX");
        public static readonly int HashMoveY           = Animator.StringToHash("MoveY");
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

            _animator.SetBool(HashGrounded, _playerController.IsGrounded);
            _animator.SetFloat(HashVerticalVel, velocity.y);
            _animator.SetBool(HashSprinting, _playerController.IsSprinting);
        }

        public void SetCombatState(int combatState)
        {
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
            if (!enableFootIK || _animator == null || !_animator.isHuman) return;

            // Only apply Foot IK when grounded and moving slowly or idle
            if (_playerController != null && !_playerController.IsGrounded) return;

            SolveFootIK(AvatarIKGoal.LeftFoot);
            SolveFootIK(AvatarIKGoal.RightFoot);
        }

        private void SolveFootIK(AvatarIKGoal footGoal)
        {
            _animator.SetIKPositionWeight(footGoal, 1f);
            _animator.SetIKRotationWeight(footGoal, 1f);

            Vector3 footPos = _animator.GetIKPosition(footGoal);
            Ray ray = new Ray(footPos + Vector3.up * 0.3f, Vector3.down);

            if (Physics.Raycast(ray, out RaycastHit hit, footRayDistance + 0.3f, groundLayers))
            {
                Vector3 targetPos = hit.point;
                targetPos.y += footSoleOffset;

                _animator.SetIKPosition(footGoal, targetPos);
                Quaternion targetRot = Quaternion.FromToRotation(Vector3.up, hit.normal) * transform.rotation;
                _animator.SetIKRotation(footGoal, targetRot);
            }
            else
            {
                _animator.SetIKPositionWeight(footGoal, 0f);
                _animator.SetIKRotationWeight(footGoal, 0f);
            }
        }
    }
}
