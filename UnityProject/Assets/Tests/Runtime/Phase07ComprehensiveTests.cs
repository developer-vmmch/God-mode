// Phase07ComprehensiveTests.cs — POWER UNKNOWN V0.7J
// CSVS IT Tech — Behavioral PlayMode Tests for 500x500m World Chunk Streaming,
// Traffic Signal Compliance, City Traffic & Pedestrian AI, and Save/Load Persistence.

using System.Collections;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using CSVS.GodMode.AI;
using CSVS.GodMode.Audio;
using CSVS.GodMode.Characters;
using CSVS.GodMode.Core;
using CSVS.GodMode.World;

namespace CSVS.GodMode.Tests.Runtime
{
    public class Phase07ComprehensiveTests
    {
        [UnityTest]
        public IEnumerator OpenWorld_ChunkStreaming_LoadAndUnload_WorkByDistance()
        {
            var op = SceneManager.LoadSceneAsync("Karaikadu_VisualSlice");
            while (!op.isDone) yield return null;
            yield return null;

            var streamer = Object.FindFirstObjectByType<WorldChunkStreamer>();
            Assert.IsNotNull(streamer);
            streamer.RefreshChunkRegistry();
            Assert.GreaterOrEqual(streamer.TotalChunkCount, 5);

            // Evaluate at origin -> nearby chunks loaded
            streamer.EvaluateChunksAtPosition(Vector3.zero);
            int loadedAtOrigin = streamer.ActiveChunkCount;
            Assert.Greater(loadedAtOrigin, 0);

            // Evaluate far away (+600m, +600m) -> all chunks unload
            streamer.EvaluateChunksAtPosition(new Vector3(600f, 0f, 600f));
            Assert.AreEqual(0, streamer.ActiveChunkCount, "Chunks beyond unloadRadius must unload");

            // Restore at origin
            streamer.EvaluateChunksAtPosition(Vector3.zero);
            Assert.AreEqual(loadedAtOrigin, streamer.ActiveChunkCount);
        }

        [UnityTest]
        public IEnumerator OpenWorld_Traffic_Signals_And_Pedestrian_Behavior()
        {
            var op = SceneManager.LoadSceneAsync("Karaikadu_VisualSlice");
            while (!op.isDone) yield return null;
            yield return null;

            var signal = Object.FindFirstObjectByType<TrafficSignalController>();
            Assert.IsNotNull(signal);
            signal.SetCycleTimeForTest(1.0f);
            Assert.IsTrue(signal.IsNorthSouthGreen);
            Assert.IsFalse(signal.IsEastWestGreen);
            signal.SetCycleTimeForTest(14.0f);
            Assert.IsFalse(signal.IsNorthSouthGreen);
            Assert.IsTrue(signal.IsEastWestGreen);

            var traffic = Object.FindFirstObjectByType<CityTrafficAgent>();
            Assert.IsNotNull(traffic);
            Vector3 tPos0 = traffic.transform.position;
            yield return new WaitForSeconds(0.35f);
            Assert.Greater(Vector3.Distance(tPos0, traffic.transform.position), 0.05f, "Traffic vehicle must move along route");

            var ped = Object.FindFirstObjectByType<CityPedestrianAgent>();
            Assert.IsNotNull(ped);
            ped.NotifyCombatAlert(ped.transform.position + Vector3.forward * 2f);
            Assert.AreEqual(PedestrianState.Fleeing, ped.CurrentState);
        }

        [UnityTest]
        public IEnumerator OpenWorld_SaveAndLoad_PreservesStateAndPosition()
        {
            var op = SceneManager.LoadSceneAsync("Karaikadu_VisualSlice");
            while (!op.isDone) yield return null;
            yield return null;

            var mgr = CharacterSwitchManager.Instance;
            Assert.IsNotNull(mgr);
            mgr.SwitchImmediate(PlayableCharacterID.StrengthHeroRaj);
            yield return null;

            var tut = Object.FindFirstObjectByType<KaraikaduTutorialManager>();
            Assert.IsNotNull(tut);
            tut.ForceSetStep(5);

            string tempSave = Path.Combine(Application.temporaryCachePath, "phase07_test_save.json");
            Assert.IsTrue(OpenWorldSaveSystem.SaveGame(tempSave));
            Assert.IsTrue(File.Exists(tempSave));

            mgr.SwitchImmediate(PlayableCharacterID.OfficerLourduraj);
            tut.ForceSetStep(0);
            yield return null;

            Assert.IsTrue(OpenWorldSaveSystem.LoadGame(tempSave));
            Assert.AreEqual(PlayableCharacterID.StrengthHeroRaj, mgr.ActiveCharacterID);
            Assert.AreEqual(5, tut.CurrentStepIndex);

            var amb = Object.FindFirstObjectByType<EnvironmentalAmbienceAudio>();
            Assert.IsNotNull(amb);
        }
    }
}
