# PEDESTRIAN SIMULATION REPORT (PHASE 07D)

- **`CityPedestrianAgent.cs`:**
  - Lightweight sidewalk navigation (`walkSpeed = 1.45 m/s`) along West and East Karaikadu sidewalks.
  - Personal-space obstacle avoidance (`SphereCast`, `personalSpaceRadius = 1.1m`) and combat panic response (`NotifyCombatAlert` -> `PedestrianState.Fleeing` at `3.8 m/s`, resuming patrol after `4.5s`).
