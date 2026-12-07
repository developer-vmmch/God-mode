# POWER UNKNOWN — HLSL SHADER PIPELINE (PHASE 05B.2)
- **`UnityProject/Assets/Art/Shaders/URP_Karaikadu_Water.shader`:** Custom URP HLSL transparent water shader featuring procedural dual-ripple normal synthesis, Fresnel sky reflection, vertex wave displacement, and cyan/deep-blue gradient — zero fluid simulation overhead for Intel UHD 630.
- **`UnityProject/Assets/Art/Shaders/URP_Karaikadu_FoliageWind.shader`:** Custom URP HLSL vertex-wind shader for tropical palm fronds with main-light diffuse shading and `URP Lit` fallback.
- **Verification:** Both shaders verified supported & non-error in `Phase05B2GravityAndScaleTests.CustomHLSLShaders_AndGraphicsProfiles_AreValid` and rendered live in `Phase05B2_Karaikadu_Officer.png` / `Raj.png`.
