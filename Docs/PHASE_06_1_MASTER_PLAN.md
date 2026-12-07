# POWER UNKNOWN — PHASE 06.1 MASTER PLAN (06.1A–06.1J)

**Project:** POWER UNKNOWN (CSVS IT Tech)  
**Branch:** `develop/v0.4.0`  
**Baseline Commit:** `ced1053fc54a0efda45d94ffb612269388fed719`  
**Backup Build:** `Builds/Backup_Phase06/PowerUnknown.exe`  
**Phase 06.1 Build:** `Builds/Windows_Phase06_1/PowerUnknown.exe`  
**Status:** Implemented & Technically Verified (`105/105` tests). Visual acceptance **PENDING FOUNDER REVIEW**.

---

## Subphase Summary
| Subphase | Scope | Key Deliverables |
| :--- | :--- | :--- |
| **06.1A** | Facial & Body Mesh Recovery + `CharacterFaceLab.unity` (`F4`) | Restored MPFB macro proportions, removed `z < 1.05` arm deletion & `joint-*` eyelid cubes, generated PBR skin/eye/beard textures, built `CharacterFaceLab.unity` + `Phase061FaceLabInspectorHUD.cs` |
| **06.1B** | Scientific Anatomy & Biomechanics | `HumanBiomechanicsController.cs` (joint limits, CoM lean, support-foot detection, landing compression, chest/shoulder/head-stabilized breathing), multi-region `PoseDrivenMuscleController.cs` |
| **06.1C** | Complete Human Locomotion & Postures | `CentralizedPlayerController.cs` (`PlayerActionState`, Walk toggle `CapsLock`, Crouch `C`, Prone `X`, Sit/Stand `Z` via `InteractiveSeatAnchor`, Dodge `B`, Vault `Space`, overhead clearance `SphereCastAll`) |
| **06.1D** | Complete Keyboard, Mouse & Gamepad Controls | `GameInputManager.cs` (expanded `InputContext`, sensitivity/deadzone/invertY, gamepad & PC parity) |
| **06.1E** | Melee, Shooting, Aiming, Powers & Lab (`F8`) | `PlayerCombatController.cs`, `CombatTrainingTarget.cs`, `CombatControlsLabBuilder.cs`, `CombatControlsLab.unity` |
| **06.1F** | Body Physics & Ragdoll Recovery | `HumanoidRagdollController.cs` (`ApplyDirectionalImpact`, clearance-checked `RecoverFromRagdoll`), `SecondarySpringBone.cs` |
| **06.1G** | Environmental Physics & Interactions | `InteractiveSeatAnchor.cs`, `InteractiveDoor.cs`, `BreakablePhysicsProp.cs`, `WaterVolume.cs`, `InteractivePhysicsProp.cs` (`ApplyImpulse`) |
| **06.1H–I** | Graphics, Camera, Audio & Quality Profiles | `ImprovedCameraController.cs` (over-the-shoulder aim & `V` first-person), `ProceduralGameAudio.cs`, `GraphicsProfileManager.cs` (`Low`/`Medium`/`High`), `Phase05GameplayHUD.cs` (`Esc` pause menu, `F4`–`F8`) |
| **06.1J** | Tests, Benchmarks, Visual Evidence & Build | `Phase061ComprehensiveTests.cs` (`105/105` passed), `Builds/Windows_Phase06_1/PowerUnknown.exe`, `SHA256_MANIFEST.txt` |
