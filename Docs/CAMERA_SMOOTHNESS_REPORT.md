# POWER UNKNOWN — CAMERA SMOOTHNESS REPORT
**Third-Person Cinematic Camera Architecture & Transition System**  
**API:** Unity Cinemachine 3.1.2 / Custom Spring-Damper Rig  

---

## 1. Overview & Reference Benchmarks

Drawing inspiration from the third-person presentation in **GTA V** and **Watch Dogs: Legion**, the camera in **POWER UNKNOWN** provides fluid situational awareness without inducing motion sickness or clipping into urban geometry.

Key requirements addressed:
1. **Dynamic Framing:** Camera distance and height adjust based on hero mass and scale (from human-scale Officer to 15m Mehazode).
2. **Smooth Target Handoff:** Retargeting between heroes during character switching with spherical lerp damping.
3. **Collision Sphere-Casting:** Zero clipping through building walls, roadside trees, and vehicle hulls.
4. **Speed-Scaled FOV:** Dynamic field-of-view expansion when sprinting or boosting.

---

## 2. Camera Profiles by Context

| Profile | Distance | Height Offset | Base FOV | Sprint FOV | Pitch Limits | Damping Factor |
| :--- | :--- | :--- | :--- | :--- | :--- | :--- |
| **Humanoid On-Foot (Officer, Raj, Water Girl)** | 2.8 m | +1.6 m | 60° | 68° | $-35^\circ \text{ to } +70^\circ$ | 0.08 s |
| **Police Cruiser Vehicle** | 6.5 m | +2.2 m | 65° | 78° | $-15^\circ \text{ to } +45^\circ$ | 0.15 s |
| **Mehazode Heavy Mech** | 14.0 m | +4.5 m | 75° | 85° | $-25^\circ \text{ to } +60^\circ$ | 0.20 s |
| **Character Selection Wheel** | 2.2 m | +1.4 m | 50° | 50° | Locked | 0.05 s |

---

## 3. Anti-Clipping & Collision Resolution

The camera employs a continuous predictive SphereCast from the character's eye socket to the target camera orbital position:

```csharp
RaycastHit hit;
float targetDistance = defaultDistance;
if (Physics.SphereCast(pivotPosition, cameraRadius, cameraDirection, out hit, defaultDistance, obstacleLayerMask))
{
    // Clamp distance with safe buffer
    targetDistance = Mathf.Clamp(hit.distance - collisionBuffer, minDistance, defaultDistance);
}
currentDistance = Mathf.Lerp(currentDistance, targetDistance, Time.deltaTime * collisionDampingSpeed);
```

* **Sphere Radius:** $0.2\text{ meters}$.
* **Collision Buffer:** $0.1\text{ meters}$.
* **Result:** Camera zooms smoothly in toward the character's shoulder when entering tight alleys or doorways, then gently eases back out in open plazas.

---

## 4. Character Switch Camera Transition

When `CharacterSwitchManager.SwitchToCharacter()` executes:
1. The camera maintains its current world-space orientation $\vec{q}_{\text{cam}}$.
2. The focal point smoothly interpolates from the outgoing hero's root to the incoming hero's root over $0.4\text{ seconds}$ using an ease-in-out sinusoidal curve.
3. If the incoming character is beyond $50\text{ meters}$, a cinematic high-altitude orbital sweep (inspired by GTA V's satellite zoom-in) frames Karaikadu before descending seamlessly onto the new hero.
