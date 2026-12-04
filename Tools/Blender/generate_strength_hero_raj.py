# generate_strength_hero_raj.py — POWER UNKNOWN V0.4.0 (Phase 03)
# CSVS IT Tech — Muscular Humanoid Model & Rig for Strength Hero Raj
# Based on Martin Lourduraj's comic 'Power Unknown The Intro' (Black & Gold Suit, Heavy Physique)

import bpy
import os
import sys

sys.path.append(r"D:\Development\CSVS-GodMode\Tools\Blender")
from character_modeling_utils import (
    create_smooth_material,
    create_continuous_body_limb,
    create_arm_from_points,
    create_sculpted_head,
    create_humanoid_armature
)

def build_strength_hero_raj():
    bpy.ops.wm.read_factory_settings(use_empty=True)

    # 1. Materials (Warm dark Indian skin, Charcoal Black armored vest/pants, Gold trim & belt)
    mat_skin = create_smooth_material("M_Raj_Skin", (0.50, 0.30, 0.18, 1.0), metallic=0.0, roughness=0.50)
    mat_black = create_smooth_material("M_Raj_SuitBlack", (0.04, 0.04, 0.05, 1.0), metallic=0.10, roughness=0.60)
    mat_gold = create_smooth_material("M_Raj_GoldArmor", (0.90, 0.68, 0.14, 1.0), metallic=0.92, roughness=0.22)
    mat_hair = create_smooth_material("M_Raj_Hair", (0.02, 0.02, 0.02, 1.0), metallic=0.0, roughness=0.80)
    mat_eye = create_smooth_material("M_Raj_Eye", (0.94, 0.94, 0.94, 1.0), metallic=0.0, roughness=0.1)
    mat_ember = create_smooth_material("M_Raj_AmberGlow", (1.0, 0.55, 0.05, 1.0), metallic=0.0, roughness=0.3, emission=(1.0, 0.50, 0.05, 1.0), emission_strength=2.2)

    parts = []
    scale_h = 1.08 # Slightly taller, broader heavy build (1.94m)

    # 2. Head & Neck (Rugged bearded brawler face)
    parts.extend(create_sculpted_head("Raj", (0, -0.01, 1.82), (1.08, 1.05, 1.02), mat_skin, mat_hair, mat_eye, has_beard=True))

    neck_rings = [
        (1.59, 0, 0, 0.088, 0.085), # Thick muscular traps/neck
        (1.67, 0, -0.005, 0.072, 0.070),
        (1.74, 0, -0.01, 0.066, 0.065),
    ]
    parts.append(create_continuous_body_limb("Raj_Neck", neck_rings, mat_skin, subdiv_levels=1))

    # 3. Massive V-Taper Muscular Torso (Sleeveless Black & Gold Tactical Vest)
    torso_rings = [
        (1.04, 0, 0, 0.180, 0.130), # Pelvis overlap
        (1.14, 0, 0, 0.175, 0.125), # Waist
        (1.28, 0, -0.008, 0.195, 0.140), # Core / Obliques
        (1.42, 0, -0.015, 0.235, 0.160), # Massive Pectorals / Lats
        (1.56, 0, -0.015, 0.255, 0.165), # Broad Shoulders
        (1.63, 0, -0.005, 0.140, 0.110), # Traps
    ]
    parts.append(create_continuous_body_limb("Raj_Torso", torso_rings, mat_black, subdiv_levels=1))

    # Gold Chest Straps & Heavy Championship Belt
    for sign in [1, -1]:
        strap_pts = [
            (sign*0.14, -0.13, 1.57, 0.032, 0.012),
            (sign*0.12, -0.15, 1.40, 0.032, 0.012),
            (sign*0.09, -0.13, 1.18, 0.032, 0.012),
        ]
        parts.append(create_arm_from_points(f"Raj_ChestStrap_{sign}", strap_pts, mat_gold, subdiv_levels=1))

    belt_rings = [
        (1.09, 0, 0, 0.190, 0.138),
        (1.17, 0, 0, 0.190, 0.138),
    ]
    parts.append(create_continuous_body_limb("Raj_Belt", belt_rings, mat_gold, subdiv_levels=1))

    # Pelvis
    pelvis_rings = [
        (0.92, 0, 0, 0.180, 0.128),
        (1.02, 0, 0, 0.192, 0.135),
        (1.12, 0, 0, 0.180, 0.128),
    ]
    parts.append(create_continuous_body_limb("Raj_Pelvis", pelvis_rings, mat_black, subdiv_levels=1))

    # 4. Massive Bare Muscular Arms + Gold Gauntlets
    for sign in [1, -1]:
        # Deltoid, Bicep, Forearm (Exposed skin)
        arm_pts = [
            (sign*0.23, 0, 1.56, 0.092, 0.092), # Massive Deltoid
            (sign*0.29, 0, 1.44, 0.082, 0.082), # Bicep
            (sign*0.33, 0, 1.30, 0.072, 0.072), # Elbow
            (sign*0.37, 0, 1.15, 0.068, 0.068), # Thick Forearm
            (sign*0.39, 0, 1.02, 0.050, 0.048), # Wrist
            (sign*0.40, 0.01, 0.94, 0.052, 0.038), # Large Fist/Hand
        ]
        parts.append(create_arm_from_points(f"Raj_Arm_{sign}", arm_pts, mat_skin, subdiv_levels=1))

        # Gold Gauntlets on forearms
        gauntlet_pts = [
            (sign*0.35, 0, 1.22, 0.074, 0.074),
            (sign*0.385, 0, 1.05, 0.056, 0.054),
        ]
        parts.append(create_arm_from_points(f"Raj_Gauntlet_{sign}", gauntlet_pts, mat_gold, subdiv_levels=1))

        # Amber Power Band on biceps
        bpy.ops.mesh.primitive_torus_add(major_radius=0.085, minor_radius=0.012, location=(sign*0.29, 0, 1.42))
        band = bpy.context.active_object
        band.data.materials.append(mat_ember)
        parts.append(band)

    # 5. Heavy Legs & Combat Boots
    for sign in [1, -1]:
        leg_rings = [
            (0.14, sign*0.12, 0, 0.065, 0.065),
            (0.32, sign*0.12, 0, 0.085, 0.085), # Thick Calf
            (0.55, sign*0.12, 0.005, 0.080, 0.080), # Knee
            (0.80, sign*0.12, 0, 0.105, 0.105), # Heavy Quad
            (1.00, sign*0.12, 0, 0.110, 0.110), # Hip
        ]
        parts.append(create_continuous_body_limb(f"Raj_Leg_{sign}", leg_rings, mat_black, subdiv_levels=1))

        boot_rings = [
            (0.00, sign*0.12, -0.04, 0.070, 0.135),
            (0.06, sign*0.12, -0.04, 0.068, 0.125),
            (0.14, sign*0.12, -0.01, 0.070, 0.075),
            (0.22, sign*0.12, 0.00, 0.072, 0.072),
        ]
        parts.append(create_continuous_body_limb(f"Raj_Boot_{sign}", boot_rings, mat_gold, subdiv_levels=1))

    # 6. Join Mesh
    bpy.ops.object.select_all(action='DESELECT')
    for p in parts:
        p.select_set(True)
    bpy.context.view_layer.objects.active = parts[0]
    bpy.ops.object.join()
    mesh_obj = bpy.context.active_object
    mesh_obj.name = "StrengthHeroRaj_Mesh"

    # 7. Rig with Scaled Humanoid Armature
    armature = create_humanoid_armature("StrengthHeroRaj_Armature", scale_h)
    mesh_obj.select_set(True)
    armature.select_set(True)
    bpy.context.view_layer.objects.active = armature
    bpy.ops.object.parent_set(type='ARMATURE_AUTO')

    print(f"[Strength Hero Raj] Manifold humanoid built ({len(mesh_obj.data.vertices)} vertices).")

    # 8. Save & Export FBX
    blend_path = r"D:\Development\CSVS-GodMode\BlenderAssets\StrengthHeroRaj.blend"
    fbx_path = r"D:\Development\CSVS-GodMode\UnityProject\Assets\Art\Models\Characters\StrengthHeroRaj.fbx"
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
    print(f"[Strength Hero Raj] Exported -> {fbx_path}")

if __name__ == "__main__":
    build_strength_hero_raj()
