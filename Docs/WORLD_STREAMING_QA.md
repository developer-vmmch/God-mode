# WORLD STREAMING QA (PHASE 07.1D)

- **Streamer:** `WorldChunkStreamer.cs` (`chunkSize = 250f`, `loadRadius = 320f`, `unloadRadius = 420f`, `updateInterval = 0.25f`).
- **Scene Integration:** `KaraikaduVisualSliceBuilder.cs` invokes `chunkStreamer.ConfigureRadii(320f, 420f)` and `chunkStreamer.RefreshChunkRegistry()` after building all district chunks and Phase 07.1 geography.
- **Verification:** PlayMode tests and 3× 120s Windows build benchmarks ran with `0` streaming crashes or stalls (`59.8 / 59.9 / 59.9 Avg FPS`, `GCMemMB = 3`).
