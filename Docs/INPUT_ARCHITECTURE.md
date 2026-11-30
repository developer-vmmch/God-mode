# POWER UNKNOWN — INPUT ARCHITECTURE SPECIFICATION
**Technical Reference & Control Mapping**  
**Component:** `Assets/Scripts/Core/GameInputManager.cs`  
**API:** Unity New Input System (Package `com.unity.inputsystem` v1.11.2)  

---

## 1. Overview & Design Principles

The input architecture in **POWER UNKNOWN** replaces ad-hoc `Input.GetKey` calls with a unified, state-driven `GameInputManager`.

Key engineering principles:
1. **Context-Driven State Isolation:** Input states are strictly categorized to avoid key collision (e.g. driving a vehicle never triggers superhero ground slams).
2. **Deterministic Input Locking:** Cutscenes and menus completely lock character motor and camera look inputs at the engine root.
3. **Strict Diagonal Normalization:** Directional inputs are clamped to unit vector length ($\le 1.0$), eliminating diagonal acceleration exploits.
4. **Zero-Latency Gamepad Parity:** Full dual-stick, deadzone-filtered controller support alongside keyboard and mouse.

---

## 2. Input Context State Machine

```
              ┌───────────────┐
              │     MENU      │ ◄── Escape / Start
              └───────┬───────┘
                      │ (Resume)
                      ▼
 ┌──────────► [ GAMEPLAY (On Foot) ] ◄──────────┐
 │                    │                         │
 │ Exit (G/T)         │ Hold Left Alt           │ Exit (T)
 ▼                    ▼                         ▼
[ VEHICLE ]   [ CHARACTER WHEEL ]         [ MEHAZODE ]
                      │
                      │ (Trigger Story Sequence)
                      ▼
                 [ CUTSCENE ]
```

| Context | Movement Allowed | Camera Look Allowed | Ability Triggers | Special Behavior |
| :--- | :--- | :--- | :--- | :--- |
| **Gameplay** | Yes (Walk/Sprint/Jump) | Yes (Free Orbit) | Yes (Combat / Powers) | Standard third-person control |
| **Vehicle** | Steer & Throttle only | Yes (Vehicle Orbit) | Horn, Handbrake | Physics-driven vehicle motor |
| **CharacterWheel**| No (Locked to Zero) | No (Locked to Zero) | Wheel Selection only | Time dilation (`Time.timeScale = 0.2`) |
| **Mehazode** | Mech Walking / Thrusters | Yes (Elevated Pitch) | Plasma Cannon, Radar Scan | Hydraulic inertia and screen shake |
| **Cutscene** | No (Locked to Zero) | No (Locked to Zero) | Skip Cutscene only | Subtitle tracking & camera timeline |
| **Menu** | No (Locked to Zero) | No (Locked to Zero) | UI Navigation only | Mouse cursor released & visible |

---

## 3. Comprehensive Control Mappings

| Action | Primary (PC Keyboard & Mouse) | Secondary (Xbox / Generic Gamepad) | PlayStation Gamepad |
| :--- | :--- | :--- | :--- |
| **Move** | W / A / S / D | Left Analog Stick (Deadzone 0.15) | Left Stick |
| **Look Camera** | Mouse Delta | Right Analog Stick | Right Stick |
| **Sprint** | Left Shift | Left Stick Click (L3) | L3 |
| **Jump / Boost** | Space | Button South (A) | Cross (X) |
| **Primary Attack / Shoot** | Mouse Left Click (LMB) | Right Trigger (RT) | R2 |
| **Secondary Action / Guard / Scan** | Mouse Right Click (RMB) | Left Trigger (LT) | L2 |
| **Special Ability 1 (Slam / Freeze)** | Q | Button West (X) | Square |
| **Interact / Grab / Detain** | E | Button North (Y) | Triangle |
| **Super Melee Strike** | F | Right Bumper (RB) | R1 |
| **Enter / Exit Vehicle** | G | Button East (B) | Circle |
| **Transform / Mode Switch** | T | D-Pad Down | D-Pad Down |
| **Character Selection Wheel** | Left Alt (Hold) | D-Pad Down (Hold) | D-Pad Down (Hold) |
| **Direct Switch Hero 0 / 1 / 2** | Keys 1, 2, 3 | D-Pad Left / Up / Right | D-Pad Left / Up / Right |
| **Camera View Toggle** | V | Right Stick Click (R3) | R3 |
| **Map Toggle** | M | View / Back Button | Touchpad / Share |
| **Pause Menu** | Escape | Menu / Start Button | Options |

---

## 4. Input Sanitization & Anti-Exploit Math

```csharp
// Diagonal normalization logic in GameInputManager.cs
if (input.sqrMagnitude > 1f)
{
    input.Normalize();
}
```
This guarantees that character forward velocity ($v_f$) and lateral velocity ($v_r$) satisfy:
$$\sqrt{v_f^2 + v_r^2} \le v_{\text{max}}$$
rather than the unnormalized bug where diagonal movement reached $v_{\text{max}} \times \sqrt{2} \approx 1.414 \cdot v_{\text{max}}$.
