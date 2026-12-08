# OCEAN AND WATER PHYSICS — PHASE 09F

- **Shared Analytical Sampler (`OceanSurfaceSampler.cs`):** Matches `KaraikaduOceanURP.shader` (`BaseSeaLevelY = -0.30f`, `WaveSpeed = 1.25f`, `WaveHeight = 0.16f`, `WaveFreq = 0.22f`).
- **Buoyancy & Drag:** `WaterVolume.OnTriggerStay` invokes `OceanSurfaceSampler.ApplyBuoyancy(Rigidbody)` on floating props (`Coastal_FloatingBuoy_1`, `Coastal_FloatingBuoy_2`) in `BayOfBengal_Ocean`.
- **Verified:** `Phase09ComprehensiveTests.T03_OceanBuoyancy_Traffic_And_DestructibleInKaraikaduScene` confirms wave height varies over time and floating buoys remain buoyant near sea level.
