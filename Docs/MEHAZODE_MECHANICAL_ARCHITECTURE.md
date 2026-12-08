# MEHAZODE MECHANICAL ARCHITECTURE (PHASE 05E)

- **Blender Asset (`Tools/Blender/generate_mehazode_pz01.py` -> `Mehazode_PZ01.fbx`):**
  - Articulated ~`6.2m` heavy mech hierarchy (`Mehazode_Pelvis`, `Mehazode_Torso`, `Mehazode_ChestHood`, `Mehazode_Core`, `Mehazode_BackThrusters`, `Mehazode_Head`, `Mehazode_Visor`, `Mehazode_Shoulder_L/R`, `Mehazode_UpperArm_L/R`, `Mehazode_Forearm_L/R`, `Mehazode_Hand_L/R`, `Mehazode_Thigh_L/R`, `Mehazode_Shin_L/R`, `Mehazode_Foot_L/R`).
- **Clearance & Collider Management (`OfficerMehazodeController.cs`):**
  - `HasMehazodeClearance()` checks `Physics.SphereCast` (`5.2m` upward) before transforming so Mehazode never deploys inside occupied buildings.
  - Expands `CharacterController` (`height = 6.0f`, `radius = 1.05f`, `center = (0, 3.02, 0)`) and scales `ImprovedCameraController` distance to `11.5m`.
