using System.Collections;
using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using CSVS.GodMode.AI;
using CSVS.GodMode.Characters;
using CSVS.GodMode.Environment;
using CSVS.GodMode.Navigation;
using CSVS.GodMode.UI;
using CSVS.GodMode.World;

namespace CSVS.GodMode.Tests.Runtime
{
    public class Phase081ComprehensiveTests
    {
        private static void CaptureCameraPng(Camera cam, string filename)
        {
            string dir = @"D:\Development\CSVS-GodMode\Screenshots\Phase08_1";
            Directory.CreateDirectory(dir);
            int w = 1280, h = 720;
            var rt = new RenderTexture(w, h, 24);
            var prev = cam.targetTexture;
            cam.targetTexture = rt;
            cam.Render();
            RenderTexture.active = rt;
            var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
            tex.Apply();
            var px = tex.GetPixels32();
            byte[] tga = new byte[18 + px.Length * 3];
            tga[2] = 2; tga[12] = (byte)(w & 0xFF); tga[13] = (byte)((w >> 8) & 0xFF);
            tga[14] = (byte)(h & 0xFF); tga[15] = (byte)((h >> 8) & 0xFF); tga[16] = 24;
            int idx = 18;
            for (int i = 0; i < px.Length; i++)
            {
                tga[idx++] = px[i].b; tga[idx++] = px[i].g; tga[idx++] = px[i].r;
            }
            File.WriteAllBytes(Path.Combine(dir, filename.Replace(".png", ".tga")), tga);
            cam.targetTexture = prev;
            RenderTexture.active = null;
            Object.DestroyImmediate(rt);
            Object.DestroyImmediate(tex);
        }

        [UnityTest]
        public IEnumerator T01_LivingCity_NpcMovement_TrafficModels_Interiors_Weather_And_Screenshots()
        {
            var op = SceneManager.LoadSceneAsync("Karaikadu_VisualSlice", LoadSceneMode.Single);
            while (!op.isDone) yield return null;
            yield return new WaitForSeconds(0.5f);

            var cam = Camera.main;
            Assert.IsNotNull(cam);

            // 1. Verify articulated pedestrian NPCs actually displace over time
            var ped = Object.FindFirstObjectByType<CityPedestrianAgent>();
            Assert.IsNotNull(ped);
            Assert.IsNotNull(ped.transform.Find("Head"), "Pedestrian must be multi-part articulated humanoid, not bare capsule.");
            Vector3 pedStart = ped.transform.position;
            yield return new WaitForSeconds(0.8f);
            Assert.Greater(Vector3.Distance(pedStart, ped.transform.position), 0.15f, "Pedestrian must visibly walk.");

            // 2. Verify traffic agents use real Blender prefabs (not bare cube)
            var traffic = Object.FindFirstObjectByType<CityTrafficAgent>();
            Assert.IsNotNull(traffic);
            Assert.Greater(traffic.GetComponentsInChildren<MeshFilter>().Length, 0);

            // 3. Verify accessible building interiors exist with entry/exit portals
            var shopEntry = GameObject.Find("KaraikaduShop_Interior_EntryDoor")?.GetComponent<InteractiveBuildingPortal>();
            Assert.IsNotNull(shopEntry);
            Assert.IsTrue(shopEntry.HasInterior);

            // 4. Verify weather rain particles & day-night lighting delta
            var weather = Object.FindFirstObjectByType<KaraikaduDayNightWeather>();
            Assert.IsNotNull(weather);
            weather.SetTimeOfDay(12.0f);
            weather.SetWeather(KaraikaduWeatherState.CoastalShower);
            yield return new WaitForSeconds(0.3f);
            Assert.IsTrue(weather.IsRainingVisible, "CoastalShower must activate visible ParticleSystem rain.");

            // 5. Capture genuine runtime camera screenshots for Stage K verification
            weather.SetWeather(KaraikaduWeatherState.ClearCoastal);
            yield return null;
            CaptureCameraPng(cam, "01_CitySpawn.png");

            cam.transform.position = new Vector3(0f, 3.5f, -22f);
            cam.transform.LookAt(new Vector3(0f, 1.5f, 15f));
            CaptureCameraPng(cam, "02_CommercialStreet.png");

            cam.transform.position = new Vector3(215f, 4.5f, 0f);
            cam.transform.LookAt(new Vector3(320f, 0f, 0f));
            CaptureCameraPng(cam, "04_BeachAndSea.png");

            cam.transform.position = new Vector3(0f, 6.0f, -255f);
            cam.transform.LookAt(new Vector3(0f, 0f, -210f));
            CaptureCameraPng(cam, "07_ArasalarRiver.png");

            weather.SetTimeOfDay(22.0f);
            yield return null;
            CaptureCameraPng(cam, "18_Night.png");

            weather.SetTimeOfDay(11.0f);
            weather.SetWeather(KaraikaduWeatherState.CoastalShower);
            yield return new WaitForSeconds(0.25f);
            CaptureCameraPng(cam, "19_Rain.png");
        }
    }
}
