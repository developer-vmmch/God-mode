# POWER UNKNOWN — PHASE 07.2 PERFORMANCE REPORT

**Build:** `Builds\Windows_Phase07_2\PowerUnknown.exe`  
**Manifest:** `Builds\Windows_Phase07_2\SHA256_MANIFEST.txt`  
**Mode:** 3× 120-second automated gameplay benchmark (`-phase072-bench`)

## 1. Automated Test Results
- **EditMode:** `77 / 77` passed (`0` failed, `0` skipped) — `Docs/Phase07_2_EditMode_Results.xml`
- **PlayMode:** `49 / 49` passed (`0` failed, `0` skipped, including all 6 `Phase072ComprehensiveTests` and all 7 `Phase071ComprehensiveTests`) — `Docs/Phase07_2_PlayMode_Results.xml`
- **Combined Total:** **`126 / 126` passing**

## 2. 3× 120-Second Windows Build Benchmarks
| Run | Exit | ColdMaxMs | Frames | AvgFPS | Slowest1PctFPS | P95FrameMs | P99FrameMs | AvgFrameMs | GCMemMB | AvgSwitchMs |
|---|---|---|---|---|---|---|---|---|---|---|
| Run 1 | 0 | 374.89 | 7177 | **59.8** | 43.5 | 16.75 | 17.77 | 16.72 | 4 | 16.63 |
| Run 2 | 0 | 356.99 | 7193 | **59.9** | 58.4 | 16.72 | 16.76 | 16.68 | 4 | 16.37 |
| Run 3 | 0 | 347.78 | 7195 | **59.9** | 59.1 | 16.72 | 16.77 | 16.68 | 4 | 16.75 |
