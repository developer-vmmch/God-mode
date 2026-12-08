// Phase061ScreenshotCapturer.cs — POWER UNKNOWN V0.6.1 (Phase 06.1A & 06.1J)
// CSVS IT Tech — Deterministic offscreen camera screenshot capture in Unity 6 URP.

using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using CSVS.GodMode.Animation;
using CSVS.GodMode.Characters;

namespace CSVS.GodMode.Editor
{
    public static class Phase061ScreenshotCapturer
    {
        private const string OutDir = "Assets/Art/Screenshots";

        [MenuItem("POWER UNKNOWN/Capture Phase 06.1A Face Check")]
        public static void CaptureFaceLabCheck()
        {
            Directory.CreateDirectory(OutDir);
            EditorSceneManager.OpenScene("Assets/Scenes/CharacterFaceLab.unity", OpenSceneMode.Single);

            Camera cam = Camera.main;
            if (cam == null)
            {
                Debug.LogError("[FaceCheck] MainCamera not found");
                return;
            }

            var pcs = Object.FindObjectsByType<CentralizedPlayerController>(FindObjectsSortMode.None);
            foreach (var pc in pcs)
            {
                string shortName = pc.name.Contains("Raj") ? "Raj" : (pc.name.Contains("Water") ? "WaterGirl" : "Officer");
                float headY = shortName == "Raj" ? 1.82f : (shortName == "WaterGirl" ? 1.54f : 1.66f);

                // 1. Face Close-Up
                Vector3 focus = pc.transform.position + Vector3.up * headY;
                cam.transform.position = focus + pc.transform.forward * 0.62f + Vector3.up * 0.02f;
                cam.transform.LookAt(focus);
                RenderToPng(cam, Path.Combine(OutDir, $"Phase061_Face_{shortName}.png"), 1280, 720);

                // 2. Full-Body Front
                Vector3 bodyFocus = pc.transform.position + Vector3.up * 1.0f;
                cam.transform.position = bodyFocus + pc.transform.forward * 3.0f + Vector3.up * 0.15f;
                cam.transform.LookAt(bodyFocus);
                RenderToPng(cam, Path.Combine(OutDir, $"Phase061_Front_{shortName}.png"), 1280, 720);

                // 3. Full-Body Rear
                cam.transform.position = bodyFocus - pc.transform.forward * 3.0f + Vector3.up * 0.15f;
                cam.transform.LookAt(bodyFocus);
                RenderToPng(cam, Path.Combine(OutDir, $"Phase061_Rear_{shortName}.png"), 1280, 720);
            }

            AssetDatabase.Refresh();
            Debug.Log("[FaceCheck] Captured Phase 06.1A Face, Front, and Rear screenshots.");
        }

        [MenuItem("POWER UNKNOWN/Capture All Phase 06.1 Visual Evidence")]
        public static void CaptureAllPhase061Screenshots()
        {
            CaptureFaceLabCheck();

            // Capture CombatControlsLab
            EditorSceneManager.OpenScene("Assets/Scenes/CombatControlsLab.unity", OpenSceneMode.Single);
            Camera cam = Camera.main;
            if (cam != null)
            {
                cam.transform.position = new Vector3(0f, 3.8f, -6.5f);
                cam.transform.LookAt(new Vector3(0f, 1.0f, 5.0f));
                RenderToPng(cam, Path.Combine(OutDir, "Phase061_CombatControlsLab.png"), 1280, 720);
            }

            // Capture Karaikadu Street + Raj in world
            EditorSceneManager.OpenScene("Assets/Scenes/Karaikadu_VisualSlice.unity", OpenSceneMode.Single);
            cam = Camera.main;
            if (cam != null)
            {
                cam.transform.position = new Vector3(0f, 2.6f, -6.5f);
                cam.transform.LookAt(new Vector3(0f, 1.2f, 4.0f));
                RenderToPng(cam, Path.Combine(OutDir, "Phase061_Karaikadu_Street.png"), 1280, 720);
            }

            AssetDatabase.Refresh();
            Debug.Log("[Phase061Screenshots] Captured all Phase 06.1 visual evidence.");
        }

