# POWER UNKNOWN — CHARACTER GROUNDING RUNTIME QA (PHASE 05B.1)
- **Active & Inactive Grounding:** `CentralizedPlayerController.Update()` keeps inactive characters grounded via gravity and adds out-of-bounds recovery (`y < -25f` → last validated grounded position).
- **Prefab & IK Alignment:** `CharacterModelImporter.cs` sets `skinWidth = 0.02f`, `center.y = height * 0.5f + skinWidth`, and aligns `Model.localPosition.y` to mesh bounds. `CharacterAnimationController.SolveFootIK()` returns `hit.point.y - transform.position.y`.
- **Verified:** PlayMode `Phase05BGameplayAndGroundingTests` (`|y| < 0.06m` for all 3 heroes before/after switching) and live `Phase05B1_Karaikadu_Officer.png`.
