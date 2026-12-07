# generate_karaikadu_vegetation_and_props.py — POWER UNKNOWN V0.5.0 (Phase 05B.3)
# CSVS IT Tech — Realistic Coconut Palms (feather-leaflet fronds), Bushes, Auto-Rickshaw,
# Hatchback Car, Motorcycle, Bus Stop, Bench, Waste Bin, Barrier & Utility Pole.

import bpy
import bmesh
import os
import math

BLEND_DIR = r"D:\Development\CSVS-GodMode\BlenderAssets\Environment"
FBX_DIR   = r"D:\Development\CSVS-GodMode\UnityProject\Assets\Art\Models\Environment"

def make_mat(name, color, roughness=0.65, metallic=0.0, emission=None, emission_strength=0.0):
    mat = bpy.data.materials.get(name) or bpy.data.materials.new(name=name)
    mat.use_nodes = True
    bsdf = mat.node_tree.nodes.get("Principled BSDF")
    if bsdf:
        bsdf.inputs["Base Color"].default_value = color
        bsdf.inputs["Roughness"].default_value = roughness
        bsdf.inputs["Metallic"].default_value = metallic
        if emission is not None and "Emission Color" in bsdf.inputs:
            bsdf.inputs["Emission Color"].default_value = emission
            bsdf.inputs["Emission Strength"].default_value = emission_strength
    return mat

def add_box(name, loc, scale, mat, parent=None, bevel=0.0, rot=(0,0,0)):
    bpy.ops.mesh.primitive_cube_add(size=1.0, location=loc)
    obj = bpy.context.active_object
    obj.name = name
    obj.scale = scale
    obj.rotation_euler = rot
    bpy.ops.object.transform_apply(scale=True, rotation=True)
    if bevel > 0.0:
        b = obj.modifiers.new("Bevel", 'BEVEL')
        b.width = bevel
        b.segments = 2
        bpy.ops.object.modifier_apply(modifier="Bevel")
    obj.data.materials.append(mat)
    if parent:
        obj.parent = parent
    return obj

def add_wheel(name, loc, radius, width, mat_tire, mat_rim, parent):
    bpy.ops.mesh.primitive_cylinder_add(vertices=16, radius=radius, depth=width, location=loc, rotation=(0, math.radians(90), 0))
    w = bpy.context.active_object
    w.name = name
    w.data.materials.append(mat_tire)
    w.parent = parent
    bpy.ops.mesh.primitive_cylinder_add(vertices=12, radius=radius*0.58, depth=width+0.02, location=loc, rotation=(0, math.radians(90), 0))
    r = bpy.context.active_object
    r.name = name + "_Rim"
    r.data.materials.append(mat_rim)
    r.parent = parent

def export_clean_fbx(root_name):
    os.makedirs(BLEND_DIR, exist_ok=True)
    os.makedirs(FBX_DIR, exist_ok=True)
    bpy.ops.wm.save_as_mainfile(filepath=os.path.join(BLEND_DIR, f"{root_name}.blend"))
    bpy.ops.export_scene.fbx(
        filepath=os.path.join(FBX_DIR, f"{root_name}.fbx"),
        use_selection=False,
        global_scale=1.0,
        apply_unit_scale=True,
        apply_scale_options='FBX_SCALE_ALL',
        bake_space_transform=True,
        axis_forward='-Z',
        axis_up='Y',
        bake_anim=False
    )
    print(f"[Karaikadu Assets] Exported {root_name}.fbx")

