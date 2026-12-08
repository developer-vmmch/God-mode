// CharacterModelImporter.cs — POWER UNKNOWN V0.4.0 (Phase 04B)
// CSVS IT Tech — Genuine Skeletal Animation Importer, Category Validator,
// Idempotent Animator Builder & Prefab Generator (Issues A-F Fixed).

using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;
using System.IO;
using System.Collections.Generic;
using CSVS.GodMode.Animation;
using CSVS.GodMode.Characters;
using CSVS.GodMode.Combat;
using CSVS.GodMode.Physics3D;

namespace CSVS.GodMode.Editor
{
    public enum AnimationClipCategory
    {
        Idle,
        Locomotion,
        Combat,
        Airborne,
        StaticPose
    }

    public class CharacterModelImporter : AssetPostprocessor
    {
        private static readonly string[] CyclicClipKeywords = {
            "Idle", "Walk", "Jog", "Run", "Sprint", "Strafe", "Falling", "CombatIdle", "Carry"
        };

        private void OnPreprocessModel()
        {
            if (assetPath.Contains("Art/Models/Characters/") || assetPath.Contains("Art/Animations/Clips/"))
            {
                ModelImporter importer = assetImporter as ModelImporter;
                if (importer != null)
                {
                    importer.animationType = ModelImporterAnimationType.Human;
                    importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
                    importer.materialImportMode = ModelImporterMaterialImportMode.ImportStandard;
                    importer.importAnimation = true;

                    // Clear stale Phase 03 humanDescription when upgrading any character to MPFB mixamo_unity rig
                    if (assetPath.Contains("Art/Models/Characters/") && importer.humanDescription.human != null)
                    {
                        foreach (var hb in importer.humanDescription.human)
                        {
                            if (hb.boneName == "LeftUpperLeg" || hb.boneName == "Hips")
                            {
                                importer.humanDescription = new HumanDescription();
                                break;
                            }
                        }
                    }
                }
            }
        }

        private void OnPreprocessTexture()
        {
            if (assetPath.EndsWith("T_Human_Skin_Normal.png"))
            {
                TextureImporter ti = assetImporter as TextureImporter;
                if (ti != null)
                {
                    ti.textureType = TextureImporterType.NormalMap;
                    ti.sRGBTexture = false;
                }
            }
        }

        private void OnPreprocessAnimation()
        {
            if (assetPath.Contains("Art/Animations/Clips/"))
            {
                ModelImporter importer = assetImporter as ModelImporter;
                if (importer == null) return;

                bool shouldLoop = false;
                string fileName = Path.GetFileNameWithoutExtension(assetPath);
                foreach (var kw in CyclicClipKeywords)
                {
                    if (fileName.Contains(kw))
                    {
                        shouldLoop = true;
                        break;
                    }
                }

                ModelImporterClipAnimation[] clips = importer.defaultClipAnimations;
                for (int i = 0; i < clips.Length; i++)
                {
                    clips[i].loopTime = shouldLoop;
                    clips[i].lockRootRotation = true;
                    clips[i].lockRootHeightY = true;
                    clips[i].lockRootPositionXZ = true;
                }
                importer.clipAnimations = clips;
            }
        }
    }

    public static class CharacterAnimatorBuilder
    {
        private const string ClipsDir = "Assets/Art/Animations/Clips";
        private const string AnimDir = "Assets/Art/Animations";
        private const string ModelsDir = "Assets/Art/Models/Characters";
        private const string PrefabsDir = "Assets/Prefabs/Characters";

        private static readonly (string clip, AnimationClipCategory cat)[] RequiredClips = {
            ("Anim_Idle", AnimationClipCategory.Idle),
            ("Anim_Raj_Idle", AnimationClipCategory.Idle),
            ("Anim_WaterGirl_Idle", AnimationClipCategory.Idle),
            ("Anim_WalkForward", AnimationClipCategory.Locomotion),
            ("Anim_WalkBackward", AnimationClipCategory.Locomotion),
            ("Anim_Jog", AnimationClipCategory.Locomotion),
            ("Anim_Run", AnimationClipCategory.Locomotion),
            ("Anim_Sprint", AnimationClipCategory.Locomotion),
            ("Anim_Raj_Run", AnimationClipCategory.Locomotion),
            ("Anim_WaterGirl_Run", AnimationClipCategory.Locomotion),
            ("Anim_StrafeLeft", AnimationClipCategory.Locomotion),
            ("Anim_StrafeRight", AnimationClipCategory.Locomotion),
            ("Anim_TurnLeft", AnimationClipCategory.Locomotion),
            ("Anim_TurnRight", AnimationClipCategory.Locomotion),
            ("Anim_JumpStart", AnimationClipCategory.Airborne),
            ("Anim_Falling", AnimationClipCategory.Airborne),
            ("Anim_SoftLanding", AnimationClipCategory.Airborne),
            ("Anim_HeavyLanding", AnimationClipCategory.Airborne),
            ("Anim_CombatIdle", AnimationClipCategory.Combat),
            ("Anim_BasicMelee", AnimationClipCategory.Combat),
            ("Anim_HeavyMelee", AnimationClipCategory.Combat),
            ("Anim_Block", AnimationClipCategory.StaticPose),
            ("Anim_Lift", AnimationClipCategory.Combat),
            ("Anim_Carry", AnimationClipCategory.StaticPose),
            ("Anim_Throw", AnimationClipCategory.Combat),
        };

