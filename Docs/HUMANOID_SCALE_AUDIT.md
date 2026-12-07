# HUMANOID SCALE AUDIT

**Project:** POWER UNKNOWN (CSVS IT Tech)

## Verified Character Heights & Grounding
| Hero Slot | Target Height | Body Vertex Count (Post-Prune) | Grounding Method |
| :--- | :--- | :--- | :--- |
| `OfficerLourduraj` | `1.857m` | `7,840` | 8-corner world-space AABB `minY` offset + `footSoleOffset = 0.092f` |
| `StrengthHeroRaj` | `2.068m` | `5,020` | 8-corner world-space AABB `minY` offset + `footSoleOffset = 0.092f` |
| `WaterGirl` | `1.753m` | `9,190` | 8-corner world-space AABB `minY` offset + `footSoleOffset = 0.092f` |

## Audit Outcome
- All three heroes pass `Avatar.isValid` and `Avatar.isHuman` in Unity 6000.0.84f1 LTS.
- Relative stature differences (`WaterGirl < OfficerLourduraj < StrengthHeroRaj`) are preserved cleanly in `Karaikadu_VisualSlice.unity` and `HumanSimulationLab.unity`.
