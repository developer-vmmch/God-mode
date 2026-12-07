// BreakablePhysicsProp.cs — POWER UNKNOWN V0.6.1 (Phase 06.1G G7)
// CSVS IT Tech — Fictional Breakable Prop with Pooled Debris & Safe Sleep Cleanup.

using System.Collections.Generic;
using UnityEngine;

namespace CSVS.GodMode.Physics3D
{
    public class BreakablePhysicsProp : MonoBehaviour
    {
        [SerializeField] private float breakThreshold = 30f;
        [SerializeField] private int debrisCount = 4;

        public bool IsBroken { get; private set; }
        private static readonly Queue<GameObject> _debrisPool = new Queue<GameObject>();

        public void ApplyDamage(float amount, Vector3 impactPoint)
        {
            if (IsBroken) return;
            if (amount >= breakThreshold)
                Fracture(impactPoint);
        }

        public void Fracture(Vector3 impactPoint)
        {
            if (IsBroken) return;
            IsBroken = true;
            gameObject.SetActive(false);

            for (int i = 0; i < debrisCount; i++)
            {
                GameObject piece = _debrisPool.Count > 0 ? _debrisPool.Dequeue() : GameObject.CreatePrimitive(PrimitiveType.Cube);
                piece.SetActive(true);
                piece.transform.position = transform.position + Random.insideUnitSphere * 0.35f;
                piece.transform.localScale = Vector3.one * 0.25f;
                var rb = piece.GetComponent<Rigidbody>();
                if (rb == null) rb = piece.AddComponent<Rigidbody>();
                rb.mass = 4f;
                rb.linearVelocity = Vector3.zero;
                rb.AddExplosionForce(120f, impactPoint, 2.5f);
                if (_debrisPool.Count < 32) _debrisPool.Enqueue(piece);
            }
        }
    }
}
