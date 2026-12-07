# generate_water_girl_mpfb.py — POWER UNKNOWN V0.5.0 (Phase 05B)
# CSVS IT Tech — Professional MPFB 2.0.18 Character Production: Water Girl
# Athletic female superhero, long flowing azure hair, royal-blue & cyan/silver Female sportsuit01,
# fitted silver shoulder guards, cyan chest crystal, silver boots, mixamo_unity 64-bone rig.

import bpy
import os
import math
from mathutils import Vector

from bl_ext.user_default.mpfb.services import HumanService, AssetService

BLEND_OUT  = r"D:\Development\CSVS-GodMode\BlenderAssets\WaterGirl_MPFB.blend"
FBX_OUT    = r"D:\Development\CSVS-GodMode\UnityProject\Assets\Art\Models\Characters\WaterGirl.fbx"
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

def set_material_tint(obj, base_color, roughness=0.55, metallic=0.08):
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

def get_front_surface_y(obj, z_min, z_max, x_min=-0.20, x_max=0.20):
    best_y = 0.0
    found = False
    for v in obj.data.vertices:
        w = obj.matrix_world @ v.co
        if z_min <= w.z <= z_max and x_min <= w.x <= x_max:
            if not found or w.y < best_y:
                best_y = w.y
                found = True
    return best_y if found else -0.11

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
        ("front",   (0.0, -3.2, 0.95), (math.radians(88), 0, 0)),
        ("back",    (0.0,  3.2, 0.95), (math.radians(88), 0, math.radians(180))),
        ("side",    (3.2,  0.0, 0.95), (math.radians(88), 0, math.radians(90))),
        ("closeup", (0.0, -0.88, 1.54), (math.radians(88), 0, 0)),
    ]
    for name, loc, rot in views:
        cam.location = loc
        cam.rotation_euler = rot
        scene.render.filepath = os.path.join(RENDER_DIR, f"{prefix}_{name}.png")
        bpy.ops.render.render(write_still=True)

