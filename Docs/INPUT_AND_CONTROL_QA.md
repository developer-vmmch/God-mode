# POWER UNKNOWN — INPUT AND CONTROL QA REPORT (PHASE 05B.1)
- **File:** `UnityProject/Assets/Scripts/Core/GameInputManager.cs`
- **Fixes Applied:**
  - Separated `MouseLookDelta` (true per-frame pixel delta) from `GamepadLookDelta` (continuous stick velocity).
  - Normalized Windows `Mouse.current.scroll.ReadValue().y` (`±120` per notch → `±1`).
  - Added `HasWindowFocus` + `OnApplicationFocus` + `Escape` cursor release + click-to-recapture so focus loss never leaves keys stuck.
  - Verified in `Phase05B1VisualAndControlTests.Controls_Movement_Sprint_Jump_MouseLook_Scroll_AndFocusLoss_WorkCorrectly`.
