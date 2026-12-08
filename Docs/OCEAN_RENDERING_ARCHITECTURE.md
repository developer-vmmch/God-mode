# OCEAN RENDERING ARCHITECTURE (PHASE 07.2R)

- **Shader:** `UnityProject/Assets/Shaders/KaraikaduOceanURP.shader` (`PowerUnknown/KaraikaduOceanURP`).
- **Features:** Multi-directional vertex wave displacement (`_WaveSpeed`, `_WaveHeight`, `_WaveFreq`), animated wave normals, shallow-to-deep Bay of Bengal color gradient, Fresnel sky reflection, directional sun specular highlight, and animated shoreline foam (`_ShoreX = 280.0`).
- **Performance:** Single-pass URP Forward transparent shader on a `48×48` subdivided mesh (zero HDRP dependency, Intel UHD 630 friendly).
