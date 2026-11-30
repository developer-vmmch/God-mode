# POWER UNKNOWN — WATER GIRL (KAVITHA) PROFILE
**Character Design & Technical Gameplay Specification**  
**Slot:** Slot 2 (`PlayableCharacterID.WaterGirl`)  
**Script:** `Assets/Scripts/Characters/WaterGirlController.cs`  

---

## 1. Lore & Narrative Background

* **Full Name:** Kavitha (Known in Karaikadu as "Water Girl")
* **Age:** 24
* **Origin:** Karaikadu Marine Biology Research Center & Arasalar Estuary
* **Mutation Catalyst:** Immersion in the Bay of Bengal during the 2030 deep-ocean asteroid impact event, infusing her cellular biology with hydro-kinetic quantum resonance.
* **Personality:** Highly intelligent, agile, empathetic towards civilian casualties, fiercely protective of the Karaikadu coastline. Serves as the strategic counterweight to Raj's brute force.

---

## 2. Visual Design & Aesthetics

* **Physique:** Sleek, athletic, graceful silhouette with high mobility center of mass.
* **Costume:**
  * Base: Streamlined hydrodynamic wetsuit fabric in gradient deep-ocean cyan (#006699) and aquamarine (#00E5FF).
  * Trim: Translucent white-crystalline armor accents that refract sunlight like sea glass.
  * Hair: Long flowing azure-tinted hair with continuous subtle fluid simulation and mist dissipation.
* **Ambient FX:** Floating water droplets orbit her hands during stance idle; faint mist trail behind her during sprinting.

---

## 3. Gameplay Mechanics & Abilities

```
            [ Q: Operation Freeze (Cryo Cone) ]
                         │
                         ▼
[ RMB: Aquatic Barrier ] ─ WATER GIRL ─ [ LMB: Hydro Torrent Beam ]
                         ▲
                         │
            [ Left Shift: Hydro Glide Dash ]
```

### A. Hydro Torrent Beam (`LMB` Hold)
* **Execution:** Projects a continuous concentrated jet of high-pressure water from outstretched palms.
* **Range:** 25.0 meters.
* **Damage & Impulse:** Deals 40 continuous damage/second and pushes human targets backward at $8\text{ m/s}$.
* **Utility:** Extinguishes vehicle/building fires, cools overheated Titan weakpoints, and pushes debris out of evacuation routes.

### B. Aquatic Barrier (`RMB` Hold)
* **Execution:** Manifests a swirling toroidal dome of pressurized water around herself.
* **Radius:** 2.5 meters.
* **Defensive Function:**
  * Deflects 100% of incoming kinetic bullets and shrapnel.
  * Slows down incoming missiles by 80%, detonating them safely outside the splash radius.
  * Consumes 20 Energy/second while held.

### C. Operation Freeze (`Q` Key)
* **Execution:** Gathers cryogenic energy and slams the ground, projecting a freezing wave across an 18-meter forward cone.
* **Duration:** Targets remain frozen in solid ice for 4.5 seconds.
* **Vulnerability:** Frozen targets take +100% bonus damage from Strength Hero Raj's physical melee attacks (synergistic multi-character combo mechanic).
* **Environmental Interaction:** Instantly solidifies water surfaces (canals, ocean shoreline) into walkable ice paths for 10 seconds.

### D. Hydro Glide Dash (`Left Shift`)
* **Execution:** Sprays a frictionless water layer beneath her boots, increasing forward locomotion speed to $14.5\text{ m/s}$ with drift handling and zero stamina fatigue on wet terrain.

---

## 4. Animation & Audio Cues

* **Audio:** Rushing waterfall audio loops, pressurized steam release, crisp crystalline ice shatter sound effects.
* **Visuals:** High-refraction water shaders with screen-space refraction, foam emitters, and ice crystal volumetric particles.
