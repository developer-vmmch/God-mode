# SITTING, STANDING & CROUCH QA (PHASE 06.1C)

- **Sitting (`Z`):** `TrySitOrStand()` locates the nearest `InteractiveSeatAnchor` (`Lab_Bench` in `CombatControlsLab.unity`), seats the character flush on the surface (`InputContext.Sitting`), disables shooting/melee while seated, and restores the pre-sit position cleanly on `Z` or `Space`.
- **Crouch (`C`) & Prone (`X`):** Adjusts `CharacterController.height` (`1.15m` crouch, `0.55m` prone) and `CharacterAnimationController.OnAnimatorIK` pelvis offset (`-0.34f` / `-0.72f`).
- **Clearance Guard:** `HasOverheadClearance()` prevents standing through ceilings or low obstacles.
- **PlayMode Verification:** `CombatControlsLab_Postures_Sitting_Crouch_Prone_Dodge` passes in `TestResults_PlayMode.xml`.
