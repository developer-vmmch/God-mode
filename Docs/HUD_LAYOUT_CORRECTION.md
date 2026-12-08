# HUD LAYOUT CORRECTION (PHASE 07.2R)

- **Removed Duplicate Bars:** Removed the duplicate Health & Energy bars previously drawn beneath the circular minimap in `KaraikaduWorldMapUI.DrawCircularMinimap()` (Health & Energy remain cleanly anchored in `Phase05GameplayHUD`'s Top-Left `StatusPanel`).
- **Overlap Fix:** Positioned the `148×148` circular minimap at `(20, Screen.height - 212)`, cleanly above `Phase05GameplayHUD`'s bottom-left `ControlsPanel` (`y = 20..50` from bottom), eliminating overlap at `1280×720`, `1366×768`, and `1920×1080`.
