// Phase05AMPFBOfficerTests.cs — POWER UNKNOWN V0.5.0 (Phase 05A)
// CSVS IT Tech — Automated Verification for MPFB 2.0.18 Officer Lourduraj Import, Avatar & Prefab

using NUnit.Framework;
using UnityEngine;
using UnityEditor;
using CSVS.GodMode.Characters;
using CSVS.GodMode.Animation;

namespace CSVS.GodMode.Tests.Editor
{
    [TestFixture]
    public class Phase05AMPFBOfficerTests
    {
        private const string OfficerFbxPath    = "Assets/Art/Models/Characters/OfficerLourduraj.fbx";
        private const string OfficerPrefabPath = "Assets/Prefabs/Characters/PF_OfficerLourduraj.prefab";

        [Test]
        public void MPFBOfficerFBX_HasValidHumanoidAvatarAndTotalGeometry()
        {
            ModelImporter importer = AssetImporter.GetAtPath(OfficerFbxPath) as ModelImporter;
            Assert.IsNotNull(importer, "OfficerLourduraj.fbx ModelImporter not found.");
            Assert.AreEqual(ModelImporterAnimationType.Human, importer.animationType, "MPFB Officer must be Humanoid.");

            GameObject fbx = AssetDatabase.LoadAssetAtPath<GameObject>(OfficerFbxPath);
            Assert.IsNotNull(fbx, "OfficerLourduraj.fbx failed to load.");

            Animator anim = fbx.GetComponent<Animator>();
            Assert.IsNotNull(anim, "MPFB Officer FBX missing Animator.");
            Assert.IsNotNull(anim.avatar, "MPFB Officer FBX missing Avatar.");
            Assert.IsTrue(anim.avatar.isValid, "MPFB Officer Avatar.isValid must be true.");
            Assert.IsTrue(anim.avatar.isHuman, "MPFB Officer Avatar.isHuman must be true.");

            SkinnedMeshRenderer[] renderers = fbx.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            Assert.GreaterOrEqual(renderers.Length, 4, "MPFB Officer should include body, clothing, hair, and boots renderers.");

            int totalVerts = 0;
            foreach (var smr in renderers)
            {
                if (smr.sharedMesh != null)
                    totalVerts += smr.sharedMesh.vertexCount;
                foreach (var mat in smr.sharedMaterials)
                {
                    Assert.IsNotNull(mat, $"Null material detected on {smr.name}.");
                    Assert.IsFalse(mat.shader.name.Contains("Error"), $"Error/Pink shader detected on {smr.name}.");
                }
            }
            Assert.Greater(totalVerts, 18000, $"Expected >18,000 total evaluated vertices (visible body+clothing+hair+boots), got {totalVerts}.");
            Assert.Less(totalVerts, 45000, $"Expected <45,000 total vertices for UHD 630 budget, got {totalVerts}.");
        }

        [Test]
        public void MPFBOfficerPrefab_HasRequiredComponentsAndController()
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(OfficerPrefabPath);
            Assert.IsNotNull(prefab, "PF_OfficerLourduraj.prefab missing.");

            Animator anim = prefab.GetComponent<Animator>();
            Assert.IsNotNull(anim);
            Assert.IsNotNull(anim.avatar);
            Assert.IsTrue(anim.avatar.isValid && anim.avatar.isHuman);
            Assert.IsNotNull(anim.runtimeAnimatorController, "PF_OfficerLourduraj missing AnimatorController.");
            Assert.IsFalse(anim.applyRootMotion, "applyRootMotion must be false for CentralizedPlayerController.");

            Assert.IsNotNull(prefab.GetComponent<CharacterController>());
            Assert.IsNotNull(prefab.GetComponent<CentralizedPlayerController>());
            Assert.IsNotNull(prefab.GetComponent<CharacterAnimationController>());
            Assert.IsNotNull(prefab.GetComponent<OfficerMehazodeController>());
            Assert.IsNotNull(prefab.transform.Find("CameraTarget"), "CameraTarget child missing.");
        }
    }
}
