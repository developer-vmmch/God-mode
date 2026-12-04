# generate_officer_lourduraj.py — POWER UNKNOWN V0.4.0 (Phase 03)
# CSVS IT Tech — Continuous Manifold Humanoid Mesh & Skeletal Rig for Officer Lourduraj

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

def build_officer_lourduraj():
    bpy.ops.wm.read_factory_settings(use_empty=True)

    # 1. Materials (matching comic Page 12: Rich Blue Uniform, Indian skin, Black trousers/boots)
    mat_skin = create_smooth_material("M_Officer_Skin", (0.55, 0.34, 0.21, 1.0), metallic=0.0, roughness=0.52)
    mat_shirt = create_smooth_material("M_Officer_UniformBlue", (0.06, 0.16, 0.45, 1.0), metallic=0.04, roughness=0.68)
    mat_pants = create_smooth_material("M_Officer_Pants", (0.04, 0.06, 0.12, 1.0), metallic=0.02, roughness=0.72)
    mat_hair = create_smooth_material("M_Officer_Hair", (0.02, 0.02, 0.02, 1.0), metallic=0.0, roughness=0.82)
    mat_leather = create_smooth_material("M_Officer_Leather", (0.03, 0.03, 0.03, 1.0), metallic=0.12, roughness=0.35)
    mat_gold = create_smooth_material("M_Officer_Gold", (0.88, 0.68, 0.18, 1.0), metallic=0.90, roughness=0.22)
    mat_eye = create_smooth_material("M_Officer_Eye", (0.94, 0.94, 0.94, 1.0), metallic=0.0, roughness=0.1)

    parts = []

    # 2. Head & Neck (Forward is -Y)
    parts.extend(create_sculpted_head("Officer", (0, -0.01, 1.70), (1.0, 1.0, 1.0), mat_skin, mat_hair, mat_eye, has_beard=True))
    
    neck_rings = [
        (1.48, 0, 0, 0.068, 0.068),
        (1.55, 0, -0.005, 0.056, 0.056),
        (1.62, 0, -0.01, 0.054, 0.054),
    ]
    parts.append(create_continuous_body_limb("Officer_Neck", neck_rings, mat_skin, subdiv_levels=1))

    # 3. Continuous Torso (Shirt + Collar + Belt + Pelvis)
    torso_rings = [
        (0.96, 0, 0, 0.160, 0.115), # Overlapping into pelvis cleanly
        (1.06, 0, 0, 0.155, 0.110), # Belt line
        (1.18, 0, -0.005, 0.148, 0.105), # Waist
        (1.30, 0, -0.010, 0.175, 0.120), # Ribcage
        (1.43, 0, -0.010, 0.195, 0.125), # Broad Chest
        (1.51, 0, -0.005, 0.120, 0.095), # Shoulder slope / Collar
    ]
    parts.append(create_continuous_body_limb("Officer_Torso", torso_rings, mat_shirt, subdiv_levels=1))

    # Police Badge & Shoulder Epaulets
    bpy.ops.mesh.primitive_cube_add(size=0.04, location=(0.08, -0.125, 1.41))
    badge = bpy.context.active_object
    badge.scale = (0.9, 0.25, 1.1)
    bpy.ops.object.transform_apply(scale=True)
    badge.data.materials.append(mat_gold)
    parts.append(badge)

    for sign in [1, -1]:
        bpy.ops.mesh.primitive_cube_add(size=0.04, location=(sign*0.145, 0, 1.50))
        ep = bpy.context.active_object
        ep.scale = (2.0, 0.9, 0.3)
        bpy.ops.object.transform_apply(scale=True)
        ep.data.materials.append(mat_gold)
        parts.append(ep)

    # Duty Belt (tight fit around torso/pelvis junction)
    belt_rings = [
        (1.01, 0, 0, 0.168, 0.120),
        (1.07, 0, 0, 0.168, 0.120),
    ]
    parts.append(create_continuous_body_limb("Officer_Belt", belt_rings, mat_leather, subdiv_levels=1))

    bpy.ops.mesh.primitive_cube_add(size=0.045, location=(0, -0.125, 1.04))
    buckle = bpy.context.active_object
    buckle.scale = (1.3, 0.3, 0.9)
    bpy.ops.object.transform_apply(scale=True)
    buckle.data.materials.append(mat_gold)
    parts.append(buckle)

    # Pelvis
    pelvis_rings = [
        (0.86, 0, 0, 0.155, 0.110),
        (0.95, 0, 0, 0.172, 0.122),
        (1.04, 0, 0, 0.158, 0.112),
    ]
    parts.append(create_continuous_body_limb("Officer_Pelvis", pelvis_rings, mat_pants, subdiv_levels=1))

    # 4. Continuous Arms (Sleeve -> Bicep -> Elbow -> Forearm -> Hand)
    for sign in [1, -1]:
        # Short Police Sleeve (Blue)
        sleeve_pts = [
            (sign*0.17, 0, 1.46, 0.068, 0.068),
            (sign*0.23, 0, 1.38, 0.062, 0.062),
            (sign*0.26, 0, 1.30, 0.058, 0.058),
        ]
        parts.append(create_arm_from_points(f"Officer_Sleeve_{sign}", sleeve_pts, mat_shirt, subdiv_levels=1))

        # Exposed Arm (Forearm -> Hand)
        arm_pts = [
            (sign*0.25, 0, 1.31, 0.050, 0.050),
            (sign*0.28, 0, 1.21, 0.046, 0.046),
            (sign*0.32, 0, 1.08, 0.042, 0.042),
            (sign*0.34, 0, 0.96, 0.033, 0.030),
            (sign*0.35, 0.01, 0.89, 0.035, 0.025),
            (sign*0.355, 0.015, 0.84, 0.022, 0.015),
        ]
        parts.append(create_arm_from_points(f"Officer_Arm_{sign}", arm_pts, mat_skin, subdiv_levels=1))

    # 5. Continuous Legs & Tactical Boots
    for sign in [1, -1]:
        leg_rings = [
            (0.13, sign*0.10, 0, 0.052, 0.052), # Ankle
            (0.28, sign*0.10, 0, 0.068, 0.068), # Calf
            (0.50, sign*0.10, 0.005, 0.064, 0.064), # Knee
            (0.74, sign*0.10, 0, 0.082, 0.082), # Mid-thigh
            (0.94, sign*0.10, 0, 0.088, 0.088), # Hip socket
        ]
        parts.append(create_continuous_body_limb(f"Officer_Leg_{sign}", leg_rings, mat_pants, subdiv_levels=1))

        boot_rings = [
            (0.00, sign*0.10, 0.04, 0.055, 0.115), # Sole
            (0.05, sign*0.10, 0.04, 0.054, 0.110), # Toe box
            (0.10, sign*0.10, 0.01, 0.055, 0.065), # Boot cuff
            (0.16, sign*0.10, 0.00, 0.054, 0.056), # Top boot
        ]
        parts.append(create_continuous_body_limb(f"Officer_Boot_{sign}", boot_rings, mat_leather, subdiv_levels=1))

    # 6. Join into Single Mesh
    bpy.ops.object.select_all(action='DESELECT')
    for p in parts:
        p.select_set(True)
    bpy.context.view_layer.objects.active = parts[0]
    bpy.ops.object.join()
    mesh_obj = bpy.context.active_object
    mesh_obj.name = "OfficerLourduraj_Mesh"

    # 7. Armature & Skinning
    armature = create_humanoid_armature("OfficerLourduraj_Armature", 1.0)
    mesh_obj.select_set(True)
    armature.select_set(True)
    bpy.context.view_layer.objects.active = armature
    bpy.ops.object.parent_set(type='ARMATURE_AUTO')

    print(f"[Officer Lourduraj] Manifold humanoid built ({len(mesh_obj.data.vertices)} vertices).")

    # 8. Save & Export FBX
    blend_path = r"D:\Development\CSVS-GodMode\BlenderAssets\OfficerLourduraj.blend"
    fbx_path = r"D:\Development\CSVS-GodMode\UnityProject\Assets\Art\Models\Characters\OfficerLourduraj.fbx"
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
    print(f"[Officer Lourduraj] Exported -> {fbx_path}")

if __name__ == "__main__":
    build_officer_lourduraj()
