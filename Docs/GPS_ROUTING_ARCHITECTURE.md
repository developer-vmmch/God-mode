# GPS ROUTING ARCHITECTURE (PHASE 07.1G)

- **Service:** `WorldNavigationService.cs` (`Assets/Scripts/Navigation/WorldNavigationService.cs`).
- **Algorithm:** Offline A* (`RunAStar`) with Euclidean heuristic over `KaraikaduMapData` graph.
- **Profiles:** `Walking`, `Driving` (`0.85x` Main/Bridge cost), `PoliceArmor`, `Mehazode` (`mehazode == true` clearance filter), `WaterGirl` (`0.80x` Coastal cost).
- **Dynamic Behavior:** Off-route detection (`> 45m` from polyline, `2.0s` cooldown recalculation), arrival detection (`<= 12m`), invalid/out-of-bounds rejection, and bilingual English+Tamil `KevinAISystem` alerts.
