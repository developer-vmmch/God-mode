// GravityVolume.cs — POWER UNKNOWN V0.5.0 (Phase 05B.2)
// CSVS IT Tech — 3D Environmental Trigger Gravity Zone

using UnityEngine;

namespace CSVS.GodMode.Physics3D
{
    [RequireComponent(typeof(Collider))]
    public class GravityVolume : MonoBehaviour
    {
        [Header("Zone Configuration")]
        [SerializeField] private int priority = 10;
        [SerializeField] private GravityProfile profile = default;
        [SerializeField] private bool initializeWithPreset = true;
        [SerializeField] private GravityMode presetMode = GravityMode.Reduced;
        [SerializeField] private float presetMultiplier = 0.35f;

        public int Priority => priority;
        public GravityProfile Profile => profile;

        private void Awake()
        {
            var col = GetComponent<Collider>();
            if (col != null) col.isTrigger = true;

            if (initializeWithPreset)
            {
                profile = presetMode switch
                {
                    GravityMode.Zero        => GravityProfile.CreateZero(),
                    GravityMode.Reduced     => GravityProfile.CreateReduced(presetMultiplier),
                    GravityMode.Increased   => GravityProfile.CreateIncreased(presetMultiplier),
                    GravityMode.Directional => GravityProfile.CreateDirectional(Vector3.up, presetMultiplier),
                    _                       => GravityProfile.CreateNormal(),
                };
            }
        }

        public void Configure(GravityProfile newProfile, int zonePriority = 10)
        {
            initializeWithPreset = false;
            profile = newProfile;
            priority = zonePriority;
        }

        private void OnTriggerEnter(Collider other)
        {
            var receiver = other.GetComponentInParent<GravityReceiver>();
            if (receiver != null)
                receiver.EnterVolume(this);
        }

        private void OnTriggerExit(Collider other)
        {
            var receiver = other.GetComponentInParent<GravityReceiver>();
            if (receiver != null)
                receiver.ExitVolume(this);
        }

        private void OnDisable()
        {
            GravityService.ClearVolumeFromAll(this);
        }

        private void OnDestroy()
        {
            GravityService.ClearVolumeFromAll(this);
        }
    }
}
