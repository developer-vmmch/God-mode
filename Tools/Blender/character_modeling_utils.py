# character_modeling_utils.py — POWER UNKNOWN V0.4.0 (Phase 03)
# CSVS IT Tech — Continuous Manifold Humanoid Mesh Sculpting & Rigging

import bpy
import bmesh
import math
from mathutils import Vector

def create_smooth_material(name, color, metallic=0.0, roughness=0.5, emission=None, emission_strength=1.5):
    mat = bpy.data.materials.new(name=name)
    mat.use_nodes = True
    nodes = mat.node_tree.nodes
    bsdf = nodes.get("Principled BSDF")
    if bsdf:
        bsdf.inputs['Base Color'].default_value = color
        bsdf.inputs['Metallic'].default_value = metallic
        bsdf.inputs['Roughness'].default_value = roughness
        if emission:
            if 'Emission Color' in bsdf.inputs:
                bsdf.inputs['Emission Color'].default_value = emission
                bsdf.inputs['Emission Strength'].default_value = emission_strength
            elif 'Emission' in bsdf.inputs:
                bsdf.inputs['Emission'].default_value = emission
    return mat

def create_continuous_body_limb(name, rings, mat, subdiv_levels=1, closed_caps=True):
    """
    Constructs a continuous manifold tubular/organic mesh from a list of cross-section rings.
    Each ring is (z, center_x, center_y, radius_x, radius_y).
    This guarantees zero floating gaps and clean edge loops for skeletal bending!
    """
    bm = bmesh.new()
    segs = 20
    ring_verts = []

    for z, cx, cy, rx, ry in rings:
        verts = []
        for i in range(segs):
            angle = (2.0 * math.pi * i) / segs
            x = cx + math.cos(angle) * rx
            y = cy + math.sin(angle) * ry
            verts.append(bm.verts.new((x, y, z)))
        ring_verts.append(verts)

    # Bridge loops
    for r in range(len(ring_verts) - 1):
        r1 = ring_verts[r]
        r2 = ring_verts[r + 1]
        for i in range(segs):
            i_next = (i + 1) % segs
            bm.faces.new((r1[i], r1[i_next], r2[i_next], r2[i]))

    if closed_caps:
        bm.faces.new(list(reversed(ring_verts[0])))
        bm.faces.new(ring_verts[-1])

    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    mesh = bpy.data.meshes.new(name)
    bm.to_mesh(mesh)
    bm.free()

    obj = bpy.data.objects.new(name, mesh)
    bpy.context.collection.objects.link(obj)
    bpy.context.view_layer.objects.active = obj

    if subdiv_levels > 0:
        mod = obj.modifiers.new(name="Subsurf", type='SUBSURF')
        mod.levels = subdiv_levels
        mod.render_levels = subdiv_levels
        bpy.ops.object.modifier_apply(modifier="Subsurf")

    for poly in obj.data.polygons:
        poly.use_smooth = True

    obj.data.materials.append(mat)
    return obj

def create_arm_from_points(name, points, mat, subdiv_levels=1):
    """
    Creates a continuous arm mesh from shoulder to hand along a 3D path.
    Each point is (x, y, z, rx, ry).
    """
    bm = bmesh.new()
    segs = 16
    ring_verts = []

    for idx, (px, py, pz, rx, ry) in enumerate(points):
        # Compute tangent
        if idx < len(points) - 1:
            nx, ny, nz = points[idx+1][0] - px, points[idx+1][1] - py, points[idx+1][2] - pz
        else:
            nx, ny, nz = px - points[idx-1][0], py - points[idx-1][1], pz - points[idx-1][2]
        tangent = Vector((nx, ny, nz)).normalized()
        up = Vector((0, 1, 0))
        if abs(tangent.dot(up)) > 0.9:
            up = Vector((0, 0, 1))
        right = tangent.cross(up).normalized()
        fwd = right.cross(tangent).normalized()

        verts = []
        for i in range(segs):
            angle = (2.0 * math.pi * i) / segs
            offset = right * (math.cos(angle) * rx) + fwd * (math.sin(angle) * ry)
            verts.append(bm.verts.new((px + offset.x, py + offset.y, pz + offset.z)))
        ring_verts.append(verts)

    for r in range(len(ring_verts) - 1):
        r1 = ring_verts[r]
        r2 = ring_verts[r + 1]
        for i in range(segs):
            i_next = (i + 1) % segs
            bm.faces.new((r1[i], r1[i_next], r2[i_next], r2[i]))

    bm.faces.new(list(reversed(ring_verts[0])))
    bm.faces.new(ring_verts[-1])

    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    mesh = bpy.data.meshes.new(name)
    bm.to_mesh(mesh)
    bm.free()

    obj = bpy.data.objects.new(name, mesh)
    bpy.context.collection.objects.link(obj)
    bpy.context.view_layer.objects.active = obj

    if subdiv_levels > 0:
        mod = obj.modifiers.new(name="Subsurf", type='SUBSURF')
        mod.levels = subdiv_levels
        mod.render_levels = subdiv_levels
        bpy.ops.object.modifier_apply(modifier="Subsurf")

    for poly in obj.data.polygons:
        poly.use_smooth = True

    obj.data.materials.append(mat)
    return obj

