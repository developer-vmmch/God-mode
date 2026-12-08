# TERRAIN ELEVATION AUDIT (PHASE 07.2R)

| Surface | World X / Z Coverage | Top Surface Y | Material / Collider |
|---|---|---|---|
| `Karaikadu_BaseGround` | `[-75m, +75m]` | `0.00m` | `M_Slice_Asphalt` + `BoxCollider` |
| `Sidewalk_West` / `Sidewalk_East` | `±12m × 140m` | `+0.16m` | `M_Slice_Sidewalk` + `BoxCollider` |
| `Karaikadu_500m_Ground` | `X ∈ [-250m, +245m]` | `-0.10m` | `M_Slice_KaraikaduGrass` (trimmed west of beach) |
| `Karaikadu_2km_BaseTerrain` | `X ∈ [-1000m, +245m]` | `-0.40m` | `M_Slice_KaraikaduGrass` (trimmed west of beach) |
| `Karaikadu_Beach_DrySand` | `X ∈ [+244m, +276m]` | `-0.04m` | `M_Slice_BeachSandDry` + `BoxCollider` |
| `Karaikadu_Beach_WetSlope` | `X ∈ [+272m, +296m]` | `-0.22m` sloped | `M_Slice_BeachSandWet` + `BoxCollider` |
| `BayOfBengal_Ocean` | `X ∈ [+280m, +2400m]` | `-0.30m` + waves | `M_Slice_KaraikaduOceanURP` + trigger `WaterVolume` |
| `ArasalarRiver_Channel` | `Z = -220m, X ≤ +290m` | `-0.28m` + waves | `M_Slice_KaraikaduOceanURP` + trigger `WaterVolume` |
