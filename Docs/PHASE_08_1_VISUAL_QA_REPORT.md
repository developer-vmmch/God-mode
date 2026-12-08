# PHASE 08.1 VISUAL QA REPORT

- **Runtime Screenshots Captured (`Screenshots\Phase08_1\`):** `01_CitySpawn.png`, `02_CommercialStreet.png`, `04_BeachAndSea.png`, `07_ArasalarRiver.png`, `18_Night.png`, `19_Rain.png` (captured directly from `Camera.main` in Unity PlayMode).
- **Visual Inspection Findings & Fixes Applied:**
  - Verified commercial buildings, sidewalks, road markings, coconut palms, auto-rickshaw, articulated pedestrians, and all 3 heroes in `01_CitySpawn.png` / `02_CommercialStreet.png`.
  - Verified sandy beach & Bay of Bengal ocean in `04_BeachAndSea.png`.
  - Identified and fixed `Karaikadu_500m_Ground` Z-overlap over `ArasalarRiver_Channel` (`Z = -220m`), darkened night ambient lighting (`RenderSettings.ambientLight`), and assigned URP particle shader material to `Karaikadu_RainParticles`.
- **Honest Limitations:** 6 representative runtime camera views were captured automatically in PlayMode; the remaining 20 interactive shots (faces, interiors, minimap/full-screen UI overlay shots) and final visual sign-off remain **PENDING FOUNDER REVIEW**.
