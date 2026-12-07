# POWER UNKNOWN — ADVANCED CONTROL QA (PHASE 05B.2)
- Verified `CentralizedPlayerController`, `ImprovedCameraController`, and `GameInputManager` across `Phase05B1VisualAndControlTests` and `Phase05B2GravityAndScaleTests`:
  - `WASD` camera-relative movement & diagonal normalization.
  - Frame-rate-independent mouse orbit + normalized Windows scroll zoom (`±120` → `±1`).
  - `Space` jump + gravity integration + grounded landing.
  - `1`/`2`/`3` switching with instant distant-switch camera snapping (`>4m`).
  - Focus loss (`SetWindowFocus(false)`) zeroing movement & look deltas cleanly.
