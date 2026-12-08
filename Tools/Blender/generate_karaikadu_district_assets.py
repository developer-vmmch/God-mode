# generate_karaikadu_district_assets.py — POWER UNKNOWN V0.7C
# CSVS IT Tech — Modular South Indian Architectural Variations in Blender 4.5
# Generates Karaikadu_PoliceHQ.fbx, Karaikadu_ResidentialVilla.fbx,
# Karaikadu_ApartmentBlock.fbx, and Karaikadu_Warehouse.fbx with doors, windows,
# balconies, terracotta roofs, rooftop water tanks, AC units, and drainage pipes.

import bpy
import os

OUT_DIR = r"D:\Development\CSVS-GodMode\UnityProject\Assets\Art\Models\Environment"
os.makedirs(OUT_DIR, exist_ok=True)


def reset_scene():
    bpy.ops.wm.read_factory_settings(use_empty=True)


def make_mat(name, rgba, metallic=0.05, roughness=0.72):
    m = bpy.data.materials.new(name=name)
    m.use_nodes = True
    bsdf = m.node_tree.nodes.get("Principled BSDF")
    if bsdf:
        bsdf.inputs["Base Color"].default_value = rgba
        bsdf.inputs["Metallic"].default_value = metallic
        bsdf.inputs["Roughness"].default_value = roughness
    return m


def box(name, loc, scale, mat, parent, bevel=0.03):
    bpy.ops.mesh.primitive_cube_add(size=1.0, location=loc)
    o = bpy.context.active_object
    o.name = name
    o.scale = scale
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    o.data.materials.append(mat)
    if bevel > 0:
        b = o.modifiers.new("Bevel", 'BEVEL')
        b.width = bevel
        b.segments = 2
    o.parent = parent
    return o


def cyl(name, loc, r, h, mat, parent):
    bpy.ops.mesh.primitive_cylinder_add(vertices=16, radius=r, depth=h, location=loc)
    o = bpy.context.active_object
    o.name = name
    o.data.materials.append(mat)
    o.parent = parent
    return o


def export_fbx(filename):
    fp = os.path.join(OUT_DIR, filename)
    bpy.ops.export_scene.fbx(
        filepath=fp, use_selection=False, global_scale=1.0,
        apply_unit_scale=True, apply_scale_options='FBX_SCALE_ALL',
        bake_space_transform=True,
        use_mesh_modifiers=True, axis_forward='-Z', axis_up='Y', bake_anim=False
    )
    print(f"[07C] Exported {filename}")


# 1. Karaikadu Police Headquarters
reset_scene()
root = bpy.data.objects.new("PoliceHQ_Root", None)
bpy.context.collection.objects.link(root)
m_wall = make_mat("M_HQ_Wall", (0.82, 0.84, 0.88, 1.0), roughness=0.68)
m_blue = make_mat("M_HQ_Trim", (0.10, 0.24, 0.52, 1.0), metallic=0.25, roughness=0.45)
m_glass = make_mat("M_HQ_Glass", (0.12, 0.28, 0.40, 1.0), metallic=0.2, roughness=0.10)
m_metal = make_mat("M_HQ_Metal", (0.55, 0.58, 0.62, 1.0), metallic=0.8, roughness=0.38)
box("MainBody_HQ", (0, 0, 5.5), (18.0, 12.0, 11.0), m_wall, root, bevel=0.05)
box("HQ_Canopy", (0, -6.8, 3.6), (8.0, 2.4, 0.45), m_blue, root)
box("HQ_SignBoard", (0, -6.15, 7.2), (7.2, 0.25, 1.1), m_blue, root)
for px in (-3.2, 3.2):
    cyl(f"HQ_Column_{px}", (px, -7.6, 1.8), 0.28, 3.6, m_wall, root)
for floor_z in (2.6, 6.4, 9.2):
    for wx in (-6.0, -2.5, 2.5, 6.0):
        box(f"HQ_Win_{floor_z}_{wx}", (wx, -6.05, floor_z), (2.0, 0.14, 1.4), m_glass, root, bevel=0.01)
cyl("HQ_WaterTank", (5.5, 3.0, 12.1), 1.1, 2.0, m_metal, root)
cyl("HQ_Antenna", (-5.5, 2.0, 13.5), 0.10, 5.0, m_metal, root)
export_fbx("Karaikadu_PoliceHQ.fbx")

