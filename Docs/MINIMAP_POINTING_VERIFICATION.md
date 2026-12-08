# MINIMAP & POINTING VERIFICATION (PHASE 07.2F)

- **Minimap:** Bottom-left circular radar (`152×152px`) in `KaraikaduWorldMapUI.cs` with Health & Energy bars, North `N` badge, `N`-key North-Up toggle, mode-based zoom (`Driving` vs `Walking`), and **GPS NAVIGATION** turn-by-turn card.
- **Performance:** Uses cached `512×512` theme textures + `128×128` circular mask rather than a second 3D camera, preserving ~60 FPS on Intel UHD Graphics 630.
