# generate_vmm112_cruiser.py — POWER UNKNOWN V0.5D
# CSVS IT Tech — Procedural Blender 4.5 VMM-112 Futuristic Police Cruiser
# Includes contoured fuselage, hinged doors, interior dashboard/seat/steering wheel,
# 4 independent wheel/tire assemblies, headlights, taillights, police lightbar, and cyan core grille.

import bpy
import os
import math

BLEND_OUT = r"D:\Development\CSVS-GodMode\BlenderAssets\VMM112_Cruiser.blend"
FBX_OUT   = r"D:\Development\CSVS-GodMode\UnityProject\Assets\Art\Models\Vehicles\VMM112_Cruiser.fbx"
os.makedirs(os.path.dirname(FBX_OUT), exist_ok=True)

bpy.ops.wm.read_factory_settings(use_empty=True)


def make_mat(name, rgba, metallic=0.5, roughness=0.35, emission=None):
    m = bpy.data.materials.new(name=name)
    m.use_nodes = True
    bsdf = m.node_tree.nodes.get("Principled BSDF")
    if bsdf:
        bsdf.inputs["Base Color"].default_value = rgba
        bsdf.inputs["Metallic"].default_value = metallic
        bsdf.inputs["Roughness"].default_value = roughness
        if emission and "Emission Color" in bsdf.inputs:
            bsdf.inputs["Emission Color"].default_value = emission
            bsdf.inputs["Emission Strength"].default_value = 3.5
    return m


mat_body   = make_mat("M_VMM112_Body",   (0.08, 0.16, 0.34, 1.0), metallic=0.78, roughness=0.28)
mat_silver = make_mat("M_VMM112_Silver", (0.72, 0.76, 0.82, 1.0), metallic=0.88, roughness=0.30)
mat_dark   = make_mat("M_VMM112_Dark",   (0.06, 0.06, 0.07, 1.0), metallic=0.20, roughness=0.65)
mat_tire   = make_mat("M_VMM112_Tire",   (0.04, 0.04, 0.04, 1.0), metallic=0.05, roughness=0.82)
mat_glass  = make_mat("M_VMM112_Glass",  (0.10, 0.22, 0.32, 1.0), metallic=0.10, roughness=0.08)
mat_cyan   = make_mat("M_VMM112_Cyan",   (0.08, 0.85, 1.00, 1.0), metallic=0.2, roughness=0.15, emission=(0.08, 0.85, 1.0, 1.0))
mat_head   = make_mat("M_VMM112_Head",   (1.00, 0.96, 0.85, 1.0), metallic=0.0, roughness=0.1, emission=(1.0, 0.96, 0.85, 1.0))
mat_tail   = make_mat("M_VMM112_Tail",   (0.95, 0.12, 0.10, 1.0), metallic=0.0, roughness=0.15, emission=(0.95, 0.12, 0.10, 1.0))
mat_red    = make_mat("M_VMM112_RedBar", (0.95, 0.08, 0.08, 1.0), metallic=0.1, roughness=0.15, emission=(0.95, 0.08, 0.08, 1.0))
mat_blue   = make_mat("M_VMM112_BlueBar",(0.10, 0.45, 1.00, 1.0), metallic=0.1, roughness=0.15, emission=(0.10, 0.45, 1.0, 1.0))

root = bpy.data.objects.new("VMM112_Root", None)
bpy.context.collection.objects.link(root)


def add_bevel_box(name, loc, scale, mat, bevel=0.04, subdiv=1, parent=root):
    bpy.ops.mesh.primitive_cube_add(size=1.0, location=loc)
    obj = bpy.context.active_object
    obj.name = name
    obj.scale = scale
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    obj.data.materials.append(mat)
    b = obj.modifiers.new("Bevel", 'BEVEL')
    b.width = bevel
    b.segments = 2
    if subdiv > 0:
        s = obj.modifiers.new("Subdiv", 'SUBSURF')
        s.levels = subdiv
    for p in obj.data.polygons:
        p.use_smooth = True
    obj.parent = parent
    return obj


