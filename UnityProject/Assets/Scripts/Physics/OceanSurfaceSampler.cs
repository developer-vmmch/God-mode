using UnityEngine;

namespace CSVS.GodMode.Physics3D
{
    /// <summary>
    /// Shared Phase 09F analytical ocean wave sampler matching KaraikaduOceanURP.shader
    /// so visible wave crests and physical buoyancy forces stay synchronized.
    /// </summary>
    public static class OceanSurfaceSampler
    {
        public const float BaseSeaLevelY = -0.30f;
        public const float WaveSpeed = 1.25f;
        public const float WaveHeight = 0.16f;
        public const float WaveFreq = 0.22f;

        public static float SampleWaveHeight(Vector3 worldPos, float timeSeconds)
        {
            float t = timeSeconds * WaveSpeed;
            float w1 = Mathf.Sin(worldPos.x * WaveFreq + t) * Mathf.Cos(worldPos.z * WaveFreq * 0.65f + t * 0.8f);
            float w2 = Mathf.Sin((worldPos.x * 0.6f - worldPos.z * 0.8f) * WaveFreq * 1.6f - t * 1.3f);
            return BaseSeaLevelY + (w1 * 0.65f + w2 * 0.35f) * WaveHeight;
        }

        public static void ApplyBuoyancy(Rigidbody rb, float buoyancyStrength = 24f, float waterDrag = 2.8f, float timeSeconds = -1f)
        {
            if (rb == null || rb.isKinematic) return;
            float t = timeSeconds >= 0f ? timeSeconds : Time.time;
            float surfaceY = SampleWaveHeight(rb.position, t);
            float depth = surfaceY - rb.position.y;
            if (depth > 0f)
            {
                float submergence = Mathf.Clamp(depth, 0f, 1.5f);
                rb.AddForce(Vector3.up * (buoyancyStrength * submergence * rb.mass), ForceMode.Force);
                rb.AddForce(-rb.linearVelocity * (waterDrag * submergence * rb.mass), ForceMode.Force);
            }
        }
    }
}
