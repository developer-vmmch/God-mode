# POWER UNKNOWN — GRAVITY VOLUME VERIFICATION (PHASE 05B.2)

- **Automated Test (`Phase05B2GravityAndScaleTests.GravityService_Normal_Reduced_Zero_Overlapping_AndMultiCollider_RestoreCleanly`):**
  - Verified multi-collider ref-counting (`EnterVolume` ×2, `ExitVolume` ×1 retains zone; `ExitVolume` ×2 restores `Normal`).
  - Verified overlapping priority resolution (`Reduced 0.35x` priority `10` overridden by `Zero` priority `25`, then cleanly restored to `0.35x` on exit without division drift).
  - Verified `Rigidbody.useGravity` disabled inside volume and restored to `true` on exit.
  - Verified global `Physics.gravity` remains untouched (`(0, -9.81, 0)`).
- **Isolated QA Scene:** `QA_GravityChamber_Reduced` (`0.35x`) and `QA_GravityChamber_Zero` (`0.0x`) placed in `Phase04_PlayableTest.unity`; `Karaikadu_VisualSlice.unity` street retains 100% normal gravity.
