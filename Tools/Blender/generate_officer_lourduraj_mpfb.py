# generate_officer_lourduraj_mpfb.py — POWER UNKNOWN V0.5.0 (Phase 05A)
# CSVS IT Tech — Professional MPFB 2.0.18 Character Production: Officer Lourduraj
# Uses MakeHuman System Assets, realistic South Indian male anatomy, rich blue police shirt,
# dark navy/black trousers, gold badge & epaulets, tactical belt, boots, beard/mustache, and game_engine Humanoid rig.

import bpy
import os
import math
from mathutils import Vector

from bl_ext.user_default.mpfb.services import HumanService, AssetService

BLEND_OUT = r"D:\Development\CSVS-GodMode\BlenderAssets\OfficerLourduraj_MPFB.blend"
FBX_OUT   = r"D:\Development\CSVS-GodMode\UnityProject\Assets\Art\Models\Characters\OfficerLourduraj.fbx"

def make_pbr_mat(name, base_color, roughness=0.5, metallic=0.0, sss=0.0):
    mat = bpy.data.materials.new(name=name)
    mat.use_nodes = True
    bsdf = mat.node_tree.nodes.get("Principled BSDF")
    if bsdf:
        bsdf.inputs["Base Color"].default_value = base_color
        bsdf.inputs["Roughness"].default_value = roughness
        bsdf.inputs["Metallic"].default_value = metallic
        if sss > 0.0 and "Subsurface Weight" in bsdf.inputs:
            bsdf.inputs["Subsurface Weight"].default_value = sss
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
            return armature.matrix_world @ b.head_local, name
    return Vector((0, 0, 1.0)), candidates[0]

def get_front_surface_y(obj, z_min, z_max, x_min=-0.2, x_max=0.2):
    """Finds the front-most (-Y) vertex coordinate on obj within the given Z and X band."""
    best_y = 0.0
    found = False
    for v in obj.data.vertices:
        w = obj.matrix_world @ v.co
        if z_min <= w.z <= z_max and x_min <= w.x <= x_max:
            if not found or w.y < best_y:
                best_y = w.y
                found = True
    return best_y if found else -0.12

