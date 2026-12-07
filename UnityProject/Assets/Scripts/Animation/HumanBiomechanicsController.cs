// HumanBiomechanicsController.cs — POWER UNKNOWN V0.6.1 (Phase 06.1B)
// CSVS IT Tech — Scientific Human Joint Limits, Body Balance/CoM Lean, Support-Foot Detection,
// Landing Compression, and Procedural Chest/Shoulder/Head-Stabilized Breathing.

using UnityEngine;
using CSVS.GodMode.Characters;

namespace CSVS.GodMode.Animation
{
    public class HumanBiomechanicsController : MonoBehaviour
    {
        [Header("Breathing Profile")]
        [SerializeField] private float idleBreathRateHz = 0.28f;
        [SerializeField] private float exertionBreathRateHz = 0.72f;
        [SerializeField] private float chestBreathDegrees = 1.6f;

        [Header("Balance & Landing Compression")]
        [SerializeField] private float maxTurnLeanDegrees = 10f;
        [SerializeField] private float maxAccelLeanDegrees = 8f;
        [SerializeField] private float landingCompressionDepth = 0.10f;

        public float ExertionLevel { get; private set; }
        public float CurrentLandingCompression { get; private set; }
        public string SupportFoot { get; private set; } = "Both";
        public Vector3 EstimatedCenterOfMass { get; private set; }

        private Animator _animator;
        private CentralizedPlayerController _pc;
        private Transform _hips, _chest, _head, _lShoulder, _rShoulder;
        private Transform _lFoot, _rFoot, _lKnee, _rKnee, _lElbow, _rElbow;
        private Vector3 _prevVelocity;
        private float _prevYaw;
        private bool _wasAirborne;
        private float _breathPhase;

        private void Awake()
        {
            _animator = GetComponent<Animator>();
            _pc = GetComponent<CentralizedPlayerController>();
            CacheBones();
        }

        private void CacheBones()
        {
            if (_animator == null || !_animator.isHuman) return;
            _hips = _animator.GetBoneTransform(HumanBodyBones.Hips);
            _chest = _animator.GetBoneTransform(HumanBodyBones.UpperChest) ?? _animator.GetBoneTransform(HumanBodyBones.Chest);
            _head = _animator.GetBoneTransform(HumanBodyBones.Head);
            _lShoulder = _animator.GetBoneTransform(HumanBodyBones.LeftShoulder);
            _rShoulder = _animator.GetBoneTransform(HumanBodyBones.RightShoulder);
            _lFoot = _animator.GetBoneTransform(HumanBodyBones.LeftFoot);
            _rFoot = _animator.GetBoneTransform(HumanBodyBones.RightFoot);
            _lKnee = _animator.GetBoneTransform(HumanBodyBones.LeftLowerLeg);
            _rKnee = _animator.GetBoneTransform(HumanBodyBones.RightLowerLeg);
            _lElbow = _animator.GetBoneTransform(HumanBodyBones.LeftLowerArm);
            _rElbow = _animator.GetBoneTransform(HumanBodyBones.RightLowerArm);
        }

        private void LateUpdate()
        {
            if (_animator == null || !_animator.isHuman) return;

            float dt = Mathf.Max(Time.deltaTime, 0.0001f);

            // 1. Center of Mass & Support Foot Estimation
            if (_hips != null)
                EstimatedCenterOfMass = _hips.position + Vector3.up * 0.12f;
            else
                EstimatedCenterOfMass = transform.position + Vector3.up * 0.95f;

            if (_lFoot != null && _rFoot != null)
            {
                float diff = _lFoot.position.y - _rFoot.position.y;
                SupportFoot = Mathf.Abs(diff) < 0.03f ? "Both" : (diff < 0f ? "Left" : "Right");
            }

            // 2. Exertion & Breathing Profile
            bool sprinting = _pc != null && _pc.IsSprinting;
            bool moving = _pc != null && _pc.CurrentSpeed > 0.3f;
            float targetExertion = sprinting ? 1.0f : (moving ? 0.4f : 0.0f);
            ExertionLevel = Mathf.MoveTowards(ExertionLevel, targetExertion, dt * (targetExertion > ExertionLevel ? 0.8f : 0.25f));

            float breathRate = Mathf.Lerp(idleBreathRateHz, exertionBreathRateHz, ExertionLevel);
            _breathPhase += dt * breathRate * Mathf.PI * 2f;
            float breathWave = Mathf.Sin(_breathPhase);
            float breathAmp = chestBreathDegrees * (1f + ExertionLevel * 0.85f);

            if (_chest != null)
            {
                _chest.Rotate(Vector3.right, -breathWave * breathAmp, Space.Self);
                if (_head != null)
                    _head.Rotate(Vector3.right, breathWave * breathAmp * 0.45f, Space.Self);
            }
            if (_lShoulder != null) _lShoulder.Rotate(Vector3.forward, breathWave * breathAmp * 0.35f, Space.Self);
            if (_rShoulder != null) _rShoulder.Rotate(Vector3.forward, -breathWave * breathAmp * 0.35f, Space.Self);

            // 3. Dynamic Balance Lean (Turning & Acceleration)
            Vector3 vel = _pc != null ? _pc.CurrentVelocity : Vector3.zero;
            Vector3 horizAccel = (vel - _prevVelocity) / dt;
            horizAccel.y = 0f;
            _prevVelocity = vel;

            float yawDelta = Mathf.DeltaAngle(_prevYaw, transform.eulerAngles.y) / dt;
            _prevYaw = transform.eulerAngles.y;

            float turnLean = Mathf.Clamp(-yawDelta * 0.04f, -maxTurnLeanDegrees, maxTurnLeanDegrees);
            float forwardAccel = Vector3.Dot(horizAccel, transform.forward);
            float accelLean = Mathf.Clamp(forwardAccel * 0.35f, -maxAccelLeanDegrees, maxAccelLeanDegrees);

            if (_chest != null)
            {
                _chest.Rotate(transform.forward, turnLean * 0.5f, Space.World);
                _chest.Rotate(transform.right, accelLean * 0.5f, Space.World);
            }

            // 4. Landing Compression
            bool grounded = _pc == null || _pc.IsGrounded;
            if (_wasAirborne && grounded)
                CurrentLandingCompression = landingCompressionDepth;
            _wasAirborne = !grounded;

            if (CurrentLandingCompression > 0.0005f)
            {
                if (_hips != null)
                    _hips.position += Vector3.down * CurrentLandingCompression;
                CurrentLandingCompression = Mathf.MoveTowards(CurrentLandingCompression, 0f, dt * 0.45f);
            }

            // 5. Anatomical Joint Constraints (prevent backward hyperextension)
            ClampHinge(_lKnee, 0f, 150f);
            ClampHinge(_rKnee, 0f, 150f);
            ClampHinge(_lElbow, -145f, 145f);
            ClampHinge(_rElbow, -145f, 145f);
        }

        private static void ClampHinge(Transform joint, float minX, float maxX)
        {
            if (joint == null) return;
            Vector3 euler = joint.localEulerAngles;
            float x = euler.x > 180f ? euler.x - 360f : euler.x;
            float clamped = Mathf.Clamp(x, minX, maxX);
            if (Mathf.Abs(clamped - x) > 0.5f)
            {
                euler.x = clamped;
                joint.localEulerAngles = euler;
            }
        }
    }
}
