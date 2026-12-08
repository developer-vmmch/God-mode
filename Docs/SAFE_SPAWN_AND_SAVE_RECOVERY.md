# SAFE SPAWN & SAVE RECOVERY (PHASE 07.2R)

- **Save Position Recovery:** `OpenWorldSaveSystem.SanitizePosArray()` now validates loaded coordinates against the developed playable sector (`X, Z ∈ [-240m, +240m]`, `Y >= -2m`). Any legacy or out-of-bounds/ocean save position recovers safely to `(0.0, 0.0, -1.5)` on Karaikadu Central Commercial Street while preserving health, energy, Officer mode, tutorial step, and active waypoint.
- **Default Spawn:** Verified `OfficerLourduraj` at `(0.0, 0.0, -1.5)` on `Karaikadu_BaseGround` (`Y = 0.000m`).