        [MenuItem("Power Unknown/Phase 04/Build Genuine Animators & Character Prefabs")]
        public static void BuildAllCharacterAnimatorsAndPrefabs()
        {
            // Issue E: Pre-flight validation before modifying/generating any assets
            if (!PreFlightValidateAllDependencies(out List<string> errors))
            {
                string report = string.Join("\n - ", errors);
                Debug.LogError($"[Phase 04B Builder ABORTED] Missing or invalid dependencies:\n - {report}");
                return;
            }

            Directory.CreateDirectory(AnimDir);
            Directory.CreateDirectory(PrefabsDir);

            // 1. Create or reuse Upper-Body AvatarMask
            AvatarMask upperMask = CreateOrUpdateUpperBodyMask(Path.Combine(AnimDir, "UpperBodyMask.mask"));

            // 2. Build/Update Animator Controllers idempotently (Issue F: preserves GUIDs)
            var acOfficer = BuildOrUpdateCharacterAnimator(
                Path.Combine(AnimDir, "AC_OfficerLourduraj.controller"),
                upperMask,
                "Anim_Idle", "Anim_Run", "Anim_SoftLanding"
            );

            var acRaj = BuildOrUpdateCharacterAnimator(
                Path.Combine(AnimDir, "AC_StrengthHeroRaj.controller"),
                upperMask,
                "Anim_Raj_Idle", "Anim_Raj_Run", "Anim_HeavyLanding"
            );

            var acWater = BuildOrUpdateCharacterAnimator(
                Path.Combine(AnimDir, "AC_WaterGirl.controller"),
                upperMask,
                "Anim_WaterGirl_Idle", "Anim_WaterGirl_Run", "Anim_SoftLanding"
            );

            // 3. Issue B: Build Police Armor AnimatorOverrideController with actual meaningful overrides
            var aocPoliceArmor = BuildPoliceArmorOverride(
                Path.Combine(AnimDir, "AOC_PoliceArmor.overrideController"),
                acOfficer
            );

            // 4. Generate Functional Character Prefabs (Issue B: PF_PoliceArmor uses aocPoliceArmor!)
            GenerateOrUpdateCharacterPrefab("PF_OfficerLourduraj", "OfficerLourduraj.fbx", acOfficer, PlayableCharacterID.OfficerLourduraj, 1.82f, true);
            GenerateOrUpdateCharacterPrefab("PF_PoliceArmor", "PoliceArmor.fbx", aocPoliceArmor, PlayableCharacterID.OfficerLourduraj, 1.84f, true);
            GenerateOrUpdateCharacterPrefab("PF_StrengthHeroRaj", "StrengthHeroRaj.fbx", acRaj, PlayableCharacterID.StrengthHeroRaj, 1.96f, false);
            GenerateOrUpdateCharacterPrefab("PF_WaterGirl", "WaterGirl.fbx", acWater, PlayableCharacterID.WaterGirl, 1.71f, false);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Phase 04B] Pre-flight passed. Built genuine Animator Controllers, AOC_PoliceArmor, and Character Prefabs.");
        }

        // Issue E: Comprehensive Pre-Flight Dependency Check
        public static bool PreFlightValidateAllDependencies(out List<string> errors)
        {
            errors = new List<string>();
            string[] requiredModels = {
                "OfficerLourduraj.fbx", "PoliceArmor.fbx", "StrengthHeroRaj.fbx", "WaterGirl.fbx"
            };

            foreach (var modelName in requiredModels)
            {
                string path = Path.Combine(ModelsDir, modelName);
                if (!File.Exists(path))
                {
                    errors.Add($"Missing character FBX: {path}");
                    continue;
                }

                ModelImporter importer = AssetImporter.GetAtPath(path) as ModelImporter;
                if (importer == null || importer.animationType != ModelImporterAnimationType.Human)
                    errors.Add($"ModelImporter for {modelName} is not configured as Humanoid.");

                GameObject go = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (go == null)
                {
                    errors.Add($"Failed to load model asset: {path}");
                    continue;
                }

                Animator anim = go.GetComponent<Animator>();
                if (anim == null || anim.avatar == null || !anim.avatar.isValid || !anim.avatar.isHuman)
                    errors.Add($"Invalid or non-humanoid Avatar on {modelName}");

                if (go.GetComponentInChildren<SkinnedMeshRenderer>() == null)
                    errors.Add($"Missing SkinnedMeshRenderer on {modelName}");
            }

            foreach (var (clipName, cat) in RequiredClips)
            {
                AnimationClip clip = LoadAndValidateClip(clipName, cat, out string reason);
                if (clip == null)
                    errors.Add($"Clip validation failed for {clipName}: {reason}");
            }

            return errors.Count == 0;
        }

        public static AnimationClip LoadAndValidateClip(string clipFbxName, AnimationClipCategory category, out string failureReason)
        {
            failureReason = string.Empty;
            string path = Path.Combine(ClipsDir, $"{clipFbxName}.fbx");
            if (!File.Exists(path))
            {
                failureReason = $"File missing at {path}";
                return null;
            }

            Object[] assets = AssetDatabase.LoadAllAssetsAtPath(path);
            AnimationClip foundClip = null;
            foreach (var obj in assets)
            {
                if (obj is AnimationClip clip && !clip.name.StartsWith("__preview__"))
                {
                    foundClip = clip;
                    break;
                }
            }

            if (foundClip == null)
            {
                failureReason = $"No AnimationClip sub-asset found in {path}";
                return null;
            }

            if (!ValidateAnimationClip(foundClip, category, out failureReason))
                return null;

            return foundClip;
        }

