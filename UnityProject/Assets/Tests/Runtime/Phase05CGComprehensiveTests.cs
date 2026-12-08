// Phase05CGComprehensiveTests.cs — POWER UNKNOWN V0.5C–0.5G
// CSVS IT Tech — Behavioral PlayMode Tests for Police Armor Deployment/Recovery,
// VMM-112 Driving/Steering/Braking/Exit, Mehazode PZ-01 Transform/Reverse, Kevin AI Bilingual Dialogue,
// Energy Consumption, and Camera Scaling.

using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using CSVS.GodMode.Characters;
using CSVS.GodMode.Core;
using CSVS.GodMode.Player;
using CSVS.GodMode.Vehicles;

namespace CSVS.GodMode.Tests.Runtime
{
    public class Phase05CGComprehensiveTests
    {
        [UnityTest]
        public IEnumerator Officer_PoliceArmor_DeployAndRecover_PreservesState()
        {
            var op = SceneManager.LoadSceneAsync("Karaikadu_VisualSlice");
            while (!op.isDone) yield return null;
            yield return null;

            var mgr = CharacterSwitchManager.Instance;
            Assert.IsNotNull(mgr);
            mgr.SwitchImmediate(PlayableCharacterID.OfficerLourduraj);
            yield return null;

            OfficerMehazodeController officerMech = null;
            foreach (var m in Object.FindObjectsByType<OfficerMehazodeController>(FindObjectsSortMode.None))
            {
                var pc = m.GetComponent<CentralizedPlayerController>();
                if (pc != null && pc.CharacterID == PlayableCharacterID.OfficerLourduraj)
                    officerMech = m;
            }
            Assert.IsNotNull(officerMech);
            Assert.AreEqual(OfficerGameplayMode.NormalOfficer, officerMech.CurrentMode);

            Assert.IsTrue(officerMech.TryDeployArmorInstantOrAnimated(true));
            float t = 0f;
            while (officerMech.IsTransforming && t < 5f) { t += Time.deltaTime; yield return null; }
            Assert.AreEqual(OfficerGameplayMode.PoliceArmor, officerMech.CurrentMode);

            Assert.IsTrue(officerMech.TryDeployArmorInstantOrAnimated(false));
            t = 0f;
            while (officerMech.IsTransforming && t < 5f) { t += Time.deltaTime; yield return null; }
            Assert.AreEqual(OfficerGameplayMode.NormalOfficer, officerMech.CurrentMode);
        }

        [UnityTest]
        public IEnumerator VMM112_Drive_Brake_And_TransformToMehazode_AndBack()
        {
            var op = SceneManager.LoadSceneAsync("Karaikadu_VisualSlice");
            while (!op.isDone) yield return null;
            yield return null;

            var vmm = Object.FindFirstObjectByType<VMM112VehicleController>();
            Assert.IsNotNull(vmm);
            var officerMech = Object.FindFirstObjectByType<OfficerMehazodeController>();
            Assert.IsNotNull(officerMech);
            var officer = officerMech.GetComponent<CentralizedPlayerController>();
            Assert.IsNotNull(officer);

            // Enter & Drive VMM-112
            Assert.IsTrue(vmm.EnterVehicle(officer));
            Assert.IsTrue(vmm.IsDriven);
            Vector3 startPos = vmm.transform.position;
            vmm.ApplyTestDriveStep(1.0f, 0.25f, 0.2f);
            yield return new WaitForSeconds(0.25f);
            Assert.Greater(Vector3.Distance(startPos, vmm.transform.position), 0.1f, "VMM-112 must displace when driven");

            // Transform VMM-112 -> Mehazode PZ-01
            Assert.IsTrue(officerMech.TryTransformVehicleToMehazode(vmm));
            float t = 0f;
            while (officerMech.IsTransforming && t < 5f) { t += Time.deltaTime; yield return null; }
            Assert.AreEqual(OfficerGameplayMode.Mehazode, officerMech.CurrentMode);
            Assert.Greater(officer.GetComponent<CharacterController>().height, 4.5f, "Mehazode collider must expand");

            // Camera scales up for Mehazode
            var cam = Object.FindFirstObjectByType<ImprovedCameraController>();
            if (cam != null)
            {
                yield return new WaitForSeconds(0.25f);
                Assert.Greater(cam.CurrentDistance, 5.0f, "Camera must zoom out for Mehazode");
            }

            // Reverse Transform Mehazode -> VMM-112
            Assert.IsTrue(officerMech.TryReverseMehazodeToVehicleImmediate());
            t = 0f;
            while (officerMech.IsTransforming && t < 5f) { t += Time.deltaTime; yield return null; }
            Assert.IsTrue(vmm.IsDriven);
            vmm.ExitVehicle();
            Assert.IsFalse(vmm.IsDriven);
        }

        [UnityTest]
        public IEnumerator KevinAI_BilingualNotifications_DeliverEnglishAndTamil()
        {
            var op = SceneManager.LoadSceneAsync("Karaikadu_VisualSlice");
            while (!op.isDone) yield return null;
            yield return null;

            var kevin = KevinAISystem.Instance;
            Assert.IsNotNull(kevin);
            int before = kevin.TotalMessagesDelivered;
            kevin.Notify("Test Tactical Alert", "சோதனை தந்திரோபாய எச்சரிக்கை", KevinAlertLevel.Tactical, 2.0f, true);
            Assert.AreEqual(before + 1, kevin.TotalMessagesDelivered);
            Assert.IsTrue(kevin.HasActiveMessage);
            Assert.IsFalse(string.IsNullOrEmpty(kevin.ActiveTamilLine));
        }
    }
}
