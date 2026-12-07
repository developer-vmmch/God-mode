# FICTIONAL SHOOTING GAMEPLAY QA (PHASE 06.1E)

- **Officer Lourduraj Sidearm (`PlayerCombatController.cs`):**
  - Over-the-shoulder aiming (`RMB` -> `ImprovedCameraController` aim distance `1.85m`).
  - Fictional blaster/sidearm firing (`LMB`, `0.18s` fire rate, `25f` abstract damage, raycast blocked by solid geometry).
  - Magazine (`12`) + Reserve (`60`) with `R` reload (`1.1s`), firing locked during reload, and **persistent ammo across character switching**.
  - Context-locked: cannot fire in `Menu`, `Cutscene`, `CharacterWheel`, or `Sitting`.
- **Verified:** `CombatControlsLab_Melee_Shooting_Reload_And_AmmoPersistence` passes in `TestResults_PlayMode.xml`.
