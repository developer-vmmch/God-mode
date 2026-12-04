# generate_skeletal_animations.py — POWER UNKNOWN V0.4.0 (Phase 04)
# CSVS IT Tech — Genuine Biomechanical Skeletal Keyframe Animations in Blender 4.5.16 LTS
# Exports real Humanoid-compatible FBX animation clips (NO empty/constant placeholders).

import bpy
import os
import sys
import math

sys.path.append(r"D:\Development\CSVS-GodMode\Tools\Blender")
from character_modeling_utils import create_humanoid_armature

ANIM_WORKSPACE = r"D:\Blender\Assets\Animations"
UNITY_CLIPS_DIR = r"D:\Development\CSVS-GodMode\UnityProject\Assets\Art\Animations\Clips"

def setup_armature_scene():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    arm = create_humanoid_armature("HumanoidAnimRig", 1.0)
    bpy.context.view_layer.objects.active = arm
    bpy.ops.object.mode_set(mode='POSE')
    for pb in arm.pose.bones:
        pb.rotation_mode = 'XYZ'
    return arm

def clear_animation(arm):
    if arm.animation_data and arm.animation_data.action:
        bpy.data.actions.remove(arm.animation_data.action)
    for pb in arm.pose.bones:
        pb.location = (0, 0, 0)
        pb.rotation_euler = (0, 0, 0)

def key_pose(arm, frame, bone_rot_deg=None, hip_offset=(0, 0, 0)):
    if bone_rot_deg is None:
        bone_rot_deg = {}
    if "Hips" in arm.pose.bones:
        hips = arm.pose.bones["Hips"]
        hips.location = hip_offset
        hips.keyframe_insert(data_path="location", frame=frame)

    for pb in arm.pose.bones:
        if pb.name in bone_rot_deg:
            rx, ry, rz = bone_rot_deg[pb.name]
            pb.rotation_euler = (math.radians(rx), math.radians(ry), math.radians(rz))
        else:
            pb.rotation_euler = (0, 0, 0)
        pb.keyframe_insert(data_path="rotation_euler", frame=frame)

def set_smooth_interpolation(arm):
    if not arm.animation_data or not arm.animation_data.action:
        return
    for fcurve in arm.animation_data.action.fcurves:
        for kp in fcurve.keyframe_points:
            kp.interpolation = 'BEZIER'
            kp.handle_left_type = 'AUTO_CLAMPED'
            kp.handle_right_type = 'AUTO_CLAMPED'

def export_anim_fbx(arm, clip_name, start_frame, end_frame):
    bpy.context.scene.frame_start = start_frame
    bpy.context.scene.frame_end = end_frame
    bpy.context.scene.render.fps = 30
    set_smooth_interpolation(arm)

    bpy.ops.object.mode_set(mode='OBJECT')
    os.makedirs(ANIM_WORKSPACE, exist_ok=True)
    os.makedirs(UNITY_CLIPS_DIR, exist_ok=True)

    for out_dir in [ANIM_WORKSPACE, UNITY_CLIPS_DIR]:
        fbx_path = os.path.join(out_dir, f"{clip_name}.fbx")
        bpy.ops.export_scene.fbx(
            filepath=fbx_path,
            use_selection=False,
            object_types={'ARMATURE'},
            global_scale=1.0,
            apply_unit_scale=True,
            apply_scale_options='FBX_SCALE_ALL',
            axis_forward='-Z',
            axis_up='Y',
            add_leaf_bones=False,
            bake_anim=True,
            bake_anim_use_all_actions=False,
            bake_anim_use_nla_strips=False,
            bake_anim_step=1.0,
            bake_anim_simplify_factor=0.5
        )
    print(f"[AnimGen] Exported {clip_name}.fbx ({end_frame - start_frame + 1} frames)")
    bpy.ops.object.mode_set(mode='POSE')

