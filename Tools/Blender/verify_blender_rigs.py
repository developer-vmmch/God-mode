# verify_blender_rigs.py — POWER UNKNOWN V0.4.0 (Phase 04)
# CSVS IT Tech — Inspects actual Blender armatures, vertex groups, skin weights, and pose deformation

import bpy
import os
import math

MODELS = [
    r"D:\Development\CSVS-GodMode\BlenderAssets\OfficerLourduraj.blend",
    r"D:\Development\CSVS-GodMode\BlenderAssets\PoliceArmor.blend",
    r"D:\Development\CSVS-GodMode\BlenderAssets\StrengthHeroRaj.blend",
    r"D:\Development\CSVS-GodMode\BlenderAssets\WaterGirl.blend",
]

REQUIRED_BONES = [
    "Hips", "Spine", "Chest", "Neck", "Head",
    "LeftShoulder", "LeftUpperArm", "LeftLowerArm", "LeftHand",
    "RightShoulder", "RightUpperArm", "RightLowerArm", "RightHand",
    "LeftUpperLeg", "LeftLowerLeg", "LeftFoot",
    "RightUpperLeg", "RightLowerLeg", "RightFoot"
]

def verify_model(blend_path):
    bpy.ops.wm.open_mainfile(filepath=blend_path)
    name = os.path.basename(blend_path)
    armatures = [o for o in bpy.data.objects if o.type == 'ARMATURE']
    meshes = [o for o in bpy.data.objects if o.type == 'MESH']

    print(f"\n=== RIG AUDIT: {name} ===")
    if not armatures or not meshes:
        print(f"ERROR: Missing armature ({len(armatures)}) or mesh ({len(meshes)})")
        return False

    arm = armatures[0]
    mesh = meshes[0]
    bones = [b.name for b in arm.data.bones]
    missing_bones = [b for b in REQUIRED_BONES if b not in bones]
    print(f"Armature: {arm.name} | Bones: {len(bones)} | Missing Required: {missing_bones}")

    # Check vertex groups & unweighted vertices
    vg_names = {vg.name: vg.index for vg in mesh.vertex_groups}
    unweighted_verts = 0
    zero_weight_bones = []

    bone_vert_counts = {b: 0 for b in REQUIRED_BONES}
    for v in mesh.data.vertices:
        total_w = sum(g.weight for g in v.groups)
        if total_w < 0.001:
            unweighted_verts += 1
        for g in v.groups:
            if g.weight > 0.05:
                for bname, idx in vg_names.items():
                    if idx == g.group and bname in bone_vert_counts:
                        bone_vert_counts[bname] += 1

    for b, cnt in bone_vert_counts.items():
        if cnt == 0:
            zero_weight_bones.append(b)

    print(f"Mesh: {mesh.name} | Vertices: {len(mesh.data.vertices)} | Unweighted Verts: {unweighted_verts}")
    print(f"Bones with zero significant weights: {zero_weight_bones}")

    # Test Pose Deformation (Lift arms & bend knees)
    bpy.context.view_layer.objects.active = arm
    bpy.ops.object.mode_set(mode='POSE')
    for bname, angle_x, angle_z in [
        ("LeftUpperArm", 0, 0.5),
        ("RightUpperArm", 0, -0.5),
        ("LeftUpperLeg", -0.4, 0),
        ("LeftLowerLeg", 0.7, 0),
    ]:
        if bname in arm.pose.bones:
            pb = arm.pose.bones[bname]
            pb.rotation_mode = 'XYZ'
            pb.rotation_euler = (angle_x, 0.0, angle_z)
    bpy.context.view_layer.update()

    # Check evaluated mesh vertex displacement
    depsgraph = bpy.context.evaluated_depsgraph_get()
    eval_obj = mesh.evaluated_get(depsgraph)
    eval_mesh = eval_obj.to_mesh()
    moved_verts = 0
    for v_orig, v_eval in zip(mesh.data.vertices, eval_mesh.vertices):
        if (v_orig.co - v_eval.co).length > 0.01:
            moved_verts += 1
    eval_obj.to_mesh_clear()
    bpy.ops.object.mode_set(mode='OBJECT')

    print(f"Pose Deformation Test: {moved_verts}/{len(mesh.data.vertices)} vertices deformed under pose.")
    return len(missing_bones) == 0 and unweighted_verts == 0 and moved_verts > 100

if __name__ == "__main__":
    all_ok = True
    for m in MODELS:
        ok = verify_model(m)
        if not ok:
            all_ok = False
    print(f"\nOVERALL RIG AUDIT: {'PASS' if all_ok else 'NEEDS_FIX'}")
