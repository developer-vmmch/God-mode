using System.Collections;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using CSVS.GodMode.Core;
using CSVS.GodMode.Characters;
using CSVS.GodMode.Navigation;
using CSVS.GodMode.UI;

namespace CSVS.GodMode.Tests.Runtime
{
    public class Phase071ComprehensiveTests
    {
        private GameObject _testRoot;
        private KaraikaduMapData _mapData;
        private WorldNavigationService _navService;
        private KaraikaduWorldMapUI _mapUI;

        [SetUp]
        public void SetUp()
        {
            _testRoot = new GameObject("Phase071TestRoot");
            _mapData = _testRoot.AddComponent<KaraikaduMapData>();
            _mapData.LoadFromResources();
            _navService = _testRoot.AddComponent<WorldNavigationService>();
            _mapUI = _testRoot.AddComponent<KaraikaduWorldMapUI>();
            GameInputManager.CurrentContext = InputContext.Gameplay;
        }

        [TearDown]
        public void TearDown()
        {
            GameInputManager.CurrentContext = InputContext.Gameplay;
            if (_testRoot != null) Object.DestroyImmediate(_testRoot);
        }

        [Test]
        public void T01_MapData_LoadsKaraikalInspired2KmDataset()
        {
            Assert.IsNotNull(_mapData.Dataset);
            Assert.AreEqual(1000f, _mapData.PlayableHalfSizeMetres, 0.1f);
            Assert.AreEqual(2500f, _mapData.ExpansionHalfSizeMetres, 0.1f);
            Assert.GreaterOrEqual(_mapData.Dataset.nodes.Count, 18);
            Assert.GreaterOrEqual(_mapData.Dataset.edges.Count, 23);
            Assert.GreaterOrEqual(_mapData.Dataset.landmarks.Count, 14);
            Assert.GreaterOrEqual(_mapData.Dataset.arasalarRiver.Count, 4);
            Assert.GreaterOrEqual(_mapData.Dataset.coastline.Count, 4);
        }

        [Test]
        public void T02_WorldToMap_And_MapToWorld_RoundTripAccuracy()
        {
            Vector3[] samples =
            {
                Vector3.zero,
                new Vector3(260f, 0f, 180f),
                new Vector3(-780f, 0f, 140f),
                new Vector3(720f, 0f, -840f)
            };

            foreach (var w in samples)
            {
                Vector2 norm = _mapData.WorldToMap(w);
                Vector3 back = _mapData.MapToWorld(norm);
                Assert.AreEqual(w.x, back.x, 0.05f);
                Assert.AreEqual(w.z, back.z, 0.05f);
            }
        }

        [Test]
        public void T03_NavigationService_ComputesAStarBridgeRouteAcrossArasalar()
        {
            bool ok = _navService.SetDestinationLandmark("lm_tr_pattinam", new Vector3(0f, 0f, 0f));
            Assert.IsTrue(ok);
            Assert.IsTrue(_navService.HasActiveRoute);
            Assert.GreaterOrEqual(_navService.RoutePoints.Count, 4);
            Assert.Greater(_navService.DistanceRemaining, 800f);

            bool crossesBridge = false;
            foreach (var p in _navService.RoutePoints)
            {
                if (Mathf.Abs(p.z + 220f) <= 80f)
                {
                    crossesBridge = true;
                    break;
                }
            }
            Assert.IsTrue(crossesBridge, "Expected route from Central to Port to cross Arasalar River bridge.");
        }

        [Test]
        public void T04_NavigationService_RejectsOutOfBoundsAndNaN()
        {
            Assert.IsFalse(_navService.SetWaypoint(new Vector3(5000f, 0f, 5000f)));
            Assert.IsFalse(_navService.HasActiveRoute);

            Assert.IsFalse(_navService.SetWaypoint(new Vector3(float.NaN, 0f, 100f)));
            Assert.IsFalse(_navService.HasActiveRoute);
        }

