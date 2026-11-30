# POWER UNKNOWN — GRAPHICS QUALITY STANDARDS
**Rendering Pipeline, Coastal Lighting & Shading Guide**  
**Pipeline:** Universal Render Pipeline (URP 17.0.3)  
**Target Hardware:** Intel UHD 630 / 720p 30 FPS Baseline to High-End Dedicated GPUs  

---

## 1. Visual Identity & Creative Direction

**POWER UNKNOWN** captures the distinct visual soul of **coastal Tamil Nadu and Puducherry (Karaikal)**. Rather than a sterile Western metropolis or a generic sci-fi city, the environment features:
- **Atmospheric Palette:** Warm tropical sunlight, maritime saline haze over the Bay of Bengal, vibrant temple gopuram pigments, weathered pastel plaster residential walls, and lush green coconut groves along the Arasalar river.
- **Lighting Dynamics:** Low-angle golden hours with long soft shadows, intense equatorial midday brightness, and moody pre-monsoon coastal overcast.

---

## 2. URP Post-Processing & Tonemapping

To prevent the flat "game engine look" while maintaining 30+ FPS on integrated graphics:

| Parameter | Baseline Configuration (UHD 630) | High Quality Configuration | Visual Impact |
| :--- | :--- | :--- | :--- |
| **Tonemapping** | Neutral | ACES Cinematic | Natural highlight roll-off without color clipping |
| **Color Adjustments** | Post Exposure: +0.2, Contrast: 12, Saturation: 8 | Contrast: 15, Saturation: 12 | Warm Indian coastal sun warmth |
| **Bloom** | Disabled (or Threshold 1.5, Scatter 0.3) | Threshold 1.0, Intensity 0.4 | Subtle glow on Mehazode plasma and street lights |
| **Ambient Occlusion** | Screen Space AO (Low, 2 samples) | GTAO (Ground Truth Ambient Occlusion) | Grounding buildings and vehicles to the pavement |
| **Shadow Quality** | Hard Shadows, 1 Cascades (50m) | Soft Shadows, 4 Cascades (150m) | Eliminates harsh aliased shadow edges |
| **Anti-Aliasing** | FXAA | SMAA / TAA | Crisp geometric contours on building edges |

---

## 3. Shader Standards & Material Rules

1. **URP Lit Standard (PBR):**
   * All structures and vehicles use standard Metallic-Roughness workflows.
   * Textures packed as: **R** = Metallic, **G** = Occlusion, **B** = Detail Mask, **A** = Smoothness.
2. **Coastal Ocean & Canal Water Shader:**
   * Utilizes depth-based color absorption (shallow turquoise `#1DE9B6` fading to deep naval blue `#0D47A1`).
   * Gerstner wave displacement for natural coastal swell along Karaikadu Beach.
   * Real-time planar reflection fallback to baked cubemap on integrated graphics.
3. **Pavement & Ground Decals:**
   * URP Decal Projector used for seismic ground cracks (Strength Hero Raj), oil spills, and tyre skid marks, avoiding expensive mesh geometry modifications.