def create_sculpted_head(name, head_center, scale_vec, mat_skin, mat_hair, mat_eye, has_beard=False, long_hair=False, hair_color=None):
    parts = []
    # Main cranium & jaw (Note: Face points toward -Y in Blender so it faces +Z in Unity FBX!)
    bpy.ops.mesh.primitive_uv_sphere_add(segments=32, ring_count=24, radius=0.115, location=head_center)
    cranium = bpy.context.active_object
    cranium.name = f"{name}_Cranium"
    cranium.scale = (0.86 * scale_vec[0], 1.0 * scale_vec[1], 1.15 * scale_vec[2])
    bpy.ops.object.transform_apply(scale=True)
    for p in cranium.data.polygons: p.use_smooth = True
    cranium.data.materials.append(mat_skin)
    parts.append(cranium)

    # Jaw / Chin (Forward is -Y)
    bpy.ops.mesh.primitive_uv_sphere_add(segments=24, ring_count=16, radius=0.08, location=(head_center[0], head_center[1]-0.032, head_center[2]-0.075))
    jaw = bpy.context.active_object
    jaw.name = f"{name}_Jaw"
    jaw.scale = (0.82 * scale_vec[0], 0.90 * scale_vec[1], 0.92 * scale_vec[2])
    bpy.ops.object.transform_apply(scale=True)
    for p in jaw.data.polygons: p.use_smooth = True
    jaw.data.materials.append(mat_skin)
    parts.append(jaw)

    # Nose (-Y)
    bpy.ops.mesh.primitive_cube_add(size=0.025, location=(head_center[0], head_center[1]-0.105, head_center[2]-0.01))
    nose = bpy.context.active_object
    nose.name = f"{name}_Nose"
    nose.scale = (0.65, 1.1, 1.5)
    bpy.ops.object.transform_apply(scale=True)
    mod = nose.modifiers.new("Sub", 'SUBSURF')
    mod.levels = 2
    bpy.ops.object.modifier_apply(modifier="Sub")
    for p in nose.data.polygons: p.use_smooth = True
    nose.data.materials.append(mat_skin)
    parts.append(nose)

    # Eyes & Brows (-Y)
    for sign in [1, -1]:
        bpy.ops.mesh.primitive_uv_sphere_add(segments=16, ring_count=12, radius=0.015, location=(head_center[0] + sign*0.035, head_center[1]-0.09, head_center[2]+0.015))
        eye = bpy.context.active_object
        eye.name = f"{name}_Eye_{sign}"
        for p in eye.data.polygons: p.use_smooth = True
        eye.data.materials.append(mat_eye)
        parts.append(eye)

        bpy.ops.mesh.primitive_cube_add(size=0.012, location=(head_center[0] + sign*0.036, head_center[1]-0.098, head_center[2]+0.034))
        brow = bpy.context.active_object
        brow.name = f"{name}_Brow_{sign}"
        brow.scale = (2.8, 0.8, 0.6)
        bpy.ops.object.transform_apply(scale=True)
        brow.data.materials.append(mat_hair)
        parts.append(brow)

    # Hair (Crown shifted slightly back +Y)
    bpy.ops.mesh.primitive_uv_sphere_add(segments=24, ring_count=18, radius=0.122, location=(head_center[0], head_center[1]+0.012, head_center[2]+0.04))
    hair_top = bpy.context.active_object
    hair_top.name = f"{name}_HairTop"
    hair_top.scale = (0.90 * scale_vec[0], 1.05 * scale_vec[1], 0.90 * scale_vec[2])
    bpy.ops.object.transform_apply(scale=True)
    for p in hair_top.data.polygons: p.use_smooth = True
    hair_top.data.materials.append(mat_hair)
    parts.append(hair_top)

    if long_hair:
        # Flowing back hair (+Y is back)
        hair_rings = [
            (head_center[2] + 0.03, 0, head_center[1]+0.04, 0.11, 0.08),
            (head_center[2] - 0.08, 0, head_center[1]+0.09, 0.14, 0.07),
            (head_center[2] - 0.22, 0, head_center[1]+0.11, 0.16, 0.06),
            (head_center[2] - 0.36, 0, head_center[1]+0.12, 0.12, 0.04),
            (head_center[2] - 0.45, 0, head_center[1]+0.13, 0.06, 0.02),
        ]
        parts.append(create_continuous_body_limb(f"{name}_LongHair", hair_rings, mat_hair, subdiv_levels=1))

    if has_beard:
        bpy.ops.mesh.primitive_uv_sphere_add(segments=20, ring_count=14, radius=0.082, location=(head_center[0], head_center[1]-0.035, head_center[2]-0.075))
        beard = bpy.context.active_object
        beard.name = f"{name}_Beard"
        beard.scale = (0.85 * scale_vec[0], 0.92 * scale_vec[1], 0.90 * scale_vec[2])
        bpy.ops.object.transform_apply(scale=True)
        for p in beard.data.polygons: p.use_smooth = True
        beard.data.materials.append(mat_hair)
        parts.append(beard)

        bpy.ops.mesh.primitive_cube_add(size=0.015, location=(head_center[0], head_center[1]-0.098, head_center[2]-0.04))
        stache = bpy.context.active_object
        stache.name = f"{name}_Mustache"
        stache.scale = (3.5, 0.8, 0.7)
        bpy.ops.object.transform_apply(scale=True)
        stache.data.materials.append(mat_hair)
        parts.append(stache)

    return parts

