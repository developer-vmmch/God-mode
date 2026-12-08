# POWER UNKNOWN — PHASE 07.1 PERFORMANCE & VERIFICATION REPORT

**Build:** `Builds\Windows_Phase07_1\PowerUnknown.exe`  
**Manifest:** `Builds\Windows_Phase07_1\SHA256_MANIFEST.txt`  
**Mode:** 3× 120-second automated gameplay benchmark (`-phase071-bench`)  

## 1. Automated Test Results
- **EditMode:** `77 / 77` passed (`0` failed, `0` skipped) — `Docs/Phase07_1_EditMode_Results.xml`
- **PlayMode:** `43 / 43` passed (`0` failed, `0` skipped, including all 7 `Phase071ComprehensiveTests`) — `Docs/Phase07_1_PlayMode_Results.xml`
- **Combined Total:** **`120 / 120` passing**

## 2. 3× 120-Second Windows Build Benchmarks
| Run | Exit | ColdMaxMs | Frames | AvgFPS | Slowest1PctFPS | P95FrameMs | P99FrameMs | AvgFrameMs | GCMemMB | AvgSwitchMs |
|---|---|---|---|---|---|---|---|---|---|---|
| Run 1 | 0 | 633.95 | 7181 | **59.8** | 47.8 | 16.71 | 16.78 | 16.71 | 3 | 16.74 |
| Run 2 | 0 | 309.81 | 7192 | **59.9** | 57.8 | 16.72 | 16.76 | 16.69 | 3 | 16.53 |
| Run 3 | 0 | 317.77 | 7193 | **59.9** | 58.5 | 16.72 | 16.76 | 16.68 | 3 | 16.43 |

- Normal launch (`PowerUnknown.exe`) verified alive cleanly (`NormalLaunchAlive=True`).
- Founder visual acceptance remains **PENDING FOUNDER REVIEW**.
