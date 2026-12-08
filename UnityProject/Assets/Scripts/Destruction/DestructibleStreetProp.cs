using System.Collections.Generic;
using UnityEngine;
using CSVS.GodMode.Physics3D;

namespace CSVS.GodMode.Destruction
{
    /// <summary>
    /// Phase 09G Controlled Environmental Destruction for street crates, barriers,
    /// and breakable training props. Preserves protected landmarks and pools debris.
    /// </summary>
    public class DestructibleStreetProp : MonoBehaviour
    {
        [SerializeField] private float breakThreshold = 35f;
        [SerializeField] private bool isProtectedLandmark = false;
        [SerializeField] private Phase09SurfaceType surfaceMaterial = Phase09SurfaceType.Wood;
        [SerializeField] private int debrisCount = 4;
        [SerializeField] private float debrisLifetime = 6.0f;

        private float _accumulatedDamage = 0f;
        private bool _isFractured = false;
        private readonly List<GameObject> _activeDebris = new List<GameObject>();

        public bool IsFractured => _isFractured;
        public bool IsProtectedLandmark => isProtectedLandmark;
        public float AccumulatedDamage => _accumulatedDamage;
        public int ActiveDebrisCount => _activeDebris.Count;

        public void Configure(float threshold, bool protectedLandmark, Phase09SurfaceType materialType)
        {
            breakThreshold = Mathf.Max(1f, threshold);
            isProtectedLandmark = protectedLandmark;
            surfaceMaterial = materialType;
        }

        public bool ApplyDamage(float damage, Vector3 impulse)
        {
            if (_isFractured || isProtectedLandmark) return false;
            _accumulatedDamage += Mathf.Max(0f, damage);
            if (_accumulatedDamage >= breakThreshold)
            {
                Fracture(impulse);
                return true;
            }
            return false;
        }

        public void Fracture(Vector3 impulse)
        {
            if (_isFractured || isProtectedLandmark) return;
            _isFractured = true;

            var rend = GetComponent<Renderer>();
            if (rend != null) rend.enabled = false;
            var col = GetComponent<Collider>();
            if (col != null) col.enabled = false;

            Material mat = rend != null ? rend.sharedMaterial : null;
            PhysicsMaterial pMat = PhysicalMaterialLibrary.GetOrCreateMaterial(surfaceMaterial);

            for (int i = 0; i < debrisCount; i++)
            {
                var chunk = GameObject.CreatePrimitive(PrimitiveType.Cube);
                chunk.name = $"{name}_Debris_{i}";
                chunk.transform.position = transform.position + new Vector3((i % 2 - 0.5f) * 0.4f, 0.25f + (i * 0.12f), ((i / 2) - 0.5f) * 0.4f);
                chunk.transform.localScale = Vector3.one * 0.32f;
                if (mat != null) chunk.GetComponent<Renderer>().sharedMaterial = mat;
                var cCol = chunk.GetComponent<Collider>();
                if (cCol != null) cCol.sharedMaterial = pMat;

                var rb = chunk.AddComponent<Rigidbody>();
                rb.mass = 4.5f;
                rb.linearDamping = 0.4f;
                rb.angularDamping = 0.6f;
                rb.sleepThreshold = 0.08f;
                rb.AddForce(impulse * 0.25f + Random.insideUnitSphere * 2.5f, ForceMode.Impulse);

                _activeDebris.Add(chunk);
                Destroy(chunk, debrisLifetime);
            }
        }

        public void ResetProp()
        {
            _isFractured = false;
            _accumulatedDamage = 0f;
            foreach (var d in _activeDebris)
            {
                if (d != null) Destroy(d);
            }
            _activeDebris.Clear();

            var rend = GetComponent<Renderer>();
            if (rend != null) rend.enabled = true;
            var col = GetComponent<Collider>();
            if (col != null) col.enabled = true;
        }
    }
}
