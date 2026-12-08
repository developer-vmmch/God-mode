# MAP AND GPS RUNTIME VERIFICATION (PHASE 08.1)

- **Full-Screen Map:** 3 themes (`CoastalTerrain` default, `MidnightTactical`, `ClassicOpenWorld`) baking `643` OSM road polylines and `238` building footprints (`KaraikaduWorldMapUI.cs`).
- **Circular Minimap:** True `128×128` circularly clipped radar texture positioned cleanly above bottom-left `ControlsPanel` (`zero` HUD overlap).
- **A* GPS:** `1,220` nodes, `1,553` directed edges, `TraversedEdgeIds` & `CrossedBridgeEdgeIds`, off-route recalculation, and Tutorial Step 2 auto-pointing to `Karaikadu_Bench_1`.
