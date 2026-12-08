# Project Changelog: POWER UNKNOWN

All notable changes to this project are documented in this file in chronological order.
*Historical Note: Versions prior to V0.4.0 represent early technical prototypes developed under the preliminary working title "CSVS God Mode — City of Chaos".*

---

## [V0.9.0-Phase09A-09L] — 2026-12-08 (Physical Material Library, Ocean Buoyancy Sampling, Controlled Destruction & 134/134 Tests)

### Added & Fixed
- **Physical Material Library (`PhysicalMaterialLibrary.cs`):** Added 12 surface physics profiles (`Asphalt`, `Concrete`, `Metal`, `Wood`, `Glass`, `Rubber`, `DrySand`, `WetSand`, `Soil`, `Grass`, `WetPavement`, `Ice`) with cached Unity `PhysicsMaterial`s.
- **Ocean Buoyancy & Wave Sampling (`OceanSurfaceSampler.cs`, `WaterVolume.cs`):** Synchronized analytical wave sampling with `KaraikaduOceanURP.shader` and added wave-sampled buoyancy + drag on floating `Rigidbody` props (`Coastal_FloatingBuoy_1`, `Coastal_FloatingBuoy_2`).
- **Controlled Destruction (`DestructibleStreetProp.cs`, `KaraikaduVisualSliceBuilder.cs`):** Added damage-threshold fracture, protected-landmark preservation, pooled sleeping debris chunks, and destructible training crates (`Training_DestructibleCrate_1`, `Training_DestructibleCrate_2`).
- **Verification & Build (`Phase09ComprehensiveTests.cs`, `PowerUnknownWindowsBuilder.cs`):** **`134 / 134`** tests passing (`77/77` EditMode, `57/57` PlayMode), delivered `Builds/Windows_Phase09/PowerUnknown.exe` (`SHA256_MANIFEST.txt`, `NormalLaunchAlive=True`), and measured **`59.9 / 59.9 / 59.9 Avg FPS`** over 3× 120s runs. Visual acceptance **PENDING FOUNDER REVIEW**.

---

## [V0.8.1-Phase08.1] — 2026-12-08 (Visual QA, Articulated NPCs, Blender Traffic, 5 Accessible Interiors, Visible Rain & 131/131 Tests)

### Added & Fixed
- **Living City & Interiors (`KaraikaduVisualSliceBuilder.cs`, `CityPedestrianAgent.cs`, `InteractiveBuildingPortal.cs`):** Replaced primitive capsule NPCs with 7-part articulated walking humanoids, replaced cube traffic with Blender prefabs (`PF_Karaikadu_AutoRickshaw`, `PF_Karaikadu_Hatchback`, `PF_Karaikadu_Motorcycle`), and built 5 furnished accessible interiors (`PoliceHQ_Interior`, `KaraikaduShop_Interior`, `TeaShop_Interior`, `SafeHouse_Interior`, `VMM112_Garage_Interior`) with `E`-key entry/exit doors.
- **River Channel, Night Lighting & Visible Rain (`KaraikaduVisualSliceBuilder.cs`, `KaraikaduDayNightWeather.cs`):** Trimmed `Karaikadu_500m_Ground` north of `Z = -198m` to expose `ArasalarRiver_Channel` cleanly beneath `Arasalar_CentralBridge`, added URP `Karaikadu_RainParticles` for `CoastalShower`, and tuned night ambient lighting.
- **Verification & Build (`Phase081ComprehensiveTests.cs`, `PowerUnknownWindowsBuilder.cs`):** **`131 / 131`** tests passing (`77/77` EditMode, `54/54` PlayMode), captured runtime screenshots (`Screenshots/Phase08_1/`), delivered `Builds/Windows_Phase08_1/PowerUnknown.exe` (`SHA256_MANIFEST.txt`, `NormalLaunchAlive=True`), and measured **`59.8 / 59.9 / 59.9 Avg FPS`** over 3× 120s runs. Visual acceptance **PENDING FOUNDER REVIEW**.

---

## [V0.8.0-Phase07.2R-Phase08A-08L] — 2026-12-08 (World Rendering Recovery, URP Ocean & Beach, Circular Minimap, Offline NPC AI, Interactive Buildings & Day-Night Weather)

### Added & Fixed
- **Phase 07.2R World & HUD Recovery (`KaraikaduOceanURP.shader`, `KaraikaduVisualSliceBuilder.cs`, `KaraikaduWorldMapUI.cs`, `OpenWorldSaveSystem.cs`, `KaraikaduTutorialManager.cs`):**
  - Expanded Karaikal OSM extract (`1.73 MB`, `5,614` nodes, `3` coastline ways, `643` road polylines, `238` buildings); trimmed green terrain west of the beach (`X <= +245m`); raised `Camera.main.farClipPlane` to `1800f`; added sandy beach + `KaraikaduOceanURP` animated ocean + `WaterVolume` physics + Arasalar River-to-ocean mouth.
  - Baked real OSM roads/buildings onto map textures, genuinely clipped circular minimap, removed duplicate bottom-left Health/Energy bars to eliminate HUD overlap, added safe-spawn recovery for out-of-bounds saves, and auto-pointed Tutorial Step 2 to `Karaikadu_Bench_1`.
- **Phase 08A–08L Living City & Delivery (`OfflineNpcIntelligence.cs`, `InteractiveBuildingPortal.cs`, `KaraikaduDayNightWeather.cs`, `Phase08ComprehensiveTests.cs`):**
  - Added 100% offline rule-based NPC intelligence, interactive building portals (`HospitalHeal`, `CoreChargingStation`, `PoliceHQBriefing`, `ShopSupply`), and 24-hour tropical day-night + weather cycle (`F11`).
  - **`130 / 130`** tests passing (`77 / 77` EditMode, `53 / 53` PlayMode); delivered `Builds/Windows_Phase07_2_Recovery/PowerUnknown.exe` and `Builds/Windows_Phase08/PowerUnknown.exe` (`SHA256_MANIFEST.txt`, normal launch verified). Visual acceptance **PENDING FOUNDER REVIEW**.

---

## [V0.7.2-Phase07.2A-07.2J] — 2026-12-08 (Real Karaikal OSM Import, UTM Zone 44N Projection, Street-Level GPS & Save Migration)

