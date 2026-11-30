# POWER UNKNOWN — OFFICIAL PROJECT CHARTER

**Document ID:** PU-DOC-002  
**Studio:** CSVS IT Tech  
**Lead Architect & Founder:** Martin Lourduraj  
**Official Game Title:** POWER UNKNOWN  
**Official Game World:** Karaikadu  
**Target Platform:** Windows PC x64  
**Date of Ratification:** November 30, 2026  

---

## 1. Project Purpose & Mandate

The purpose of this Project Charter is to officially establish **POWER UNKNOWN** as the canonical commercial game project of **CSVS IT Tech**, transitioning from the preliminary V0.3.0 technical prototype previously titled *CSVS GOD MODE — CITY OF CHAOS*.

POWER UNKNOWN is an original, visually grounded, story-driven, third-person open-world action-adventure game set in the coastal world of **Karaikadu**. The game merges relatable regional atmospheric storytelling with high-impact superhuman abilities, physics-driven environmental interaction, and authentic coastal vehicular simulation.

---

## 2. Creative Vision & Benchmarks

### Primary Benchmark References
To ensure commercial-grade quality, the development team studies observable mechanics and techniques from premier industry titles:
- **Grand Theft Auto: San Andreas & GTA V / VI:** Street-level regional identity, pedestrian density, dynamic driving physics, and open-world immersion.
- **Watch Dogs: Legion:** Urban procedural variation, modern UI elegance, and seamless character locomotion.
- **Red Dead Redemption 2:** Environmental atmosphere, natural lighting, animation weight, and cinematic pacing.
- **Marvel's Spider-Man & Prototype:** Fluid 3D momentum, hyper-velocity locomotion, and physical impact responsiveness.

### Strict Intellectual Property Boundaries
- **Originality Guarantee:** POWER UNKNOWN contains zero copied proprietary assets, models, meshes, source code, characters, audio recordings, or brand trademarks from external studios.
- **Narrative Sovereignty:** The official storyline, character backgrounds, and mission progression are directed exclusively by the founder (Martin Lourduraj). No unauthorized story missions or plot lines may be invented.
- **Fictional Setting:** While inspired by coastal South Indian architecture, **Karaikadu** is an original fictional municipality designed specifically for gameplay balance and narrative freedom.

---

## 3. Technical Foundation & Target Hardware

| Specification | Project Baseline |
|---|---|
| **Game Engine** | Unity 6.0 LTS (Version `6000.0.84f1`) |
| **Render Pipeline** | Universal Render Pipeline (URP 17.0.3), Forward+ Renderer |
| **Scripting Standard** | C# .NET Standard 2.1 |
| **3D Asset Creation** | Blender 4.5.16 LTS (`bpy` headless automation pipeline) |
| **Asset Storage** | Git LFS v3.8.1 |
| **Target OS** | Windows 10 / 11 (x64) |
| **Minimum Hardware Target** | Intel Core i3-10105T, Intel UHD Graphics 630, 8 GB RAM |
| **Performance Target (Low)** | 1280x720 (720p), 30 FPS, stable frame pacing |
| **High / Ultra Target** | 1080p / 1440p 60 FPS (discrete GPU) |

---

## 4. Repository & Branching Strategy

- **Repository:** `https://github.com/developer-vmmch/God-mode`
- **Visibility:** Recommended **Private** (to protect unpublished IP, lore, and source code).
- **Master Branch (`master`):** Stable production branch. Only receives verified, QA-tested, and founder-approved milestone merges.
- **Active Development Branch (`develop/v0.4.0`):** Daily development and integration branch.
- **Checkpoints:** Immutable Git tags (e.g., `checkpoint-v022`, `v0.3.0-alpha`, `checkpoint-phase01`).

---

## 5. Project Governance & Communication

- **Founder Role:** Creative direction, storyline authoring, world lore validation, and milestone acceptance.
- **Development Team:** Architecture, engine programming, Blender technical art, performance optimization, and quality assurance.
- **Quality Standard:** Complete honesty in reporting. Alpha placeholders, unrigged meshes, or missing features must be documented as such without exaggeration.
