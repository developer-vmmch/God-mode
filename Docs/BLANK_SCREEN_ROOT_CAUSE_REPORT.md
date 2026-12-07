# POWER UNKNOWN — BLANK SCREEN ROOT CAUSE REPORT (PHASE 05B.1)

## Founder-Reported Symptom
When launching `Builds/Windows_Phase05B/PowerUnknown.exe`, switching to Water Girl showed HUD (`125/125`, `150/150`, `60 FPS`) over a viewport filled almost entirely with a flat brown-gray color and a tiny object near the center, with unresponsive/erratic camera & controls.

## Confirmed Source-Level Root Causes
1. **Unnormalized Windows Mouse Scroll (`GameInputManager.ScrollDelta`):** `Mouse.current.scroll.ReadValue().y` returns `±120` per wheel notch on Windows, which immediately slammed `ImprovedCameraController` zoom to `minDistance` (`1.4m`) or `maxDistance` (`10m`).
2. **Frame-Rate-Dependent Mouse Multiplier (`ImprovedCameraController`):** `LookDelta` was multiplied by `Time.deltaTime * 60f * 2.5f`, causing erratic camera pitch dives (`minPitch = -25°`) into the ground plane (`Road_Ground`).
3. **Single-Target Collision Exclusion (`SolveCollision`):** `Physics.SphereCast` only ignored `target`, allowing inactive heroes or ground hits at `0m` to snap the camera to `0.35m` inside/against a flat surface.
4. **Missing Cursor Release / Focus Handling:** `Cursor.lockState = Locked` in `Awake()` lacked `Escape` release, click recapture, and `OnApplicationFocus` handling.

## Resolution
Fixed all four root causes in `GameInputManager.cs` and `ImprovedCameraController.cs`, and added `Phase05B1VisualAndControlTests` to assert frustum visibility, camera distance, scroll bounds, and movement in PlayMode.
