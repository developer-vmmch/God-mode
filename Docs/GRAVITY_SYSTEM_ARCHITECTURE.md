# POWER UNKNOWN — GRAVITY SYSTEM ARCHITECTURE (PHASE 05B.2)

## Files (`UnityProject/Assets/Scripts/Physics/`)
- `GravityProfile.cs`: Defines `GravityMode` (`Normal`, `Reduced`, `Zero`, `Increased`, `Inverted`, `Directional`), `GravityMovementState` (`Grounded`, `Jumping`, `Falling`, `Hovering`, `Flying`, `GravityAffected`, `Landing`), and preset factories.
- `GravityService.cs`: Authoritative per-entity registry (`RegisterReceiver`, `UnregisterReceiver`, `ClearVolumeFromAll`); never mutates global `Physics.gravity`.
- `GravityReceiver.cs`: Manages reference-counted `GravityVolume` overlaps (`Dictionary<GravityVolume, int>`), resolves highest priority without division drift, applies local acceleration to `Rigidbody` in `FixedUpdate()`, and restores `useGravity`/`linearDamping` cleanly on exit/disable/destroy.
- `GravityVolume.cs`: 3D trigger collider zone supporting enter/exit/disable/destroy cleanup.

## CharacterController Integration
- `CentralizedPlayerController.cs` reads `_gravityReceiver.ActiveProfile.GravityMultiplier` (default `1.0f` on normal streets) and updates `GravityMovementState` without any competing `Rigidbody` movement controller.