        // Issue A: Category-aware Skeletal/Muscle Motion Validator (rejects root-only or constant curves)
        public static bool ValidateAnimationClip(AnimationClip clip, AnimationClipCategory category, out string reason)
        {
            reason = string.Empty;
            if (clip == null || clip.empty || clip.length <= 0.05f)
            {
                reason = "Clip is null, empty, or duration <= 0.05s.";
                return false;
            }

            EditorCurveBinding[] bindings = AnimationUtility.GetCurveBindings(clip);
            if (bindings == null || bindings.Length == 0)
            {
                reason = "No animation curve bindings found.";
                return false;
            }

            if (category == AnimationClipCategory.StaticPose)
            {
                // Intentional holding poses must still have non-zero skeletal/muscle pose values (reject all-zero empty clips)
                foreach (var b in bindings)
                {
                    if (string.IsNullOrEmpty(b.path) && b.type == typeof(Transform)) continue;
                    AnimationCurve curve = AnimationUtility.GetEditorCurve(clip, b);
                    if (curve == null) continue;
                    foreach (var k in curve.keys)
                    {
                        if (Mathf.Abs(k.value) > 0.05f) return true;
                    }
                }
                reason = "StaticPose clip has no non-zero skeletal/muscle pose values.";
                return false;
            }

            float maxSkeletalRange = 0f;
            float maxLowerBodyRange = 0f;
            float maxUpperBodyRange = 0f;

            foreach (var b in bindings)
            {
                AnimationCurve curve = AnimationUtility.GetEditorCurve(clip, b);
                if (curve == null || curve.keys.Length < 2) continue;

                float minVal = float.MaxValue;
                float maxVal = float.MinValue;
                foreach (var k in curve.keys)
                {
                    if (k.value < minVal) minVal = k.value;
                    if (k.value > maxVal) maxVal = k.value;
                }
                float range = maxVal - minVal;

                // Reject root-only Transform curves from counting as skeletal bone/muscle motion
                bool isRootTransformOnly = string.IsNullOrEmpty(b.path) && b.type == typeof(Transform);
                if (isRootTransformOnly) continue;

                if (range > maxSkeletalRange)
                    maxSkeletalRange = range;

                string prop = b.propertyName;
                string pathStr = b.path;
                bool isLower = prop.Contains("Leg") || prop.Contains("Foot") || prop.Contains("Thigh") || prop.Contains("Knee") ||
                               pathStr.Contains("Leg") || pathStr.Contains("Foot");
                bool isUpper = prop.Contains("Arm") || prop.Contains("Forearm") || prop.Contains("Hand") || prop.Contains("Shoulder") ||
                               prop.Contains("Spine") || prop.Contains("Chest") || pathStr.Contains("Arm") || pathStr.Contains("Spine") || pathStr.Contains("Chest");

                if (isLower && range > maxLowerBodyRange) maxLowerBodyRange = range;
                if (isUpper && range > maxUpperBodyRange) maxUpperBodyRange = range;
            }

            float minRequired = (category == AnimationClipCategory.Idle) ? 0.002f : 0.01f;
            if (maxSkeletalRange < minRequired)
            {
                reason = $"No meaningful skeletal/muscle motion detected (maxRange={maxSkeletalRange:F4} < {minRequired}).";
                return false;
            }

            if (category == AnimationClipCategory.Locomotion && maxLowerBodyRange < 0.02f)
            {
                reason = $"Locomotion clip lacks meaningful lower-body motion (maxLower={maxLowerBodyRange:F4}).";
                return false;
            }

            if (category == AnimationClipCategory.Combat && maxUpperBodyRange < 0.02f)
            {
                reason = $"Combat clip lacks meaningful upper-body motion (maxUpper={maxUpperBodyRange:F4}).";
                return false;
            }

            return true;
        }

        private static AvatarMask CreateOrUpdateUpperBodyMask(string maskPath)
        {
            AvatarMask mask = AssetDatabase.LoadAssetAtPath<AvatarMask>(maskPath);
            if (mask == null)
            {
                mask = new AvatarMask();
                AssetDatabase.CreateAsset(mask, maskPath);
            }

            mask.SetHumanoidBodyPartActive(AvatarMaskBodyPart.Root, false);
            mask.SetHumanoidBodyPartActive(AvatarMaskBodyPart.Body, true);
            mask.SetHumanoidBodyPartActive(AvatarMaskBodyPart.Head, true);
            mask.SetHumanoidBodyPartActive(AvatarMaskBodyPart.LeftLeg, false);
            mask.SetHumanoidBodyPartActive(AvatarMaskBodyPart.RightLeg, false);
            mask.SetHumanoidBodyPartActive(AvatarMaskBodyPart.LeftArm, true);
            mask.SetHumanoidBodyPartActive(AvatarMaskBodyPart.RightArm, true);
            mask.SetHumanoidBodyPartActive(AvatarMaskBodyPart.LeftFingers, true);
            mask.SetHumanoidBodyPartActive(AvatarMaskBodyPart.RightFingers, true);
            EditorUtility.SetDirty(mask);
            return mask;
        }

