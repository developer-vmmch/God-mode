# generate_karaikadu_environment_modules.py — POWER UNKNOWN V0.5.0 (Phase 05B.2)
# CSVS IT Tech — Detailed Modular South Indian 2040 Environment Assets in Blender 4.5.16 LTS
# Produces architectural shopfronts, residential apartments, police checkpoint, streetlights,
# and 3 organic curved palm tree variations with bake_space_transform=True.

import bpy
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
    bpy.ops.object.mode_set(mode='EDIT')
    bpy.ops.mesh.select_all(action='SELECT')
    bpy.ops.uv.cube_project(cube_size=2.0)
    bpy.ops.object.mode_set(mode='OBJECT')
    if parent:
        obj.parent = parent
    return obj

def add_framed_window(prefix, loc, width, height, m_frame, m_glass, parent):
    x, y, z = loc
    add_box(f"{prefix}_FrameTop",    (x, y - 0.06, z + height*0.5), (width + 0.16, 0.16, 0.10), m_frame, parent)
    add_box(f"{prefix}_FrameSill",   (x, y - 0.10, z - height*0.5), (width + 0.22, 0.24, 0.10), m_frame, parent)
    add_box(f"{prefix}_FrameL",      (x - width*0.5, y - 0.06, z),  (0.10, 0.16, height), m_frame, parent)
    add_box(f"{prefix}_FrameR",      (x + width*0.5, y - 0.06, z),  (0.10, 0.16, height), m_frame, parent)
    add_box(f"{prefix}_Mullion",     (x, y - 0.04, z),              (0.06, 0.10, height), m_frame, parent)
    add_box(f"{prefix}_Glass",       (x, y + 0.02, z),              (width - 0.06, 0.05, height - 0.06), m_glass, parent)

def add_balcony_with_balusters(prefix, y_front, z_deck, width, depth, m_slab, m_rail, parent):
    add_box(f"{prefix}_Deck", (0, y_front - depth*0.5, z_deck), (width, depth, 0.20), m_slab, parent, bevel=0.02)
    rail_y = y_front - depth + 0.06
    add_box(f"{prefix}_TopRail", (0, rail_y, z_deck + 0.98), (width, 0.08, 0.07), m_rail, parent)
    posts = max(4, int(width / 0.85))
    for i in range(posts + 1):
        px = -width*0.48 + i * (width*0.96 / posts)
        add_box(f"{prefix}_Post_{i}", (px, rail_y, z_deck + 0.52), (0.05, 0.05, 0.88), m_rail, parent)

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
    print(f"[Karaikadu Env] Exported {root_name}.fbx")

def build_shop_building():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    root = bpy.data.objects.new("Env_Karaikadu_ShopBuilding", None)
    bpy.context.collection.objects.link(root)

    m_plaster = make_mat("M_Env_ShopPlaster",    (0.84, 0.77, 0.66, 1.0), roughness=0.85)
    m_trim    = make_mat("M_Env_TerracottaTrim", (0.60, 0.28, 0.17, 1.0), roughness=0.76)
    m_col     = make_mat("M_Env_StoneColumn",    (0.56, 0.54, 0.50, 1.0), roughness=0.80)
    m_shutter = make_mat("M_Env_MetalShutter",   (0.36, 0.40, 0.46, 1.0), roughness=0.45, metallic=0.65)
    m_glass   = make_mat("M_Env_WindowGlass",    (0.12, 0.24, 0.36, 1.0), roughness=0.10, metallic=0.30)
    m_sign    = make_mat("M_Env_SignCyan",       (0.10, 0.72, 0.90, 1.0), roughness=0.25, emission=(0.10, 0.72, 0.90, 1.0), emission_strength=1.4)

    add_box("Shop_MainBody",    (0, 0, 3.85), (10.2, 8.0, 7.7), m_plaster, root, bevel=0.04)
    add_box("Shop_RoofParapet", (0, 0, 7.85), (10.5, 8.3, 0.35), m_trim, root, bevel=0.02)
    add_box("Shop_Awning",      (0, -4.55, 3.30), (9.8, 1.25, 0.16), m_trim, root, bevel=0.02)
    add_box("Shop_SignFascia",  (0, -4.12, 3.72), (8.4, 0.16, 0.52), m_sign, root)

    # Structural columns framing the two shop bays
    for cx in (-4.8, 0.0, 4.8):
        add_box(f"Shop_Col_{cx}", (cx, -4.08, 1.65), (0.48, 0.36, 3.30), m_col, root, bevel=0.02)

    # Corrugated rolled shop shutters with horizontal ribs
    for sx in (-2.4, 2.4):
        add_box(f"Shop_Shutter_{sx}", (sx, -3.98, 1.48), (3.6, 0.10, 2.85), m_shutter, root)
        for rz in (0.4, 0.9, 1.4, 1.9, 2.4):
            add_box(f"Shop_Rib_{sx}_{rz}", (sx, -4.04, rz), (3.55, 0.04, 0.06), m_shutter, root)

    add_balcony_with_balusters("Shop_Balcony", -4.0, 4.28, 9.4, 1.15, m_plaster, m_shutter, root)
    for wx in (-3.1, 0.0, 3.1):
        add_framed_window(f"Shop_Win_{wx}", (wx, -4.0, 5.85), 1.75, 1.55, m_col, m_glass, root)

    # Rooftop AC condenser & drainage pipe
    add_box("Shop_ACUnit",    (-3.2, 1.8, 8.20), (1.2, 0.8, 0.75), m_shutter, root, bevel=0.02)
    add_box("Shop_DrainPipe", (4.95, -3.75, 3.85), (0.12, 0.12, 7.6), m_shutter, root)
    export_clean_fbx("Env_Karaikadu_ShopBuilding")