### Added & Fixed
- **Real OpenStreetMap GIS Pipeline (`import_karaikal_osm.py`, `project_geographic_coordinates.py`, `build_road_navigation_graph.py`, `build_world_geometry.py`):** Acquired `716,248` bytes of real Karaikal OSM XML (`2,682` nodes) and projected `410` road polylines, `114` building footprints, `22` waterways, and `7` railways via WGS84 -> UTM Zone 44N (`0.000134m` round-trip error) into `KaraikaduMapData.json` (`778` nodes, `957` directed/typed edges, `9` connected components).
- **Street-Level GPS, Building Footprints & 3-Theme Map (`KaraikaduMapData.cs`, `WorldNavigationService.cs`, `KaraikaduWorldMapUI.cs`):** Added directed/one-way edge routing, `Mehazode` (`width >= 8.0m`) clearance checks, disconnected component rejection, `TraversedEdgeIds` tracking, building footprint rendering, `implemented` vs `(Planned)` landmark distinction, and cursor-relative zoom.
- **5km × 5km Chunk Status & Save Migration (`WorldChunk.cs`, `WorldChunkStreamer.cs`, `OpenWorldSaveSystem.cs`, `KaraikaduVisualSliceBuilder.cs`):** Added `ChunkDevelopmentStatus`, 3D OSM primary/secondary road segments (`Karaikadu_OSM_Roads`), and `saveSchemaVersion = 2` with v1->v2 migration and coordinate sanitization.
- **Verification & Build (`Phase072ComprehensiveTests.cs`, `PowerUnknownWindowsBuilder.cs`):** **`126 / 126`** tests passing (`77/77` EditMode, `49/49` PlayMode); `Builds/Windows_Phase07_2/PowerUnknown.exe` (`SHA256_MANIFEST.txt`) measured **`59.8 / 59.9 / 59.9 Avg FPS`** over 3× 120s runs. Visual acceptance **PENDING FOUNDER REVIEW**.

---

## [V0.7.1-Phase07.1A-07.1J] — 2026-12-08 (Karaikal-Inspired 2km × 2km Open World, Offline GIS, 3-Theme World Map, Circular Minimap & A* GPS)

### Added & Fixed
- **Offline Karaikal-Inspired Geography & GIS (`generate_karaikadu_map_data.py`, `KaraikaduMapData.json`, `KaraikaduMapData.cs`):** Projected Karaikal origin (`10.9254° N, 79.8380° E`) into a `2km × 2km` playable Karaikadu 2040 open world (`5km × 5km` expansion-ready) with `18` road/bridge nodes, `23` bidirectional edges, `14` landmarks, Arasalar River (`Z ≈ -220m`) with Central & Coastal bridges, and Bay of Bengal coastline.
- **Offline A* GPS Routing & Save Persistence (`WorldNavigationService.cs`, `OpenWorldSaveSystem.cs`):** Implemented mode-aware A* routing (`Walking`, `Driving`, `PoliceArmor`, `Mehazode`, `WaterGirl`), out-of-bounds/NaN rejection, off-route auto-recalculation, arrival detection, bilingual English+Tamil Kevin AI alerts, and Save/Load waypoint persistence (`hasCustomWaypoint`, `waypointX`, `waypointZ`).
- **Full-Screen 3-Theme World Map & Live Circular Minimap (`KaraikaduWorldMapUI.cs`, `Phase05GameplayHUD.cs`):** Added `M`-toggled full-screen map with `InputContext.Menu` isolation, 3 themes (`CoastalTerrain` default, `MidnightTactical`, `ClassicOpenWorld`), `LMB`/`RMB` waypoints, wheel zoom, pan, `Home` recenter, `Tab` marker filters, landmark search, and a live bottom-left circular minimap with Health/Energy bars and turn-by-turn GPS card.
- **Verification & Build (`Phase071ComprehensiveTests.cs`, `PowerUnknownWindowsBuilder.cs`):** **`120 / 120`** tests passing (`77/77` EditMode, `43/43` PlayMode); `Builds/Windows_Phase07_1/PowerUnknown.exe` (`SHA256_MANIFEST.txt`) measured **`59.8 / 59.9 / 59.9 Avg FPS`** over 3× 120s runs. Visual acceptance **PENDING FOUNDER REVIEW**.

---

## [V0.7.0-Phase07A-07J] — 2026-12-08 (500m × 500m Open-World City, Chunk Streaming, Modular Districts, Traffic, Pedestrians & Save/Load)

### Added & Fixed
- **500m × 500m Chunked World & Modular Architecture (`WorldChunkStreamer.cs`, `WorldChunk.cs`, `generate_karaikadu_district_assets.py`):** Expanded Karaikadu into 6 districts (`Commercial Core`, `Police HQ`, `Residential Quarter`, `Coastal Promenade`, `Port & Logistics`, `Research & Public Services`) with `Karaikadu_PoliceHQ.fbx`, `Karaikadu_ResidentialVilla.fbx`, `Karaikadu_ApartmentBlock.fbx`, and `Karaikadu_Warehouse.fbx`.
- **Indian Left-Hand Traffic & Sidewalk Pedestrians (`TrafficSignalController.cs`, `CityTrafficAgent.cs`, `CityPedestrianAgent.cs`):** Added signalized intersection compliance, vehicle spacing/braking, sidewalk walking, personal-space avoidance, and combat panic fleeing.
- **Open-World Gameplay, Ambience & Save/Load (`OpenWorldSaveSystem.cs`, `EnvironmentalAmbienceAudio.cs`, `MainMenuUI.cs`, `Phase05GameplayHUD.cs`):** Added async city loading, `Continue Saved Game`, `F9` Quick Save / `F10` Quick Load, live `(X, Z)` district map (`M`), and coastal wind ambience.
- **Verification & Build (`Phase07ComprehensiveTests.cs`, `PowerUnknownWindowsBuilder.cs`):** **`113 / 113`** tests passing (`77/77` EditMode, `36/36` PlayMode); `Builds/Windows_Phase07/PowerUnknown.exe` (`SHA256_MANIFEST.txt`) measured **`59.8 / 59.6 / 59.9 Avg FPS`** over 3x 120s runs @ `1280x720` on Intel UHD 630. Visual acceptance **PENDING FOUNDER REVIEW**.

---

## [V0.5CG-Phase05C-05G] — 2026-12-08 (Police Armor, VMM-112 Cruiser, Mehazode PZ-01, Kevin AI & 12-Step Tutorial)

