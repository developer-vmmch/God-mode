# generate_water_girl.py — POWER UNKNOWN V0.4.0 (Phase 03)
# CSVS IT Tech — Female Humanoid Model & Skeletal Rig for Water Girl
# Based on Martin Lourduraj's comic 'Power Unknown The Intro' (Azure Hair, Blue/Cyan Hydro Suit)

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

def build_water_girl():
    bpy.ops.wm.read_factory_settings(use_empty=True)

    # 1. Materials (matching comic Page 10, 14, 20: Long Azure/Blue Hair, Cyan/Blue Suit, Silver/White Trim)
    mat_skin = create_smooth_material("M_WaterGirl_Skin", (0.62, 0.42, 0.30, 1.0), metallic=0.0, roughness=0.45)
    mat_suit_blue = create_smooth_material("M_WaterGirl_SuitBlue", (0.04, 0.32, 0.72, 1.0), metallic=0.18, roughness=0.35)
    mat_suit_cyan = create_smooth_material("M_WaterGirl_Cyan", (0.05, 0.75, 0.95, 1.0), metallic=0.10, roughness=0.25, emission=(0.05, 0.75, 0.95, 1.0), emission_strength=1.2)
    mat_hair = create_smooth_material("M_WaterGirl_AzureHair", (0.04, 0.25, 0.65, 1.0), metallic=0.05, roughness=0.40)
    mat_silver = create_smooth_material("M_WaterGirl_Silver", (0.85, 0.90, 0.96, 1.0), metallic=0.80, roughness=0.25)
    mat_eye = create_smooth_material("M_WaterGirl_Eye", (0.94, 0.94, 0.94, 1.0), metallic=0.0, roughness=0.1)

    parts = []
    scale_h = 0.94 # Sleek athletic female height (1.69m)

    # 2. Head & Neck (No beard, long flowing azure hair)
    parts.extend(create_sculpted_head("WaterGirl", (0, -0.01, 1.60), (0.90, 0.92, 0.94), mat_skin, mat_hair, mat_eye, has_beard=False, long_hair=True))

    neck_rings = [
        (1.40, 0, 0, 0.048, 0.048),
        (1.47, 0, -0.005, 0.042, 0.042),
        (1.53, 0, -0.01, 0.040, 0.040),
    ]
    parts.append(create_continuous_body_limb("WaterGirl_Neck", neck_rings, mat_skin, subdiv_levels=1))

    # 3. Athletic Female Torso (Hourglass proportions, Streamlined Hydro Suit)
    torso_rings = [
        (0.91, 0, 0, 0.135, 0.095), # Hips overlap
        (1.01, 0, 0, 0.115, 0.085), # Slender Waist
        (1.13, 0, -0.005, 0.125, 0.092), # Ribcage
        (1.27, 0, -0.012, 0.155, 0.112), # Bust / Chest
        (1.37, 0, -0.005, 0.140, 0.092), # Collarbone / Shoulders
        (1.42, 0, -0.002, 0.095, 0.075), # Base of neck
    ]
    parts.append(create_continuous_body_limb("WaterGirl_Torso", torso_rings, mat_suit_blue, subdiv_levels=1))

    # Glowing Cyan Hydro Chest Emblem & Silver Waist Belt
    bpy.ops.mesh.primitive_uv_sphere_add(segments=16, ring_count=12, radius=0.025, location=(0, -0.112, 1.25))
    core = bpy.context.active_object
    core.scale = (1.2, 0.3, 1.4)
    bpy.ops.object.transform_apply(scale=True)
    core.data.materials.append(mat_suit_cyan)
    parts.append(core)

    belt_rings = [
        (0.99, 0, 0, 0.122, 0.090),
        (1.03, 0, 0, 0.122, 0.090),
    ]
    parts.append(create_continuous_body_limb("WaterGirl_Belt", belt_rings, mat_silver, subdiv_levels=1))

    # Pelvis
    pelvis_rings = [
        (0.80, 0, 0, 0.135, 0.095),
        (0.90, 0, 0, 0.152, 0.108),
        (0.99, 0, 0, 0.130, 0.092),
    ]
    parts.append(create_continuous_body_limb("WaterGirl_Pelvis", pelvis_rings, mat_suit_blue, subdiv_levels=1))

    # 4. Slender Athletic Arms (Silver Shoulder Guards + Exposed Arms + Cyan Gauntlets)
    for sign in [1, -1]:
        # Silver Shoulder Pauldron
        bpy.ops.mesh.primitive_uv_sphere_add(segments=16, ring_count=12, radius=0.055, location=(sign*0.16, 0, 1.37))
        pauldron = bpy.context.active_object
        pauldron.scale = (1.0, 1.0, 0.8)
        bpy.ops.object.transform_apply(scale=True)
        pauldron.data.materials.append(mat_silver)
        parts.append(pauldron)

        # Exposed Arm (Skin)
        arm_pts = [
            (sign*0.16, 0, 1.36, 0.044, 0.044),
            (sign*0.21, 0, 1.25, 0.040, 0.040),
            (sign*0.25, 0, 1.13, 0.036, 0.036),
            (sign*0.29, 0, 1.00, 0.034, 0.034),
            (sign*0.31, 0, 0.89, 0.026, 0.024),
            (sign*0.32, 0.01, 0.82, 0.028, 0.020),
        ]
        parts.append(create_arm_from_points(f"WaterGirl_Arm_{sign}", arm_pts, mat_skin, subdiv_levels=1))

        # Hydro Wrist Gauntlets (Blue/Cyan)
        gauntlet_pts = [
            (sign*0.275, 0, 1.05, 0.039, 0.039),
            (sign*0.308, 0, 0.90, 0.030, 0.028),
        ]
        parts.append(create_arm_from_points(f"WaterGirl_Bracer_{sign}", gauntlet_pts, mat_suit_cyan, subdiv_levels=1))

    # 5. Athletic Legs & Hydro Boots
    for sign in [1, -1]:
        leg_rings = [
            (0.12, sign*0.09, 0, 0.040, 0.040),
            (0.28, sign*0.09, 0, 0.055, 0.055),
            (0.48, sign*0.09, 0.004, 0.050, 0.050),
            (0.70, sign*0.09, 0, 0.070, 0.070),
            (0.88, sign*0.09, 0, 0.076, 0.076),
        ]
        parts.append(create_continuous_body_limb(f"WaterGirl_Leg_{sign}", leg_rings, mat_suit_blue, subdiv_levels=1))

        boot_rings = [
            (0.00, sign*0.09, -0.03, 0.044, 0.098),
            (0.04, sign*0.09, -0.03, 0.043, 0.092),
            (0.12, sign*0.09, -0.01, 0.044, 0.050),
            (0.26, sign*0.09, 0.00, 0.056, 0.056),
        ]
        parts.append(create_continuous_body_limb(f"WaterGirl_Boot_{sign}", boot_rings, mat_silver, subdiv_levels=1))

    # 6. Join Mesh
    bpy.ops.object.select_all(action='DESELECT')
    for p in parts:
        p.select_set(True)
    bpy.context.view_layer.objects.active = parts[0]
    bpy.ops.object.join()
    mesh_obj = bpy.context.active_object
    mesh_obj.name = "WaterGirl_Mesh"

    # 7. Armature & Skinning
    armature = create_humanoid_armature("WaterGirl_Armature", scale_h)
    mesh_obj.select_set(True)
    armature.select_set(True)
    bpy.context.view_layer.objects.active = armature
    bpy.ops.object.parent_set(type='ARMATURE_AUTO')

    print(f"[Water Girl] Manifold female humanoid built ({len(mesh_obj.data.vertices)} vertices).")

    # 8. Save & Export FBX
    blend_path = r"D:\Development\CSVS-GodMode\BlenderAssets\WaterGirl.blend"
    fbx_path = r"D:\Development\CSVS-GodMode\UnityProject\Assets\Art\Models\Characters\WaterGirl.fbx"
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
    print(f"[Water Girl] Exported -> {fbx_path}")

if __name__ == "__main__":
    build_water_girl()
