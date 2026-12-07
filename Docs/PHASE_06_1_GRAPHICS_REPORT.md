# PHASE 06.1 GRAPHICS REPORT (PHASE 06.1H–I)

- **PBR Character Materials:**
  - `T_Officer_Skin_Diffuse.png`, `T_Raj_Skin_Diffuse.png`, `T_WaterGirl_Skin_Diffuse.png` (`512x512`) + `T_Human_Skin_Normal.png` (`512x512`, `NormalMap`) with `_Smoothness = 0.36f`.
  - MPFB-aligned eye textures `T_Eye_Brown.png` (`1024x1024`) and `T_Eye_Azure.png` (`1024x1024`) with `_Smoothness = 0.85f`.
  - Stubble/beard shader `M_*_Beard.mat` (`_Smoothness = 0.22f`).
- **Graphics Profiles (`GraphicsProfileManager.cs`):** `Low` (shadow `35m`, MSAA `1x`), `Medium` (shadow `55m`, MSAA `2x`), `High` (shadow `85m`, MSAA `4x`) selectable via the `Esc` Pause Menu.
- **Procedural Audio (`ProceduralGameAudio.cs`):** Zero-cost synthesized SFX for footsteps, melee, fictional blaster, and reload.
