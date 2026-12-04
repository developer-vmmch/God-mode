// CharacterModelImporter.cs — POWER UNKNOWN V0.4.0 (Phase 04)
// CSVS IT Tech — Genuine Skeletal Animation Importer, Validator, Animator Builder & Prefab Generator
// Replaces all Phase 03 placeholder curves with real Blender skeletal FBX clips.

using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;
using System.IO;
using System.Collections.Generic;
using CSVS.GodMode.Animation;
using CSVS.GodMode.Characters;

namespace CSVS.GodMode.Editor
{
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

        [MenuItem("Power Unknown/Phase 04/Build Genuine Animators & Character Prefabs")]
        public static void BuildAllCharacterAnimatorsAndPrefabs()
        {
            Directory.CreateDirectory(AnimDir);
            Directory.CreateDirectory(PrefabsDir);

            // 1. Create Upper-Body AvatarMask
            AvatarMask upperMask = CreateOrUpdateUpperBodyMask(Path.Combine(AnimDir, "UpperBodyMask.mask"));

            // 2. Build Animator Controllers using genuine FBX skeletal clips
            var acOfficer = BuildCharacterAnimator(
                Path.Combine(AnimDir, "AC_OfficerLourduraj.controller"),
                upperMask,
                "Anim_Idle", "Anim_Run", "Anim_SoftLanding"
            );

            var acRaj = BuildCharacterAnimator(
                Path.Combine(AnimDir, "AC_StrengthHeroRaj.controller"),
                upperMask,
                "Anim_Raj_Idle", "Anim_Raj_Run", "Anim_HeavyLanding"
            );

            var acWater = BuildCharacterAnimator(
                Path.Combine(AnimDir, "AC_WaterGirl.controller"),
                upperMask,
                "Anim_WaterGirl_Idle", "Anim_WaterGirl_Run", "Anim_SoftLanding"
            );

            // 3. Build AnimatorOverrideController for Police Armor
            BuildPoliceArmorOverride(Path.Combine(AnimDir, "AOC_PoliceArmor.overrideController"), acOfficer);

            // 4. Generate Functional Character Prefabs
            GenerateCharacterPrefab("PF_OfficerLourduraj", "OfficerLourduraj.fbx", acOfficer, PlayableCharacterID.OfficerLourduraj, 1.82f, true);
            GenerateCharacterPrefab("PF_PoliceArmor", "PoliceArmor.fbx", acOfficer, PlayableCharacterID.OfficerLourduraj, 1.84f, true);
            GenerateCharacterPrefab("PF_StrengthHeroRaj", "StrengthHeroRaj.fbx", acRaj, PlayableCharacterID.StrengthHeroRaj, 1.96f, false);
            GenerateCharacterPrefab("PF_WaterGirl", "WaterGirl.fbx", acWater, PlayableCharacterID.WaterGirl, 1.71f, false);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Phase 04] Successfully built genuine Animator Controllers and functional Character Prefabs.");
        }

        public static AnimationClip LoadAndValidateClip(string clipFbxName)
        {
            string path = Path.Combine(ClipsDir, $"{clipFbxName}.fbx");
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
                Debug.LogError($"[AnimationValidator] Missing AnimationClip in {path}");
                return null;
            }

            if (!ValidateNonPlaceholderClip(foundClip))
            {
                Debug.LogError($"[AnimationValidator] Rejected placeholder/empty clip: {foundClip.name}");
                return null;
            }

            return foundClip;
        }

        public static bool ValidateNonPlaceholderClip(AnimationClip clip)
        {
            if (clip == null || clip.empty || clip.length <= 0.05f)
                return false;

            EditorCurveBinding[] bindings = AnimationUtility.GetCurveBindings(clip);
            if (bindings == null || bindings.Length == 0)
                return false;

            bool hasRealMotion = false;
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

                if (maxVal - minVal > 0.001f)
                {
                    hasRealMotion = true;
                    break;
                }
            }

            return hasRealMotion;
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

        private static AnimatorController BuildCharacterAnimator(
            string controllerPath,
            AvatarMask upperMask,
            string idleName,
            string runName,
            string landName)
        {
            AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);

            controller.AddParameter("MoveSpeed", AnimatorControllerParameterType.Float);
            controller.AddParameter("MoveX", AnimatorControllerParameterType.Float);
            controller.AddParameter("MoveY", AnimatorControllerParameterType.Float);
            controller.AddParameter("Grounded", AnimatorControllerParameterType.Bool);
            controller.AddParameter("VerticalVelocity", AnimatorControllerParameterType.Float);
            controller.AddParameter("Sprinting", AnimatorControllerParameterType.Bool);
            controller.AddParameter("CombatState", AnimatorControllerParameterType.Int);
            controller.AddParameter("CharacterMode", AnimatorControllerParameterType.Int);
            controller.AddParameter("AbilityState", AnimatorControllerParameterType.Int);

            AnimationClip idleClip = LoadAndValidateClip(idleName);
            AnimationClip walkFwd = LoadAndValidateClip("Anim_WalkForward");
            AnimationClip walkBwd = LoadAndValidateClip("Anim_WalkBackward");
            AnimationClip strafeL = LoadAndValidateClip("Anim_StrafeLeft");
            AnimationClip strafeR = LoadAndValidateClip("Anim_StrafeRight");
            AnimationClip jogClip = LoadAndValidateClip("Anim_Jog");
            AnimationClip runClip = LoadAndValidateClip(runName);
            AnimationClip sprintClip = LoadAndValidateClip("Anim_Sprint");
            AnimationClip jumpStart = LoadAndValidateClip("Anim_JumpStart");
            AnimationClip falling = LoadAndValidateClip("Anim_Falling");
            AnimationClip landing = LoadAndValidateClip(landName);
            AnimationClip combatIdle = LoadAndValidateClip("Anim_CombatIdle");
            AnimationClip basicMelee = LoadAndValidateClip("Anim_BasicMelee");
            AnimationClip heavyMelee = LoadAndValidateClip("Anim_HeavyMelee");
            AnimationClip blockClip = LoadAndValidateClip("Anim_Block");

            AnimatorStateMachine rootSM = controller.layers[0].stateMachine;

            // 2D Freeform Directional Blend Tree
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

            // Sprint State
            AnimatorState sprintState = rootSM.AddState("Sprint");
            sprintState.motion = sprintClip;

            var toSprint = locomotionState.AddTransition(sprintState);
            toSprint.AddCondition(AnimatorConditionMode.If, 0f, "Sprinting");
            toSprint.AddCondition(AnimatorConditionMode.Greater, 0.7f, "MoveSpeed");
            toSprint.hasExitTime = false;
            toSprint.duration = 0.12f;

            var fromSprint = sprintState.AddTransition(locomotionState);
            fromSprint.AddCondition(AnimatorConditionMode.IfNot, 0f, "Sprinting");
            fromSprint.hasExitTime = false;
            fromSprint.duration = 0.15f;

            // Jump / Fall / Landing States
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

            var jumpToFall = jumpState.AddTransition(fallState);
            jumpToFall.hasExitTime = true;
            jumpToFall.exitTime = 0.85f;
            jumpToFall.duration = 0.1f;

            var fallToLand = fallState.AddTransition(landState);
            fallToLand.AddCondition(AnimatorConditionMode.If, 0f, "Grounded");
            fallToLand.hasExitTime = false;
            fallToLand.duration = 0.06f;

            var landToLoc = landState.AddTransition(locomotionState);
            landToLoc.hasExitTime = true;
            landToLoc.exitTime = 0.75f;
            landToLoc.duration = 0.12f;

            // Upper-Body Combat Layer (Masked, weight 0 by default until combat state > 0)
            controller.AddLayer("UpperBodyCombat");
            var layers = controller.layers;
            layers[1].avatarMask = upperMask;
            layers[1].defaultWeight = 0f;
            controller.layers = layers;

            AnimatorStateMachine combatSM = controller.layers[1].stateMachine;
            AnimatorState cIdle = combatSM.AddState("CombatIdle");
            cIdle.motion = combatIdle;
            AnimatorState cBasic = combatSM.AddState("BasicMelee");
            cBasic.motion = basicMelee;
            AnimatorState cHeavy = combatSM.AddState("HeavyMelee");
            cHeavy.motion = heavyMelee;
            AnimatorState cBlock = combatSM.AddState("Block");
            cBlock.motion = blockClip;

            var toBasic = cIdle.AddTransition(cBasic);
            toBasic.AddCondition(AnimatorConditionMode.Equals, 1, "CombatState");
            toBasic.hasExitTime = false;
            toBasic.duration = 0.08f;

            var basicBack = cBasic.AddTransition(cIdle);
            basicBack.hasExitTime = true;
            basicBack.exitTime = 0.9f;
            basicBack.duration = 0.1f;

            var toHeavy = cIdle.AddTransition(cHeavy);
            toHeavy.AddCondition(AnimatorConditionMode.Equals, 2, "CombatState");
            toHeavy.hasExitTime = false;
            toHeavy.duration = 0.1f;

            var heavyBack = cHeavy.AddTransition(cIdle);
            heavyBack.hasExitTime = true;
            heavyBack.exitTime = 0.9f;
            heavyBack.duration = 0.12f;

            var toBlock = cIdle.AddTransition(cBlock);
            toBlock.AddCondition(AnimatorConditionMode.Equals, 3, "CombatState");
            toBlock.hasExitTime = false;
            toBlock.duration = 0.08f;

            var blockBack = cBlock.AddTransition(cIdle);
            blockBack.AddCondition(AnimatorConditionMode.NotEqual, 3, "CombatState");
            blockBack.hasExitTime = false;
            blockBack.duration = 0.1f;

            return controller;
        }

        private static void BuildPoliceArmorOverride(string path, AnimatorController baseController)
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
            EditorUtility.SetDirty(aoc);
        }

        private static void GenerateCharacterPrefab(
            string prefabName,
            string fbxFileName,
            AnimatorController controller,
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

            // CharacterController
            CharacterController cc = root.AddComponent<CharacterController>();
            cc.radius = 0.35f;
            cc.height = height;
            cc.center = new Vector3(0f, height * 0.5f, 0f);
            cc.stepOffset = 0.40f;
            cc.slopeLimit = 45f;

            // Centralized Gameplay & Animation Controllers
            var pc = root.AddComponent<CentralizedPlayerController>();
            pc.SetCharacterID(charID);
            root.AddComponent<CharacterAnimationController>();
            root.AddComponent<CharacterAIController>();

            if (isOfficerOrArmor)
                root.AddComponent<OfficerMehazodeController>();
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
            Debug.Log($"[PrefabBuilder] Generated functional prefab -> {prefabPath}");
        }
    }
}
