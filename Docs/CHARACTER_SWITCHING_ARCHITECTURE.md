# POWER UNKNOWN — CHARACTER SWITCHING ARCHITECTURE
**Technical Architecture Document**  
**Component:** Multi-Character Transition & State Synchronization System  
**Engine:** Unity 6 LTS (URP 17.0.3)  

---

## 1. Architectural Overview

The character switching system in **POWER UNKNOWN** replicates the high-responsiveness and cinematic presentation of GTA V's multi-protagonist mechanic while maintaining zero garbage-collection allocations per frame and zero state desynchronization.

```
       [ PLAYER INPUT: Hold Left Alt / Key 1-3 ]
                         │
                         ▼
          [ CharacterSelectionWheel.cs ]
       (Time.timeScale -> 0.2, Context -> Wheel)
                         │
          [ Player Chooses Slice & Releases ]
                         │
                         ▼
           [ CharacterSwitchManager.cs ]
        ┌────────────────┼────────────────┐
        │                │                │
        ▼                ▼                ▼
[ Cache State ]   [ Handoff Camera ]   [ Wake New Hero ]
- Health/Energy   - Position lerp      - Controller enabled
- Position/Rot    - Target bind        - Enable input
- Mode state      - Smooth blend       - Disable Standby AI
```

---

## 2. Core Components

### 1. `CharacterSwitchManager.cs` (Singleton Coordinator)
- **Role:** Central authority for active player character identity, input delegation, and camera ownership.
- **Workflow:**
  1. Validates requested `PlayableCharacterID`.
  2. If switching to already active character, closes wheel without disruption.
  3. Deactivates player input controller and physics motor on the outgoing character.
  4. Activates `CharacterAIController` on outgoing character to enforce realistic ambient standby (arms relaxed, observing vicinity).
  5. Caches outgoing character's exact world transform, health, energy, and durability metrics in `CharacterRuntimeState`.
  6. Wakes up the target character's `CentralizedPlayerController` and hero-specific ability scripts (`OfficerMehazodeController`, `StrengthHeroRajController`, or `WaterGirlController`).
  7. Retargets the active third-person Cinemachine / Virtual Camera to follow the new hero's root transform.
  8. Broadcasts `OnCharacterSwitched(PlayableCharacterID)` event to update HUD telemetry.

### 2. `CharacterSelectionWheel.cs` (UI Radial Interface)
- **Time Dilation:** Scales `Time.timeScale` to `0.2f` upon holding `Left Alt`, providing a tactical bullet-time window. Audio low-pass filters can be attached to this state.
- **Radial Trigonometry:**
  - Converts screen-space mouse delta or gamepad right stick to an angle $\theta \in [0^\circ, 360^\circ)$.
  - 3 characters correspond to three $120^\circ$ sectors:
    - **Sector 0 (Top / Slot 0):** Officer Lourduraj & Mehazode ($30^\circ$ to $150^\circ$)
    - **Sector 1 (Bottom Right / Slot 1):** Strength Hero Raj ($270^\circ$ to $30^\circ$)
    - **Sector 2 (Bottom Left / Slot 2):** Water Girl ($150^\circ$ to $270^\circ$)
- **Visual Feedback:** Highlights active sector, displays character portrait, current health/energy bars, and active gameplay mode.
- **Commit Trigger:** Releasing `Left Alt` immediately restores `Time.timeScale = 1.0f`, hides the canvas, and requests the switch via `CharacterSwitchManager.Instance.SwitchToCharacter(selectedID)`.

### 3. Direct Hotkey Switching
- Pressing `1`, `2`, or `3` performs an instantaneous direct switch without opening the radial wheel, optimal for fast-paced combat encounters.

---

## 3. State Preservation & Continuity

State persistence is managed strictly via `CharacterRuntimeState.cs`. Unlike naive implementations that destroy and reinstantiate characters, **POWER UNKNOWN** preserves character instances in the scene hierarchy or pools them, ensuring:
- **No HP/Energy Reset:** An injured hero remains injured when switched away and back.
- **Position Persistence:** A hero left standing at Karaikadu Port remains there until called or moved.
- **Durability Tracking:** Officer Lourduraj's Mehazode armor integrity (1500 max) is preserved across switches.

---

## 4. Performance & Memory Guarantee

- **Zero Per-Frame Allocations:** Radial calculations reuse pre-allocated `Vector2` buffers and cached math variables.
- **No Reflection / LINQ:** Array lookups are indexed by `(int)PlayableCharacterID`.
- **Target Frame Time:** Character switch transition consumes $< 0.15\text{ ms}$ on the baseline Intel Core i3-10105T.
