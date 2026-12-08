# ROAD NETWORK TOPOLOGY REPORT (PHASE 07.2B & 07.2F)

- **Generator:** `Tools/GIS/build_road_navigation_graph.py`
- **Topology:** `778` nodes, `957` edges, `9` connected components.
- **Edge Attributes:** `id`, `from`, `to`, `oneway`, `roadClass`, `width` (`2.0m–14.0m`), `lengthMetres`, `bridge`, `pedestrian`, `vehicle`, `mehazode` (`width >= 8.0m`).
- **Verification:** `WorldNavigationService` tracks `TraversedEdgeIds` and `CrossedBridgeEdgeIds` and rejects disconnected components without faking straight-line routes.
