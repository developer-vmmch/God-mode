# generate_karaikadu_architecture_extra.py — POWER UNKNOWN V0.5.0 (Phase 05B.3)
# Adds CornerPlaza (3-story commercial) & HeritageShopRow (2-story warm ochre/terracotta)

import bpy
import os
import sys
sys.path.append(r"D:\Development\CSVS-GodMode\Tools\Blender")
from generate_karaikadu_environment_modules import make_mat, add_box, add_framed_window, add_balcony_with_balusters, export_clean_fbx

def build_corner_plaza():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    root = bpy.data.objects.new("Env_Karaikadu_CornerPlaza", None)
    bpy.context.collection.objects.link(root)

    m_wall   = make_mat("M_Plaza_Wall",   (0.86, 0.82, 0.75, 1.0), roughness=0.80)
    m_slate  = make_mat("M_Plaza_Slate",  (0.24, 0.30, 0.38, 1.0), roughness=0.55)
    m_glass  = make_mat("M_Plaza_Glass",  (0.12, 0.28, 0.42, 1.0), roughness=0.08, metallic=0.35)
    m_gold   = make_mat("M_Plaza_Sign",   (0.85, 0.62, 0.16, 1.0), roughness=0.32, metallic=0.45)

    # 3-story commercial complex (13m x 10m x 11.4m)
    add_box("Plaza_Body",    (0, 0, 5.7), (13.0, 10.0, 11.4), m_wall, root, bevel=0.05)
    add_box("Plaza_Parapet", (0, 0, 11.6), (13.4, 10.4, 0.45), m_slate, root)
    add_box("Plaza_Sign",    (0, -5.12, 3.85), (10.5, 0.16, 0.72), m_gold, root)
    add_box("Plaza_Canopy",  (0, -5.55, 3.35), (12.4, 1.4, 0.18), m_slate, root, bevel=0.02)
    for cx in (-5.8, -2.0, 2.0, 5.8):
        add_box(f"Plaza_Col_{cx}", (cx, -5.1, 1.65), (0.45, 0.45, 3.3), m_slate, root)
    for x in (-3.8, 0.0, 3.8):
        add_framed_window(f"Plaza_ShopWin_{x}", (x, -5.02, 1.6), 2.8, 2.4, m_slate, m_glass, root)
        add_framed_window(f"Plaza_MidWin_{x}",  (x, -5.02, 6.0), 2.4, 1.7, m_slate, m_glass, root)
        add_framed_window(f"Plaza_TopWin_{x}",  (x, -5.02, 9.2), 2.4, 1.7, m_slate, m_glass, root)
    add_box("Plaza_AC1", (-4.0, 2.0, 12.0), (1.3, 0.9, 0.8), m_slate, root)
    add_box("Plaza_AC2", ( 4.0, 2.0, 12.0), (1.3, 0.9, 0.8), m_slate, root)
    export_clean_fbx("Env_Karaikadu_CornerPlaza")

def build_heritage_shop_row():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    root = bpy.data.objects.new("Env_Karaikadu_HeritageShopRow", None)
    bpy.context.collection.objects.link(root)

    m_ochre   = make_mat("M_Her_Ochre",   (0.84, 0.64, 0.38, 1.0), roughness=0.86)
    m_tile    = make_mat("M_Her_Tile",    (0.56, 0.24, 0.14, 1.0), roughness=0.78)
    m_wood    = make_mat("M_Her_Wood",    (0.32, 0.20, 0.12, 1.0), roughness=0.72)
    m_shutter = make_mat("M_Her_Shutter", (0.28, 0.42, 0.36, 1.0), roughness=0.48, metallic=0.55)
    m_glass   = make_mat("M_Her_Glass",   (0.14, 0.24, 0.34, 1.0), roughness=0.12, metallic=0.25)

    add_box("Her_Body",     (0, 0, 3.5), (11.0, 7.6, 7.0), m_ochre, root, bevel=0.04)
    add_box("Her_RoofBand", (0, 0, 7.15), (11.4, 8.0, 0.35), m_tile, root)
    add_box("Her_SlopeEave",(0, -4.35, 3.25), (10.8, 1.35, 0.18), m_tile, root, rot=(0.24, 0, 0))
    add_box("Her_Sign",     (0, -3.92, 3.70), (7.6, 0.14, 0.62), m_wood, root)
    for sx in (-2.8, 2.8):
        add_box(f"Her_Shutter_{sx}", (sx, -3.82, 1.45), (3.8, 0.12, 2.7), m_shutter, root)
    for wx in (-3.2, 0.0, 3.2):
        add_framed_window(f"Her_Win_{wx}", (wx, -3.82, 5.4), 1.6, 1.5, m_wood, m_glass, root)
    export_clean_fbx("Env_Karaikadu_HeritageShopRow")

if __name__ == "__main__":
    build_corner_plaza()
    build_heritage_shop_row()