# 2. South Indian Residential Villa
reset_scene()
root = bpy.data.objects.new("Villa_Root", None)
bpy.context.collection.objects.link(root)
m_plaster = make_mat("M_Villa_Plaster", (0.90, 0.80, 0.65, 1.0), roughness=0.78)
m_roof = make_mat("M_Villa_Terracotta", (0.64, 0.25, 0.14, 1.0), roughness=0.72)
m_wood = make_mat("M_Villa_Wood", (0.34, 0.20, 0.10, 1.0), roughness=0.68)
m_glass = make_mat("M_Villa_Glass", (0.14, 0.26, 0.34, 1.0), roughness=0.12)
box("MainBody_Villa", (0, 0, 2.6), (10.0, 9.0, 5.2), m_plaster, root, bevel=0.04)
box("Villa_Roof", (0, 0, 5.55), (11.2, 10.2, 0.7), m_roof, root, bevel=0.06)
box("Villa_Veranda", (0, -5.2, 0.25), (6.0, 1.6, 0.5), m_plaster, root)
box("Villa_Door", (0, -4.55, 1.3), (1.3, 0.15, 2.2), m_wood, root, bevel=0.01)
for wx in (-3.0, 3.0):
    box(f"Villa_Win_{wx}", (wx, -4.55, 2.4), (1.6, 0.14, 1.3), m_glass, root, bevel=0.01)
cyl("Villa_Tank", (3.2, 2.5, 6.6), 0.65, 1.3, m_plaster, root)
export_fbx("Karaikadu_ResidentialVilla.fbx")

# 3. Multi-Story Apartment Block
reset_scene()
root = bpy.data.objects.new("Apt_Root", None)
bpy.context.collection.objects.link(root)
m_apt = make_mat("M_Apt_Facade", (0.78, 0.74, 0.68, 1.0), roughness=0.75)
m_trim = make_mat("M_Apt_Trim", (0.24, 0.36, 0.44, 1.0), roughness=0.55)
m_glass = make_mat("M_Apt_Glass", (0.12, 0.25, 0.36, 1.0), roughness=0.10)
m_ac = make_mat("M_Apt_AC", (0.85, 0.85, 0.87, 1.0), metallic=0.3, roughness=0.45)
box("MainBody_Apt", (0, 0, 6.0), (14.0, 10.0, 12.0), m_apt, root, bevel=0.05)
for fz in (3.6, 7.2, 10.4):
    box(f"Apt_Balcony_{fz}", (0, -5.4, fz - 1.1), (10.5, 1.1, 0.22), m_trim, root, bevel=0.02)
    box(f"Apt_Rail_{fz}", (0, -5.9, fz - 0.5), (10.5, 0.08, 0.85), m_trim, root, bevel=0.01)
    for wx in (-4.2, 0.0, 4.2):
        box(f"Apt_Win_{fz}_{wx}", (wx, -5.05, fz), (2.2, 0.14, 1.5), m_glass, root, bevel=0.01)
        box(f"Apt_AC_{fz}_{wx}", (wx + 1.4, -5.18, fz - 0.3), (0.65, 0.32, 0.45), m_ac, root, bevel=0.01)
cyl("Apt_Pipe_L", (-6.8, -5.08, 6.0), 0.10, 11.8, m_trim, root)
export_fbx("Karaikadu_ApartmentBlock.fbx")

# 4. Port & Industrial Warehouse
reset_scene()
root = bpy.data.objects.new("Warehouse_Root", None)
bpy.context.collection.objects.link(root)
m_steel = make_mat("M_WH_Steel", (0.42, 0.46, 0.50, 1.0), metallic=0.65, roughness=0.48)
m_rust = make_mat("M_WH_Trim", (0.58, 0.28, 0.16, 1.0), metallic=0.35, roughness=0.62)
box("MainBody_WH", (0, 0, 4.5), (20.0, 14.0, 9.0), m_steel, root, bevel=0.06)
box("WH_RoofRidge", (0, 0, 9.3), (20.6, 14.6, 0.6), m_rust, root, bevel=0.04)
for dx in (-5.0, 5.0):
    box(f"WH_BayDoor_{dx}", (dx, -7.05, 2.4), (4.2, 0.16, 4.6), m_rust, root, bevel=0.02)
export_fbx("Karaikadu_Warehouse.fbx")
