# generate_karaikadu_environment_modules.py — POWER UNKNOWN V0.5.0 (Phase 05B.1)
# CSVS IT Tech — Original Modular South Indian 2040 Environment Assets in Blender 4.5.16 LTS
# Generates UV-mapped, multi-material FBX modules + BLEND sources for Karaikadu_VisualSlice.unity.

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

def add_box(name, loc, scale, mat, parent=None, bevel=0.0):
    bpy.ops.mesh.primitive_cube_add(size=1.0, location=loc)
    obj = bpy.context.active_object
    obj.name = name
    obj.scale = scale
    bpy.ops.object.transform_apply(scale=True)
    if bevel > 0.0:
        b = obj.modifiers.new("Bevel", 'BEVEL')
        b.width = bevel
        b.segments = 2
        bpy.ops.object.modifier_apply(modifier="Bevel")
    obj.data.materials.append(mat)
    # Simple box-projected UV unwrap for clean tiling
    bpy.ops.object.mode_set(mode='EDIT')
    bpy.ops.mesh.select_all(action='SELECT')
    bpy.ops.uv.cube_project(cube_size=2.0)
    bpy.ops.object.mode_set(mode='OBJECT')
    if parent:
        obj.parent = parent
    return obj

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

    m_plaster = make_mat("M_Env_ShopPlaster", (0.82, 0.76, 0.66, 1.0), roughness=0.82)
    m_trim    = make_mat("M_Env_TerracottaTrim", (0.58, 0.28, 0.18, 1.0), roughness=0.75)
    m_shutter = make_mat("M_Env_MetalShutter", (0.34, 0.38, 0.44, 1.0), roughness=0.45, metallic=0.65)
    m_glass   = make_mat("M_Env_WindowGlass", (0.14, 0.24, 0.34, 1.0), roughness=0.12, metallic=0.25)
    m_sign    = make_mat("M_Env_SignCyan", (0.10, 0.72, 0.90, 1.0), roughness=0.25, emission=(0.10, 0.72, 0.90, 1.0), emission_strength=1.5)

    # Main 2-story body (10m wide x 8m deep x 7.5m tall)
    add_box("Shop_MainBody", (0, 0, 3.75), (10.0, 8.0, 7.5), m_plaster, root, bevel=0.04)
    add_box("Shop_RoofParapet", (0, 0, 7.65), (10.3, 8.3, 0.35), m_trim, root, bevel=0.02)
    add_box("Shop_Awning", (0, -4.45, 3.25), (9.6, 1.1, 0.18), m_trim, root, bevel=0.02)
    add_box("Shop_SignFascia", (0, -4.10, 3.70), (8.2, 0.14, 0.55), m_sign, root)
    # Two rolled shop shutters on ground floor
    add_box("Shop_Shutter_L", (-2.4, -4.02, 1.45), (3.4, 0.12, 2.8), m_shutter, root)
    add_box("Shop_Shutter_R", ( 2.4, -4.02, 1.45), (3.4, 0.12, 2.8), m_shutter, root)
    # Upper floor balcony & framed windows
    add_box("Shop_BalconyDeck", (0, -4.55, 4.30), (9.2, 1.2, 0.20), m_plaster, root)
    add_box("Shop_BalconyRail", (0, -5.10, 4.85), (9.2, 0.08, 0.90), m_shutter, root)
    for x in (-3.0, 0.0, 3.0):
        add_box(f"Shop_Window_{x}", (x, -4.02, 5.75), (1.8, 0.12, 1.6), m_glass, root)
    export_clean_fbx("Env_Karaikadu_ShopBuilding")

def build_residential_building():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    root = bpy.data.objects.new("Env_Karaikadu_ResidentialBuilding", None)
    bpy.context.collection.objects.link(root)

    m_wall   = make_mat("M_Env_ResWall", (0.76, 0.69, 0.58, 1.0), roughness=0.84)
    m_accent = make_mat("M_Env_ResAccent", (0.26, 0.38, 0.48, 1.0), roughness=0.68)
    m_rail   = make_mat("M_Env_ResRail", (0.22, 0.24, 0.28, 1.0), roughness=0.40, metallic=0.70)
    m_glass  = make_mat("M_Env_ResGlass", (0.16, 0.26, 0.36, 1.0), roughness=0.14, metallic=0.20)

    # 3-story apartment block (12m x 9m x 10.8m)
    add_box("Res_MainBody", (0, 0, 5.4), (12.0, 9.0, 10.8), m_wall, root, bevel=0.05)
    add_box("Res_RoofParapet", (0, 0, 11.0), (12.4, 9.4, 0.45), m_accent, root)
    add_box("Res_WaterTank", (3.5, 1.5, 11.9), (2.2, 2.2, 1.5), m_accent, root)
    add_box("Res_Door", (0, -4.52, 1.3), (1.8, 0.12, 2.6), m_rail, root)
    for floor_z in (4.8, 8.2):
        add_box(f"Res_Balcony_{floor_z}", (0, -5.05, floor_z - 0.8), (10.4, 1.1, 0.18), m_accent, root)
        add_box(f"Res_Rail_{floor_z}", (0, -5.56, floor_z - 0.25), (10.4, 0.08, 0.90), m_rail, root)
        for x in (-3.6, 0.0, 3.6):
            add_box(f"Res_Win_{floor_z}_{x}", (x, -4.52, floor_z + 0.35), (2.0, 0.12, 1.5), m_glass, root)
    export_clean_fbx("Env_Karaikadu_ResidentialBuilding")

