# MPFB 2.0.18 ASSET PIPELINE & GOOGLE FLOW REFERENCE PROMPTS
**Extension:** `bl_ext.user_default.mpfb` (Blender 4.5.16 LTS)  

## 1. Automated MPFB Pipeline
1. `HumanService.create_human(scale=0.1, feet_on_ground=True, macro_detail_dict=...)`
2. `HumanService.add_builtin_rig(basemesh, "game_engine", import_weights=True)` (53-bone Unity Humanoid rig with fingers)
3. `HumanService.add_mhclo_asset(...)` for `eyes`, `eyebrows`, `hair`, `clothes`, `shoes`
4. `HumanService.refit(basemesh)`
5. Material assignment (no plastic specular; realistic skin/fabric roughness) + bone-bound custom accessories (`ARMATURE` modifier + vertex group)
6. Export FBX (`axis_forward='-Z'`, `axis_up='Y'`, `add_leaf_bones=False`, `bake_anim=False`)

## 2. Google Flow Reference Sheet Prompts (0 Credits Spent — Prepared for Founder Use)
- **Officer Lourduraj:** `"Character turnaround reference sheet, front side back three-quarter view, realistic South Indian male police inspector, wavy black hair, trimmed beard and mustache, rich dark blue short-sleeve police uniform shirt with gold badge and shoulder epaulets, tactical duty belt, dark navy cargo trousers, neutral studio daylight, clean white background, game concept art"`
- **Strength Hero Raj:** `"Character turnaround reference sheet, front side back view, muscular Indian male superhero, black and gold tactical armored suit, gold chest emblem and belt, glowing amber forearm energy, neutral studio daylight, clean white background"`
- **Water Girl:** `"Character turnaround reference sheet, front side back view, athletic female superheroine, long flowing azure blue hair, sleek royal blue and silver hydro-kinetic suit with glowing cyan chest core, neutral studio daylight, clean white background"`
