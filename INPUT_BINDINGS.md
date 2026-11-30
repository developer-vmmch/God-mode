# INPUT BINDINGS — POWER UNKNOWN V0.4.0 (Phase 02)
**Studio:** CSVS IT Tech  
**Setting:** Karaikadu  
**Unified Control Architecture:** Keyboard, Mouse & Gamepad  

---

## 1. Character Switching & Context Controls

| Action | Keyboard / Mouse | Gamepad | Description |
| :--- | :--- | :--- | :--- |
| **Character Selection Wheel** | **Left Alt** (Hold) | **D-Pad Down** (Hold) | Slows time to 0.2x and opens 3-character radial selection |
| **Direct Switch to Officer Lourduraj** | **1** | **D-Pad Left** | Instant switch to Slot 0 |
| **Direct Switch to Strength Hero Raj** | **2** | **D-Pad Up** | Instant switch to Slot 1 |
| **Direct Switch to Water Girl** | **3** | **D-Pad Right** | Instant switch to Slot 2 |
| **Officer Mode Cycle / Transform** | **T** | **D-Pad Down** (Tap) | Officer: Normal → Armor → Vehicle → Mehazode |
| **Skip Cutscene** | **Space** / **Enter** | **Button South (A)** | Skips cinematic after 1.0s minimum view time |

---

## 2. Universal On-Foot Controls (All Heroes)

| Action | Keyboard / Mouse | Gamepad | Notes |
| :--- | :--- | :--- | :--- |
| **Move** | W / A / S / D | Left Stick | Normalized diagonal acceleration |
| **Look Camera** | Mouse Delta | Right Stick | Smooth orbit with collision sphere-cast |
| **Sprint** | Left Shift | Left Stick Click (L3) | Speed-dependent FOV expansion |
| **Jump / Vault** | Space | Button South (A) | Includes Coyote Time (0.15s) and Buffer (0.12s) |
| **Camera View Toggle** | V | Right Stick Click (R3) | 1st Person / 3rd Person Shoulder |
| **Map Toggle** | M | View / Back Button | Full Karaikadu district overlay |
| **Pause Menu** | Escape | Menu / Start Button | Locks game input and frees cursor |

---

## 3. Hero-Specific Combat & Abilities

### Slot 0: Officer Lourduraj & Mehazode
* **Normal Officer:**
  * `LMB` / `RT`: Fire Service Pistol.
  * `E` / `Y`: Detain / Arrest compliant suspect or interact with witness.
* **Police Armor:**
  * `LMB` / `RT`: Submachine gun burst fire.
  * `F` / `RB`: Tactical riot shield bash / baton stun.
* **Police Vehicle:**
  * `W / S`: Throttle / Brake & Reverse.
  * `Space`: Handbrake drift.
  * `H`: Emergency siren toggle.
* **Mehazode:**
  * `LMB` / `RT`: Dual plasma cannon bombardment (explosive area damage).
  * `RMB` / `LT` (Hold): Kevin AI holographic tactical scanner (weakpoint analysis).
  * `Space` (Hold): Rocket booster vertical thruster leap.

### Slot 1: Strength Hero Raj
* `LMB` / `F` / `RT`: Heavy kinetic haymaker punch (1500 N physics impulse).
* `Q` / `Button West (X)`: **Seismic Ground Slam** (12m shockwave, car tumble, asphalt fracture).
* `E` / `Button North (Y)`: **Super Heavy Lift & Throw** (Picks up cars, debris; `LMB` hurls at target).
* `RMB` / `LT` (Hold): **Titanium Guard** (Absorbs 85% damage, zero knockback).

### Slot 2: Water Girl (Kavitha)
* `LMB` / `RT` (Hold): **Hydro Torrent** (Continuous high-velocity water jet, pushes mobs, puts out fires).
* `RMB` / `LT` (Hold): **Aquatic Barrier** (Pressurized water dome deflecting bullets and missiles).
* `Q` / `Button West (X)`: **Operation Freeze** (Cryo-wave freezing hostiles and canal water into ice).
* `Left Shift` / `L3`: **Hydro Glide Dash** (Frictionless water glide at 14.5 m/s).

---

## 4. Input Conflict Audit (All Clear)

| Key / Input | Role | Conflicts? |
| :--- | :--- | :--- |
| **Left Alt** | Character Selection Wheel | ✅ None |
| **1, 2, 3** | Direct Character Selection Hotkeys | ✅ None |
| **T** | Officer Mode Transformation | ✅ None |
| **F** | Melee Punch / Shield Bash | ✅ None (decoupled from vehicle interaction) |
| **G** | Vehicle Enter / Exit | ✅ None |
| **Q** | Hero Special Ability 1 (Slam / Freeze) | ✅ None |
| **E** | Interact / Detain / Heavy Grab | ✅ None |
| **V** | Camera Perspective Toggle | ✅ None |
| **LMB** | Primary Attack / Shoot / Throw | ✅ Contextually assigned by active hero |
| **RMB** | Secondary Ability / Guard / Tactical Scan | ✅ Contextually assigned by active hero |
