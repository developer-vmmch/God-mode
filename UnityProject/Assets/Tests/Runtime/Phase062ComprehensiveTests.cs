// Phase062ComprehensiveTests.cs — POWER UNKNOWN V0.6.2 (Phase 06.2H)
// CSVS IT Tech — PlayMode Verification of Main Menu, Karaikadu Integrated Gameplay,
// Patrol Opponents, Playable Cruiser, 10-Step Tutorial Progression, and Skyline Graphics.

using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using CSVS.GodMode.Characters;
using CSVS.GodMode.Combat;
using CSVS.GodMode.Core;
using CSVS.GodMode.Physics3D;
using CSVS.GodMode.UI;
using CSVS.GodMode.Vehicles;

namespace CSVS.GodMode.Tests.Runtime
{
    public class Phase062ComprehensiveTests
    {
        [UnityTest]
        public IEnumerator MainMenu_NavigationAndSettings_WorkCleanly()
        {
            var op = SceneManager.LoadSceneAsync("MainMenu");
            while (!op.isDone) yield return null;
            yield return null;

            var menu = Object.FindFirstObjectByType<MainMenuUI>();
            Assert.IsNotNull(menu);
            Assert.AreEqual(MainMenuUI.MenuPage.Main, menu.ActivePage);
            menu.OpenPage(MainMenuUI.MenuPage.Settings);
            Assert.AreEqual(MainMenuUI.MenuPage.Settings, menu.ActivePage);
            menu.OpenPage(MainMenuUI.MenuPage.Controls);
            Assert.AreEqual(MainMenuUI.MenuPage.Controls, menu.ActivePage);
            menu.OpenPage(MainMenuUI.MenuPage.Main);
            Assert.AreEqual(MainMenuUI.MenuPage.Main, menu.ActivePage);
        }

        [UnityTest]
        public IEnumerator Karaikadu_IntegratedGameplay_Opponents_Vehicle_Skyline_Tutorial()
        {
            var op = SceneManager.LoadSceneAsync("Karaikadu_VisualSlice");
            while (!op.isDone) yield return null;
            yield return null;

            // 1. Skyline & Horizon
            Assert.IsNotNull(GameObject.Find("Karaikadu_Skyline_1"));
            Assert.IsNotNull(GameObject.Find("Arasalar_Coastal_Horizon"));

            // 2. Patrol Opponent AI + Damage + HitReaction
            var opp = Object.FindFirstObjectByType<PatrolTrainingOpponent>();
            Assert.IsNotNull(opp);
            float hp0 = opp.CurrentHealth;
            Assert.IsTrue(opp.TakeDamage(30f, Vector3.forward, 101));
            Assert.Less(opp.CurrentHealth, hp0);
            Assert.AreEqual(OpponentAIState.HitReaction, opp.CurrentState);

            // 3. Playable VMM-112 Police Cruiser Entry & Exit
            var vehicle = Object.FindFirstObjectByType<VMM112VehicleController>();
            Assert.IsNotNull(vehicle);
            var officer = Object.FindFirstObjectByType<CentralizedPlayerController>();
            Assert.IsTrue(vehicle.EnterVehicle(officer));
            Assert.IsTrue(vehicle.IsDriven);
            vehicle.ExitVehicle();
            Assert.IsFalse(vehicle.IsDriven);

            // 4. Tutorial Progression
            var tut = Object.FindFirstObjectByType<KaraikaduTutorialManager>();
            Assert.IsNotNull(tut);
            Assert.IsFalse(tut.IsCompleted);
            for (int i = 0; i < 11; i++) tut.AdvanceStep();
            Assert.IsTrue(tut.IsCompleted);
        }
    }
}
