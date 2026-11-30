# OPEN-SOURCE ARCHITECTURAL RESEARCH REGISTER

**Document ID:** PU-DOC-007  
**Project:** POWER UNKNOWN  
**Studio:** CSVS IT Tech  
**Setting:** Karaikadu  
**Research Scope:** Architectural analysis of Godot, LibGDX, Cocos2d-x, and REA-games  
**Date:** November 30, 2026  

---

## 1. Executive Summary

In accordance with Section F of Phase 01, the development team has conducted an architectural research review of prominent open-source game engines and analysis repositories. The objective is to extract proven patterns in scene management, memory optimization, physics decoupling, input event handling, and deterministic testing to elevate **POWER UNKNOWN** while maintaining Unity as the canonical engine.

All reviewed repositories were examined strictly for architectural patterns and design methodologies under their respective permissive licenses (MIT and Apache 2.0). Zero external source code has been directly pasted or duplicated.

---

## 2. Research Repository Register

### A. Godot Engine (`godotengine/godot`)
- **License:** MIT License
- **Key Architectural Findings:**
  1. **Server-Based Decoupling:** Godot decouples rendering (`RenderingServer`), physics (`PhysicsServer3D`), and audio (`AudioServer`) into dedicated lightweight subsystems. C# gameplay code interacts via lightweight identifiers (RIDs) rather than heavy object wrappers.
  2. **Memory Efficiency via CowData:** High-performance contiguous memory buffers with copy-on-write semantics prevent heap fragmentation during massive entity transformations.
  3. **Resource Caching & Background Streaming:** `ResourceLoader` handles asynchronous thread loading and reference-counted caching, preventing frame hitches when instantiating urban assets.
  4. **Input Event Pump:** Action-based input mapping where physical inputs are abstracted into gameplay action strings with deadzone normalization.
- **Application to POWER UNKNOWN:** Informing our `KaraikalWorldStreamer.cs` to adopt asynchronous thread-pooled asset instantiation and RID-style lightweight pooling.

### B. LibGDX Framework (`libgdx/libgdx`)
- **License:** Apache License 2.0
- **Key Architectural Findings:**
  1. **Ashley Entity Component System (ECS):** High-throughput data-oriented entity iteration. Components are pure data structs, and systems operate linearly over packed memory arrays.
  2. **Zero-Garbage Object Pooling (`Pool<T>` & `Pools`):** Rigorous zero-allocation philosophy during the render loop. Pools provide reflection-free object resets, preventing GC latency spikes on low-memory hardware.
  3. **Spatial Partitioning (`SpatialHashGrid`):** Fast spatial lookup for broadphase collision detection and threat queries without heavy scene-graph traversals.
- **Application to POWER UNKNOWN:** Upgrading `DebrisPoolManager.cs` and `ThreatResponseManager.cs` to use pre-allocated, zero-garbage object arrays suited for 8 GB RAM constraints.

### C. Cocos2d-x Engine (`cocos2d/cocos2d-x`)
- **License:** MIT License
- **Key Architectural Findings:**
  1. **Finite Action Sequences (`ActionInterval`):** Procedural animation and tweening pipelines where camera moves, visual fades, and scale bounces are structured as composable action sequences.
  2. **Custom Memory Autorelease Pools:** Explicit frame-scoped allocation cleanups preventing dangling references.
  3. **Automatic Draw Call Batching:** Grouping draw calls sharing material parameters into single GPU batch draw instructions.
- **Application to POWER UNKNOWN:** Applying GPU Instancing across modular building kits, roadside props, and utility poles to minimize draw calls on Intel UHD Graphics 630.

### D. REA Analysis Framework (`erkamyaman/rea-games`)
- **License:** Permitted Research / Analysis Framework
- **Key Architectural Findings:**
  1. **Non-Invasive Observability:** Tracking game state transitions, physics anomalies, and memory footprints via telemetry hooks without altering underlying gameplay code.
  2. **Deterministic Replay Capture:** Recording input frame streams to reproduce physics edge cases and collision clipping in isolated test harnesses.
- **Application to POWER UNKNOWN:** Guiding automated verification scripts (`VerificationRunner.cs`) and telemetry validation for vehicle handling and camera lag.

---

## 3. Technology Evaluation: Engine Selection

A technical assessment was conducted regarding whether to retain Unity 6 or migrate to an open-source engine:
- **Conclusion:** **Retain Unity 6.0 LTS (6000.0.84f1) as the Primary Engine.**
- **Rationale:**
  1. Existing consolidated gameplay code (`SuperheroFlightController`, `VehiclePhysicsController`, `HUDController`, `ChaosSystem`) is mature and validated in C#.
  2. Unity's Universal Render Pipeline (URP 17.0.3) provides mature cross-platform shader optimization for low-end Intel UHD 630 up to high-end discrete GPUs.
  3. Seamless FBX asset pipeline from Blender 4.5.
  4. Migration would introduce massive schedule delays without compensatory gameplay advantages.
