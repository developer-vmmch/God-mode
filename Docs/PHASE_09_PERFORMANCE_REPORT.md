# POWER UNKNOWN — PHASE 09 PERFORMANCE REPORT

**Build:** `Builds\Windows_Phase09\PowerUnknown.exe`  
**Manifest:** `Builds\Windows_Phase09\SHA256_MANIFEST.txt`  
**Mode:** 3× 120-second automated gameplay benchmark (`-phase09-bench`)

## 1. Automated Test Results
- **EditMode:** `77 / 77` passed (`0` failed, `0` skipped) — `Docs/Phase09_EditMode_Results.xml`
- **PlayMode:** `57 / 57` passed (`0` failed, `0` skipped, including all 3 `Phase09ComprehensiveTests`) — `Docs/Phase09_PlayMode_Results.xml`
- **Combined Total:** **`134 / 134` passing**

## 2. 3× 120-Second Windows Build Benchmarks
| Run | Exit | ColdMaxMs | Frames | AvgFPS | Slowest1PctFPS | P95FrameMs | P99FrameMs | AvgFrameMs | GCMemMB | AvgSwitchMs |
|---|---|---|---|---|---|---|---|---|---|---|
| Run 1 | 0 | 385.19 | 7190 | **59.9** | 52.1 | 16.67 | 17.00 | 16.69 | 6 | 19.98 |
| Run 2 | 0 | 371.65 | 7193 | **59.9** | 54.0 | 16.69 | 16.84 | 16.69 | 5 | 19.73 |
| Run 3 | 0 | 380.00 | 7191 | **59.9** | 53.5 | 16.70 | 16.78 | 16.69 | 5 | 18.86 |
