# PHYSICAL MATERIAL REGISTER

**Project:** POWER UNKNOWN (CSVS IT Tech)

## Standardized Surface Presets (`SurfacePhysicalMaterial.cs`)
Managed via `SurfacePhysicalMaterial.cs` across `PhysicsInteractionLab.unity` and Karaikadu surfaces:
- **Asphalt / Roadway:** High static/dynamic friction, minimal restitution for crisp foot traction and vehicle grip.
- **Concrete / Curb:** High friction, low restitution.
- **Metal / Prop Surfaces:** Moderate friction, controlled bounce response for `InteractivePhysicsProp` collisions.
- **Low-Friction Test Ramp:** Reduced friction preset in `PhysicsInteractionLab.unity` for slip and ragdoll slide verification.
