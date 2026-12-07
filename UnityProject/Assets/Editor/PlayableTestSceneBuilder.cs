// PlayableTestSceneBuilder.cs — POWER UNKNOWN V0.5.0 (Phase 05B)
// CSVS IT Tech — Compact Playable Presentation Area, Balanced Daylight, Functional HUD & QA Test Areas

using UnityEngine;
using UnityEngine.Rendering;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System.Collections.Generic;
using CSVS.GodMode.Characters;
using CSVS.GodMode.Physics3D;
using CSVS.GodMode.Player;
using CSVS.GodMode.UI;

namespace CSVS.GodMode.Editor
{
    public static class PlayableTestSceneBuilder
    {
        private const string ScenePath = "Assets/Scenes/Phase04_PlayableTest.unity";
        private const string MatsDir = "Assets/Art/Materials/QA";
        private const string TexDir  = "Assets/Art/Textures/QA";

        [MenuItem("Power Unknown/Phase 04/Create Playable Test Scene")]
        public static void CreatePlayableTestScene()
        {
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
            Directory.CreateDirectory(TexDir);

            // Procedural 512px Asphalt & Concrete Textures (zero external multi-GB downloads)
            Texture2D asphaltTex = GetOrCreateAsphaltTexture();

            // URP Lit Materials
            Material matRoad     = GetOrCreateURPMaterial("M_QA_Road",     new Color(0.24f, 0.25f, 0.28f), 0.18f, asphaltTex, 18f);
            Material matPavement = GetOrCreateURPMaterial("M_QA_Pavement", new Color(0.62f, 0.61f, 0.59f), 0.22f);
            Material matLineW    = GetOrCreateURPMaterial("M_QA_LineWhite",new Color(0.92f, 0.92f, 0.90f), 0.25f);
            Material matLineY    = GetOrCreateURPMaterial("M_QA_LineYellow",new Color(0.92f, 0.74f, 0.18f), 0.25f);
            Material matGrass    = GetOrCreateURPMaterial("M_QA_Grass",    new Color(0.20f, 0.42f, 0.22f), 0.15f);
            Material matRamp     = GetOrCreateURPMaterial("M_QA_Ramp",     new Color(0.42f, 0.46f, 0.50f), 0.28f);
            Material matWall     = GetOrCreateURPMaterial("M_QA_Wall",     new Color(0.78f, 0.73f, 0.66f), 0.18f);
            Material matBuilding = GetOrCreateURPMaterial("M_QA_Building", new Color(0.74f, 0.68f, 0.60f), 0.20f);
            Material matAccent   = GetOrCreateURPMaterial("M_QA_Accent",   new Color(0.12f, 0.64f, 0.82f), 0.45f, null, 1f, 0.3f);
            Material matMetal    = GetOrCreateURPMaterial("M_QA_Metal",    new Color(0.22f, 0.25f, 0.30f), 0.55f, null, 1f, 0.8f);
            Material matCrate    = GetOrCreateURPMaterial("M_QA_Crate",    new Color(0.82f, 0.55f, 0.12f), 0.35f);

            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            // 1. Balanced Daylight & Face-Friendly Ambient Lighting
            Light sun = Object.FindFirstObjectByType<Light>();
            if (sun != null)
            {
                sun.color = new Color(1.0f, 0.96f, 0.89f);
                sun.intensity = 1.65f;
                sun.shadows = LightShadows.Soft;
                sun.shadowStrength = 0.62f;
                sun.shadowBias = 0.05f;
                sun.shadowNormalBias = 0.4f;
                sun.transform.rotation = Quaternion.Euler(48f, -32f, 0f);
            }

            // Soft Sky/Ground Bounce Fill Light (prevents dark faces without washing out shadows)
            GameObject fillObj = new GameObject("Daylight_FillBounce");
            Light fillLight = fillObj.AddComponent<Light>();
            fillLight.type = LightType.Directional;
            fillLight.color = new Color(0.76f, 0.86f, 1.0f);
            fillLight.intensity = 0.48f;
            fillLight.shadows = LightShadows.None;
            fillObj.transform.rotation = Quaternion.Euler(25f, 145f, 0f);

            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.58f, 0.70f, 0.88f);
            RenderSettings.ambientEquatorColor = new Color(0.54f, 0.57f, 0.62f);
            RenderSettings.ambientGroundColor = new Color(0.36f, 0.33f, 0.30f);

