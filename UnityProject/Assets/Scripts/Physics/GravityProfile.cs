// GravityProfile.cs — POWER UNKNOWN V0.5.0 (Phase 05B.2)
// CSVS IT Tech — Reusable 3D Gravity Profile Configuration

using System;
using UnityEngine;

namespace CSVS.GodMode.Physics3D
{
    public enum GravityMode
    {
        Normal,
        Reduced,
        Zero,
        Increased,
        Inverted,
        Directional
    }

    public enum GravityMovementState
    {
        Grounded,
        Jumping,
        Falling,
        Hovering,
        Flying,
        GravityAffected,
        Landing
    }

    [Serializable]
    public struct GravityProfile
    {
        public GravityMode Mode;
        public float GravityMultiplier;
        public Vector3 GravityDirection;
        public float LinearDamping;
        public bool AllowOrientationAlign;

        public static GravityProfile CreateNormal() => new GravityProfile
        {
            Mode = GravityMode.Normal,
            GravityMultiplier = 1.0f,
            GravityDirection = Vector3.down,
            LinearDamping = 0.0f,
            AllowOrientationAlign = false
        };

        public static GravityProfile CreateReduced(float multiplier = 0.35f) => new GravityProfile
        {
            Mode = GravityMode.Reduced,
            GravityMultiplier = Mathf.Clamp(multiplier, 0.05f, 0.99f),
            GravityDirection = Vector3.down,
            LinearDamping = 0.2f,
            AllowOrientationAlign = false
        };

        public static GravityProfile CreateZero() => new GravityProfile
        {
            Mode = GravityMode.Zero,
            GravityMultiplier = 0.0f,
            GravityDirection = Vector3.down,
            LinearDamping = 1.2f,
            AllowOrientationAlign = false
        };

        public static GravityProfile CreateIncreased(float multiplier = 1.8f) => new GravityProfile
        {
            Mode = GravityMode.Increased,
            GravityMultiplier = Mathf.Clamp(multiplier, 1.01f, 4.0f),
            GravityDirection = Vector3.down,
            LinearDamping = 0.0f,
            AllowOrientationAlign = false
        };

        public static GravityProfile CreateDirectional(Vector3 direction, float multiplier = 1.0f, bool alignOrientation = false) => new GravityProfile
        {
            Mode = GravityMode.Directional,
            GravityMultiplier = Mathf.Max(0f, multiplier),
            GravityDirection = direction.sqrMagnitude > 0.0001f ? direction.normalized : Vector3.down,
            LinearDamping = 0.1f,
            AllowOrientationAlign = alignOrientation
        };

        public Vector3 GetGravityAcceleration(float baseMagnitude = 19.62f)
        {
            Vector3 dir = GravityDirection.sqrMagnitude > 0.0001f ? GravityDirection.normalized : Vector3.down;
            if (Mode == GravityMode.Inverted)
                dir = -dir;
            return dir * (baseMagnitude * GravityMultiplier);
        }
    }
}
