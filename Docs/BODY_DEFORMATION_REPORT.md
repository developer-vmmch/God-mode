# BODY DEFORMATION REPORT

**Project:** POWER UNKNOWN (CSVS IT Tech)

## Skinning, Masking & Muscle Response
- **Helper & Masked Geometry:** `HelperGeometry` and `Delete.*` vertex groups are stripped cleanly in `bmesh` before FBX export (`add_mpfb_facial_rig_and_blendshapes.py`), preventing helper-skirt artifacts under clothing.
- **Pose-Driven Muscle Tension:** `PoseDrivenMuscleController.cs` modulates the `Muscle_Flex` shape key in response to character exertion/pose.
- **Known Minor Visual Note:** On `StrengthHeroRaj_Body`, pruning `z < 1.05` leaves the character clean overall, with one tiny ~2cm skin spot visible at the rear crotch under the belt; documented for optional fine-tuning on founder review.