### Added & Fixed
- **Police Armor Transformation (`upgrade_police_armor_mpfb.py`, `OfficerMehazodeController.cs`):** Upgraded `PoliceArmor.fbx` with beveled/subdivided cobalt-silver panels, thigh/knee armor, cyan core, sequential real-time plate deployment (`T`), reverse retraction, and `H` thruster hover via `GravityReceiver`.
- **VMM-112 Futuristic Police Cruiser (`generate_vmm112_cruiser.py`, `VMM112VehicleController.cs`):** Created detailed `VMM112_Cruiser.fbx` (hinged doors, interior dashboard/seat/steering wheel, 4 wheel assemblies, red/blue lightbar) with `1550kg` physics, wheel spin/steer, `Space` brake, `H` siren, and `G` enter/exit.
- **Mehazode PZ-01 (`generate_mehazode_pz01.py`, `OfficerMehazodeController.cs`):** Created articulated `Mehazode_PZ01.fbx` (`~6.2m`), clearance-checked VMM-112 -> Mehazode mechanical transformation (`T`), `6.0m` collider scaling, `11.5m` camera scaling, plasma blast (`Q`/`LMB`), and reverse transformation.
- **Kevin AI & 12-Step Tutorial (`KevinAISystem.cs`, `KaraikaduTutorialManager.cs`):** Added offline bilingual English + Tamil tactical AI alerts and extended real-action tutorial across all 4 Officer modes, Raj, and Water Girl.
- **Verification & Build (`Phase05CGComprehensiveTests.cs`, `PowerUnknownWindowsBuilder.cs`):** **`110 / 110`** tests passing (`77/77` EditMode, `33/33` PlayMode); `Builds/Windows_Phase05CG/PowerUnknown.exe` (`SHA256_MANIFEST.txt`) measured **`59.8 / 59.9 / 59.8 Avg FPS`** (`Slowest1PctFPS = 41.8 / 59.0 / 45.2`, `0` errors) over 3x 120s runs @ `1280x720` on Intel UHD 630. Visual acceptance **PENDING FOUNDER REVIEW**.

---

## [V0.6.2-Phase06.2A-H] — 2026-12-07 (Main Menu, 10-Step Free-Roam Tutorial, Patrol Opponents, Cruiser, Skyline & Cold-Start Profiling)

### Added & Fixed
- **Character Visual Recovery (`CharacterFaceLabBuilder.cs`, `CharacterModelImporter.cs`):** Saved `M_Studio_Floor.mat` asset (eliminating EditMode texture leak), narrowed eye material match to `low-poly`, and tuned `M_*_Beard.mat` stubble shading.
- **Karaikadu World Gameplay, Opponents, Vehicle & Skyline (`KaraikaduVisualSliceBuilder.cs`, `PatrolTrainingOpponent.cs`, `SimplePlayableVehicle.cs`):** Added distant skyline (`Karaikadu_Skyline_1..12`) & `Arasalar_Coastal_Horizon`, interactive benches (`Z`), doors (`E`), light/heavy crates, breakable barrier, `PatrolTrainingOpponent` AI units, and playable Police Cruiser (`G` enter/exit, `H` siren).
- **Main Menu, Pause Menu & 10-Step Tutorial (`MainMenuUI.cs`, `MainMenuBuilder.cs`, `KaraikaduTutorialManager.cs`, `Phase05GameplayHUD.cs`):** Built `MainMenu.unity` at index 0 (`Play`/`Settings`/`Controls`/`Exit`), expanded Pause Menu (`Resume`, `Restart Checkpoint`, `Graphics`, `Audio`, `Controls`, `Return to Menu`), `M` sector map, `Tab` loadout info, and 10-step free-roam tutorial.
- **Verification & Build (`Phase062ComprehensiveTests.cs`, `PowerUnknownWindowsBuilder.cs`):** **`107 / 107`** tests passing (`77/77` EditMode, `30/30` PlayMode); `Builds/Windows_Phase06_2/PowerUnknown.exe` (`SHA256_MANIFEST.txt`) measured **`59.7 / 59.9 / 59.9 Avg FPS`** (`Slowest1PctFPS = 39.5 / 59.0 / 56.8`, `ColdMaxMs = 1748.92 / 612.80 / 609.82`, `0` errors) over 3x 120s runs @ `1280x720` on Intel UHD 630. Visual acceptance **PENDING FOUNDER REVIEW**.

---

## [V0.6.1-Phase06.1A-J] — 2026-12-07 (Facial/Arm Recovery, Biomechanics, Complete Controls, Combat, Labs & Windows_Phase06_1)

### Added & Fixed
- **Facial & Body Mesh Recovery (`add_mpfb_facial_rig_and_blendshapes.py`, `CharacterModelImporter.cs`, `generate_human_skin_textures.py`):**
  - Restored pre-06 `.blend` source proportions and baked MPFB macro shape keys (`from_mix=True`) before clearing macro keys, recovering Raj's full `2.028m` head/neck proportions.
  - Removed destructive `z < 1.05` and upper-arm masking on Raj (`9,011` verts), stripped detached `joint-*` eyelid cubes (`> 0.05`), merged `Orbicularis` weights to `Head`, and added PBR skin diffuse/normal maps + MPFB-aligned `T_Eye_Brown.png` / `T_Eye_Azure.png` + stubble `M_*_Beard.mat`.
- **Biomechanics, Locomotion & Controls (`HumanBiomechanicsController.cs`, `CentralizedPlayerController.cs`, `GameInputManager.cs`, `InteractiveSeatAnchor.cs`):**
  - Added anatomical joint clamping, CoM balance lean, landing compression, chest/shoulder/head-stabilized breathing, and multi-region `PoseDrivenMuscleController.cs` (`Muscle_Flex` + `Muscle_Chest`).
  - Added Walk/Run toggle (`CapsLock`), Crouch (`C`), Prone (`X`), Sit/Stand (`Z`), Dodge (`B`), Vault (`Space`), overhead clearance `SphereCastAll`, and full gamepad/PC settings.
- **Combat, Shooting, Environmental Physics, Labs & Audio (`PlayerCombatController.cs`, `CombatTrainingTarget.cs`, `CharacterFaceLabBuilder.cs`, `CombatControlsLabBuilder.cs`, `ProceduralGameAudio.cs`, `GraphicsProfileManager.cs`):**
  - Built `CharacterFaceLab.unity` (`F4`) and `CombatControlsLab.unity` (`F8`), melee combo + duplicate-hit guard, Officer aim/shoot/reload with persistent ammo across switches, Raj lifting/ground slam, WaterGirl cryo-freeze, `InteractiveDoor`, `BreakablePhysicsProp`, `WaterVolume`, `Esc` Pause Menu, and `Low`/`Medium`/`High` profiles.
