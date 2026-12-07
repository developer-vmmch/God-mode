# PHASE 06.2 PERFORMANCE REPORT (COLD-START VS WARMED-UP)

**Executable:** `D:\Development\CSVS-GodMode\Builds\Windows_Phase06_2\PowerUnknown.exe`  
**Hardware / Resolution:** `Intel(R) UHD Graphics 630` @ `1280x720` (`Low` default profile)  
**Normal Launch Working Set:** `84.3 MB` (`Responding=True`)

## Cold-Start Investigation (Phase 06.1 Run 1 `21.1` Slowest 1% FPS)
Separating the first 3-second cold-start shader/asset warmup (`ColdMaxMs`) from the 120-second warmed-up gameplay window (`-phase062-bench`) shows that Run 1's `21.1` 1% low in Phase 06.1 was caused by initial cold-start shader/GPU upload (`ColdMaxMs=1748.92 ms` on Run 1 vs `612.80 ms` / `609.82 ms` on subsequent runs). Once warmed up, Run 1 achieved `Slowest1PctFPS=39.5` and Runs 2–3 achieved `59.0` and `56.8`.

## Raw 120-Second Benchmark Results (`-phase062-bench`)
*Note: `AvgSwitchMs` includes a full player-facing `yield return null` frame render after switching.*

| Run | Exit | Cold Max (ms) | Frames | Avg FPS | Slowest 1% FPS | P95 (ms) | P99 (ms) | Avg Frame (ms) | GC Mem (MB) | Player-Facing Switch (ms) |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| **Run 1** | `0` | `1748.92` | `7,160` | `59.7` | `39.5` | `16.72` | `17.10` | `16.76` | `3` | `16.86` |
| **Run 2** | `0` | `612.80` | `7,194` | `59.9` | `59.0` | `16.73` | `16.79` | `16.68` | `3` | `16.89` |
| **Run 3** | `0` | `609.82` | `7,191` | `59.9` | `56.8` | `16.73` | `16.79` | `16.69` | `3` | `16.19` |
