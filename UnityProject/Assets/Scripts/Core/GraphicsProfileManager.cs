// GraphicsProfileManager.cs — POWER UNKNOWN V0.6.1 (Phase 06.1I I4)
// CSVS IT Tech — LOW / MEDIUM / HIGH Graphics Profiles for Intel UHD 630 & PC Hardware.

using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace CSVS.GodMode.Core
{
    public enum GraphicsQualityProfile { Low, Medium, High }

    public static class GraphicsProfileManager
    {
        public static GraphicsQualityProfile CurrentProfile { get; private set; } = GraphicsQualityProfile.Low;

        public static void ApplyProfile(GraphicsQualityProfile profile)
        {
            CurrentProfile = profile;
            var urp = QualitySettings.renderPipeline as UniversalRenderPipelineAsset;

            switch (profile)
            {
                case GraphicsQualityProfile.Low:
                    QualitySettings.vSyncCount = 0;
                    QualitySettings.shadowDistance = 35f;
                    QualitySettings.anisotropicFiltering = AnisotropicFiltering.Disable;
                    if (urp != null) { urp.renderScale = 1.0f; urp.msaaSampleCount = 1; }
                    break;
                case GraphicsQualityProfile.Medium:
                    QualitySettings.vSyncCount = 0;
                    QualitySettings.shadowDistance = 55f;
                    QualitySettings.anisotropicFiltering = AnisotropicFiltering.Enable;
                    if (urp != null) { urp.renderScale = 1.0f; urp.msaaSampleCount = 2; }
                    break;
                case GraphicsQualityProfile.High:
                    QualitySettings.vSyncCount = 0;
                    QualitySettings.shadowDistance = 85f;
                    QualitySettings.anisotropicFiltering = AnisotropicFiltering.ForceEnable;
                    if (urp != null) { urp.renderScale = 1.0f; urp.msaaSampleCount = 4; }
                    break;
            }
        }
    }
}
