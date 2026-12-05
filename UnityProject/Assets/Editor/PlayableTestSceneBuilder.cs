// PlayableTestSceneBuilder.cs — POWER UNKNOWN V0.4.0 (Phase 04C)
// CSVS IT Tech — Dedicated Playable Character & Movement QA Test Scene Generator (Step 6)

using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System.Collections.Generic;
using CSVS.GodMode.Characters;
using CSVS.GodMode.Player;
using CSVS.GodMode.UI;

namespace CSVS.GodMode.Editor
{
    public static class PlayableTestSceneBuilder
    {
        private const string ScenePath = "Assets/Scenes/Phase04_PlayableTest.unity";
        private const string MatsDir = "Assets/Art/Materials/QA";

        [MenuItem("Power Unknown/Phase 04/Create Playable Test Scene")]
        public static void CreatePlayableTestScene()
        {
            // 1. Validate all 3 required playable character prefabs exist BEFORE creating scene
            string[] prefabPaths = {
                "Assets/Prefabs/Characters/PF_OfficerLourduraj.prefab",
                "Assets/Prefabs/Characters/PF_StrengthHeroRaj.prefab",
                "Assets/Prefabs/Characters/PF_WaterGirl.prefab"
            };

            List<GameObject> loadedPrefabs = new List<GameObject>();
            foreach (var p in prefabPaths)
            {
                GameObject pf = AssetDatabase.LoadAssetAtPath<GameObject>(p);
                if (pf == null)
                {
                    Debug.LogError($"[PlayableTestSceneBuilder ABORTED] Required character prefab missing: {p}. Run 'Build Genuine Animators & Character Prefabs' first.");
                    return;
                }
                loadedPrefabs.Add(pf);
            }

            Directory.CreateDirectory("Assets/Scenes");
            Directory.CreateDirectory(MatsDir);

            // 2. Create/Load URP Lit Materials
            Material matRoad     = GetOrCreateURPMaterial("M_QA_Road",     new Color(0.16f, 0.17f, 0.19f), 0.15f);
            Material matPavement = GetOrCreateURPMaterial("M_QA_Pavement", new Color(0.55f, 0.56f, 0.58f), 0.20f);
            Material matRamp     = GetOrCreateURPMaterial("M_QA_Ramp",     new Color(0.38f, 0.42f, 0.46f), 0.25f);
            Material matWall     = GetOrCreateURPMaterial("M_QA_Wall",     new Color(0.76f, 0.72f, 0.65f), 0.15f);
            Material matCrate    = GetOrCreateURPMaterial("M_QA_Crate",    new Color(0.82f, 0.55f, 0.12f), 0.35f);

            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            // 3. Neutral Daylight Sun
            Light sun = Object.FindFirstObjectByType<Light>();
            if (sun != null)
            {
                sun.color = new Color(1.0f, 0.96f, 0.90f);
                sun.intensity = 2.2f;
                sun.transform.rotation = Quaternion.Euler(50f, -35f, 0f);
            }

            // 4. Road & Pavement Ground
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ground.name = "Road_Ground";
            ground.transform.position = new Vector3(0f, -0.5f, 0f);
            ground.transform.localScale = new Vector3(80f, 1f, 80f);
            ground.GetComponent<Renderer>().sharedMaterial = matRoad;

            GameObject pavement = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pavement.name = "Curb_Pavement";
            pavement.transform.position = new Vector3(12f, 0.125f, 0f);
            pavement.transform.localScale = new Vector3(12f, 0.25f, 40f);
            pavement.GetComponent<Renderer>().sharedMaterial = matPavement;

            // 5. Stairs (10 steps for Foot IK verification)
            GameObject stairsParent = new GameObject("QA_Stairs");
            for (int i = 0; i < 10; i++)
            {
                GameObject step = GameObject.CreatePrimitive(PrimitiveType.Cube);
                step.name = $"Step_{i + 1}";
                step.transform.SetParent(stairsParent.transform);
                step.transform.position = new Vector3(-10f, 0.1f + i * 0.2f, 5f + i * 0.45f);
                step.transform.localScale = new Vector3(4f, 0.2f, 0.5f);
                step.GetComponent<Renderer>().sharedMaterial = matPavement;
            }

            // 6. Slopes (15 deg & 25 deg ramps)
            GameObject ramp15 = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ramp15.name = "QA_Slope_15deg";
            ramp15.transform.position = new Vector3(-4f, 1.0f, 10f);
            ramp15.transform.rotation = Quaternion.Euler(-15f, 0f, 0f);
            ramp15.transform.localScale = new Vector3(4f, 0.4f, 10f);
            ramp15.GetComponent<Renderer>().sharedMaterial = matRamp;

            GameObject ramp25 = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ramp25.name = "QA_Slope_25deg";
            ramp25.transform.position = new Vector3(2f, 1.6f, 10f);
            ramp25.transform.rotation = Quaternion.Euler(-25f, 0f, 0f);
            ramp25.transform.localScale = new Vector3(4f, 0.4f, 10f);
            ramp25.GetComponent<Renderer>().sharedMaterial = matRamp;

            // 7. Narrow Passage Corridor (Camera collision verification)
            GameObject wallL = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wallL.name = "QA_NarrowWall_Left";
            wallL.transform.position = new Vector3(10f, 2f, -10f);
            wallL.transform.localScale = new Vector3(0.5f, 4f, 12f);
            wallL.GetComponent<Renderer>().sharedMaterial = matWall;

            GameObject wallR = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wallR.name = "QA_NarrowWall_Right";
            wallR.transform.position = new Vector3(12.2f, 2f, -10f);
            wallR.transform.localScale = new Vector3(0.5f, 4f, 12f);
            wallR.GetComponent<Renderer>().sharedMaterial = matWall;

            // 8. Grabbable Heavy Crates (for Raj Lift/Carry/Throw)
            for (int i = 0; i < 3; i++)
            {
                GameObject crate = GameObject.CreatePrimitive(PrimitiveType.Cube);
                crate.name = $"QA_HeavyCrate_{i + 1}";
                crate.transform.position = new Vector3(6f + i * 2.5f, 0.75f, -4f);
                crate.transform.localScale = new Vector3(1.2f, 1.2f, 1.2f);
                crate.GetComponent<Renderer>().sharedMaterial = matCrate;
                var rb = crate.AddComponent<Rigidbody>();
                rb.mass = 250f;
            }

            // 9. Single Main Camera with ImprovedCameraController (No duplicate cameras)
            Camera mainCam = Camera.main;
            ImprovedCameraController camCtrl = null;
            if (mainCam != null)
            {
                camCtrl = mainCam.gameObject.AddComponent<ImprovedCameraController>();
            }

            // 10. Core Managers (CharacterSwitchManager & CharacterSelectionWheel)
            GameObject managers = new GameObject("GameManagers");
            var switchMgr = managers.AddComponent<CharacterSwitchManager>();
            switchMgr.InitializeRegistry();
            managers.AddComponent<CharacterSelectionWheel>();

            if (switchMgr.RegisteredCharacters.Count != 3)
            {
                Debug.LogError($"[PlayableTestSceneBuilder] Expected 3 registered character slots, got {switchMgr.RegisteredCharacters.Count}.");
                return;
            }

            // 11. Instantiate all 3 Playable Character Prefabs
            Vector3[] spawns = {
                new Vector3(0f, 0.1f, 0f),
                new Vector3(3f, 0.1f, 0f),
                new Vector3(-3f, 0.1f, 0f)
            };

            for (int i = 0; i < 3; i++)
            {
                GameObject inst = (GameObject)PrefabUtility.InstantiatePrefab(loadedPrefabs[i]);
                inst.transform.position = spawns[i];
                switchMgr.RegisterCharacterTransform((PlayableCharacterID)i, inst.transform);
                if (i == 0 && camCtrl != null)
                    camCtrl.SetTarget(inst.transform);
            }

            AssetDatabase.SaveAssets();
            EditorSceneManager.SaveScene(scene, ScenePath);
            Debug.Log($"[Phase 04C] Created Playable Test Scene with 3 verified characters & URP materials -> {ScenePath}");
        }

        private static Material GetOrCreateURPMaterial(string name, Color color, float smoothness)
        {
            string path = Path.Combine(MatsDir, $"{name}.mat");
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                Shader urpLit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
                mat = new Material(urpLit);
                mat.name = name;
                mat.SetColor("_BaseColor", color);
                mat.SetFloat("_Smoothness", smoothness);
                AssetDatabase.CreateAsset(mat, path);
            }
            return mat;
        }
    }
}
