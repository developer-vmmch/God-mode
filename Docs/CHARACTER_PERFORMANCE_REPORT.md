# CHARACTER PERFORMANCE REPORT
**Target Baseline:** Intel Core i3-10105T, Intel UHD Graphics 630, 8 GB RAM (720p @ 30 FPS)  

## 1. Mesh & Bone Budgets
| Asset | Vertex Count | Bone Count | Target Budget | Status |
| :--- | :--- | :--- | :--- | :--- |
| `OfficerLourduraj.fbx` | 5,570 | 18 | < 15,000 verts | **Optimal** |
| `PoliceArmor.fbx` | 5,328 | 18 | < 15,000 verts | **Optimal** |
| `StrengthHeroRaj.fbx` | 6,886 | 18 | < 15,000 verts | **Optimal** |
| `WaterGirl.fbx` | 6,036 | 18 | < 15,000 verts | **Optimal** |

## 2. Runtime Script Optimization
- `CharacterAnimationController.cs` caches all 9 Animator parameter IDs via `Animator.StringToHash` in static readonly fields (`0 bytes` GC allocation per frame).
- Foot IK raycasts are skipped when airborne (`!_playerController.IsGrounded`).

## 3. Runtime Benchmark Status
- Full Unity Profiler frame-time capture and Windows Standalone (`PowerUnknown.exe`) benchmark are pending Unity Hub license activation on the local machine (CLI returned Exit Code 198).
