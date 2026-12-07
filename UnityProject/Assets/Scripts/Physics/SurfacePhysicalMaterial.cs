// SurfacePhysicalMaterial.cs — POWER UNKNOWN V0.6.0 (Phase 06F)
// CSVS IT Tech — Reusable Environmental Surface Friction & Physics Profiles

using UnityEngine;

namespace CSVS.GodMode.Physics3D
{
    public enum SurfaceMaterialType
    {
        Asphalt,
        Concrete,
        Metal,
        Soil,
        Sand,
        Wood,
        Rubber,
        Glass,
        WetPavement,
        Ice
    }

    public class SurfacePhysicalMaterial : MonoBehaviour
    {
        [SerializeField] private SurfaceMaterialType surfaceType = SurfaceMaterialType.Asphalt;
        public SurfaceMaterialType SurfaceType => surfaceType;
        public float FrictionMultiplier { get; private set; } = 1.0f;

        private void Awake()
        {
            ApplyPhysicsMaterial(surfaceType);
        }

        public void ApplyPhysicsMaterial(SurfaceMaterialType type)
        {
            surfaceType = type;
            var (statFric, dynFric, bounce, moveMult) = type switch
            {
                SurfaceMaterialType.Asphalt     => (0.85f, 0.78f, 0.05f, 1.00f),
                SurfaceMaterialType.Concrete    => (0.82f, 0.75f, 0.05f, 1.00f),
                SurfaceMaterialType.Metal       => (0.55f, 0.45f, 0.15f, 0.95f),
                SurfaceMaterialType.Soil        => (0.72f, 0.65f, 0.02f, 0.92f),
                SurfaceMaterialType.Sand        => (0.65f, 0.58f, 0.01f, 0.85f),
                SurfaceMaterialType.Wood        => (0.68f, 0.60f, 0.10f, 0.98f),
                SurfaceMaterialType.Rubber      => (1.10f, 1.00f, 0.45f, 1.00f),
                SurfaceMaterialType.Glass       => (0.35f, 0.25f, 0.20f, 0.90f),
                SurfaceMaterialType.WetPavement => (0.45f, 0.35f, 0.05f, 0.92f),
                SurfaceMaterialType.Ice         => (0.08f, 0.05f, 0.05f, 0.75f),
                _                               => (0.80f, 0.75f, 0.05f, 1.00f),
            };
            FrictionMultiplier = moveMult;

            var col = GetComponent<Collider>();
            if (col != null)
            {
                var mat = new PhysicsMaterial($"PM_{type}")
                {
                    staticFriction = statFric,
                    dynamicFriction = dynFric,
                    bounciness = bounce,
                    frictionCombine = PhysicsMaterialCombine.Average
                };
                col.sharedMaterial = mat;
            }
        }
    }
}
