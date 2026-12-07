# MELEE COMBAT ARCHITECTURE (PHASE 06.1E)

- **`PlayerCombatController.cs`:** Implements 3-step melee combo (`F`), block (`RMB` when unarmed), attack cooldown (`0.38s`), and `HashSet<Collider>` + `attackEventId` duplicate-hit prevention.
- **`CombatTrainingTarget.cs`:** Tracks `CurrentHealth`, `HitCount`, rejects duplicate `attackEventId` hits, applies directional impulse, and auto-resets after `4s`.
- **Verified:** Covered by `CombatControlsLab_Melee_Shooting_Reload_And_AmmoPersistence` in `TestResults_PlayMode.xml`.
