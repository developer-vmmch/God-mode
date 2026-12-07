// HumanoidRagdollController.cs — POWER UNKNOWN V0.6.0 (Phase 06E)
// CSVS IT Tech — Articulated 11-Segment Humanoid Ragdoll & Safe Ground Recovery
// Remains disabled during normal locomotion; transitions cleanly Animated -> Ragdoll -> Recovery -> Animated.

using System.Collections.Generic;
using UnityEngine;
using CSVS.GodMode.Characters;

namespace CSVS.GodMode.Physics3D
{
    public enum RagdollState
    {
        Animated,
        ImpactReaction,
        Ragdoll,
        Recovering
    }

    public class HumanoidRagdollController : MonoBehaviour
    {
        [SerializeField] private float totalBodyMass = 75f;
        [SerializeField] private float recoveryGroundOffset = 0.05f;

        public RagdollState CurrentState { get; private set; } = RagdollState.Animated;
        public int SegmentCount => _bodies.Count;

        private Animator _animator;
        private CharacterController _cc;
        private CentralizedPlayerController _pc;
        private readonly List<Rigidbody> _bodies = new List<Rigidbody>();
        private readonly List<Collider> _colliders = new List<Collider>();
        private Transform _hipsTransform;

        private void Awake()
        {
            _animator = GetComponent<Animator>();
            _cc = GetComponent<CharacterController>();
            _pc = GetComponent<CentralizedPlayerController>();
            BuildArticulatedSegments();
            SetRagdollActive(false);
        }

        public void BuildArticulatedSegments()
        {
            if (_bodies.Count > 0 || _animator == null || !_animator.isHuman) return;

            var specs = new (HumanBodyBones bone, HumanBodyBones parentBone, float massRatio, float radius, float height)[]
            {
                (HumanBodyBones.Hips,          HumanBodyBones.LastBone,    0.20f, 0.14f, 0.24f),
                (HumanBodyBones.Chest,         HumanBodyBones.Hips,        0.24f, 0.15f, 0.30f),
                (HumanBodyBones.Head,          HumanBodyBones.Chest,       0.08f, 0.11f, 0.22f),
                (HumanBodyBones.LeftUpperArm,  HumanBodyBones.Chest,       0.04f, 0.055f,0.26f),
                (HumanBodyBones.LeftLowerArm,  HumanBodyBones.LeftUpperArm,0.03f, 0.045f,0.24f),
                (HumanBodyBones.RightUpperArm, HumanBodyBones.Chest,       0.04f, 0.055f,0.26f),
                (HumanBodyBones.RightLowerArm, HumanBodyBones.RightUpperArm,0.03f,0.045f,0.24f),
                (HumanBodyBones.LeftUpperLeg,  HumanBodyBones.Hips,        0.10f, 0.075f,0.38f),
                (HumanBodyBones.LeftLowerLeg,  HumanBodyBones.LeftUpperLeg,0.07f, 0.06f, 0.36f),
                (HumanBodyBones.RightUpperLeg, HumanBodyBones.Hips,        0.10f, 0.075f,0.38f),
                (HumanBodyBones.RightLowerLeg, HumanBodyBones.RightUpperLeg,0.07f,0.06f, 0.36f),
            };

            var boneBodies = new Dictionary<HumanBodyBones, Rigidbody>();
            foreach (var s in specs)
            {
                Transform t = _animator.GetBoneTransform(s.bone);
                if (t == null) continue;
                if (s.bone == HumanBodyBones.Hips) _hipsTransform = t;

                var rb = t.GetComponent<Rigidbody>();
                if (rb == null) rb = t.gameObject.AddComponent<Rigidbody>();
                rb.mass = totalBodyMass * s.massRatio;
                rb.linearDamping = 0.25f;
                rb.angularDamping = 0.6f;
                rb.isKinematic = true;
                rb.useGravity = false;

                var col = t.GetComponent<CapsuleCollider>();
                if (col == null) col = t.gameObject.AddComponent<CapsuleCollider>();
                col.radius = s.radius;
                col.height = s.height;
                col.enabled = false;

                boneBodies[s.bone] = rb;
                _bodies.Add(rb);
                _colliders.Add(col);

                if (s.parentBone != HumanBodyBones.LastBone && boneBodies.TryGetValue(s.parentBone, out var parentRb))
                {
                    var joint = t.GetComponent<CharacterJoint>();
                    if (joint == null) joint = t.gameObject.AddComponent<CharacterJoint>();
                    joint.connectedBody = parentRb;
                    joint.enableProjection = true;
                    SoftJointLimit low = new SoftJointLimit { limit = -35f };
                    SoftJointLimit high = new SoftJointLimit { limit = 45f };
                    joint.lowTwistLimit = low;
                    joint.highTwistLimit = high;
                    joint.swing1Limit = new SoftJointLimit { limit = 45f };
                    joint.swing2Limit = new SoftJointLimit { limit = 30f };
                }
            }
        }

        public void ActivateRagdoll(Vector3 impulse)
        {
            if (_bodies.Count == 0) BuildArticulatedSegments();
            CurrentState = RagdollState.Ragdoll;
            SetRagdollActive(true);
            if (_hipsTransform != null)
            {
                var hipsRb = _hipsTransform.GetComponent<Rigidbody>();
                if (hipsRb != null) hipsRb.AddForce(impulse, ForceMode.Impulse);
            }
        }

        public void RecoverFromRagdoll()
        {
            if (CurrentState == RagdollState.Animated) return;
            CurrentState = RagdollState.Recovering;

            if (_hipsTransform != null)
            {
                Vector3 hipsPos = _hipsTransform.position;
                if (UnityEngine.Physics.Raycast(hipsPos + Vector3.up * 1.2f, Vector3.down, out RaycastHit hit, 4.0f, ~0, QueryTriggerInteraction.Ignore))
                {
                    hipsPos.y = hit.point.y + recoveryGroundOffset;
                }
                else
                {
                    hipsPos.y = Mathf.Max(0f, hipsPos.y);
                }

                // Clearance check: prevent standing up inside low ceilings or walls
                if (UnityEngine.Physics.SphereCast(hipsPos + Vector3.up * 0.4f, 0.28f, Vector3.up, out _, 1.4f, ~0, QueryTriggerInteraction.Ignore))
                    hipsPos -= transform.forward * 0.35f;

                if (_cc != null) _cc.enabled = false;
                transform.position = hipsPos;
                if (_cc != null) _cc.enabled = true;
            }

            SetRagdollActive(false);
            if (_pc != null) _pc.ResetMotion();
            CurrentState = RagdollState.Animated;
        }

        public bool IsFacingUp => _hipsTransform != null && _hipsTransform.forward.y > 0f;

        public void ApplyDirectionalImpact(Vector3 impulse, bool forceRagdoll = false)
        {
            float resist = (_pc != null && _pc.CharacterID == PlayableCharacterID.StrengthHeroRaj) ? 18f : 8f;
            if (forceRagdoll || impulse.magnitude >= resist)
                ActivateRagdoll(impulse);
        }

        private void SetRagdollActive(bool active)
        {
            if (_animator != null) _animator.enabled = !active;
            if (_cc != null) _cc.enabled = !active;
            if (_pc != null) _pc.enabled = !active;

            foreach (var rb in _bodies)
            {
                if (rb == null) continue;
                rb.isKinematic = !active;
                rb.useGravity = active;
            }
            foreach (var col in _colliders)
            {
                if (col != null) col.enabled = active;
            }
        }
    }
}
