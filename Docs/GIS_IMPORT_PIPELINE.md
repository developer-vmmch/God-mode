# GIS IMPORT PIPELINE (PHASE 07.1B)

- **Generator Script:** `Tools/GIS/generate_karaikadu_map_data.py` (executed via Blender 4.5.16 LTS Python).
- **Output Artifact:** `UnityProject/Assets/Resources/KaraikaduMapData.json` (`18` nodes, `23` bidirectional edges, `14` landmarks, `arasalarRiver`, `coastline`).
- **Runtime Operation:** `KaraikaduMapData.cs` loads `Resources/KaraikaduMapData.json` offline at startup with zero network dependencies.
