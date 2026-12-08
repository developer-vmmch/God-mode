# BUILDING FOOTPRINT PIPELINE (PHASE 07.2B & 07.2D)

- **Source:** `114` real OpenStreetMap building ways imported in `Tools/GIS/import_karaikal_osm.py` and projected to UTM 44N local `(x, z, w, d)` footprints in `Tools/GIS/build_world_geometry.py`.
- **Map & Snapping Integration:** `KaraikaduWorldMapUI` renders all `114` building footprints on the full-screen map; `KaraikaduMapData.IsPointInsideBuilding(Vector3)` prevents GPS route endpoints from snapping inside building footprints.
- **3D Budget:** Core playable districts use Blender 4.5 modular FBXs (`Karaikadu_PoliceHQ.fbx`, `Karaikadu_ResidentialVilla.fbx`, `Karaikadu_ApartmentBlock.fbx`, `Karaikadu_Warehouse.fbx`) to stay within Intel UHD 630 frame budgets.
