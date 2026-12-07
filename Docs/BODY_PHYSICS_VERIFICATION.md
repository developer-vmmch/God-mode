# BODY PHYSICS VERIFICATION (PHASE 06.1F)

- **`HumanoidRagdollController.cs`:** 11 articulated segments (`Hips`, `Spine`, `Head`, arms, legs) with `ApplyDirectionalImpact(Vector3 impulse)` character-specific resistance (`18f` for Raj, `8f` for Officer/WaterGirl).
- **`SecondarySpringBone.cs`:** Damped spring motion for secondary hair/accessory transforms.
- **`HumanBiomechanicsController.cs`:** Joint hinge clamping (`LeftLowerLeg`, `RightLowerLeg`, `LeftLowerArm`, `RightLowerArm`), dynamic CoM lean, and landing compression.