            // Reflection Probe for Metallic Armor & Gold Sheen (Baked mode = zero runtime RenderTexture cost on UHD 630 & -nographics safe)
            GameObject probeObj = new GameObject("Plaza_ReflectionProbe");
            probeObj.transform.position = new Vector3(0f, 2.5f, 0f);
            ReflectionProbe probe = probeObj.AddComponent<ReflectionProbe>();
            probe.mode = ReflectionProbeMode.Baked;
            probe.size = new Vector3(60f, 20f, 60f);
            probe.resolution = 128;

            // 2. Textured Asphalt Road & Presentation Plaza (top surface at y = 0.0)
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ground.name = "Road_Ground";
            ground.transform.position = new Vector3(0f, -0.5f, 0f);
            ground.transform.localScale = new Vector3(80f, 1f, 80f);
            ground.GetComponent<Renderer>().sharedMaterial = matRoad;

            // Road Markings (center yellow line + dashed white lane markers)
            GameObject markingsParent = new GameObject("Karaikadu_RoadMarkings");
            GameObject centerLine = GameObject.CreatePrimitive(PrimitiveType.Cube);
            centerLine.name = "CenterYellowLine";
            centerLine.transform.SetParent(markingsParent.transform);
            centerLine.transform.position = new Vector3(0f, 0.004f, 0f);
            centerLine.transform.localScale = new Vector3(0.18f, 0.008f, 60f);
            centerLine.GetComponent<Renderer>().sharedMaterial = matLineY;
            Object.DestroyImmediate(centerLine.GetComponent<Collider>());

            for (int z = -24; z <= 24; z += 6)
            {
                for (int side = -1; side <= 1; side += 2)
                {
                    GameObject dash = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    dash.name = $"LaneDash_{side}_{z}";
                    dash.transform.SetParent(markingsParent.transform);
                    dash.transform.position = new Vector3(side * 4.5f, 0.004f, z);
                    dash.transform.localScale = new Vector3(0.14f, 0.008f, 2.5f);
                    dash.GetComponent<Renderer>().sharedMaterial = matLineW;
                    Object.DestroyImmediate(dash.GetComponent<Collider>());
                }
            }

            // 3. Raised Curb & Pavement + Landscaped Strip
            GameObject pavement = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pavement.name = "Curb_Pavement";
            pavement.transform.position = new Vector3(13f, 0.125f, 0f);
            pavement.transform.localScale = new Vector3(12f, 0.25f, 44f);
            pavement.GetComponent<Renderer>().sharedMaterial = matPavement;

            GameObject garden = GameObject.CreatePrimitive(PrimitiveType.Cube);
            garden.name = "Karaikadu_LandscapeStrip";
            garden.transform.position = new Vector3(-16f, 0.06f, -6f);
            garden.transform.localScale = new Vector3(8f, 0.12f, 22f);
            garden.GetComponent<Renderer>().sharedMaterial = matGrass;

            // 4. Streetlights & Compact Futuristic South Indian Structures
            GameObject envParent = new GameObject("Karaikadu_PresentationStructures");
            for (int z = -15; z <= 15; z += 15)
            {
                CreateStreetlight(envParent.transform, new Vector3(7.5f, 0f, z), matMetal, matAccent);
            }

