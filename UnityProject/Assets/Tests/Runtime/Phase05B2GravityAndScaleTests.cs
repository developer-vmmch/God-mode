// Phase05B2GravityAndScaleTests.cs — POWER UNKNOWN V0.5.0 (Phase 05B.2)
// CSVS IT Tech — Automated Tests for 3D GravityService, GravityVolumes, Character Scale, Shaders & Profiles

using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using CSVS.GodMode.Characters;
using CSVS.GodMode.Physics3D;
using CSVS.GodMode.Settings;

namespace CSVS.GodMode.Tests.Runtime
{
    public class Phase05B2GravityAndScaleTests
    {
        [Test]
        public void GravityService_Normal_Reduced_Zero_Overlapping_AndMultiCollider_RestoreCleanly()
        {
            Vector3 globalBefore = UnityEngine.Physics.gravity;

            var host = new GameObject("TestGravityEntity");
            var rb = host.AddComponent<Rigidbody>();
            rb.useGravity = true;
            var receiver = host.AddComponent<GravityReceiver>();

            var volLowObj = new GameObject("VolLow");
            volLowObj.AddComponent<BoxCollider>().isTrigger = true;
            var volLow = volLowObj.AddComponent<GravityVolume>();
            volLow.Configure(GravityProfile.CreateReduced(0.35f), 10);

            var volHighObj = new GameObject("VolHigh");
            volHighObj.AddComponent<BoxCollider>().isTrigger = true;
            var volHigh = volHighObj.AddComponent<GravityVolume>();
            volHigh.Configure(GravityProfile.CreateZero(), 25);

            // Multi-collider entry into volLow (2 colliders)
            receiver.EnterVolume(volLow);
            receiver.EnterVolume(volLow);
            Assert.AreEqual(GravityMode.Reduced, receiver.ActiveProfile.Mode);
            Assert.AreEqual(0.35f, receiver.ActiveProfile.GravityMultiplier, 0.001f);
            Assert.IsFalse(rb.useGravity, "Rigidbody.useGravity must be disabled while inside GravityVolume.");

            // Overlapping higher-priority zero-gravity volume
            receiver.EnterVolume(volHigh);
            Assert.AreEqual(GravityMode.Zero, receiver.ActiveProfile.Mode);
            Assert.AreEqual(0.0f, receiver.ActiveProfile.GravityMultiplier, 0.001f);

            // Exit higher-priority volume -> falls back cleanly to volLow (no division drift!)
            receiver.ExitVolume(volHigh);
            Assert.AreEqual(GravityMode.Reduced, receiver.ActiveProfile.Mode);
            Assert.AreEqual(0.35f, receiver.ActiveProfile.GravityMultiplier, 0.001f);

            // Exit 1st collider of volLow -> still inside because 2nd collider remains
            receiver.ExitVolume(volLow);
            Assert.IsTrue(receiver.IsInGravityVolume);

            // Exit 2nd collider -> restores exact normal baseline & Rigidbody.useGravity
            receiver.ExitVolume(volLow);
            Assert.IsFalse(receiver.IsInGravityVolume);
            Assert.AreEqual(GravityMode.Normal, receiver.ActiveProfile.Mode);
            Assert.AreEqual(1.0f, receiver.ActiveProfile.GravityMultiplier, 0.001f);
            Assert.IsTrue(rb.useGravity, "Rigidbody.useGravity must be restored on exit.");
            Assert.AreEqual(globalBefore, UnityEngine.Physics.gravity, "Global Physics.gravity must never be mutated.");

            Object.DestroyImmediate(host);
            Object.DestroyImmediate(volLowObj);
            Object.DestroyImmediate(volHighObj);
        }

        [Test]
        public void CustomHLSLShaders_AndGraphicsProfiles_AreValid()
        {
            Shader water = Shader.Find("PowerUnknown/URP_Karaikadu_Water");
            Shader wind  = Shader.Find("PowerUnknown/URP_Karaikadu_FoliageWind");
            Assert.IsNotNull(water, "URP_Karaikadu_Water shader missing.");
            Assert.IsNotNull(wind,  "URP_Karaikadu_FoliageWind shader missing.");
            Assert.IsTrue(water.isSupported, "URP_Karaikadu_Water not supported.");
            Assert.IsTrue(wind.isSupported,  "URP_Karaikadu_FoliageWind not supported.");

            Phase05BGraphicsProfiles.ApplyProfile(GraphicsProfileTier.Medium);
            Assert.AreEqual(GraphicsProfileTier.Medium, Phase05BGraphicsProfiles.CurrentTier);
            Phase05BGraphicsProfiles.ApplyProfile(GraphicsProfileTier.High);
            Assert.AreEqual(GraphicsProfileTier.High, Phase05BGraphicsProfiles.CurrentTier);
            Phase05BGraphicsProfiles.ApplyProfile(GraphicsProfileTier.Low);
            Assert.AreEqual(GraphicsProfileTier.Low, Phase05BGraphicsProfiles.CurrentTier);
        }

        [UnityTest]
        public IEnumerator KaraikaduVisualSlice_AllThreeHeroes_HaveNaturalAdultScale_AndValidGrounding()
        {
            yield return SceneManager.LoadSceneAsync("Karaikadu_VisualSlice", LoadSceneMode.Single);
            yield return null;
            for (int i = 0; i < 15; i++) yield return null;

            var players = Object.FindObjectsByType<CentralizedPlayerController>(FindObjectsSortMode.None);
            Assert.AreEqual(3, players.Length);

            foreach (var pc in players)
            {
                Assert.Less(Mathf.Abs(pc.transform.position.y), 0.06f, $"{pc.CharacterID} not grounded at y={pc.transform.position.y:F3}");
                var cc = pc.GetComponent<CharacterController>();
                Assert.IsNotNull(cc);
                Assert.IsNotNull(pc.GetComponent<GravityReceiver>(), $"{pc.CharacterID} missing GravityReceiver.");

                // Measure actual combined SkinnedMeshRenderer bounds height
                Bounds combined = new Bounds(pc.transform.position, Vector3.zero);
                bool hasBounds = false;
                foreach (var smr in pc.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                {
                    if (!hasBounds) { combined = smr.bounds; hasBounds = true; }
                    else combined.Encapsulate(smr.bounds);
                }
                Assert.IsTrue(hasBounds);

                if (pc.CharacterID == PlayableCharacterID.WaterGirl)
                    Assert.GreaterOrEqual(combined.size.y, 1.58f, $"WaterGirl too short: {combined.size.y:F2}m");
                else if (pc.CharacterID == PlayableCharacterID.OfficerLourduraj)
                    Assert.GreaterOrEqual(combined.size.y, 1.72f, $"Officer too short: {combined.size.y:F2}m");
                else if (pc.CharacterID == PlayableCharacterID.StrengthHeroRaj)
                    Assert.GreaterOrEqual(combined.size.y, 1.88f, $"Raj too short: {combined.size.y:F2}m");
            }
        }
    }
}