def build_water_girl_mpfb():
    bpy.ops.wm.read_factory_settings(use_empty=True)

    # 1. Athletic Adult Female Superhero (~1.71m)
    macro = {
        "gender": 0.0,
        "age": 0.50,
        "muscle": 0.52,
        "weight": 0.40,
        "proportions": 0.62,
        "height": 0.64,
        "cupsize": 0.55,
        "firmness": 0.65,
        "race": {"asian": 0.55, "caucasian": 0.35, "african": 0.10}
    }
    basemesh = HumanService.create_human(
        mask_helpers=True,
        detailed_helpers=True,
        extra_vertex_groups=True,
        feet_on_ground=True,
        scale=0.1,
        macro_detail_dict=macro
    )
    basemesh.name = "WaterGirl_Body"

    mat_skin = make_pbr_mat("M_WaterGirl_Skin", (0.72, 0.54, 0.44, 1.0), roughness=0.45, metallic=0.0, sss=0.06)
    basemesh.data.materials.clear()
    basemesh.data.materials.append(mat_skin)

    # 2. Add mixamo_unity 64-bone rig
    armature = HumanService.add_builtin_rig(basemesh, "mixamo_unity", import_weights=True)
    armature.name = "WaterGirl_Armature"

    def equip_asset(category, preferred_names, asset_type):
        assets = AssetService.get_asset_list(category)
        for name in preferred_names:
            if name in assets:
                path = assets[name]["full_path"] if isinstance(assets[name], dict) and "full_path" in assets[name] else assets[name]
                if isinstance(path, str) and not os.path.isabs(path):
                    path = AssetService.find_asset_absolute_path(path, category)
                obj = HumanService.add_mhclo_asset(path, basemesh, asset_type=asset_type, subdiv_levels=0, set_up_rigging=True, interpolate_weights=True)
                print(f"[MPFB WaterGirl] Equipped {category}/{name} -> {obj.name if obj else 'None'}")
                return obj
        return None

    eyes_obj  = equip_asset("eyes", ["Low-poly", "High-poly"], "Eyes")
    brows_obj = equip_asset("eyebrows", ["Eyebrow001", "Eyebrow003"], "Eyebrows")
    hair_obj  = equip_asset("hair", ["Long01", "Bob02", "Ponytail01"], "Hair")
    suit_obj  = equip_asset("clothes", ["Female casualsuit01", "Female elegantsuit01", "Female sportsuit01"], "Clothes")
    shoes_obj = equip_asset("clothes", ["Shoes02", "Shoes01", "Shoes03"], "Clothes")

    HumanService.refit(basemesh)

    # Long Flowing Azure Hair + Silver Boots
    if hair_obj:
        set_material_tint(hair_obj, (0.32, 0.72, 0.98, 1.0), roughness=0.42, metallic=0.08)
    if brows_obj:
        set_material_tint(brows_obj, (0.16, 0.42, 0.68, 1.0), roughness=0.70, metallic=0.0)
    if shoes_obj:
        set_material_tint(shoes_obj, (0.76, 0.82, 0.90, 1.0), roughness=0.25, metallic=0.78)

    chest_pos, chest_bone   = find_bone_world_pos(armature, ["mixamorig:Spine2", "Spine2"])
    hips_pos, _             = find_bone_world_pos(armature, ["mixamorig:Hips", "Hips"])
    l_arm_pos, l_arm_bone   = find_bone_world_pos(armature, ["mixamorig:LeftArm", "LeftArm"])
    r_arm_pos, r_arm_bone   = find_bone_world_pos(armature, ["mixamorig:RightArm", "RightArm"])

    # 3. Royal-Blue, Silver & Cyan Superhero Suit Material Zoning
    if suit_obj:
        mat_royal  = make_pbr_mat("M_WaterGirl_RoyalBlue", (0.06, 0.20, 0.56, 1.0), roughness=0.38, metallic=0.25)
        mat_silver = make_pbr_mat("M_WaterGirl_SilverPanel", (0.76, 0.83, 0.92, 1.0), roughness=0.26, metallic=0.72)
        mat_cyan   = make_pbr_mat("M_WaterGirl_CyanTrim", (0.12, 0.78, 0.98, 1.0), roughness=0.22, metallic=0.35)
        suit_obj.data.materials.clear()
        suit_obj.data.materials.append(mat_royal)
        suit_obj.data.materials.append(mat_silver)
        suit_obj.data.materials.append(mat_cyan)

        waist_z = hips_pos.z + 0.04
        for poly in suit_obj.data.polygons:
            w = suit_obj.matrix_world @ poly.center
            if abs(w.z - waist_z) < 0.025 or (w.y < -0.05 and abs(w.x) < 0.045 and waist_z < w.z < chest_pos.z + 0.10):
                poly.material_index = 2
            elif w.z > chest_pos.z - 0.05 and abs(w.x) < 0.16:
                poly.material_index = 1
            else:
                poly.material_index = 0

    # 4. Silver Shoulder Guards (fitted at LeftArm/RightArm) & Cyan Chest Crystal
    mat_pauldron = make_pbr_mat("M_WaterGirl_Silver", (0.82, 0.87, 0.94, 1.0), roughness=0.20, metallic=0.88)
    mat_glow     = make_pbr_mat("M_WaterGirl_CyanCrystal", (0.20, 0.90, 1.0, 1.0), roughness=0.10, metallic=0.1, emission=(0.15, 0.85, 1.0, 1.0), emission_strength=3.8)

    ref_mesh = suit_obj if suit_obj else basemesh
    chest_front_y = get_front_surface_y(ref_mesh, chest_pos.z + 0.02, chest_pos.z + 0.14, -0.05, 0.05)
    bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=2, radius=0.028, location=(0.0, chest_front_y - 0.008, chest_pos.z + 0.07))
    crystal = bpy.context.active_object
    crystal.name = "WaterGirl_ChestCrystal"
    crystal.scale = (0.80, 0.45, 1.40)
    bpy.ops.object.transform_apply(scale=True)
    crystal.data.materials.append(mat_glow)
    bind_accessory_to_bone(crystal, armature, chest_bone)

    for side, a_pos, a_bone, sign in [("L", l_arm_pos, l_arm_bone, 1), ("R", r_arm_pos, r_arm_bone, -1)]:
        bpy.ops.mesh.primitive_uv_sphere_add(segments=16, ring_count=10, radius=0.058, location=(a_pos.x, a_pos.y, a_pos.z + 0.025))
        pauldron = bpy.context.active_object
        pauldron.name = f"WaterGirl_ShoulderGuard_{side}"
        pauldron.scale = (1.15, 0.95, 0.48)
        pauldron.rotation_euler = (0, sign * math.radians(22), 0)
        bpy.ops.object.transform_apply(scale=True, rotation=True)
        pauldron.data.materials.append(mat_pauldron)
        bind_accessory_to_bone(pauldron, armature, a_bone)

    # 5. Save BLEND & Export FBX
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
    print(f"[MPFB Water Girl] Saved BLEND -> {BLEND_OUT}")
    print(f"[MPFB Water Girl] Exported FBX -> {FBX_OUT}")
    print(f"[MPFB Water Girl] Rig Bones: {len(armature.data.bones)}")

    render_studio_views("WaterGirl_MPFB")

if __name__ == "__main__":
    build_water_girl_mpfb()
