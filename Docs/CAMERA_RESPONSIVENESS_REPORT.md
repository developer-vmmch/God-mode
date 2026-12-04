# CAMERA RESPONSIVENESS REPORT
**Component:** `Assets/Scripts/Player/ImprovedCameraController.cs`, `CharacterSwitchManager.cs`  

- **Target Handoff:** Added `ImprovedCameraController.SetTarget(Transform)` and wired it into `CharacterSwitchManager` so switching characters smoothly retargets the single active camera without creating duplicate cameras or audio listeners.
- **Collision & Framing:** Uses `Physics.SphereCast` (`radius = 0.3f`, `buffer = 0.15f`) with `Vector3.SmoothDamp` (`smoothTime = 0.08f`), scroll zoom (`1.2m–14m`), and `V` key 1st/3rd person toggle.