- **Verification & Build (`Phase061ComprehensiveTests.cs`, `PowerUnknownWindowsBuilder.cs`):**
  - **`105 / 105`** automated tests passing (`77/77` EditMode, `28/28` PlayMode).
  - Built `Builds/Windows_Phase06_1/PowerUnknown.exe` (`SHA256_MANIFEST.txt` generated); 3x 120s benchmarks at `1280x720` on Intel UHD 630 measured **`58.9 / 59.9 / 59.9 Avg FPS`**, `0` errors. Visual acceptance **PENDING FOUNDER REVIEW**.

---

## [V0.6.0-Phase06A-H] — 2026-12-07 (Facial Blendshapes, Biomechanics, Ragdoll, Props/Labs & Windows_Phase06)

### Added & Fixed
- **Grounding & Foot IK (`CharacterModelImporter.cs`, `CharacterAnimationController.cs`):** Replaced naive bounds offset with 8-corner world-space AABB `minY` grounding during prefab build, and configured `footSoleOffset = 0.092f` + `OnAnimatorIK` balance lean.
- **MPFB Facial Rig & 14 Blendshapes (`Tools/Blender/add_mpfb_facial_rig_and_blendshapes.py`):** Cleared macro shape keys, pruned `HelperGeometry` and `Delete.*` masked vertices in `bmesh`, and generated 14 shape keys (`Basis`, `Blink_L`, `Blink_R`, `Smile`, `Frown`, `Anger`, `Surprise`, `Concern`, `Pain`, `JawOpen`, `Viseme_AA`, `Viseme_EE`, `Viseme_OO`, `Muscle_Flex`) on `OfficerLourduraj.fbx` (7,840 body verts), `StrengthHeroRaj.fbx` (5,020 body verts), and `WaterGirl.fbx` (9,190 body verts).
- **Facial Animation, Muscle Tension & Secondary Spring (`FacialExpressionController.cs`, `PoseDrivenMuscleController.cs`, `SecondarySpringBone.cs`):** Added runtime expression blending, natural blinking, `OnAnimatorIK` look-at, viseme sequencing, pose-driven `Muscle_Flex`, and damped spring bones.
- **11-Segment Ragdoll & Environmental Physics (`HumanoidRagdollController.cs`, `SurfacePhysicalMaterial.cs`, `InteractivePhysicsProp.cs`):** Implemented articulated ragdoll activation/recovery and calibrated surface/prop physics.
- **Simulation Labs & Hotkey Switching (`HumanSimulationLab.unity`, `PhysicsInteractionLab.unity`, `Phase06LabInspectorHUD.cs`, `Phase05GameplayHUD.cs`):** Built interactive inspection scenes accessible via `F5`/`F6`/`F7`.
- **Verification & Build (`Phase06ComprehensiveTests.cs`, `PowerUnknownWindowsBuilder.cs`):** **`101 / 101`** automated tests passing (`77/77` EditMode, `24/24` PlayMode); `Builds/Windows_Phase06/PowerUnknown.exe` (`SHA256: 6BC6B635407D73E61F0B7480903C79A899E18C73FD6D10CE41ED58FB275A03D7AB`) measured **`59.8 Avg FPS`**, **`16.77 ms P99`**, `0` errors over 60s at `1280x720` on Intel UHD Graphics 630. Visual acceptance **PENDING FOUNDER REVIEW**.

---

## [V0.5.0-Phase05B.3] — 2026-12-07 (CC0 PBR Textures, Varied Architecture, Living Street & URP Polish)

### Added & Fixed
- **Poly Haven CC0 1K PBR Materials:** Integrated `asphalt_02`, `concrete_floor_worn_001`, `plaster_grey_04`, `bark_brown_02`, and `brown_mud_dry` (Diffuse + NormalGL), replacing bright green placeholder terrain and flat surfaces.
- **Varied Architecture, Feather-Leaflet Palms & Living Street Props:** Added `CornerPlaza` & `HeritageShopRow`, feather-leaflet coconut palms (`A/B/C`), bushes, auto-rickshaws, hatchback cars, motorcycles, bus stop, benches, utility poles, and black/white painted curbstones.
- **URP Graphics & Personal Space:** Enabled URP FXAA + ACES Tonemapping (`Karaikadu_VolumeProfile`) and added `CharacterPersonalSpace.cs`.
- **Verification & Build:** `99 / 99` tests passing; `Builds/Windows_Phase05B3/PowerUnknown.exe` measured **`58.3 Avg FPS`**, **`16.80 ms P99`**, `0` errors over 60s at `1280x720` on Intel UHD Graphics 630.

---

## [V0.5.0-Phase05B.2] — 2026-12-07 (Hybrid Architecture, 3D Gravity System, Detailed Buildings/Vegetation & HLSL Shaders)

### Added & Fixed
- **Centralized 3D Gravity Architecture (`Assets/Scripts/Physics/`):**
  - Added `GravityProfile`, `GravityService`, `GravityReceiver`, and `GravityVolume` with multi-collider ref-counting, priority resolution, `Rigidbody` `FixedUpdate` integration, and `CentralizedPlayerController` integration (preserving normal street gravity; isolated Gravity QA zones in `Phase04_PlayableTest.unity`).
- **Character Scale & Grounding (`generate_water_girl_mpfb.py`):**
  - Corrected Water Girl's MPFB height from `1.350m` to `1.753m` (alongside `1.857m` Officer Lourduraj and `2.068m` Strength Hero Raj).
- **Detailed Modular Environment, Normal Maps & HLSL Shaders:**
  - Upgraded Blender modules with balconies/balusters, framed windows with mullions/sills, corrugated shop shutters, AC units, drainage pipes, and 3 curved palm tree variations (`A/B/C`).
  - Added 512px procedural normal maps (`T_Asphalt_Normal_512`, `T_Concrete_Normal_512`) and custom URP HLSL shaders (`URP_Karaikadu_Water.shader`, `URP_Karaikadu_FoliageWind.shader`).
