# GEOGRAPHIC FEATURE STATISTICS (PHASE 07.2J AUDIT)

| Category | Source OSM Count | Derived Unity Count | Notes |
|---|---|---|---|
| Total OSM Nodes | 2,682 | 778 graph vertices | Intersection-split road graph |
| Highway Polylines | 410 | 410 | Preserved with `width`, `roadClass`, `bridge` |
| Graph Edges | — | 957 | Directed/one-way, pedestrian/vehicle/mehazode flags |
| Building Footprints | 114 | 114 | Projected `(x, z, w, d)` bounding footprints |
| Waterways | 22 | 22 (`arasalarRiver` primary) | Real OSM waterways |
| Railways | 7 | 7 | Projected railway ways |
| Landuse / Leisure | 16 | — | Parsed in `parsed_karaikal_osm.json` |
| OSM Named Landmarks | 56 | 44 inside `2km × 2km` + 5 story | `implemented: true` only for 5 built locations |
| Invalid Geometries | 0 | 0 | Verified during import |
| Connected Components | — | 9 | Disconnected footways/service lanes handled cleanly |
