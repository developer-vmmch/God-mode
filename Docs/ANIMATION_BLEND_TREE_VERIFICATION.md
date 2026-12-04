# ANIMATION BLEND TREE VERIFICATION
**Controllers:** `AC_OfficerLourduraj`, `AC_StrengthHeroRaj`, `AC_WaterGirl`, `AOC_PoliceArmor`  

- **Layer 0 (`Locomotion_BlendTree`):** `FreeformDirectional2D` driven by `MoveX` and `MoveY`, blending `Idle`, `WalkForward`, `Jog`, `Run`, `WalkBackward`, `StrafeLeft`, `StrafeRight`.
- **Sprint & Airborne:** `Sprint` (`Sprinting && MoveSpeed > 0.7`), `JumpStart` (`!Grounded && VerticalVelocity > 0.5`), `Falling`, `Landing` (`SoftLanding` / `HeavyLanding`).
- **Layer 1 (`UpperBodyCombat`):** Masked via `UpperBodyMask.mask` (legs excluded), weight dynamically blended from `0f` (idle) to `1f` (`CombatState > 0`).
