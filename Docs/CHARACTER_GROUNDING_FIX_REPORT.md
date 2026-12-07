# POWER UNKNOWN — CHARACTER GROUNDING FIX REPORT (PHASE 05B)

## Root Causes Identified
1. **`CharacterController.skinWidth` Uncompensated:** `CharacterModelImporter.cs` set `cc.center.y = height * 0.5f` while `cc.skinWidth` defaulted to `0.08f`, pushing every character root up by `+0.08m` above `y = 0`.
2. **Foot IK Pelvis Lift Bug:** `CharacterAnimationController.SolveFootIK()` returned `targetPos.y - transform.position.y` (which included `footSoleOffset = 0.08f`), causing `OnAnimatorIK()` to lift `_animator.bodyPosition.y` up by `+0.08m` on flat ground.
3. **Inactive Characters Skipped Gravity:** `CentralizedPlayerController.Update()` returned early for inactive characters, leaving them floating at spawn height (`0.1m`).
4. **Character Switch Spawn Teleportation:** `CharacterAIController.characterID` was unassigned on prefabs (`0` on all 3), and `CharacterSwitchManager.Start()` did not sync runtime states to scene spawn positions, causing Raj to teleport onto `Curb_Pavement` (`y = 0.25m`) on switch.

## Implemented Fixes
- `CharacterModelImporter.cs`: Set `cc.skinWidth = 0.02f`, `cc.center.y = height * 0.5f + cc.skinWidth`, and computed visual mesh bounds `minY` to align `Model.localPosition.y` cleanly at `y = 0`.
- `CharacterAnimationController.cs`: Returned `hit.point.y - transform.position.y` in `SolveFootIK()` and clamped upward pelvis offset to `<= 0.02f`.
- `CentralizedPlayerController.cs`: Applied gravity/grounding even when inactive.
- `CharacterSwitchManager.cs` & `CharacterRuntimeState.cs` & `CharacterAIController.cs`: Synced runtime states to scene transforms in `Start()`, disabled `CharacterController` briefly during `ApplyToTransform()`, and assigned `CharacterAIController.SetCharacterID(charID)`.

## Verification
- `Phase05BGameplayAndGroundingTests.PlayableScene_AllThreeCharacters_GroundProperly_SwitchSmoothly_AndUpdateCameraAndHUD` passed in PlayMode, confirming all 3 characters remain grounded (`|y| < 0.06m`) before and after repeated switching.
- Confirmed visually in `Phase05B_Gameplay_Officer.png`, `Phase05B_Gameplay_Raj.png`, and `Phase05B_Gameplay_WaterGirl.png`.
