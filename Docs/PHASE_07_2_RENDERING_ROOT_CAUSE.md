# PHASE 07.2 RENDERING & HUD ROOT CAUSE REPORT

1. **Camera Far Clip & Ocean Separation:** `Camera.main.farClipPlane` was `400f` while `BayOfBengal_Ocean` was placed at `X = +880m`, making the ocean completely invisible from Karaikadu Central (`0, 0`), and `Karaikadu_2km_BaseTerrain` (`2000m × 2000m`) extended underneath the sea.
2. **Missing OSM Coastline:** The initial `79.825..79.848` OSM bbox stopped west of the Bay of Bengal shoreline (`coastlineWays = 0`).
3. **Minimap Grid & HUD Overlap:** `KaraikaduWorldMapUI.DrawCircularMinimap()` drew a square background behind the radar, rendered a generic `80m` square grid without OSM road polylines, and drew duplicate Health/Energy bars at `Screen.height - 38..-19` directly overlapping `Phase05GameplayHUD`'s bottom-left `ControlsPanel` (`Screen.height - 50..-20`).
4. **Save / Spawn Vulnerability & Tutorial Pointing:** Legacy or out-of-bounds saves were clamped to `[-1000m, +1000m]` (landing on outer green terrain rather than recovering to the developed commercial street), and Tutorial Step 2 (`Sit on a roadside bench`) lacked automatic GPS pointing.