# 1. Main Lower & Upper Aerodynamic Fuselage
add_bevel_box("VMM112_Chassis_Lower", (0.0, 0.0, 0.56), (1.92, 4.35, 0.52), mat_body, bevel=0.08, subdiv=1)
add_bevel_box("VMM112_Cabin_Roof",    (0.0, 0.18, 1.06), (1.58, 2.05, 0.50), mat_body, bevel=0.10, subdiv=1)
add_bevel_box("VMM112_Front_Splitter",(0.0, -2.14, 0.28), (1.94, 0.28, 0.14), mat_dark, bevel=0.02, subdiv=0)
add_bevel_box("VMM112_Rear_Diffuser", (0.0,  2.14, 0.30), (1.88, 0.26, 0.18), mat_dark, bevel=0.02, subdiv=0)
add_bevel_box("VMM112_CoreGrille",    (0.0, -2.18, 0.48), (0.95, 0.08, 0.16), mat_cyan, bevel=0.01, subdiv=0)

# 2. Tinted Windows (Windshield, Rear Glass)
add_bevel_box("VMM112_Windshield", (0.0, -0.78, 1.02), (1.46, 0.42, 0.38), mat_glass, bevel=0.02, subdiv=0)
add_bevel_box("VMM112_RearGlass",  (0.0,  1.12, 1.02), (1.44, 0.38, 0.36), mat_glass, bevel=0.02, subdiv=0)

# 3. Hinged Doors (Pivoted cleanly on L/R sides)
for side, sx in [("L", -0.94), ("R", 0.94)]:
    door = add_bevel_box(f"VMM112_Door_{side}", (sx, -0.05, 0.68), (0.10, 1.35, 0.56), mat_silver, bevel=0.02, subdiv=1)

# 4. Interior Cabin (Dashboard, Seat, Steering Wheel)
add_bevel_box("VMM112_Dashboard",  (0.0, -0.58, 0.72), (1.36, 0.32, 0.24), mat_dark, bevel=0.02, subdiv=0)
add_bevel_box("VMM112_DriverSeat", (-0.38, 0.12, 0.58), (0.50, 0.52, 0.58), mat_dark, bevel=0.04, subdiv=1)
bpy.ops.mesh.primitive_torus_add(major_radius=0.16, minor_radius=0.025, location=(-0.38, -0.36, 0.80), rotation=(math.radians(65), 0, 0))
sw = bpy.context.active_object
sw.name = "VMM112_SteeringWheel"
sw.data.materials.append(mat_silver)
sw.parent = root

# 5. Headlights, Taillights & Police Lightbar
for sx in (-0.68, 0.68):
    add_bevel_box(f"VMM112_Headlight_{sx:.1f}", (sx, -2.18, 0.56), (0.34, 0.06, 0.10), mat_head, bevel=0.01, subdiv=0)
    add_bevel_box(f"VMM112_Taillight_{sx:.1f}", (sx,  2.18, 0.62), (0.42, 0.06, 0.10), mat_tail, bevel=0.01, subdiv=0)

add_bevel_box("VMM112_Lightbar_Base", (0.0, 0.15, 1.34), (1.16, 0.22, 0.07), mat_dark, bevel=0.01, subdiv=0)
add_bevel_box("VMM112_Lightbar_Red",  (-0.34, 0.15, 1.36), (0.42, 0.18, 0.08), mat_red,  bevel=0.01, subdiv=0)
add_bevel_box("VMM112_Lightbar_Blue", ( 0.34, 0.15, 1.36), (0.42, 0.18, 0.08), mat_blue, bevel=0.01, subdiv=0)

# 6. Four Independent Wheel & Rim Assemblies
wheel_coords = [
    ("FL", -0.88, -1.36, 0.36),
    ("FR",  0.88, -1.36, 0.36),
    ("RL", -0.88,  1.36, 0.36),
    ("RR",  0.88,  1.36, 0.36),
]
for wname, wx, wy, wz in wheel_coords:
    bpy.ops.mesh.primitive_cylinder_add(vertices=24, radius=0.36, depth=0.26, location=(wx, wy, wz), rotation=(0, math.radians(90), 0))
    tire = bpy.context.active_object
    tire.name = f"VMM112_Wheel_{wname}"
    tire.data.materials.append(mat_tire)
    for p in tire.data.polygons:
        p.use_smooth = True
    tire.parent = root

    bpy.ops.mesh.primitive_cylinder_add(vertices=16, radius=0.22, depth=0.28, location=(wx, wy, wz), rotation=(0, math.radians(90), 0))
    rim = bpy.context.active_object
    rim.name = f"VMM112_Rim_{wname}"
    rim.data.materials.append(mat_silver)
    rim.parent = tire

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
print(f"[05D] Exported VMM112_Cruiser.fbx -> {FBX_OUT}")