- **Verification & Build:**
  - `99 / 99` automated tests passing (`77 / 77` EditMode, `22 / 22` PlayMode).
  - Built `Builds/Windows_Phase05B2/PowerUnknown.exe`; 60s benchmark (`1280x720`, Intel UHD 630) measured **`58.3 Avg FPS`**, **`16.79 ms P99`**, `0` errors.

---

## [V0.5.0-Phase05B.1] — 2026-12-07 (Critical Gameplay Recovery, Reference Audit & Karaikadu Visual Slice)

### Added & Fixed
- **Blank Screen & Control Recovery (`GameInputManager.cs`, `ImprovedCameraController.cs`):**
  - Normalized Windows mouse scroll (`±120` per notch → `±1`), fixed frame-rate-independent mouse look, added `OnApplicationFocus` / `Escape` cursor release & click recapture, excluded all playable character colliders in `SphereCastAll`, clamped camera above ground (`minPitch = -10°`), and snapped camera cleanly on distant character switches.
- **Karaikadu 2040 Visual Vertical Slice (`Tools/Blender/generate_karaikadu_environment_modules.py`, `KaraikaduVisualSliceBuilder.cs`):**
  - Created 5 modular Blender FBXs (`ShopBuilding`, `ResidentialBuilding`, `PoliceCheckpoint`, `Streetlight`, `PalmTree`) with `bake_space_transform=True`, `LODGroup`s, procedural 512px asphalt/concrete textures, Indian left-hand traffic markings, and `Assets/Scenes/Karaikadu_VisualSlice.unity` (150x150m).
- **Graphics Profiles & Regression Tests (`Phase05BGraphicsProfiles.cs`, `Phase05B1VisualAndControlTests.cs`):**
  - Added `LOW` / `MEDIUM` / `HIGH` profiles and PlayMode frustum/visibility + movement/look/scroll/jump/focus-loss tests (`96 / 96` total tests passing).
- **Windows Build & Sustained Benchmark:**
  - Built `Builds/Windows_Phase05B1/PowerUnknown.exe`; 60s benchmark (`1280x720`, Intel UHD 630) measured **`59.8 Avg FPS`**, **`43.6 Slowest 1% FPS`**, **`16.83 ms P99`**, `0` errors.

---

## [V0.5.0-Phase05B] — 2026-12-07 (MPFB Raj, Water Girl & Police Armor, Grounding Fix, Camera, HUD & Presentation Area)

### Added & Fixed
- **Character Grounding & Switching (`CharacterModelImporter.cs`, `CharacterAnimationController.cs`, `CentralizedPlayerController.cs`, `CharacterSwitchManager.cs`, `CharacterRuntimeState.cs`, `CharacterAIController.cs`):**
  - Compensated `CharacterController.skinWidth` (`0.02f`) in `center.y`, fixed Foot IK pelvis lift (`hit.point.y - transform.position.y`), applied gravity to inactive characters, and synced runtime spawn states to scene transforms so switching never teleports characters onto curbs.
- **MPFB 2.0.18 Character Production (`Tools/Blender/`):**
  - Generated `StrengthHeroRaj.fbx`, `WaterGirl.fbx`, `PoliceArmor.fbx`, and polished `OfficerLourduraj.fbx` with 64-bone `mixamo_unity` rigs, valid Humanoid Avatars, and studio renders.
- **Camera, HUD & Presentation Scene (`ImprovedCameraController.cs`, `Phase05GameplayHUD.cs`, `PlayableTestSceneBuilder.cs`):**
  - Upgraded over-the-shoulder camera framing, scroll zoom preservation, collision + ground clearance clamp, self-contained `1280x720+` HUD, balanced daylight + bounce fill + baked reflection probe, textured asphalt road, streetlights, and compact Karaikadu presentation structures.
- **Verification & Build:**
  - `94 / 94` automated tests passing (`77 / 77` EditMode, `17 / 17` PlayMode).
  - Built `Builds/Windows_Phase05B/PowerUnknown.exe`; verified `43.7` Avg FPS / `29.7` 1% Low FPS at `1280x720` on Intel UHD Graphics 630.

---

## [V0.4.0-Phase04B] — 2026-12-05 (Source Audit Corrections A–F, 8-Phase Gait Upgrade & Playable Test Scene Builder)

### Added & Fixed
- **Independent Source Audit Corrections (`CharacterModelImporter.cs`, `CharacterAnimationController.cs`, `StrengthHeroRajController.cs`):**
  - **Issue A:** Upgraded `ValidateAnimationClip` to reject root-only `Transform` curves and require lower-body motion for `Locomotion`, upper-body motion for `Combat`, and subtle skeletal motion for `Idle`.
  - **Issue B:** Wired `AOC_PoliceArmor.overrideController` with meaningful overrides (`Anim_CombatIdle`, `Anim_HeavyLanding`, `Anim_HeavyMelee`) and assigned it to `PF_PoliceArmor`.
  - **Issue C:** Added `Sprint` → `JumpStart`, `Sprint` → `Falling`, `Sprint` → `Locomotion` (`MoveSpeed < 0.35`), and `Landing` → `Sprint` transitions.
  - **Issue D:** Integrated `TurnLeft`/`TurnRight` (driven by `TurnAngle`), plus `Lift` → `Carry` → `Throw` on `UpperBodyCombat` wired to `StrengthHeroRajController`.
  - **Issue E:** Added `PreFlightValidateAllDependencies` pre-flight check before asset generation.
  - **Issue F:** Made `BuildOrUpdateCharacterAnimator` idempotent in-place to preserve `.meta` GUIDs.
- **8-Phase Biomechanical Gait Upgrade (`Tools/Blender/generate_skeletal_animations.py`):**
  - Upgraded cyclic locomotion clips to 8-phase gait cycles (heel strike, loading response, mid-stance, toe-off, knee drive, pelvis roll, shoulder counter-rotation) and regenerated all 25 FBXs.
- **Playable QA Test Scene Builder (`Assets/Editor/PlayableTestSceneBuilder.cs`):**
  - Added menu item `Power Unknown/Phase 04/Create Playable Test Scene` generating `Phase04_PlayableTest.unity` with stairs, 15°/25° slopes, narrow passage, heavy crates, and single `ImprovedCameraController`.
