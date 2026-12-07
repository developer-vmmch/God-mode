// Phase05BGraphicsProfiles.cs — POWER UNKNOWN V0.5.0 (Phase 05B.1)
// CSVS IT Tech — LOW / MEDIUM / HIGH Graphics Quality Profiles for Intel UHD 630 & Higher GPUs

using UnityEngine;

namespace CSVS.GodMode.Settings
{
    public enum GraphicsProfileTier
    {
        Low = 0,
        Medium = 1,
        High = 2
    }

    public static class Phase05BGraphicsProfiles
    {
        public static GraphicsProfileTier CurrentTier { get; private set; } = GraphicsProfileTier.Low;

        public static void ApplyProfile(GraphicsProfileTier tier)
        {
            CurrentTier = tier;
            switch (tier)
            {
                case GraphicsProfileTier.Low:
                    QualitySettings.SetQualityLevel(0, true);
                    QualitySettings.shadows = ShadowQuality.HardOnly;
                    QualitySettings.shadowDistance = 35f;
                    QualitySettings.lodBias = 0.85f;
                    QualitySettings.vSyncCount = 0;
                    Application.targetFrameRate = 60;
                    break;

                case GraphicsProfileTier.Medium:
                    QualitySettings.SetQualityLevel(Mathf.Min(1, QualitySettings.names.Length - 1), true);
                    QualitySettings.shadows = ShadowQuality.All;
                    QualitySettings.shadowDistance = 65f;
                    QualitySettings.lodBias = 1.15f;
                    QualitySettings.vSyncCount = 0;
                    Application.targetFrameRate = 60;
                    break;

                case GraphicsProfileTier.High:
                    QualitySettings.SetQualityLevel(Mathf.Min(2, QualitySettings.names.Length - 1), true);
                    QualitySettings.shadows = ShadowQuality.All;
                    QualitySettings.shadowDistance = 110f;
                    QualitySettings.lodBias = 1.6f;
                    QualitySettings.vSyncCount = 1;
                    Application.targetFrameRate = -1;
                    break;
            }
        }
    }
}