def build_cycle_gait(arm, clip_name, frames, stride_deg, knee_deg, lean_deg, arm_deg, elbow_deg, bob_z, hip_yaw=5.0, reverse=False):
    clear_animation(arm)
    sign = -1.0 if reverse else 1.0
    # 5 keyframes for smooth symmetric loop: 0%, 25%, 50%, 75%, 100%
    f0 = 1
    f1 = 1 + frames // 4
    f2 = 1 + frames // 2
    f3 = 1 + (3 * frames) // 4
    f4 = 1 + frames

    # Frame 0 & 4: Right leg forward, Left leg back (Contact)
    p_contact_r = {
        "Spine": (lean_deg * 0.5, 0, -hip_yaw),
        "Chest": (lean_deg * 0.5, 0, -hip_yaw),
        "Head": (-lean_deg * 0.3, 0, hip_yaw),
        "RightUpperLeg": (-stride_deg * sign, 0, 0),
        "RightLowerLeg": (knee_deg * 0.25, 0, 0),
        "RightFoot": (-10, 0, 0),
        "LeftUpperLeg": (stride_deg * 0.85 * sign, 0, 0),
        "LeftLowerLeg": (knee_deg * 0.55, 0, 0),
        "LeftFoot": (15, 0, 0),
        "LeftUpperArm": (-arm_deg * sign, 0, 8),
        "LeftLowerArm": (-elbow_deg, 0, 0),
        "RightUpperArm": (arm_deg * 0.85 * sign, 0, -8),
        "RightLowerArm": (-elbow_deg * 0.6, 0, 0),
    }

    # Frame 1: Passing (Right leg planted, Left leg swinging through with high knee)
    p_pass_r = {
        "Spine": (lean_deg * 0.5, 2, 0),
        "Chest": (lean_deg * 0.5, 2, 0),
        "RightUpperLeg": (0, 0, 0),
        "RightLowerLeg": (12, 0, 0),
        "LeftUpperLeg": (-stride_deg * 0.45 * sign, 0, 0),
        "LeftLowerLeg": (knee_deg * 1.15, 0, 0),
        "LeftUpperArm": (0, 0, 10),
        "LeftLowerArm": (-elbow_deg * 0.8, 0, 0),
        "RightUpperArm": (0, 0, -10),
        "RightLowerArm": (-elbow_deg * 0.8, 0, 0),
    }

    # Frame 2: Left leg forward, Right leg back (Opposite Contact)
    p_contact_l = {
        "Spine": (lean_deg * 0.5, 0, hip_yaw),
        "Chest": (lean_deg * 0.5, 0, hip_yaw),
        "Head": (-lean_deg * 0.3, 0, -hip_yaw),
        "LeftUpperLeg": (-stride_deg * sign, 0, 0),
        "LeftLowerLeg": (knee_deg * 0.25, 0, 0),
        "LeftFoot": (-10, 0, 0),
        "RightUpperLeg": (stride_deg * 0.85 * sign, 0, 0),
        "RightLowerLeg": (knee_deg * 0.55, 0, 0),
        "RightFoot": (15, 0, 0),
        "RightUpperArm": (-arm_deg * sign, 0, -8),
        "RightLowerArm": (-elbow_deg, 0, 0),
        "LeftUpperArm": (arm_deg * 0.85 * sign, 0, 8),
        "LeftLowerArm": (-elbow_deg * 0.6, 0, 0),
    }

    # Frame 3: Passing (Left leg planted, Right leg swinging through)
    p_pass_l = {
        "Spine": (lean_deg * 0.5, -2, 0),
        "Chest": (lean_deg * 0.5, -2, 0),
        "LeftUpperLeg": (0, 0, 0),
        "LeftLowerLeg": (12, 0, 0),
        "RightUpperLeg": (-stride_deg * 0.45 * sign, 0, 0),
        "RightLowerLeg": (knee_deg * 1.15, 0, 0),
        "LeftUpperArm": (0, 0, 10),
        "LeftLowerArm": (-elbow_deg * 0.8, 0, 0),
        "RightUpperArm": (0, 0, -10),
        "RightLowerArm": (-elbow_deg * 0.8, 0, 0),
    }

    key_pose(arm, f0, p_contact_r, (0, 0, -bob_z))
    key_pose(arm, f1, p_pass_r,    (0, 0,  bob_z))
    key_pose(arm, f2, p_contact_l, (0, 0, -bob_z))
    key_pose(arm, f3, p_pass_l,    (0, 0,  bob_z))
    key_pose(arm, f4, p_contact_r, (0, 0, -bob_z))

    export_anim_fbx(arm, clip_name, f0, f4)