- **Phase 04B Documentation (`Docs/`):**
  - Added `PHASE_04B_RUNTIME_RECOVERY_REPORT.md`, `INDEPENDENT_SOURCE_AUDIT_CORRECTIONS.md`, `ACTUAL_ANIMATION_PLAYBACK_REPORT.md`, `CHARACTER_PREFAB_RUNTIME_VERIFICATION.md`, `FINAL_MOVEMENT_QA.md`, `FINAL_CHARACTER_SWITCHING_QA.md`, `ACTUAL_WINDOWS_BUILD_REPORT.md`, `ACTUAL_PERFORMANCE_REPORT.md`.

---

## [V0.4.0-Phase04] — 2026-12-04 (Genuine Skeletal Animations, Movement Polish & Prefab Pipeline — Pending Unity License Runtime Check)

### Added
- **25 Genuine Skeletal Animation FBX Clips (`Tools/Blender/generate_skeletal_animations.py`):**
  - Generated real multi-bone biomechanical keyframe animations in Blender 4.5.16 LTS (`Anim_Idle`, `Anim_Raj_Idle`, `Anim_WaterGirl_Idle`, `Anim_WalkForward`, `Anim_WalkBackward`, `Anim_Jog`, `Anim_Run`, `Anim_Sprint`, `Anim_Raj_Run`, `Anim_WaterGirl_Run`, `Anim_StrafeLeft`, `Anim_StrafeRight`, `Anim_TurnLeft`, `Anim_TurnRight`, `Anim_JumpStart`, `Anim_Falling`, `Anim_SoftLanding`, `Anim_HeavyLanding`, `Anim_CombatIdle`, `Anim_BasicMelee`, `Anim_HeavyMelee`, `Anim_Block`, `Anim_Lift`, `Anim_Carry`, `Anim_Throw`).
- **Blender Rig Audit & Skin Weight Fix (`verify_blender_rigs.py`, `fix_blender_skin_weights.py`):**
  - Audited and fixed all unweighted island vertices across all 4 models (`PoliceArmor`: 720 fixed, `WaterGirl`: 98 fixed, `OfficerLourduraj`: 24 fixed, `StrengthHeroRaj`: 8 fixed) -> **0 unweighted vertices**.
- **Phase 04 Automated Tests (`Phase04AnimationAndMovementTests.cs`):**
  - Verifies all 25 animation FBXs, tests `ValidateNonPlaceholderClip` rejection of constant curves and acceptance of real curves, and verifies `CharacterSelectionWheel` timestep restoration.
- **Phase 04 Documentation Suite (`Docs/`):**
  - `PHASE_04_IMPLEMENTATION_REPORT.md`, `PHASE_03_RECOVERY_VERIFICATION.md`, `GENUINE_ANIMATION_INVENTORY.md`, `ANIMATION_LICENSE_REGISTER.md`, `HUMANOID_AVATAR_VALIDATION.md`, `CHARACTER_PREFAB_VERIFICATION.md`, `ANIMATION_BLEND_TREE_VERIFICATION.md`, `FOOT_IK_VERIFICATION.md`, `SMOOTH_MOVEMENT_QA.md`, `CHARACTER_SWITCHING_QA.md`, `CAMERA_RESPONSIVENESS_REPORT.md`, `PHASE_04_PERFORMANCE_REPORT.md`.

### Changed & Fixed
- **`CharacterModelImporter.cs`:** Removed `CreateProceduralClip` constant-curve placeholder; added `ValidateNonPlaceholderClip` validator, `UpperBodyMask.mask`, `AOC_PoliceArmor.overrideController`, and functional prefab generation (`PF_OfficerLourduraj`, `PF_PoliceArmor`, `PF_StrengthHeroRaj`, `PF_WaterGirl`).
- **`CentralizedPlayerController.cs`:** Added Coyote Time (`0.15s`), Jump Buffering (`0.12s`), Air Control (`0.65f`), smooth `Slerp` turns, `SetCharacterID()`, and `ResetMotion()`.
- **`CharacterAnimationController.cs`:** Added smooth Foot IK weight blending, pelvis height adjustment on stairs/slopes, and dynamic `UpperBodyCombat` layer weight blending.
- **`CharacterSelectionWheel.cs`:** Added `Time.fixedDeltaTime` scaling during bullet-time plus `CancelWheel()`, `OnDisable()`, and `OnApplicationPause()` restoration.
- **`CharacterSwitchManager.cs` & `ImprovedCameraController.cs`:** Added `ImprovedCameraController.SetTarget()` handoff, `ResetMotion()` on switch-out, and `WaitForSecondsRealtime`.
- **`CinematicManager.cs`:** Added 1-frame guard before restoring `InputContext.Gameplay` so cutscene skipping cannot trigger jump on the same frame.

---

## [V0.4.0-Phase03] — 2026-12-04 (Realistic Character Production, Skeletal Rigging & Smooth Animation Foundation)

### Added
- **Blender 4.5.16 LTS Continuous-Manifold Character Pipeline (`Tools/Blender/`):**
  - `character_modeling_utils.py`: Manifold ring-bridging and path-extrusion builders for organic limbs, sculpted faces, and 18-bone Humanoid armatures.
  - `generate_officer_lourduraj.py`: Comic-accurate Blue Police Uniform Officer Lourduraj (5,570 vertices).
  - `generate_police_armor.py`: Segmented blue/silver Police Armor with glowing cyan arc core (5,328 vertices).
  - `generate_strength_hero_raj.py`: Heavy muscular black-and-gold Strength Hero Raj (6,886 vertices).
  - `generate_water_girl.py`: Athletic female Water Girl with flowing azure hair and blue/cyan hydro suit (6,036 vertices).
  - `render_character_preview.py`: Bright neutral daylight studio multi-angle renderer (`Assets/Art/Screenshots/*`).
- **Unity Humanoid Rigging, Blend Trees & Presentation (`UnityProject/Assets/`):**
  - `CharacterAnimationController.cs`: Zero-allocation hash-cached Animator integration (`MoveSpeed`, `MoveX`, `MoveY`, `Grounded`, `VerticalVelocity`, `Sprinting`, `CombatState`, `CharacterMode`, `AbilityState`) + 2-Bone Foot IK.
  - `CharacterModelImporter.cs`: Automated Humanoid Avatar import & `CharacterAnimatorBuilder` generating `AC_OfficerLourduraj`, `AC_StrengthHeroRaj`, and `AC_WaterGirl` controllers with 2D Freeform Blend Trees.
  - `CharacterPresentationManager.cs`: Orbit/zoom showcase controller with Daylight/Evening coastal lighting toggle (`L`) and preset view angles (`F1–F4`).
  - `Phase03CharacterTests.cs`: Automated verification for FBX existence, Humanoid importer setup, Animator parameter hashes, and Bullet-Time `fixedDeltaTime` restoration.
