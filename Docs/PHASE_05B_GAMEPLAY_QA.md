# POWER UNKNOWN — PHASE 05B GAMEPLAY QA REPORT

## Automated Test Suite Totals
- **EditMode (`UnityProject/TestResults_EditMode.xml`):** `77 / 77 Passed` (`0 Failed`, `0 Skipped`)
- **PlayMode (`UnityProject/TestResults_PlayMode.xml`):** `17 / 17 Passed` (`0 Failed`, `0 Skipped`)
- **Combined Total:** `94 / 94 Passed` (`0 Failed`, `0 Skipped`)

## Verified Gameplay Checklist
- [x] **All 3 Playable Characters:** Officer Lourduraj, Strength Hero Raj, Water Girl (no 4th slot added).
- [x] **Grounding:** Active & inactive characters grounded cleanly (`|y| < 0.06m`) before and after repeated switching.
- [x] **Character Switching:** `1`, `2`, `3` and `RequestSwitch` hand off input ownership, camera target, and HUD state without teleporting to stale offsets.
- [x] **HUD:** Live updates for active character name, HP/EN bars, mode/power, slot highlights, and FPS counter at `1280x720`.
- [x] **Visual Evidence:** Studio renders (`*_MPFB_{front,back,side,closeup}.png`) and live Windows gameplay screenshots (`Phase05B_Gameplay_{Officer,Raj,WaterGirl}.png`) verified.
