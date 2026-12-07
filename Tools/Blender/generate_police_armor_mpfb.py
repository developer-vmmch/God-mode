# generate_police_armor_mpfb.py — POWER UNKNOWN V0.5.0 (Phase 05B)
# CSVS IT Tech — Police Armor Design Foundation (Officer Lourduraj Transformation Mode)
# Uses Officer Lourduraj's MPFB anatomy & 64-bone mixamo_unity rig as fitting reference.
# Separate movable armor panels (ChestPlate, BackPack, Shoulders, Gauntlets, Greaves, Helmet)
# for future Phase 05C real-time transformation deployment.

import bpy
import bmesh
import os
import math
from mathutils import Vector

from bl_ext.user_default.mpfb.services import HumanService, AssetService

BLEND_OUT  = r"D:\Development\CSVS-GodMode\BlenderAssets\PoliceArmor_MPFB.blend"
FBX_OUT    = r"D:\Development\CSVS-GodMode\UnityProject\Assets\Art\Models\Characters\PoliceArmor.fbx"
RENDER_DIR = r"D:\Development\CSVS-GodMode\UnityProject\Assets\Art\Screenshots"

def make_pbr_mat(name, base_color, roughness=0.5, metallic=0.0, emission=None, emission_strength=0.0):
    mat = bpy.data.materials.new(name=name)
    mat.use_nodes = True
    bsdf = mat.node_tree.nodes.get("Principled BSDF")
    if bsdf:
        bsdf.inputs["Base Color"].default_value = base_color
        bsdf.inputs["Roughness"].default_value = roughness
        bsdf.inputs["Metallic"].default_value = metallic
        if emission is not None and "Emission Color" in bsdf.inputs:
            bsdf.inputs["Emission Color"].default_value = emission
            bsdf.inputs["Emission Strength"].default_value = emission_strength
    return mat

def set_material_tint(obj, base_color, roughness=0.65, metallic=0.10):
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

def add_beveled_panel(name, location, scale, mat, armature, bone_name, rotation_euler=(0,0,0), rot_quat=None):
    bpy.ops.mesh.primitive_cube_add(size=1.0, location=location)
    obj = bpy.context.active_object
    obj.name = name
    obj.scale = scale
    if rot_quat is not None:
        obj.rotation_mode = 'QUATERNION'
        obj.rotation_quaternion = rot_quat
    else:
        obj.rotation_euler = rotation_euler
    bpy.ops.object.transform_apply(scale=True, rotation=True)
    # Bevel edges for crisp mechanical armor silhouette
    bev = obj.modifiers.new(name="Bevel", type='BEVEL')
    bev.width = 0.008
    bev.segments = 2
    bpy.ops.object.modifier_apply(modifier="Bevel")
    obj.data.materials.append(mat)
    bind_accessory_to_bone(obj, armature, bone_name)
    return obj

def find_bone_world(armature, candidates):
    for name in candidates:
        if name in armature.data.bones:
            b = armature.data.bones[name]
            return armature.matrix_world @ b.head_local, armature.matrix_world @ b.tail_local, name
    return Vector((0, 0, 1.0)), Vector((0, 0, 1.1)), candidates[0]

def get_front_surface_y(obj, z_min, z_max, x_min=-0.20, x_max=0.20):
    best_y = 0.0
    found = False
    for v in obj.data.vertices:
        w = obj.matrix_world @ v.co
        if z_min <= w.z <= z_max and x_min <= w.x <= x_max:
            if not found or w.y < best_y:
                best_y = w.y
                found = True
    return best_y if found else -0.14

