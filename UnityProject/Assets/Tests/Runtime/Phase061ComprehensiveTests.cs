// Phase061ComprehensiveTests.cs — POWER UNKNOWN V0.6.1 (Phase 06.1J)
// CSVS IT Tech — PlayMode Regression Tests for Facial Recovery, Biomechanics,
// Locomotion (Crouch/Prone/Sit/Dodge), Combat/Shooting/Reload/Ammo Persistence,
// Ragdoll Clearance Recovery, Environmental Props, and Graphics Profiles.

using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using CSVS.GodMode.Animation;
using CSVS.GodMode.Characters;
using CSVS.GodMode.Combat;
using CSVS.GodMode.Core;
using CSVS.GodMode.Physics3D;

namespace CSVS.GodMode.Tests.Runtime
{
    public class Phase061ComprehensiveTests
    {
        [UnityTest]
        public IEnumerator CharacterFaceLab_AllThreeFaces_ValidMeshesAndMaterials()
        {
            var op = SceneManager.LoadSceneAsync("CharacterFaceLab");
            while (!op.isDone) yield return null;
            yield return null;

            var pcs = Object.FindObjectsByType<CentralizedPlayerController>(FindObjectsSortMode.None);
            Assert.GreaterOrEqual(pcs.Length, 3, "Expected all 3 playable characters in CharacterFaceLab");

            foreach (var pc in pcs)
            {
                var smrs = pc.GetComponentsInChildren<SkinnedMeshRenderer>(true);
                Assert.Greater(smrs.Length, 0);
                foreach (var smr in smrs)
                {
                    foreach (var mat in smr.sharedMaterials)
                    {
                        Assert.IsNotNull(mat, $"Null material on {pc.name}/{smr.name}");
                        Assert.AreNotEqual("Hidden/InternalErrorShader", mat.shader.name, $"Pink shader on {pc.name}");
                    }
                }

                var expr = pc.GetComponent<FacialExpressionController>();
                Assert.IsNotNull(expr);
                Assert.GreaterOrEqual(expr.DiscoveredBlendShapeCount, 12);
                expr.SetExpression(FacialExpression.Smile, 1.0f);
                yield return new WaitForSeconds(0.25f);
                Assert.Greater(expr.GetBlendShapeWeight("Smile"), 5f, $"Smile blendshape did not deform on {pc.name}");
            }
        }

        [UnityTest]
        public IEnumerator CombatControlsLab_Postures_Sitting_Crouch_Prone_Dodge()
        {
            var op = SceneManager.LoadSceneAsync("CombatControlsLab");
            while (!op.isDone) yield return null;
            yield return null;

            var mgr = CharacterSwitchManager.Instance;
            Assert.IsNotNull(mgr);
            mgr.SwitchImmediate(PlayableCharacterID.OfficerLourduraj);
            yield return null;
            CentralizedPlayerController officer = null;
            foreach (var c in Object.FindObjectsByType<CentralizedPlayerController>(FindObjectsSortMode.None))
            {
                if (c.CharacterID == PlayableCharacterID.OfficerLourduraj) { officer = c; break; }
            }
            Assert.IsNotNull(officer);

            // Crouch & Prone
            Assert.IsTrue(officer.ToggleCrouch());
            Assert.IsTrue(officer.IsCrouching);
            Assert.IsTrue(officer.ToggleCrouch());
            Assert.IsFalse(officer.IsCrouching);

            Assert.IsTrue(officer.ToggleProne());
            Assert.IsTrue(officer.IsProne);
            Assert.IsTrue(officer.ToggleProne());
            Assert.IsFalse(officer.IsProne);

            // Sit on bench & stand up
            var seat = Object.FindFirstObjectByType<InteractiveSeatAnchor>();
            Assert.IsNotNull(seat);
            officer.GetComponent<CharacterController>().enabled = false;
            officer.transform.position = seat.SeatWorldPosition - Vector3.up * 0.4f;
            officer.GetComponent<CharacterController>().enabled = true;
            Assert.IsTrue(officer.TrySitOrStand());
            Assert.IsTrue(officer.IsSitting);
            Assert.IsTrue(officer.StandUpFromSeat());
            Assert.IsFalse(officer.IsSitting);
            yield return new WaitForSeconds(0.1f);

            // Dodge
            Assert.IsTrue(officer.TryDodge(-Vector3.forward));
            Assert.IsTrue(officer.IsDodging);
            yield return new WaitForSeconds(0.35f);
            Assert.IsFalse(officer.IsDodging);
        }

