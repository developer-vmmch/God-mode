# FOOT CONTACT METRICS (PHASE 06.1B)

- **Prefab Root Grounding (`CharacterModelImporter.cs`):** 8-corner world-space AABB `minY` offset places all 3 hero prefabs flush at `y = 0.005m`.
- **Runtime Foot IK (`CharacterAnimationController.cs`):** `footSoleOffset = 0.092f`, `SolveFootIK` downward raycast (`0.45f`), pelvis drop clamp (`-0.80f..0.02f` supporting crouch/sit/prone), and `SupportFoot` detection (`HumanBiomechanicsController.cs`).
- **Visual Check:** Confirmed grounded shoes on asphalt/floor in `Phase061_Karaikadu_Street.png` and `Phase061_CombatControlsLab.png`.
