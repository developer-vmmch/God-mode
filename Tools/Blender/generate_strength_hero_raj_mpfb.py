# generate_strength_hero_raj_mpfb.py — POWER UNKNOWN V0.5.0 (Phase 05B)
# CSVS IT Tech — Professional MPFB 2.0.18 Character Production: Strength Hero Raj
# Muscular South Indian male superhero, dark hair + full beard, sleeveless black-and-gold
# superhero costume, gold V-emblem & chest core, forearm-aligned gold gauntlets + amber energy bands.

import bpy
import bmesh
import os
import math
from mathutils import Vector

from bl_ext.user_default.mpfb.services import HumanService, AssetService

BLEND_OUT  = r"D:\Development\CSVS-GodMode\BlenderAssets\StrengthHeroRaj_MPFB.blend"
FBX_OUT    = r"D:\Development\CSVS-GodMode\UnityProject\Assets\Art\Models\Characters\StrengthHeroRaj.fbx"
RENDER_DIR = r"D:\Development\CSVS-GodMode\UnityProject\Assets\Art\Screenshots"

def make_pbr_mat(name, base_color, roughness=0.5, metallic=0.0, sss=0.0, emission=None, emission_strength=0.0):
    mat = bpy.data.materials.new(name=name)
    mat.use_nodes = True
    bsdf = mat.node_tree.nodes.get("Principled BSDF")
    if bsdf:
        bsdf.inputs["Base Color"].default_value = base_color
        bsdf.inputs["Roughness"].default_value = roughness
        bsdf.inputs["Metallic"].default_value = metallic
        if sss > 0.0 and "Subsurface Weight" in bsdf.inputs:
            bsdf.inputs["Subsurface Weight"].default_value = sss
        if emission is not None and "Emission Color" in bsdf.inputs:
            bsdf.inputs["Emission Color"].default_value = emission
            bsdf.inputs["Emission Strength"].default_value = emission_strength
    return mat

def set_material_tint(obj, base_color, roughness=0.65, metallic=0.05):
    if not obj or not obj.data or not obj.data.materials:
        return
    for mat in obj.data.materials:
        if mat and mat.use_nodes:
            bsdf = mat.node_tree.nodes.get("Principled BSDF")
            if bsdf:
                for link in list(bsdf.inputs["Base Color"].links):
                    mat.node_tree.links.remove(link)
                bsdf.inputs["Base Color"].default_value = base_color
                bsdf.inputs["Roughness"].default_value = roughness
                bsdf.inputs["Metallic"].default_value = metallic

def bind_accessory_to_bone(obj, armature, bone_name):
    vg = obj.vertex_groups.new(name=bone_name)
    vg.add([v.index for v in obj.data.vertices], 1.0, 'REPLACE')
    obj.parent = armature
    mod = obj.modifiers.new(name="Armature", type='ARMATURE')
    mod.object = armature

def find_bone_world_pos(armature, candidates):
    for name in candidates:
        if name in armature.data.bones:
            b = armature.data.bones[name]
            return armature.matrix_world @ b.head_local, armature.matrix_world @ b.tail_local, name
    return Vector((0, 0, 1.0)), Vector((0, 0, 1.1)), candidates[0]

def get_front_surface_y(obj, z_min, z_max, x_min=-0.22, x_max=0.22):
    best_y = 0.0
    found = False
    for v in obj.data.vertices:
        w = obj.matrix_world @ v.co
        if z_min <= w.z <= z_max and x_min <= w.x <= x_max:
            if not found or w.y < best_y:
                best_y = w.y
                found = True
    return best_y if found else -0.14

