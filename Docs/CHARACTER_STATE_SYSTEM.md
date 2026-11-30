# POWER UNKNOWN — CHARACTER STATE SYSTEM
**Technical Specification & Persistence Architecture**  
**Module:** `Assets/Scripts/Characters/CharacterRuntimeState.cs`  

---

## 1. System Overview

The **Character State System** is responsible for managing each playable character's vital statistics, energy pools, durability layers, and spatial coordinates. It guarantees that character state remains persistent throughout the game session, preventing exploits like switching characters to reset health or replenish cooldowns.

---

## 2. State Data Structure

Each hero in the roster maintains a dedicated `CharacterRuntimeState` instance:

```csharp
public class CharacterRuntimeState
{
    // Identification
    public PlayableCharacterID CharacterID;

    // Vital Statistics
    public float CurrentHealth;
    public float MaxHealth;
    public float CurrentEnergy;
    public float MaxEnergy;

    // Durability & Special Layers
    public float PoliceArmorDurability; // Officer Lourduraj Mode B (Max 250)
    public float MehazodeDurability;     // Officer Lourduraj Mode D (Max 1500)
    public bool IsInVehicle;

    // Spatial Memory
    public Vector3 LastPosition;
    public Quaternion LastRotation;
    public Vector3 LastVelocity;

    // Cooldown & Status Effect Timers
    public float PrimaryAbilityCooldownTimer;
    public float UltimateCooldownTimer;
}
```

---

## 3. Stat Matrices by Character

| Stat | Officer Lourduraj (Normal) | Mehazode Unit | Strength Hero Raj | Water Girl |
| :--- | :--- | :--- | :--- | :--- |
| **Base Health** | 100 HP | 1500 Shield HP | 350 HP | 150 HP |
| **Health Regen** | 2 HP/s (after 5s delay) | 0 HP/s (repair station only) | 5 HP/s | 3 HP/s |
| **Base Energy** | 100 EP | 200 EP | 200 EP | 250 EP |
| **Energy Regen** | 10 EP/s | 5 EP/s | 8 EP/s | 15 EP/s |
| **Run Speed** | 7.0 m/s | 12.0 m/s | 8.5 m/s | 9.5 m/s |
| **Sprint Speed** | 10.5 m/s | 18.0 m/s (Boosters) | 13.0 m/s | 14.5 m/s |
| **Mass Profile** | 80 kg | 12,000 kg | 125 kg | 55 kg |

---

## 4. Lifecycle Transitions

```
[ Active In-Game ] ──── Damage Received ───► [ Health Depleted: CurrentHealth = 0 ]
        │                                                     │
        │ Switched Out                                        ▼
        ▼                                           [ Incapacitated State ]
[ Cached in StateManager ]                                    │
  - Position/Rotation recorded                                ▼
  - Ambient Idle enabled                         [ Auto-Switch to Available Hero ]
  - Passive regen runs on timer                  [ Respawn at Karaikadu HQ/Clinic ]
```

### Inactive Character Simulation
When a character is inactive:
- Their health does not regenerate beyond baseline out-of-combat thresholds.
- Cooldown timers continue ticking down in real time.
- If an inactive hero was in a danger zone (e.g. fire hazard), their standby AI automatically navigates them 10 meters away to safe cover.

---

## 5. Persistence & Serialization

In Phase 02, the runtime state is held in-memory within `CharacterSwitchManager`. For Phase 04 (Save/Load & Progression), the data structure maps cleanly to a JSON payload without complex object graph serialization.
