# MINIMAP ARCHITECTURE (PHASE 07.1F)

- **Implementation:** `KaraikaduWorldMapUI.DrawCircularMinimap()` in `Assets/Scripts/UI/KaraikaduWorldMapUI.cs`.
- **Performance:** Uses the cached `512×512` theme `Texture2D` + `128×128` circular alpha mask (`_circleMaskTex`) rather than rendering a second 3D camera, keeping GPU cost minimal on Intel UHD Graphics 630.
- **Features:** Bottom-left circular radar (`152×152px`), North `N` badge, `N`-key North-Up / heading toggle, mode-based zoom (`Driving` `4.2x` vs `Walking` `5.5x`), Health & Energy bars directly beneath, and a **GPS NAVIGATION** turn-by-turn card to the right.
