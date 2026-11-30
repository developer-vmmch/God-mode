# POWER UNKNOWN — OFFICER LOURDURAJ & MEHAZODE ARCHITECTURE
**Technical & Design Specification**  
**Slot:** Slot 0 (`PlayableCharacterID.OfficerLourduraj`)  
**Script:** `Assets/Scripts/Characters/OfficerMehazodeController.cs`  

---

## 1. Single Slot, Multi-Mode Philosophy

In the original story *Power Unknown: The Intro*, Officer Martin Lourduraj is the tactical anchor of Karaikadu. Rather than treating Mehazode as an unrelated character, **Mehazode is Officer Lourduraj's heavy tactical deployment vehicle/suit**.

This design choice keeps the playable character wheel tight (3 slots), avoids cluttering memory with unnecessary character controllers, and delivers a dynamic progression from on-foot police officer to colossal mech pilot.

---

## 2. The Four Gameplay Modes (`OfficerGameplayMode`)

Toggled in sequence or via context using the `T` key (`WasTransformTriggered`):

```
[ Mode A: Normal Officer ]  ─── T ───►  [ Mode B: Police Armor ]
            ▲                                      │
            │                                      │ T
            T                                      ▼
[ Mode D: Mehazode ]        ◄─── T ───  [ Mode C: Police Vehicle ]
```

### Mode A: Normal Officer
- **Visuals:** Crisp Khaki Tamil Nadu / Puducherry police uniform.
- **Armament:** Standard service pistol (12 rounds, semi-automatic, medium range).
- **Abilities:**
  - `LMB`: Aim and fire service pistol.
  - `E`: Arrest / detain compliant suspects or interact with witnesses.
  - `Left Shift`: Police sprint.
  - `Space`: Jump / vault over waist-high obstacles.

### Mode B: Police Armor (Tactical Riot Gear)
- **Visuals:** Heavy Kevlar vest, ceramic chest inserts, tactical combat helmet with HUD visor, reinforced elbow and knee pads.
- **Armor Buffer:** Adds 250 temporary armor durability absorbing 60% of incoming kinetic bullet damage.
- **Armament:** Submachine gun / shotgun and tactical stun baton.
- **Abilities:**
  - `LMB`: Automatic burst fire.
  - `F`: Shield bash / heavy baton strike causing stagger.

### Mode C: Police Vehicle (Patrol Cruiser)
- **Visuals:** Karaikadu Police Department pursuit sedan with functional LED lightbar, siren, and reinforced bullbar.
- **Abilities:**
  - `W / S`: Throttle and brake/reverse.
  - `A / D`: Steering.
  - `Space`: Handbrake / drift around sharp street corners.
  - `H`: Toggle emergency siren and flashing lights.
  - `G` or `T`: Exit vehicle back to foot officer.

### Mode D: Mehazode (Titan Defense Combat Mech)
- **Visuals:** 15-meter tall bipedal titan defense mech. Heavy industrial silhouette, hydraulic pistons, cockpit blast hatch, twin forearm plasma artillery cannons, and jump-jet rocket thrusters.
- **Vitality:** 1500 HP shield layer. Immune to small arms and light explosive damage.
- **Onboard AI (Kevin AI):**
  - **Tactical Scan (`RMB` Hold):** Activates holographic radar sweep highlighting enemy weak points, structural stress points in buildings, and civilian evacuation corridors.
  - **Audio Feeds:** Real-time tactical status reports ("Shields at 70%", "Titan signature detected").
- **Weapons & Thrusters:**
  - `LMB`: Dual plasma cannon bombardment (area of effect explosive destruction).
  - `Space` (Hold): Rocket thruster vertical lift (allows leaping over Karaikadu multi-story buildings).
  - `Q`: Heavy missile barrage targeting marked hostiles.

---

## 3. Transition Kinematics & Polish

- **Transform Cooldown:** 2.0s between mode switches to prevent input spam.
- **Audio Feedback:** Distinct hydraulic hiss and servo whine during Mehazode deployment, tactical radio beep for armor, engine ignition for cruiser.
- **Camera Transition:**
  - Modes A & B: Standard third-person over-the-shoulder (FOV 60°, Distance 2.8m).
  - Mode C: Cinematic vehicle pursuit camera (FOV 65°, Distance 6.0m).
  - Mode D: Heavy mech framing camera (FOV 75°, Distance 14.0m, pitch offset +2.5m).
