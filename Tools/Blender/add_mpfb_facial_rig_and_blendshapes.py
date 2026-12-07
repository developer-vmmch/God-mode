# add_mpfb_facial_rig_and_blendshapes.py — POWER UNKNOWN V0.6.0 (Phase 06B/06C/06E)
# CSVS IT Tech — Bakes MPFB MASK modifiers cleanly, adds 13+ anatomical facial blendshapes
# (Blink_L/R, Smile, Frown, Anger, Surprise, Concern, Pain, JawOpen, Viseme_AA/EE/OO, Muscle_Flex),
# and re-exports FBXs preserving 100% of blendshapes for Unity 6.

import bpy
import bmesh
import os
import math
from mathutils import Vector

CHARS = [
    ("OfficerLourduraj_MPFB.blend", "OfficerLourduraj.fbx", "OfficerLourduraj_Body", False),
    ("StrengthHeroRaj_MPFB.blend",  "StrengthHeroRaj.fbx",  "StrengthHeroRaj_Body",  True),
    ("WaterGirl_MPFB.blend",        "WaterGirl.fbx",        "WaterGirl_Body",        False),
]

BLEND_DIR = r"D:\Development\CSVS-GodMode\BlenderAssets"
FBX_DIR   = r"D:\Development\CSVS-GodMode\UnityProject\Assets\Art\Models\Characters"

def bake_masks_into_mesh(obj):
    """Deletes HelperGeometry and MASK-hidden vertices directly via bmesh so Shape Keys export cleanly to FBX."""
    if obj.data.shape_keys:
        obj.shape_key_clear()

    helper_vg = obj.vertex_groups.get("HelperGeometry")
    helper_idx = helper_vg.index if helper_vg else -1

    # Collect ALL Delete.* mask vertex groups (regardless of invert flag, MPFB marks hidden verts > 0.5)
    mask_vg_indices = {g.index for g in obj.vertex_groups if g.name.startswith("Delete.")}
    for m in list(obj.modifiers):
        if m.type == 'MASK':
            obj.modifiers.remove(m)

    bm = bmesh.new()
    bm.from_mesh(obj.data)
    bm.verts.ensure_lookup_table()
    dvert_lay = bm.verts.layers.deform.active
    to_del = []
    if dvert_lay is not None:
        for v in bm.verts:
            dv = v[dvert_lay]
            w_co = obj.matrix_world @ v.co
            is_helper = (helper_idx >= 0 and helper_idx in dv and dv[helper_idx] > 0.5)
            is_masked = any(idx in dv and dv[idx] > 0.5 for idx in mask_vg_indices)
            # For Raj (sleeveless), also hide body legs/pelvis under trousers (z < 1.05m) so knees/hips never poke through
            is_raj_under_pants = (obj.name == "StrengthHeroRaj_Body" and w_co.z < 1.05)
            if is_helper or is_masked or is_raj_under_pants:
                to_del.append(v)
    if to_del:
        bmesh.ops.delete(bm, geom=to_del, context='VERTS')
    bm.to_mesh(obj.data)
    bm.free()
    print(f"[MPFB Mask Bake] {obj.name}: removed {len(to_del)} helper/masked verts, remaining={len(obj.data.vertices)}")

