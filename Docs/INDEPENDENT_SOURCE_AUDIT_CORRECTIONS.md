# INDEPENDENT SOURCE AUDIT CORRECTIONS (ISSUES A–F)
**Audited Baseline:** `10f1a7d64fd18170122f5dec706c8d352a461217`  

| Issue | Audit Finding | Correction Implemented in Phase 04B |
| :--- | :--- | :--- |
| **A — Animation Validator** | Accepted any varying curve (including root-only) | `ValidateAnimationClip(clip, category, out reason)` rejects root-only `Transform` curves, enforces lower-body motion for `Locomotion`, upper-body motion for `Combat`, and subtle skeletal motion for `Idle`. |
| **B — Police Armor Override** | Created `AOC_PoliceArmor` but assigned `acOfficer` to `PF_PoliceArmor` | `BuildPoliceArmorOverride` now overrides `Anim_Idle`→`Anim_CombatIdle`, `Anim_SoftLanding`→`Anim_HeavyLanding`, `Anim_BasicMelee`→`Anim_HeavyMelee`, and `PF_PoliceArmor` is assigned `aocPoliceArmor`. |
| **C — Sprint to Airborne** | `Sprint` lacked direct airborne transitions | Added `Sprint`→`JumpStart`, `Sprint`→`Falling`, `Sprint`→`Locomotion` on `MoveSpeed < 0.35`, and `Landing`→`Sprint`. |
| **D — Unconnected Clips** | `TurnLeft`, `TurnRight`, `Lift`, `Carry`, `Throw` unused | Added `TurnLeft`/`TurnRight` states driven by `TurnAngle`; added `Lift`→`Carry`→`Throw` states on `UpperBodyCombat` wired to `StrengthHeroRajController.cs`. |
| **E — Builder Validation** | No pre-flight check before building | Added `PreFlightValidateAllDependencies(out errors)` verifying all 4 models, Humanoid `Avatar.isValid && isHuman`, `SkinnedMeshRenderer`, and all 25 clips before modifying assets. |
| **F — Idempotent Generation** | `CreateAnimatorControllerAtPath` could overwrite GUIDs | `BuildOrUpdateCharacterAnimator` updates existing `AnimatorController` assets in-place, preserving `.meta` GUIDs across consecutive runs. |
