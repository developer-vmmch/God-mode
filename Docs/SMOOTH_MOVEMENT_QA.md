# SMOOTH MOVEMENT QA REPORT
**Component:** `Assets/Scripts/Characters/CentralizedPlayerController.cs`  

- **Implemented & Code-Verified:**
  - Camera-relative normalized directional input (no diagonal speed exploit).
  - Smooth acceleration/deceleration damping with `airControlFactor = 0.65f`.
  - Coyote Time (`0.15s`) and Jump Buffering (`0.12s`) for crisp platform/curb jumping.
  - Smooth `Vector3.Slerp` turn interpolation and `ResetMotion()` on character switch-out.
- **Pending Runtime Playtest:** Live gameplay feel and latency measurement pending Unity Hub license activation.