        [UnityTest]
        public IEnumerator CombatControlsLab_Melee_Shooting_Reload_And_AmmoPersistence()
        {
            var op = SceneManager.LoadSceneAsync("CombatControlsLab");
            while (!op.isDone) yield return null;
            yield return null;

            var mgr = CharacterSwitchManager.Instance;
            Assert.IsNotNull(mgr);
            mgr.SwitchImmediate(PlayableCharacterID.OfficerLourduraj);
            yield return null;

            PlayerCombatController officerCombat = null;
            foreach (var c in Object.FindObjectsByType<PlayerCombatController>(FindObjectsSortMode.None))
            {
                var pc = c.GetComponent<CentralizedPlayerController>();
                if (pc != null && pc.CharacterID == PlayableCharacterID.OfficerLourduraj)
                    officerCombat = c;
            }
            Assert.IsNotNull(officerCombat);

            int startAmmo = officerCombat.CurrentAmmo;
            Assert.IsTrue(officerCombat.TryPrimaryAction());
            Assert.AreEqual(startAmmo - 1, officerCombat.CurrentAmmo);

            // Switch to Raj and back -> ammo must persist
            mgr.SwitchImmediate(PlayableCharacterID.StrengthHeroRaj);
            yield return null;
            mgr.SwitchImmediate(PlayableCharacterID.OfficerLourduraj);
            yield return null;
            Assert.AreEqual(startAmmo - 1, officerCombat.CurrentAmmo, "Ammo must not reset on character switch");

            // Reload
            Assert.IsTrue(officerCombat.TryStartReload());
            Assert.IsTrue(officerCombat.IsReloading);
            officerCombat.CompleteReload();
            Assert.IsFalse(officerCombat.IsReloading);
            Assert.AreEqual(officerCombat.MagazineSize, officerCombat.CurrentAmmo);

            // Duplicate-hit prevention on CombatTrainingTarget
            var target = Object.FindFirstObjectByType<CombatTrainingTarget>();
            Assert.IsNotNull(target);
            float hpBefore = target.CurrentHealth;
            Assert.IsTrue(target.TakeDamage(25f, Vector3.forward, 999));
            Assert.IsFalse(target.TakeDamage(25f, Vector3.forward, 999), "Duplicate attackEventId must be rejected");
            Assert.AreEqual(hpBefore - 25f, target.CurrentHealth, 0.01f);
        }

        [UnityTest]
        public IEnumerator CombatControlsLab_Biomechanics_Breakable_Door_And_Profiles()
        {
            var op = SceneManager.LoadSceneAsync("CombatControlsLab");
            while (!op.isDone) yield return null;
            yield return null;

            var bio = Object.FindFirstObjectByType<HumanBiomechanicsController>();
            Assert.IsNotNull(bio);
            yield return null;
            Assert.IsFalse(string.IsNullOrEmpty(bio.SupportFoot));

            var door = Object.FindFirstObjectByType<InteractiveDoor>();
            Assert.IsNotNull(door);
            bool open0 = door.IsOpen;
            door.ToggleDoor();
            Assert.AreNotEqual(open0, door.IsOpen);

            var brk = Object.FindFirstObjectByType<BreakablePhysicsProp>();
            Assert.IsNotNull(brk);
            brk.ApplyDamage(50f, brk.transform.position);
            Assert.IsTrue(brk.IsBroken);

            GraphicsProfileManager.ApplyProfile(GraphicsQualityProfile.Medium);
            Assert.AreEqual(GraphicsQualityProfile.Medium, GraphicsProfileManager.CurrentProfile);
            GraphicsProfileManager.ApplyProfile(GraphicsQualityProfile.Low);
            Assert.AreEqual(GraphicsQualityProfile.Low, GraphicsProfileManager.CurrentProfile);
        }
    }
}
