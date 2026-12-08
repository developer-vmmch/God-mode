# CONTROLLED DESTRUCTION ARCHITECTURE (PHASE 09G)

- **Component:** `UnityProject/Assets/Scripts/Destruction/DestructibleStreetProp.cs`.
- **Features:** Abstract damage accumulation (`ApplyDamage`), material-dependent `breakThreshold`, protected landmark guard (`isProtectedLandmark` blocks fracture), pooled debris chunks (`Rigidbody` with `sleepThreshold = 0.08f` and `debrisLifetime = 6.0f`), and `ResetProp()`.
- **Scene Anchors:** `Training_DestructibleCrate_1` and `Training_DestructibleCrate_2` in `Karaikadu_VisualSlice`.
