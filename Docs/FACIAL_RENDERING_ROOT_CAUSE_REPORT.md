# FACIAL RENDERING ROOT CAUSE REPORT (PHASE 06.1A)

**Defect:** In Phase 06, Strength Hero Raj's face appeared missing/white/black and his exposed arms were missing in gameplay screenshots.

## Verified Root Causes
1. **Unbaked MPFB Macro Shape Keys (`Tools/Blender/add_mpfb_facial_rig_and_blendshapes.py`):**
   - `StrengthHeroRaj_MPFB.blend` stored Raj's `2.028m` muscular giant proportions as active MPFB macro shape keys (`$md-...`) on top of a `1.670m` base mesh.
   - Calling `obj.shape_key_clear()` before baking `from_mix=True` reset `StrengthHeroRaj_Body` down to `1.670m`, causing his head to sink inside his torso while his eyes (`low-poly`, `1.92m`), eyebrows (`eyebrow003`, `1.92m`), and ponytail (`2.038m`) floated above his collar.
2. **Coordinate-Based Deletion (`w_co.z < 1.05`):**
   - Deleting vertices below `z = 1.05m` removed Raj's hanging arms and hands alongside his covered legs.
   - Furthermore, `Delete.male_casualsuit02` masked 1,404 upper-arm/shoulder vertices even though Raj wears a sleeveless vest.
3. **Detached `joint-*` Eyelid Cubes & Missing Eye/Skin Textures:**
   - `joint-l-upperlid` / `joint-l-lowerlid` / `joint-r-*` (weight `<= 0.5`) were not in `HelperGeometry` and protruded as skin-colored cubes in front of Raj's and Water Girl's eyes.
   - Skin materials lacked diffuse/normal maps, and `low-poly` eyes lacked MPFB-aligned iris/sclera textures.

## Resolution
- Restored pre-Phase-06 `.blend` source files from commit `ceedd60` and stopped overwriting `.blend` files during FBX export.
- Implemented `bake_macro_shapekeys_into_basis()` (`from_mix=True`), removed `z < 1.05`, preserved Raj's arm/shoulder/head vertex groups, stripped `joint-*` helper cubes (`> 0.05`), merged `Orbicularis` weights to `Head`, and generated PBR skin + MPFB-aligned `T_Eye_Brown.png` / `T_Eye_Azure.png` textures.