        [MenuItem("POWER UNKNOWN/Capture Phase 05CG Visual Evidence")]
        public static void CapturePhase05CGScreenshots()
        {
            Directory.CreateDirectory(OutDir);
            EditorSceneManager.OpenScene("Assets/Scenes/Karaikadu_VisualSlice.unity", OpenSceneMode.Single);
            Camera cam = Camera.main;
            if (cam == null) return;

            // 1. Karaikadu Street Overview (with VMM-112, skyline, benches, crates)
            cam.transform.position = new Vector3(0f, 3.0f, -6.5f);
            cam.transform.LookAt(new Vector3(0f, 1.2f, 5.5f));
            RenderToPng(cam, Path.Combine(OutDir, "Phase05CG_Karaikadu_Environment.png"), 1280, 720);

            // 2. VMM-112 Exterior Close-Up
            var vmm = GameObject.Find("VMM112_PoliceCruiser");
            if (vmm != null)
            {
                cam.transform.position = vmm.transform.position + new Vector3(3.4f, 1.6f, -3.8f);
                cam.transform.LookAt(vmm.transform.position + Vector3.up * 0.6f);
                RenderToPng(cam, Path.Combine(OutDir, "Phase05CG_VMM112_Exterior.png"), 1280, 720);

                // 3. VMM-112 Interior Close-Up
                cam.transform.position = vmm.transform.position + new Vector3(-0.35f, 1.15f, 0.25f);
                cam.transform.LookAt(vmm.transform.position + new Vector3(-0.35f, 0.85f, -0.6f));
                RenderToPng(cam, Path.Combine(OutDir, "Phase05CG_VMM112_Interior.png"), 1280, 720);
            }

            // 4. Police Armor & Mehazode PZ-01 Showcase
            var officer = GameObject.Find("PF_OfficerLourduraj");
            if (officer != null)
            {
                var normal = officer.transform.Find("Model");
                var armor  = officer.transform.Find("PoliceArmorRoot");
                var mech   = officer.transform.Find("MehazodeRoot");

                if (normal != null) normal.gameObject.SetActive(false);
                if (armor != null)
                {
                    armor.gameObject.SetActive(true);
                    cam.transform.position = officer.transform.position + new Vector3(1.5f, 1.3f, 2.6f);
                    cam.transform.LookAt(officer.transform.position + Vector3.up * 1.0f);
                    RenderToPng(cam, Path.Combine(OutDir, "Phase05CG_PoliceArmor.png"), 1280, 720);
                    armor.gameObject.SetActive(false);
                }
                if (mech != null)
                {
                    mech.gameObject.SetActive(true);
                    cam.transform.position = officer.transform.position + new Vector3(4.5f, 4.2f, 8.5f);
                    cam.transform.LookAt(officer.transform.position + Vector3.up * 3.0f);
                    RenderToPng(cam, Path.Combine(OutDir, "Phase05CG_Mehazode_Gameplay.png"), 1280, 720);
                    mech.gameObject.SetActive(false);
                }
                if (normal != null) normal.gameObject.SetActive(true);
            }

            AssetDatabase.Refresh();
            Debug.Log("[Phase05CGScreenshots] Captured VMM-112, Police Armor, Mehazode, and Karaikadu evidence.");
        }

        [MenuItem("POWER UNKNOWN/Capture Phase 07 District Screenshots")]
        public static void CapturePhase07Screenshots()
        {
            Directory.CreateDirectory(OutDir);
            EditorSceneManager.OpenScene("Assets/Scenes/Karaikadu_VisualSlice.unity", OpenSceneMode.Single);
            Camera cam = Camera.main;
            if (cam == null) return;

            // 1. Commercial Core & Traffic/Pedestrians
            cam.transform.position = new Vector3(0f, 5.5f, -14f);
            cam.transform.LookAt(new Vector3(0f, 1.5f, 10f));
            RenderToPng(cam, Path.Combine(OutDir, "Phase07_Commercial_District.png"), 1280, 720);

            // 2. Police HQ District
            cam.transform.position = new Vector3(-92f, 8.0f, -6f);
            cam.transform.LookAt(new Vector3(-120f, 4.0f, 22f));
            RenderToPng(cam, Path.Combine(OutDir, "Phase07_PoliceHQ_District.png"), 1280, 720);

            // 3. Residential District
            cam.transform.position = new Vector3(95f, 7.5f, -8f);
            cam.transform.LookAt(new Vector3(125f, 3.5f, 15f));
            RenderToPng(cam, Path.Combine(OutDir, "Phase07_Residential_District.png"), 1280, 720);

            // 4. Coastal Promenade
            cam.transform.position = new Vector3(0f, 6.0f, 105f);
            cam.transform.LookAt(new Vector3(0f, 1.0f, 145f));
            RenderToPng(cam, Path.Combine(OutDir, "Phase07_Coastal_District.png"), 1280, 720);

            // 5. Port & Industrial
            cam.transform.position = new Vector3(-115f, 9.0f, -110f);
            cam.transform.LookAt(new Vector3(-145f, 4.0f, -140f));
            RenderToPng(cam, Path.Combine(OutDir, "Phase07_Port_District.png"), 1280, 720);

            AssetDatabase.Refresh();
            Debug.Log("[Phase07Screenshots] Captured all 5 Karaikadu district screenshots.");
        }

        public static void RenderToPng(Camera cam, string path, int w, int h)
        {
            RenderTexture rt = new RenderTexture(w, h, 24, RenderTextureFormat.ARGB32);
            RenderTexture prev = cam.targetTexture;
            RenderTexture prevActive = RenderTexture.active;
            cam.targetTexture = rt;
            cam.Render();
            RenderTexture.active = rt;
            Texture2D tex = new Texture2D(w, h, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
            tex.Apply();
            File.WriteAllBytes(path, tex.EncodeToPNG());
            cam.targetTexture = prev;
            RenderTexture.active = prevActive;
            Object.DestroyImmediate(rt);
            Object.DestroyImmediate(tex);
        }
    }
}
