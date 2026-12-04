# PHASE 04 PERFORMANCE REPORT
**Target Baseline:** Intel Core i3-10105T, Intel UHD Graphics 630, 8 GB RAM (720p @ 30 FPS / 33.3 ms budget)  

- **Asset Budgets:** All 4 character meshes are 5,328–6,886 vertices with 19 bones — well within low-spec integrated GPU budgets.
- **Script Allocations:** `CharacterAnimationController` uses static `Animator.StringToHash` IDs and skips Foot IK raycasts when airborne (`_footIKWeight <= 0.01f`).
- **Runtime Measurements:** Genuine FPS, 1% low, GC allocation, and Windows standalone (`PowerUnknown.exe`) measurements are **pending Unity Hub license activation** (CLI returned Exit Code 198). No numbers have been fabricated.
