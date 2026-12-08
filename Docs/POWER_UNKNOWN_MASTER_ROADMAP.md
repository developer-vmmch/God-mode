# POWER UNKNOWN — 20-PHASE MASTER DEVELOPMENT ROADMAP

**Document ID:** PU-DOC-001  
**Project:** POWER UNKNOWN  
**Studio:** CSVS IT Tech  
**Setting:** Karaikadu  
**Status:** Approved Project Master Plan  
**Target Platform:** Windows PC x64  
**Date:** November 30, 2026  

---

## 1. Executive Vision & Scope

**POWER UNKNOWN** is an original, story-driven, third-person open-world action-adventure game set in the coastal city of **Karaikadu**. Players command an extraordinary individual navigating grounded regional urban conflicts, supernatural awakenings, and cinematic environmental encounters.

The development lifecycle is divided into **20 discrete, sequentially validated phases**. Each phase has strict entry criteria, measurable technical deliverables, quality gates, and founder sign-offs.

---

## 2. Master Phase Overview

```
PHASE 01: Project Security, Recovery & Rebranding (COMPLETED)
   │
   ▼
PHASE 02: Comic-Based 3-Character Gameplay, Smooth Controls & Zero-Cost Pipeline (COMPLETED)
   │
   ▼
PHASE 03: Realistic Character Production, Skeletal Rigging & Smooth Animation Foundation (COMPLETED)
   │
   ▼
PHASE 04: Genuine Skeletal Animations, Movement, Smooth Controls & Prefabs (IN PROGRESS - RUNTIME PENDING UNITY LICENSE)
   │
   ▼
PHASE 05C–05G: Police Armor, VMM-112 Cruiser, Mehazode PZ-01 & Kevin AI (IMPLEMENTED — PENDING FOUNDER VISUAL REVIEW)
   │
   ▼
PHASE 04: Art Direction, Visual Standards & Shader Foundation
   │
   ▼
PHASE 05: Main Character High-Fidelity 3D Model & Topology
   │
   ▼
PHASE 06 / 06.2: Integrated Karaikadu Gameplay, Main Menu, Tutorial, Opponents, Physics & Graphics (06.2A–06.2H IMPLEMENTED — PENDING FOUNDER VISUAL REVIEW)
   │
   ▼
PHASE 07: 500m × 500m Open-World Karaikadu, Chunk Streaming, Modular Districts, Traffic & Pedestrians (07A–07J IMPLEMENTED — PENDING FOUNDER VISUAL REVIEW)
   │
   ▼
PHASE 07.1: Real Karaikal-Inspired 2km × 2km Open World, Offline GIS, 3-Theme World Map, Circular Minimap & A* GPS (07.1A–07.1J IMPLEMENTED — PENDING FOUNDER VISUAL REVIEW)
   │
   ▼
PHASE 07.2: Real Karaikal OSM Import, UTM Zone 44N Projection, Street-Level GPS & Save Migration (07.2A–07.2J & 07.2R RECOVERY IMPLEMENTED — PENDING FOUNDER VISUAL REVIEW)
   │
   ▼
PHASE 08: Karaikadu Living City, Offline NPC Intelligence, Interactive Portals & Weather (08A–08L IMPLEMENTED — PENDING FOUNDER VISUAL REVIEW)
   │
   ▼
PHASE 09: Advanced Physics, Physical Materials, Ocean Buoyancy & Controlled Destruction (09A–09L IMPLEMENTED — PENDING FOUNDER VISUAL REVIEW)
   │
   ▼
PHASE 10: First High-Quality Playable District (Vertical Slice)
   │
   ▼
PHASE 11: Authentic Indian Vehicles & Advanced Driving Physics
   │
   ▼
PHASE 12: Living City Pedestrian & Traffic AI Simulation
   │
   ▼
PHASE 13: Supernatural Power Mechanics & Ability Evolution
   │
   ▼
PHASE 14: Dynamic Combat, Impact Physics & Building Destruction
   │
   ▼
PHASE 15: Story Missions, Quest State Machine & Objectives
   │
   ▼
PHASE 16: In-Engine Cinematic Cutscenes & Narrative Pacing
   │
   ▼
PHASE 17: Adaptive Audio Architecture, Sound Effects & Music
   │
   ▼
PHASE 18: User Interface, Settings, Accessibility & Save System
   │
   ▼
PHASE 19: Hardware Optimization (Core i3 / UHD 630) & QA Hardening
   │
   ▼
PHASE 20: Release Candidate, Gold Master & Founder Acceptance
```

---

## 3. Detailed Phase Breakdown

### Phase 01: Project Security, Recovery & Rebranding
- **Status:** **COMPLETED** (Active Verification)
- **Objective:** Establish an uncompromised development foundation, audit Git and repository security, execute clean-clone recovery, transition user-facing identity to *POWER UNKNOWN* and *Karaikadu*, and define quality standards.
- **Key Deliverables:** Clean clone verification, branch `develop/v0.4.0`, ProjectSettings rebranding, security audit report, current system audit.

### Phase 02: Comic-Based 3-Character Gameplay, Smooth Controls & Zero-Cost Pipeline
- **Status:** **COMPLETED** (Milestone: `checkpoint-phase02`)
- **Objective:** Implement 3-character switching wheel (Officer Lourduraj & Mehazode, Strength Hero Raj, Water Girl), centralize input architecture with context switching and diagonal normalization, deliver smooth kinematic locomotion, and establish the zero-cost comic cutscene pipeline.
- **Key Deliverables:** `GameInputManager.cs`, `CharacterSwitchManager.cs`, `CharacterSelectionWheel.cs`, `OfficerMehazodeController.cs`, `StrengthHeroRajController.cs`, `WaterGirlController.cs`, `CentralizedPlayerController.cs`, `CinematicManager.cs`, and automated test suite `Phase02CharacterTests.cs`.
- **Exit Gate:** All tests passing, private comic source secured in private vault, 100% zero-cost compliance verified.

