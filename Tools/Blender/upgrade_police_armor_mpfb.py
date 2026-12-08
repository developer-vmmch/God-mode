# upgrade_police_armor_mpfb.py — POWER UNKNOWN V0.5C
# CSVS IT Tech — Upgrades PoliceArmor_MPFB.blend into detailed contoured mechanical armor
# (blue/silver PBR + cyan energy core + articulated chest, shoulders, gauntlets, thighs,
# greaves, boots, helmet, visor, backpack thrusters) and exports PoliceArmor.fbx.

import bpy
import bmesh
import os
from mathutils import Vector

BLEND_IN = r"D:\Development\CSVS-GodMode\BlenderAssets\PoliceArmor_MPFB.blend"
FBX_OUT  = r"D:\Development\CSVS-GodMode\UnityProject\Assets\Art\Models\Characters\PoliceArmor.fbx"


def bake_and_clean_undersuit(obj):
    if obj.data.shape_keys and len(obj.data.shape_keys.key_blocks) > 0:
        mix_sk = obj.shape_key_add(name="__BakedMacro", from_mix=True)
        coords = [v.co.copy() for v in mix_sk.data]
        obj.shape_key_clear()
        for i, co in enumerate(coords):
            obj.data.vertices[i].co = co
        obj.data.update()

    helper_vg = obj.vertex_groups.get("HelperGeometry")
    helper_idx = helper_vg.index if helper_vg else -1
    mask_vgs = {g.index for g in obj.vertex_groups if g.name.startswith("Delete.") or g.name.startswith("joint-")}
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
            if (helper_idx >= 0 and helper_idx in dv and dv[helper_idx] > 0.5) or any(i in dv and dv[i] > 0.1 for i in mask_vgs):
                to_del.append(v)
    if to_del:
        bmesh.ops.delete(bm, geom=to_del, context='VERTS')
    bm.normal_update()
    bm.to_mesh(obj.data)
    bm.free()
    obj.data.update()


def upgrade_armor_panel(obj, subdiv_levels=1, bevel_width=0.008):
    if obj is None or obj.type != 'MESH':
        return
    # Add beveled mechanical chamfers + smooth shading for contoured plates
    bev = obj.modifiers.new(name="ArmorBevel", type='BEVEL')
    bev.width = bevel_width
    bev.segments = 2
    sub = obj.modifiers.new(name="ArmorSubdiv", type='SUBSURF')
    sub.levels = subdiv_levels
    sub.render_levels = subdiv_levels
    for p in obj.data.polygons:
        p.use_smooth = True


def add_armor_plate(name, loc, scale, mat, bone_name, armature, subdiv=1):
    bpy.ops.mesh.primitive_cube_add(size=1.0, location=loc)
    plate = bpy.context.active_object
    plate.name = name
    plate.scale = scale
    bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    plate.data.materials.append(mat)
    upgrade_armor_panel(plate, subdiv_levels=subdiv, bevel_width=0.012)
    plate.parent = armature
    mod = plate.modifiers.new(name="Armature", type='ARMATURE')
    mod.object = armature
    vg = plate.vertex_groups.new(name=bone_name)
    vg.add([v.index for v in plate.data.vertices], 1.0, 'REPLACE')
    return plate


bpy.ops.wm.open_mainfile(filepath=BLEND_IN)
armature = next((o for o in bpy.data.objects if o.type == 'ARMATURE'), None)
undersuit = bpy.data.objects.get("PoliceArmor_UndersuitBody")
if undersuit:
    bake_and_clean_undersuit(undersuit)

mat_blue   = bpy.data.materials.get("M_PoliceArmor_Blue")
mat_silver = bpy.data.materials.get("M_PoliceArmor_Silver")
mat_cyan   = bpy.data.materials.get("M_PoliceArmor_CyanCore")

# Upgrade all existing armor plates with mechanical bevel + subdivision smoothing
for obj in list(bpy.data.objects):
    if obj.type == 'MESH' and obj.name.startswith("Armor_"):
        upgrade_armor_panel(obj, subdiv_levels=1, bevel_width=0.010)

# Add missing Thigh Armor & Knee/Boot mechanical plates for complete head-to-toe coverage
if armature and mat_blue and mat_silver:
    add_armor_plate("Armor_Thigh_L", (-0.11, -0.01, 0.72), (0.17, 0.19, 0.34), mat_blue, "mixamorig:LeftUpLeg", armature)
    add_armor_plate("Armor_Thigh_R", ( 0.11, -0.01, 0.72), (0.17, 0.19, 0.34), mat_blue, "mixamorig:RightUpLeg", armature)
    add_armor_plate("Armor_Knee_L",  (-0.11, -0.10, 0.52), (0.13, 0.08, 0.12), mat_silver, "mixamorig:LeftLeg", armature)
    add_armor_plate("Armor_Knee_R",  ( 0.11, -0.10, 0.52), (0.13, 0.08, 0.12), mat_silver, "mixamorig:RightLeg", armature)

bpy.ops.export_scene.fbx(
    filepath=FBX_OUT,
    use_selection=False,
    global_scale=1.0,
    apply_unit_scale=True,
    apply_scale_options='FBX_SCALE_ALL',
    use_mesh_modifiers=True,
    axis_forward='-Z',
    axis_up='Y',
    add_leaf_bones=False,
    armature_nodetype='NULL',
    bake_anim=False
)
print(f"[05C] Exported upgraded mechanical PoliceArmor.fbx -> {FBX_OUT}")