        // Issue F: Idempotent Controller Builder (updates existing asset in-place to preserve GUID)
        private static AnimatorController BuildOrUpdateCharacterAnimator(
            string controllerPath,
            AvatarMask upperMask,
            string idleName,
            string runName,
            string landName)
        {
            AnimatorController controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(controllerPath);
            if (controller == null)
            {
                controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
            }
            else
            {
                // Clear existing parameters & layers cleanly while preserving the asset GUID
                for (int i = controller.parameters.Length - 1; i >= 0; i--)
                    controller.RemoveParameter(i);
                for (int i = controller.layers.Length - 1; i >= 1; i--)
                    controller.RemoveLayer(i);
                var baseSM = controller.layers[0].stateMachine;
                foreach (var st in baseSM.states) baseSM.RemoveState(st.state);
                foreach (var sm in baseSM.stateMachines) baseSM.RemoveStateMachine(sm.stateMachine);
            }

            controller.AddParameter("MoveSpeed", AnimatorControllerParameterType.Float);
            controller.AddParameter("MoveX", AnimatorControllerParameterType.Float);
            controller.AddParameter("MoveY", AnimatorControllerParameterType.Float);
            controller.AddParameter("TurnAngle", AnimatorControllerParameterType.Float);
            controller.AddParameter("Grounded", AnimatorControllerParameterType.Bool);
            controller.AddParameter("VerticalVelocity", AnimatorControllerParameterType.Float);
            controller.AddParameter("Sprinting", AnimatorControllerParameterType.Bool);
            controller.AddParameter("CombatState", AnimatorControllerParameterType.Int);
            controller.AddParameter("CharacterMode", AnimatorControllerParameterType.Int);
            controller.AddParameter("AbilityState", AnimatorControllerParameterType.Int);

            AnimationClip idleClip    = LoadAndValidateClip(idleName, AnimationClipCategory.Idle, out _);
            AnimationClip walkFwd     = LoadAndValidateClip("Anim_WalkForward", AnimationClipCategory.Locomotion, out _);
            AnimationClip walkBwd     = LoadAndValidateClip("Anim_WalkBackward", AnimationClipCategory.Locomotion, out _);
            AnimationClip strafeL     = LoadAndValidateClip("Anim_StrafeLeft", AnimationClipCategory.Locomotion, out _);
            AnimationClip strafeR     = LoadAndValidateClip("Anim_StrafeRight", AnimationClipCategory.Locomotion, out _);
            AnimationClip turnL       = LoadAndValidateClip("Anim_TurnLeft", AnimationClipCategory.Locomotion, out _);
            AnimationClip turnR       = LoadAndValidateClip("Anim_TurnRight", AnimationClipCategory.Locomotion, out _);
            AnimationClip jogClip     = LoadAndValidateClip("Anim_Jog", AnimationClipCategory.Locomotion, out _);
            AnimationClip runClip     = LoadAndValidateClip(runName, AnimationClipCategory.Locomotion, out _);
            AnimationClip sprintClip  = LoadAndValidateClip("Anim_Sprint", AnimationClipCategory.Locomotion, out _);
            AnimationClip jumpStart   = LoadAndValidateClip("Anim_JumpStart", AnimationClipCategory.Airborne, out _);
            AnimationClip falling     = LoadAndValidateClip("Anim_Falling", AnimationClipCategory.Airborne, out _);
            AnimationClip landing     = LoadAndValidateClip(landName, AnimationClipCategory.Airborne, out _);
            AnimationClip combatIdle  = LoadAndValidateClip("Anim_CombatIdle", AnimationClipCategory.Combat, out _);
            AnimationClip basicMelee  = LoadAndValidateClip("Anim_BasicMelee", AnimationClipCategory.Combat, out _);
            AnimationClip heavyMelee  = LoadAndValidateClip("Anim_HeavyMelee", AnimationClipCategory.Combat, out _);
            AnimationClip blockClip   = LoadAndValidateClip("Anim_Block", AnimationClipCategory.StaticPose, out _);
            AnimationClip liftClip    = LoadAndValidateClip("Anim_Lift", AnimationClipCategory.Combat, out _);
            AnimationClip carryClip   = LoadAndValidateClip("Anim_Carry", AnimationClipCategory.StaticPose, out _);
            AnimationClip throwClip   = LoadAndValidateClip("Anim_Throw", AnimationClipCategory.Combat, out _);

            AnimatorStateMachine rootSM = controller.layers[0].stateMachine;

            // 1. 2D Freeform Directional Blend Tree
            BlendTree locomotionTree;
            AnimatorState locomotionState = controller.CreateBlendTreeInController("Locomotion_BlendTree", out locomotionTree, 0);
            locomotionTree.blendType = BlendTreeType.FreeformDirectional2D;
            locomotionTree.blendParameter = "MoveX";
            locomotionTree.blendParameterY = "MoveY";

            locomotionTree.AddChild(idleClip, new Vector2(0f, 0f));
            locomotionTree.AddChild(walkFwd, new Vector2(0f, 0.35f));
            locomotionTree.AddChild(jogClip, new Vector2(0f, 0.65f));
            locomotionTree.AddChild(runClip, new Vector2(0f, 1.0f));
            locomotionTree.AddChild(walkBwd, new Vector2(0f, -0.45f));
            locomotionTree.AddChild(strafeL, new Vector2(-0.5f, 0f));
            locomotionTree.AddChild(strafeR, new Vector2(0.5f, 0f));

            // 2. Issue D: Turn-In-Place States
            AnimatorState turnLeftState = rootSM.AddState("TurnLeft");
            turnLeftState.motion = turnL;
            AnimatorState turnRightState = rootSM.AddState("TurnRight");
            turnRightState.motion = turnR;

            var toTurnL = locomotionState.AddTransition(turnLeftState);
            toTurnL.AddCondition(AnimatorConditionMode.Less, 0.1f, "MoveSpeed");
            toTurnL.AddCondition(AnimatorConditionMode.Less, -0.25f, "TurnAngle");
            toTurnL.hasExitTime = false;
            toTurnL.duration = 0.1f;

            var fromTurnL = turnLeftState.AddTransition(locomotionState);
            fromTurnL.hasExitTime = true;
            fromTurnL.exitTime = 0.85f;
            fromTurnL.duration = 0.1f;

            var toTurnR = locomotionState.AddTransition(turnRightState);
            toTurnR.AddCondition(AnimatorConditionMode.Less, 0.1f, "MoveSpeed");
            toTurnR.AddCondition(AnimatorConditionMode.Greater, 0.25f, "TurnAngle");
            toTurnR.hasExitTime = false;
            toTurnR.duration = 0.1f;

            var fromTurnR = turnRightState.AddTransition(locomotionState);
            fromTurnR.hasExitTime = true;
            fromTurnR.exitTime = 0.85f;
            fromTurnR.duration = 0.1f;

            // 3. Sprint State + Issue C: Sprint-to-Airborne & Sprint Interruption
            AnimatorState sprintState = rootSM.AddState("Sprint");
            sprintState.motion = sprintClip;

            var toSprint = locomotionState.AddTransition(sprintState);
            toSprint.AddCondition(AnimatorConditionMode.If, 0f, "Sprinting");
            toSprint.AddCondition(AnimatorConditionMode.Greater, 0.7f, "MoveSpeed");
            toSprint.AddCondition(AnimatorConditionMode.If, 0f, "Grounded");
            toSprint.hasExitTime = false;
            toSprint.duration = 0.12f;

            var fromSprintStop = sprintState.AddTransition(locomotionState);
            fromSprintStop.AddCondition(AnimatorConditionMode.IfNot, 0f, "Sprinting");
            fromSprintStop.hasExitTime = false;
            fromSprintStop.duration = 0.12f;

            var fromSprintIdle = sprintState.AddTransition(locomotionState);
            fromSprintIdle.AddCondition(AnimatorConditionMode.Less, 0.35f, "MoveSpeed");
            fromSprintIdle.hasExitTime = false;
            fromSprintIdle.duration = 0.12f;

            // 4. Jump / Fall / Landing States
            AnimatorState jumpState = rootSM.AddState("JumpStart");
            jumpState.motion = jumpStart;
            AnimatorState fallState = rootSM.AddState("Falling");
            fallState.motion = falling;
            AnimatorState landState = rootSM.AddState("Landing");
            landState.motion = landing;

            var locToJump = locomotionState.AddTransition(jumpState);
            locToJump.AddCondition(AnimatorConditionMode.IfNot, 0f, "Grounded");
            locToJump.AddCondition(AnimatorConditionMode.Greater, 0.5f, "VerticalVelocity");
            locToJump.hasExitTime = false;
            locToJump.duration = 0.08f;

            var locToFall = locomotionState.AddTransition(fallState);
            locToFall.AddCondition(AnimatorConditionMode.IfNot, 0f, "Grounded");
            locToFall.AddCondition(AnimatorConditionMode.Less, -0.5f, "VerticalVelocity");
            locToFall.hasExitTime = false;
            locToFall.duration = 0.12f;

            // Issue C: Direct Sprint -> Jump & Sprint -> Falling transitions
            var sprintToJump = sprintState.AddTransition(jumpState);
            sprintToJump.AddCondition(AnimatorConditionMode.IfNot, 0f, "Grounded");
            sprintToJump.AddCondition(AnimatorConditionMode.Greater, 0.5f, "VerticalVelocity");
            sprintToJump.hasExitTime = false;
            sprintToJump.duration = 0.06f;

            var sprintToFall = sprintState.AddTransition(fallState);
            sprintToFall.AddCondition(AnimatorConditionMode.IfNot, 0f, "Grounded");
            sprintToFall.AddCondition(AnimatorConditionMode.Less, 0.5f, "VerticalVelocity");
            sprintToFall.hasExitTime = false;
            sprintToFall.duration = 0.08f;

            var jumpToFall = jumpState.AddTransition(fallState);
            jumpToFall.hasExitTime = true;
            jumpToFall.exitTime = 0.85f;
            jumpToFall.duration = 0.1f;

            var fallToLand = fallState.AddTransition(landState);
            fallToLand.AddCondition(AnimatorConditionMode.If, 0f, "Grounded");
            fallToLand.hasExitTime = false;
            fallToLand.duration = 0.06f;

            // Landing -> Sprint (if still sprinting) or Locomotion
            var landToSprint = landState.AddTransition(sprintState);
            landToSprint.AddCondition(AnimatorConditionMode.If, 0f, "Sprinting");
            landToSprint.AddCondition(AnimatorConditionMode.Greater, 0.7f, "MoveSpeed");
            landToSprint.hasExitTime = true;
            landToSprint.exitTime = 0.75f;
            landToSprint.duration = 0.12f;

            var landToLoc = landState.AddTransition(locomotionState);
            landToLoc.hasExitTime = true;
            landToLoc.exitTime = 0.75f;
            landToLoc.duration = 0.12f;

            // 5. Upper-Body Combat & Manipulation Layer (Masked, weight 0 by default)
            controller.AddLayer("UpperBodyCombat");
            var layers = controller.layers;
            layers[1].avatarMask = upperMask;
            layers[1].defaultWeight = 0f;
            controller.layers = layers;

            AnimatorStateMachine combatSM = controller.layers[1].stateMachine;
            AnimatorState cIdle  = combatSM.AddState("CombatIdle");  cIdle.motion = combatIdle;
            AnimatorState cBasic = combatSM.AddState("BasicMelee");  cBasic.motion = basicMelee;
            AnimatorState cHeavy = combatSM.AddState("HeavyMelee");  cHeavy.motion = heavyMelee;
            AnimatorState cBlock = combatSM.AddState("Block");       cBlock.motion = blockClip;
            AnimatorState cLift  = combatSM.AddState("Lift");        cLift.motion = liftClip;
            AnimatorState cCarry = combatSM.AddState("Carry");       cCarry.motion = carryClip;
            AnimatorState cThrow = combatSM.AddState("Throw");       cThrow.motion = throwClip;

            var toBasic = cIdle.AddTransition(cBasic);
            toBasic.AddCondition(AnimatorConditionMode.Equals, 1, "CombatState");
            toBasic.hasExitTime = false; toBasic.duration = 0.08f;
            var basicBack = cBasic.AddTransition(cIdle);
            basicBack.hasExitTime = true; basicBack.exitTime = 0.9f; basicBack.duration = 0.1f;

            var toHeavy = cIdle.AddTransition(cHeavy);
            toHeavy.AddCondition(AnimatorConditionMode.Equals, 2, "CombatState");
            toHeavy.hasExitTime = false; toHeavy.duration = 0.1f;
            var heavyBack = cHeavy.AddTransition(cIdle);
            heavyBack.hasExitTime = true; heavyBack.exitTime = 0.9f; heavyBack.duration = 0.12f;

            var toBlock = cIdle.AddTransition(cBlock);
            toBlock.AddCondition(AnimatorConditionMode.Equals, 3, "CombatState");
            toBlock.hasExitTime = false; toBlock.duration = 0.08f;
            var blockBack = cBlock.AddTransition(cIdle);
            blockBack.AddCondition(AnimatorConditionMode.NotEqual, 3, "CombatState");
            blockBack.hasExitTime = false; blockBack.duration = 0.1f;

            // Issue D: Lift -> Carry -> Throw transitions
            var toLift = cIdle.AddTransition(cLift);
            toLift.AddCondition(AnimatorConditionMode.Equals, 4, "CombatState");
            toLift.hasExitTime = false; toLift.duration = 0.08f;

            var liftToCarry = cLift.AddTransition(cCarry);
            liftToCarry.hasExitTime = true; liftToCarry.exitTime = 0.85f; liftToCarry.duration = 0.1f;

            var carryToThrow = cCarry.AddTransition(cThrow);
            carryToThrow.AddCondition(AnimatorConditionMode.Equals, 6, "CombatState");
            carryToThrow.hasExitTime = false; carryToThrow.duration = 0.06f;

            var throwToIdle = cThrow.AddTransition(cIdle);
            throwToIdle.hasExitTime = true; throwToIdle.exitTime = 0.9f; throwToIdle.duration = 0.1f;

            EditorUtility.SetDirty(controller);
            return controller;
        }

