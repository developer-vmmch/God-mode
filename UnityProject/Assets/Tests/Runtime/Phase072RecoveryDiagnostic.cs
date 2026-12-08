using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using CSVS.GodMode.Characters;
using CSVS.GodMode.Navigation;
using CSVS.GodMode.Physics3D;
using CSVS.GodMode.UI;
using CSVS.GodMode.World;

namespace CSVS.GodMode.Tests.Runtime
{
    public class Phase072RecoveryDiagnostic
    {
        [UnityTest]
        public IEnumerator Verify_RecoveredCity_Ocean_Beach_Bridge_Bench_And_Map()
        {
            var op = SceneManager.LoadSceneAsync("Karaikadu_VisualSlice", LoadSceneMode.Single);
            while (!op.isDone) yield return null;
            yield return new WaitForSeconds(0.5f);

            var cam = Camera.main;
            Assert.IsNotNull(cam);
            Assert.GreaterOrEqual(cam.farClipPlane, 1500f, "Camera farClipPlane must see coastal horizon.");

            var streamer = Object.FindFirstObjectByType<WorldChunkStreamer>();
            Assert.IsNotNull(streamer);
            Assert.GreaterOrEqual(streamer.ActiveChunkCount, 1);

            // Verify city ground, sidewalks, benches, beach, ocean, river, and bridges exist & are active
            Assert.IsNotNull(GameObject.Find("Karaikadu_BaseGround"));
            Assert.IsNotNull(GameObject.Find("Karaikadu_Bench_1")?.GetComponent<InteractiveSeatAnchor>());
            Assert.IsNotNull(GameObject.Find("Karaikadu_Beach_DrySand"));
            Assert.IsNotNull(GameObject.Find("BayOfBengal_Ocean")?.GetComponent<WaterVolume>());
            Assert.IsNotNull(GameObject.Find("ArasalarRiver_Channel")?.GetComponent<WaterVolume>());
            Assert.IsNotNull(GameObject.Find("Arasalar_CentralBridge"));
            Assert.IsNotNull(GameObject.Find("Arasalar_CoastalBridge"));

            // Verify green terrain does NOT cover Bay of Bengal (raycast at X=500m must not hit green ground)
            if (Physics.Raycast(new Vector3(500f, 5f, 0f), Vector3.down, out RaycastHit seaHit, 10f))
            {
                Assert.AreNotEqual("Karaikadu_2km_BaseTerrain", seaHit.collider.name);
                Assert.AreNotEqual("Karaikadu_500m_Ground", seaHit.collider.name);
            }

            // Verify >500 active renderers within 60m of spawn
            int nearbyVisible = 0;
            foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None))
            {
                if (r.enabled && r.gameObject.activeInHierarchy && Vector3.Distance(r.transform.position, Vector3.zero) < 60f)
                    nearbyVisible++;
            }
            Assert.Greater(nearbyVisible, 500, "Starting city neighborhood must be richly populated and visible.");

            // Verify KaraikaduWorldMapUI + WorldNavigationService
            var mapUi = Object.FindFirstObjectByType<KaraikaduWorldMapUI>();
            var nav = Object.FindFirstObjectByType<WorldNavigationService>();
            Assert.IsNotNull(mapUi);
            Assert.IsNotNull(nav);
            Assert.AreEqual(WorldMapTheme.CoastalTerrain, mapUi.CurrentTheme);
        }
    }
}
