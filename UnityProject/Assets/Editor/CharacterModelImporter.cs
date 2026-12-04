// CharacterModelImporter.cs — POWER UNKNOWN V0.4.0 (Phase 03)
// CSVS IT Tech — Automated FBX Humanoid Avatar & Animator Controller Generator

using UnityEngine;
using UnityEditor;
using UnityEditor.Animations;
using System.IO;

namespace CSVS.GodMode.Editor
{
    public class CharacterModelImporter : AssetPostprocessor
    {
        private void OnPreprocessModel()
        {
            if (assetPath.Contains("Art/Models/Characters/"))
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
    }

    public static class CharacterAnimatorBuilder
    {
        [MenuItem("Power Unknown/Phase 03/Build Animator Controllers & Prefabs")]
        public static void BuildAllCharacterAnimators()
        {
            string animDir = "Assets/Art/Animations";
            if (!Directory.Exists(animDir)) Directory.CreateDirectory(animDir);

            BuildBaseCharacterAnimator(Path.Combine(animDir, "AC_OfficerLourduraj.controller"), "Officer");
            BuildBaseCharacterAnimator(Path.Combine(animDir, "AC_StrengthHeroRaj.controller"), "Raj");
            BuildBaseCharacterAnimator(Path.Combine(animDir, "AC_WaterGirl.controller"), "WaterGirl");

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Phase 03] Built all 3 Character Animator Controllers with 2D Blend Trees and Parameters.");
        }

        private static void BuildBaseCharacterAnimator(string controllerPath, string heroTag)
        {
            AnimatorController controller = AnimatorController.CreateAnimatorControllerAtPath(controllerPath);

            // 1. Add Required Parameters
            controller.AddParameter("MoveSpeed", AnimatorControllerParameterType.Float);
            controller.AddParameter("MoveX", AnimatorControllerParameterType.Float);
            controller.AddParameter("MoveY", AnimatorControllerParameterType.Float);
            controller.AddParameter("Grounded", AnimatorControllerParameterType.Bool);
            controller.AddParameter("VerticalVelocity", AnimatorControllerParameterType.Float);
            controller.AddParameter("Sprinting", AnimatorControllerParameterType.Bool);
            controller.AddParameter("CombatState", AnimatorControllerParameterType.Int);
            controller.AddParameter("CharacterMode", AnimatorControllerParameterType.Int);
            controller.AddParameter("AbilityState", AnimatorControllerParameterType.Int);

            // 2. Base Locomotion Layer
            AnimatorStateMachine rootStateMachine = controller.layers[0].stateMachine;

            // Create 2D Freeform Directional Blend Tree for Locomotion
            BlendTree locomotionTree;
            AnimatorState locomotionState = controller.CreateBlendTreeInController("Locomotion_BlendTree", out locomotionTree, 0);
            locomotionTree.blendType = BlendTreeType.FreeformDirectional2D;
            locomotionTree.blendParameter = "MoveX";
            locomotionTree.blendParameterY = "MoveY";

            // Create Procedural Placeholder Clips so Animator is 100% valid & testable
            AnimationClip idleClip = CreateProceduralClip($"Idle_{heroTag}", 1.0f);
            AnimationClip walkClip = CreateProceduralClip($"Walk_{heroTag}", 0.8f);
            AnimationClip runClip  = CreateProceduralClip($"Run_{heroTag}", 0.6f);
            AnimationClip jumpClip = CreateProceduralClip($"Jump_{heroTag}", 0.5f);

            string clipFolder = "Assets/Art/Animations/Clips";
            if (!Directory.Exists(clipFolder)) Directory.CreateDirectory(clipFolder);
            AssetDatabase.CreateAsset(idleClip, Path.Combine(clipFolder, $"Idle_{heroTag}.anim"));
            AssetDatabase.CreateAsset(walkClip, Path.Combine(clipFolder, $"Walk_{heroTag}.anim"));
            AssetDatabase.CreateAsset(runClip, Path.Combine(clipFolder, $"Run_{heroTag}.anim"));
            AssetDatabase.CreateAsset(jumpClip, Path.Combine(clipFolder, $"Jump_{heroTag}.anim"));

            locomotionTree.AddChild(idleClip, new Vector2(0f, 0f));
            locomotionTree.AddChild(walkClip, new Vector2(0f, 0.5f));
            locomotionTree.AddChild(runClip,  new Vector2(0f, 1.0f));
            locomotionTree.AddChild(walkClip, new Vector2(-0.5f, 0f));
            locomotionTree.AddChild(walkClip, new Vector2(0.5f, 0f));
            locomotionTree.AddChild(walkClip, new Vector2(0f, -0.5f));

            // Airborne / Jump State
            AnimatorState airborneState = rootStateMachine.AddState("Airborne");
            airborneState.motion = jumpClip;

            var toAir = locomotionState.AddTransition(airborneState);
            toAir.AddCondition(AnimatorConditionMode.IfNot, 0f, "Grounded");
            toAir.duration = 0.1f;

            var toGround = airborneState.AddTransition(locomotionState);
            toGround.AddCondition(AnimatorConditionMode.If, 0f, "Grounded");
            toGround.duration = 0.15f;

            // 3. Upper Body Combat Layer
            controller.AddLayer("UpperBodyCombat");
            var layers = controller.layers;
            layers[1].defaultWeight = 1.0f;
            controller.layers = layers;
        }

        private static AnimationClip CreateProceduralClip(string clipName, float length)
        {
            AnimationClip clip = new AnimationClip { name = clipName, frameRate = 30f };
            AnimationCurve curve = AnimationCurve.EaseInOut(0f, 0f, length, 0f);
            clip.SetCurve("", typeof(Transform), "localPosition.y", curve);
            var settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = true;
            AnimationUtility.SetAnimationClipSettings(clip, settings);
            return clip;
        }
    }
}
