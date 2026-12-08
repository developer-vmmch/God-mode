# WORLD STREAMING ARCHITECTURE (PHASE 07B)

- **`WorldChunkStreamer.cs` & `WorldChunk`:**
  - `chunkSize = 125m`, `loadRadius = 220m`, `unloadRadius = 290m`, `updateInterval = 0.25s`.
  - Streams 5 surrounding district chunks (`Chunk_PoliceHQ`, `Chunk_Residential`, `Chunk_Coastal`, `Chunk_PortIndustrial`, `Chunk_ResearchCivic`) around the Commercial Core (`Karaikadu_VisualSlice.unity`) based on active character/camera distance.
- **Async Menu Loading (`MainMenuUI.cs`):** Uses `SceneManager.LoadSceneAsync("Karaikadu_VisualSlice")` with progress indicator (`LOADING KARAIKADU 2040...`).
