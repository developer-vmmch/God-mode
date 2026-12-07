// KaraikaduVisualSliceBuilder.cs — POWER UNKNOWN V0.5.0 (Phase 05B.1)
// CSVS IT Tech — 150x150m Original Karaikadu 2040 Visual Vertical Slice
// Uses modular Blender FBXs, LODGroups, textured asphalt/sidewalks, Indian left-hand traffic markings,
// balanced daylight, reflection probe, 3 MPFB heroes, ImprovedCameraController, and Phase05GameplayHUD.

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
    public static class KaraikaduVisualSliceBuilder
    {
        private const string ScenePath   = "Assets/Scenes/Karaikadu_VisualSlice.unity";
        private const string EnvModels   = "Assets/Art/Models/Environment";
        private const string EnvPrefabs  = "Assets/Prefabs/Environment";
        private const string EnvMats     = "Assets/Art/Materials/Environment";
        private const string EnvTex      = "Assets/Art/Textures/Environment";

        [MenuItem("Power Unknown/Phase 05/Create Karaikadu Visual Slice Scene")]
        public static void CreateKaraikaduVisualSliceScene()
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
                if (pf == null)
                {
                    Debug.LogError($"[KaraikaduVisualSliceBuilder ABORTED] Missing character prefab: {p}");
                    return;
                }
                heroes.Add(pf);
            }

            Directory.CreateDirectory("Assets/Scenes");
            Directory.CreateDirectory(EnvPrefabs);
            Directory.CreateDirectory(EnvMats);
            Directory.CreateDirectory(EnvTex);

            // 1. Procedural 512px Base Color + Normal Maps
            Texture2D asphaltTex   = GetOrCreateNoiseTexture("T_Asphalt_512.png", 44, 66, 2040);
            Texture2D asphaltNorm  = GetOrCreateNormalTexture("T_Asphalt_Normal_512.png", 2040, 2.2f);
            Texture2D concreteTex  = GetOrCreateNoiseTexture("T_Concrete_512.png", 148, 172, 2041);
            Texture2D concreteNorm = GetOrCreateNormalTexture("T_Concrete_Normal_512.png", 2041, 1.8f);

            Material matAsphalt  = GetOrCreateMat("M_Slice_Asphalt",  new Color(0.24f, 0.25f, 0.28f), 0.18f, 0f, asphaltTex, 28f, asphaltNorm);
            Material matSidewalk = GetOrCreateMat("M_Slice_Sidewalk", new Color(0.70f, 0.69f, 0.66f), 0.22f, 0f, concreteTex, 20f, concreteNorm);
            Material matLineW    = GetOrCreateMat("M_Slice_LineWhite",new Color(0.94f, 0.94f, 0.92f), 0.25f);
            Material matLineY    = GetOrCreateMat("M_Slice_LineYellow",new Color(0.94f, 0.76f, 0.16f), 0.25f);
            Material matGrass    = GetOrCreateMat("M_Slice_Grass",    new Color(0.20f, 0.44f, 0.22f), 0.15f);

            // 2. Build Modular Environment Prefabs with Colliders & LODGroups
            GameObject pfShop       = CreateEnvPrefab("PF_Karaikadu_ShopBuilding",        "Env_Karaikadu_ShopBuilding.fbx", 85f);
            GameObject pfRes        = CreateEnvPrefab("PF_Karaikadu_ResidentialBuilding", "Env_Karaikadu_ResidentialBuilding.fbx", 95f);
            GameObject pfCheckpoint = CreateEnvPrefab("PF_Karaikadu_PoliceCheckpoint",    "Env_Karaikadu_PoliceCheckpoint.fbx", 90f);
            GameObject pfLight      = CreateEnvPrefab("PF_Karaikadu_Streetlight",         "Env_Karaikadu_Streetlight.fbx", 65f);
            GameObject pfPalmA      = CreateEnvPrefab("PF_Karaikadu_PalmTree_A",          "Env_Karaikadu_PalmTree_A.fbx", 75f);
            GameObject pfPalmB      = CreateEnvPrefab("PF_Karaikadu_PalmTree_B",          "Env_Karaikadu_PalmTree_B.fbx", 75f);
            GameObject pfPalmC      = CreateEnvPrefab("PF_Karaikadu_PalmTree_C",          "Env_Karaikadu_PalmTree_C.fbx", 75f);
            GameObject[] palmVariants = { pfPalmA, pfPalmB, pfPalmC };

            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            // 3. Balanced Daylight + Bounce Fill + Baked Reflection Probe
            Light sun = Object.FindFirstObjectByType<Light>();
            if (sun != null)
            {
                sun.color = new Color(1.0f, 0.96f, 0.89f);
                sun.intensity = 1.65f;
                sun.shadows = LightShadows.Soft;
                sun.shadowStrength = 0.60f;
                sun.shadowBias = 0.05f;
                sun.shadowNormalBias = 0.4f;
                sun.transform.rotation = Quaternion.Euler(46f, -32f, 0f);
            }

            GameObject fillObj = new GameObject("Daylight_BounceFill");
            Light fill = fillObj.AddComponent<Light>();
            fill.type = LightType.Directional;
            fill.color = new Color(0.78f, 0.88f, 1.0f);
            fill.intensity = 0.50f;
            fill.shadows = LightShadows.None;
            fillObj.transform.rotation = Quaternion.Euler(24f, 145f, 0f);

            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.60f, 0.72f, 0.90f);
            RenderSettings.ambientEquatorColor = new Color(0.55f, 0.58f, 0.64f);
            RenderSettings.ambientGroundColor = new Color(0.38f, 0.35f, 0.31f);

            GameObject probeObj = new GameObject("Karaikadu_ReflectionProbe");
            probeObj.transform.position = new Vector3(0f, 3f, 0f);
            var probe = probeObj.AddComponent<ReflectionProbe>();
            probe.mode = ReflectionProbeMode.Baked;
            probe.size = new Vector3(150f, 30f, 150f);
            probe.resolution = 128;

            // 4. 150x150m Ground Base + Main Asphalt Avenue + Sidewalks + Left-Hand Traffic Markings
            GameObject worldRoot = new GameObject("Karaikadu_World");

            var baseGround = GameObject.CreatePrimitive(PrimitiveType.Cube);
            baseGround.name = "Karaikadu_BaseGround";
            baseGround.transform.SetParent(worldRoot.transform);
            baseGround.transform.position = new Vector3(0f, -0.5f, 0f);
            baseGround.transform.localScale = new Vector3(150f, 1f, 150f);
            baseGround.GetComponent<Renderer>().sharedMaterial = matAsphalt;

            // East & West Sidewalks (raised 0.16m)
            for (int side = -1; side <= 1; side += 2)
            {
                var sw = GameObject.CreatePrimitive(PrimitiveType.Cube);
                sw.name = side < 0 ? "Sidewalk_West" : "Sidewalk_East";
                sw.transform.SetParent(worldRoot.transform);
                sw.transform.position = new Vector3(side * 12f, 0.08f, 0f);
                sw.transform.localScale = new Vector3(8f, 0.16f, 140f);
                sw.GetComponent<Renderer>().sharedMaterial = matSidewalk;

                var lawn = GameObject.CreatePrimitive(PrimitiveType.Cube);
                lawn.name = side < 0 ? "ParkStrip_West" : "ParkStrip_East";
                lawn.transform.SetParent(worldRoot.transform);
                lawn.transform.position = new Vector3(side * 34f, 0.05f, 0f);
                lawn.transform.localScale = new Vector3(32f, 0.10f, 140f);
                lawn.GetComponent<Renderer>().sharedMaterial = matGrass;
            }

            // Road Markings (Double Yellow Center + Dashed White Lanes + Crosswalk)
            var marks = new GameObject("RoadMarkings");
            marks.transform.SetParent(worldRoot.transform);
            for (int s = -1; s <= 1; s += 2)
            {
                CreateDecalBox(marks.transform, $"CenterYellow_{s}", new Vector3(s * 0.16f, 0.004f, 0f), new Vector3(0.12f, 0.008f, 130f), matLineY);
                for (int z = -60; z <= 60; z += 7)
                    CreateDecalBox(marks.transform, $"LaneDash_{s}_{z}", new Vector3(s * 4.2f, 0.004f, z), new Vector3(0.14f, 0.008f, 3.0f), matLineW);
            }
            for (float x = -6.5f; x <= 6.5f; x += 1.3f)
                CreateDecalBox(marks.transform, $"Crosswalk_{x:F1}", new Vector3(x, 0.005f, 14f), new Vector3(0.65f, 0.008f, 3.2f), matLineW);

            // 5. Place Modular Buildings, Police Checkpoint, Streetlights & 3 Palm Variations
            PlaceModule(pfCheckpoint, worldRoot.transform, new Vector3(-13.5f, 0.16f, 22f), Quaternion.Euler(0f, 90f, 0f));

            // Plaza Water Feature using HLSL URP_Karaikadu_Water shader (Water Girl graphical foundation)
            CreatePlazaWaterPool(worldRoot.transform, new Vector3(13.2f, 0.17f, 10f), matSidewalk);

            int palmIdx = 0;
            for (int z = -36; z <= 24; z += 15)
            {
                PlaceModule(z % 30 == 0 ? pfRes : pfShop, worldRoot.transform, new Vector3(-20f, 0.16f, z), Quaternion.Euler(0f, 90f, 0f));
                PlaceModule(z % 30 == 0 ? pfShop : pfRes, worldRoot.transform, new Vector3( 20f, 0.16f, z), Quaternion.Euler(0f, -90f, 0f));

                PlaceModule(pfLight, worldRoot.transform, new Vector3(-8.6f, 0.16f, z), Quaternion.Euler(0f, 90f, 0f));
                PlaceModule(pfLight, worldRoot.transform, new Vector3( 8.6f, 0.16f, z), Quaternion.Euler(0f, -90f, 0f));
                PlaceModule(palmVariants[palmIdx % 3], worldRoot.transform, new Vector3(-11.2f, 0.16f, z + 6f), Quaternion.Euler(0f, palmIdx * 47f, 0f));
                PlaceModule(palmVariants[(palmIdx + 1) % 3], worldRoot.transform, new Vector3(11.2f, 0.16f, z + 6f), Quaternion.Euler(0f, palmIdx * 73f, 0f));
                palmIdx++;
            }

            // 6. Main Camera & Managers
            Camera mainCam = Camera.main;
            ImprovedCameraController camCtrl = null;
            if (mainCam != null)
            {
                mainCam.farClipPlane = 400f;
                camCtrl = mainCam.gameObject.AddComponent<ImprovedCameraController>();
            }

            GameObject managers = new GameObject("GameManagers");
            var switchMgr = managers.AddComponent<CharacterSwitchManager>();
            switchMgr.InitializeRegistry();
            managers.AddComponent<CharacterSelectionWheel>();
            managers.AddComponent<Phase05GameplayHUD>();

            // 7. Spawn all 3 MPFB Heroes cleanly on the main avenue (y = 0)
            Vector3[] spawns = {
                new Vector3(0f, 0f, 0f),
                new Vector3(2.8f, 0f, 0f),
                new Vector3(-2.8f, 0f, 0f)
            };
            for (int i = 0; i < 3; i++)
            {
                GameObject inst = (GameObject)PrefabUtility.InstantiatePrefab(heroes[i]);
                inst.transform.position = spawns[i];
                switchMgr.RegisterCharacterTransform((PlayableCharacterID)i, inst.transform);
                if (i == 0 && camCtrl != null)
                    camCtrl.SetTarget(inst.transform);
            }

            AssetDatabase.SaveAssets();
            EditorSceneManager.SaveScene(scene, ScenePath);
            SetPrimaryBuildScenes();
            Debug.Log($"[Phase 05B.1] Created Karaikadu Visual Slice Scene -> {ScenePath}");
        }

        private static void SetPrimaryBuildScenes()
        {
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene("Assets/Scenes/Karaikadu_VisualSlice.unity", true),
                new EditorBuildSettingsScene("Assets/Scenes/Phase04_PlayableTest.unity", true),
            };
        }

        private static GameObject CreateEnvPrefab(string prefabName, string fbxName, float cullDistance)
        {
            string fbxPath = Path.Combine(EnvModels, fbxName);
            GameObject model = AssetDatabase.LoadAssetAtPath<GameObject>(fbxPath);
            if (model == null)
            {
                Debug.LogWarning($"[KaraikaduVisualSliceBuilder] Missing FBX {fbxPath}");
                return null;
            }

            GameObject root = new GameObject(prefabName);
            GameObject inst = (GameObject)PrefabUtility.InstantiatePrefab(model, root.transform);
            inst.transform.localPosition = Vector3.zero;
            inst.transform.localRotation = Quaternion.identity;

            var renderers = inst.GetComponentsInChildren<MeshRenderer>(true);
            foreach (var r in renderers)
            {
                if (r.GetComponent<Collider>() == null)
                    r.gameObject.AddComponent<BoxCollider>();
            }

            var lod = root.AddComponent<LODGroup>();
            lod.SetLODs(new[] { new LOD(Mathf.Clamp01(10f / cullDistance), renderers) });
            lod.RecalculateBounds();

            string outPath = Path.Combine(EnvPrefabs, $"{prefabName}.prefab");
            GameObject saved = PrefabUtility.SaveAsPrefabAsset(root, outPath);
            Object.DestroyImmediate(root);
            return saved;
        }

        private static void PlaceModule(GameObject prefab, Transform parent, Vector3 pos, Quaternion rot)
        {
            if (prefab == null) return;
            GameObject inst = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            inst.transform.position = pos;
            inst.transform.rotation = rot;
        }

        private static void CreateDecalBox(Transform parent, string name, Vector3 pos, Vector3 scale, Material mat)
        {
            var obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
            obj.name = name;
            obj.transform.SetParent(parent);
            obj.transform.position = pos;
            obj.transform.localScale = scale;
            obj.GetComponent<Renderer>().sharedMaterial = mat;
            Object.DestroyImmediate(obj.GetComponent<Collider>());
        }

        private static void CreatePlazaWaterPool(Transform parent, Vector3 pos, Material rimMat)
        {
            var rim = GameObject.CreatePrimitive(PrimitiveType.Cube);
            rim.name = "Karaikadu_WaterFountainRim";
            rim.transform.SetParent(parent);
            rim.transform.position = pos + new Vector3(0f, 0.15f, 0f);
            rim.transform.localScale = new Vector3(4.4f, 0.30f, 4.4f);
            rim.GetComponent<Renderer>().sharedMaterial = rimMat;

            var water = GameObject.CreatePrimitive(PrimitiveType.Plane);
            water.name = "Karaikadu_WaterSurface";
            water.transform.SetParent(parent);
            water.transform.position = pos + new Vector3(0f, 0.31f, 0f);
            water.transform.localScale = new Vector3(0.40f, 1f, 0.40f);
            Object.DestroyImmediate(water.GetComponent<Collider>());

            string waterMatPath = Path.Combine(EnvMats, "M_Slice_Water.mat");
            Material wMat = AssetDatabase.LoadAssetAtPath<Material>(waterMatPath);
            if (wMat == null)
            {
                Shader sh = Shader.Find("PowerUnknown/URP_Karaikadu_Water") ?? Shader.Find("Universal Render Pipeline/Lit");
                wMat = new Material(sh);
                wMat.name = "M_Slice_Water";
                AssetDatabase.CreateAsset(wMat, waterMatPath);
            }
            water.GetComponent<Renderer>().sharedMaterial = wMat;
        }

        private static Texture2D GetOrCreateNormalTexture(string fileName, int seed, float strength)
        {
            string path = Path.Combine(EnvTex, fileName);
            if (!File.Exists(path))
            {
                int sz = 512;
                var tex = new Texture2D(sz, sz, TextureFormat.RGB24, true, true);
                var rng = new System.Random(seed);
                float[] h = new float[sz * sz];
                for (int i = 0; i < h.Length; i++) h[i] = (float)rng.NextDouble();
                Color[] cols = new Color[sz * sz];
                for (int y = 0; y < sz; y++)
                {
                    for (int x = 0; x < sz; x++)
                    {
                        float hL = h[y * sz + ((x - 1 + sz) % sz)];
                        float hR = h[y * sz + ((x + 1) % sz)];
                        float hD = h[((y - 1 + sz) % sz) * sz + x];
                        float hU = h[((y + 1) % sz) * sz + x];
                        Vector3 n = new Vector3((hL - hR) * strength, (hD - hU) * strength, 1f).normalized;
                        cols[y * sz + x] = new Color(n.x * 0.5f + 0.5f, n.y * 0.5f + 0.5f, n.z * 0.5f + 0.5f, 1f);
                    }
                }
                tex.SetPixels(cols);
                tex.Apply();
                File.WriteAllBytes(path, tex.EncodeToPNG());
                Object.DestroyImmediate(tex);
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
                var imp = AssetImporter.GetAtPath(path) as TextureImporter;
                if (imp != null)
                {
                    imp.textureType = TextureImporterType.NormalMap;
                    imp.SaveAndReimport();
                }
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        private static Texture2D GetOrCreateNoiseTexture(string fileName, int minV, int maxV, int seed)
        {
            string path = Path.Combine(EnvTex, fileName);
            if (!File.Exists(path))
            {
                int sz = 512;
                var tex = new Texture2D(sz, sz, TextureFormat.RGB24, true);
                var rng = new System.Random(seed);
                Color32[] px = new Color32[sz * sz];
                for (int i = 0; i < px.Length; i++)
                {
                    byte v = (byte)rng.Next(minV, maxV);
                    px[i] = new Color32(v, (byte)(v + 1), (byte)(v + 2), 255);
                }
                tex.SetPixels32(px);
                tex.Apply();
                File.WriteAllBytes(path, tex.EncodeToPNG());
                Object.DestroyImmediate(tex);
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        private static Material GetOrCreateMat(string name, Color color, float smoothness, float metallic = 0f, Texture2D tex = null, float tiling = 1f, Texture2D normalMap = null)
        {
            string path = Path.Combine(EnvMats, $"{name}.mat");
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
            mat.enableInstancing = true;
            if (tex != null)
            {
                mat.SetTexture("_BaseMap", tex);
                mat.SetTextureScale("_BaseMap", new Vector2(tiling, tiling));
            }
            if (normalMap != null)
            {
                mat.SetTexture("_BumpMap", normalMap);
                mat.SetTextureScale("_BumpMap", new Vector2(tiling, tiling));
                mat.EnableKeyword("_NORMALMAP");
            }
            EditorUtility.SetDirty(mat);
            return mat;
        }
    }
}
