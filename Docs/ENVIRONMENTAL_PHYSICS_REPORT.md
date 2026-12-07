# ENVIRONMENTAL PHYSICS REPORT

**Project:** POWER UNKNOWN (CSVS IT Tech)

## Interactive Physics & Surface Coupling
- **`SurfacePhysicalMaterial.cs`:** Attaches calibrated `PhysicsMaterial` presets (friction and restitution) to environment geometry and test ramps.
- **`InteractivePhysicsProp.cs`:** Configures dynamic `Rigidbody` props with mass, drag, and impact response for character/ragdoll collisions.
- **Verification:** Tested inside `PhysicsInteractionLab.unity` (`PhysLabExit: 0`) and `Phase06ComprehensiveTests.cs`.
