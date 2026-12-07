# SCIENTIFIC BIOMECHANICS REPORT (PHASE 06.1B)

- **`HumanBiomechanicsController.cs`:**
  - **Anatomical Joint Limits:** Clamps `LeftLowerLeg`, `RightLowerLeg`, `LeftLowerArm`, and `RightLowerArm` local X rotations in `LateUpdate` to prevent backward hyperextension.
  - **Body Balance & CoM:** Computes `EstimatedCenterOfMass`, `SupportFoot` (`Left` / `Right` / `Both`), dynamic turning lean (`maxTurnLeanDegrees = 10f`), acceleration lean (`maxAccelLeanDegrees = 8f`), and landing compression (`landingCompressionDepth = 0.10f`).
  - **Natural Breathing:** Coordinates `Chest`/`UpperChest`, `LeftShoulder`, `RightShoulder`, and counter-stabilized `Head` across idle (`0.28 Hz`) and exertion (`0.72 Hz`) profiles.
- **`PoseDrivenMuscleController.cs`:** Drives `Muscle_Flex` (arms/deltoids) and `Muscle_Chest` (torso) independently based on sprinting, combat state, and hero strength profile.
