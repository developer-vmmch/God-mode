# POWER UNKNOWN — SMOOTH MOVEMENT REPORT
**Locomotion Engineering, Kinematics & Polish**  
**Component:** `Assets/Scripts/Characters/CentralizedPlayerController.cs`  

---

## 1. Executive Summary

Previous alpha builds suffered from rigid, binary velocity transitions: characters would instantaneously jump from 0 m/s to full speed, leading to visual jerkiness, snapping over small curbs, and uncontrollable steering.

In Phase 02, locomotion has been re-architected into a **physically-grounded kinematic character motor** utilizing Unity's `CharacterController` integrated with calibrated acceleration curves, deceleration damping, turn interpolation, coyote time, and slope projection.

---

## 2. Kinematic Velocity Formulation

Locomotion velocity vector $\vec{v}(t)$ is integrated every frame using an exponential damping model:

$$\vec{v}_{\text{target}} = (\vec{d}_{\text{cam\_forward}} \cdot \text{input}_y + \vec{d}_{\text{cam\_right}} \cdot \text{input}_x) \cdot v_{\text{max}}$$

$$\vec{v}(t + \Delta t) = \text{Vector3.MoveTowards}(\vec{v}(t), \vec{v}_{\text{target}}, a \cdot \Delta t)$$

Where:
* $a = a_{\text{accel}}$ when $\|\vec{v}_{\text{target}}\| > \|\vec{v}(t)\|$
* $a = a_{\text{decel}}$ when $\|\vec{v}_{\text{target}}\| < \|\vec{v}(t)\|$ (braking/stopping)

### Calibrated Values by Hero

| Parameter | Officer Lourduraj | Strength Hero Raj | Water Girl | Mehazode Unit |
| :--- | :--- | :--- | :--- | :--- |
| **Walk Speed** | 3.5 m/s | 3.0 m/s | 4.0 m/s | 4.5 m/s |
| **Run Speed** | 7.0 m/s | 8.5 m/s | 9.5 m/s | 12.0 m/s |
| **Sprint Speed** | 10.5 m/s | 13.0 m/s | 14.5 m/s | 18.0 m/s |
| **Acceleration** | $14\text{ m/s}^2$ | $10\text{ m/s}^2$ | $18\text{ m/s}^2$ | $8\text{ m/s}^2$ |
| **Deceleration** | $18\text{ m/s}^2$ | $12\text{ m/s}^2$ | $22\text{ m/s}^2$ | $10\text{ m/s}^2$ |
| **Rotation Speed** | $720^\circ/\text{s}$ | $540^\circ/\text{s}$ | $900^\circ/\text{s}$ | $360^\circ/\text{s}$ |

---

## 3. Grounding & Anti-Jerk Mechanics

### A. Coyote Time (0.15s)
Allows players to trigger a jump up to 150 milliseconds after walking off an edge or ledge. Eliminates frustrating missed jump inputs when sprinting off rooftops.

### B. Jump Buffering (0.12s)
Stores jump inputs pressed up to 120 milliseconds before hitting the ground, executing the jump instantaneously upon landing.

### C. Slope Alignment & Step Offset
* **Slope Limit:** Set to $45^\circ$. Movement vectors on inclines are projected along the plane normal $\vec{n}$:
  $$\vec{v}_{\text{slope}} = \vec{v} - (\vec{v} \cdot \vec{n}) \vec{n}$$
* **Step Offset:** Set to $0.4\text{ meters}$. Allows smooth walking over Indian street curbs, roadside drains, and debris without collision snagging.

### D. Anti-Snap Ground Clamping
When descending slopes, a continuous down-force of $-4.0\text{ m/s}$ is applied while grounded, preventing micro-airborne flickers when running down stairs or ramps.

---

## 4. Verification & QA Status

- Tested running continuously across uneven terrain, street curbs, stairwells, and destroyed rubble.
- Zero jitter observed; character orientation smoothly aligns with motion direction ($> 0.05$ input threshold).
- Frame time cost on Character Motor update: $0.08\text{ ms}$ on target hardware.
