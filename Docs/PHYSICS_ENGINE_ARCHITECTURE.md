# PHYSICS ENGINE ARCHITECTURE (PHASE 09A)

- **Authoritative Movement Owners:**
  - Playable Heroes: `CentralizedPlayerController` (`CharacterController` when grounded/walking, `GravityReceiver` when airborne/hovering).
  - Vehicles: `VMM112VehicleController` (`Rigidbody` `1550kg`) and `CityTrafficAgent` (route-following).
  - Floating Props & Debris: Unity PhysX `Rigidbody` with `OceanSurfaceSampler` buoyancy and `sleepThreshold` sleeping.
- **Units:** Metres, Kilograms, Seconds (`1 Unity unit = 1m`).
- **Zero Competing Physics Engines:** Uses Unity PhysX exclusively without duplicate movement loops.
