# POWER UNKNOWN — CHARACTER SCALE AND GROUNDING REPORT (PHASE 05B.2)

## Measured MPFB Model Heights (Blender + Unity)
- **Officer Lourduraj (`OfficerLourduraj_MPFB.blend`):** `1.857 m`
- **Strength Hero Raj (`StrengthHeroRaj_MPFB.blend`):** `2.068 m`
- **Water Girl (`WaterGirl_MPFB.blend`):** Corrected from `1.350 m` (`age=0.30, height=0.45`) to **`1.753 m`** (`age=0.50, height=0.64`) — natural adult athletic female proportions.
- **Police Armor (`PoliceArmor_MPFB.blend`):** `1.926 m`

## Runtime Verification
- `Phase05B2GravityAndScaleTests.KaraikaduVisualSlice_AllThreeHeroes_HaveNaturalAdultScale_AndValidGrounding` passed in PlayMode (`|y| < 0.06m` grounding, WaterGirl `>= 1.58m`, Officer `>= 1.72m`, Raj `>= 1.88m`).
- Confirmed visually in `Phase05B2_Karaikadu_Officer.png`, `Phase05B2_Karaikadu_Raj.png`, and `Phase05B2_Karaikadu_WaterGirl.png`.
