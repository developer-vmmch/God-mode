# POWER UNKNOWN — HYBRID LANGUAGE ARCHITECTURE (PHASE 05B.2)

- **C# (Unity 6 Gameplay & Architecture):** `CentralizedPlayerController`, `ImprovedCameraController`, `GameInputManager`, `CharacterSwitchManager`, `Phase05GameplayHUD`, `Phase05BGraphicsProfiles`, and `GravityService`/`GravityReceiver`/`GravityVolume`.
- **Python (Blender 4.5.16 + MPFB 2.0.18 Automation):** `generate_officer_lourduraj_mpfb.py`, `generate_strength_hero_raj_mpfb.py`, `generate_water_girl_mpfb.py`, `generate_police_armor_mpfb.py`, `generate_karaikadu_environment_modules.py` (procedural UV-mapped buildings & curved palm variations with `bake_space_transform=True`).
- **HLSL (URP 17.0.3 Shaders):** `URP_Karaikadu_Water.shader` (dual-ripple normal synthesis + Fresnel reflection) and `URP_Karaikadu_FoliageWind.shader` (vertex breeze animation).
- **C++ / Burst Evaluation:** Deferred until profiling identifies a genuine CPU bottleneck (current 60s sustained frame time is `17.16 ms` / `58.3 FPS` on Intel UHD Graphics 630).
