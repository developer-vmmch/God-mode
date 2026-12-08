# STREET-LEVEL GPS VERIFICATION (PHASE 07.2F)

- **Service:** `UnityProject/Assets/Scripts/Navigation/WorldNavigationService.cs`
- **Capabilities:**
  - Routes over `778` OSM nodes / `957` directed edges with `oneway`, `vehicle`, `pedestrian`, and `mehazode` (`width >= 8.0m`) constraints.
  - Exposes `TraversedEdgeIds` and `CrossedBridgeEdgeIds`.
  - Rejects `NaN`/`Infinity`, out-of-bounds destinations, and disconnected road components without faking straight-line routes.
  - Auto-recalculates when off-route (`> 45m`) and triggers bilingual English + Tamil `KevinAISystem` alerts.
