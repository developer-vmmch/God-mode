# POWER UNKNOWN — PHASE 07.1 MASTER PLAN

**Project:** POWER UNKNOWN (CSVS IT Tech)  
**Universe:** Karaikadu, 2040 (inspired by Karaikal, Puducherry, India)  
**Phase:** 07.1A–07.1J (Real Geography, 2km × 2km Open World, 3-Theme World Map, Circular Minimap, Offline A* GPS)  
**Target Build:** `D:\Development\CSVS-GodMode\Builds\Windows_Phase07_1\PowerUnknown.exe`

## Subphase Breakdown
- **07.1A–07.1B:** Karaikal geographical research & offline Python GIS pipeline (`Tools/GIS/generate_karaikadu_map_data.py` -> `KaraikaduMapData.json`).
- **07.1C–07.1D:** `2km × 2km` playable Karaikadu (`5km × 5km` expansion-ready), Arasalar River (`Z = -220m`), Central & Coastal bridges, Bay of Bengal coastline, and `WorldChunkStreamer` (`320m` / `420m`).
- **07.1E–07.1F:** `KaraikaduWorldMapUI` full-screen 3-theme map (`CoastalTerrain` default, `MidnightTactical`, `ClassicOpenWorld`) + live circular bottom-left minimap.
- **07.1G–07.1H:** `WorldNavigationService` offline A* routing, `LMB`/`RMB` waypoints, marker filters, landmark search, and `OpenWorldSaveSystem` waypoint persistence.
- **07.1I–07.1J:** Kevin AI bilingual alerts, `Phase071ComprehensiveTests` (`120/120` total passing), 3× 120s benchmarks (`59.8 / 59.9 / 59.9 Avg FPS`), `SHA256_MANIFEST.txt`, and documentation.
