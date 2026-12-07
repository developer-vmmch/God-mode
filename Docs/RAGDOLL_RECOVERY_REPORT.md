# RAGDOLL RECOVERY REPORT (PHASE 06.1F)

- **`HumanoidRagdollController.RecoverFromRagdoll()`:**
  - Raycasts down from `_hipsTransform.position` to reconcile root transform onto ground (`+ recoveryGroundOffset`).
  - Runs upward `SphereCast` clearance check so characters never stand up into ceilings or walls.
  - Exposes `IsFacingUp` (`_hipsTransform.forward.y > 0f`) and calls `CentralizedPlayerController.ResetMotion()` when restoring `Animator`, `CharacterController`, and player control.