def create_humanoid_armature(name="Armature", height_scale=1.0):
    bpy.ops.object.armature_add(location=(0, 0, 0))
    armature = bpy.context.active_object
    armature.name = name
    
    bpy.ops.object.mode_set(mode='EDIT')
    edit_bones = armature.data.edit_bones
    for b in edit_bones:
        edit_bones.remove(b)
        
    s = height_scale
    def add_b(bname, head, tail, parent=None):
        b = edit_bones.new(bname)
        b.head = (head[0]*s, head[1]*s, head[2]*s)
        b.tail = (tail[0]*s, tail[1]*s, tail[2]*s)
        if parent:
            b.parent = edit_bones[parent]
            b.use_connect = False
        return b

    # Central Chain
    add_b("Hips", (0, 0, 0.96), (0, 0, 1.12))
    add_b("Spine", (0, 0, 1.12), (0, 0, 1.28), "Hips")
    add_b("Chest", (0, 0, 1.28), (0, 0, 1.50), "Spine")
    add_b("Neck", (0, 0, 1.50), (0, 0, 1.60), "Chest")
    add_b("Head", (0, 0, 1.60), (0, 0, 1.82), "Neck")

    # Left Arm
    add_b("LeftShoulder", (0.04, 0, 1.46), (0.16, 0, 1.46), "Chest")
    add_b("LeftUpperArm", (0.16, 0, 1.46), (0.28, 0, 1.22), "LeftShoulder")
    add_b("LeftLowerArm", (0.28, 0, 1.22), (0.34, 0, 0.96), "LeftUpperArm")
    add_b("LeftHand", (0.34, 0, 0.96), (0.36, 0, 0.84), "LeftLowerArm")

    # Right Arm
    add_b("RightShoulder", (-0.04, 0, 1.46), (-0.16, 0, 1.46), "Chest")
    add_b("RightUpperArm", (-0.16, 0, 1.46), (-0.28, 0, 1.22), "RightShoulder")
    add_b("RightLowerArm", (-0.28, 0, 1.22), (-0.34, 0, 0.96), "RightUpperArm")
    add_b("RightHand", (-0.34, 0, 0.96), (-0.36, 0, 0.84), "RightLowerArm")

    # Left Leg
    add_b("LeftUpperLeg", (0.10, 0, 0.94), (0.10, 0, 0.52), "Hips")
    add_b("LeftLowerLeg", (0.10, 0, 0.52), (0.10, 0, 0.12), "LeftUpperLeg")
    add_b("LeftFoot", (0.10, 0, 0.12), (0.10, 0.12, 0.02), "LeftLowerLeg")

    # Right Leg
    add_b("RightUpperLeg", (-0.10, 0, 0.94), (-0.10, 0, 0.52), "Hips")
    add_b("RightLowerLeg", (-0.10, 0, 0.52), (-0.10, 0, 0.12), "RightUpperLeg")
    add_b("RightFoot", (-0.10, 0, 0.12), (-0.10, 0.12, 0.02), "RightLowerLeg")

    bpy.ops.object.mode_set(mode='OBJECT')
    return armature
