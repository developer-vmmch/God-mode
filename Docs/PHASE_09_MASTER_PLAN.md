# POWER UNKNOWN — PHASE 09 MASTER PLAN (09A–09L)

**Project:** POWER UNKNOWN (CSVS IT Tech)  
**Verified Baseline:** `39efdc38592936e97b75c6888bbc21dce230fd8b`  
**Target Build:** `D:\Development\CSVS-GodMode\Builds\Windows_Phase09\PowerUnknown.exe`

## Subphase Scope
- **09A–09C:** Unity PhysX architecture audit, single movement owner per entity, human biomechanics & `HumanoidRagdollController` recovery.
- **09D:** `PhysicalMaterialLibrary.cs` (12 surface profiles: `Asphalt`, `Concrete`, `Metal`, `Wood`, `Glass`, `Rubber`, `DrySand`, `WetSand`, `Soil`, `Grass`, `WetPavement`, `Ice`).
- **09E–09F:** Vehicle physics (`VMM112VehicleController`, `CityTrafficAgent`), `OceanSurfaceSampler.cs` synchronized with `KaraikaduOceanURP.shader`, and `WaterVolume` buoyancy for floating props.
- **09G–09H:** `DestructibleStreetProp.cs` controlled destruction with pooled debris, protected landmark preservation, and superhero/Mehazode physics.
- **09I–09L:** Articulated civilian NPCs, `Phase09ComprehensiveTests.cs`, 3× 120s benchmarks, `Builds\Windows_Phase09\PowerUnknown.exe`, `SHA256_MANIFEST.txt`, and documentation.
