# FOOT IK VERIFICATION REPORT
**Component:** `Assets/Scripts/Animation/CharacterAnimationController.cs`  

- **Smooth IK Blending:** `_footIKWeight` smoothly interpolates toward `1f` when grounded and `0f` when airborne (`ikBlendSpeed = 10f`), preventing abrupt foot snapping.
- **Pelvis Height Adjustment:** Computes `min(leftOffsetY, rightOffsetY)` clamped to `[-0.35m, 0.10m]` and adjusts `_animator.bodyPosition.y` smoothly (`pelvisOffsetSpeed = 8f`), preventing leg over-stretching on stairs and slopes.
- **Surface Alignment:** Raycasts `0.45m` downward with `groundLayers` mask and aligns foot rotation to `hit.normal`.
