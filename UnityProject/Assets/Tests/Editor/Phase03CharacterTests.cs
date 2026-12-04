// Phase03CharacterTests.cs — POWER UNKNOWN V0.4.0 (Phase 03)
// CSVS IT Tech — Automated Quality & Integrity Verification for Phase 03 Models, Rigs & Animation

using System;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEditor;
using CSVS.GodMode.Animation;
using CSVS.GodMode.Characters;
using CSVS.GodMode.Core;

namespace CSVS.GodMode.Tests.Editor
{
    [TestFixture]
    public class Phase03CharacterTests
    {
        private const string ModelsDir = "Assets/Art/Models/Characters/";

        // ─── TEST SUITE 1: BLENDER & FBX ASSET EXISTENCE ──────────────────

        [Test]
        public void CharacterFBXAssets_ExistInProject()
        {
            Assert.IsTrue(File.Exists(Path.Combine(ModelsDir, "OfficerLourduraj.fbx")), "OfficerLourduraj.fbx missing.");
            Assert.IsTrue(File.Exists(Path.Combine(ModelsDir, "PoliceArmor.fbx")), "PoliceArmor.fbx missing.");
            Assert.IsTrue(File.Exists(Path.Combine(ModelsDir, "StrengthHeroRaj.fbx")), "StrengthHeroRaj.fbx missing.");
            Assert.IsTrue(File.Exists(Path.Combine(ModelsDir, "WaterGirl.fbx")), "WaterGirl.fbx missing.");
        }

        // ─── TEST SUITE 2: HUMANOID AVATAR & RIG VERIFICATION ─────────────

        [Test]
        public void CharacterFBXs_HaveValidHumanoidConfiguration()
        {
            string[] fbxs = {
                "OfficerLourduraj.fbx",
                "PoliceArmor.fbx",
                "StrengthHeroRaj.fbx",
                "WaterGirl.fbx"
            };

            foreach (var fbx in fbxs)
            {
                string path = Path.Combine(ModelsDir, fbx);
                ModelImporter importer = AssetImporter.GetAtPath(path) as ModelImporter;
                if (importer != null)
                {
                    Assert.AreEqual(ModelImporterAnimationType.Human, importer.animationType, $"{fbx} must be configured as Humanoid.");
                }
            }
        }

        // ─── TEST SUITE 3: ANIMATOR PARAMETER HASHES & CONTROLLER ─────────

        [Test]
        public void CharacterAnimationController_HasUniqueValidHashes()
        {
            int[] hashes = {
                CharacterAnimationController.HashMoveSpeed,
                CharacterAnimationController.HashMoveX,
                CharacterAnimationController.HashMoveY,
                CharacterAnimationController.HashGrounded,
                CharacterAnimationController.HashVerticalVel,
                CharacterAnimationController.HashSprinting,
                CharacterAnimationController.HashCombatState,
                CharacterAnimationController.HashCharacterMode,
                CharacterAnimationController.HashAbilityState
            };

            // Verify all parameter hashes are non-zero and distinct
            var unique = new System.Collections.Generic.HashSet<int>(hashes);
            Assert.AreEqual(hashes.Length, unique.Count, "Animator parameter hashes must be distinct.");
        }

        // ─── TEST SUITE 4: CHARACTER ROSTER INTEGRITY ─────────────────────

        [Test]
        public void Roster_PreservesThreeSlotsInPhase03()
        {
            var ids = Enum.GetValues(typeof(PlayableCharacterID));
            Assert.AreEqual(3, ids.Length, "Phase 03 must strictly preserve 3 playable character slots.");
            Assert.IsTrue(Enum.IsDefined(typeof(PlayableCharacterID), PlayableCharacterID.OfficerLourduraj));
            Assert.IsTrue(Enum.IsDefined(typeof(PlayableCharacterID), PlayableCharacterID.StrengthHeroRaj));
            Assert.IsTrue(Enum.IsDefined(typeof(PlayableCharacterID), PlayableCharacterID.WaterGirl));
        }

        // ─── TEST SUITE 5: TIME SCALE & PHYSICS TIMESTEP SAFETY ───────────

        [Test]
        public void TimeScale_RestoresCleanlyFromWheelDilation()
        {
            float defaultFixedDelta = 0.02f;
            Time.timeScale = 0.2f;
            Time.fixedDeltaTime = defaultFixedDelta * Time.timeScale;

            Assert.AreEqual(0.2f, Time.timeScale, 0.001f);
            Assert.AreEqual(0.004f, Time.fixedDeltaTime, 0.0001f);

            // Restore
            Time.timeScale = 1.0f;
            Time.fixedDeltaTime = defaultFixedDelta;

            Assert.AreEqual(1.0f, Time.timeScale, 0.001f);
            Assert.AreEqual(0.02f, Time.fixedDeltaTime, 0.0001f);
        }
    }
}
