# add_mpfb_facial_rig_and_blendshapes.py — POWER UNKNOWN V0.6.1 (Phase 06.1A/06.1B)
# CSVS IT Tech — Preserves MPFB macro proportions by baking mixed shape keys into Basis,
# performs topology-aware mask baking (never deleting arms/hands/face), adds 15 anatomical
# facial & muscle blendshapes, and exports FBXs preserving 100% of shape keys for Unity 6.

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

LOWER_BODY_BONE_KEYWORDS = ("thigh", "calf", "foot", "toe", "pelvis", "hip", "upleg", "leg")
UPPER_BODY_SAFE_KEYWORDS = ("arm", "hand", "finger", "clavicle", "shoulder", "head", "neck", "spine", "chest")


def bake_macro_shapekeys_into_basis(obj):
    """Bakes the active MPFB macro shape-key mix into mesh vertices before clearing macro keys."""
    if not obj.data.shape_keys or len(obj.data.shape_keys.key_blocks) == 0:
        return
    mix_sk = obj.shape_key_add(name="__BakedMacro", from_mix=True)
    baked_coords = [v.co.copy() for v in mix_sk.data]
    obj.shape_key_clear()
    for i, co in enumerate(baked_coords):
        obj.data.vertices[i].co = co
    obj.data.update()


def bake_masks_into_mesh(obj):
    """Deletes HelperGeometry and MASK-hidden vertices cleanly via bmesh without touching face or arms."""
    bake_macro_shapekeys_into_basis(obj)

    helper_vg = obj.vertex_groups.get("HelperGeometry")
    helper_idx = helper_vg.index if helper_vg else -1
    mask_vg_indices = {g.index for g in obj.vertex_groups if g.name.startswith("Delete.")}
    joint_vg_indices = {g.index for g in obj.vertex_groups if g.name.startswith("joint-")}

    lower_leg_vg_indices = set()
    upper_safe_vg_indices = set()
    for g in obj.vertex_groups:
        gl = g.name.lower()
        if any(k in gl for k in LOWER_BODY_BONE_KEYWORDS):
            lower_leg_vg_indices.add(g.index)
        if any(k in gl for k in UPPER_BODY_SAFE_KEYWORDS):
            upper_safe_vg_indices.add(g.index)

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
            is_helper = (helper_idx >= 0 and helper_idx in dv and dv[helper_idx] > 0.5) or any(idx in dv and dv[idx] > 0.05 for idx in joint_vg_indices)
            is_masked = any(idx in dv and dv[idx] > 0.5 for idx in mask_vg_indices)
            has_arm_or_upper = any(idx in dv and dv[idx] > 0.15 for idx in upper_safe_vg_indices)
            # Raj wears a sleeveless vest: never delete his exposed arms, shoulders, hands, neck, or head!
            if obj.name == "StrengthHeroRaj_Body" and is_masked and has_arm_or_upper:
                # Only allow masking on torso/chest/spine if it's strictly inside torso (abs(x) < 0.19) and below neck (z < 1.56)
                if not (abs(w_co.x) < 0.19 and w_co.z < 1.56):
                    is_masked = False
            # For Raj's rear-belt/pelvis gap only: topology-aware check using leg/pelvis weights, never arms/hands
            is_raj_pelvis_under_belt = False
            if obj.name == "StrengthHeroRaj_Body" and w_co.z < 1.12 and abs(w_co.x) < 0.22:
                has_leg = any(idx in dv and dv[idx] > 0.25 for idx in lower_leg_vg_indices)
                if has_leg and not has_arm_or_upper:
                    is_raj_pelvis_under_belt = True
            if is_helper or is_masked or is_raj_pelvis_under_belt:
                to_del.append(v)

    if to_del:
        bmesh.ops.delete(bm, geom=to_del, context='VERTS')
    bm.normal_update()
    bm.to_mesh(obj.data)
    bm.free()
    obj.data.update()
    zs = [(obj.matrix_world @ v.co).z for v in obj.data.vertices]
    print(f"[MPFB Recovery] {obj.name}: removed {len(to_del)} helper/masked verts, remaining={len(obj.data.vertices)}, z=[{min(zs):.3f},{max(zs):.3f}]")


