# CHARACTER PERFORMANCE REPORT (PHASE 05A)
**Target Hardware:** Intel Core i3-10105T, Intel UHD Graphics 630, 8 GB RAM (720p LOW @ 30 FPS)  

- **Officer Lourduraj MPFB Mesh:** 19,158 body vertices + `Male casualsuit01` (8,426 verts) + `Short02` + `Shoes01` + 53-bone `game_engine` rig.
- **Optimization:** Using `Low-poly` MPFB eyes (`subdiv_levels=0`), shared PBR materials, and zero-allocation `Animator.StringToHash` parameter updates in `CharacterAnimationController.cs`.
- **Runtime Benchmark:** Pending closing of open Unity Editor (`PID 5548`) to execute `Windows_Phase05A\PowerUnknown.exe` and capture live FPS/memory telemetry.