def build_realistic_palm(suffix, height, curve_x, frond_count):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    root = bpy.data.objects.new(f"Env_Karaikadu_PalmTree_{suffix}", None)
    bpy.context.collection.objects.link(root)

    m_trunk = make_mat("M_Env_PalmTrunk", (0.42, 0.30, 0.20, 1.0), roughness=0.92)
    m_leaf  = make_mat("M_Env_PalmLeaf",  (0.14, 0.36, 0.13, 1.0), roughness=0.58)

    # Ringed, naturally curved trunk
    segs = 11
    seg_h = height / segs
    top_x, top_z = 0.0, 0.0
    for i in range(segs):
        t = (i + 0.5) / segs
        r1 = 0.25 * (1.0 - 0.48 * (i / segs))
        r2 = 0.25 * (1.0 - 0.48 * ((i + 1) / segs))
        ox = curve_x * (t * t)
        oz = (i + 0.5) * seg_h
        bpy.ops.mesh.primitive_cone_add(vertices=10, radius1=r1, radius2=r2, depth=seg_h * 1.12, location=(ox, 0, oz))
        seg = bpy.context.active_object
        seg.name = f"Palm_Trunk_{i}"
        seg.rotation_euler = (0, math.atan2(2 * curve_x * t, height) * 0.7, 0)
        bpy.ops.object.transform_apply(rotation=True)
        seg.data.materials.append(m_trunk)
        seg.parent = root
        top_x, top_z = curve_x, height

    # Build a single combined mesh for all feather-leaflet palm fronds (great draw-call batching!)
    bm = bmesh.new()
    for i in range(frond_count):
        ang = i * (2.0 * math.pi / frond_count) + (0.25 if i % 2 else 0.0)
        elev_base = 0.28 if i % 2 == 0 else -0.05
        frond_len = 2.9 if i % 2 == 0 else 2.5
        ca, sa = math.cos(ang), math.sin(ang)

        # Central rib + 8 pairs of angled V-shaped leaflets along the curved frond
        for step in range(8):
            u = (step + 1) / 8.5
            r_dist = u * frond_len
            droop_z = elev_base * r_dist - 0.16 * (r_dist * r_dist)
            cx = top_x + ca * r_dist
            cy = sa * r_dist
            cz = top_z + droop_z

            blade_len = 0.65 * math.sin(u * math.pi * 0.92) + 0.12
            blade_w = 0.14
            for side in (-1, 1):
                px = -sa * side
                py = ca * side
                v0 = bm.verts.new((cx, cy, cz + 0.02))
                v1 = bm.verts.new((cx + ca * 0.12, cy + sa * 0.12, cz + 0.01))
                v2 = bm.verts.new((cx + px * blade_len + ca * 0.18, cy + py * blade_len + sa * 0.18, cz - 0.18))
                v3 = bm.verts.new((cx + px * blade_len - ca * blade_w, cy + py * blade_len - sa * blade_w, cz - 0.16))
                bm.faces.new((v0, v1, v2, v3))

    frond_mesh = bpy.data.meshes.new("Palm_Fronds_Mesh")
    bm.to_mesh(frond_mesh)
    bm.free()
    frond_obj = bpy.data.objects.new("Palm_Fronds", frond_mesh)
    frond_obj.data.materials.append(m_leaf)
    bpy.context.collection.objects.link(frond_obj)
    frond_obj.parent = root

    export_clean_fbx(f"Env_Karaikadu_PalmTree_{suffix}")

def build_bush():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    root = bpy.data.objects.new("Env_Karaikadu_Bush", None)
    bpy.context.collection.objects.link(root)
    m_leaf = make_mat("M_Env_BushLeaf", (0.16, 0.34, 0.14, 1.0), roughness=0.75)
    for i, (ox, oy, oz, rad) in enumerate([(0,0,0.45,0.55), (-0.42,0.22,0.35,0.42), (0.45,-0.18,0.38,0.44), (0.1,0.42,0.32,0.38)]):
        bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=2, radius=rad, location=(ox, oy, oz))
        b = bpy.context.active_object
        b.name = f"Bush_Clump_{i}"
        b.scale = (1.1, 1.1, 0.8)
        bpy.ops.object.transform_apply(scale=True)
        b.data.materials.append(m_leaf)
        b.parent = root
    export_clean_fbx("Env_Karaikadu_Bush")