- **Phase 03 Documentation Suite (`Docs/`):**
  - `PHASE_03_IMPLEMENTATION_REPORT.md`, `CHARACTER_DESIGN_REGISTER.md`, `OFFICER_LOURDURAJ_MODEL_REPORT.md`, `POLICE_ARMOR_MODEL_REPORT.md`, `STRENGTH_HERO_RAJ_MODEL_REPORT.md`, `WATER_GIRL_MODEL_REPORT.md`, `MEHAZODE_DESIGN_FOUNDATION.md`, `HUMANOID_RIG_VERIFICATION.md`, `ANIMATION_ASSET_INVENTORY.md`, `ANIMATION_BLEND_TREE_REPORT.md`, `CHARACTER_GRAPHICS_REPORT.md`, `CHARACTER_PERFORMANCE_REPORT.md`.

### Changed
- `CentralizedPlayerController.cs`: Exposed `CurrentVelocity`, `MaxSprintSpeed`, and `IsSprinting` properties for zero-allocation Animator synchronization.
- `Docs/POWER_UNKNOWN_MASTER_ROADMAP.md` & `README.md`: Updated to Phase 03 completion.

---

## [V0.4.0-Phase02] — 2026-11-30 (Comic-Based Three-Character Gameplay, Smooth Controls & Zero-Cost Development)

