using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using CSVS.GodMode.AI;
using CSVS.GodMode.Characters;
using CSVS.GodMode.Environment;
using CSVS.GodMode.World;

namespace CSVS.GodMode.Tests.Runtime
{
    public class Phase08ComprehensiveTests
    {
        [Test]
        public void T01_OfflineNpcIntelligence_EvaluatesEnvironmentWithoutPaidApis()
        {
            var go = new GameObject("TestNpc");
            var ai = go.AddComponent<OfflineNpcIntelligence>();
            ai.Role = NpcCivicRole.Commuter;

            ai.EvaluateEnvironment(Vector3.zero, false, false);
            Assert.AreEqual(NpcActivityState.PatrolWalk, ai.CurrentState);

            ai.EvaluateEnvironment(Vector3.zero, false, true);
            Assert.AreEqual(NpcActivityState.WaitingAtCrossing, ai.CurrentState);

            ai.EvaluateEnvironment(new Vector3(5f, 0f, 0f), true, false);
            Assert.AreEqual(NpcActivityState.FleeingDanger, ai.CurrentState);

            Object.DestroyImmediate(go);
        }

        [UnityTest]
        public IEnumerator T02_InteractiveBuildingPortal_HealsAndRechargesHero()
        {
            GameObject tempMgrGo = null;
            var mgr = CharacterSwitchManager.Instance;
            if (mgr == null)
            {
                tempMgrGo = new GameObject("TempSwitchMgr08");
                mgr = tempMgrGo.AddComponent<CharacterSwitchManager>();
                mgr.InitializeRegistry();
                yield return null;
            }

            var st = mgr.GetRuntimeState(PlayableCharacterID.OfficerLourduraj);
            float origHp = st.CurrentHealth;
            float origEn = st.CurrentEnergy;
            st.CurrentHealth = 25f;
            st.CurrentEnergy = 10f;

            var hospGo = new GameObject("HospitalPortal");
            var hosp = hospGo.AddComponent<InteractiveBuildingPortal>();
            hosp.Configure("Municipal Hospital", BuildingServiceType.HospitalHeal);
            Assert.IsTrue(hosp.ExecuteService(PlayableCharacterID.OfficerLourduraj));
            Assert.AreEqual(st.MaxHealth, st.CurrentHealth, 0.01f);

            var chargeGo = new GameObject("ChargePortal");
            var charge = chargeGo.AddComponent<InteractiveBuildingPortal>();
            charge.Configure("Core Charging Bay", BuildingServiceType.CoreChargingStation);
            Assert.IsTrue(charge.ExecuteService(PlayableCharacterID.OfficerLourduraj));
            Assert.AreEqual(st.MaxEnergy, st.CurrentEnergy, 0.01f);

            st.CurrentHealth = origHp;
            st.CurrentEnergy = origEn;
            Object.DestroyImmediate(hospGo);
            Object.DestroyImmediate(chargeGo);
            if (tempMgrGo != null) Object.DestroyImmediate(tempMgrGo);
        }

        [Test]
        public void T03_DayNightWeather_CyclesCleanly()
        {
            var go = new GameObject("WeatherTest");
            var w = go.AddComponent<KaraikaduDayNightWeather>();
            w.SetTimeOfDay(14.0f);
            Assert.AreEqual(14.0f, w.TimeOfDayHours, 0.01f);

            w.SetWeather(KaraikaduWeatherState.ClearCoastal);
            w.CycleWeather();
            Assert.AreEqual(KaraikaduWeatherState.WarmBreeze, w.Weather);

            Object.DestroyImmediate(go);
        }
    }
}