def build_residential_building():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    root = bpy.data.objects.new("Env_Karaikadu_ResidentialBuilding", None)
    bpy.context.collection.objects.link(root)

    m_wall   = make_mat("M_Env_ResWall",   (0.78, 0.70, 0.59, 1.0), roughness=0.84)
    m_accent = make_mat("M_Env_ResAccent", (0.28, 0.40, 0.50, 1.0), roughness=0.70)
    m_rail   = make_mat("M_Env_ResRail",   (0.22, 0.24, 0.28, 1.0), roughness=0.40, metallic=0.70)
    m_glass  = make_mat("M_Env_ResGlass",  (0.14, 0.26, 0.38, 1.0), roughness=0.12, metallic=0.25)

    add_box("Res_MainBody",    (0, 0, 5.4), (12.0, 9.0, 10.8), m_wall, root, bevel=0.05)
    add_box("Res_RoofParapet", (0, 0, 11.0), (12.4, 9.4, 0.45), m_accent, root)
    add_box("Res_WaterTank",   (3.5, 1.5, 11.9), (2.2, 2.2, 1.5), m_accent, root, bevel=0.04)
    add_box("Res_Door",        (0, -4.52, 1.35), (1.8, 0.14, 2.7), m_rail, root)
    add_box("Res_DoorCanopy",  (0, -4.95, 2.85), (2.6, 0.95, 0.14), m_accent, root)

    for cx in (-5.85, 5.85):
        add_box(f"Res_Pilaster_{cx}", (cx, -4.52, 5.4), (0.35, 0.20, 10.8), m_accent, root)

    for fz in (4.8, 8.2):
        add_balcony_with_balusters(f"Res_Balc_{fz}", -4.5, fz - 0.85, 10.2, 1.15, m_accent, m_rail, root)
        for wx in (-3.6, 0.0, 3.6):
            add_framed_window(f"Res_Win_{fz}_{wx}", (wx, -4.5, fz + 0.35), 1.9, 1.45, m_accent, m_glass, root)

    add_box("Res_DrainPipe", (-5.95, -4.10, 5.4), (0.14, 0.14, 10.6), m_rail, root)
    export_clean_fbx("Env_Karaikadu_ResidentialBuilding")

def build_police_checkpoint():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    root = bpy.data.objects.new("Env_Karaikadu_PoliceCheckpoint", None)
    bpy.context.collection.objects.link(root)

    m_navy   = make_mat("M_Env_PoliceNavy",   (0.08, 0.18, 0.40, 1.0), roughness=0.38, metallic=0.55)
    m_silver = make_mat("M_Env_PoliceSilver", (0.70, 0.74, 0.80, 1.0), roughness=0.28, metallic=0.80)
    m_glass  = make_mat("M_Env_PoliceGlass",  (0.14, 0.32, 0.46, 1.0), roughness=0.10, metallic=0.25)
    m_cyan   = make_mat("M_Env_PoliceCyan",   (0.12, 0.82, 1.00, 1.0), roughness=0.15, emission=(0.12, 0.82, 1.0, 1.0), emission_strength=2.0)

    add_box("CP_BoothBody",  (0, 0, 1.8), (5.5, 4.0, 3.6), m_silver, root, bevel=0.04)
    add_box("CP_Canopy",     (0, -1.0, 4.1), (8.6, 6.8, 0.55), m_navy, root, bevel=0.04)
    add_box("CP_CyanStrip",  (0, -4.42, 4.1), (8.3, 0.08, 0.18), m_cyan, root)
    add_framed_window("CP_WinFront", (0, -2.02, 2.0), 4.0, 1.5, m_navy, m_glass, root)
    for px in (-3.6, 3.6):
        add_box(f"CP_Pillar_{px}", (px, -3.6, 1.9), (0.45, 0.45, 3.8), m_navy, root, bevel=0.02)
        add_box(f"CP_Bollard_{px}", (px, -4.4, 0.45), (0.24, 0.24, 0.90), m_silver, root)
    export_clean_fbx("Env_Karaikadu_PoliceCheckpoint")

