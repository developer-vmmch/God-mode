# WORLD COORDINATE SYSTEM (PHASE 07.1C–07.1E)

- **World Space:** Right-handed Y-up Unity world (`1 unit = 1 metre`), playable range `X ∈ [-1000m, +1000m]`, `Z ∈ [-1000m, +1000m]`.
- **Normalized Map Space:** `Vector2(u, v) ∈ [0, 1] × [0, 1]`, where `(0, 0)` is South-West `(-1000, -1000)` and `(1, 1)` is North-East `(+1000, +1000)`.
- **Projection APIs (`KaraikaduMapData.cs`):**
  - `WorldToMap(Vector3 worldPos)` -> `Vector2`
  - `MapToWorld(Vector2 mapNorm)` -> `Vector3`
  - `IsInsidePlayableWorld(Vector3 worldPos)` -> `bool`
- **Verified Accuracy:** Round-trip error verified `< 0.05m` in `Phase071ComprehensiveTests.T02_WorldToMap_And_MapToWorld_RoundTripAccuracy`.