        // Issue B: Police Armor Override Controller with meaningful tactical overrides
        private static AnimatorOverrideController BuildPoliceArmorOverride(string path, AnimatorController baseController)
        {
            AnimatorOverrideController aoc = AssetDatabase.LoadAssetAtPath<AnimatorOverrideController>(path);
            if (aoc == null)
            {
                aoc = new AnimatorOverrideController(baseController);
                AssetDatabase.CreateAsset(aoc, path);
            }
            else
            {
                aoc.runtimeAnimatorController = baseController;
            }

            AnimationClip baseIdle   = LoadAndValidateClip("Anim_Idle", AnimationClipCategory.Idle, out _);
            AnimationClip armorIdle  = LoadAndValidateClip("Anim_CombatIdle", AnimationClipCategory.Combat, out _);
            AnimationClip baseLand   = LoadAndValidateClip("Anim_SoftLanding", AnimationClipCategory.Airborne, out _);
            AnimationClip armorLand  = LoadAndValidateClip("Anim_HeavyLanding", AnimationClipCategory.Airborne, out _);
            AnimationClip baseMelee  = LoadAndValidateClip("Anim_BasicMelee", AnimationClipCategory.Combat, out _);
            AnimationClip armorMelee = LoadAndValidateClip("Anim_HeavyMelee", AnimationClipCategory.Combat, out _);

            var overrides = new List<KeyValuePair<AnimationClip, AnimationClip>>();
            aoc.GetOverrides(overrides);
            for (int i = 0; i < overrides.Count; i++)
            {
                var orig = overrides[i].Key;
                if (orig == baseIdle && armorIdle != null)
                    overrides[i] = new KeyValuePair<AnimationClip, AnimationClip>(orig, armorIdle);
                else if (orig == baseLand && armorLand != null)
                    overrides[i] = new KeyValuePair<AnimationClip, AnimationClip>(orig, armorLand);
                else if (orig == baseMelee && armorMelee != null)
                    overrides[i] = new KeyValuePair<AnimationClip, AnimationClip>(orig, armorMelee);
            }
            aoc.ApplyOverrides(overrides);
            EditorUtility.SetDirty(aoc);
            return aoc;
        }

