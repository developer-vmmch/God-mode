# PROFESSIONAL MAP UI REPORT (PHASE 07.2E)

- **Component:** `UnityProject/Assets/Scripts/UI/KaraikaduWorldMapUI.cs`
- **Features:**
  - Full-screen map (`M` / `Esc`) with `InputContext.Menu` isolation.
  - 3 themes: **Coastal Terrain** (default), **Midnight Tactical**, **Classic Open World**.
  - Renders `410` real OSM road polylines with hierarchy widths, `114` building footprints, Arasalar River, Bay of Bengal coastline, and `implemented` vs `(Planned)` landmark labels.
  - Cursor-relative zoom (`ZoomAtNormalizedPoint`, `0.6x–6.0x`), pan (`Middle-Drag`/`WASD`/Arrows), `Home` recenter, `Tab` marker filter, and search box.