def build_police_armor_mpfb():
    bpy.ops.wm.read_factory_settings(use_empty=True)

    # 1. Exact Officer Lourduraj Fitting Anatomy (~1.82m)
    macro = {
        "gender": 1.0,
        "age": 0.52,
        "muscle": 0.75,
        "weight": 0.48,
        "proportions": 0.58,
        "height": 0.62,
        "cupsize": 0.0,
        "firmness": 0.5,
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
    basemesh.name = "PoliceArmor_UndersuitBody"
    mat_undersuit = make_pbr_mat("M_Armor_Undersuit", (0.04, 0.045, 0.055, 1.0), roughness=0.58, metallic=0.18)
    basemesh.data.materials.clear()
    basemesh.data.materials.append(mat_undersuit)

    armature = HumanService.add_builtin_rig(basemesh, "mixamo_unity", import_weights=True)
    armature.name = "PoliceArmor_Armature"

    def equip_asset(category, preferred_names, asset_type):
        assets = AssetService.get_asset_list(category)
        for name in preferred_names:
            if name in assets:
                path = assets[name]["full_path"] if isinstance(assets[name], dict) and "full_path" in assets[name] else assets[name]
                if isinstance(path, str) and not os.path.isabs(path):
                    path = AssetService.find_asset_absolute_path(path, category)
                return HumanService.add_mhclo_asset(path, basemesh, asset_type=asset_type, subdiv_levels=0, set_up_rigging=True, interpolate_weights=True)
        return None

    suit_obj  = equip_asset("clothes", ["Male casualsuit01", "Male worksuit01"], "Clothes")
    shoes_obj = equip_asset("clothes", ["Shoes03", "Shoes01"], "Clothes")
    HumanService.refit(basemesh)

    if suit_obj:
        set_material_tint(suit_obj, (0.045, 0.05, 0.065, 1.0), roughness=0.55, metallic=0.22)
    if shoes_obj:
        set_material_tint(shoes_obj, (0.12, 0.14, 0.18, 1.0), roughness=0.28, metallic=0.72)

    # Armor Materials
    mat_blue   = make_pbr_mat("M_PoliceArmor_Blue", (0.10, 0.36, 0.85, 1.0), roughness=0.26, metallic=0.72)
    mat_silver = make_pbr_mat("M_PoliceArmor_Silver", (0.74, 0.78, 0.84, 1.0), roughness=0.22, metallic=0.88)
    mat_cyan   = make_pbr_mat("M_PoliceArmor_CyanCore", (0.10, 0.88, 1.0, 1.0), roughness=0.10, metallic=0.10, emission=(0.10, 0.85, 1.0, 1.0), emission_strength=4.0)

    chest_h, chest_t, chest_bone   = find_bone_world(armature, ["mixamorig:Spine2", "Spine2"])
    head_h, head_t, head_bone      = find_bone_world(armature, ["mixamorig:Head", "Head"])
    l_arm_h, _, l_arm_bone         = find_bone_world(armature, ["mixamorig:LeftArm", "LeftArm"])
    r_arm_h, _, r_arm_bone         = find_bone_world(armature, ["mixamorig:RightArm", "RightArm"])
    l_fore_h, l_fore_t, l_fore_bone = find_bone_world(armature, ["mixamorig:LeftForeArm", "LeftForeArm"])
    r_fore_h, r_fore_t, r_fore_bone = find_bone_world(armature, ["mixamorig:RightForeArm", "RightForeArm"])
    l_leg_h, l_leg_t, l_leg_bone   = find_bone_world(armature, ["mixamorig:LeftLeg", "LeftLeg"])
    r_leg_h, r_leg_t, r_leg_bone   = find_bone_world(armature, ["mixamorig:RightLeg", "RightLeg"])

    ref = suit_obj if suit_obj else basemesh
    chest_y = get_front_surface_y(ref, chest_h.z, chest_h.z + 0.14, -0.08, 0.08)

    # Separate Movable Armor Panels
    add_beveled_panel("Armor_ChestPlate", (0.0, chest_y - 0.022, chest_h.z + 0.06), (0.30, 0.045, 0.24), mat_blue, armature, chest_bone)
    add_beveled_panel("Armor_BackPack",   (0.0, 0.135, chest_h.z + 0.06), (0.24, 0.08, 0.26), mat_silver, armature, chest_bone)
    add_beveled_panel("Armor_ChestCore",  (0.0, chest_y - 0.046, chest_h.z + 0.07), (0.07, 0.015, 0.07), mat_cyan, armature, chest_bone)

    for side, a_pos, a_bone, sign in [("L", l_arm_h, l_arm_bone, 1), ("R", r_arm_h, r_arm_bone, -1)]:
        add_beveled_panel(f"Armor_Shoulder_{side}", (a_pos.x + sign * 0.015, a_pos.y, a_pos.z + 0.03), (0.14, 0.14, 0.09), mat_blue, armature, a_bone, rotation_euler=(0, sign * math.radians(18), 0))

    for side, fh, ft, fb in [("L", l_fore_h, l_fore_t, l_fore_bone), ("R", r_fore_h, r_fore_t, r_fore_bone)]:
        axis = ft - fh
        rq = Vector((0, 0, 1)).rotation_difference(axis.normalized()) if axis.length > 0.01 else None
        add_beveled_panel(f"Armor_Gauntlet_{side}", fh.lerp(ft, 0.52), (0.105, 0.105, 0.19), mat_silver, armature, fb, rot_quat=rq)

    for side, lh, lt, lb in [("L", l_leg_h, l_leg_t, l_leg_bone), ("R", r_leg_h, r_leg_t, r_leg_bone)]:
        mid = lh.lerp(lt, 0.5)
        add_beveled_panel(f"Armor_Greave_{side}", (mid.x, mid.y - 0.025, mid.z), (0.115, 0.125, 0.30), mat_blue, armature, lb)

    helmet_z = head_h.z + 0.095
    add_beveled_panel("Armor_Helmet", (0.0, -0.008, helmet_z), (0.21, 0.24, 0.25), mat_blue, armature, head_bone)
    add_beveled_panel("Armor_Visor",  (0.0, -0.128, helmet_z + 0.012), (0.16, 0.025, 0.044), mat_cyan, armature, head_bone)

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
    print(f"[MPFB Police Armor] Saved BLEND -> {BLEND_OUT}")
    print(f"[MPFB Police Armor] Exported FBX -> {FBX_OUT}")

    # Studio front render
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
    fill.data.energy = 120.0
    fill.data.size = 2.5
    bpy.ops.object.camera_add(location=(0.0, -3.3, 1.0), rotation=(math.radians(88), 0, 0))
    scene.camera = bpy.context.active_object
    scene.render.filepath = os.path.join(RENDER_DIR, "PoliceArmor_MPFB_front.png")
    bpy.ops.render.render(write_still=True)

if __name__ == "__main__":
    build_police_armor_mpfb()
