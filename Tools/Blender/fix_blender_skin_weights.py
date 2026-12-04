# fix_blender_skin_weights.py — POWER UNKNOWN V0.4.0 (Phase 04)
# CSVS IT Tech — Assigns nearest-bone weights to any unweighted island vertices (armor plates, eyes, badges, hair)
# and re-exports clean FBX files to Unity.

import bpy
import os
from mathutils import Vector
from mathutils.geometry import intersect_point_line

TARGETS = [
    (r"D:\Development\CSVS-GodMode\BlenderAssets\OfficerLourduraj.blend",
     r"D:\Development\CSVS-GodMode\UnityProject\Assets\Art\Models\Characters\OfficerLourduraj.fbx"),
    (r"D:\Development\CSVS-GodMode\BlenderAssets\PoliceArmor.blend",
     r"D:\Development\CSVS-GodMode\UnityProject\Assets\Art\Models\Characters\PoliceArmor.fbx"),
    (r"D:\Development\CSVS-GodMode\BlenderAssets\StrengthHeroRaj.blend",
     r"D:\Development\CSVS-GodMode\UnityProject\Assets\Art\Models\Characters\StrengthHeroRaj.fbx"),
    (r"D:\Development\CSVS-GodMode\BlenderAssets\WaterGirl.blend",
     r"D:\Development\CSVS-GodMode\UnityProject\Assets\Art\Models\Characters\WaterGirl.fbx"),
]

def dist_point_to_segment(pt, a, b):
    closest, t = intersect_point_line(pt, a, b)
    if t < 0.0:
        closest = a
    elif t > 1.0:
        closest = b
    return (pt - closest).length

def fix_weights_and_export(blend_path, fbx_path):
    bpy.ops.wm.open_mainfile(filepath=blend_path)
    arm = [o for o in bpy.data.objects if o.type == 'ARMATURE'][0]
    mesh = [o for o in bpy.data.objects if o.type == 'MESH'][0]

    # Ensure vertex groups exist for all bones
    for bone in arm.data.bones:
        if bone.name not in mesh.vertex_groups:
            mesh.vertex_groups.new(name=bone.name)

    bone_segments = [(b.name, arm.matrix_world @ b.head_local, arm.matrix_world @ b.tail_local) for b in arm.data.bones]

    fixed_count = 0
    for v in mesh.data.vertices:
        total_w = sum(g.weight for g in v.groups)
        if total_w < 0.001:
            world_co = mesh.matrix_world @ v.co
            best_bone = None
            best_dist = 1e9
            for bname, head, tail in bone_segments:
                d = dist_point_to_segment(world_co, head, tail)
                if d < best_dist:
                    best_dist = d
                    best_bone = bname
            if best_bone:
                mesh.vertex_groups[best_bone].add([v.index], 1.0, 'REPLACE')
                fixed_count += 1

    print(f"[{os.path.basename(blend_path)}] Fixed {fixed_count} unweighted vertices.")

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
    print(f"[{os.path.basename(blend_path)}] Re-exported FBX -> {fbx_path}")

if __name__ == "__main__":
    for b, f in TARGETS:
        fix_weights_and_export(b, f)