### Added
- **Private Comic Vault Isolation (`D:\Development\PowerUnknown-Private\StorySource\`):** Safely archived the founder's 34-page original source comic *Power Unknown: The Intro* outside Git tracking.
- **Three-Character Roster Architecture (`Assets/Scripts/Characters/`):**
  - `PlayableCharacterID.cs`: Strictly defines exactly 3 playable character slots (Officer Lourduraj = 0, Strength Hero Raj = 1, Water Girl = 2).
  - `OfficerGameplayMode.cs`: Implements 4 sequential gameplay modes for Officer Lourduraj in a single slot (Normal Officer, Riot Police Armor, Police Vehicle, Mehazode).
  - `CharacterDefinition.cs`: Modular scriptable character configuration containing movement profiles, ability metrics, and camera distance mappings.
  - `CharacterRuntimeState.cs`: Independent persistence for health, energy, world position, rotation, armor durability (250), Mehazode shield integrity (1500), and vehicle occupancy.
  - `CharacterSwitchManager.cs`: Singleton coordinator managing input ownership, camera handoffs, and ambient standby behavior.
  - `CharacterAIController.cs`: Ambient standby state machine for inactive heroes to maintain realistic world presence without physics jitter.
  - `OfficerMehazodeController.cs`: Tactical mode switching (`T`), Kevin AI holographic radar scanning (`RMB`), plasma cannon artillery (`LMB`), and vertical rocket thrusters (`Space`).
  - `StrengthHeroRajController.cs`: Heavy brawler mechanics including Seismic Ground Slam (`Q`), Super Heavy Object Grab & Throw (`E`), and Titanium Guard (`RMB`).
  - `WaterGirlController.cs`: Hydro-kinetic continuous water beam (`LMB`), bullet-deflecting Aquatic Barrier (`RMB`), and Operation Freeze cryo-wave (`Q`).
  - `CentralizedPlayerController.cs`: Kinematic locomotion motor with smooth acceleration, slope projection (45°), step-up offset (0.4m), coyote time (0.15s), and jump buffering (0.12s).
- **GTA V-Style Character Selection Wheel (`Assets/Scripts/UI/CharacterSelectionWheel.cs`):**
  - Radial 3-slice HUD interface with slow-motion time dilation (`Time.timeScale = 0.2f`).
  - Live character portrait display, real-time HP/Energy telemetry bars, and instantaneous commitment upon releasing `Left Alt`.
  - Direct hotkey selection support via number keys `1`, `2`, and `3`.
- **Zero-Cost Motion Comic & Cinematic Pipeline (`Assets/Scripts/Cinematics/CinematicManager.cs`):**
  - Unity `VideoPlayer` architecture with bilingual subtitle rendering (Tamil dialogue voiceover + English translation).
  - Deterministic input locking (`InputContext.Cutscene`) and graceful fallback for missing media.
  - Player skip handling (`Space`, `Enter`, Gamepad South) after 1.0s minimum view time.
- **Automated Phase 02 Test Suite (`Assets/Tests/Editor/Phase02CharacterTests.cs`):**
  - Unit tests verifying 3 roster slots, 4 officer modes, state independence, input context locking, and wheel math.
- **Comprehensive Phase 02 Documentation Suite (`Docs/`):**
  - `Docs/PHASE_02_IMPLEMENTATION_REPORT.md`
  - `Docs/CHARACTER_ROSTER.md`
  - `Docs/CHARACTER_SWITCHING_ARCHITECTURE.md`
  - `Docs/CHARACTER_STATE_SYSTEM.md`
  - `Docs/OFFICER_MEHAZODE_ARCHITECTURE.md`
  - `Docs/STRENGTH_HERO_RAJ_PROFILE.md`
  - `Docs/WATER_GIRL_PROFILE.md`
  - `Docs/INPUT_ARCHITECTURE.md`
  - `Docs/SMOOTH_MOVEMENT_REPORT.md`
  - `Docs/CAMERA_SMOOTHNESS_REPORT.md`
  - `Docs/ANIMATION_ARCHITECTURE.md`
  - `Docs/GRAPHICS_QUALITY_STANDARDS.md`
  - `Docs/FREE_ASSET_REGISTER.md`
  - `Docs/GOOGLE_FLOW_CINEMATIC_PIPELINE.md`
  - `Docs/FRAME_PACING_REPORT.md`
  - `Docs/GAMEPLAY_QA_CHECKLIST.md`

### Changed
- **Centralized Input Manager (`Assets/Scripts/Core/GameInputManager.cs`):**
  - Introduced context-sensitive input states (`Gameplay`, `Vehicle`, `CharacterWheel`, `Mehazode`, `Cutscene`, `Menu`).
  - Added strict vector normalization for diagonal movement preventing double-speed exploits.
  - Integrated full gamepad analog stick deadzones (0.15) and trigger handling.
- **Updated Project Documentation:**
  - `Docs/POWER_UNKNOWN_MASTER_ROADMAP.md`: Marked Phase 02 complete, Phase 03 upcoming.
  - `Docs/GAMEPLAY_ACCEPTANCE_CRITERIA.md`: Added Section 6 for multi-character switching metrics.
  - `INPUT_BINDINGS.md`: Updated with full 3-character wheel and comic abilities.
  - `README.md`: Updated badge and added Section 3.1 detailing Phase 02 gameplay systems.

---

## [V0.4.0-Phase01] — 2026-11-30 (Official Project Rebranding, Security, Recovery & Quality Foundation)

### Changed & Rebranded
- **Official Title Ratified:** Formally rebranded project to **POWER UNKNOWN**.
- **Official Game World:** Designated the coastal municipality as **Karaikadu**.
- **Unity Project Settings:** Updated `companyName` to `CSVS IT Tech` and `productName` to `Power Unknown`.
- **UI & HUD Telemetry:** Updated in-game telemetry banners, GPS radar, and district maps from Karaikal to Karaikadu.
- **Main Menu Branding:** Updated title to `POWER UNKNOWN`, subtitle to `KARAIKADU`, and version string to `PHASE 01 · V0.4.0 DEV`.

### Added & Documented
- **20-Phase Master Development Roadmap (`Docs/POWER_UNKNOWN_MASTER_ROADMAP.md`):** Complete roadmap spanning Phase 01 through Phase 20 release candidate.
- **Official Project Charter (`Docs/POWER_UNKNOWN_PROJECT_CHARTER.md`):** Defining IP boundaries, hardware baselines (Intel Core i3 / UHD 630), and studio governance.
- **Phase 01 Implementation Report (`Docs/PHASE_01_IMPLEMENTATION_REPORT.md`):** Execution summary of security audits, clean clone recovery, and test verifications.
- **Repository Security Audit (`Docs/REPOSITORY_SECURITY_AUDIT.md`):** Verified 0 exposed credentials/tokens; documented public visibility recommendation.
- **Clean Clone Recovery Report (`Docs/CLEAN_CLONE_RECOVERY_REPORT.md`):** 100% verified isolated clone at `D:\Development\CSVS-GodMode-Recovery-Test`.
- **Current Game System Audit (`Docs/CURRENT_GAME_SYSTEM_AUDIT.md`):** Ground-truth audit of all 21 game systems with maturity classifications.
- **Open-Source Architectural Research (`Docs/OPEN_SOURCE_RESEARCH_REGISTER.md`):** Architectural analysis of Godot, LibGDX, Cocos2d-x, and REA.
- **Asset Quality Standards (`Docs/ASSET_QUALITY_STANDARDS.md`):** Poly budgets, edge loop flows, bone limits, and PBR texture specifications.
- **Gameplay Acceptance Criteria (`Docs/GAMEPLAY_ACCEPTANCE_CRITERIA.md`):** Latency, velocity, camera, and vehicle stability QA metrics.
- **Phase 02 Story Input Template (`Docs/PHASE_02_STORY_INPUT_TEMPLATE.md`):** Questionnaire for founder narrative direction.
- **Automated Windows Standalone Builder (`PowerUnknownWindowsBuilder.cs`):** Compiling canonical `PowerUnknown.exe`.

### Fixed
- Fixed mission test assertions in `V030FeatureTests.cs` and added public `AllMissions` accessor to `MissionSystem.cs`.

---

## [V0.3.0] — 2026-11-27 (Blender 3D Asset Pipeline & Playable Alpha Vertical Slice)

### Added
- **Verified Blender 4.5.16 LTS Asset Pipeline (`Tools/Blender/`)**:
  - Developed automated headless Python generation scripts for rapid, reproducible 3D asset creation:
    - `generate_hero.py`: Armored superhero character model with dark navy/cobalt plating, brushed silver chevron trim, glowing cyan visor optics, and aerodynamic cape.
    - `generate_auto_rickshaw.py`: 3-wheel South Indian auto-rickshaw featuring yellow canopy, black passenger tub, chrome steering fork, circular headlight with guard, and detailed wheels.
    - `generate_commercial_building.py`: 3-storey South Indian commercial bazaar with 3 shop shutter bays, sunshade chajjas, fascia signboards, and rooftop Sintex water tanks.
    - `generate_motorcycle.py`: 150cc commuter motorcycle with sculpted red fuel tank, stepped seat, telescopic forks, and chrome exhaust.
    - `generate_street_props.py`: 8.5m concrete power distribution pole with cylindrical transformer, crossarms, ceramic insulators, and streetlight fixture.
    - `export_unity_assets.py`: Batch pipeline runner saving `.blend` master files to `D:\Development\CSVS-GodMode\BlenderAssets\` and exporting optimized `.fbx` models directly to `UnityProject\Assets\Art\Models\`.
- **Unity Asset Bridge & Vertical Slice (`BlenderAssetBridge.cs` & `KaraikalVerticalSliceManager.cs`)**:
  - Created runtime/editor asset loader verifying FBX models, scale, meshes, and materials.
  - Constructed Phase 10 Playable Vertical Slice along Karaikal Bharathiyar Road featuring commercial bazaar shophouses, utility poles, auto-rickshaws, and motorcycles.
- **Automated V0.3 Test Suite (`V030BlenderAssetTests.cs` & `V030FeatureTests.cs`)**:
  - Added unit tests verifying Blender test asset import, hero armor geometry, auto-rickshaw 3-wheel configuration, commercial bazaar shopfronts, motorcycle frame, and vertical slice hierarchy.
  - Full automated test suite expanded to **53 passing tests**.
- **Comprehensive Documentation**:
  - Authored `BLENDER_PIPELINE_REPORT.md`, `ARCHITECTURE_MODEL_INVENTORY.md`, `HERO_RIG_VERIFICATION.md`, and `ASSET_GENERATION_REPORT.md`.

### Fixed
- Fixed method-versus-property access across `GameInputManager.cs` to ensure backward compatibility with V0.2.2 powers and flight systems.
- Resolved type ambiguity and missing namespace imports in `ThreatResponseManager.cs` and `MissionSystem.cs`.

---

## [V0.2.2] — 2026-11-26 (Realistic 3D Graphics, Character & Living Karaikal City)