def render_studio_views(prefix):
    os.makedirs(RENDER_DIR, exist_ok=True)
    scene = bpy.context.scene
    scene.render.engine = 'BLENDER_EEVEE_NEXT' if 'BLENDER_EEVEE_NEXT' in [e.identifier for e in bpy.types.RenderSettings.bl_rna.properties['engine'].enum_items] else 'CYCLES'
    scene.render.resolution_x = 720
    scene.render.resolution_y = 960
    scene.render.image_settings.file_format = 'PNG'

    bpy.ops.object.light_add(type='SUN', location=(2.0, -3.0, 4.0))
    sun = bpy.context.active_object
    sun.data.energy = 3.5
    sun.rotation_euler = (math.radians(55), 0, math.radians(25))

    bpy.ops.object.light_add(type='AREA', location=(-1.5, -2.5, 2.0))
    fill = bpy.context.active_object
    fill.data.energy = 110.0
    fill.data.size = 2.5

    bpy.ops.object.camera_add()
    cam = bpy.context.active_object
    scene.camera = cam

    views = [
        ("front",   (0.0, -3.4, 1.05), (math.radians(88), 0, 0)),
        ("back",    (0.0,  3.4, 1.05), (math.radians(88), 0, math.radians(180))),
        ("side",    (3.4,  0.0, 1.05), (math.radians(88), 0, math.radians(90))),
        ("closeup", (0.0, -0.95, 1.74), (math.radians(88), 0, 0)),
    ]
    for name, loc, rot in views:
        cam.location = loc
        cam.rotation_euler = rot
        scene.render.filepath = os.path.join(RENDER_DIR, f"{prefix}_{name}.png")
        bpy.ops.render.render(write_still=True)