def add_facial_and_muscle_shapekeys(basemesh, armature, is_raj=False):
    if basemesh.data.shape_keys:
        basemesh.shape_key_clear()

    basis = basemesh.shape_key_add(name="Basis", from_mix=False)

    # Locate anatomical landmarks from Head / Armature
    head_bone = armature.data.bones.get("mixamorig:Head") or armature.data.bones.get("Head")
    head_pos = (armature.matrix_world @ head_bone.head_local) if head_bone else Vector((0, 0, 1.6))
    head_top_z = max((basemesh.matrix_world @ v.co).z for v in basemesh.data.vertices)
    eye_z   = head_top_z - 0.115
    mouth_z = head_top_z - 0.178
    brow_z  = head_top_z - 0.088
    jaw_z   = head_top_z - 0.215

    inv_mat = basemesh.matrix_world.inverted()

    def build_key(name, offset_fn):
        sk = basemesh.shape_key_add(name=name, from_mix=False)
        for i, v in enumerate(basemesh.data.vertices):
            w = basemesh.matrix_world @ v.co
            dw = offset_fn(w, v.normal)
            if dw.sqrMagnitude > 1e-10 if hasattr(dw, "sqrMagnitude") else dw.length_squared > 1e-10:
                sk.data[i].co = inv_mat @ (w + dw)

    # 1. Blink_L & Blink_R (smooth upper eyelid closure)
    def blink_offset(w, n, side_sign):
        if w.y < -0.05 and (side_sign * w.x) > 0.015 and (side_sign * w.x) < 0.055 and abs(w.z - (eye_z + 0.008)) < 0.016:
            falloff = 1.0 - min(1.0, abs(w.z - (eye_z + 0.008)) / 0.016)
            return Vector((0, -0.002 * falloff, -0.013 * falloff))
        return Vector((0, 0, 0))

    build_key("Blink_L", lambda w, n: blink_offset(w, n,  1.0))
    build_key("Blink_R", lambda w, n: blink_offset(w, n, -1.0))

    # 2. Smile (mouth corners up & back + cheek lift)
    def smile_offset(w, n):
        if w.y < -0.05 and abs(w.z - mouth_z) < 0.025 and 0.014 < abs(w.x) < 0.048:
            t = min(1.0, (abs(w.x) - 0.014) / 0.028)
            return Vector((math.copysign(0.004 * t, w.x), 0.005 * t, 0.008 * t))
        return Vector((0, 0, 0))
    build_key("Smile", smile_offset)

    # 3. Frown (mouth corners down)
    def frown_offset(w, n):
        if w.y < -0.05 and abs(w.z - mouth_z) < 0.025 and 0.014 < abs(w.x) < 0.048:
            t = min(1.0, (abs(w.x) - 0.014) / 0.028)
            return Vector((0, 0, -0.008 * t))
        return Vector((0, 0, 0))
    build_key("Frown", frown_offset)

    # 4. Anger (inner brow furrow down & inward)
    def anger_offset(w, n):
        if w.y < -0.05 and abs(w.z - brow_z) < 0.022 and abs(w.x) < 0.045:
            t = 1.0 - min(1.0, abs(w.x) / 0.045)
            return Vector((-math.copysign(0.003 * t, w.x), -0.003 * t, -0.007 * t))
        return Vector((0, 0, 0))
    build_key("Anger", anger_offset)

    # 5. Surprise (brows up + jaw drop)
    def surprise_offset(w, n):
        if w.y < -0.05 and abs(w.z - brow_z) < 0.024 and abs(w.x) < 0.055:
            return Vector((0, 0, 0.009))
        if w.y < -0.03 and w.z < mouth_z - 0.003 and w.z > jaw_z - 0.03:
            return Vector((0, 0.004, -0.014))
        return Vector((0, 0, 0))
    build_key("Surprise", surprise_offset)

    # 6. Concern (inner brows raised)
    def concern_offset(w, n):
        if w.y < -0.05 and abs(w.z - brow_z) < 0.022 and abs(w.x) < 0.035:
            t = 1.0 - min(1.0, abs(w.x) / 0.035)
            return Vector((0, 0, 0.007 * t))
        return Vector((0, 0, 0))
    build_key("Concern", concern_offset)

    # 7. Pain (brow squeeze + mouth grimace)
    def pain_offset(w, n):
        if w.y < -0.05 and abs(w.z - brow_z) < 0.020 and abs(w.x) < 0.040:
            return Vector((-math.copysign(0.003, w.x), 0, -0.005))
        if w.y < -0.05 and abs(w.z - mouth_z) < 0.020 and 0.012 < abs(w.x) < 0.046:
            return Vector((math.copysign(0.005, w.x), 0.002, -0.004))
        return Vector((0, 0, 0))
    build_key("Pain", pain_offset)

    # 8. JawOpen & Visemes (AA, EE, OO) for Tamil & English speech
    def jaw_offset(w, n, drop, forward, width_scale):
        if w.y < -0.02 and w.z < mouth_z - 0.002 and w.z > jaw_z - 0.04 and abs(w.x) < 0.068:
            t = min(1.0, (mouth_z - w.z) / 0.055)
            return Vector((w.x * width_scale * t, forward * t, -drop * t))
        return Vector((0, 0, 0))

    build_key("JawOpen",   lambda w, n: jaw_offset(w, n, 0.024,  0.006, 0.0))
    build_key("Viseme_AA", lambda w, n: jaw_offset(w, n, 0.020,  0.004, 0.04))
    build_key("Viseme_EE", lambda w, n: jaw_offset(w, n, 0.008,  0.003, 0.14))
    build_key("Viseme_OO", lambda w, n: jaw_offset(w, n, 0.014, -0.008, -0.18))

    # 9. Pose-Driven Muscle Flex (Biceps/Deltoids/Chest expansion for Phase 06E)
    def muscle_offset(w, n):
        chest_z = head_top_z - 0.45
        if chest_z - 0.20 < w.z < chest_z + 0.14 and abs(w.x) > 0.22:
            amp = 0.016 if is_raj else 0.007
            return n.normalized() * amp
        return Vector((0, 0, 0))
    build_key("Muscle_Flex", muscle_offset)

    print(f"[MPFB Facial] Added {len(basemesh.data.shape_keys.key_blocks)} shape keys to {basemesh.name}")

for blend_name, fbx_name, body_name, is_raj in CHARS:
    bp = os.path.join(BLEND_DIR, blend_name)
    fp = os.path.join(FBX_DIR, fbx_name)
    bpy.ops.wm.open_mainfile(filepath=bp)

    basemesh = bpy.data.objects.get(body_name)
    armature = next((o for o in bpy.data.objects if o.type == 'ARMATURE'), None)
    if not basemesh or not armature:
        print(f"[ERROR] Missing body/armature in {blend_name}")
        continue

    bake_masks_into_mesh(basemesh)
    add_facial_and_muscle_shapekeys(basemesh, armature, is_raj=is_raj)

    bpy.ops.wm.save_as_mainfile(filepath=bp)
    bpy.ops.export_scene.fbx(
        filepath=fp,
        use_selection=False,
        global_scale=1.0,
        apply_unit_scale=True,
        apply_scale_options='FBX_SCALE_ALL',
        use_mesh_modifiers=False,
        axis_forward='-Z',
        axis_up='Y',
        add_leaf_bones=False,
        armature_nodetype='NULL',
        bake_anim=False
    )
    print(f"[MPFB Facial] Exported {fbx_name} with shape keys intact!")