        private static void GenerateOrUpdateCharacterPrefab(
            string prefabName,
            string fbxFileName,
            RuntimeAnimatorController controller,
            PlayableCharacterID charID,
            float height,
            bool isOfficerOrArmor)
        {
            string modelPath = Path.Combine(ModelsDir, fbxFileName);
            GameObject modelAsset = AssetDatabase.LoadAssetAtPath<GameObject>(modelPath);
            if (modelAsset == null)
            {
                Debug.LogError($"[PrefabBuilder] Missing FBX asset at {modelPath}");
                return;
            }

            GameObject root = new GameObject(prefabName);
            GameObject modelInstance = (GameObject)PrefabUtility.InstantiatePrefab(modelAsset, root.transform);
            modelInstance.name = "Model";
            modelInstance.transform.localPosition = Vector3.zero;
            modelInstance.transform.localRotation = Quaternion.identity;

            // Grounding Alignment: compute actual lowest world-space AABB corner across all SkinnedMeshRenderers
            // (handles Blender -90 deg X child rotation cleanly so shoe soles sit at y = 0.005m)
            float minY = float.MaxValue;
            foreach (var smr in modelInstance.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                if (smr.sharedMesh == null) continue;
                Bounds b = smr.sharedMesh.bounds;
                for (int cx = -1; cx <= 1; cx += 2)
                for (int cy = -1; cy <= 1; cy += 2)
                for (int cz = -1; cz <= 1; cz += 2)
                {
                    Vector3 corner = b.center + Vector3.Scale(b.extents, new Vector3(cx, cy, cz));
                    Vector3 wCorner = smr.transform.TransformPoint(corner);
                    if (wCorner.y < minY) minY = wCorner.y;
                }
            }
            if (minY < float.MaxValue && Mathf.Abs(minY) > 0.002f && Mathf.Abs(minY) < 0.5f)
            {
                modelInstance.transform.localPosition = new Vector3(0f, -minY + 0.005f, 0f);
                Debug.Log($"[PrefabBuilder] {prefabName} 8-corner visual grounding offset applied: y = {-minY + 0.005f:F4}m (raw minY={minY:F4}m)");
            }

            ApplyCharacterSkinAndEyeMaterials(modelInstance, charID);

            // Configure Animator
            Animator anim = root.AddComponent<Animator>();
            Animator modelAnim = modelInstance.GetComponent<Animator>();
            if (modelAnim != null && modelAnim.avatar != null)
            {
                anim.avatar = modelAnim.avatar;
                Object.DestroyImmediate(modelAnim);
            }
            anim.runtimeAnimatorController = controller;
            anim.applyRootMotion = false;

            // CharacterController (skinWidth compensated in center.y so root.y == 0 on ground)
            CharacterController cc = root.AddComponent<CharacterController>();
            cc.radius = 0.35f;
            cc.height = height;
            cc.skinWidth = 0.02f;
            cc.center = new Vector3(0f, height * 0.5f + cc.skinWidth, 0f);
            cc.stepOffset = 0.40f;
            cc.slopeLimit = 45f;

            // Centralized Gameplay & Animation Controllers
            var pc = root.AddComponent<CentralizedPlayerController>();
            pc.SetCharacterID(charID);
            root.AddComponent<GravityReceiver>();
            root.AddComponent<CharacterPersonalSpace>();
            root.AddComponent<CharacterAnimationController>();
            root.AddComponent<HumanBiomechanicsController>();
            root.AddComponent<FacialExpressionController>();
            root.AddComponent<PoseDrivenMuscleController>();
            root.AddComponent<HumanoidRagdollController>();
            root.AddComponent<SecondarySpringBone>();
            root.AddComponent<PlayerCombatController>();
            var ai = root.AddComponent<CharacterAIController>();
            ai.SetCharacterID(charID);

            if (isOfficerOrArmor)
            {
                var officerCtrl = root.AddComponent<OfficerMehazodeController>();
                if (prefabName == "PF_OfficerLourduraj")
                {
                    GameObject armorFbx = AssetDatabase.LoadAssetAtPath<GameObject>(Path.Combine(ModelsDir, "PoliceArmor.fbx"));
                    GameObject mechFbx  = AssetDatabase.LoadAssetAtPath<GameObject>(Path.Combine(ModelsDir, "Mehazode_PZ01.fbx"));
                    GameObject armorInst = null;
                    GameObject mechInst = null;
                    if (armorFbx != null)
                    {
                        armorInst = (GameObject)PrefabUtility.InstantiatePrefab(armorFbx, root.transform);
                        armorInst.name = "PoliceArmorRoot";
                        armorInst.transform.localPosition = Vector3.zero;
                        armorInst.SetActive(false);
                    }
                    if (mechFbx != null)
                    {
                        mechInst = (GameObject)PrefabUtility.InstantiatePrefab(mechFbx, root.transform);
                        mechInst.name = "MehazodeRoot";
                        mechInst.transform.localPosition = Vector3.zero;
                        mechInst.SetActive(false);
                    }
                    officerCtrl.RegisterModeRoots(armorInst, mechInst);
                }
            }
            else if (charID == PlayableCharacterID.StrengthHeroRaj)
                root.AddComponent<StrengthHeroRajController>();
            else if (charID == PlayableCharacterID.WaterGirl)
                root.AddComponent<WaterGirlController>();

            // Camera Target
            GameObject camTarget = new GameObject("CameraTarget");
            camTarget.transform.SetParent(root.transform);
            camTarget.transform.localPosition = new Vector3(0f, height * 0.85f, 0f);

            string prefabPath = Path.Combine(PrefabsDir, $"{prefabName}.prefab");
            PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
            Object.DestroyImmediate(root);
            Debug.Log($"[PrefabBuilder] Generated/updated functional prefab -> {prefabPath}");
        }

