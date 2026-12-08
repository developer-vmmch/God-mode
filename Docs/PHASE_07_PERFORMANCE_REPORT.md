# PHASE 07 PERFORMANCE REPORT (500m × 500m OPEN WORLD)

**Executable:** `D:\Development\CSVS-GodMode\Builds\Windows_Phase07\PowerUnknown.exe`  
**Hardware / Resolution:** `Intel(R) UHD Graphics 630` @ `1280x720` (`Low` default profile)  
**Normal Launch Working Set:** `81.4 MB` (`Responding=True`)

## Cold-Start Investigation
Async scene loading (`SceneManager.LoadSceneAsync`) from `MainMenu.unity` + chunked streaming (`WorldChunkStreamer`) keeps Run 1 cold-start warmup (`ColdMaxMs=2001.92 ms`) bounded and warmed-up Runs 2–3 down to `253.81 ms` and `237.68 ms` while maintaining `59.6–59.9 Avg FPS` and `4 MB` managed heap across the 500m × 500m city with traffic and pedestrians.

## Raw 120-Second Benchmark Results (`-phase07-bench`)
| Run | Exit | Cold Max (ms) | Frames | Avg FPS | Slowest 1% FPS | P95 (ms) | P99 (ms) | Avg Frame (ms) | GC Mem (MB) | Player-Facing Switch (ms) |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| **Run 1** | `0` | `2001.92` | `7,178` | `59.8` | `47.9` | `16.73` | `16.83` | `16.72` | `4` | `17.01` |
| **Run 2** | `0` | `253.81` | `7,154` | `59.6` | `34.7` | `16.97` | `23.48` | `16.78` | `4` | `16.68` |
| **Run 3** | `0` | `237.68` | `7,193` | `59.9` | `58.4` | `16.73` | `16.78` | `16.68` | `4` | `16.86` |
