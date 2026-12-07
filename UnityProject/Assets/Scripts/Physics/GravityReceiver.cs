// GravityReceiver.cs — POWER UNKNOWN V0.5.0 (Phase 05B.2)
// CSVS IT Tech — Per-Entity 3D Gravity Receiver for CharacterController & Rigidbody Entities
// Handles overlapping GravityVolumes, priority resolution, multi-collider ref-counting & safe restoration.

using System.Collections.Generic;
using UnityEngine;

namespace CSVS.GodMode.Physics3D
{
    public class GravityReceiver : MonoBehaviour
    {
        [Header("Baseline Gravity")]
        [SerializeField] private GravityProfile baselineProfile = default;
        [SerializeField] private bool useCustomBaseline = false;

        public GravityProfile ActiveProfile { get; private set; }
        public GravityMovementState MovementState { get; private set; } = GravityMovementState.Grounded;
        public bool IsInGravityVolume => _volumeRefCounts.Count > 0;

        private readonly Dictionary<GravityVolume, int> _volumeRefCounts = new Dictionary<GravityVolume, int>();
        private Rigidbody _rb;
        private bool _originalUseGravity = true;
        private float _originalDrag = 0f;
        private bool _hasCapturedRbDefaults = false;

        private void Awake()
        {
            if (!useCustomBaseline)
                baselineProfile = GravityProfile.CreateNormal();
            ActiveProfile = baselineProfile;

            _rb = GetComponent<Rigidbody>();
            if (_rb != null)
            {
                _originalUseGravity = _rb.useGravity;
                _originalDrag = _rb.linearDamping;
                _hasCapturedRbDefaults = true;
            }
        }

        private void OnEnable()
        {
            GravityService.RegisterReceiver(this);
            ResolveActiveProfile();
        }

        private void OnDisable()
        {
            _volumeRefCounts.Clear();
            RestoreBaseline();
            GravityService.UnregisterReceiver(this);
        }

        private void OnDestroy()
        {
            _volumeRefCounts.Clear();
            GravityService.UnregisterReceiver(this);
        }

        public void SetBaselineProfile(GravityProfile profile)
        {
            useCustomBaseline = true;
            baselineProfile = profile;
            ResolveActiveProfile();
        }

        public void SetMovementState(GravityMovementState state)
        {
            MovementState = state;
        }

        public void EnterVolume(GravityVolume volume)
        {
            if (volume == null) return;
            if (_volumeRefCounts.TryGetValue(volume, out int count))
                _volumeRefCounts[volume] = count + 1;
            else
                _volumeRefCounts[volume] = 1;

            ResolveActiveProfile();
        }

        public void ExitVolume(GravityVolume volume)
        {
            if (volume == null) return;
            if (_volumeRefCounts.TryGetValue(volume, out int count))
            {
                if (count <= 1)
                    _volumeRefCounts.Remove(volume);
                else
                    _volumeRefCounts[volume] = count - 1;
            }
            ResolveActiveProfile();
        }

        public void ForceRemoveVolume(GravityVolume volume)
        {
            if (volume == null) return;
            if (_volumeRefCounts.Remove(volume))
                ResolveActiveProfile();
        }

        private void ResolveActiveProfile()
        {
            GravityVolume best = null;
            int bestPriority = int.MinValue;

            foreach (var kvp in _volumeRefCounts)
            {
                GravityVolume vol = kvp.Key;
                if (vol == null || !vol.isActiveAndEnabled) continue;
                if (vol.Priority >= bestPriority)
                {
                    bestPriority = vol.Priority;
                    best = vol;
                }
            }

            ActiveProfile = best != null ? best.Profile : baselineProfile;

            if (_rb != null && _hasCapturedRbDefaults)
            {
                if (best != null)
                {
                    _rb.useGravity = false;
                    _rb.linearDamping = Mathf.Max(_originalDrag, ActiveProfile.LinearDamping);
                }
                else
                {
                    RestoreBaseline();
                }
            }
        }

        public void RestoreBaseline()
        {
            ActiveProfile = baselineProfile;
            if (_rb != null && _hasCapturedRbDefaults)
            {
                _rb.useGravity = _originalUseGravity;
                _rb.linearDamping = _originalDrag;
            }
        }

        private void FixedUpdate()
        {
            // Only apply custom local acceleration to non-kinematic Rigidbodies when inside a GravityVolume
            if (_rb == null || _rb.isKinematic || !IsInGravityVolume)
                return;

            Vector3 accel = ActiveProfile.GetGravityAcceleration(UnityEngine.Physics.gravity.magnitude);
            _rb.AddForce(accel, ForceMode.Acceleration);
        }
    }
}
