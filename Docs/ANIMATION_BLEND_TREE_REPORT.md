# ANIMATION BLEND TREE REPORT
**Architecture:** 2D Freeform Directional Blend Tree + Upper-Body Additive Layer + 2-Bone Foot IK  

## 1. Locomotion Layer (Layer 0)
- Driven by `MoveX` and `MoveY` normalized local-space velocity vectors (`CharacterAnimationController.cs`) with `locomotionDampTime = 0.08f`.
- Smoothly interpolates Idle `(0,0)`, Walk Forward `(0, 0.5)`, Run `(0, 1.0)`, Strafe Left `(-0.5, 0)`, Strafe Right `(0.5, 0)`, and Walk Backward `(0, -0.5)`.
- `applyRootMotion` is disabled (`false`) so `CentralizedPlayerController` maintains crisp camera-relative movement without competing root motion drift.

## 2. Airborne & Ground Transitions
- `Locomotion_BlendTree` ↔ `Airborne` controlled by `Grounded` boolean with `0.10s` jump entry and `0.15s` landing blend.

## 3. Foot IK Grounding
- `OnAnimatorIK` casts downward rays (`0.45m`) from `AvatarIKGoal.LeftFoot` and `RightFoot`, aligning foot sole positions and surface normals to uneven Karaikadu street curbs.
