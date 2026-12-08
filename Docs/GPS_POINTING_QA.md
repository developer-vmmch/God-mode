# GPS POINTING QA (PHASE 07.2R)

- **Tutorial Bench Pointing:** `KaraikaduTutorialManager.cs` automatically locks `WorldNavigationService` to `Karaikadu_Bench_1` (`(-6.2, 0, 3.0)`, `"Roadside Bench"`) when Tutorial Step 2 (`2/12: Sit & Stand on a roadside bench`) is active and no custom waypoint is set.
- **Street-Level A*:** Routes over `1,220` nodes and `1,553` directed edges with `TraversedEdgeIds`, `CrossedBridgeEdgeIds`, off-route recalculation, and bilingual English+Tamil `KevinAISystem` alerts.