### Phase 03: Gameplay Reference Research
- **Status:** **PLANNED**
- **Objective:** Formalize architectural takeaways from AAA benchmarks (GTA SA/V/VI, Watch Dogs: Legion, RDR2, Spider-Man, Prototype) and open-source engines (Godot, LibGDX, Cocos2d-x) into C# architectural specs.

### Phase 04: Art Direction, Visual Standards & Shader Foundation
- **Status:** **PLANNED**
- **Objective:** Define color palettes, lighting keys for Karaikadu (tropical coastal overcast, golden hour, neon night), PBR material standards, and URP post-processing volume profiles.

### Phase 05: Main Character High-Fidelity 3D Model & Topology
- **Status:** **PLANNED**
- **Objective:** Transition from procedural primitive character meshes to a professionally sculpted, retopologized humanoid character in Blender 4.5 with clean edge loops for facial and limb deformation.

### Phase 06: Skeletal Rigging, Skinning & Locomotion Animation
- **Status:** **PLANNED**
- **Objective:** Author full humanoid armature with standard bone conventions, weight-paint vertex groups, configure Unity Humanoid Animator Controller, and implement 8-way directional walk/run/sprint blend trees.

### Phase 07: Professional Third-Person Camera & Targeting System
- **Status:** **PLANNED**
- **Objective:** Upgrade camera system with kinematic pitch/yaw lag, dynamic shoulder swap, obstacle sphere-casting, lock-on targeting, and narrative cinematic framing.

### Phase 08: Karaikadu World Design, Fictional Districts & Layout
- **Status:** **PLANNED**
- **Objective:** Establish the fictional master map of Karaikadu: Old Colonial Quarter, Fisherman's Wharf, Commercial Bazaar, Port Industrial Zone, and Temple Enclave.

### Phase 09: Modular Architectural Kits & Environmental Dressing
- **Status:** **PLANNED**
- **Objective:** Build reusable modular building kits in Blender (ground floor shops, upper residential flats, rooftops, compound walls) with authentic coastal South Indian architectural details.

### Phase 10: First High-Quality Playable District (Vertical Slice)
- **Status:** **PLANNED**
- **Objective:** Assemble a single, ultra-polished 400m x 400m playable urban sector with finished lighting, clutter, roads, functional vehicles, and test gameplay.

### Phase 11: Authentic Indian Vehicles & Advanced Driving Physics
- **Status:** **PLANNED**
- **Objective:** Upgrade vehicle physics with genuine suspension travel, Ackerman steering geometry, tire slip friction curves, engine torque curves, and damage deformations for auto-rickshaws, bikes, and sedans.

### Phase 12: Living City Pedestrian & Traffic AI Simulation
- **Status:** **PLANNED**
- **Objective:** Replace capsule primitives with rigged pedestrian characters, obstacle-avoiding NavMesh agents, ambient vendor routines, and traffic spline controllers with intersection logic.

### Phase 13: Supernatural Power Mechanics & Ability Evolution
- **Status:** **PLANNED**
- **Objective:** Integrate narrative-aligned supernatural abilities (Kinetic shockwave, telekinetic levitation, hyper-velocity flight, energy tethering) with responsive VFX and screen shake.

### Phase 14: Dynamic Combat, Impact Physics & Building Destruction
- **Status:** **PLANNED**
- **Objective:** Implement melee combo chains, enemy reaction hit-boxes, physics ragdolls, and structured Voronoi fracture mechanics for destructible buildings and barriers.

### Phase 15: Story Missions, Quest State Machine & Objectives
- **Status:** **PLANNED**
- **Objective:** Build robust JSON/ScriptableObject mission framework with branching dialogue, dynamic waypoints, failure/success conditions, and save-game checkpoints.

### Phase 16: In-Engine Cinematic Cutscenes & Narrative Pacing
- **Status:** **PLANNED**
- **Objective:** Author Timeline and Cinemachine camera sequences for intro sequences, mission briefings, and key character story moments.

### Phase 17: Adaptive Audio Architecture, Sound Effects & Music
- **Status:** **PLANNED**
- **Objective:** Integrate complete audio engine with dynamic footsteps on varied surfaces, vehicle engine RPM audio blending, coastal wind ambience, and custom musical score.

### Phase 18: User Interface, Settings, Accessibility & Save System
- **Status:** **PLANNED**
- **Objective:** Polish dark-glass UI, full graphical settings (Resolution, VSync, Texture Quality, Shadow Distance), rebindable input controls, and robust multi-slot JSON game save system.

### Phase 19: Hardware Optimization (Core i3 / UHD 630) & QA Hardening
- **Status:** **PLANNED**
- **Objective:** Profile with Unity Profiler, optimize draw calls with GPU instancing, configure occlusion culling, and establish guaranteed 720p 30 FPS stable frame pacing on target budget hardware.

### Phase 20: Release Candidate, Gold Master & Founder Acceptance
- **Status:** **PLANNED**
- **Objective:** Final build validation, zero-crash soak testing, packaging Windows standalone installer, and founder sign-off.

---

## 4. Governance & Phase Acceptance Rules

1. **Sequential Progression:** No phase may begin development until the preceding phase has satisfied all exit criteria.
2. **Founder Authority:** All narrative lore, story missions, and public releases require explicit founder review and approval.
3. **No Placeholders in Production:** Alpha placeholders must be replaced with verified production assets during their designated roadmap phases.