def build_officer_mpfb():
    bpy.ops.wm.read_factory_settings(use_empty=True)

    # 1. Generate Realistic South Indian Male Human Base Mesh via MPFB 2.0.18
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
    basemesh.name = "OfficerLourduraj_Body"

    # Realistic Warm South Indian Skin PBR (well-balanced brightness for Unity daylight) + Trimmed Stubble/Beard
    mat_skin = make_pbr_mat("M_Officer_MPFB_Skin", (0.43, 0.25, 0.15, 1.0), roughness=0.46, metallic=0.0, sss=0.05)
    mat_beard_skin = make_pbr_mat("M_Officer_MPFB_Beard", (0.045, 0.030, 0.022, 1.0), roughness=0.80, metallic=0.0)
    basemesh.data.materials.clear()
    basemesh.data.materials.append(mat_skin)       # Slot 0: Skin
    basemesh.data.materials.append(mat_beard_skin) # Slot 1: Trimmed Beard/Mustache on Jawline

    # 2. Add MPFB Humanoid Rig (mixamo_unity is specifically built for Unity Humanoid Avatar compatibility)
    armature = HumanService.add_builtin_rig(basemesh, "mixamo_unity", import_weights=True)
    armature.name = "OfficerLourduraj_Armature"

    # 3. Add MakeHuman System Assets (Eyes, Eyebrows, Hair, Shirt+Trousers Suit, Boots)
    def equip_asset(category, preferred_names, asset_type):
        assets = AssetService.get_asset_list(category)
        for name in preferred_names:
            if name in assets:
                path = assets[name]["full_path"] if isinstance(assets[name], dict) and "full_path" in assets[name] else assets[name]
                if isinstance(path, str) and not os.path.isabs(path):
                    path = AssetService.find_asset_absolute_path(path, category)
                obj = HumanService.add_mhclo_asset(path, basemesh, asset_type=asset_type, subdiv_levels=0, set_up_rigging=True, interpolate_weights=True)
                print(f"[MPFB] Equipped {category}/{name} -> {obj.name if obj else 'None'}")
                return obj
        return None

    eyes_obj  = equip_asset("eyes", ["Low-poly", "High-poly"], "Eyes")
    brows_obj = equip_asset("eyebrows", ["Eyebrow003", "Eyebrow001"], "Eyebrows")
    hair_obj  = equip_asset("hair", ["Short02", "Short03", "Short01"], "Hair")
    suit_obj  = equip_asset("clothes", ["Male casualsuit01", "Male casualsuit06", "Male elegantsuit01"], "Clothes")
    shoes_obj = equip_asset("clothes", ["Shoes01", "Shoes03", "Shoes02"], "Clothes")

    HumanService.refit(basemesh)

    # 4. Customize Materials: Rich Blue Police Shirt + Dark Navy Trousers + Black Hair/Boots
    if hair_obj:
        set_material_tint(hair_obj, (0.02, 0.02, 0.025, 1.0), roughness=0.75, metallic=0.0)
    if brows_obj:
        set_material_tint(brows_obj, (0.02, 0.02, 0.025, 1.0), roughness=0.80, metallic=0.0)
    if shoes_obj:
        set_material_tint(shoes_obj, (0.025, 0.025, 0.03, 1.0), roughness=0.35, metallic=0.10)

    chest_pos, chest_bone = find_bone_world_pos(armature, ["mixamorig:Spine2", "spine_03", "chest", "Spine2"])
    hips_pos, hips_bone   = find_bone_world_pos(armature, ["mixamorig:Hips", "pelvis", "hips", "Hips"])
    head_pos, head_bone   = find_bone_world_pos(armature, ["mixamorig:Head", "head", "Head"])
    waist_z = hips_pos.z + 0.04

    if suit_obj:
        mat_shirt_blue = make_pbr_mat("M_Officer_ShirtBlue", (0.04, 0.13, 0.36, 1.0), roughness=0.72, metallic=0.04)
        mat_pants_dark = make_pbr_mat("M_Officer_TrousersDark", (0.03, 0.04, 0.075, 1.0), roughness=0.75, metallic=0.03)
        suit_obj.data.materials.clear()
        suit_obj.data.materials.append(mat_shirt_blue) # Slot 0: Shirt
        suit_obj.data.materials.append(mat_pants_dark) # Slot 1: Trousers
        for poly in suit_obj.data.polygons:
            w_center = suit_obj.matrix_world @ poly.center
            poly.material_index = 1 if w_center.z < waist_z else 0

    # 5. Add Comic-Canonical Police Details Positioned Cleanly on Outer Surface
    mat_gold    = make_pbr_mat("M_Officer_Gold", (0.88, 0.68, 0.16, 1.0), roughness=0.22, metallic=0.92)
    mat_leather = make_pbr_mat("M_Officer_BeltLeather", (0.025, 0.025, 0.03, 1.0), roughness=0.35, metallic=0.15)
    mat_hair    = make_pbr_mat("M_Officer_FacialHair", (0.02, 0.02, 0.025, 1.0), roughness=0.82, metallic=0.0)

    ref_mesh = suit_obj if suit_obj else basemesh
    chest_front_y = get_front_surface_y(ref_mesh, chest_pos.z + 0.02, chest_pos.z + 0.14, 0.04, 0.14)
    waist_front_y = get_front_surface_y(ref_mesh, waist_z - 0.03, waist_z + 0.03, -0.06, 0.06)
    jaw_front_y   = get_front_surface_y(basemesh, head_pos.z - 0.04, head_pos.z + 0.02, -0.05, 0.05)

    # Gold Chest Badge (Left chest, cleanly outside shirt surface)
    bpy.ops.mesh.primitive_cylinder_add(vertices=24, radius=0.026, depth=0.012, location=(0.085, chest_front_y - 0.008, chest_pos.z + 0.08), rotation=(math.radians(82), 0, math.radians(-10)))
    badge = bpy.context.active_object
    badge.name = "Officer_GoldBadge"
    badge.data.materials.append(mat_gold)
    bind_accessory_to_bone(badge, armature, chest_bone)

    # Gold Shoulder Epaulets
    for sign, b_cands in [(1, ["mixamorig:LeftShoulder", "clavicle_l", "LeftShoulder"]), (-1, ["mixamorig:RightShoulder", "clavicle_r", "RightShoulder"])]:
        s_pos, s_bone = find_bone_world_pos(armature, b_cands)
        bpy.ops.mesh.primitive_cube_add(size=1.0, location=(sign*0.145, -0.005, s_pos.z + 0.065))
        ep = bpy.context.active_object
        ep.name = f"Officer_Epaulet_{sign}"
        ep.scale = (0.095, 0.040, 0.012)
        ep.rotation_euler = (0, sign*math.radians(14), 0)
        bpy.ops.object.transform_apply(scale=True, rotation=True)
        ep.data.materials.append(mat_gold)
        bind_accessory_to_bone(ep, armature, s_bone)

    # Tactical Duty Belt & Gold Buckle
    belt_ry = abs(waist_front_y) + 0.014
    bpy.ops.mesh.primitive_cylinder_add(vertices=36, radius=0.168, depth=0.048, location=(0, 0.005, waist_z))
    belt = bpy.context.active_object
    belt.name = "Officer_TacticalBelt"
    belt.scale = (1.02, belt_ry / 0.168, 1.0)
    bpy.ops.object.transform_apply(scale=True)
    belt.data.materials.append(mat_leather)
    bind_accessory_to_bone(belt, armature, hips_bone)

    bpy.ops.mesh.primitive_cube_add(size=1.0, location=(0, waist_front_y - 0.018, waist_z))
    buckle = bpy.context.active_object
    buckle.name = "Officer_BeltBuckle"
    buckle.scale = (0.058, 0.018, 0.052)
    bpy.ops.object.transform_apply(scale=True)
    buckle.data.materials.append(mat_gold)
    bind_accessory_to_bone(buckle, armature, hips_bone)

    # Anatomical Jawline Beard & Mustache painted directly on MPFB face polygons (zero mesh bulge)
    chin_z_min = head_pos.z - 0.065
    chin_z_max = head_pos.z + 0.002
    for poly in basemesh.data.polygons:
        w = basemesh.matrix_world @ poly.center
        # Lower jaw, chin, and upper lip region
        if chin_z_min <= w.z <= chin_z_max and w.y < -0.025 and abs(w.x) < 0.058:
            # Keep lips themselves skin-toned (center strip between z_max-0.022 and z_max-0.010)
            if not (abs(w.x) < 0.024 and (chin_z_max - 0.022) <= w.z <= (chin_z_max - 0.010)):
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
    print(f"[MPFB Officer Lourduraj] Saved BLEND -> {BLEND_OUT}")
    print(f"[MPFB Officer Lourduraj] Exported FBX -> {FBX_OUT}")
    print(f"[MPFB Officer Lourduraj] Body Verts: {len(basemesh.data.vertices)}, Rig Bones: {len(armature.data.bones)}")

if __name__ == "__main__":
    build_officer_mpfb()
