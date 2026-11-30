# POWER UNKNOWN — STRENGTH HERO RAJ PROFILE
**Character Design & Technical Gameplay Specification**  
**Slot:** Slot 1 (`PlayableCharacterID.StrengthHeroRaj`)  
**Script:** `Assets/Scripts/Characters/StrengthHeroRajController.cs`  

---

## 1. Lore & Narrative Background

* **Full Name:** Arul Raj
* **Age:** 32
* **Origin:** Karaikadu Coastal District (Port Worker / Logistics Supervisor)
* **Mutation Catalyst:** Ground zero exposure to asteroid fragment impact at the Karaikadu maritime container terminal in 2030.
* **Personality:** Stoic, grounded, fiercely protective of working-class neighborhoods and local port laborers. Prefers direct physical solutions over high-tech gadgets.

---

## 2. Visual Design & Aesthetics

* **Physique:** Heavyweight brawler, 6'2", wide triangular torso, dense forearms, grounded center of mass.
* **Costume:**
  * Base: Matte charcoal-black reinforced tactical workwear with ballistic fiber stitching.
  * Trim: Deep oxidized gold plating across collarbones, forearms, and shins.
  * Boots: Steel-capped heavy industrial boots with shock-absorbing hydraulic heels.
* **Bioluminescence:** When channeling seismic power, glowing amber fracture lines illuminate along his forearm muscles and knuckles.

---

## 3. Gameplay Mechanics & Abilities

```
            [ E: Super Heavy Grab & Throw ]
                         │
                         ▼
[ RMB: Titanium Guard ] ─── RAJ ─── [ LMB / F: Heavy Kinetic Strike ]
                         ▲
                         │
            [ Q: Seismic Shockwave Slam ]
```

### A. Heavy Kinetic Strike (`LMB` / `F`)
* **Execution:** Heavy haymaker punch and three-hit physical combo.
* **Damage:** 75 HP per punch.
* **Physics Impact:** Applies 1500 N impulse forward, flinging standard human enemies 6 meters and pushing vehicles.

### B. Seismic Ground Slam (`Q` or Airborne `LMB`)
* **Execution:** Raj leaps 4 meters into the air and drives both fists into the asphalt.
* **Radius:** 12.0 meters.
* **Effect:**
  * Deals 120 area damage to hostile entities.
  * Fractures roadway textures and spawns dust/debris particles.
  * Sends light vehicles (auto-rickshaws, bikes) tumbling into the air.
  * Knocks down all humanoid hostiles.

### C. Super Heavy Object Manipulation (`E`)
* **Execution:**
  1. Raycasts forward within a 3.5m cone for `Rigidbody` objects with `Mass > 50 kg` (cars, cargo containers, concrete barriers).
  2. Snaps object to Raj's overhead carry socket.
  3. Raj's movement speed drops to 5.0 m/s with heavy footsteps.
  4. Pressing `E` or `LMB` launches the carried object along camera forward vector with an initial velocity of $25\text{ m/s}$.

### D. Titanium Guard (`RMB` Hold)
* **Execution:** Raj crosses his forearms in a defensive guard stance.
* **Mitigation:** Absorbs 85% of incoming kinetic, explosive, and energy damage.
* **Immunity:** Completely negates knockback and stagger effects.

---

## 4. Animation & Audio Cues

* **Footsteps:** Deep bass impact sound (`raj_footstep_concrete.wav`) with slight screen shake when running.
* **Slam FX:** Layered low-frequency bass drop accompanied by pavement fracture decals and rising dust ring.
* **Audio Voiceover:** Tamil exclamations of resolute defiance during combat.