        [Test]
        public void T05_NavigationService_OffRouteRecalculation_And_Arrival()
        {
            Assert.IsTrue(_navService.SetWaypoint(new Vector3(260f, 0f, 180f), true, "Police HQ", Vector3.zero));

            // Move 120m off-route
            _navService.UpdateNavigation(new Vector3(-200f, 0f, -150f), Vector3.forward);
            Assert.IsTrue(_navService.IsOffRoute);
            Assert.IsTrue(_navService.HasActiveRoute);

            // Arrive within 12m threshold
            _navService.UpdateNavigation(new Vector3(256f, 0f, 182f), Vector3.forward);
            Assert.IsTrue(_navService.HasArrived);
            Assert.IsFalse(_navService.HasActiveRoute);
        }

        [Test]
        public void T06_WorldMapUI_Themes_ZoomPanRecenter_Filters_Search_And_InputIsolation()
        {
            Assert.AreEqual(WorldMapTheme.CoastalTerrain, _mapUI.CurrentTheme);
            _mapUI.SetTheme(WorldMapTheme.MidnightTactical);
            Assert.AreEqual(WorldMapTheme.MidnightTactical, _mapUI.CurrentTheme);
            _mapUI.SetTheme(WorldMapTheme.ClassicOpenWorld);
            Assert.AreEqual(WorldMapTheme.ClassicOpenWorld, _mapUI.CurrentTheme);

            _mapUI.ZoomBy(1.5f);
            Assert.Greater(_mapUI.ZoomLevel, 2.0f);
            _mapUI.PanBy(new Vector2(0.2f, -0.15f));
            Assert.Greater(_mapUI.PanOffset.x, 0.1f);
            _mapUI.Recenter();
            Assert.AreEqual(1.0f, _mapUI.ZoomLevel, 0.001f);
            Assert.AreEqual(Vector2.zero, _mapUI.PanOffset);

            _mapUI.CycleFilter();
            Assert.AreEqual(MapMarkerFilter.Landmarks, _mapUI.ActiveFilter);

            var matches = _mapUI.FindMatchingLandmarks("Police");
            Assert.GreaterOrEqual(matches.Count, 1);

            _mapUI.OpenFullMap();
            Assert.IsTrue(_mapUI.IsFullMapOpen);
            Assert.AreEqual(InputContext.Menu, GameInputManager.CurrentContext);
            Assert.IsTrue(GameInputManager.IsInputLocked);

            _mapUI.CloseFullMap();
            Assert.IsFalse(_mapUI.IsFullMapOpen);
            Assert.AreEqual(InputContext.Gameplay, GameInputManager.CurrentContext);
            Assert.IsFalse(GameInputManager.IsInputLocked);
        }

        [UnityTest]
        public IEnumerator T07_SaveLoad_PersistsAndRestoresActiveWaypoint()
        {
            var mgrGo = new GameObject("TempSwitchMgr");
            var mgr = mgrGo.AddComponent<CharacterSwitchManager>();
            mgr.InitializeRegistry();

            yield return null;

            Assert.IsTrue(_navService.SetWaypoint(new Vector3(680f, 0f, 0f), true, "Beach Test", Vector3.zero));
            string savePath = Path.Combine(Application.temporaryCachePath, "phase071_waypoint_test.json");
            if (File.Exists(savePath)) File.Delete(savePath);

            try
            {
                Assert.IsTrue(OpenWorldSaveSystem.SaveGame(savePath));
                _navService.ClearWaypoint();
                Assert.IsFalse(_navService.HasActiveRoute);

                Assert.IsTrue(OpenWorldSaveSystem.LoadGame(savePath));
                Assert.IsTrue(_navService.HasActiveRoute);
                Assert.AreEqual(680f, _navService.ActiveWaypoint.x, 0.5f);
                Assert.AreEqual(0f, _navService.ActiveWaypoint.z, 0.5f);
            }
            finally
            {
                if (File.Exists(savePath)) File.Delete(savePath);
                Object.DestroyImmediate(mgrGo);
            }
        }
    }
}
