// Phase05BGameplayAndGroundingTests.cs — POWER UNKNOWN V0.5.0 (Phase 05B)
// CSVS IT Tech — PlayMode Regression Tests: Grounding, 3-Character Switching, Camera Handoff, HUD & Animation

using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using CSVS.GodMode.Characters;
using CSVS.GodMode.Player;
using CSVS.GodMode.UI;

namespace CSVS.GodMode.Tests.Runtime
{
    public class Phase05BGameplayAndGroundingTests
    {
        [UnityTest]
        public IEnumerator PlayableScene_AllThreeCharacters_GroundProperly_SwitchSmoothly_AndUpdateCameraAndHUD()
        {
            yield return SceneManager.LoadSceneAsync("Phase04_PlayableTest", LoadSceneMode.Single);
            yield return null;

            // Let gravity & CharacterController settle for several frames
            for (int i = 0; i < 20; i++)
                yield return null;

            var switchMgr = CharacterSwitchManager.Instance;
            Assert.IsNotNull(switchMgr, "CharacterSwitchManager.Instance missing.");
            Assert.AreEqual(3, switchMgr.RegisteredCharacters.Count, "Exactly 3 playable characters expected.");

            var cam = Object.FindFirstObjectByType<ImprovedCameraController>();
            Assert.IsNotNull(cam, "ImprovedCameraController missing.");

            var hud = Object.FindFirstObjectByType<Phase05GameplayHUD>();
            Assert.IsNotNull(hud, "Phase05GameplayHUD missing.");

            var players = Object.FindObjectsByType<CentralizedPlayerController>(FindObjectsSortMode.None);
            Assert.AreEqual(3, players.Length, "Expected 3 CentralizedPlayerController instances (no duplicates).");

            // Verify all 3 characters (active + inactive) are grounded on y ~ 0.0 (not floating!)
            foreach (var pc in players)
            {
                Assert.Less(Mathf.Abs(pc.transform.position.y), 0.06f, $"{pc.CharacterID} is floating or sunken at y={pc.transform.position.y:F3}");
                var anim = pc.GetComponent<Animator>();
                Assert.IsNotNull(anim);
                Assert.IsTrue(anim.isHuman && anim.avatar != null && anim.avatar.isValid, $"{pc.CharacterID} Animator/Avatar invalid at runtime.");
            }

            // Initial HUD & Camera check for Officer Lourduraj
            Assert.AreEqual(PlayableCharacterID.OfficerLourduraj, switchMgr.ActiveCharacterID);
            Assert.IsTrue(hud.ActiveCharacterLabel.Contains("OFFICER"), $"HUD label was {hud.ActiveCharacterLabel}");

            // Switch to Strength Hero Raj (Slot 2)
            Assert.IsTrue(switchMgr.RequestSwitch(PlayableCharacterID.StrengthHeroRaj));
            yield return new WaitForSecondsRealtime(0.25f);
            Assert.AreEqual(PlayableCharacterID.StrengthHeroRaj, switchMgr.ActiveCharacterID);
            Assert.IsNotNull(cam.Target);
            Assert.AreEqual(PlayableCharacterID.StrengthHeroRaj, cam.Target.GetComponent<CentralizedPlayerController>().CharacterID);
            Assert.IsTrue(hud.ActiveCharacterLabel.Contains("RAJ"), $"HUD label did not update to Raj: {hud.ActiveCharacterLabel}");

            // Switch to Water Girl (Slot 3)
            Assert.IsTrue(switchMgr.RequestSwitch(PlayableCharacterID.WaterGirl));
            yield return new WaitForSecondsRealtime(0.25f);
            Assert.AreEqual(PlayableCharacterID.WaterGirl, switchMgr.ActiveCharacterID);
            Assert.AreEqual(PlayableCharacterID.WaterGirl, cam.Target.GetComponent<CentralizedPlayerController>().CharacterID);
            Assert.IsTrue(hud.ActiveCharacterLabel.Contains("WATER GIRL"), $"HUD label did not update to Water Girl: {hud.ActiveCharacterLabel}");

            // Switch back to Officer Lourduraj (Slot 1) and verify grounding remains intact
            Assert.IsTrue(switchMgr.RequestSwitch(PlayableCharacterID.OfficerLourduraj));
            yield return new WaitForSecondsRealtime(0.25f);
            Assert.AreEqual(PlayableCharacterID.OfficerLourduraj, switchMgr.ActiveCharacterID);

            foreach (var pc in players)
            {
                Assert.Less(Mathf.Abs(pc.transform.position.y), 0.06f, $"{pc.CharacterID} drifted vertically after switching: y={pc.transform.position.y:F3}");
            }
        }
    }
}
