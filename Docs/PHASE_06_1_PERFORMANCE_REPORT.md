# PHASE 06.1 PERFORMANCE REPORT (3x 120-SECOND BENCHMARKS)

**Executable:** `D:\Development\CSVS-GodMode\Builds\Windows_Phase06_1\PowerUnknown.exe`  
**Hardware / Resolution:** `Intel(R) UHD Graphics 630` @ `1280x720` (`Low` default profile)  
**Normal Launch Working Set:** `85.8 MB` (`Responding=True`)

## Raw 120-Second Benchmark Results (`-phase061-bench`)
| Run | Exit Code | Frames | Avg FPS | Slowest 1% FPS | P95 Frame (ms) | P99 Frame (ms) | Avg Frame (ms) | GC Mem (MB) | Avg Switch (ms) |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| **Run 1** | `0` | `7,069` | `58.9` | `21.1` | `16.71` | `17.27` | `16.98` | `3` | `0.38` |
| **Run 2** | `0` | `7,190` | `59.9` | `55.4` | `16.73` | `16.79` | `16.69` | `3` | `0.19` |
| **Run 3** | `0` | `7,193` | `59.9` | `57.6` | `16.73` | `16.79` | `16.68` | `3` | `0.46` |

## Analysis
- All 3 consecutive 120-second runs exceeded the `30 FPS` UHD 630 target (`58.9`–`59.9 Avg FPS`) with `3 MB` managed heap and sub-millisecond character switching (`0.19`–`0.46 ms`).
