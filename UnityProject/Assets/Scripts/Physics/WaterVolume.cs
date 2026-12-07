// WaterVolume.cs — POWER UNKNOWN V0.6.1 (Phase 06.1G G8)
// CSVS IT Tech — Trigger Water Volume with Buoyancy Approximation & Swimming State.

using UnityEngine;
using CSVS.GodMode.Characters;

namespace CSVS.GodMode.Physics3D
{
    [RequireComponent(typeof(Collider))]
    public class WaterVolume : MonoBehaviour
    {
        [SerializeField] private float buoyancyAcceleration = 22f;
        [SerializeField] private float waterDrag = 2.5f;

        private void Awake()
        {
            var col = GetComponent<Collider>();
            if (col != null) col.isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            var pc = other.GetComponentInParent<CentralizedPlayerController>();
            if (pc != null) pc.IsInWater = true;
        }

        private void OnTriggerExit(Collider other)
        {
            var pc = other.GetComponentInParent<CentralizedPlayerController>();
            if (pc != null) pc.IsInWater = false;
        }

        private void OnTriggerStay(Collider other)
        {
            var rb = other.attachedRigidbody;
            if (rb != null && !rb.isKinematic)
            {
                rb.AddForce(Vector3.up * buoyancyAcceleration, ForceMode.Acceleration);
                rb.linearDamping = waterDrag;
            }
        }
    }
}
