# PROFESSIONAL ANIMATION QA (PHASE 06.2B)

- **Single Authoritative Controller:** `CentralizedPlayerController.cs` with `Animator.applyRootMotion = false` prevents animation root motion and `CharacterController` movement from competing.
- **Foot Grounding & Biomechanics:** `CharacterAnimationController.cs` (`footSoleOffset = 0.092f`, `SolveFootIK`, crouch/sit/prone pelvis IK) + `HumanBiomechanicsController.cs` (joint hinge clamping, CoM balance lean, landing compression, and chest/shoulder/head-stabilized breathing).
- **Verified Clip Categories:** Idle, Walk, Run, Sprint, Jump, Fall, Landing, Melee, and Ability animations mapped across all 3 Humanoid Avatars (`Avatar.isValid == true`, `Avatar.isHuman == true`).