def build_police_checkpoint():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    root = bpy.data.objects.new("Env_Karaikadu_PoliceCheckpoint", None)
    bpy.context.collection.objects.link(root)

    m_navy   = make_mat("M_Env_PoliceNavy", (0.08, 0.18, 0.38, 1.0), roughness=0.40, metallic=0.55)
    m_silver = make_mat("M_Env_PoliceSilver", (0.68, 0.72, 0.78, 1.0), roughness=0.30, metallic=0.80)
    m_glass  = make_mat("M_Env_PoliceGlass", (0.14, 0.32, 0.46, 1.0), roughness=0.10, metallic=0.25)
    m_cyan   = make_mat("M_Env_PoliceCyan", (0.12, 0.82, 1.0, 1.0), roughness=0.15, emission=(0.12, 0.82, 1.0, 1.0), emission_strength=2.2)

    add_box("CP_BoothBody", (0, 0, 1.8), (5.5, 4.0, 3.6), m_silver, root, bevel=0.04)
    add_box("CP_Canopy", (0, -1.0, 4.1), (8.5, 6.8, 0.55), m_navy, root, bevel=0.04)
    add_box("CP_CyanStrip", (0, -4.42, 4.1), (8.2, 0.08, 0.18), m_cyan, root)
    add_box("CP_GlassFront", (0, -2.02, 2.0), (4.2, 0.10, 1.6), m_glass, root)
    for x in (-3.6, 3.6):
        add_box(f"CP_Pillar_{x}", (x, -3.6, 1.9), (0.45, 0.45, 3.8), m_navy, root)
    export_clean_fbx("Env_Karaikadu_PoliceCheckpoint")

def build_streetlight():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    root = bpy.data.objects.new("Env_Karaikadu_Streetlight", None)
    bpy.context.collection.objects.link(root)

    m_pole = make_mat("M_Env_PoleMetal", (0.20, 0.23, 0.27, 1.0), roughness=0.38, metallic=0.78)
    m_lamp = make_mat("M_Env_LampEmit", (0.95, 0.92, 0.82, 1.0), roughness=0.15, emission=(1.0, 0.94, 0.80, 1.0), emission_strength=2.5)

    add_box("SL_Base", (0, 0, 0.35), (0.36, 0.36, 0.70), m_pole, root, bevel=0.02)
    add_box("SL_Mast", (0, 0, 3.10), (0.16, 0.16, 5.20), m_pole, root, bevel=0.01)
    add_box("SL_Arm",  (0, -0.75, 5.60), (0.14, 1.60, 0.14), m_pole, root, bevel=0.01)
    add_box("SL_Lamp", (0, -1.35, 5.50), (0.32, 0.60, 0.08), m_lamp, root)
    export_clean_fbx("Env_Karaikadu_Streetlight")

def build_palm_tree():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    root = bpy.data.objects.new("Env_Karaikadu_PalmTree", None)
    bpy.context.collection.objects.link(root)

    m_trunk = make_mat("M_Env_PalmTrunk", (0.36, 0.26, 0.18, 1.0), roughness=0.88)
    m_leaf  = make_mat("M_Env_PalmLeaf",  (0.16, 0.42, 0.18, 1.0), roughness=0.65)

    bpy.ops.mesh.primitive_cone_add(vertices=10, radius1=0.28, radius2=0.14, depth=5.6, location=(0, 0, 2.8))
    trunk = bpy.context.active_object
    trunk.name = "Palm_Trunk"
    trunk.data.materials.append(m_trunk)
    trunk.parent = root

    for i in range(6):
        ang = i * (2.0 * math.pi / 6.0)
        bpy.ops.mesh.primitive_cube_add(size=1.0, location=(math.cos(ang) * 1.15, math.sin(ang) * 1.15, 5.45))
        frond = bpy.context.active_object
        frond.name = f"Palm_Frond_{i}"
        frond.scale = (2.2, 0.55, 0.08)
        frond.rotation_euler = (0.0, math.radians(18), ang)
        bpy.ops.object.transform_apply(scale=True, rotation=True)
        frond.data.materials.append(m_leaf)
        frond.parent = root

    export_clean_fbx("Env_Karaikadu_PalmTree")

if __name__ == "__main__":
    build_shop_building()
    build_residential_building()
    build_police_checkpoint()
    build_streetlight()
    build_palm_tree()
