# POWER UNKNOWN — PHASE 07.1 WORLD MAP & MINIMAP REPORT

## 1. Full-Screen 3-Theme World Map (`Assets/Scripts/UI/KaraikaduWorldMapUI.cs`)
- **Toggle:** `M` key opens/closes the full-screen interactive map (`Esc` also closes).
- **Input Isolation:** Opening the map switches `GameInputManager.CurrentContext` to `InputContext.Menu` (`IsInputLocked == true`), preventing accidental movement, aiming, or combat inputs while interacting with the map; closing restores the previous context.
- **Three Visual Themes:**
  1. **Coastal Terrain** *(Default)* — Warm coastal sand, verdant Karaikal greenery, Bay of Bengal azure ocean, and Arasalar River.
  2. **Midnight Tactical** — Deep navy/charcoal tactical grid with high-contrast roads and cyan-blue water.
  3. **Classic Open World** — Desaturated olive/tan landmass with slate ocean and clean street grid.
- **Interactive Controls:**
  - `LMB`: Set custom GPS waypoint at clicked world coordinate.
  - `RMB`: Clear active waypoint.
  - `Mouse Wheel`: Zoom (`0.6x` – `4.0x`).
  - `Middle-Drag` / `WASD` / `Arrow Keys`: Pan map.
  - `Tab`: Cycle marker filter (`All`, `Landmarks`, `HeroesAndVehicles`, `MissionsAndServices`).
  - Search Box: Filter landmarks by name or category.
  - `Home`: Recenter and reset zoom.

## 2. Live Circular Bottom-Left Minimap & GPS Card
- Circular radar anchored in the bottom-left corner with Health & Energy bars directly beneath.
- Mode-based zoom (`Driving` vs `Walking`), `N` North indicator, heading/North-Up toggle (`N` key), and cyan player marker.
- Displays a **GPS NAVIGATION** turn-by-turn card to the right of the radar whenever a route is active.
