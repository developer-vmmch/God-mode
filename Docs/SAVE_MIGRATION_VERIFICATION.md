# SAVE MIGRATION VERIFICATION (PHASE 07.2I)

- **Schema Version:** `saveSchemaVersion = 2` in `Assets/Scripts/Core/OpenWorldSaveSystem.cs`.
- **New Fields:** `hasCustomWaypoint`, `waypointX`, `waypointZ`, `mapThemeIndex`, `rotateMinimap`.
- **Migration & Safety:** Legacy `v0`/`v1` saves automatically upgrade to `v2`, default `rotateMinimap = true`, and run `SanitizePosArray` (replacing `NaN`/`Infinity` with `0` and clamping world coordinates to `[-1000m, +1000m]`).
- **Automated Verification:** `Phase072ComprehensiveTests.T06_SaveSchemaMigration_V1ToV2_SanitizesOutOfBoundsAndRestoresMapPrefs` — PASSED.
