# GAMEPLAY ACCEPTANCE CRITERIA & QA METRICS

**Document ID:** PU-DOC-009  
**Project:** POWER UNKNOWN  
**Studio:** CSVS IT Tech  
**Setting:** Karaikadu  
**Standard:** Objective, Measurable Gameplay Verifications  
**Date:** November 30, 2026  

---

## 1. Executive QA Framework

This document outlines the measurable technical and experiential criteria that every gameplay system in **POWER UNKNOWN** must satisfy before passing milestone QA gates.

---

## 2. Character Movement & Locomotion

| Metric | Target Standard | Verification Method |
|---|---|---|
| **Input Response Latency** | ≤ 50ms from keypress to character velocity change | Automated input timestamp profiling |
| **Grounded Walk Velocity** | 1.8 m/s – 2.2 m/s | Telemetry vector measurement |
| **Grounded Sprint Velocity**| 6.0 m/s – 7.5 m/s | Telemetry vector measurement |
| **Flight Cruising Velocity** | 20.0 m/s (72 km/h) | Flight telemetry UI |
| **Supersonic Boost Velocity**| 95.0 m/s (342 km/h) | Sonic boom FOV and vector tracking |
| **Ground Collision Snapping**| Zero geometry clipping when falling from 200m | Raycast downward verification |
| **Step-Up Height** | Automatically traverse 30cm curbs without jumping | Capsule bottom sphere cast |

---

## 3. Third-Person Camera Behavior

| Metric | Target Standard | Verification Method |
|---|---|---|
| **Obstacle Occlusion** | Sphere-cast zoom inward within 100ms when obstructed | Wall-backing test |
| **Framing Golden Ratio** | Character positioned 20% left/right of center screen | Screen-space bounding box |
| **Pitch Clamping** | Pitch strictly clamped between -75° (look down) and +80° (look up) | Transform Euler angle checks |
| **High-Speed FOV Dilation** | Dynamic expansion from 60° to 85° during supersonic flight | Camera component listener |
| **Camera Jitter** | Zero micro-stutter during rapid direction changes | Frame-time graph smoothness |

---

## 4. Vehicle Dynamics & Driving

| Metric | Target Standard | Verification Method |
|---|---|---|
| **Auto-Rickshaw Top Speed** | 60 km/h (16.6 m/s) | Speedometer telemetry |
| **Tire Traction & Drifting** | Controlled oversteer without infinite rolling or flipping | Steering torque stress test |
| **Center of Mass Stability**| Vehicle recovers upright when dropped from 3m tilt angle | Rigidbody physics rest test |
| **Braking Distance (Auto)** | 60 km/h to 0 km/h within 18 meters | Distance traveled under handbrake |
| **Entry / Exit Animation** | Seamless state handoff between character and vehicle | Driver seat transform attachment |

---

## 5. Destruction & Environmental Interaction

| Metric | Target Standard | Verification Method |
|---|---|---|
| **Debris Body Cap** | Maximum 50 active rigidbodies simultaneously (Low profile) | `DebrisPoolManager` body count |
| **Debris Sleeping Timeout** | Debris pieces freeze and convert to static collider after 4s idle | Velocity threshold monitor |
| **Frame Rate During Collapse**| No drop below 25 FPS on baseline hardware during 3-storey building collapse | In-game profiler frame-time |
| **Collision Cleanup** | Debris recycled to pool when exceeding 150m from player | Object pooling distance check |

---

## 6. Multi-Character Switching & Comic Hero Gates (Phase 02)

| Metric | Target Standard | Verification Method |
|---|---|---|
| **Character Wheel Dilation** | Time.timeScale = 0.20f within 1 frame of holding Left Alt | Time.timeScale assertion |
| **Radial Slice Accuracy** | 3 equidistant 120° sectors mapping deterministically to Slots 0, 1, 2 | Mathematical angle tests |
| **Switch Handoff Latency** | ≤ 150ms from wheel release to new character control acquisition | Frame timestamp logging |
| **State Independence** | Health, energy, and durability metrics isolated across heroes | Unit and runtime state tests |
| **Officer Lourduraj 4-Mode Cycle** | Instantaneous transition between Normal, Armor, Cruiser, and Mehazode | Controller state machine tests |
| **Input Context Isolation** | Zero character movement or camera orbit during Cutscene or Wheel contexts | `GameInputManager` context gate |
| **Zero Garbage Collection** | 0.00 KB GC allocation per frame during character switching and locomotion | Profiler GC allocation tracker |

---

## 7. Performance & Stability Gates

1. **Crash-Free Requirement:** Zero unhandled NullReferenceExceptions, stack overflows, or hard crashes during a 60-minute continuous sandbox free-roam session.
2. **Memory Leak Threshold:** Process Private Working Set must remain stable under 3.5 GB RAM over 30 minutes of gameplay.
3. **Low-Spec Frame Pacing:** Average ≥ 30 FPS at 1280x720 on Intel Core i3-10105T / Intel UHD 630 with 1% low FPS ≥ 22 FPS.
