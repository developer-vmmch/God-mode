# POWER UNKNOWN — ANIMATION ARCHITECTURE
**Humanoid Rigging, Blend Trees & Procedural IK Pipeline**  
**Workflow:** Zero-Cost Rigging & Procedural Animation Engineering  

---

## 1. Overview & Animation Philosophy

To achieve believable human locomotion and heroic combat postures without commercial motion capture studios, **POWER UNKNOWN** utilizes a modular animation architecture built on **Unity 6 Humanoid Avatar rigs**, free community motion libraries (Mixamo, Open-Source Motion Capture Project), and **procedural Inverse Kinematics (IK)** for ground contact.

```
                  [ Base Humanoid Animator ]
                              │
         ┌────────────────────┼────────────────────┐
         ▼                    ▼                    ▼
[ Layer 0: Locomotion ]  [ Layer 1: Combat ]  [ Layer 2: Head/Look ]
- 2D Freeform Blend Tree - Additive Upper Body - Multi-Aim IK
- Speed / Direction param- Punches, Throws, - Ambient eye &
- Walk / Run / Sprint    Elemental blasts      target tracking
```

---

## 2. Locomotion Blend Tree Specification

Layer 0 runs a **2D Freeform Directional Blend Tree** driven by two normalized animator parameters:
* `ForwardSpeed` (Float: $-1.0$ to $+1.0$)
* `TurnAngle` (Float: $-180.0^\circ$ to $+180.0^\circ$)

### Blend States:
1. **Idle Stance:** Character-specific relaxed postures (Officer alert stance, Raj grounded broad stance, Water Girl fluid weight shifts).
2. **Walk Forward / Strafe:** $3.5\text{ m/s}$ with synchronized foot-strike events.
3. **Run Forward / Turn:** $7.0\text{ to } 9.5\text{ m/s}$ with realistic body banking into turns.
4. **Heroic Sprint:** $10.5\text{ to } 14.5\text{ m/s}$ with increased forward torso lean ($15^\circ$) and wider arm pump arcs.
5. **Sudden Stop / Pivot:** Triggered when input magnitude drops sharply or reverses $180^\circ$, applying foot-plant braking animations before settling to idle.

---

## 3. Upper-Body Additive Layers & Weapon Aiming

* **Layer 1 (Upper Body Combat):**
  * Masked to `Spine1` and above.
  * Allows Officer Lourduraj to aim and discharge his service pistol while running, jogging, or taking cover without interrupting lower-body footwork.
  * Enables Water Girl to channel the continuous Hydro Torrent beam in any camera direction while strafing.

* **Layer 2 (Look-At IK):**
  * Uses Unity's built-in `OnAnimatorIK` to subtly orient the character's head and neck toward nearby points of interest (civilians calling for help, hostile targets, incoming vehicles).

---

## 4. Two-Bone Foot IK for Realistic Grounding

Indian urban streets feature unpaved dirt shoulders, curbs, and broken concrete. To prevent feet from floating in air or clipping into road surfaces:

1. Raycasts are cast downward from the left and right foot bones ($0.5\text{ m}$ above foot level).
2. If an uneven surface or curb is detected within $0.4\text{ m}$:
   * The foot bone target position is clamped to the ground hit point plus sole thickness offset.
   * The foot rotation is aligned with the surface normal vector $\vec{n}_{\text{ground}}$.
   * The character's hips height is lowered smoothly by $\min(\Delta h_{\text{left}}, \Delta h_{\text{right}})$ to maintain natural knee flexion.

---

## 5. Free Asset & Zero-Cost Pipeline

* **Base Meshes:** Modeled in Blender 4.5 LTS using low-poly subdivision techniques.
* **Auto-Rigging:** Exported as FBX to Adobe Mixamo (free tier), rigged with standard 65-bone humanoid skeleton, and imported directly into Unity.
* **Cost:** INR 0.