def build_streetlight():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    root = bpy.data.objects.new("Env_Karaikadu_Streetlight", None)
    bpy.context.collection.objects.link(root)

    m_pole = make_mat("M_Env_PoleMetal", (0.20, 0.23, 0.27, 1.0), roughness=0.38, metallic=0.78)
    m_lamp = make_mat("M_Env_LampEmit",  (0.95, 0.92, 0.82, 1.0), roughness=0.15, emission=(1.0, 0.94, 0.80, 1.0), emission_strength=2.4)

    add_box("SL_Base", (0, 0, 0.35), (0.36, 0.36, 0.70), m_pole, root, bevel=0.02)
    add_box("SL_Mast", (0, 0, 3.10), (0.16, 0.16, 5.20), m_pole, root, bevel=0.01)
    add_box("SL_Arm",  (0, -0.75, 5.60), (0.14, 1.60, 0.14), m_pole, root, bevel=0.01)
    add_box("SL_Lamp", (0, -1.35, 5.50), (0.32, 0.60, 0.08), m_lamp, root)
    export_clean_fbx("Env_Karaikadu_Streetlight")

def build_palm_variation(suffix, height, curve_x, frond_count):
    bpy.ops.wm.read_factory_settings(use_empty=True)
    root = bpy.data.objects.new(f"Env_Karaikadu_PalmTree_{suffix}", None)
    bpy.context.collection.objects.link(root)

    m_trunk = make_mat("M_Env_PalmTrunk", (0.38, 0.27, 0.18, 1.0), roughness=0.90)
    m_leaf  = make_mat("M_Env_PalmLeaf",  (0.16, 0.44, 0.18, 1.0), roughness=0.62)

    segs = 8
    seg_h = height / segs
    top_pos = (0.0, 0.0, 0.0)
    for i in range(segs):
        t = (i + 0.5) / segs
        r1 = 0.26 * (1.0 - 0.45 * (i / segs))
        r2 = 0.26 * (1.0 - 0.45 * ((i + 1) / segs))
        ox = curve_x * (t * t)
        oz = (i + 0.5) * seg_h
        bpy.ops.mesh.primitive_cone_add(vertices=10, radius1=r1, radius2=r2, depth=seg_h * 1.08, location=(ox, 0, oz))
        seg = bpy.context.active_object
        seg.name = f"Palm_Trunk_{i}"
        seg.rotation_euler = (0, math.atan2(2 * curve_x * t, height) * 0.65, 0)
        bpy.ops.object.transform_apply(rotation=True)
        seg.data.materials.append(m_trunk)
        seg.parent = root
        top_pos = (curve_x, 0, height)

    # Multi-segment arching palm fronds
    for i in range(frond_count):
        ang = i * (2.0 * math.pi / frond_count) + (0.2 if i % 2 else 0.0)
        tilt = 14.0 if i % 2 == 0 else 28.0
        for s_idx, (dist, drop, length, wid) in enumerate([(0.95, 0.15, 1.9, 0.48), (2.45, -0.35, 1.6, 0.36)]):
            fx = top_pos[0] + math.cos(ang) * dist
            fy = top_pos[1] + math.sin(ang) * dist
            fz = top_pos[2] + drop
            pitch = math.radians(tilt + s_idx * 18.0)
            add_box(f"Palm_Frond_{i}_{s_idx}", (fx, fy, fz), (length, wid, 0.05), m_leaf, root, rot=(0, pitch, ang))

    export_clean_fbx(f"Env_Karaikadu_PalmTree_{suffix}")

if __name__ == "__main__":
    build_shop_building()
    build_residential_building()
    build_police_checkpoint()
    build_streetlight()
    build_palm_variation("A", 6.2, 0.45, 9)
    build_palm_variation("B", 5.4, -0.38, 8)
    build_palm_variation("C", 7.0, 0.55, 10)