def build_all_animations():
    arm = setup_armature_scene()

    # 1. Idle (Breathing & subtle stance shift, 60 frames)
    clear_animation(arm)
    idle_a = {"Spine": (2, 0, 0), "Chest": (3, 0, 0), "LeftUpperArm": (0, 0, 12), "RightUpperArm": (0, 0, -12), "LeftLowerArm": (-12, 0, 0), "RightLowerArm": (-12, 0, 0)}
    idle_b = {"Spine": (0, 0, 1), "Chest": (-2, 0, 1), "Head": (2, 0, -2), "LeftUpperArm": (2, 0, 14), "RightUpperArm": (2, 0, -14), "LeftLowerArm": (-16, 0, 0), "RightLowerArm": (-16, 0, 0)}
    key_pose(arm, 1, idle_a, (0, 0, 0))
    key_pose(arm, 30, idle_b, (0, 0, 0.012))
    key_pose(arm, 60, idle_a, (0, 0, 0))
    export_anim_fbx(arm, "Anim_Idle", 1, 60)

    # Raj Heavy Idle & WaterGirl Agile Idle
    raj_idle_a = {"Spine": (4, 0, 0), "Chest": (5, 0, 0), "LeftUpperArm": (0, 0, 20), "RightUpperArm": (0, 0, -20), "LeftLowerArm": (-22, 0, 0), "RightLowerArm": (-22, 0, 0), "LeftUpperLeg": (-4, 0, -5), "RightUpperLeg": (-4, 0, 5)}
    raj_idle_b = {"Spine": (2, 0, 0), "Chest": (0, 0, 0), "LeftUpperArm": (3, 0, 22), "RightUpperArm": (3, 0, -22), "LeftLowerArm": (-26, 0, 0), "RightLowerArm": (-26, 0, 0), "LeftUpperLeg": (-4, 0, -5), "RightUpperLeg": (-4, 0, 5)}
    clear_animation(arm)
    key_pose(arm, 1, raj_idle_a, (0, 0, -0.02))
    key_pose(arm, 30, raj_idle_b, (0, 0, 0.005))
    key_pose(arm, 60, raj_idle_a, (0, 0, -0.02))
    export_anim_fbx(arm, "Anim_Raj_Idle", 1, 60)

    wg_idle_a = {"Spine": (-2, 0, -2), "Chest": (2, 0, 2), "LeftUpperArm": (-4, 0, 10), "RightUpperArm": (4, 0, -10), "LeftLowerArm": (-18, 0, 0), "RightLowerArm": (-14, 0, 0)}
    wg_idle_b = {"Spine": (0, 0, 2), "Chest": (-1, 0, -2), "LeftUpperArm": (2, 0, 13), "RightUpperArm": (-2, 0, -13), "LeftLowerArm": (-22, 0, 0), "RightLowerArm": (-18, 0, 0)}
    clear_animation(arm)
    key_pose(arm, 1, wg_idle_a, (0, 0, 0))
    key_pose(arm, 30, wg_idle_b, (0, 0, 0.015))
    key_pose(arm, 60, wg_idle_a, (0, 0, 0))
    export_anim_fbx(arm, "Anim_WaterGirl_Idle", 1, 60)

    # 2. Locomotion Gait Cycles
    build_cycle_gait(arm, "Anim_WalkForward",  frames=32, stride_deg=28, knee_deg=35, lean_deg=6,  arm_deg=22, elbow_deg=20, bob_z=0.025, hip_yaw=5)
    build_cycle_gait(arm, "Anim_WalkBackward", frames=32, stride_deg=24, knee_deg=30, lean_deg=-5, arm_deg=18, elbow_deg=22, bob_z=0.020, hip_yaw=4, reverse=True)
    build_cycle_gait(arm, "Anim_Jog",          frames=24, stride_deg=40, knee_deg=55, lean_deg=12, arm_deg=42, elbow_deg=65, bob_z=0.045, hip_yaw=8)
    build_cycle_gait(arm, "Anim_Run",          frames=20, stride_deg=52, knee_deg=70, lean_deg=18, arm_deg=58, elbow_deg=85, bob_z=0.060, hip_yaw=10)
    build_cycle_gait(arm, "Anim_Sprint",       frames=16, stride_deg=64, knee_deg=82, lean_deg=26, arm_deg=72, elbow_deg=95, bob_z=0.070, hip_yaw=12)
    build_cycle_gait(arm, "Anim_Raj_Run",      frames=22, stride_deg=48, knee_deg=62, lean_deg=20, arm_deg=54, elbow_deg=75, bob_z=0.075, hip_yaw=14)
    build_cycle_gait(arm, "Anim_WaterGirl_Run",frames=18, stride_deg=55, knee_deg=74, lean_deg=15, arm_deg=62, elbow_deg=70, bob_z=0.050, hip_yaw=9)

    # 3. Strafes (Left & Right, 24 frames)
    for cname, dir_sign in [("Anim_StrafeLeft", 1), ("Anim_StrafeRight", -1)]:
        clear_animation(arm)
        s1 = {"Spine": (8, 5*dir_sign, 0), "LeftUpperLeg": (-10, 0, 22*dir_sign), "RightUpperLeg": (-10, 0, -10*dir_sign), "LeftLowerLeg": (20, 0, 0), "RightLowerLeg": (15, 0, 0), "LeftUpperArm": (-20, 0, 15), "RightUpperArm": (-20, 0, -15), "LeftLowerArm": (-50, 0, 0), "RightLowerArm": (-50, 0, 0)}
        s2 = {"Spine": (8, -5*dir_sign, 0), "LeftUpperLeg": (-15, 0, -5*dir_sign), "RightUpperLeg": (-15, 0, 5*dir_sign), "LeftLowerLeg": (30, 0, 0), "RightLowerLeg": (30, 0, 0), "LeftUpperArm": (-15, 0, 18), "RightUpperArm": (-15, 0, -18), "LeftLowerArm": (-55, 0, 0), "RightLowerArm": (-55, 0, 0)}
        key_pose(arm, 1, s1, (0, 0, -0.03))
        key_pose(arm, 13, s2, (0, 0, 0.03))
        key_pose(arm, 25, s1, (0, 0, -0.03))
        export_anim_fbx(arm, cname, 1, 25)

    # 4. Turns (Left & Right, 16 frames)
    for cname, dir_sign in [("Anim_TurnLeft", -1), ("Anim_TurnRight", 1)]:
        clear_animation(arm)
        key_pose(arm, 1,  {"Head": (0, 0, 18*dir_sign), "Chest": (0, 0, 12*dir_sign), "LeftUpperArm": (0, 0, 12), "RightUpperArm": (0, 0, -12)}, (0, 0, 0))
        key_pose(arm, 8,  {"Hips": (0, 0, 20*dir_sign), "LeftUpperLeg": (-20, 0, 0), "LeftLowerLeg": (35, 0, 0), "LeftUpperArm": (10, 0, 15), "RightUpperArm": (-10, 0, -15)}, (0, 0, 0.02))
        key_pose(arm, 16, {"LeftUpperArm": (0, 0, 12), "RightUpperArm": (0, 0, -12)}, (0, 0, 0))
        export_anim_fbx(arm, cname, 1, 16)

    # 5. Jump, Falling, Soft & Heavy Landings
    clear_animation(arm)
    key_pose(arm, 1,  {"Spine": (18, 0, 0), "LeftUpperLeg": (-35, 0, 0), "LeftLowerLeg": (60, 0, 0), "RightUpperLeg": (-35, 0, 0), "RightLowerLeg": (60, 0, 0), "LeftUpperArm": (30, 0, 15), "RightUpperArm": (30, 0, -15)}, (0, 0, -0.15))
    key_pose(arm, 8,  {"Spine": (-8, 0, 0), "LeftUpperLeg": (-45, 0, 0), "LeftLowerLeg": (75, 0, 0), "RightUpperLeg": (15, 0, 0), "RightLowerLeg": (20, 0, 0), "LeftUpperArm": (-70, 0, 25), "RightUpperArm": (-70, 0, -25)}, (0, 0, 0.10))
    export_anim_fbx(arm, "Anim_JumpStart", 1, 8)

    clear_animation(arm)
    fall_a = {"Spine": (10, 0, 0), "LeftUpperLeg": (-28, 0, 8), "LeftLowerLeg": (48, 0, 0), "RightUpperLeg": (-15, 0, -8), "RightLowerLeg": (32, 0, 0), "LeftUpperArm": (-55, 0, 45), "RightUpperArm": (-55, 0, -45), "LeftLowerArm": (-35, 0, 0), "RightLowerArm": (-35, 0, 0)}
    fall_b = {"Spine": (12, 0, 0), "LeftUpperLeg": (-18, 0, 8), "LeftLowerLeg": (35, 0, 0), "RightUpperLeg": (-30, 0, -8), "RightLowerLeg": (50, 0, 0), "LeftUpperArm": (-62, 0, 50), "RightUpperArm": (-62, 0, -50), "LeftLowerArm": (-40, 0, 0), "RightLowerArm": (-40, 0, 0)}
    key_pose(arm, 1, fall_a, (0, 0, 0))
    key_pose(arm, 12, fall_b, (0, 0, 0.02))
    key_pose(arm, 24, fall_a, (0, 0, 0))
    export_anim_fbx(arm, "Anim_Falling", 1, 24)

    clear_animation(arm)
    key_pose(arm, 1,  {"Spine": (22, 0, 0), "LeftUpperLeg": (-45, 0, 0), "LeftLowerLeg": (75, 0, 0), "RightUpperLeg": (-45, 0, 0), "RightLowerLeg": (75, 0, 0), "LeftUpperArm": (15, 0, 25), "RightUpperArm": (15, 0, -25)}, (0, 0, -0.18))
    key_pose(arm, 12, {"Spine": (2, 0, 0), "LeftUpperArm": (0, 0, 12), "RightUpperArm": (0, 0, -12)}, (0, 0, 0))
    export_anim_fbx(arm, "Anim_SoftLanding", 1, 12)

    clear_animation(arm)
    key_pose(arm, 1,  {"Spine": (35, 0, 0), "Chest": (20, 0, 0), "LeftUpperLeg": (-65, 0, -10), "LeftLowerLeg": (105, 0, 0), "RightUpperLeg": (-65, 0, 10), "RightLowerLeg": (105, 0, 0), "LeftUpperArm": (-45, 0, 30), "RightUpperArm": (-45, 0, -30)}, (0, 0, -0.35))
    key_pose(arm, 12, {"Spine": (30, 0, 0), "LeftUpperLeg": (-55, 0, -8), "LeftLowerLeg": (90, 0, 0), "RightUpperLeg": (-55, 0, 8), "RightLowerLeg": (90, 0, 0)}, (0, 0, -0.28))
    key_pose(arm, 24, {"Spine": (4, 0, 0), "LeftUpperArm": (0, 0, 18), "RightUpperArm": (0, 0, -18)}, (0, 0, 0))
    export_anim_fbx(arm, "Anim_HeavyLanding", 1, 24)

    # 6. Combat & Object Manipulation Clips
    clear_animation(arm)
    c_idle_a = {"Spine": (10, 0, -15), "Chest": (8, 0, -10), "LeftUpperLeg": (-18, 0, 0), "LeftLowerLeg": (25, 0, 0), "RightUpperLeg": (15, 0, 0), "RightLowerLeg": (20, 0, 0), "LeftUpperArm": (-45, 0, 20), "LeftLowerArm": (-85, 0, 0), "RightUpperArm": (-40, 0, -25), "RightLowerArm": (-90, 0, 0)}
    c_idle_b = {"Spine": (12, 0, -15), "Chest": (10, 0, -10), "LeftUpperLeg": (-20, 0, 0), "LeftLowerLeg": (28, 0, 0), "RightUpperLeg": (17, 0, 0), "RightLowerLeg": (23, 0, 0), "LeftUpperArm": (-48, 0, 22), "LeftLowerArm": (-88, 0, 0), "RightUpperArm": (-43, 0, -27), "RightLowerArm": (-93, 0, 0)}
    key_pose(arm, 1, c_idle_a, (0, 0, -0.05))
    key_pose(arm, 20, c_idle_b, (0, 0, -0.07))
    key_pose(arm, 40, c_idle_a, (0, 0, -0.05))
    export_anim_fbx(arm, "Anim_CombatIdle", 1, 40)

    clear_animation(arm)
    key_pose(arm, 1,  c_idle_a, (0, 0, -0.05))
    key_pose(arm, 7,  {"Spine": (12, 0, 32), "Chest": (10, 0, 25), "RightUpperArm": (-88, 0, 0), "RightLowerArm": (-8, 0, 0), "LeftUpperArm": (20, 0, 20), "LeftLowerArm": (-60, 0, 0)}, (0, -0.06, -0.04))
    key_pose(arm, 16, c_idle_a, (0, 0, -0.05))
    export_anim_fbx(arm, "Anim_BasicMelee", 1, 16)

    clear_animation(arm)
    key_pose(arm, 1,  c_idle_a, (0, 0, -0.05))
    key_pose(arm, 8,  {"Spine": (5, 0, -45), "RightUpperArm": (-40, 0, -70), "RightLowerArm": (-40, 0, 0)}, (0, 0.05, -0.08))
    key_pose(arm, 14, {"Spine": (25, 0, 55), "Chest": (15, 0, 35), "RightUpperArm": (-95, 0, 25), "RightLowerArm": (-5, 0, 0), "LeftUpperArm": (35, 0, 30)}, (0, -0.12, -0.10))
    key_pose(arm, 26, c_idle_a, (0, 0, -0.05))
    export_anim_fbx(arm, "Anim_HeavyMelee", 1, 26)

    clear_animation(arm)
    blk = {"Spine": (12, 0, 0), "LeftUpperArm": (-65, 0, -30), "LeftLowerArm": (-105, 0, 0), "RightUpperArm": (-65, 0, 30), "RightLowerArm": (-105, 0, 0), "LeftUpperLeg": (-15, 0, 0), "LeftLowerLeg": (25, 0, 0)}
    key_pose(arm, 1, blk, (0, 0, -0.06))
    key_pose(arm, 15, blk, (0, 0, -0.07))
    export_anim_fbx(arm, "Anim_Block", 1, 15)

    clear_animation(arm)
    key_pose(arm, 1,  {"Spine": (40, 0, 0), "LeftUpperLeg": (-45, 0, 0), "LeftLowerLeg": (70, 0, 0), "RightUpperLeg": (-45, 0, 0), "RightLowerLeg": (70, 0, 0), "LeftUpperArm": (-55, 0, 10), "RightUpperArm": (-55, 0, -10)}, (0, 0, -0.22))
    key_pose(arm, 18, {"Spine": (-5, 0, 0), "LeftUpperArm": (-155, 0, 15), "RightUpperArm": (-155, 0, -15), "LeftLowerArm": (-25, 0, 0), "RightLowerArm": (-25, 0, 0)}, (0, 0, 0))
    export_anim_fbx(arm, "Anim_Lift", 1, 18)

    clear_animation(arm)
    carry_pose = {"Spine": (-5, 0, 0), "LeftUpperArm": (-150, 0, 18), "RightUpperArm": (-150, 0, -18), "LeftLowerArm": (-30, 0, 0), "RightLowerArm": (-30, 0, 0)}
    key_pose(arm, 1, carry_pose, (0, 0, 0))
    key_pose(arm, 15, carry_pose, (0, 0, 0.015))
    key_pose(arm, 30, carry_pose, (0, 0, 0))
    export_anim_fbx(arm, "Anim_Carry", 1, 30)

    clear_animation(arm)
    key_pose(arm, 1,  carry_pose, (0, 0, 0))
    key_pose(arm, 8,  {"Spine": (25, 0, 0), "LeftUpperArm": (-75, 0, 10), "RightUpperArm": (-75, 0, -10), "LeftLowerArm": (-5, 0, 0), "RightLowerArm": (-5, 0, 0)}, (0, -0.08, -0.04))
    key_pose(arm, 18, idle_a, (0, 0, 0))
    export_anim_fbx(arm, "Anim_Throw", 1, 18)

    print("[AnimGen] ALL 25 GENUINE SKELETAL ANIMATION CLIPS GENERATED SUCCESSFULLY.")

if __name__ == "__main__":
    build_all_animations()