def build_auto_rickshaw():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    root = bpy.data.objects.new("Prop_Karaikadu_AutoRickshaw", None)
    bpy.context.collection.objects.link(root)
    m_yellow = make_mat("M_Auto_Yellow", (0.92, 0.72, 0.08, 1.0), roughness=0.35, metallic=0.25)
    m_canopy = make_mat("M_Auto_Canopy", (0.08, 0.10, 0.11, 1.0), roughness=0.78)
    m_glass  = make_mat("M_Auto_Glass",  (0.16, 0.28, 0.38, 1.0), roughness=0.10, metallic=0.25)
    m_tire   = make_mat("M_Auto_Tire",   (0.06, 0.06, 0.07, 1.0), roughness=0.85)
    m_rim    = make_mat("M_Auto_Rim",    (0.65, 0.68, 0.72, 1.0), roughness=0.30, metallic=0.80)

    add_box("Auto_Chassis",    (0, 0, 0.55), (1.30, 2.55, 0.65), m_yellow, root, bevel=0.05)
    add_box("Auto_FrontNose",  (0, -1.35, 0.68), (0.75, 0.45, 0.85), m_yellow, root, bevel=0.06)
    add_box("Auto_Windshield", (0, -1.12, 1.25), (1.10, 0.08, 0.55), m_glass, root, rot=(math.radians(-15), 0, 0))
    add_box("Auto_CanopyTop",  (0, 0.12, 1.68), (1.28, 2.25, 0.16), m_canopy, root, bevel=0.04)
    add_box("Auto_CanopyBack", (0, 1.22, 1.22), (1.26, 0.10, 0.85), m_canopy, root)
    add_wheel("Auto_WheelF",  (0.0, -1.15, 0.26), 0.26, 0.14, m_tire, m_rim, root)
    add_wheel("Auto_WheelRL", (-0.64, 0.85, 0.26), 0.26, 0.15, m_tire, m_rim, root)
    add_wheel("Auto_WheelRR", ( 0.64, 0.85, 0.26), 0.26, 0.15, m_tire, m_rim, root)
    export_clean_fbx("Prop_Karaikadu_AutoRickshaw")

def build_hatchback():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    root = bpy.data.objects.new("Prop_Karaikadu_Hatchback", None)
    bpy.context.collection.objects.link(root)
    m_paint  = make_mat("M_Car_Silver", (0.78, 0.80, 0.84, 1.0), roughness=0.22, metallic=0.65)
    m_glass  = make_mat("M_Car_Glass",  (0.10, 0.18, 0.26, 1.0), roughness=0.08, metallic=0.35)
    m_tire   = make_mat("M_Car_Tire",   (0.05, 0.05, 0.06, 1.0), roughness=0.85)
    m_rim    = make_mat("M_Car_Rim",    (0.72, 0.75, 0.80, 1.0), roughness=0.24, metallic=0.85)

    add_box("Car_LowerBody", (0, 0, 0.56), (1.76, 3.95, 0.68), m_paint, root, bevel=0.08)
    add_box("Car_Cabin",     (0, 0.25, 1.15), (1.52, 2.15, 0.58), m_paint, root, bevel=0.08)
    add_box("Car_WindF",     (0, -0.82, 1.12), (1.42, 0.08, 0.50), m_glass, root, rot=(math.radians(-32), 0, 0))
    add_box("Car_WindR",     (0,  1.30, 1.12), (1.40, 0.08, 0.46), m_glass, root, rot=(math.radians(28), 0, 0))
    add_wheel("Car_FL", (-0.86, -1.22, 0.32), 0.32, 0.20, m_tire, m_rim, root)
    add_wheel("Car_FR", ( 0.86, -1.22, 0.32), 0.32, 0.20, m_tire, m_rim, root)
    add_wheel("Car_RL", (-0.86,  1.22, 0.32), 0.32, 0.20, m_tire, m_rim, root)
    add_wheel("Car_RR", ( 0.86,  1.22, 0.32), 0.32, 0.20, m_tire, m_rim, root)
    export_clean_fbx("Prop_Karaikadu_Hatchback")

def build_motorcycle():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    root = bpy.data.objects.new("Prop_Karaikadu_Motorcycle", None)
    bpy.context.collection.objects.link(root)
    m_body  = make_mat("M_Moto_Red",  (0.68, 0.14, 0.14, 1.0), roughness=0.28, metallic=0.45)
    m_metal = make_mat("M_Moto_Metal",(0.22, 0.24, 0.28, 1.0), roughness=0.35, metallic=0.80)
    m_seat  = make_mat("M_Moto_Seat", (0.08, 0.08, 0.09, 1.0), roughness=0.80)
    m_tire  = make_mat("M_Moto_Tire", (0.05, 0.05, 0.06, 1.0), roughness=0.85)

    add_box("Moto_Frame", (0, 0, 0.58), (0.28, 1.35, 0.42), m_metal, root)
    add_box("Moto_Tank",  (0, -0.25, 0.84), (0.34, 0.55, 0.24), m_body, root, bevel=0.05)
    add_box("Moto_Seat",  (0,  0.30, 0.78), (0.28, 0.65, 0.14), m_seat, root, bevel=0.03)
    add_box("Moto_Bar",   (0, -0.52, 1.02), (0.72, 0.08, 0.06), m_metal, root)
    add_wheel("Moto_F", (0, -0.68, 0.30), 0.30, 0.10, m_tire, m_metal, root)
    add_wheel("Moto_R", (0,  0.68, 0.30), 0.30, 0.12, m_tire, m_metal, root)
    export_clean_fbx("Prop_Karaikadu_Motorcycle")

