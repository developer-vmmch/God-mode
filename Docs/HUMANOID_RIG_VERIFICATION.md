# HUMANOID RIG VERIFICATION REPORT
**Engine:** Unity 6 LTS (6000.0.84f1) | **Pipeline:** Blender 4.5.16 LTS FBX Export  

## 1. Standard 18-Bone Hierarchy
All four humanoid assets (`OfficerLourduraj.fbx`, `PoliceArmor.fbx`, `StrengthHeroRaj.fbx`, `WaterGirl.fbx`) implement the identical Unity Humanoid-compatible bone structure:
- **Central:** `Hips` → `Spine` → `Chest` → `Neck` → `Head`
- **Arms:** `Left/RightShoulder` → `Left/RightUpperArm` → `Left/RightLowerArm` → `Left/RightHand`
- **Legs:** `Left/RightUpperLeg` → `Left/RightLowerLeg` → `Left/RightFoot`

## 2. Import & Binding Configuration
- `CharacterModelImporter.cs` (`AssetPostprocessor`) automatically configures `ModelImporterAnimationType.Human` and `CreateFromThisModel` Avatar setup for all FBXs under `Assets/Art/Models/Characters/`.
- Exported with `axis_forward='-Z'`, `axis_up='Y'`, `apply_unit_scale=True`, and `add_leaf_bones=False` for clean Unity orientation (`+Z` forward, `+Y` up).
