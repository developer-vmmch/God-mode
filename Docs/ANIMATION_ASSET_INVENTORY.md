# ANIMATION ASSET INVENTORY
**Module:** `Assets/Editor/CharacterModelImporter.cs` & `Assets/Scripts/Animation/CharacterAnimationController.cs`  

## 1. Animator Controllers (`Assets/Art/Animations/`)
- `AC_OfficerLourduraj.controller` (Shared by Normal Officer & Police Armor via Humanoid Avatar retargeting)
- `AC_StrengthHeroRaj.controller`
- `AC_WaterGirl.controller`

## 2. Procedural & Retargetable Animation Clips
- `Idle_<Hero>.anim`, `Walk_<Hero>.anim`, `Run_<Hero>.anim`, `Jump_<Hero>.anim` generated via `CharacterAnimatorBuilder` for immediate controller validation, ready for Mixamo FBX clip drop-in without breaking state transitions.

## 3. Animator Parameters (Hash-Cached)
`MoveSpeed` (Float), `MoveX` (Float), `MoveY` (Float), `Grounded` (Bool), `VerticalVelocity` (Float), `Sprinting` (Bool), `CombatState` (Int), `CharacterMode` (Int), `AbilityState` (Int).
