# FOOT CONTACT VERIFICATION

**Project:** POWER UNKNOWN (CSVS IT Tech)

## Grounding & Foot IK Calibration
- **Prefab Pivot Grounding (`CharacterModelImporter.cs`):** Computes exact 8-corner world-space AABB `minY` during prefab assembly so character root transforms sit at `y = 0` without sinking or hovering.
- **Runtime Foot Sole Offset (`CharacterAnimationController.cs`):** `footSoleOffset = 0.092f` combined with `SolveFootIK` keeps boot soles flush against the road surface.
- **Visual Verification:** Inspected `Phase06_Karaikadu_Officer.png`, `Phase06_Karaikadu_Raj.png`, and `Phase06_Karaikadu_WaterGirl.png`; all 3 characters stand cleanly on top of the Karaikadu asphalt.
