# RAGDOLL PHYSICS ARCHITECTURE

**Project:** POWER UNKNOWN (CSVS IT Tech)

## 11-Segment Articulated Ragdoll (`HumanoidRagdollController.cs`)
- **Segments:** `Hips` (root), `Spine`, `Head`, `LeftUpperArm`, `LeftLowerArm`, `RightUpperArm`, `RightLowerArm`, `LeftUpperLeg`, `LeftLowerLeg`, `RightUpperLeg`, `RightLowerLeg`.
- **Joint & Collider Setup:** Dynamically configures `Rigidbody`, `CapsuleCollider` / `BoxCollider`, and `CharacterJoint` angular limits on humanoid bone transforms.
- **State Transitions:**
  - `ActivateRagdoll()`: Disables `Animator` kinematic lock and enables full physical rigidbody simulation across all 11 segments.
  - `RecoverFromRagdoll()`: Aligns root transform safely to ground at hips position and restores `Animator` control cleanly.
- **Engineering Reliability:** Uses explicit `== null` checks instead of C# `??` on Unity `Component` references to avoid destroyed-object null-coalescing bugs.
- **Verification:** Covered by `Phase06ComprehensiveTests.cs` (`24/24` PlayMode passed).
