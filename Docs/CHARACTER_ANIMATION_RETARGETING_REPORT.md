# POWER UNKNOWN — CHARACTER ANIMATION RETARGETING REPORT (PHASE 05B)

- **Retargeting Pipeline:** `CharacterModelImporter.cs` (`ModelImporterAnimationType.Human`, `CreateFromThisModel`, `mixamo_unity` 64-bone rig across `OfficerLourduraj.fbx`, `StrengthHeroRaj.fbx`, `WaterGirl.fbx`, and `PoliceArmor.fbx`).
- **Controllers & Overrides:**
  - `AC_OfficerLourduraj.controller` (`Anim_Idle`, `Anim_Run`, `Anim_SoftLanding`, upper-body combat layer with `UpperBodyMask.mask`).
  - `AC_StrengthHeroRaj.controller` (`Anim_Raj_Idle`, `Anim_Raj_Run`, `Anim_HeavyLanding`).
  - `AC_WaterGirl.controller` (`Anim_WaterGirl_Idle`, `Anim_WaterGirl_Run`, `Anim_SoftLanding`).
  - `AOC_PoliceArmor.overrideController` (override built on `AC_OfficerLourduraj`).
- **Locomotion & IK Fixes:**
  - `CharacterAnimationController.cs` drives `MoveSpeed`, `MoveX`, `MoveY`, `TurnAngle`, `Grounded`, `VerticalVelocity`, `Sprinting`, `CombatState`, `CharacterMode`, and `AbilityState` via cached hashes (zero per-frame string allocations).
  - Fixed `SolveFootIK()` so Foot IK preserves animated swing lift without pushing the pelvis above ground.
  - Preserved frame-rate-independent `CentralizedPlayerController` responsiveness without artificial input delay.
