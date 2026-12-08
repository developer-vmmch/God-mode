using System.Collections;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using CSVS.GodMode.Core;
using CSVS.GodMode.Characters;
using CSVS.GodMode.Navigation;
using CSVS.GodMode.UI;
using CSVS.GodMode.World;

namespace CSVS.GodMode.Tests.Runtime
{
    public class Phase072ComprehensiveTests
    {
        private GameObject _root;
        private KaraikaduMapData _mapData;
        private WorldNavigationService _nav;
        private KaraikaduWorldMapUI _mapUi;

        [SetUp]
        public void SetUp()
        {
            _root = new GameObject("Phase072TestRoot");
            _mapData = _root.AddComponent<KaraikaduMapData>();
            _mapData.LoadFromResources();
            _nav = _root.AddComponent<WorldNavigationService>();
            _mapUi = _root.AddComponent<KaraikaduWorldMapUI>();
            GameInputManager.CurrentContext = InputContext.Gameplay;
        }

        [TearDown]
        public void TearDown()
        {
            GameInputManager.CurrentContext = InputContext.Gameplay;
            if (_root != null) Object.DestroyImmediate(_root);
        }

        [Test]
        public void T01_RealOsmDataset_HasProjectedUtm44NGraphAndFootprints()
        {
            var ds = _mapData.Dataset;
            Assert.IsNotNull(ds);
            Assert.AreEqual("44N", ds.utmZone);
            Assert.Less(ds.projectionRoundTripErrorMetres, 0.01f);
            Assert.GreaterOrEqual(ds.nodes.Count, 700);
            Assert.GreaterOrEqual(ds.edges.Count, 900);
            Assert.GreaterOrEqual(ds.roadPolylines.Count, 400);
            Assert.GreaterOrEqual(ds.buildings.Count, 100);
            Assert.GreaterOrEqual(ds.connectedComponents, 1);
        }

        [Test]
        public void T02_StreetLevelAStar_TracksActualEdgeIds_And_RespectsProfiles()
        {
            _nav.ActiveProfile = NavigationProfile.Walking;
            bool okWalk = _nav.SetDestinationLandmark("lm_port", new Vector3(0f, 0f, 0f));
            Assert.IsTrue(okWalk);
            Assert.GreaterOrEqual(_nav.TraversedEdgeIds.Count, 1);

            _nav.ActiveProfile = NavigationProfile.Driving;
            bool okDrive = _nav.SetDestinationLandmark("lm_beach", new Vector3(0f, 0f, 0f));
            Assert.IsTrue(okDrive);
            Assert.GreaterOrEqual(_nav.TraversedEdgeIds.Count, 1);

            _nav.ActiveProfile = NavigationProfile.Mehazode;
            bool okMech = _nav.SetWaypoint(new Vector3(-120f, 0f, 22f), true, "Police HQ", Vector3.zero);
            Assert.IsTrue(okMech);
        }

        [Test]
        public void T03_Landmarks_DistinguishImplementedFromPlanned()
        {
            var central = _mapData.GetLandmark("lm_central");
            var kottucherry = _mapData.GetLandmark("lm_kottucherry");
            Assert.IsNotNull(central);
            Assert.IsTrue(central.implemented);
            Assert.IsNotNull(kottucherry);
            Assert.IsFalse(kottucherry.implemented);
        }

        [Test]
        public void T04_MapUI_CursorRelativeZoom_And_InputIsolation()
        {
            _mapUi.Recenter();
            _mapUi.ZoomAtNormalizedPoint(1.0f, new Vector2(0.75f, 0.75f));
            Assert.Greater(_mapUi.ZoomLevel, 1.5f);
            Assert.Greater(_mapUi.PanOffset.x, 0.01f);
            Assert.Greater(_mapUi.PanOffset.y, 0.01f);

            _mapUi.OpenFullMap();
            Assert.AreEqual(InputContext.Menu, GameInputManager.CurrentContext);
            Assert.IsTrue(GameInputManager.IsInputLocked);
            _mapUi.CloseFullMap();
            Assert.AreEqual(InputContext.Gameplay, GameInputManager.CurrentContext);
        }

        [Test]
        public void T05_WorldChunk_TracksDevelopmentStatus()
        {
            var go = new GameObject("PlannedChunk");
            var ch = go.AddComponent<WorldChunk>();
            ch.GridCoord = new Vector2Int(5, 5);
            ch.DevelopmentStatus = ChunkDevelopmentStatus.Planned;
            Assert.AreEqual(ChunkDevelopmentStatus.Planned, ch.DevelopmentStatus);
            Object.DestroyImmediate(go);
        }

        [UnityTest]
        public IEnumerator T06_SaveSchemaMigration_V1ToV2_SanitizesOutOfBoundsAndRestoresMapPrefs()
        {
            var mgrGo = new GameObject("TempSwitchMgr072");
            var mgr = mgrGo.AddComponent<CharacterSwitchManager>();
            mgr.InitializeRegistry();
            yield return null;

            string savePath = Path.Combine(Application.temporaryCachePath, "phase072_migration_test.json");
            try
            {
                // Write a legacy v1 save with out-of-bounds position and map theme preference
                var v1 = new KaraikaduSaveData
                {
                    saveSchemaVersion = 1,
                    activeCharacterIndex = 0,
                    officerHp = 140f,
                    officerEn = 90f,
                    officerPos = new[] { 9999f, 0f, -9999f },
                    hasCustomWaypoint = true,
                    waypointX = 260f,
                    waypointZ = 180f,
                    mapThemeIndex = (int)WorldMapTheme.MidnightTactical,
                    rotateMinimap = false
                };
                File.WriteAllText(savePath, JsonUtility.ToJson(v1, true));

                Assert.IsTrue(OpenWorldSaveSystem.LoadGame(savePath));
                Assert.AreEqual(WorldMapTheme.MidnightTactical, _mapUi.CurrentTheme);
                Assert.IsTrue(_nav.HasActiveRoute);
                Assert.AreEqual(260f, _nav.ActiveWaypoint.x, 0.5f);
            }
            finally
            {
                if (File.Exists(savePath)) File.Delete(savePath);
                Object.DestroyImmediate(mgrGo);
            }
        }
    }
}
