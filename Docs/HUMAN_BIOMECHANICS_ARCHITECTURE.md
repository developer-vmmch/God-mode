# HUMAN BIOMECHANICS ARCHITECTURE

**Project:** POWER UNKNOWN (CSVS IT Tech)

## Subsystem Overview
- **`CharacterAnimationController.cs`:** Coordinates locomotion blend trees, `footSoleOffset = 0.092f` vertical grounding, `SolveFootIK`, and `OnAnimatorIK` balance lean.
- **`PoseDrivenMuscleController.cs`:** Couples pose/exertion state to the `Muscle_Flex` blendshape on `SkinnedMeshRenderer`.
- **`FacialExpressionController.cs`:** Couples `OnAnimatorIK` head/eye look-at, natural blink cycles, expression weights, and speech visemes.
- **`HumanoidRagdollController.cs`:** Manages 11 articulated rigidbody segments for physical impact response and controlled recovery (`ActivateRagdoll` / `RecoverFromRagdoll`).
- **`SecondarySpringBone.cs`:** Simulates damped secondary follow-through on hair and accessory bones.
