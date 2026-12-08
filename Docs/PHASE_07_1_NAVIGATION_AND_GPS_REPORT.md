# POWER UNKNOWN — PHASE 07.1 NAVIGATION & GPS REPORT

## 1. `KaraikaduMapData` (`Assets/Scripts/Navigation/KaraikaduMapData.cs`)
- Loads `Resources/KaraikaduMapData.json` with automatic fallback dataset safety.
- Provides `WorldToMap(Vector3)`, `MapToWorld(Vector2)`, `IsInsidePlayableWorld(Vector3)`, `GetNode(string)`, `GetNeighbors(string)`, `GetLandmark(string)`, and `FindNearestNode(Vector3, bool requireMehazodePassable)`.

## 2. `WorldNavigationService` (`Assets/Scripts/Navigation/WorldNavigationService.cs`)
- **Offline A* Pathfinding:** Computes shortest connected road/bridge routes across Karaikadu, including Arasalar River bridge crossings.
- **Navigation Profiles:** `Walking`, `Driving`, `PoliceArmor`, `Mehazode` (provisional `6.2m` clearance filtering), and `WaterGirl` (coastal preference).
- **Safety & Validation:** Rejects `NaN`/`Infinity` and out-of-bounds destinations cleanly without corrupting active routes.
- **Dynamic Updates:** Tracks `DistanceRemaining`, `EstimatedTimeSeconds`, `CurrentInstruction` (turn-by-turn), `IsOffRoute` (auto-recalculates when >45m off polyline), and `HasArrived` (<=12m threshold).
- **Bilingual Kevin AI Alerts:** Emits English + Tamil notifications via `KevinAISystem.Instance?.Notify(...)` on route lock, out-of-bounds warning, off-route recalculation, and arrival.

## 3. Save & Load Persistence (`Assets/Scripts/Core/OpenWorldSaveSystem.cs`)
- Extended `KaraikaduSaveData` with `hasCustomWaypoint`, `waypointX`, and `waypointZ`.
- `SaveGame` / `LoadGame` (`F9` / `F10`) persist and restore active GPS waypoints cleanly.
