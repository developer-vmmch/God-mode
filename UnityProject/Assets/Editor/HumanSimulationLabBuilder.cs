// HumanSimulationLabBuilder.cs — POWER UNKNOWN V0.6.0 (Phase 06A/06C)
// CSVS IT Tech — Dedicated Human Anatomy, Grounding, Scale, Gait & Facial Expression Lab

using UnityEngine;
using UnityEngine.Rendering;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System.Collections.Generic;
using CSVS.GodMode.Characters;
using CSVS.GodMode.Player;
using CSVS.GodMode.UI;

namespace CSVS.GodMode.Editor
{
    public static class HumanSimulationLabBuilder
    {
        private const string ScenePath = "Assets/Scenes/HumanSimulationLab.unity";

        [MenuItem("Power Unknown/Phase 06/Create Human Simulation Lab")]
        public static void CreateHumanSimulationLab()
        {
            string[] charPrefabs = {
                "Assets/Prefabs/Characters/PF_OfficerLourduraj.prefab",
                "Assets/Prefabs/Characters/PF_StrengthHeroRaj.prefab",
                "Assets/Prefabs/Characters/PF_WaterGirl.prefab"
            };
            List<GameObject> heroes = new List<GameObject>();
            foreach (var p in charPrefabs)
            {
                var pf = AssetDatabase.LoadAssetAtPath<GameObject>(p);
                if (pf == null) { Debug.LogError($"Missing {p}"); return; }
                heroes.Add(pf);
            }

            Directory.CreateDirectory("Assets/Scenes");
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            // Neutral Studio Lighting
            Light sun = Object.FindFirstObjectByType<Light>();
            if (sun != null)
            {
                sun.color = new Color(1.0f, 0.98f, 0.95f);
                sun.intensity = 1.65f;
                sun.shadows = LightShadows.Soft;
                sun.shadowStrength = 0.55f;
                sun.transform.rotation = Quaternion.Euler(42f, -30f, 0f);
            }
            var fillObj = new GameObject("Studio_FillLight");
            var fill = fillObj.AddComponent<Light>();
            fill.type = LightType.Directional;
            fill.color = new Color(0.85f, 0.90f, 1.0f);
            fill.intensity = 0.65f;
            fill.shadows = LightShadows.None;
            fillObj.transform.rotation = Quaternion.Euler(15f, 160f, 0f);

            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.65f, 0.72f, 0.82f);
            RenderSettings.ambientEquatorColor = new Color(0.58f, 0.60f, 0.64f);
            RenderSettings.ambientGroundColor = new Color(0.42f, 0.42f, 0.44f);

            // Studio Floor (top at y = 0.0)
            var floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.name = "Lab_StudioFloor";
            floor.transform.position = new Vector3(0f, -0.5f, 0f);
            floor.transform.localScale = new Vector3(60f, 1f, 60f);

            // Scale Measurement Wall (1.0m, 1.5m, 1.75m, 1.85m, 2.05m markers)
            var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.name = "Lab_ScaleWall";
            wall.transform.position = new Vector3(0f, 1.5f, 4.0f);
            wall.transform.localScale = new Vector3(12f, 3.0f, 0.2f);
            float[] heights = { 1.0f, 1.5f, 1.75f, 1.85f, 2.05f };
            foreach (float h in heights)
            {
                var marker = GameObject.CreatePrimitive(PrimitiveType.Cube);
                marker.name = $"ScaleMarker_{h:F2}m";
                marker.transform.position = new Vector3(0f, h, 3.88f);
                marker.transform.localScale = new Vector3(11.6f, 0.02f, 0.04f);
                Object.DestroyImmediate(marker.GetComponent<Collider>());
            }

            // Stairs, Slopes & Uneven Track
            for (int i = 0; i < 8; i++)
            {
                var step = GameObject.CreatePrimitive(PrimitiveType.Cube);
                step.name = $"Lab_Step_{i + 1}";
                step.transform.position = new Vector3(-8f, 0.1f + i * 0.18f, 4f + i * 0.42f);
                step.transform.localScale = new Vector3(3f, 0.2f, 0.45f);
            }
            var slope = GameObject.CreatePrimitive(PrimitiveType.Cube);
            slope.name = "Lab_Slope_15deg";
            slope.transform.position = new Vector3(8f, 0.8f, 7f);
            slope.transform.rotation = Quaternion.Euler(-15f, 0f, 0f);
            slope.transform.localScale = new Vector3(3f, 0.3f, 8f);

            Camera mainCam = Camera.main;
            ImprovedCameraController camCtrl = mainCam != null ? mainCam.gameObject.AddComponent<ImprovedCameraController>() : null;

            var mgrs = new GameObject("GameManagers");
            var switchMgr = mgrs.AddComponent<CharacterSwitchManager>();
            switchMgr.InitializeRegistry();
            mgrs.AddComponent<CharacterSelectionWheel>();
            mgrs.AddComponent<Phase05GameplayHUD>();
            mgrs.AddComponent<Phase06LabInspectorHUD>();

            Vector3[] spawns = { new Vector3(0f, 0f, 0f), new Vector3(2.8f, 0f, 0f), new Vector3(-2.8f, 0f, 0f) };
            for (int i = 0; i < 3; i++)
            {
                GameObject inst = (GameObject)PrefabUtility.InstantiatePrefab(heroes[i]);
                inst.transform.position = spawns[i];
                switchMgr.RegisterCharacterTransform((PlayableCharacterID)i, inst.transform);
                if (i == 0 && camCtrl != null) camCtrl.SetTarget(inst.transform);
            }

            AssetDatabase.SaveAssets();
            EditorSceneManager.SaveScene(scene, ScenePath);
            Debug.Log($"[Phase 06A] Created HumanSimulationLab -> {ScenePath}");
        }
    }
}
