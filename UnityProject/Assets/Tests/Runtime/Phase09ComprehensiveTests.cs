using System.Collections;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using CSVS.GodMode.AI;
using CSVS.GodMode.Destruction;
using CSVS.GodMode.Physics3D;
using CSVS.GodMode.Vehicles;

namespace CSVS.GodMode.Tests.Runtime
{
    public class Phase09ComprehensiveTests
    {
        [Test]
        public void T01_PhysicalMaterialLibrary_12ProfilesAndFrictionOrdering()
        {
            var ice = PhysicalMaterialLibrary.GetProfile(Phase09SurfaceType.Ice);
            var wet = PhysicalMaterialLibrary.GetProfile(Phase09SurfaceType.WetPavement);
            var sand = PhysicalMaterialLibrary.GetProfile(Phase09SurfaceType.DrySand);
            var asphalt = PhysicalMaterialLibrary.GetProfile(Phase09SurfaceType.Asphalt);
            var rubber = PhysicalMaterialLibrary.GetProfile(Phase09SurfaceType.Rubber);

            Assert.Less(ice.DynamicFriction, wet.DynamicFriction);
            Assert.Less(wet.DynamicFriction, sand.DynamicFriction);
            Assert.Less(sand.DynamicFriction, asphalt.DynamicFriction);
            Assert.Less(asphalt.DynamicFriction, rubber.DynamicFriction);

            Assert.IsNotNull(PhysicalMaterialLibrary.GetOrCreateMaterial(Phase09SurfaceType.Asphalt));
            Assert.IsNotNull(PhysicalMaterialLibrary.GetOrCreateMaterial(Phase09SurfaceType.WetSand));
        }

        [Test]
        public void T02_DestructibleStreetProp_FracturesSpawnsDebrisAndProtectsLandmarks()
        {
            var crateGo = new GameObject("TestCrate");
            crateGo.AddComponent<MeshFilter>();
            crateGo.AddComponent<MeshRenderer>();
            crateGo.AddComponent<BoxCollider>();
            var prop = crateGo.AddComponent<DestructibleStreetProp>();
            prop.Configure(35f, false, Phase09SurfaceType.Wood);

            Assert.IsFalse(prop.ApplyDamage(15f, Vector3.forward));
            Assert.IsFalse(prop.IsFractured);

            Assert.IsTrue(prop.ApplyDamage(25f, Vector3.forward * 10f));
            Assert.IsTrue(prop.IsFractured);
            Assert.GreaterOrEqual(prop.ActiveDebrisCount, 4);

            prop.ResetProp();
            Assert.IsFalse(prop.IsFractured);
            Assert.AreEqual(0, prop.ActiveDebrisCount);

            var landmarkGo = new GameObject("ProtectedLandmark");
            var lmProp = landmarkGo.AddComponent<DestructibleStreetProp>();
            lmProp.Configure(10f, true, Phase09SurfaceType.Concrete);
            Assert.IsFalse(lmProp.ApplyDamage(500f, Vector3.up * 50f));
            Assert.IsFalse(lmProp.IsFractured);

            Object.DestroyImmediate(crateGo);
            Object.DestroyImmediate(landmarkGo);
        }

        [UnityTest]
        public IEnumerator T03_OceanBuoyancy_Traffic_And_DestructibleInKaraikaduScene()
        {
            var op = SceneManager.LoadSceneAsync("Karaikadu_VisualSlice", LoadSceneMode.Single);
            while (!op.isDone) yield return null;
            yield return new WaitForSeconds(0.4f);

            // 1. Verify OceanSurfaceSampler wave height animates across time
            float h0 = OceanSurfaceSampler.SampleWaveHeight(new Vector3(300f, 0f, 0f), 0f);
            float h1 = OceanSurfaceSampler.SampleWaveHeight(new Vector3(300f, 0f, 0f), 1.4f);
            Assert.AreNotEqual(h0, h1, "Ocean wave height must vary over time.");

            // 2. Verify Coastal_FloatingBuoy_1 stays buoyant in BayOfBengal_Ocean
            var buoy = GameObject.Find("Coastal_FloatingBuoy_1");
            Assert.IsNotNull(buoy);
            yield return new WaitForSeconds(0.6f);
            Assert.Greater(buoy.transform.position.y, -1.2f, "Floating buoy must stay buoyant near sea level.");

            // 3. Verify Training_DestructibleCrate_1 exists and fractures under damage
            var crate = GameObject.Find("Training_DestructibleCrate_1")?.GetComponent<DestructibleStreetProp>();
            Assert.IsNotNull(crate);
            Assert.IsTrue(crate.ApplyDamage(50f, Vector3.forward * 8f));
            Assert.IsTrue(crate.IsFractured);

            // 4. Verify VMM-112 & Traffic exist
            var vmm = Object.FindFirstObjectByType<VMM112VehicleController>();
            Assert.IsNotNull(vmm);
            var traffic = Object.FindFirstObjectByType<CityTrafficAgent>();
            Assert.IsNotNull(traffic);
        }
    }
}
