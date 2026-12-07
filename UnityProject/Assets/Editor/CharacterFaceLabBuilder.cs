// CharacterFaceLabBuilder.cs — POWER UNKNOWN V0.6.1 (Phase 06.1A A8)
// CSVS IT Tech — Builds Assets/Scenes/CharacterFaceLab.unity with neutral 3-point studio lighting
// and all 3 MPFB characters positioned for close-up facial, body, and expression inspection (F4).

using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using CSVS.GodMode.UI;

namespace CSVS.GodMode.Editor
{
    public static class CharacterFaceLabBuilder
    {
        private const string ScenePath = "Assets/Scenes/CharacterFaceLab.unity";

        [MenuItem("POWER UNKNOWN/Build Character Face Lab (F4)")]
        public static void BuildCharacterFaceLab()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Studio Camera
            GameObject camObj = new GameObject("StudioCamera");
            camObj.tag = "MainCamera";
            Camera cam = camObj.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.16f, 0.18f, 0.22f, 1f);
            cam.nearClipPlane = 0.05f;
            camObj.AddComponent<AudioListener>();

            // Neutral 3-Point Studio Lighting
            GameObject keyLight = new GameObject("Studio_KeyLight");
            Light kl = keyLight.AddComponent<Light>();
            kl.type = LightType.Directional;
            kl.intensity = 1.15f;
            kl.color = new Color(1.0f, 0.98f, 0.95f);
            kl.shadows = LightShadows.Soft;
            keyLight.transform.rotation = Quaternion.Euler(35f, -35f, 0f);

            GameObject fillLight = new GameObject("Studio_FillLight");
            Light fl = fillLight.AddComponent<Light>();
            fl.type = LightType.Directional;
            fl.intensity = 0.55f;
            fl.color = new Color(0.88f, 0.93f, 1.0f);
            fl.shadows = LightShadows.None;
            fillLight.transform.rotation = Quaternion.Euler(15f, 135f, 0f);

            GameObject rimLight = new GameObject("Studio_RimLight");
            Light rl = rimLight.AddComponent<Light>();
            rl.type = LightType.Directional;
            rl.intensity = 0.45f;
            rl.color = new Color(0.95f, 0.97f, 1.0f);
            rl.shadows = LightShadows.None;
            rimLight.transform.rotation = Quaternion.Euler(20f, 180f, 0f);

            // Studio Floor
            GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Plane);
            floor.name = "Studio_Floor";
            floor.transform.position = Vector3.zero;
            floor.transform.localScale = new Vector3(3f, 1f, 3f);
            Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
            if (urpLit != null)
            {
                string floorMatPath = "Assets/Art/Materials/M_Studio_Floor.mat";
                Material floorMat = AssetDatabase.LoadAssetAtPath<Material>(floorMatPath);
                if (floorMat == null)
                {
                    floorMat = new Material(urpLit);
                    AssetDatabase.CreateAsset(floorMat, floorMatPath);
                }
                floorMat.SetColor("_BaseColor", new Color(0.24f, 0.26f, 0.29f));
                floorMat.SetFloat("_Smoothness", 0.15f);
                EditorUtility.SetDirty(floorMat);
                floor.GetComponent<MeshRenderer>().sharedMaterial = floorMat;
            }

            // Instantiate the 3 Official Playable Heroes side-by-side
            string[] prefabs = {
                "Assets/Prefabs/Characters/PF_OfficerLourduraj.prefab",
                "Assets/Prefabs/Characters/PF_StrengthHeroRaj.prefab",
                "Assets/Prefabs/Characters/PF_WaterGirl.prefab"
            };
            float[] xs = { -2.0f, 0f, 2.0f };
            for (int i = 0; i < prefabs.Length; i++)
            {
                GameObject pf = AssetDatabase.LoadAssetAtPath<GameObject>(prefabs[i]);
                if (pf != null)
                {
                    GameObject inst = (GameObject)PrefabUtility.InstantiatePrefab(pf);
                    inst.transform.position = new Vector3(xs[i], 0f, 0f);
                    inst.transform.rotation = Quaternion.identity;
                }
            }

            GameObject hudObj = new GameObject("FaceLabHUD");
            hudObj.AddComponent<Phase061FaceLabInspectorHUD>();

            EditorSceneManager.SaveScene(scene, ScenePath);

            // Register in EditorBuildSettings if not present
            var list = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            if (!list.Exists(s => s.path == ScenePath))
            {
                list.Add(new EditorBuildSettingsScene(ScenePath, true));
                EditorBuildSettings.scenes = list.ToArray();
            }

            AssetDatabase.SaveAssets();
            Debug.Log($"[CharacterFaceLabBuilder] Built {ScenePath}");
        }
    }
}
