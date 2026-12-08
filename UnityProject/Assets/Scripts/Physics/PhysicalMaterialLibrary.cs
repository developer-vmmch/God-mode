using System.Collections.Generic;
using UnityEngine;

namespace CSVS.GodMode.Physics3D
{
    public enum Phase09SurfaceType
    {
        Asphalt,
        Concrete,
        Metal,
        Wood,
        Glass,
        Rubber,
        DrySand,
        WetSand,
        Soil,
        Grass,
        WetPavement,
        Ice
    }

    public struct SurfacePhysicsProfile
    {
        public float StaticFriction;
        public float DynamicFriction;
        public float Restitution;
        public float FootstepGain;
    }

    /// <summary>
    /// Shared Phase 09D physical material library providing plausible gameplay
    /// friction, restitution, and cached Unity PhysicsMaterial instances.
    /// </summary>
    public static class PhysicalMaterialLibrary
    {
        private static readonly Dictionary<Phase09SurfaceType, SurfacePhysicsProfile> Profiles =
            new Dictionary<Phase09SurfaceType, SurfacePhysicsProfile>
            {
                { Phase09SurfaceType.Asphalt,     new SurfacePhysicsProfile { StaticFriction = 0.78f, DynamicFriction = 0.72f, Restitution = 0.05f, FootstepGain = 0.90f } },
                { Phase09SurfaceType.Concrete,    new SurfacePhysicsProfile { StaticFriction = 0.75f, DynamicFriction = 0.68f, Restitution = 0.08f, FootstepGain = 0.95f } },
                { Phase09SurfaceType.Metal,       new SurfacePhysicsProfile { StaticFriction = 0.55f, DynamicFriction = 0.45f, Restitution = 0.25f, FootstepGain = 1.00f } },
                { Phase09SurfaceType.Wood,        new SurfacePhysicsProfile { StaticFriction = 0.62f, DynamicFriction = 0.54f, Restitution = 0.14f, FootstepGain = 0.85f } },
                { Phase09SurfaceType.Glass,       new SurfacePhysicsProfile { StaticFriction = 0.40f, DynamicFriction = 0.30f, Restitution = 0.20f, FootstepGain = 0.80f } },
                { Phase09SurfaceType.Rubber,      new SurfacePhysicsProfile { StaticFriction = 0.92f, DynamicFriction = 0.88f, Restitution = 0.45f, FootstepGain = 0.65f } },
                { Phase09SurfaceType.DrySand,     new SurfacePhysicsProfile { StaticFriction = 0.68f, DynamicFriction = 0.60f, Restitution = 0.02f, FootstepGain = 0.60f } },
                { Phase09SurfaceType.WetSand,     new SurfacePhysicsProfile { StaticFriction = 0.58f, DynamicFriction = 0.50f, Restitution = 0.02f, FootstepGain = 0.70f } },
                { Phase09SurfaceType.Soil,        new SurfacePhysicsProfile { StaticFriction = 0.65f, DynamicFriction = 0.58f, Restitution = 0.03f, FootstepGain = 0.65f } },
                { Phase09SurfaceType.Grass,       new SurfacePhysicsProfile { StaticFriction = 0.60f, DynamicFriction = 0.52f, Restitution = 0.04f, FootstepGain = 0.55f } },
                { Phase09SurfaceType.WetPavement, new SurfacePhysicsProfile { StaticFriction = 0.44f, DynamicFriction = 0.38f, Restitution = 0.05f, FootstepGain = 0.95f } },
                { Phase09SurfaceType.Ice,         new SurfacePhysicsProfile { StaticFriction = 0.10f, DynamicFriction = 0.06f, Restitution = 0.08f, FootstepGain = 0.75f } },
            };

        private static readonly Dictionary<Phase09SurfaceType, PhysicsMaterial> CachedMaterials =
            new Dictionary<Phase09SurfaceType, PhysicsMaterial>();

        public static SurfacePhysicsProfile GetProfile(Phase09SurfaceType type)
        {
            return Profiles.TryGetValue(type, out var p) ? p : Profiles[Phase09SurfaceType.Concrete];
        }

        public static PhysicsMaterial GetOrCreateMaterial(Phase09SurfaceType type)
        {
            if (CachedMaterials.TryGetValue(type, out var mat) && mat != null)
                return mat;

            var p = GetProfile(type);
            mat = new PhysicsMaterial($"PM_{type}")
            {
                staticFriction = p.StaticFriction,
                dynamicFriction = p.DynamicFriction,
                bounciness = p.Restitution,
                frictionCombine = PhysicsMaterialCombine.Average,
                bounceCombine = PhysicsMaterialCombine.Average
            };
            CachedMaterials[type] = mat;
            return mat;
        }
    }
}