            CreateFuturisticStructure(envParent.transform, "Karaikadu_CivicTower_East", new Vector3(17f, 0f, 12f), new Vector3(7f, 9f, 7f), matBuilding, matAccent);
            CreateFuturisticStructure(envParent.transform, "Karaikadu_TransitHub_North", new Vector3(0f, 0f, 24f), new Vector3(14f, 6f, 6f), matBuilding, matAccent);
            CreateFuturisticStructure(envParent.transform, "Karaikadu_MarketBlock_West", new Vector3(-18f, 0f, 14f), new Vector3(8f, 5.5f, 8f), matBuilding, matAccent);

            // 5. Technical QA Test Areas (Stairs, 15/25 deg Slopes, Narrow Camera Corridor, Crates)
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

            for (int i = 0; i < 3; i++)
            {
                GameObject crate = GameObject.CreatePrimitive(PrimitiveType.Cube);
                crate.name = $"QA_HeavyCrate_{i + 1}";
                crate.transform.position = new Vector3(6f + i * 2.5f, 0.6f, -4f);
                crate.transform.localScale = new Vector3(1.2f, 1.2f, 1.2f);
                crate.GetComponent<Renderer>().sharedMaterial = matCrate;
                var rb = crate.AddComponent<Rigidbody>();
                rb.mass = 250f;
                crate.AddComponent<GravityReceiver>();
            }

            // 5b. Isolated Experimental 3D Gravity QA Zones (never alters main Karaikadu street)
            GameObject gravReduced = GameObject.CreatePrimitive(PrimitiveType.Cube);
            gravReduced.name = "QA_GravityChamber_Reduced";
            gravReduced.transform.position = new Vector3(-16f, 2.5f, -18f);
            gravReduced.transform.localScale = new Vector3(8f, 5f, 8f);
            gravReduced.GetComponent<Collider>().isTrigger = true;
            Object.DestroyImmediate(gravReduced.GetComponent<MeshRenderer>());
            var gvRed = gravReduced.AddComponent<GravityVolume>();
            gvRed.Configure(GravityProfile.CreateReduced(0.35f), 10);

            GameObject gravZero = GameObject.CreatePrimitive(PrimitiveType.Cube);
            gravZero.name = "QA_GravityChamber_Zero";
            gravZero.transform.position = new Vector3(-16f, 2.5f, -28f);
            gravZero.transform.localScale = new Vector3(8f, 5f, 8f);
            gravZero.GetComponent<Collider>().isTrigger = true;
            Object.DestroyImmediate(gravZero.GetComponent<MeshRenderer>());
            var gvZero = gravZero.AddComponent<GravityVolume>();
            gvZero.Configure(GravityProfile.CreateZero(), 20);

            // 6. Single Main Camera with ImprovedCameraController
            Camera mainCam = Camera.main;
            ImprovedCameraController camCtrl = null;
            if (mainCam != null)
            {
                camCtrl = mainCam.gameObject.AddComponent<ImprovedCameraController>();
            }

            // 7. Core Managers & Functional Gameplay HUD
            GameObject managers = new GameObject("GameManagers");
            var switchMgr = managers.AddComponent<CharacterSwitchManager>();
            switchMgr.InitializeRegistry();
            managers.AddComponent<CharacterSelectionWheel>();
            managers.AddComponent<Phase05GameplayHUD>();

            if (switchMgr.RegisteredCharacters.Count != 3)
            {
                Debug.LogError($"[PlayableTestSceneBuilder] Expected 3 registered character slots, got {switchMgr.RegisteredCharacters.Count}.");
                return;
            }

            // 8. Instantiate all 3 Playable Character Prefabs cleanly on ground (y = 0.0f)
            Vector3[] spawns = {
                new Vector3(0f, 0f, 0f),
                new Vector3(2.8f, 0f, 0f),
                new Vector3(-2.8f, 0f, 0f)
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
            EnsureSceneInBuildSettings(ScenePath);
            Debug.Log($"[Phase 05B] Created Playable Presentation Scene with 3 MPFB characters, HUD & Balanced Lighting -> {ScenePath}");
        }

