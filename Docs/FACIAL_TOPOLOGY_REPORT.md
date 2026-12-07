# FACIAL TOPOLOGY REPORT

**Project:** POWER UNKNOWN (CSVS IT Tech)

## Topology & Export Pipeline
- **Generator:** `Tools/Blender/add_mpfb_facial_rig_and_blendshapes.py`
- **Pipeline Fix:** Earlier MPFB exports risked either exporting `HelperGeometry` skirts or stripping shape keys when `use_mesh_modifiers=True`. Phase 06B clears MPFB macro shape keys, deletes `HelperGeometry` and `Delete.*` masked vertices directly in `bmesh` (plus `z < 1.05` under-pants body vertices on Raj), and exports FBX with `use_mesh_modifiers=False`.
- **Resulting Body Vertex Counts:**
  - `OfficerLourduraj.fbx`: `7,840` body vertices
  - `StrengthHeroRaj.fbx`: `5,020` body vertices
  - `WaterGirl.fbx`: `9,190` body vertices