        private static void ApplyCharacterSkinAndEyeMaterials(GameObject modelInstance, PlayableCharacterID charID)
        {
            string matDir = "Assets/Art/Materials/Characters";
            if (!AssetDatabase.IsValidFolder(matDir))
            {
                if (!AssetDatabase.IsValidFolder("Assets/Art/Materials"))
                    AssetDatabase.CreateFolder("Assets/Art", "Materials");
                AssetDatabase.CreateFolder("Assets/Art/Materials", "Characters");
            }

            string skinTexName = charID == PlayableCharacterID.StrengthHeroRaj
                ? "T_Raj_Skin_Diffuse.png"
                : charID == PlayableCharacterID.WaterGirl
                    ? "T_WaterGirl_Skin_Diffuse.png"
                    : "T_Officer_Skin_Diffuse.png";

            Texture2D skinDiffuse = AssetDatabase.LoadAssetAtPath<Texture2D>($"Assets/Art/Textures/Characters/{skinTexName}");
            Texture2D skinNormal  = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/Textures/Characters/T_Human_Skin_Normal.png");
            string eyeTexName = charID == PlayableCharacterID.WaterGirl ? "T_Eye_Azure.png" : "T_Eye_Brown.png";
            Texture2D eyeDiffuse  = AssetDatabase.LoadAssetAtPath<Texture2D>($"Assets/Art/Textures/Characters/{eyeTexName}");
            Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
            if (urpLit == null) return;

            foreach (var smr in modelInstance.GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                var mats = smr.sharedMaterials;
                bool changed = false;
                for (int i = 0; i < mats.Length; i++)
                {
                    Material src = mats[i];
                    if (src == null) continue;
                    string mn = src.name;
                    if (mn.Contains("Skin") && skinDiffuse != null)
                    {
                        string outMatPath = $"{matDir}/M_{charID}_PBR_Skin.mat";
                        Material pbr = AssetDatabase.LoadAssetAtPath<Material>(outMatPath);
                        if (pbr == null)
                        {
                            pbr = new Material(urpLit);
                            AssetDatabase.CreateAsset(pbr, outMatPath);
                        }
                        pbr.SetTexture("_BaseMap", skinDiffuse);
                        pbr.SetColor("_BaseColor", Color.white);
                        if (skinNormal != null)
                        {
                            pbr.SetTexture("_BumpMap", skinNormal);
                            pbr.SetFloat("_BumpScale", 0.28f);
                            pbr.EnableKeyword("_NORMALMAP");
                        }
                        pbr.SetFloat("_Metallic", 0f);
                        pbr.SetFloat("_Smoothness", 0.36f);
                        EditorUtility.SetDirty(pbr);
                        mats[i] = pbr;
                        changed = true;
                    }
                    else if (mn.Contains("Beard"))
                    {
                        string outBeardPath = $"{matDir}/M_{charID}_Beard.mat";
                        Material beardMat = AssetDatabase.LoadAssetAtPath<Material>(outBeardPath);
                        if (beardMat == null)
                        {
                            beardMat = new Material(urpLit);
                            AssetDatabase.CreateAsset(beardMat, outBeardPath);
                        }
                        if (skinDiffuse != null) beardMat.SetTexture("_BaseMap", skinDiffuse);
                        beardMat.SetColor("_BaseColor", new Color(0.28f, 0.22f, 0.19f, 1f));
                        if (skinNormal != null)
                        {
                            beardMat.SetTexture("_BumpMap", skinNormal);
                            beardMat.SetFloat("_BumpScale", 0.35f);
                            beardMat.EnableKeyword("_NORMALMAP");
                        }
                        beardMat.SetFloat("_Metallic", 0f);
                        beardMat.SetFloat("_Smoothness", 0.22f);
                        EditorUtility.SetDirty(beardMat);
                        mats[i] = beardMat;
                        changed = true;
                    }
                    else if (mn.Contains("low-poly"))
                    {
                        string outEyePath = $"{matDir}/M_{charID}_Eye.mat";
                        Material eyeMat = AssetDatabase.LoadAssetAtPath<Material>(outEyePath);
                        if (eyeMat == null)
                        {
                            eyeMat = new Material(urpLit);
                            AssetDatabase.CreateAsset(eyeMat, outEyePath);
                        }
                        if (eyeDiffuse != null) eyeMat.SetTexture("_BaseMap", eyeDiffuse);
                        eyeMat.SetColor("_BaseColor", Color.white);
                        eyeMat.SetFloat("_Smoothness", 0.85f);
                        eyeMat.SetFloat("_Metallic", 0f);
                        EditorUtility.SetDirty(eyeMat);
                        mats[i] = eyeMat;
                        changed = true;
                    }
                }
                if (changed) smr.sharedMaterials = mats;
            }
        }
    }
}