        private static void EnsureSceneInBuildSettings(string scenePath)
        {
            var scenes = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            if (!scenes.Exists(s => s.path == scenePath))
            {
                scenes.Insert(0, new EditorBuildSettingsScene(scenePath, true));
                EditorBuildSettings.scenes = scenes.ToArray();
            }
        }

        private static void CreateStreetlight(Transform parent, Vector3 basePos, Material matMetal, Material matAccent)
        {
            var pole = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pole.name = "Karaikadu_StreetlightPole";
            pole.transform.SetParent(parent);
            pole.transform.position = basePos + new Vector3(0f, 2.5f, 0f);
            pole.transform.localScale = new Vector3(0.14f, 2.5f, 0.14f);
            pole.GetComponent<Renderer>().sharedMaterial = matMetal;

            var lamp = GameObject.CreatePrimitive(PrimitiveType.Cube);
            lamp.name = "Karaikadu_StreetlightHead";
            lamp.transform.SetParent(parent);
            lamp.transform.position = basePos + new Vector3(-0.6f, 4.95f, 0f);
            lamp.transform.localScale = new Vector3(1.4f, 0.12f, 0.35f);
            lamp.GetComponent<Renderer>().sharedMaterial = matAccent;
        }

        private static void CreateFuturisticStructure(Transform parent, string name, Vector3 basePos, Vector3 size, Material matBody, Material matAccent)
        {
            var body = GameObject.CreatePrimitive(PrimitiveType.Cube);
            body.name = name;
            body.transform.SetParent(parent);
            body.transform.position = basePos + new Vector3(0f, size.y * 0.5f, 0f);
            body.transform.localScale = size;
            body.GetComponent<Renderer>().sharedMaterial = matBody;

            var trim = GameObject.CreatePrimitive(PrimitiveType.Cube);
            trim.name = name + "_Trim";
            trim.transform.SetParent(parent);
            trim.transform.position = basePos + new Vector3(0f, size.y * 0.78f, 0f);
            trim.transform.localScale = new Vector3(size.x + 0.12f, 0.25f, size.z + 0.12f);
            trim.GetComponent<Renderer>().sharedMaterial = matAccent;
            Object.DestroyImmediate(trim.GetComponent<Collider>());
        }

        private static Texture2D GetOrCreateAsphaltTexture()
        {
            string path = Path.Combine(TexDir, "T_Asphalt.png");
            if (!File.Exists(path))
            {
                int sz = 256;
                var tex = new Texture2D(sz, sz, TextureFormat.RGB24, true);
                var rng = new System.Random(2040);
                Color32[] pixels = new Color32[sz * sz];
                for (int i = 0; i < pixels.Length; i++)
                {
                    byte v = (byte)rng.Next(46, 68);
                    pixels[i] = new Color32(v, (byte)(v + 2), (byte)(v + 5), 255);
                }
                tex.SetPixels32(pixels);
                tex.Apply();
                File.WriteAllBytes(path, tex.EncodeToPNG());
                Object.DestroyImmediate(tex);
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        private static Material GetOrCreateURPMaterial(string name, Color color, float smoothness, Texture2D tex = null, float tiling = 1f, float metallic = 0f)
        {
            string path = Path.Combine(MatsDir, $"{name}.mat");
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat == null)
            {
                Shader urpLit = Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard");
                mat = new Material(urpLit);
                mat.name = name;
                AssetDatabase.CreateAsset(mat, path);
            }
            mat.SetColor("_BaseColor", color);
            mat.SetFloat("_Smoothness", smoothness);
            mat.SetFloat("_Metallic", metallic);
            if (tex != null)
            {
                mat.SetTexture("_BaseMap", tex);
                mat.SetTextureScale("_BaseMap", new Vector2(tiling, tiling));
            }
            EditorUtility.SetDirty(mat);
            return mat;
        }
    }
}
