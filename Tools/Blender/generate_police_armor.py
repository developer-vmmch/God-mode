# generate_police_armor.py — POWER UNKNOWN V0.4.0 (Phase 03)
# CSVS IT Tech — Segmented Rigid-Plate Police Armor for Officer Lourduraj
# Based on Martin Lourduraj's comic 'Power Unknown The Intro' (Page 12-13)

import bpy
import os
import sys
import math

sys.path.append(r"D:\Development\CSVS-GodMode\Tools\Blender")
from character_modeling_utils import (
    create_smooth_material,
    create_continuous_body_limb,
    create_arm_from_points,
    create_sculpted_head,
    create_humanoid_armature
)

def build_police_armor():
    bpy.ops.wm.read_factory_settings(use_empty=True)

    # 1. Materials (Matching comic Page 12: Blue Primary Armor, Silver Mechanical Parts, Black Undersuit, Cyan Energy)
    mat_undersuit = create_smooth_material("M_Armor_UndersuitBlack", (0.03, 0.04, 0.06, 1.0), metallic=0.15, roughness=0.55)
    mat_armor_blue = create_smooth_material("M_Armor_PrimaryBlue", (0.05, 0.22, 0.65, 1.0), metallic=0.78, roughness=0.25)
    mat_silver = create_smooth_material("M_Armor_SilverMech", (0.72, 0.76, 0.82, 1.0), metallic=0.90, roughness=0.22)
    mat_cyan = create_smooth_material("M_Armor_CyanEnergy", (0.05, 0.85, 1.0, 1.0), metallic=0.0, roughness=0.1, emission=(0.05, 0.85, 1.0, 1.0), emission_strength=3.5)
    mat_gold = create_smooth_material("M_Armor_GoldBadge", (0.90, 0.70, 0.18, 1.0), metallic=0.92, roughness=0.20)
    mat_skin = create_smooth_material("M_Armor_Skin", (0.55, 0.34, 0.21, 1.0), metallic=0.0, roughness=0.52)
    mat_hair = create_smooth_material("M_Armor_Hair", (0.02, 0.02, 0.02, 1.0), metallic=0.0, roughness=0.80)
    mat_eye = create_smooth_material("M_Armor_Eye", (0.94, 0.94, 0.94, 1.0), metallic=0.0, roughness=0.1)

    parts = []

    # 2. Inner Base Humanoid Undersuit (Ensures zero gaps behind rigid plates)
    parts.extend(create_sculpted_head("ArmorOfficer", (0, -0.01, 1.70), (1.0, 1.0, 1.0), mat_skin, mat_hair, mat_eye, has_beard=True))
    
    neck_rings = [(1.48, 0, 0, 0.068, 0.068), (1.62, 0, -0.01, 0.054, 0.054)]
    parts.append(create_continuous_body_limb("Armor_Neck", neck_rings, mat_undersuit, subdiv_levels=1))

    torso_rings = [
        (0.96, 0, 0, 0.165, 0.118),
        (1.18, 0, -0.005, 0.155, 0.110),
        (1.43, 0, -0.010, 0.200, 0.130),
        (1.51, 0, -0.005, 0.125, 0.100),
    ]
    parts.append(create_continuous_body_limb("Armor_Undersuit_Torso", torso_rings, mat_undersuit, subdiv_levels=1))

    # 3. Rigid Segmented Chest Armor & Arc Core
    bpy.ops.mesh.primitive_cube_add(size=0.26, location=(0, -0.02, 1.38))
    chest_plate = bpy.context.active_object
    chest_plate.scale = (1.65, 1.08, 1.12)
    bpy.ops.object.transform_apply(scale=True)
    mod = chest_plate.modifiers.new("Bevel", 'BEVEL')
    mod.width = 0.02
    mod.segments = 2
    bpy.ops.object.modifier_apply(modifier="Bevel")
    chest_plate.data.materials.append(mat_armor_blue)
    parts.append(chest_plate)

    # Cyan Energy Chest Strip & Gold Police Insignia
    bpy.ops.mesh.primitive_cylinder_add(vertices=16, radius=0.042, depth=0.03, location=(0, -0.158, 1.38), rotation=(math.radians(90), 0, 0))
    core = bpy.context.active_object
    core.data.materials.append(mat_cyan)
    parts.append(core)

    bpy.ops.mesh.primitive_cube_add(size=0.045, location=(0.11, -0.155, 1.44))
    badge = bpy.context.active_object
    badge.scale = (0.9, 0.2, 1.1)
    bpy.ops.object.transform_apply(scale=True)
    badge.data.materials.append(mat_gold)
    parts.append(badge)

    # Mechanical Abdomen & Belt
    bpy.ops.mesh.primitive_cube_add(size=0.22, location=(0, -0.01, 1.14))
    ab_plate = bpy.context.active_object
    ab_plate.scale = (1.42, 0.98, 0.72)
    bpy.ops.object.transform_apply(scale=True)
    ab_plate.data.materials.append(mat_silver)
    parts.append(ab_plate)

    belt_rings = [(1.01, 0, 0, 0.175, 0.128), (1.07, 0, 0, 0.175, 0.128)]
    parts.append(create_continuous_body_limb("Armor_Belt", belt_rings, mat_silver, subdiv_levels=1))

    # 4. Retractable Police Helmet Collar / Halo (Open-face default matching Page 12/13)
    bpy.ops.mesh.primitive_torus_add(major_radius=0.145, minor_radius=0.022, location=(0, 0, 1.54))
    collar = bpy.context.active_object
    collar.data.materials.append(mat_silver)
    parts.append(collar)

    # 5. Arms (Undersuit + Heavy Shoulder Pauldrons + Forearm Gauntlets)
    for sign in [1, -1]:
        # Undersuit Arm
        arm_pts = [
            (sign*0.18, 0, 1.45, 0.062, 0.062),
            (sign*0.26, 0, 1.25, 0.052, 0.052),
            (sign*0.33, 0, 1.02, 0.045, 0.045),
            (sign*0.36, 0.01, 0.88, 0.036, 0.028),
        ]
        parts.append(create_arm_from_points(f"Armor_Arm_{sign}", arm_pts, mat_undersuit, subdiv_levels=1))

        # Heavy Blue Shoulder Pauldron + Cyan Accent
        bpy.ops.mesh.primitive_cube_add(size=0.14, location=(sign*0.24, 0, 1.47))
        pauldron = bpy.context.active_object
        pauldron.scale = (1.15, 1.2, 0.95)
        pauldron.rotation_euler = (0, sign*math.radians(-18), 0)
        bpy.ops.object.transform_apply(scale=True, rotation=True)
        mod = pauldron.modifiers.new("Bevel", 'BEVEL')
        mod.width = 0.015
        bpy.ops.object.modifier_apply(modifier="Bevel")
        pauldron.data.materials.append(mat_armor_blue)
        parts.append(pauldron)

        # Forearm Mechanical Gauntlet
        gauntlet_pts = [
            (sign*0.29, 0, 1.18, 0.060, 0.060),
            (sign*0.34, 0, 0.96, 0.050, 0.048),
        ]
        parts.append(create_arm_from_points(f"Armor_Gauntlet_{sign}", gauntlet_pts, mat_armor_blue, subdiv_levels=1))

        # Cyan Energy Vent on Gauntlet
        bpy.ops.mesh.primitive_cube_add(size=0.02, location=(sign*0.35, -0.035, 1.06))
        vent = bpy.context.active_object
        vent.scale = (0.4, 0.4, 3.5)
        bpy.ops.object.transform_apply(scale=True)
        vent.data.materials.append(mat_cyan)
        parts.append(vent)

    # 6. Legs & Armored Greaves / Boots
    for sign in [1, -1]:
        leg_rings = [
            (0.13, sign*0.105, 0, 0.058, 0.058),
            (0.32, sign*0.105, 0, 0.075, 0.075),
            (0.52, sign*0.105, 0.005, 0.072, 0.072),
            (0.76, sign*0.105, 0, 0.090, 0.090),
            (0.95, sign*0.105, 0, 0.095, 0.095),
        ]
        parts.append(create_continuous_body_limb(f"Armor_Leg_{sign}", leg_rings, mat_undersuit, subdiv_levels=1))

        # Blue Thigh & Shin Armor Plates
        bpy.ops.mesh.primitive_cube_add(size=0.14, location=(sign*0.11, -0.02, 0.74))
        thigh = bpy.context.active_object
        thigh.scale = (1.1, 1.15, 1.8)
        bpy.ops.object.transform_apply(scale=True)
        thigh.data.materials.append(mat_armor_blue)
        parts.append(thigh)

        bpy.ops.mesh.primitive_cube_add(size=0.12, location=(sign*0.11, -0.02, 0.34))
        shin = bpy.context.active_object
        shin.scale = (1.1, 1.15, 2.0)
        bpy.ops.object.transform_apply(scale=True)
        shin.data.materials.append(mat_armor_blue)
        parts.append(shin)

        # Heavy Armored Boots
        boot_rings = [
            (0.00, sign*0.105, -0.04, 0.065, 0.125),
            (0.06, sign*0.105, -0.04, 0.062, 0.118),
            (0.14, sign*0.105, -0.01, 0.065, 0.072),
        ]
        parts.append(create_continuous_body_limb(f"Armor_Boot_{sign}", boot_rings, mat_silver, subdiv_levels=1))

    # 7. Join & Rig
    bpy.ops.object.select_all(action='DESELECT')
    for p in parts:
        p.select_set(True)
    bpy.context.view_layer.objects.active = parts[0]
    bpy.ops.object.join()
    mesh_obj = bpy.context.active_object
    mesh_obj.name = "PoliceArmor_Mesh"

    armature = create_humanoid_armature("PoliceArmor_Armature", 1.0)
    mesh_obj.select_set(True)
    armature.select_set(True)
    bpy.context.view_layer.objects.active = armature
    bpy.ops.object.parent_set(type='ARMATURE_AUTO')

    print(f"[Police Armor] Segmented tactical armor built ({len(mesh_obj.data.vertices)} vertices).")

    # 8. Save & Export FBX
    blend_path = r"D:\Development\CSVS-GodMode\BlenderAssets\PoliceArmor.blend"
    fbx_path = r"D:\Development\CSVS-GodMode\UnityProject\Assets\Art\Models\Characters\PoliceArmor.fbx"
    os.makedirs(os.path.dirname(blend_path), exist_ok=True)
    os.makedirs(os.path.dirname(fbx_path), exist_ok=True)

    bpy.ops.wm.save_as_mainfile(filepath=blend_path)
    bpy.ops.export_scene.fbx(
        filepath=fbx_path,
        use_selection=False,
        global_scale=1.0,
        apply_unit_scale=True,
        apply_scale_options='FBX_SCALE_ALL',
        axis_forward='-Z',
        axis_up='Y',
        add_leaf_bones=False,
        armature_nodetype='NULL',
        bake_anim=True
    )
    print(f"[Police Armor] Exported -> {fbx_path}")

if __name__ == "__main__":
    build_police_armor()
