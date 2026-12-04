# render_character_preview.py — POWER UNKNOWN V0.4.0 (Phase 03)
# CSVS IT Tech — Bright Neutral Daylight Studio Multi-Angle Renderer

import bpy
import os
import math
import sys

def render_views(blend_file, char_name, out_dir):
    bpy.ops.wm.open_mainfile(filepath=blend_file)
    scene = bpy.context.scene
    scene.render.engine = 'BLENDER_EEVEE_NEXT' if hasattr(bpy.types, 'RenderEngine') else 'BLENDER_EEVEE'
    scene.render.resolution_x = 1024
    scene.render.resolution_y = 1024
    scene.render.film_transparent = False

    # Bright Neutral Daylight World Background
    if not scene.world:
        scene.world = bpy.data.worlds.new("StudioWorld")
    scene.world.use_nodes = True
    bg = scene.world.node_tree.nodes.get("Background")
    if bg:
        bg.inputs['Color'].default_value = (0.72, 0.76, 0.82, 1.0) # Clean neutral sky grey
        bg.inputs['Strength'].default_value = 1.4

    # Remove existing cameras and lights
    for obj in list(bpy.data.objects):
        if obj.type in ['CAMERA', 'LIGHT']:
            bpy.data.objects.remove(obj, do_unlink=True)

    # Studio Ground Disc for contact shadows
    bpy.ops.mesh.primitive_cylinder_add(vertices=64, radius=2.5, depth=0.05, location=(0, 0, -0.025))
    ground = bpy.context.active_object
    ground.name = "StudioGround"
    mat_g = bpy.data.materials.new("M_StudioGround")
    mat_g.use_nodes = True
    mat_g.node_tree.nodes.get("Principled BSDF").inputs['Base Color'].default_value = (0.45, 0.47, 0.50, 1.0)
    ground.data.materials.append(mat_g)

    # 3-Point Studio Lighting
    # 1. Key Light (Front-Right Sun)
    bpy.ops.object.light_add(type='SUN', location=(4, -5, 6), rotation=(math.radians(55), 0, math.radians(-35)))
    key = bpy.context.active_object
    key.data.energy = 3.5
    key.data.color = (1.0, 0.98, 0.94)

    # 2. Fill Light (Front-Left Area)
    bpy.ops.object.light_add(type='AREA', location=(-3.5, -3.5, 2.5), rotation=(math.radians(65), 0, math.radians(45)))
    fill = bpy.context.active_object
    fill.data.energy = 250.0
    fill.data.size = 3.0
    fill.data.color = (0.85, 0.92, 1.0)

    # 3. Rim Light (Back Area)
    bpy.ops.object.light_add(type='AREA', location=(0, 3.5, 2.8), rotation=(math.radians(-65), 0, 0))
    rim = bpy.context.active_object
    rim.data.energy = 300.0
    rim.data.size = 2.5

    # Camera
    bpy.ops.object.camera_add(location=(0, -2.8, 1.0))
    cam = bpy.context.active_object
    scene.camera = cam

    os.makedirs(out_dir, exist_ok=True)

    # View 1: Front
    cam.location = (0, -2.7, 1.0)
    cam.rotation_euler = (math.radians(88), 0, 0)
    scene.render.filepath = os.path.join(out_dir, f"{char_name}_front.png")
    bpy.ops.render.render(write_still=True)

    # View 2: Side
    cam.location = (2.7, 0, 1.0)
    cam.rotation_euler = (math.radians(88), 0, math.radians(90))
    scene.render.filepath = os.path.join(out_dir, f"{char_name}_side.png")
    bpy.ops.render.render(write_still=True)

    # View 3: Back
    cam.location = (0, 2.7, 1.0)
    cam.rotation_euler = (math.radians(92), 0, math.radians(180))
    scene.render.filepath = os.path.join(out_dir, f"{char_name}_back.png")
    bpy.ops.render.render(write_still=True)

    # View 4: Close-Up
    cam.location = (0, -1.1, 1.52)
    cam.rotation_euler = (math.radians(85), 0, 0)
    scene.render.filepath = os.path.join(out_dir, f"{char_name}_closeup.png")
    bpy.ops.render.render(write_still=True)

    print(f"Studio renders complete for {char_name}")

if __name__ == "__main__":
    blend = sys.argv[-2]
    name = sys.argv[-1]
    out = r"D:\Development\CSVS-GodMode\UnityProject\Assets\Art\Screenshots"
    render_views(blend, name, out)
