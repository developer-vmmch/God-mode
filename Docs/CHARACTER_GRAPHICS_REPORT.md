# CHARACTER GRAPHICS & PRESENTATION REPORT
**Pipeline:** URP 17.0.3 (Unity 6 LTS) & Blender 4.5 EEVEE-Next Studio Verification  

## 1. Material & Shader Standards
- **Skin:** Principled BSDF / URP Lit with `Metallic = 0.0`, `Roughness = 0.45–0.52` (eliminating plastic specular highlights).
- **Fabrics (Uniforms, Suits):** `Roughness = 0.60–0.72`, low metallic (`0.02–0.10`).
- **Armors & Metals (Police Armor, Raj Gold, Silver Trim):** `Metallic = 0.78–0.92`, `Roughness = 0.20–0.25`.
- **Controlled Emissives:** Cyan Police Armor Arc Core (`3.5` intensity), Raj Amber Bands (`2.2` intensity), Water Girl Cyan Core (`1.2` intensity) — tuned to avoid excessive bloom washout.

## 2. Presentation & Lighting Verification
- `CharacterPresentationManager.cs` provides Neutral Daylight (`50°` sun, warm white) and Cinematic Evening (`18°` coastal sunset, cool ambient fill) inspection modes (`L` key toggle), plus `F1–F4` view presets.
- Studio multi-angle renders captured in `UnityProject/Assets/Art/Screenshots/`.
