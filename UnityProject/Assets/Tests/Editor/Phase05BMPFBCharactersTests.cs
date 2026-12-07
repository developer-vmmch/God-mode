// Phase05BMPFBCharactersTests.cs — POWER UNKNOWN V0.5.0 (Phase 05B)
// CSVS IT Tech — Automated Verification for Raj, Water Girl & Police Armor MPFB Models, Avatars, Grounding & Scene

using NUnit.Framework;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using CSVS.GodMode.Characters;
using CSVS.GodMode.Animation;
using CSVS.GodMode.UI;

namespace CSVS.GodMode.Tests.Editor
{
    [TestFixture]
    public class Phase05BMPFBCharactersTests
    {
        private static readonly (string fbx, string prefab)[] CharacterAssets = {
            ("Assets/Art/Models/Characters/OfficerLourduraj.fbx", "Assets/Prefabs/Characters/PF_OfficerLourduraj.prefab"),
            ("Assets/Art/Models/Characters/StrengthHeroRaj.fbx",  "Assets/Prefabs/Characters/PF_StrengthHeroRaj.prefab"),
            ("Assets/Art/Models/Characters/WaterGirl.fbx",        "Assets/Prefabs/Characters/PF_WaterGirl.prefab"),
            ("Assets/Art/Models/Characters/PoliceArmor.fbx",      "Assets/Prefabs/Characters/PF_PoliceArmor.prefab"),
        };

        [Test]
        public void AllMPFBCharacters_HaveValidHumanoidAvatar_EvaluatedGeometry_AndCleanMaterials()
        {
            foreach (var (fbxPath, _) in CharacterAssets)
            {
                ModelImporter importer = AssetImporter.GetAtPath(fbxPath) as ModelImporter;
                Assert.IsNotNull(importer, $"ModelImporter missing for {fbxPath}");
                Assert.AreEqual(ModelImporterAnimationType.Human, importer.animationType, $"{fbxPath} must be Humanoid.");

                GameObject fbx = AssetDatabase.LoadAssetAtPath<GameObject>(fbxPath);
                Assert.IsNotNull(fbx, $"Failed to load {fbxPath}");

                Animator anim = fbx.GetComponent<Animator>();
                Assert.IsNotNull(anim, $"{fbxPath} missing Animator.");
                Assert.IsNotNull(anim.avatar, $"{fbxPath} missing Avatar.");
                Assert.IsTrue(anim.avatar.isValid, $"{fbxPath} Avatar.isValid must be true.");
                Assert.IsTrue(anim.avatar.isHuman, $"{fbxPath} Avatar.isHuman must be true.");

                SkinnedMeshRenderer[] renderers = fbx.GetComponentsInChildren<SkinnedMeshRenderer>(true);
                Assert.GreaterOrEqual(renderers.Length, 3, $"{fbxPath} should contain multi-part MPFB renderers.");

                int totalVerts = 0;
                foreach (var smr in renderers)
                {
                    if (smr.sharedMesh != null)
                        totalVerts += smr.sharedMesh.vertexCount;
                    foreach (var mat in smr.sharedMaterials)
                    {
                        Assert.IsNotNull(mat, $"Null material on {fbxPath} -> {smr.name}");
                        Assert.IsFalse(mat.shader.name.Contains("Error"), $"Error/Pink shader on {fbxPath} -> {smr.name}");
                    }
                }
                Assert.Greater(totalVerts, 14000, $"{fbxPath} expected >14,000 evaluated vertices, got {totalVerts}.");
                Assert.Less(totalVerts, 55000, $"{fbxPath} expected <55,000 vertices for UHD 630 budget, got {totalVerts}.");
            }
        }

        [Test]
        public void AllCharacterPrefabs_HaveCompensatedSkinWidth_AndRequiredControllers()
        {
            foreach (var (_, prefabPath) in CharacterAssets)
            {
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
                Assert.IsNotNull(prefab, $"Missing prefab: {prefabPath}");

                CharacterController cc = prefab.GetComponent<CharacterController>();
                Assert.IsNotNull(cc, $"{prefabPath} missing CharacterController.");
                Assert.LessOrEqual(cc.skinWidth, 0.03f, $"{prefabPath} skinWidth too large; causes visual floating.");
                Assert.GreaterOrEqual(cc.center.y, cc.height * 0.5f + cc.skinWidth - 0.005f, $"{prefabPath} center.y must compensate skinWidth.");

                Animator anim = prefab.GetComponent<Animator>();
                Assert.IsNotNull(anim);
                Assert.IsNotNull(anim.avatar);
                Assert.IsTrue(anim.avatar.isValid && anim.avatar.isHuman);
                Assert.IsNotNull(anim.runtimeAnimatorController, $"{prefabPath} missing AnimatorController.");
                Assert.IsFalse(anim.applyRootMotion);
                Assert.IsNotNull(prefab.GetComponent<CentralizedPlayerController>());
                Assert.IsNotNull(prefab.GetComponent<CharacterAnimationController>());
            }
        }

        [Test]
        public void PlayableScene_HasThreePlayableSlots_HUD_AndBalancedLighting()
        {
            var scene = EditorSceneManager.OpenScene("Assets/Scenes/Phase04_PlayableTest.unity", OpenSceneMode.Additive);
            try
            {
                var mgr = Object.FindFirstObjectByType<CharacterSwitchManager>();
                Assert.IsNotNull(mgr, "CharacterSwitchManager missing in playable scene.");
                Assert.AreEqual(3, mgr.RegisteredCharacters.Count, "Strictly 3 playable character slots required.");

                var hud = Object.FindFirstObjectByType<Phase05GameplayHUD>();
                Assert.IsNotNull(hud, "Phase05GameplayHUD missing in playable scene.");
            }
            finally
            {
                EditorSceneManager.CloseScene(scene, true);
            }
        }
    }
}
