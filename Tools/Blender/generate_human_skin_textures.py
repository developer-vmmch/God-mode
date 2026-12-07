# generate_human_skin_textures.py — POWER UNKNOWN V0.6.1 (Phase 06.1A A6 / H1)
# CSVS IT Tech — Generates PBR skin diffuse textures & subtle micro-pore normal map
# using Blender + numpy so no character uses flat-color placeholder skin.

import bpy
import numpy as np
import os

OUT_DIR = r"D:\Development\CSVS-GodMode\UnityProject\Assets\Art\Textures\Characters"
os.makedirs(OUT_DIR, exist_ok=True)


def save_rgba_image(name, arr_uint8):
    h, w, _ = arr_uint8.shape
    img = bpy.data.images.new(name, width=w, height=h, alpha=True, float_buffer=False)
    flat = (arr_uint8.astype(np.float32) / 255.0).ravel()
    img.pixels.foreach_set(flat)
    out_path = os.path.join(OUT_DIR, f"{name}.png")
    img.filepath_raw = out_path
    img.file_format = 'PNG'
    img.save()
    bpy.data.images.remove(img)
    print(f"[SkinTex] Saved {out_path} ({w}x{h})")


def make_skin_diffuse(name, base_rgb, seed):
    rng = np.random.default_rng(seed)
    size = 512
    # Multi-scale organic skin variation (no plastic flatness)
    coarse = rng.normal(0.0, 0.018, (64, 64, 1))
    coarse = np.repeat(np.repeat(coarse, 8, axis=0), 8, axis=1)
    fine = rng.normal(0.0, 0.012, (size, size, 1))
    warmth = rng.normal(0.0, 0.008, (size, size, 3))

    base = np.array(base_rgb, dtype=np.float32).reshape(1, 1, 3)
    rgb = np.clip(base + coarse + fine + warmth, 0.02, 0.98)
    alpha = np.ones((size, size, 1), dtype=np.float32)
    rgba = np.concatenate([rgb, alpha], axis=2)
    save_rgba_image(name, (rgba * 255.0).astype(np.uint8))


def make_skin_normal(name="T_Human_Skin_Normal", seed=101):
    rng = np.random.default_rng(seed)
    size = 512
    height = rng.normal(0.0, 0.28, (size, size)).astype(np.float32)
    # Smooth slightly with 4-neighbor average for organic pores
    height = 0.5 * height + 0.125 * (
        np.roll(height, 1, axis=0) + np.roll(height, -1, axis=0) +
        np.roll(height, 1, axis=1) + np.roll(height, -1, axis=1)
    )
    dx = np.roll(height, -1, axis=1) - np.roll(height, 1, axis=1)
    dy = np.roll(height, -1, axis=0) - np.roll(height, 1, axis=0)
    strength = 0.35
    nx = -dx * strength
    ny = -dy * strength
    nz = np.ones_like(nx)
    norm = np.sqrt(nx * nx + ny * ny + nz * nz)
    r = np.clip((nx / norm) * 0.5 + 0.5, 0.0, 1.0)
    g = np.clip((ny / norm) * 0.5 + 0.5, 0.0, 1.0)
    b = np.clip((nz / norm) * 0.5 + 0.5, 0.0, 1.0)
    a = np.ones_like(r)
    rgba = np.stack([r, g, b, a], axis=2)
    save_rgba_image(name, (rgba * 255.0).astype(np.uint8))


# Linear-friendly sRGB base colors matching each hero's MPFB identity
make_skin_diffuse("T_Officer_Skin_Diffuse", (0.58, 0.39, 0.27), seed=11)
make_skin_diffuse("T_Raj_Skin_Diffuse",     (0.56, 0.36, 0.24), seed=22)
make_skin_diffuse("T_WaterGirl_Skin_Diffuse", (0.82, 0.67, 0.58), seed=33)
make_skin_normal("T_Human_Skin_Normal", seed=101)


def make_eye_texture(name, iris_rgb):
    """Generates a 256x256 MPFB-compatible eye texture (centered iris + pupil + sclera)."""
    size = 256
    yy, xx = np.mgrid[0:size, 0:size].astype(np.float32)
    cx = (xx - size * 0.5) / (size * 0.5)
    cy = (yy - size * 0.5) / (size * 0.5)
    r = np.sqrt(cx * cx + cy * cy)

    # Sclera off-white with subtle corner shading
    rgb = np.ones((size, size, 3), dtype=np.float32) * 0.94
    rgb[:, :, 0] *= 0.96
    rgb[:, :, 1] *= 0.94
    rgb[:, :, 2] *= 0.93

    # Limbal ring + Iris + Pupil (MPFB low-poly eye UV maps iris around center r < 0.28)
    iris_mask = r < 0.28
    limbal = (r >= 0.24) & (r < 0.28)
    pupil_mask = r < 0.11

    angle = np.arctan2(cy, cx)
    radial_fiber = 0.85 + 0.15 * np.sin(angle * 28.0) * np.cos(r * 40.0)
    iris_col = np.array(iris_rgb, dtype=np.float32).reshape(1, 1, 3) * radial_fiber[:, :, None]

    rgb[iris_mask] = np.clip(iris_col[iris_mask], 0.0, 1.0)
    rgb[limbal] *= 0.45
    rgb[pupil_mask] = 0.03

    # Subtle corneal specular catchlight dot
    catch = ((cx - 0.08) ** 2 + (cy - 0.08) ** 2) < (0.045 ** 2)
    rgb[catch] = 0.98

    alpha = np.ones((size, size, 1), dtype=np.float32)
    rgba = np.concatenate([rgb, alpha], axis=2)
    save_rgba_image(name, (rgba * 255.0).astype(np.uint8))


make_eye_texture("T_Eye_Brown", (0.28, 0.16, 0.08))
make_eye_texture("T_Eye_Azure", (0.16, 0.56, 0.88))