def build_street_furniture():
    # Bus Stop
    bpy.ops.wm.read_factory_settings(use_empty=True)
    root = bpy.data.objects.new("Prop_Karaikadu_BusStop", None)
    bpy.context.collection.objects.link(root)
    m_steel = make_mat("M_Furn_Steel", (0.24, 0.28, 0.34, 1.0), roughness=0.38, metallic=0.75)
    m_roof  = make_mat("M_Furn_Roof",  (0.12, 0.38, 0.66, 1.0), roughness=0.32, metallic=0.40)
    m_wood  = make_mat("M_Furn_Bench", (0.45, 0.28, 0.16, 1.0), roughness=0.72)
    add_box("BS_Roof",  (0, 0, 2.55), (4.2, 1.8, 0.14), m_roof, root, bevel=0.02)
    add_box("BS_Back",  (0, 0.82, 1.30), (4.0, 0.08, 2.4), m_steel, root)
    add_box("BS_Bench", (0, 0.45, 0.48), (3.0, 0.50, 0.08), m_wood, root)
    for x in (-1.9, 1.9):
        add_box(f"BS_Post_{x}", (x, -0.70, 1.25), (0.12, 0.12, 2.5), m_steel, root)
    export_clean_fbx("Prop_Karaikadu_BusStop")

    # Utility Pole
    bpy.ops.wm.read_factory_settings(use_empty=True)
    root = bpy.data.objects.new("Prop_Karaikadu_UtilityPole", None)
    bpy.context.collection.objects.link(root)
    m_conc = make_mat("M_Pole_Concrete", (0.58, 0.57, 0.54, 1.0), roughness=0.88)
    m_box  = make_mat("M_Pole_Box",      (0.32, 0.36, 0.40, 1.0), roughness=0.45, metallic=0.65)
    add_box("Pole_Shaft",    (0, 0, 3.8), (0.24, 0.24, 7.6), m_conc, root)
    add_box("Pole_CrossArm", (0, 0, 7.2), (1.60, 0.12, 0.12), m_box, root)
    add_box("Pole_Junction", (0, -0.18, 1.6), (0.42, 0.22, 0.55), m_box, root, bevel=0.02)
    export_clean_fbx("Prop_Karaikadu_UtilityPole")

    # Bench & Waste Bin
    bpy.ops.wm.read_factory_settings(use_empty=True)
    root = bpy.data.objects.new("Prop_Karaikadu_Bench", None)
    bpy.context.collection.objects.link(root)
    m_iron = make_mat("M_Bench_Iron", (0.16, 0.18, 0.20, 1.0), roughness=0.45, metallic=0.75)
    m_slat = make_mat("M_Bench_Wood", (0.48, 0.30, 0.16, 1.0), roughness=0.72)
    add_box("Bench_Seat", (0, 0, 0.46), (1.8, 0.52, 0.07), m_slat, root)
    add_box("Bench_Back", (0, 0.24, 0.78), (1.8, 0.07, 0.42), m_slat, root)
    for x in (-0.75, 0.75):
        add_box(f"Bench_Leg_{x}", (x, 0, 0.23), (0.08, 0.48, 0.46), m_iron, root)
    export_clean_fbx("Prop_Karaikadu_Bench")

if __name__ == "__main__":
    build_realistic_palm("A", 6.6, 0.48, 10)
    build_realistic_palm("B", 5.6, -0.40, 9)
    build_realistic_palm("C", 7.4, 0.58, 11)
    build_bush()
    build_auto_rickshaw()
    build_hatchback()
    build_motorcycle()
    build_street_furniture()
