# HUMAN ANATOMY RESEARCH — MPFB 2.0.18 HERO PROPORTIONS

**Project:** POWER UNKNOWN (CSVS IT Tech)

## Character Anatomical Profiles
All three playable hero slots use MakeHuman/MPFB 2.0.18 parametric human topology mapped to Unity's 53-bone Humanoid rig:
1. **Officer Lourduraj:** Athletic adult male proportions (~`1.857m` height), broad shoulder girdle, tactical uniform & boots.
2. **Strength Hero Raj:** Heavy-musculature powerhouse proportions (~`2.068m` height), elevated chest/deltoid mass, reinforced `Muscle_Flex` shape key response.
3. **Water Girl (Kavitha):** Athletic adult female proportions (~`1.753m` height), corrected from earlier prototype scale, full boots and armor-suit topology.

## Mesh Cleanliness & Helper Removal
- MPFB internal `HelperGeometry` and `Delete.*` vertex groups are pruned in `bmesh` prior to FBX export (`Tools/Blender/add_mpfb_facial_rig_and_blendshapes.py`), leaving clean visible body meshes without modifier-bake stripping of shape keys.