def build_raj_mpfb():
    bpy.ops.wm.read_factory_settings(use_empty=True)

    # 1. Muscular South Indian Male Superhero (~1.96m)
    macro = {
        "gender": 1.0,
        "age": 0.45,
        "muscle": 1.0,
        "weight": 0.55,
        "proportions": 0.72,
        "height": 0.80,
        "cupsize": 0.0,
        "firmness": 0.85,
        "race": {"asian": 0.55, "caucasian": 0.25, "african": 0.20}
    }
    basemesh = HumanService.create_human(
        mask_helpers=True,
        detailed_helpers=True,
        extra_vertex_groups=True,
        feet_on_ground=True,
        scale=0.1,
        macro_detail_dict=macro
    )
    basemesh.name = "StrengthHeroRaj_Body"

    mat_skin  = make_pbr_mat("M_Raj_Skin", (0.42, 0.23, 0.14, 1.0), roughness=0.48, metallic=0.0, sss=0.05)
    mat_beard = make_pbr_mat("M_Raj_Beard", (0.035, 0.025, 0.02, 1.0), roughness=0.80, metallic=0.0)
    basemesh.data.materials.clear()
    basemesh.data.materials.append(mat_skin)
    basemesh.data.materials.append(mat_beard)

    # 2. Add mixamo_unity 64-bone rig
    armature = HumanService.add_builtin_rig(basemesh, "mixamo_unity", import_weights=True)
    armature.name = "StrengthHeroRaj_Armature"

    def equip_asset(category, preferred_names, asset_type):
        assets = AssetService.get_asset_list(category)
        for name in preferred_names:
            if name in assets:
                path = assets[name]["full_path"] if isinstance(assets[name], dict) and "full_path" in assets[name] else assets[name]
                if isinstance(path, str) and not os.path.isabs(path):
                    path = AssetService.find_asset_absolute_path(path, category)
                obj = HumanService.add_mhclo_asset(path, basemesh, asset_type=asset_type, subdiv_levels=0, set_up_rigging=True, interpolate_weights=True)
                print(f"[MPFB Raj] Equipped {category}/{name} -> {obj.name if obj else 'None'}")
                return obj
        return None

    eyes_obj  = equip_asset("eyes", ["Low-poly", "High-poly"], "Eyes")
    brows_obj = equip_asset("eyebrows", ["Eyebrow003", "Eyebrow001"], "Eyebrows")
    hair_obj  = equip_asset("hair", ["Ponytail01", "Short03", "Short02"], "Hair")
    suit_obj  = equip_asset("clothes", ["Male casualsuit02", "Male casualsuit01", "Male worksuit01"], "Clothes")
    shoes_obj = equip_asset("clothes", ["Shoes03", "Shoes01", "Shoes02"], "Clothes")

    HumanService.refit(basemesh)

    if hair_obj:
        set_material_tint(hair_obj, (0.02, 0.02, 0.025, 1.0), roughness=0.65, metallic=0.05)
    if brows_obj:
        set_material_tint(brows_obj, (0.02, 0.02, 0.025, 1.0), roughness=0.80, metallic=0.0)
    if shoes_obj:
        set_material_tint(shoes_obj, (0.04, 0.04, 0.05, 1.0), roughness=0.30, metallic=0.35)

    head_pos, _, head_bone     = find_bone_world_pos(armature, ["mixamorig:Head", "Head"])
    chest_pos, _, chest_bone   = find_bone_world_pos(armature, ["mixamorig:Spine2", "Spine2"])
    hips_pos, _, hips_bone     = find_bone_world_pos(armature, ["mixamorig:Hips", "Hips"])
    l_arm_pos, _, _            = find_bone_world_pos(armature, ["mixamorig:LeftArm", "LeftArm"])
    l_fore_h, l_fore_t, l_fore_bone = find_bone_world_pos(armature, ["mixamorig:LeftForeArm", "LeftForeArm"])
    r_fore_h, r_fore_t, r_fore_bone = find_bone_world_pos(armature, ["mixamorig:RightForeArm", "RightForeArm"])

    # 3. Make Suit Sleeveless (trim arms beyond shoulder) + Remove Suit Mask so muscular bare arms show
    if suit_obj:
        for mod in list(basemesh.modifiers):
            if mod.type == 'MASK' and 'casualsuit' in mod.name.lower():
                basemesh.modifiers.remove(mod)

        arm_cut_x = abs(l_arm_pos.x) + 0.03
        bm = bmesh.new()
        bm.from_mesh(suit_obj.data)
        bm.verts.ensure_lookup_table()
        to_del = [v for v in bm.verts if abs((suit_obj.matrix_world @ v.co).x) > arm_cut_x and (suit_obj.matrix_world @ v.co).z > hips_pos.z]
        bmesh.ops.delete(bm, geom=to_del, context='VERTS')
        bm.normal_update()
        for v in bm.verts:
            v.co += v.normal * 0.004
        bm.to_mesh(suit_obj.data)
        bm.free()

        mat_black = make_pbr_mat("M_Raj_SuitBlack", (0.04, 0.042, 0.05, 1.0), roughness=0.45, metallic=0.18)
        mat_gold  = make_pbr_mat("M_Raj_Gold", (0.92, 0.70, 0.16, 1.0), roughness=0.22, metallic=0.92)
        suit_obj.data.materials.clear()
        suit_obj.data.materials.append(mat_black)
        suit_obj.data.materials.append(mat_gold)

        waist_z = hips_pos.z + 0.05
        for poly in suit_obj.data.polygons:
            w = suit_obj.matrix_world @ poly.center
            v_z = chest_pos.z + 0.02 + abs(w.x) * 0.60
            is_chest_v = (w.y < -0.04) and (abs(w.z - v_z) < 0.040) and (abs(w.x) < 0.18)
            is_belt = abs(w.z - waist_z) < 0.032
            is_thigh_trim = (w.z < waist_z - 0.10) and (w.z > 0.45) and (abs(w.x) > 0.14) and (w.y < 0.03)
            poly.material_index = 1 if (is_chest_v or is_belt or is_thigh_trim) else 0

    # 4. Glowing Amber Chest Core + Forearm-Aligned Gold Gauntlets & Amber Energy Bands
    mat_gold_g = make_pbr_mat("M_Raj_GauntletGold", (0.92, 0.70, 0.16, 1.0), roughness=0.20, metallic=0.94)
    mat_amber  = make_pbr_mat("M_Raj_AmberCore", (1.0, 0.72, 0.12, 1.0), roughness=0.15, metallic=0.1, emission=(1.0, 0.68, 0.10, 1.0), emission_strength=3.5)

    ref_mesh = suit_obj if suit_obj else basemesh
    chest_front_y = get_front_surface_y(ref_mesh, chest_pos.z, chest_pos.z + 0.14, -0.06, 0.06)
    bpy.ops.mesh.primitive_cylinder_add(vertices=24, radius=0.042, depth=0.016, location=(0.0, chest_front_y - 0.008, chest_pos.z + 0.06), rotation=(math.radians(82), 0, 0))
    core = bpy.context.active_object
    core.name = "Raj_ChestCore"
    core.data.materials.append(mat_amber)
    bind_accessory_to_bone(core, armature, chest_bone)

    for side, f_head, f_tail, f_bone in [("L", l_fore_h, l_fore_t, l_fore_bone), ("R", r_fore_h, r_fore_t, r_fore_bone)]:
        axis = (f_tail - f_head)
        if axis.length < 0.01:
            axis = Vector((1 if side == "L" else -1, 0, -0.5))
        mid = f_head.lerp(f_tail, 0.55)
        rot_quat = Vector((0, 0, 1)).rotation_difference(axis.normalized())

        bpy.ops.mesh.primitive_cylinder_add(vertices=24, radius=0.056, depth=0.16, location=mid)
        g = bpy.context.active_object
        g.name = f"Raj_GoldGauntlet_{side}"
        g.rotation_mode = 'QUATERNION'
        g.rotation_quaternion = rot_quat
        bpy.ops.object.transform_apply(rotation=True)
        g.data.materials.append(mat_gold_g)
        bind_accessory_to_bone(g, armature, f_bone)

        band_pos = f_head.lerp(f_tail, 0.68)
        bpy.ops.mesh.primitive_cylinder_add(vertices=24, radius=0.060, depth=0.028, location=band_pos)
        band = bpy.context.active_object
        band.name = f"Raj_AmberBand_{side}"
        band.rotation_mode = 'QUATERNION'
        band.rotation_quaternion = rot_quat
        bpy.ops.object.transform_apply(rotation=True)
        band.data.materials.append(mat_amber)
        bind_accessory_to_bone(band, armature, f_bone)

    # 5. Full Beard & Mustache on Jawline Polygons (anchored to top of head)
    head_top_z = max((basemesh.matrix_world @ v.co).z for v in basemesh.data.vertices)
    chin_z_min = head_top_z - 0.235
    chin_z_max = head_top_z - 0.145
    for poly in basemesh.data.polygons:
        w = basemesh.matrix_world @ poly.center
        if chin_z_min <= w.z <= chin_z_max and w.y < -0.025 and abs(w.x) < 0.062:
            if not (abs(w.x) < 0.024 and (chin_z_max - 0.026) <= w.z <= (chin_z_max - 0.012)):
                poly.material_index = 1

    # 6. Save BLEND & Export FBX
    os.makedirs(os.path.dirname(BLEND_OUT), exist_ok=True)
    os.makedirs(os.path.dirname(FBX_OUT), exist_ok=True)
    bpy.ops.wm.save_as_mainfile(filepath=BLEND_OUT)
    bpy.ops.export_scene.fbx(
        filepath=FBX_OUT,
        use_selection=False,
        global_scale=1.0,
        apply_unit_scale=True,
        apply_scale_options='FBX_SCALE_ALL',
        axis_forward='-Z',
        axis_up='Y',
        add_leaf_bones=False,
        armature_nodetype='NULL',
        bake_anim=False
    )
    print(f"[MPFB Strength Hero Raj] Saved BLEND -> {BLEND_OUT}")
    print(f"[MPFB Strength Hero Raj] Exported FBX -> {FBX_OUT}")
    print(f"[MPFB Strength Hero Raj] Rig Bones: {len(armature.data.bones)}")

    render_studio_views("StrengthHeroRaj_MPFB")

if __name__ == "__main__":
    build_raj_mpfb()
