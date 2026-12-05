// PlayableTestSceneBuilder.cs — POWER UNKNOWN V0.4.0 (Phase 04B)
// CSVS IT Tech — Dedicated Playable Character & Movement QA Test Scene Generator (Section 9)

using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using CSVS.GodMode.Characters;
using CSVS.GodMode.Player;
using CSVS.GodMode.UI;

namespace CSVS.GodMode.Editor
{
    public static class PlayableTestSceneBuilder
    {
        private const string ScenePath = "Assets/Scenes/Phase04_PlayableTest.unity";

        [MenuItem("Power Unknown/Phase 04/Create Playable Test Scene")]
        public static void CreatePlayableTestScene()
        {
            Directory.CreateDirectory("Assets/Scenes");
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            // 1. Neutral Daylight Sun
            Light sun = Object.FindFirstObjectByType<Light>();
            if (sun != null)
            {
                sun.color = new Color(1.0f, 0.96f, 0.90f);
                sun.intensity = 2.2f;
                sun.transform.rotation = Quaternion.Euler(50f, -35f, 0f);
            }

            // 2. Road & Pavement Ground
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ground.name = "Road_Ground";
            ground.transform.position = new Vector3(0f, -0.5f, 0f);
            ground.transform.localScale = new Vector3(80f, 1f, 80f);

            GameObject pavement = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pavement.name = "Curb_Pavement";
            pavement.transform.position = new Vector3(12f, 0.125f, 0f);
            pavement.transform.localScale = new Vector3(12f, 0.25f, 40f);

            // 3. Stairs (10 steps for Foot IK verification)
            GameObject stairsParent = new GameObject("QA_Stairs");
            for (int i = 0; i < 10; i++)
            {
                GameObject step = GameObject.CreatePrimitive(PrimitiveType.Cube);
                step.name = $"Step_{i + 1}";
                step.transform.SetParent(stairsParent.transform);
                step.transform.position = new Vector3(-10f, 0.1f + i * 0.2f, 5f + i * 0.45f);
                step.transform.localScale = new Vector3(4f, 0.2f, 0.5f);
            }

            // 4. Slopes (15 deg & 25 deg ramps)
            GameObject ramp15 = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ramp15.name = "QA_Slope_15deg";
            ramp15.transform.position = new Vector3(-4f, 1.0f, 10f);
            ramp15.transform.rotation = Quaternion.Euler(-15f, 0f, 0f);
            ramp15.transform.localScale = new Vector3(4f, 0.4f, 10f);

            GameObject ramp25 = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ramp25.name = "QA_Slope_25deg";
            ramp25.transform.position = new Vector3(2f, 1.6f, 10f);
            ramp25.transform.rotation = Quaternion.Euler(-25f, 0f, 0f);
            ramp25.transform.localScale = new Vector3(4f, 0.4f, 10f);

            // 5. Narrow Passage Corridor (Camera collision verification)
            GameObject wallL = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wallL.name = "QA_NarrowWall_Left";
            wallL.transform.position = new Vector3(10f, 2f, -10f);
            wallL.transform.localScale = new Vector3(0.5f, 4f, 12f);

            GameObject wallR = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wallR.name = "QA_NarrowWall_Right";
            wallR.transform.position = new Vector3(12.2f, 2f, -10f);
            wallR.transform.localScale = new Vector3(0.5f, 4f, 12f);

            // 6. Grabbable Heavy Crates (for Raj Lift/Carry/Throw)
            for (int i = 0; i < 3; i++)
            {
                GameObject crate = GameObject.CreatePrimitive(PrimitiveType.Cube);
                crate.name = $"QA_HeavyCrate_{i + 1}";
                crate.transform.position = new Vector3(6f + i * 2.5f, 0.75f, -4f);
                crate.transform.localScale = new Vector3(1.2f, 1.2f, 1.2f);
                var rb = crate.AddComponent<Rigidbody>();
                rb.mass = 250f;
            }

            // 7. Single Main Camera with ImprovedCameraController
            Camera mainCam = Camera.main;
            ImprovedCameraController camCtrl = null;
            if (mainCam != null)
            {
                camCtrl = mainCam.gameObject.AddComponent<ImprovedCameraController>();
            }

            // 8. Core Managers (CharacterSwitchManager & CharacterSelectionWheel)
            GameObject managers = new GameObject("GameManagers");
            var switchMgr = managers.AddComponent<CharacterSwitchManager>();
            managers.AddComponent<CharacterSelectionWheel>();

            // 9. Instantiate the 3 Playable Character Prefabs if built
            string[] prefabPaths = {
                "Assets/Prefabs/Characters/PF_OfficerLourduraj.prefab",
                "Assets/Prefabs/Characters/PF_StrengthHeroRaj.prefab",
                "Assets/Prefabs/Characters/PF_WaterGirl.prefab"
            };
            Vector3[] spawns = {
                new Vector3(0f, 0.1f, 0f),
                new Vector3(3f, 0.1f, 0f),
                new Vector3(-3f, 0.1f, 0f)
            };

            for (int i = 0; i < 3; i++)
            {
                GameObject pf = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPaths[i]);
                if (pf != null)
                {
                    GameObject inst = (GameObject)PrefabUtility.InstantiatePrefab(pf);
                    inst.transform.position = spawns[i];
                    switchMgr.RegisterCharacterTransform((PlayableCharacterID)i, inst.transform);
                    if (i == 0 && camCtrl != null)
                        camCtrl.SetTarget(inst.transform);
                }
            }

            EditorSceneManager.SaveScene(scene, ScenePath);
            Debug.Log($"[Phase 04B] Created Playable Test Scene -> {ScenePath}");
        }
    }
}
