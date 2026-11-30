# ASSET QUALITY STANDARDS & MODELING SPECIFICATIONS

**Document ID:** PU-DOC-008  
**Project:** POWER UNKNOWN  
**Studio:** CSVS IT Tech  
**Setting:** Karaikadu  
**Target Hardware Baseline:** Intel Core i3-10105T / Intel UHD 630 / 8 GB RAM  
**Date:** November 30, 2026  

---

## 1. Executive Quality Directive

**POWER UNKNOWN** aims for visual believability, atmospheric consistency, and performance stability. To avoid the synthetic "cube-building / capsule-character" appearance common in unfinished prototypes, all production assets must conform to these strict architectural standards.

---

## 2. Character Model & Rigging Standards

### A. Mesh Topology & Poly Count
- **Main Protagonist:**
  - Polygon Budget: 18,000 – 25,000 triangles (LOD0).
  - Edge Flow: Circular facial loops around eyes and mouth; quadruple edge loops around elbows, knees, and shoulders to ensure deformation without volume loss.
  - No disconnected primitive meshes joined into single objects without welding.
- **Pedestrian NPCs:**
  - Polygon Budget: 4,000 – 7,000 triangles (LOD0), 1,500 triangles (LOD1).

### B. Skeletal Armature & Rigging Standards
- **Armature Hierarchy:** Standard humanoid bone naming convention (`Hips`, `Spine`, `Chest`, `Neck`, `Head`, `LeftUpperArm`, `LeftLowerArm`, `LeftHand`, etc.).
- **Bone Limits:** Maximum 64 deform bones for gameplay characters.
- **Skin Weights:** Maximum 4 bone weights per vertex. Zero unweighted vertices. Normalized weights strictly clamped to 1.0.
- **Mecanim Compatibility:** Every rigged character must successfully auto-map to Unity's Mecanim Humanoid Avatar.

---

## 3. Environment & Architectural Standards

### A. Modular Urban Building Kits
- **Grid Snapping:** Modular components built on 0.5m, 1.0m, and 3.0m increments in Blender 4.5.
- **South Indian Regional Identity:**
  - Textured plaster facades with pastel sun-fade (ochre yellow, seafoam green, terracotta, colonial white).
  - Corrugated metal and cement sunshades (*chajjas*).
  - Ground-floor rolling steel shutters (*bazaars*) with shop signs in Tamil and English.
  - Rooftop cylindrical black water storage tanks (*Sintex*), TV satellite dishes, and parapet railings.
- **Geometry Rules:** Beveled corners on visible edges (no razor-sharp 90-degree CG edges). Modeled window frames and door recesses (minimum 8cm depth).

### B. Road & Street Infrastructure
- **3D Curbs & Sidewalks:** Extruded 15cm elevated concrete curbs with drainage slots and yellow/black caution striping.
- **Asphalt Texture Details:** Multi-layer blended asphalt featuring road wear, tire skid marks, and patch repairs.
- **Street Clutter:** 8.5m concrete electrical poles with crossarms, cylindrical transformers, and drooping power cables.

---

## 4. Vehicle Standards

| Vehicle Class | Polygon Budget | Physics Rigging Requirements |
|---|---|---|
| **Auto-Rickshaw** | 8,000 – 12,000 tris | 3 wheels, steer fork, steer handlebar, driver cabin, passenger bench, roll-down canvas flaps. |
| **Motorcycle (150cc/350cc)** | 7,000 – 10,000 tris | Dual spoked wheels, front fork assembly, handlebar, drive chain, exhaust pipe, kickstand. |
| **Ambassador Sedan Taxi** | 10,000 – 15,000 tris | 4 wheels, opening doors, chrome front grill, yellow/black taxi livery, bumper guards. |
| **Transit Bus** | 12,000 – 18,000 tris | Dual rear axles, passenger seating, luggage roof rack, destination signage. |

---

## 5. PBR Material & Texture Specifications

- **Workflow:** Metallic-Roughness PBR (Unity URP Lit Standard).
- **Texture Packing Format:**
  - Texture 01 (`_BaseMap`): RGB = Albedo Color, A = Transparency/Alpha.
  - Texture 02 (`_BumpMap`): Tangent-space Normal Map.
  - Texture 03 (`_MetallicGlossMap`): R = Metallic, G = Ambient Occlusion, B = Detail Mask, A = Smoothness.
- **Resolution Budgets:**
  - Hero Character: 2048 x 2048.
  - Main Vehicles: 2048 x 2048.
  - Modular Building Kits: 2048 x 2048 (shared atlas for multiple facade pieces).
  - Street Props: 1024 x 1024 or 512 x 512.
- **Texel Density:** Unified 512 pixels per meter for urban ground level.