def add_facial_and_muscle_shapekeys(basemesh, armature, is_raj=False):
    if basemesh.data.shape_keys:
        basemesh.shape_key_clear()

    basemesh.shape_key_add(name="Basis", from_mix=False)

    head_top_z = max((basemesh.matrix_world @ v.co).z for v in basemesh.data.vertices)
    # Proportional facial landmarks scaled to actual character head height
    scale_h = head_top_z / 1.84
    eye_z   = head_top_z - 0.115 * scale_h
    mouth_z = head_top_z - 0.178 * scale_h
    brow_z  = head_top_z - 0.088 * scale_h
    jaw_z   = head_top_z - 0.215 * scale_h

    inv_mat = basemesh.matrix_world.inverted()

    def build_key(name, offset_fn):
        sk = basemesh.shape_key_add(name=name, from_mix=False)
        for i, v in enumerate(basemesh.data.vertices):
            w = basemesh.matrix_world @ v.co
            dw = offset_fn(w, v.normal)
            if dw.length_squared > 1e-10:
                sk.data[i].co = inv_mat @ (w + dw)

    def blink_offset(w, n, side_sign):
        if w.y < -0.05 and (side_sign * w.x) > 0.014 and (side_sign * w.x) < 0.058 and abs(w.z - (eye_z + 0.008)) < 0.018:
            falloff = 1.0 - min(1.0, abs(w.z - (eye_z + 0.008)) / 0.018)
            return Vector((0, -0.002 * falloff, -0.014 * falloff))
        return Vector((0, 0, 0))

    build_key("Blink_L", lambda w, n: blink_offset(w, n,  1.0))
    build_key("Blink_R", lambda w, n: blink_offset(w, n, -1.0))

    def smile_offset(w, n):
        if w.y < -0.05 and abs(w.z - mouth_z) < 0.026 and 0.014 < abs(w.x) < 0.050:
            t = min(1.0, (abs(w.x) - 0.014) / 0.030)
            return Vector((math.copysign(0.004 * t, w.x), 0.005 * t, 0.008 * t))
        return Vector((0, 0, 0))
    build_key("Smile", smile_offset)

    def frown_offset(w, n):
        if w.y < -0.05 and abs(w.z - mouth_z) < 0.026 and 0.014 < abs(w.x) < 0.050:
            t = min(1.0, (abs(w.x) - 0.014) / 0.030)
            return Vector((0, 0, -0.008 * t))
        return Vector((0, 0, 0))
    build_key("Frown", frown_offset)

    def anger_offset(w, n):
        if w.y < -0.05 and abs(w.z - brow_z) < 0.024 and abs(w.x) < 0.048:
            t = 1.0 - min(1.0, abs(w.x) / 0.048)
            return Vector((-math.copysign(0.003 * t, w.x), -0.003 * t, -0.007 * t))
        return Vector((0, 0, 0))
    build_key("Anger", anger_offset)

    def surprise_offset(w, n):
        if w.y < -0.05 and abs(w.z - brow_z) < 0.024 and abs(w.x) < 0.055:
            return Vector((0, 0, 0.009))
        if w.y < -0.03 and w.z < mouth_z - 0.003 and w.z > jaw_z - 0.03:
            return Vector((0, 0.004, -0.014))
        return Vector((0, 0, 0))
    build_key("Surprise", surprise_offset)

    def concern_offset(w, n):
        if w.y < -0.05 and abs(w.z - brow_z) < 0.022 and abs(w.x) < 0.036:
            t = 1.0 - min(1.0, abs(w.x) / 0.036)
            return Vector((0, 0, 0.007 * t))
        return Vector((0, 0, 0))
    build_key("Concern", concern_offset)

    def pain_offset(w, n):
        if w.y < -0.05 and abs(w.z - brow_z) < 0.020 and abs(w.x) < 0.042:
            return Vector((-math.copysign(0.003, w.x), 0, -0.005))
        if w.y < -0.05 and abs(w.z - mouth_z) < 0.022 and 0.012 < abs(w.x) < 0.048:
            return Vector((math.copysign(0.005, w.x), 0.002, -0.004))
        return Vector((0, 0, 0))
    build_key("Pain", pain_offset)

    def jaw_offset(w, n, drop, forward, width_scale):
        if w.y < -0.02 and w.z < mouth_z - 0.002 and w.z > jaw_z - 0.045 and abs(w.x) < 0.070:
            t = min(1.0, (mouth_z - w.z) / 0.055)
            return Vector((w.x * width_scale * t, forward * t, -drop * t))
        return Vector((0, 0, 0))

    build_key("JawOpen",   lambda w, n: jaw_offset(w, n, 0.024,  0.006, 0.0))
    build_key("Viseme_AA", lambda w, n: jaw_offset(w, n, 0.020,  0.004, 0.04))
    build_key("Viseme_EE", lambda w, n: jaw_offset(w, n, 0.008,  0.003, 0.14))
    build_key("Viseme_OO", lambda w, n: jaw_offset(w, n, 0.014, -0.008, -0.18))

    # Region-specific muscle tension blendshapes (Phase 06.1B B4)
    chest_z = head_top_z - 0.45 * scale_h
    def muscle_arms_offset(w, n):
        if chest_z - 0.25 * scale_h < w.z < chest_z + 0.15 * scale_h and abs(w.x) > 0.22 * scale_h:
            amp = 0.016 if is_raj else 0.007
            return n.normalized() * amp
        return Vector((0, 0, 0))

    def muscle_chest_offset(w, n):
        if chest_z - 0.15 * scale_h < w.z < chest_z + 0.12 * scale_h and abs(w.x) <= 0.22 * scale_h and w.y < -0.02:
            amp = 0.014 if is_raj else 0.006
            return n.normalized() * amp
        return Vector((0, 0, 0))

    build_key("Muscle_Flex", muscle_arms_offset)
    build_key("Muscle_Chest", muscle_chest_offset)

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

    # Merge rogue Orbicularis / Eyelid bone weights into Head so idle animations never poke eyelid quads forward
    head_vg = basemesh.vertex_groups.get("mixamorig:Head") or basemesh.vertex_groups.get("Head")
    if head_vg is not None:
        orb_groups = [g for g in basemesh.vertex_groups if "orbicularis" in g.name.lower() or "eyelid" in g.name.lower()]
        for g in orb_groups:
            for v in basemesh.data.vertices:
                for vg in v.groups:
                    if vg.group == g.index and vg.weight > 0.0:
                        head_vg.add([v.index], vg.weight, 'ADD')
            basemesh.vertex_groups.remove(g)

    add_facial_and_muscle_shapekeys(basemesh, armature, is_raj=is_raj)

    # Nudge low-poly eyes forward slightly (-Y in Blender) so inner eyelid quads never poke through the cornea
    for o in bpy.data.objects:
        if o.type == 'MESH' and o.name.endswith('.low-poly'):
            for v in o.data.vertices:
                v.co.y -= 0.0030
            o.data.update()

    # Note: Do NOT overwrite the original editable .blend source files; export directly to FBX!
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
    print(f"[MPFB Facial] Exported {fbx_name} with shape keys and macro proportions intact!")
