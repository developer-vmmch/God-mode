# COMPLETE LOCOMOTION ARCHITECTURE (PHASE 06.1C)

- **Authoritative Controller:** `CentralizedPlayerController.cs` (`Animator.applyRootMotion = false` — no competing root-motion controller).
- **Action State Machine (`PlayerActionState`):** `Idle`, `Walking`, `Running`, `Sprinting`, `Crouching`, `CrouchWalking`, `Prone`, `Crawling`, `Sitting`, `Jumping`, `Falling`, `Dodging`, `Vaulting`, `Fighting`, `Aiming`, `Shooting`, `Reloading`, `Blocking`, `Ragdoll`, `Swimming`.
- **Clearance & Collision Safety:**
  - `HasOverheadClearance(float targetHeight)` runs `Physics.SphereCastAll` ignoring the character's own `CharacterController` before standing from Crouch (`1.15m`) or Prone (`0.55m`).
  - `TryDodge()` runs `Physics.SphereCastAll` to prevent dodging through solid buildings.
  - `TryVault()` checks low-obstacle (`0.45m`) and upper-clearance (`1.35m`) raycasts before vaulting.
  - `TrySitOrStand()` snaps cleanly to `InteractiveSeatAnchor` and restores pre-sit position on stand.
