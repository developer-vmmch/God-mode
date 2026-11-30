# Project Changelog: POWER UNKNOWN

All notable changes to this project are documented in this file in chronological order.
*Historical Note: Versions prior to V0.4.0 represent early technical prototypes developed under the preliminary working title "CSVS God Mode — City of Chaos".*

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
