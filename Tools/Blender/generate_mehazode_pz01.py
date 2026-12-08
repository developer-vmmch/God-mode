# generate_mehazode_pz01.py — POWER UNKNOWN V0.5E
# CSVS IT Tech — Procedural Blender 4.5 Mehazode PZ-01 Heavy Mech
# Articulated pelvis, VMM-112-derived torso & chest core, visor head, shoulders,
# upper/lower arms, hands, thighs, shins, feet, and twin thruster backpack.

import bpy
import os

BLEND_OUT = r"D:\Development\CSVS-GodMode\BlenderAssets\Mehazode_PZ01.blend"
FBX_OUT   = r"D:\Development\CSVS-GodMode\UnityProject\Assets\Art\Models\Characters\Mehazode_PZ01.fbx"
os.makedirs(os.path.dirname(FBX_OUT), exist_ok=True)

bpy.ops.wm.read_factory_settings(use_empty=True)


def make_mat(name, rgba, metallic=0.8, roughness=0.32, emission=None):
    m = bpy.data.materials.new(name=name)
    m.use_nodes = True
    bsdf = m.node_tree.nodes.get("Principled BSDF")
    if bsdf:
        bsdf.inputs["Base Color"].default_value = rgba
        bsdf.inputs["Metallic"].default_value = metallic
        bsdf.inputs["Roughness"].default_value = roughness
        if emission and "Emission Color" in bsdf.inputs:
            bsdf.inputs["Emission Color"].default_value = emission
            bsdf.inputs["Emission Strength"].default_value = 4.0
    return m


mat_blue   = make_mat("M_Mehazode_Blue",   (0.08, 0.24, 0.58, 1.0), metallic=0.85, roughness=0.28)
mat_silver = make_mat("M_Mehazode_Silver", (0.76, 0.80, 0.86, 1.0), metallic=0.90, roughness=0.30)
mat_dark   = make_mat("M_Mehazode_Frame",  (0.10, 0.11, 0.13, 1.0), metallic=0.70, roughness=0.50)
mat_cyan   = make_mat("M_Mehazode_Core",   (0.10, 0.88, 1.00, 1.0), metallic=0.20, roughness=0.12, emission=(0.10, 0.88, 1.0, 1.0))

root = bpy.data.objects.new("Mehazode_Root", None)
bpy.context.collection.objects.link(root)


from mathutils import Vector

def add_part(name, loc, scale, mat, parent=root, bevel=0.05):
    bpy.ops.mesh.primitive_cube_add(size=1.0, location=(0, 0, 0))
    obj = bpy.context.active_object
    obj.name = name
    obj.scale = scale
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    obj.data.materials.append(mat)
    b = obj.modifiers.new("Bevel", 'BEVEL')
    b.width = bevel
    b.segments = 2
    for p in obj.data.polygons:
        p.use_smooth = True
    obj.parent = parent
    bpy.context.view_layer.update()
    obj.matrix_world.translation = Vector(loc)
    bpy.context.view_layer.update()
    return obj


# Pelvis & Torso (~6.2m hero mech height)
pelvis = add_part("Mehazode_Pelvis", (0.0, 0.0, 2.85), (1.65, 1.15, 0.72), mat_dark, bevel=0.06)
torso  = add_part("Mehazode_Torso",  (0.0, 0.0, 4.10), (2.25, 1.45, 1.65), mat_blue, bevel=0.08)
add_part("Mehazode_ChestHood",   (0.0, -0.68, 4.20), (1.85, 0.35, 1.10), mat_silver, parent=torso, bevel=0.05)
add_part("Mehazode_Core",        (0.0, -0.82, 4.25), (0.62, 0.16, 0.62), mat_cyan,   parent=torso, bevel=0.02)
add_part("Mehazode_BackThrusters",(0.0, 0.92, 4.25), (1.55, 0.55, 1.35), mat_dark,   parent=torso, bevel=0.05)

# Head & Visor
head = add_part("Mehazode_Head",  (0.0, 0.0, 5.42), (0.88, 0.88, 0.86), mat_blue, parent=torso, bevel=0.06)
add_part("Mehazode_Visor",        (0.0, -0.42, 5.46), (0.68, 0.12, 0.24), mat_cyan, parent=head, bevel=0.02)

# Articulated Arms (L/R)
for side, sx in [("L", -1.52), ("R", 1.52)]:
    sh = add_part(f"Mehazode_Shoulder_{side}", (sx, 0.0, 4.65), (0.95, 0.95, 0.92), mat_blue,   parent=torso, bevel=0.06)
    ua = add_part(f"Mehazode_UpperArm_{side}", (sx * 1.06, 0.0, 3.72), (0.58, 0.58, 1.05), mat_silver, parent=sh, bevel=0.04)
    fa = add_part(f"Mehazode_Forearm_{side}",  (sx * 1.08, -0.08, 2.65), (0.66, 0.68, 1.08), mat_blue, parent=ua, bevel=0.05)
    add_part(f"Mehazode_Hand_{side}",          (sx * 1.08, -0.10, 1.92), (0.48, 0.45, 0.48), mat_dark, parent=fa, bevel=0.03)

# Articulated Legs (L/R)
for side, sx in [("L", -0.62), ("R", 0.62)]:
    th = add_part(f"Mehazode_Thigh_{side}", (sx, 0.0, 2.05), (0.76, 0.82, 1.25), mat_silver, parent=pelvis, bevel=0.05)
    sn = add_part(f"Mehazode_Shin_{side}",  (sx, 0.0, 0.92), (0.82, 0.92, 1.22), mat_blue,   parent=th, bevel=0.05)
    add_part(f"Mehazode_Foot_{side}",       (sx, -0.18, 0.20), (0.86, 1.38, 0.40), mat_dark, parent=sn, bevel=0.04)

bpy.ops.wm.save_as_mainfile(filepath=BLEND_OUT)
bpy.ops.export_scene.fbx(
    filepath=FBX_OUT,
    use_selection=False,
    global_scale=1.0,
    apply_unit_scale=True,
    apply_scale_options='FBX_SCALE_ALL',
    use_mesh_modifiers=True,
    axis_forward='-Z',
    axis_up='Y',
    bake_anim=False
)
print(f"[05E] Exported Mehazode_PZ01.fbx -> {FBX_OUT}")
