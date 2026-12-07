# POWER UNKNOWN — CAMERA RECOVERY REPORT (PHASE 05B.1)
- **File:** `UnityProject/Assets/Scripts/Player/ImprovedCameraController.cs`
- **Fixes Applied:**
  - `Physics.SphereCastAll` excludes ALL `CentralizedPlayerController` / `CharacterController` hierarchies and triggers, selecting the closest valid world obstruction.
  - Frame-rate-independent `MouseLookDelta * lookSensitivity` (`0.14f`) + time-scaled `GamepadLookDelta * Time.deltaTime`.
  - Safe pitch clamp (`-10°` to `+65°`) + `ClampAboveGround()` (`minGroundClearance = 0.35m`).
  - Distant character switches (`>4.0m`) snap `_smoothedTargetPos` and `transform.position` so the camera never flies through buildings or ground.
  - Finite/NaN pose guard (`IsFinite`) with safe fallback behind `target`, shoulder toggle (`ToggleShoulder()`), and `SetInvertY(bool)`.
