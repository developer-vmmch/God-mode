# COMBAT AND CONTROLS LAB REPORT (PHASE 06.1E)

- **Scene:** `UnityProject/Assets/Scenes/CombatControlsLab.unity` (`CombatLabExit: 0`), accessible at runtime via **`F8`**.
- **Stations Included:**
  - 4x `CombatTrainingTarget` capsules (melee, aiming, shooting, cryo-freeze, duplicate-hit guard)
  - Light (`20kg`) and Heavy (`250kg`) `InteractivePhysicsProp` crates
  - `Lab_Bench` (`InteractiveSeatAnchor` for `Z` sit/stand)
  - `Vault_Obstacle` (`0.8m` low wall for `Space` vault)
  - `Crouch_Tunnel_Roof` (`1.45m` ceiling clearance test)
  - `Breakable_Prop` (`BreakablePhysicsProp`), `Interactive_Door` (`InteractiveDoor`), and `Water_Test_Pool` (`WaterVolume`).
- **Verified:** Passes `CombatControlsLab_Postures_Sitting_Crouch_Prone_Dodge`, `CombatControlsLab_Melee_Shooting_Reload_And_AmmoPersistence`, and `CombatControlsLab_Biomechanics_Breakable_Door_And_Profiles` in `TestResults_PlayMode.xml`.
