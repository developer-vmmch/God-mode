// KaraikaduVisualSliceBuilder.cs — POWER UNKNOWN V0.5.0 (Phase 05B.3)
// CSVS IT Tech — Realistic Karaikadu 2040 Commercial Street Visual Slice
// Uses Poly Haven CC0 1K PBR textures, 4 varied South Indian architectural buildings,
// feather-leaflet coconut palms, bushes, auto-rickshaws, cars, motorcycles, bus stop,
// utility poles, black/white curbstones, URP FXAA + ACES Tonemapping, and spaced MPFB heroes.

using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System.Collections.Generic;
using CSVS.GodMode.AI;
using CSVS.GodMode.Audio;
using CSVS.GodMode.Characters;
using CSVS.GodMode.Core;
using CSVS.GodMode.Destruction;
using CSVS.GodMode.Environment;
using CSVS.GodMode.Physics3D;
using CSVS.GodMode.Player;
using CSVS.GodMode.UI;
using CSVS.GodMode.World;
using CSVS.GodMode.Navigation;

namespace CSVS.GodMode.Editor
{
    public static class KaraikaduVisualSliceBuilder
    {
        private const string ScenePath   = "Assets/Scenes/Karaikadu_VisualSlice.unity";
        private const string EnvModels   = "Assets/Art/Models/Environment";
        private const string EnvPrefabs  = "Assets/Prefabs/Environment";
        private const string EnvMats     = "Assets/Art/Materials/Environment";
        private const string CC0TexDir   = "Assets/Art/Textures/Environment/CC0";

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

            // 1. Load Poly Haven CC0 1K PBR Diffuse + Normal Maps (ensure NormalMap import type)
            Texture2D asphaltDiff  = LoadTex("asphalt_02_diff_1k.jpg", false);
            Texture2D asphaltNorm  = LoadTex("asphalt_02_nor_1k.jpg", true);
            Texture2D concreteDiff = LoadTex("concrete_floor_worn_001_diff_1k.jpg", false);
            Texture2D concreteNorm = LoadTex("concrete_floor_worn_001_nor_1k.jpg", true);
            Texture2D soilDiff     = LoadTex("brown_mud_dry_diff_1k.jpg", false);
            Texture2D soilNorm     = LoadTex("brown_mud_dry_nor_1k.jpg", true);
            Texture2D plasterDiff  = LoadTex("plaster_grey_04_diff_1k.jpg", false);
            Texture2D plasterNorm  = LoadTex("plaster_grey_04_nor_1k.jpg", true);
            Texture2D barkDiff     = LoadTex("bark_brown_02_diff_1k.jpg", false);
            Texture2D barkNorm     = LoadTex("bark_brown_02_nor_1k.jpg", true);

            Material matAsphalt  = GetOrCreateMat("M_Slice_Asphalt",  new Color(0.66f, 0.66f, 0.68f), 0.14f, 0f, asphaltDiff,  26f, asphaltNorm);
            Material matSidewalk = GetOrCreateMat("M_Slice_Sidewalk", new Color(0.84f, 0.82f, 0.78f), 0.18f, 0f, concreteDiff, 22f, concreteNorm);
            Material matSoil     = GetOrCreateMat("M_Slice_Grass",    new Color(0.76f, 0.72f, 0.64f), 0.10f, 0f, soilDiff,     24f, soilNorm);
            Material matLineW    = GetOrCreateMat("M_Slice_LineWhite",new Color(0.90f, 0.90f, 0.88f), 0.22f);
            Material matLineY    = GetOrCreateMat("M_Slice_LineYellow",new Color(0.90f, 0.72f, 0.16f), 0.22f);
            Material matCurbDark = GetOrCreateMat("M_Slice_CurbDark", new Color(0.18f, 0.19f, 0.21f), 0.18f);
            Material matPlaster  = GetOrCreateMat("M_Slice_Plaster",  new Color(0.92f, 0.88f, 0.80f), 0.16f, 0f, plasterDiff,  3f,  plasterNorm);
            Material matBark     = GetOrCreateMat("M_Slice_Bark",     new Color(0.78f, 0.68f, 0.58f), 0.12f, 0f, barkDiff,     2f,  barkNorm);

            // 2. Build Modular Prefabs with Colliders, LODGroups & CC0 Material Enhancement
            GameObject pfShop       = CreateEnvPrefab("PF_Karaikadu_ShopBuilding",        "Env_Karaikadu_ShopBuilding.fbx", 95f, matPlaster);
            GameObject pfCorner     = CreateEnvPrefab("PF_Karaikadu_CornerPlaza",         "Env_Karaikadu_CornerPlaza.fbx", 105f, matPlaster);
            GameObject pfHeritage   = CreateEnvPrefab("PF_Karaikadu_HeritageShopRow",     "Env_Karaikadu_HeritageShopRow.fbx", 95f, matPlaster);
            GameObject pfRes        = CreateEnvPrefab("PF_Karaikadu_ResidentialBuilding", "Env_Karaikadu_ResidentialBuilding.fbx", 105f, matPlaster);
            GameObject pfCheckpoint = CreateEnvPrefab("PF_Karaikadu_PoliceCheckpoint",    "Env_Karaikadu_PoliceCheckpoint.fbx", 95f);
            GameObject pfLight      = CreateEnvPrefab("PF_Karaikadu_Streetlight",         "Env_Karaikadu_Streetlight.fbx", 70f);
            GameObject pfPalmA      = CreateEnvPrefab("PF_Karaikadu_PalmTree_A",          "Env_Karaikadu_PalmTree_A.fbx", 85f, null, matBark);
            GameObject pfPalmB      = CreateEnvPrefab("PF_Karaikadu_PalmTree_B",          "Env_Karaikadu_PalmTree_B.fbx", 85f, null, matBark);
            GameObject pfPalmC      = CreateEnvPrefab("PF_Karaikadu_PalmTree_C",          "Env_Karaikadu_PalmTree_C.fbx", 85f, null, matBark);
            GameObject pfBush       = CreateEnvPrefab("PF_Karaikadu_Bush",                "Env_Karaikadu_Bush.fbx", 55f);
            GameObject pfAuto       = CreateEnvPrefab("PF_Karaikadu_AutoRickshaw",        "Prop_Karaikadu_AutoRickshaw.fbx", 70f);
            GameObject pfCar        = CreateEnvPrefab("PF_Karaikadu_Hatchback",           "Prop_Karaikadu_Hatchback.fbx", 75f);
            GameObject pfMoto       = CreateEnvPrefab("PF_Karaikadu_Motorcycle",          "Prop_Karaikadu_Motorcycle.fbx", 60f);
            GameObject pfBusStop    = CreateEnvPrefab("PF_Karaikadu_BusStop",             "Prop_Karaikadu_BusStop.fbx", 75f);
            GameObject pfPole       = CreateEnvPrefab("PF_Karaikadu_UtilityPole",         "Prop_Karaikadu_UtilityPole.fbx", 80f);
            GameObject pfBench      = CreateEnvPrefab("PF_Karaikadu_Bench",               "Prop_Karaikadu_Bench.fbx", 55f);

            GameObject[] westBuildings = { pfShop, pfCorner, pfHeritage, pfRes };
            GameObject[] eastBuildings = { pfRes, pfHeritage, pfShop, pfCorner };
            GameObject[] palmVariants  = { pfPalmA, pfPalmB, pfPalmC };

            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);

            // 3. Natural South Indian Daylight + Bounce Fill + Reflection Probe + ACES Tonemapping
            Light sun = Object.FindFirstObjectByType<Light>();
            if (sun != null)
            {
                sun.color = new Color(1.0f, 0.95f, 0.86f);
                sun.intensity = 1.75f;
                sun.shadows = LightShadows.Soft;
                sun.shadowStrength = 0.65f;
                sun.shadowBias = 0.04f;
                sun.shadowNormalBias = 0.35f;
                sun.transform.rotation = Quaternion.Euler(44f, -34f, 0f);
            }

            GameObject fillObj = new GameObject("Daylight_BounceFill");
            Light fill = fillObj.AddComponent<Light>();
            fill.type = LightType.Directional;
            fill.color = new Color(0.76f, 0.86f, 1.0f);
            fill.intensity = 0.48f;
            fill.shadows = LightShadows.None;
            fillObj.transform.rotation = Quaternion.Euler(24f, 145f, 0f);

            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.58f, 0.68f, 0.84f);
            RenderSettings.ambientEquatorColor = new Color(0.54f, 0.54f, 0.56f);
            RenderSettings.ambientGroundColor = new Color(0.36f, 0.32f, 0.28f);

            GameObject probeObj = new GameObject("Karaikadu_ReflectionProbe");
            probeObj.transform.position = new Vector3(0f, 3f, 0f);
            var probe = probeObj.AddComponent<ReflectionProbe>();
            probe.mode = ReflectionProbeMode.Baked;
            probe.size = new Vector3(150f, 30f, 150f);
            probe.resolution = 128;

            // Global URP Post-Processing Volume (ACES Tonemapping + Subtle Color Grading)
            GameObject volObj = new GameObject("Karaikadu_PostVolume");
            var vol = volObj.AddComponent<Volume>();
            vol.isGlobal = true;
            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            var tone = profile.Add<Tonemapping>(true);
            tone.mode.Override(TonemappingMode.ACES);
            var colAdj = profile.Add<ColorAdjustments>(true);
            colAdj.postExposure.Override(0.10f);
            colAdj.contrast.Override(8f);
            colAdj.saturation.Override(5f);
            AssetDatabase.CreateAsset(profile, Path.Combine(EnvMats, "Karaikadu_VolumeProfile.asset"));
            vol.sharedProfile = profile;

            // 4. 150x150m Road, Sidewalks, Painted Curbstones & Earthy Soil Shoulder
            GameObject worldRoot = new GameObject("Karaikadu_World");

            var baseGround = GameObject.CreatePrimitive(PrimitiveType.Cube);
            baseGround.name = "Karaikadu_BaseGround";
            baseGround.transform.SetParent(worldRoot.transform);
            baseGround.transform.position = new Vector3(0f, -0.5f, 0f);
            baseGround.transform.localScale = new Vector3(150f, 1f, 150f);
            baseGround.GetComponent<Renderer>().sharedMaterial = matAsphalt;
            baseGround.GetComponent<Collider>().sharedMaterial = PhysicalMaterialLibrary.GetOrCreateMaterial(Phase09SurfaceType.Asphalt);

            for (int side = -1; side <= 1; side += 2)
            {
                var sw = GameObject.CreatePrimitive(PrimitiveType.Cube);
                sw.name = side < 0 ? "Sidewalk_West" : "Sidewalk_East";
                sw.transform.SetParent(worldRoot.transform);
                sw.transform.position = new Vector3(side * 12f, 0.08f, 0f);
                sw.transform.localScale = new Vector3(8f, 0.16f, 140f);
                sw.GetComponent<Renderer>().sharedMaterial = matSidewalk;

                var shoulder = GameObject.CreatePrimitive(PrimitiveType.Cube);
                shoulder.name = side < 0 ? "SoilShoulder_West" : "SoilShoulder_East";
                shoulder.transform.SetParent(worldRoot.transform);
                shoulder.transform.position = new Vector3(side * 34f, 0.04f, 0f);
                shoulder.transform.localScale = new Vector3(32f, 0.08f, 140f);
                shoulder.GetComponent<Renderer>().sharedMaterial = matSoil;

                // Alternating Black & White Painted Curbstones
                for (int cz = -56; cz <= 56; cz += 2)
                {
                    var curb = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    curb.name = $"CurbStone_{side}_{cz}";
                    curb.transform.SetParent(worldRoot.transform);
                    curb.transform.position = new Vector3(side * 8.05f, 0.09f, cz);
                    curb.transform.localScale = new Vector3(0.24f, 0.18f, 1.95f);
                    curb.GetComponent<Renderer>().sharedMaterial = ((cz / 2) % 2 == 0) ? matLineW : matCurbDark;
                }
            }

            // Road Markings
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

            // 5. Place Varied Buildings, Checkpoint, Bus Stop, Vehicles, Palms & Bushes
            PlaceModule(pfCheckpoint, worldRoot.transform, new Vector3(-13.5f, 0.16f, 22f), Quaternion.Euler(0f, 90f, 0f));
            PlaceModule(pfBusStop,    worldRoot.transform, new Vector3( 10.2f, 0.16f, 22f), Quaternion.Euler(0f, -90f, 0f));
            CreatePlazaWaterPool(worldRoot.transform, new Vector3(12.6f, 0.17f, 10f), matSidewalk);

            int idx = 0;
            for (int z = -36; z <= 32; z += 16)
            {
                PlaceModule(westBuildings[idx % westBuildings.Length], worldRoot.transform, new Vector3(-20.5f, 0.16f, z), Quaternion.Euler(0f, 90f, 0f));
                PlaceModule(eastBuildings[idx % eastBuildings.Length], worldRoot.transform, new Vector3( 20.5f, 0.16f, z), Quaternion.Euler(0f, -90f, 0f));

                PlaceModule(pfLight, worldRoot.transform, new Vector3(-8.5f, 0.16f, z), Quaternion.Euler(0f, 90f, 0f));
                PlaceModule(pfLight, worldRoot.transform, new Vector3( 8.5f, 0.16f, z), Quaternion.Euler(0f, -90f, 0f));
                PlaceModule(pfPole,  worldRoot.transform, new Vector3(-15.2f, 0.16f, z + 8f), Quaternion.identity);

                PlaceModule(palmVariants[idx % 3],       worldRoot.transform, new Vector3(-10.8f, 0.16f, z + 6f), Quaternion.Euler(0f, idx * 53f, 0f));
                PlaceModule(palmVariants[(idx + 1) % 3], worldRoot.transform, new Vector3( 10.8f, 0.16f, z + 6f), Quaternion.Euler(0f, idx * 71f, 0f));
                PlaceModule(pfBush, worldRoot.transform, new Vector3(-10.4f, 0.16f, z + 3.5f), Quaternion.Euler(0f, idx * 40f, 0f));
                PlaceModule(pfBush, worldRoot.transform, new Vector3( 10.4f, 0.16f, z + 3.5f), Quaternion.Euler(0f, idx * 65f, 0f));
                idx++;
            }

            // Living Street Vehicles & Benches
            PlaceModule(pfAuto,  worldRoot.transform, new Vector3(-6.2f, 0.0f,  5.5f), Quaternion.Euler(0f, 4f, 0f));
            PlaceModule(pfAuto,  worldRoot.transform, new Vector3( 6.3f, 0.0f, -12f),  Quaternion.Euler(0f, 176f, 0f));
            PlaceModule(pfCar,   worldRoot.transform, new Vector3( 6.1f, 0.0f,  6.5f), Quaternion.Euler(0f, 180f, 0f));
            PlaceModule(pfCar,   worldRoot.transform, new Vector3(-6.1f, 0.0f, -18f),  Quaternion.Euler(0f, 0f, 0f));
            PlaceModule(pfMoto,  worldRoot.transform, new Vector3(-9.4f, 0.16f, -3.5f),Quaternion.Euler(0f, 25f, 0f));
            PlaceModule(pfMoto,  worldRoot.transform, new Vector3( 9.4f, 0.16f,  2.5f),Quaternion.Euler(0f, -20f, 0f));
            PlaceModule(pfBench, worldRoot.transform, new Vector3(-11.5f, 0.16f, -8f), Quaternion.Euler(0f, 90f, 0f));
            PlaceModule(pfBench, worldRoot.transform, new Vector3( 11.5f, 0.16f, -8f), Quaternion.Euler(0f, -90f, 0f));

            // 6. Main Camera with URP FXAA & Post-Processing
            Camera mainCam = Camera.main;
            ImprovedCameraController camCtrl = null;
            if (mainCam != null)
            {
                mainCam.farClipPlane = 1800f;
                var urpCam = mainCam.GetComponent<UniversalAdditionalCameraData>();
                if (urpCam != null)
                {
                    urpCam.renderPostProcessing = true;
                    urpCam.antialiasing = AntialiasingMode.FastApproximateAntialiasing;
                }
                camCtrl = mainCam.gameObject.AddComponent<ImprovedCameraController>();
            }

            // 7. Managers & Spaced Playable Heroes
            GameObject managers = new GameObject("GameManagers");
            var switchMgr = managers.AddComponent<CharacterSwitchManager>();
            switchMgr.InitializeRegistry();
            managers.AddComponent<CharacterSelectionWheel>();
            managers.AddComponent<Phase05GameplayHUD>();
            managers.AddComponent<KaraikaduTutorialManager>();
            managers.AddComponent<KevinAISystem>();
            managers.AddComponent<ProceduralGameAudio>();
            managers.AddComponent<EnvironmentalAmbienceAudio>();
            managers.AddComponent<TrafficSignalController>();
            var chunkStreamer = managers.AddComponent<WorldChunkStreamer>();
            chunkStreamer.ConfigureRadii(320f, 420f);
            managers.AddComponent<KaraikaduMapData>();
            managers.AddComponent<WorldNavigationService>();
            managers.AddComponent<KaraikaduWorldMapUI>();
            managers.AddComponent<KaraikaduDayNightWeather>();

            IntegratePhase062GameplayAndSkyline(worldRoot);
            IntegratePhase07OpenWorldCity(worldRoot);
            IntegratePhase071GeographyAndRoadNetwork(worldRoot.transform, matAsphalt);
            IntegratePhase08LivingCityAndPortals(worldRoot.transform);
            chunkStreamer.RefreshChunkRegistry();

            Vector3[] spawns = {
                new Vector3( 0.0f, 0f, -1.5f),
                new Vector3( 3.8f, 0f,  1.2f),
                new Vector3(-3.8f, 0f,  0.8f)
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
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene("Assets/Scenes/MainMenu.unity", true),
                new EditorBuildSettingsScene("Assets/Scenes/Karaikadu_VisualSlice.unity", true),
                new EditorBuildSettingsScene("Assets/Scenes/CharacterFaceLab.unity", true),
                new EditorBuildSettingsScene("Assets/Scenes/HumanSimulationLab.unity", true),
                new EditorBuildSettingsScene("Assets/Scenes/PhysicsInteractionLab.unity", true),
                new EditorBuildSettingsScene("Assets/Scenes/CombatControlsLab.unity", true),
                new EditorBuildSettingsScene("Assets/Scenes/Phase04_PlayableTest.unity", true),
            };
            Debug.Log($"[Phase 05B.3] Created Realistic Karaikadu Commercial Street -> {ScenePath}");
        }

        private static Texture2D LoadTex(string fileName, bool isNormal)
        {
            string path = Path.Combine(CC0TexDir, fileName);
            if (!File.Exists(path)) return null;
            AssetDatabase.ImportAsset(path);
            var imp = AssetImporter.GetAtPath(path) as TextureImporter;
            if (imp != null)
            {
                bool dirty = false;
                if (isNormal && imp.textureType != TextureImporterType.NormalMap)
                {
                    imp.textureType = TextureImporterType.NormalMap;
                    dirty = true;
                }
                if (imp.anisoLevel < 4)
                {
                    imp.anisoLevel = 4;
                    dirty = true;
                }
                if (dirty) imp.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        private static GameObject CreateEnvPrefab(string prefabName, string fbxName, float cullDistance, Material wallMatOverride = null, Material barkMatOverride = null)
        {
            string fbxPath = Path.Combine(EnvModels, fbxName);
            GameObject model = AssetDatabase.LoadAssetAtPath<GameObject>(fbxPath);
            if (model == null) return null;

            GameObject root = new GameObject(prefabName);
            GameObject inst = (GameObject)PrefabUtility.InstantiatePrefab(model, root.transform);
            inst.transform.localPosition = Vector3.zero;
            inst.transform.localRotation = Quaternion.identity;

            var renderers = inst.GetComponentsInChildren<MeshRenderer>(true);
            foreach (var r in renderers)
            {
                if (r.GetComponent<Collider>() == null)
                    r.gameObject.AddComponent<BoxCollider>();
                if (wallMatOverride != null && (r.name.Contains("MainBody") || r.name.Contains("Plaza_Body") || r.name.Contains("Her_Body")))
                    r.sharedMaterial = wallMatOverride;
                if (barkMatOverride != null && r.name.Contains("Palm_Trunk"))
                    r.sharedMaterial = barkMatOverride;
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
            rim.transform.localScale = new Vector3(4.2f, 0.30f, 4.2f);
            rim.GetComponent<Renderer>().sharedMaterial = rimMat;

            var water = GameObject.CreatePrimitive(PrimitiveType.Plane);
            water.name = "Karaikadu_WaterSurface";
            water.transform.SetParent(parent);
            water.transform.position = pos + new Vector3(0f, 0.31f, 0f);
            water.transform.localScale = new Vector3(0.38f, 1f, 0.38f);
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

        private static void IntegratePhase062GameplayAndSkyline(GameObject worldRoot)
        {
            Transform parent = worldRoot != null ? worldRoot.transform : null;
            Material skylineMat = GetOrCreateMat("M_Slice_Skyline", new Color(0.46f, 0.52f, 0.60f), 0.15f);
            Material seaMat     = GetOrCreateMat("M_Slice_SeaHorizon", new Color(0.14f, 0.40f, 0.62f), 0.78f);
            Material benchMat   = GetOrCreateMat("M_Slice_BenchWood", new Color(0.42f, 0.25f, 0.14f), 0.25f);
            Material crateMat   = GetOrCreateMat("M_Slice_Crate", new Color(0.58f, 0.42f, 0.22f), 0.20f);
            Material oppMat     = GetOrCreateMat("M_Slice_Opponent", new Color(0.75f, 0.26f, 0.22f), 0.35f);
            Material cruiserMat = GetOrCreateMat("M_Slice_PoliceCruiser", new Color(0.12f, 0.22f, 0.45f), 0.65f, 0.25f);

            // 1. Distant Karaikadu Skyline & Arasalar Sea Horizon (eliminates empty flat horizon)
            for (int i = 0; i < 12; i++)
            {
                float x = -95f + i * 17.5f;
                float h = 14f + ((i * 7) % 18);
                var blk = GameObject.CreatePrimitive(PrimitiveType.Cube);
                blk.name = $"Karaikadu_Skyline_{i + 1}";
                blk.transform.SetParent(parent);
                blk.transform.position = new Vector3(x, h * 0.5f, 115f + (i % 3) * 12f);
                blk.transform.localScale = new Vector3(13f, h, 10f);
                blk.GetComponent<Renderer>().sharedMaterial = skylineMat;
                Object.DestroyImmediate(blk.GetComponent<Collider>());
            }
            var sea = GameObject.CreatePrimitive(PrimitiveType.Plane);
            sea.name = "Arasalar_Coastal_Horizon";
            sea.transform.SetParent(parent);
            sea.transform.position = new Vector3(0f, -0.35f, 160f);
            sea.transform.localScale = new Vector3(45f, 1f, 12f);
            sea.GetComponent<Renderer>().sharedMaterial = seaMat;
            Object.DestroyImmediate(sea.GetComponent<Collider>());

            // 2. Interactive Roadside Benches (Z to sit/stand)
            Vector3[] benchPos = { new Vector3(-6.2f, 0.25f, 3.0f), new Vector3(6.2f, 0.25f, 4.5f) };
            for (int i = 0; i < benchPos.Length; i++)
            {
                var bench = GameObject.CreatePrimitive(PrimitiveType.Cube);
                bench.name = $"Karaikadu_Bench_{i + 1}";
                bench.transform.SetParent(parent);
                bench.transform.position = benchPos[i];
                bench.transform.localScale = new Vector3(0.8f, 0.5f, 2.0f);
                bench.GetComponent<Renderer>().sharedMaterial = benchMat;
                bench.AddComponent<CSVS.GodMode.Physics3D.InteractiveSeatAnchor>();
            }

            // 3. Interactive Shop Door (E to open/close)
            var door = GameObject.CreatePrimitive(PrimitiveType.Cube);
            door.name = "Karaikadu_Checkpoint_Door";
            door.transform.SetParent(parent);
            door.transform.position = new Vector3(-7.4f, 1.1f, -2.5f);
            door.transform.localScale = new Vector3(0.15f, 2.2f, 1.1f);
            door.GetComponent<Renderer>().sharedMaterial = benchMat;
            door.AddComponent<CSVS.GodMode.Physics3D.InteractiveDoor>();

            // 4. Liftable/Throwable Crates (20kg light + 250kg heavy for Raj) & Breakable Barrier
            var lightCrate = GameObject.CreatePrimitive(PrimitiveType.Cube);
            lightCrate.name = "Karaikadu_Crate_Light";
            lightCrate.transform.SetParent(parent);
            lightCrate.transform.position = new Vector3(5.2f, 0.5f, -1.2f);
            lightCrate.GetComponent<Renderer>().sharedMaterial = crateMat;
            lightCrate.AddComponent<Rigidbody>().mass = 20f;
            lightCrate.AddComponent<CSVS.GodMode.Physics3D.InteractivePhysicsProp>();

            var heavyCrate = GameObject.CreatePrimitive(PrimitiveType.Cube);
            heavyCrate.name = "Karaikadu_Crate_Heavy_250kg";
            heavyCrate.transform.SetParent(parent);
            heavyCrate.transform.position = new Vector3(5.2f, 0.6f, 1.8f);
            heavyCrate.transform.localScale = new Vector3(1.2f, 1.2f, 1.2f);
            heavyCrate.GetComponent<Renderer>().sharedMaterial = crateMat;
            heavyCrate.AddComponent<Rigidbody>().mass = 250f;
            heavyCrate.AddComponent<CSVS.GodMode.Physics3D.InteractivePhysicsProp>();

            var barrier = GameObject.CreatePrimitive(PrimitiveType.Cube);
            barrier.name = "Karaikadu_Breakable_Barrier";
            barrier.transform.SetParent(parent);
            barrier.transform.position = new Vector3(-3.6f, 0.45f, 12.5f);
            barrier.transform.localScale = new Vector3(1.8f, 0.9f, 0.35f);
            barrier.GetComponent<Renderer>().sharedMaterial = crateMat;
            barrier.AddComponent<CSVS.GodMode.Physics3D.BreakablePhysicsProp>();

            // 5. Fictional Patrol Training Opponents
            Vector3[] oppPos = { new Vector3(2.2f, 0f, 12.5f), new Vector3(-3.0f, 0f, 16.0f) };
            for (int i = 0; i < oppPos.Length; i++)
            {
                var opp = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                opp.name = $"Karaikadu_PatrolOpponent_{i + 1}";
                opp.transform.SetParent(parent);
                opp.transform.position = oppPos[i] + Vector3.up * 1.0f;
                opp.GetComponent<Renderer>().sharedMaterial = oppMat;
                opp.AddComponent<CSVS.GodMode.Combat.PatrolTrainingOpponent>();
            }

            // 6. Playable VMM-112 Police Cruiser (G to enter/exit, H for siren, T -> Mehazode)
            GameObject vmmModel = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/Models/Vehicles/VMM112_Cruiser.fbx");
            GameObject cruiser;
            if (vmmModel != null)
            {
                cruiser = (GameObject)PrefabUtility.InstantiatePrefab(vmmModel, parent);
                cruiser.name = "VMM112_PoliceCruiser";
                cruiser.transform.position = new Vector3(-3.6f, 0.02f, 5.5f);
                var box = cruiser.AddComponent<BoxCollider>();
                box.center = new Vector3(0f, 0.72f, 0f);
                box.size = new Vector3(1.95f, 1.35f, 4.35f);
            }
            else
            {
                cruiser = GameObject.CreatePrimitive(PrimitiveType.Cube);
                cruiser.name = "VMM112_PoliceCruiser";
                cruiser.transform.SetParent(parent);
                cruiser.transform.position = new Vector3(-3.6f, 0.65f, 5.5f);
                cruiser.transform.localScale = new Vector3(2.0f, 1.2f, 4.2f);
                cruiser.GetComponent<Renderer>().sharedMaterial = cruiserMat;
            }
            cruiser.AddComponent<Rigidbody>();
            cruiser.AddComponent<CSVS.GodMode.Vehicles.VMM112VehicleController>();
        }

        private static void IntegratePhase07OpenWorldCity(GameObject worldRoot)
        {
            Transform parent = worldRoot != null ? worldRoot.transform : null;
            Material asphaltMat = AssetDatabase.LoadAssetAtPath<Material>(Path.Combine(EnvMats, "M_Slice_Asphalt.mat")) ?? GetOrCreateMat("M_Slice_Asphalt", new Color(0.24f, 0.25f, 0.27f), 0.14f);
            Material grassMat   = AssetDatabase.LoadAssetAtPath<Material>(Path.Combine(EnvMats, "M_Slice_Grass.mat")) ?? GetOrCreateMat("M_Slice_Grass", new Color(0.32f, 0.42f, 0.24f), 0.10f);
            Material pedMat     = GetOrCreateMat("M_Slice_Pedestrian", new Color(0.28f, 0.48f, 0.66f), 0.25f);
            Material trafficMat = GetOrCreateMat("M_Slice_Traffic", new Color(0.86f, 0.72f, 0.16f), 0.55f, 0.2f);

            // 1. 500m x 500m City Ground (trimmed at X=+245m & Z>=-198m so green terrain never covers Arasalar River Z=-220m or Sea X>+245m)
            var baseGround = GameObject.CreatePrimitive(PrimitiveType.Cube);
            baseGround.name = "Karaikadu_500m_Ground";
            baseGround.transform.SetParent(parent);
            baseGround.transform.position = new Vector3(-2.5f, -0.35f, 26f);
            baseGround.transform.localScale = new Vector3(495f, 0.5f, 448f);
            baseGround.GetComponent<Renderer>().sharedMaterial = grassMat;

            var crossRoad = GameObject.CreatePrimitive(PrimitiveType.Cube);
            crossRoad.name = "Karaikadu_CrossRoad_EW";
            crossRoad.transform.SetParent(parent);
            crossRoad.transform.position = new Vector3(0f, -0.07f, 0f);
            crossRoad.transform.localScale = new Vector3(452f, 0.10f, 12f);
            crossRoad.GetComponent<Renderer>().sharedMaterial = asphaltMat;

            // 2. Load Phase 07C Modular Blender District FBXs
            GameObject hqFbx   = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/Models/Environment/Karaikadu_PoliceHQ.fbx");
            GameObject villaFbx = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/Models/Environment/Karaikadu_ResidentialVilla.fbx");
            GameObject aptFbx  = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/Models/Environment/Karaikadu_ApartmentBlock.fbx");
            GameObject whFbx   = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Art/Models/Environment/Karaikadu_Warehouse.fbx");

            // 3. Create 5 Surrounding Streamable World Chunks (500x500m coverage)
            CreateDistrictChunk(parent, "Chunk_PoliceHQ", new Vector2Int(-1, 0), new Vector3(-120f, 0f, 0f), "Police Headquarters", ch =>
            {
                SpawnDistrictBuilding(hqFbx, ch, new Vector3(-120f, 0f, 22f), Quaternion.identity);
                SpawnDistrictBuilding(aptFbx, ch, new Vector3(-155f, 0f, -24f), Quaternion.Euler(0f, 180f, 0f));
            });

            CreateDistrictChunk(parent, "Chunk_Residential", new Vector2Int(1, 0), new Vector3(125f, 0f, 0f), "Residential Quarter", ch =>
            {
                SpawnDistrictBuilding(villaFbx, ch, new Vector3(110f, 0f, 20f), Quaternion.identity);
                SpawnDistrictBuilding(villaFbx, ch, new Vector3(140f, 0f, 20f), Quaternion.identity);
                SpawnDistrictBuilding(aptFbx, ch, new Vector3(125f, 0f, -24f), Quaternion.Euler(0f, 180f, 0f));
            });

            CreateDistrictChunk(parent, "Chunk_Coastal", new Vector2Int(0, 1), new Vector3(0f, 0f, 150f), "Coastal Promenade", ch =>
            {
                var coastalRoad = GameObject.CreatePrimitive(PrimitiveType.Cube);
                coastalRoad.name = "Coastal_Boulevard";
                coastalRoad.transform.SetParent(ch);
                coastalRoad.transform.position = new Vector3(0f, -0.04f, 125f);
                coastalRoad.transform.localScale = new Vector3(440f, 0.10f, 14f);
                coastalRoad.GetComponent<Renderer>().sharedMaterial = asphaltMat;
            });

            CreateDistrictChunk(parent, "Chunk_PortIndustrial", new Vector2Int(-1, -1), new Vector3(-140f, 0f, -145f), "Port & Logistics", ch =>
            {
                SpawnDistrictBuilding(whFbx, ch, new Vector3(-135f, 0f, -140f), Quaternion.identity);
                SpawnDistrictBuilding(whFbx, ch, new Vector3(-175f, 0f, -140f), Quaternion.identity);
            });

            CreateDistrictChunk(parent, "Chunk_ResearchCivic", new Vector2Int(1, -1), new Vector3(140f, 0f, -145f), "Research & Public Services", ch =>
            {
                SpawnDistrictBuilding(aptFbx, ch, new Vector3(135f, 0f, -140f), Quaternion.identity);
                SpawnDistrictBuilding(villaFbx, ch, new Vector3(170f, 0f, -140f), Quaternion.identity);
            });

            // 4. Living City Indian Left-Hand Traffic Agents
            var nsRoute = new List<Vector3> {
                new Vector3(-3.2f, 0.55f, -55f),
                new Vector3(-3.2f, 0.55f,  55f),
                new Vector3( 3.2f, 0.55f,  55f),
                new Vector3( 3.2f, 0.55f, -55f)
            };
            var ewRoute = new List<Vector3> {
                new Vector3(-70f, 0.55f, -2.5f),
                new Vector3( 70f, 0.55f, -2.5f),
                new Vector3( 70f, 0.55f,  2.5f),
                new Vector3(-70f, 0.55f,  2.5f)
            };
            SpawnTrafficVehicle(parent, "Traffic_AutoRickshaw_1", new Vector3(-3.5f, 0.70f, -38f), nsRoute, true, TrafficVehicleType.AutoRickshaw, trafficMat);
            SpawnTrafficVehicle(parent, "Traffic_Car_2",          new Vector3( 3.5f, 0.70f,  38f), nsRoute, true, TrafficVehicleType.Car, trafficMat);
            SpawnTrafficVehicle(parent, "Traffic_Delivery_3",     new Vector3(-35f, 0.70f, -2.5f), ewRoute, false, TrafficVehicleType.DeliveryVan, trafficMat);

            // 5. Living Sidewalk Pedestrians
            var westSidewalk = new List<Vector3> { new Vector3(-9.2f, 1.0f, -30f), new Vector3(-9.2f, 1.0f, 35f) };
            var eastSidewalk = new List<Vector3> { new Vector3( 9.2f, 1.0f,  35f), new Vector3( 9.2f, 1.0f, -30f) };
            for (int i = 0; i < 3; i++)
            {
                SpawnPedestrian(parent, $"Pedestrian_West_{i + 1}", new Vector3(-9.2f, 1.0f, -20f + i * 16f), westSidewalk, pedMat);
                SpawnPedestrian(parent, $"Pedestrian_East_{i + 1}", new Vector3( 9.2f, 1.0f,  25f - i * 16f), eastSidewalk, pedMat);
            }
        }

        private static void IntegratePhase071GeographyAndRoadNetwork(Transform parent, Material asphaltMat)
        {
            Material grassMat = GetOrCreateMat("M_Slice_KaraikaduGrass", new Color(0.24f, 0.34f, 0.19f), 0.12f);
            Material concreteMat = GetOrCreateMat("M_Slice_KaraikaduBridgeConcrete", new Color(0.45f, 0.44f, 0.41f), 0.25f);
            Material sandDryMat = GetOrCreateMat("M_Slice_BeachSandDry", new Color(0.84f, 0.76f, 0.56f), 0.10f);
            Material sandWetMat = GetOrCreateMat("M_Slice_BeachSandWet", new Color(0.64f, 0.55f, 0.39f), 0.42f);

            Shader oceanShader = Shader.Find("PowerUnknown/KaraikaduOceanURP");
            Material oceanMat = new Material(oceanShader != null ? oceanShader : Shader.Find("Universal Render Pipeline/Lit"));
            oceanMat.name = "M_Slice_KaraikaduOceanURP";
            if (oceanShader != null) oceanMat.SetFloat("_ShoreX", 280f);
            else oceanMat.color = new Color(0.11f, 0.42f, 0.62f, 0.90f);
            string oceanMatPath = Path.Combine(EnvMats, "M_Slice_KaraikaduOceanURP.mat");
            AssetDatabase.CreateAsset(oceanMat, oceanMatPath);

            var geoRoot = new GameObject("Karaikadu_Phase071_Geography");
            geoRoot.transform.SetParent(parent);

            // 1. 2km West-of-Coastline Landmass (never extends under Bay of Bengal X > +245m)
            var terrain2km = GameObject.CreatePrimitive(PrimitiveType.Cube);
            terrain2km.name = "Karaikadu_2km_BaseTerrain";
            terrain2km.transform.SetParent(geoRoot.transform);
            terrain2km.transform.position = new Vector3(-377.5f, -0.60f, 0f);
            terrain2km.transform.localScale = new Vector3(1245f, 0.4f, 2000f);
            terrain2km.GetComponent<Renderer>().sharedMaterial = grassMat;

            // 2. Sandy Beach & Coastal Slope (X = +245m..+300m)
            var dryBeach = GameObject.CreatePrimitive(PrimitiveType.Cube);
            dryBeach.name = "Karaikadu_Beach_DrySand";
            dryBeach.transform.SetParent(geoRoot.transform);
            dryBeach.transform.position = new Vector3(260f, -0.18f, 0f);
            dryBeach.transform.localScale = new Vector3(32f, 0.28f, 2000f);
            dryBeach.GetComponent<Renderer>().sharedMaterial = sandDryMat;

            var wetBeach = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wetBeach.name = "Karaikadu_Beach_WetSlope";
            wetBeach.transform.SetParent(geoRoot.transform);
            wetBeach.transform.position = new Vector3(284f, -0.34f, 0f);
            wetBeach.transform.rotation = Quaternion.Euler(0f, 0f, -1.8f);
            wetBeach.transform.localScale = new Vector3(24f, 0.24f, 2000f);
            wetBeach.GetComponent<Renderer>().sharedMaterial = sandWetMat;

            // 3. Continuous Bay of Bengal Ocean Surface (subdivided mesh for animated URP waves + WaterVolume)
            var bay = CreateSubdividedWaterPlane("BayOfBengal_Ocean", geoRoot.transform, new Vector3(1340f, -0.30f, 0f), 2120f, 3000f, 48, oceanMat);
            var bayCol = bay.AddComponent<BoxCollider>();
            bayCol.isTrigger = true;
            bayCol.size = new Vector3(2120f, 4f, 3000f);
            bayCol.center = new Vector3(0f, -1.5f, 0f);
            bay.AddComponent<CSVS.GodMode.Physics3D.WaterVolume>();

            // 4. Arasalar River Channel (Z = -220m, flowing into Bay of Bengal at X=+290m)
            var river = CreateSubdividedWaterPlane("ArasalarRiver_Channel", geoRoot.transform, new Vector3(-355f, -0.28f, -220f), 1290f, 38f, 24, oceanMat);
            var riverCol = river.AddComponent<BoxCollider>();
            riverCol.isTrigger = true;
            riverCol.size = new Vector3(1290f, 3.5f, 38f);
            riverCol.center = new Vector3(0f, -1.4f, 0f);
            river.AddComponent<CSVS.GodMode.Physics3D.WaterVolume>();

            // 5. Central & Coastal Bridges across Arasalar River
            var centralBridge = GameObject.CreatePrimitive(PrimitiveType.Cube);
            centralBridge.name = "Arasalar_CentralBridge";
            centralBridge.transform.SetParent(geoRoot.transform);
            centralBridge.transform.position = new Vector3(0f, 0.20f, -220f);
            centralBridge.transform.localScale = new Vector3(16f, 0.8f, 48f);
            centralBridge.GetComponent<Renderer>().sharedMaterial = concreteMat;

            var coastalBridge = GameObject.CreatePrimitive(PrimitiveType.Cube);
            coastalBridge.name = "Arasalar_CoastalBridge";
            coastalBridge.transform.SetParent(geoRoot.transform);
            coastalBridge.transform.position = new Vector3(220f, 0.20f, -220f);
            coastalBridge.transform.localScale = new Vector3(16f, 0.8f, 48f);
            coastalBridge.GetComponent<Renderer>().sharedMaterial = concreteMat;

            // 6. Coastal Boulevard (X = +220m, directly beside Karaikadu Beach) & Regional Connectors
            var coastalRoad = GameObject.CreatePrimitive(PrimitiveType.Cube);
            coastalRoad.name = "Karaikadu_CoastalRoad_NS";
            coastalRoad.transform.SetParent(geoRoot.transform);
            coastalRoad.transform.position = new Vector3(220f, -0.06f, 0f);
            coastalRoad.transform.localScale = new Vector3(12f, 0.12f, 1680f);
            coastalRoad.GetComponent<Renderer>().sharedMaterial = asphaltMat;

            var kottucherryRoad = GameObject.CreatePrimitive(PrimitiveType.Cube);
            kottucherryRoad.name = "Karaikadu_Kottucherry_Road";
            kottucherryRoad.transform.SetParent(geoRoot.transform);
            kottucherryRoad.transform.position = new Vector3(60f, -0.10f, 450f);
            kottucherryRoad.transform.localScale = new Vector3(10f, 0.1f, 540f);
            kottucherryRoad.GetComponent<Renderer>().sharedMaterial = asphaltMat;

            // 6. Phase 07.2 Real OSM Road Polylines & Building Footprints (Authoritative 3D Geometry)
            var osmAsset = Resources.Load<TextAsset>("KaraikaduMapData");
            if (osmAsset != null)
            {
                var ds = JsonUtility.FromJson<KaraikaduMapDataset>(osmAsset.text);
                if (ds != null && ds.roadPolylines != null)
                {
                    var osmRoadsRoot = new GameObject("Karaikadu_OSM_Roads");
                    osmRoadsRoot.transform.SetParent(geoRoot.transform);
                    int roadSegCount = 0;
                    foreach (var poly in ds.roadPolylines)
                    {
                        if (poly == null || poly.points == null || poly.points.Count < 2) continue;
                        if (poly.roadClass != "trunk" && poly.roadClass != "primary" && poly.roadClass != "secondary") continue;
                        for (int i = 0; i < poly.points.Count - 1 && roadSegCount < 160; i++)
                        {
                            Vector3 a = poly.points[i].WorldPosition;
                            Vector3 b = poly.points[i + 1].WorldPosition;
                            if (a.magnitude > 650f && b.magnitude > 650f) continue;
                            if (Mathf.Abs(a.x) < 45f && Mathf.Abs(a.z) < 45f) continue;
                            Vector3 mid = (a + b) * 0.5f;
                            float len = Vector3.Distance(a, b);
                            if (len < 2f) continue;
                            var seg = GameObject.CreatePrimitive(PrimitiveType.Cube);
                            seg.name = $"OSM_Road_{poly.osmId}_{i}";
                            seg.transform.SetParent(osmRoadsRoot.transform);
                            seg.transform.position = new Vector3(mid.x, -0.12f, mid.z);
                            seg.transform.rotation = Quaternion.LookRotation((b - a).normalized, Vector3.up);
                            seg.transform.localScale = new Vector3(Mathf.Max(6f, poly.width), 0.12f, len + 0.5f);
                            seg.GetComponent<Renderer>().sharedMaterial = asphaltMat;
                            roadSegCount++;
                        }
                    }
                }
            }
        }

        private static void IntegratePhase08LivingCityAndPortals(Transform parent)
        {
            var portalsRoot = new GameObject("Karaikadu_Phase08_InteractivePortals");
            portalsRoot.transform.SetParent(parent);

            CreatePortal(portalsRoot.transform, "Portal_KaraikaduShop", new Vector3(-16f, 0.2f, 0f), "Karaikadu Central Shop", BuildingServiceType.ShopSupply);
            CreatePortal(portalsRoot.transform, "Portal_CoreChargingBay", new Vector3(-20f, 0.2f, 30f), "Core Charging Bay", BuildingServiceType.CoreChargingStation);
            CreatePortal(portalsRoot.transform, "Portal_PoliceHQ", new Vector3(-120f, 0.2f, 22f), "Police HQ", BuildingServiceType.PoliceHQBriefing);
            CreatePortal(portalsRoot.transform, "Portal_MunicipalHospital", new Vector3(140f, 0.2f, -150f), "Municipal Hospital", BuildingServiceType.HospitalHeal);

            // Phase 09F/09G: Floating Ocean Buoys & Destructible Training Crates
            Material buoyMat = GetOrCreateMat("M_Slice_FloatingBuoy", new Color(0.92f, 0.42f, 0.12f), 0.35f);
            Material crateMat = GetOrCreateMat("M_Slice_DestructibleCrate", new Color(0.62f, 0.44f, 0.22f), 0.20f);
            for (int i = 0; i < 2; i++)
            {
                var buoy = GameObject.CreatePrimitive(PrimitiveType.Cube);
                buoy.name = $"Coastal_FloatingBuoy_{i + 1}";
                buoy.transform.SetParent(portalsRoot.transform);
                buoy.transform.position = new Vector3(296f + i * 6f, 0.1f, -12f + i * 24f);
                buoy.transform.localScale = new Vector3(1.1f, 0.9f, 1.1f);
                buoy.GetComponent<Renderer>().sharedMaterial = buoyMat;
                var rb = buoy.AddComponent<Rigidbody>();
                rb.mass = 18f;

                var dCrate = GameObject.CreatePrimitive(PrimitiveType.Cube);
                dCrate.name = $"Training_DestructibleCrate_{i + 1}";
                dCrate.transform.SetParent(portalsRoot.transform);
                dCrate.transform.position = new Vector3(-7.5f + i * 15f, 0.55f, -14f);
                dCrate.transform.localScale = new Vector3(1.0f, 1.0f, 1.0f);
                dCrate.GetComponent<Renderer>().sharedMaterial = crateMat;
                dCrate.AddComponent<DestructibleStreetProp>().Configure(35f, false, Phase09SurfaceType.Wood);
            }

            // Stage F: 5 Accessible Furnished Building Interiors (Police HQ, Convenience Shop, Tea Shop, Safe House, VMM-112 Garage)
            var interiorsRoot = new GameObject("Karaikadu_Phase08_BuildingInteriors");
            interiorsRoot.transform.SetParent(parent);
            Material wallMat = GetOrCreateMat("M_Slice_InteriorWall", new Color(0.86f, 0.84f, 0.78f), 0.15f);
            Material floorMat = GetOrCreateMat("M_Slice_InteriorFloor", new Color(0.32f, 0.30f, 0.28f), 0.35f);
            Material furnMat = GetOrCreateMat("M_Slice_InteriorFurniture", new Color(0.45f, 0.28f, 0.16f), 0.25f);

            BuildAccessibleInterior(interiorsRoot.transform, portalsRoot.transform, "PoliceHQ_Interior", new Vector3(-120f, 0.2f, 18f), new Vector3(-120f, -40f, -900f), BuildingServiceType.PoliceHQBriefing, wallMat, floorMat, furnMat);
            BuildAccessibleInterior(interiorsRoot.transform, portalsRoot.transform, "KaraikaduShop_Interior", new Vector3(-14f, 0.2f, 0f), new Vector3(-60f, -40f, -900f), BuildingServiceType.ShopSupply, wallMat, floorMat, furnMat);
            BuildAccessibleInterior(interiorsRoot.transform, portalsRoot.transform, "TeaShop_Interior", new Vector3(14f, 0.2f, -8f), new Vector3(0f, -40f, -900f), BuildingServiceType.ShopSupply, wallMat, floorMat, furnMat);
            BuildAccessibleInterior(interiorsRoot.transform, portalsRoot.transform, "SafeHouse_Interior", new Vector3(125f, 0.2f, 20f), new Vector3(60f, -40f, -900f), BuildingServiceType.SafeHouseRest, wallMat, floorMat, furnMat);
            BuildAccessibleInterior(interiorsRoot.transform, portalsRoot.transform, "VMM112_Garage_Interior", new Vector3(-14f, 0.2f, 22f), new Vector3(120f, -40f, -900f), BuildingServiceType.CoreChargingStation, wallMat, floorMat, furnMat);
        }

        private static void BuildAccessibleInterior(Transform interiorsParent, Transform portalsParent, string name, Vector3 streetDoorPos, Vector3 roomOrigin, BuildingServiceType service, Material wallMat, Material floorMat, Material furnMat)
        {
            var room = new GameObject(name);
            room.transform.SetParent(interiorsParent);
            room.transform.position = roomOrigin;

            var floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.transform.SetParent(room.transform, false);
            floor.transform.localPosition = new Vector3(0f, -0.25f, 0f);
            floor.transform.localScale = new Vector3(12f, 0.5f, 12f);
            floor.GetComponent<Renderer>().sharedMaterial = floorMat;

            var ceiling = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ceiling.transform.SetParent(room.transform, false);
            ceiling.transform.localPosition = new Vector3(0f, 3.8f, 0f);
            ceiling.transform.localScale = new Vector3(12f, 0.3f, 12f);
            ceiling.GetComponent<Renderer>().sharedMaterial = wallMat;

            Vector3[] wallPos = { new Vector3(0f, 1.8f, 6f), new Vector3(0f, 1.8f, -6f), new Vector3(-6f, 1.8f, 0f), new Vector3(6f, 1.8f, 0f) };
            Vector3[] wallScale = { new Vector3(12f, 3.6f, 0.3f), new Vector3(12f, 3.6f, 0.3f), new Vector3(0.3f, 3.6f, 12f), new Vector3(0.3f, 3.6f, 12f) };
            for (int i = 0; i < 4; i++)
            {
                var w = GameObject.CreatePrimitive(PrimitiveType.Cube);
                w.transform.SetParent(room.transform, false);
                w.transform.localPosition = wallPos[i];
                w.transform.localScale = wallScale[i];
                w.GetComponent<Renderer>().sharedMaterial = wallMat;
            }

            // Interior desk/counter furniture + point light
            var counter = GameObject.CreatePrimitive(PrimitiveType.Cube);
            counter.name = name + "_Counter";
            counter.transform.SetParent(room.transform, false);
            counter.transform.localPosition = new Vector3(0f, 0.55f, 2.8f);
            counter.transform.localScale = new Vector3(4.2f, 1.1f, 1.1f);
            counter.GetComponent<Renderer>().sharedMaterial = furnMat;

            var lightObj = new GameObject(name + "_Light");
            lightObj.transform.SetParent(room.transform, false);
            lightObj.transform.localPosition = new Vector3(0f, 3.2f, 0f);
            var pt = lightObj.AddComponent<Light>();
            pt.type = LightType.Point;
            pt.range = 14f;
            pt.intensity = 2.4f;
            pt.color = new Color(1f, 0.94f, 0.84f);

            // Street Entry Door -> Interior, and Interior Exit Door -> Street
            var entry = new GameObject(name + "_EntryDoor");
            entry.transform.SetParent(portalsParent);
            entry.transform.position = streetDoorPos;
            entry.AddComponent<InteractiveBuildingPortal>().Configure(name + " (Enter)", service, true, roomOrigin + new Vector3(0f, 0.1f, -3.5f));

            var exit = new GameObject(name + "_ExitDoor");
            exit.transform.SetParent(room.transform, false);
            exit.transform.localPosition = new Vector3(0f, 0.2f, -4.8f);
            exit.AddComponent<InteractiveBuildingPortal>().Configure(name + " (Exit)", service, true, streetDoorPos + new Vector3(0f, 0.1f, -1.8f));
        }

        private static void CreatePortal(Transform parent, string name, Vector3 pos, string bName, BuildingServiceType type)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent);
            go.transform.position = pos;
            var portal = go.AddComponent<InteractiveBuildingPortal>();
            portal.Configure(bName, type);
        }

        private static GameObject CreateSubdividedWaterPlane(string name, Transform parent, Vector3 pos, float width, float depth, int divs, Material mat)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent);
            go.transform.position = pos;

            var mesh = new Mesh { name = name + "_Mesh" };
            int vCount = (divs + 1) * (divs + 1);
            var verts = new Vector3[vCount];
            var uvs = new Vector2[vCount];
            var tris = new int[divs * divs * 6];

            for (int z = 0; z <= divs; z++)
            {
                float vz = (z / (float)divs - 0.5f) * depth;
                for (int x = 0; x <= divs; x++)
                {
                    float vx = (x / (float)divs - 0.5f) * width;
                    int idx = z * (divs + 1) + x;
                    verts[idx] = new Vector3(vx, 0f, vz);
                    uvs[idx] = new Vector2(x / (float)divs, z / (float)divs);
                }
            }

            int ti = 0;
            for (int z = 0; z < divs; z++)
            {
                for (int x = 0; x < divs; x++)
                {
                    int i0 = z * (divs + 1) + x;
                    int i1 = i0 + 1;
                    int i2 = i0 + (divs + 1);
                    int i3 = i2 + 1;
                    tris[ti++] = i0; tris[ti++] = i2; tris[ti++] = i1;
                    tris[ti++] = i1; tris[ti++] = i2; tris[ti++] = i3;
                }
            }

            mesh.vertices = verts;
            mesh.uv = uvs;
            mesh.triangles = tris;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();

            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            go.AddComponent<MeshRenderer>().sharedMaterial = mat;
            return go;
        }

        private static void CreateDistrictChunk(Transform parent, string id, Vector2Int coord, Vector3 center, string districtName, System.Action<Transform> populate)
        {
            var go = new GameObject(id);
            go.transform.SetParent(parent);
            var ch = go.AddComponent<WorldChunk>();
            ch.ChunkId = id;
            ch.GridCoord = coord;
            ch.CenterPosition = center;
            ch.DistrictName = districtName;
            populate?.Invoke(go.transform);
        }

        private static void SpawnDistrictBuilding(GameObject fbx, Transform parent, Vector3 pos, Quaternion rot)
        {
            if (fbx == null) return;
            GameObject inst = (GameObject)PrefabUtility.InstantiatePrefab(fbx, parent);
            inst.transform.position = pos;
            inst.transform.rotation = rot;
            foreach (var r in inst.GetComponentsInChildren<Renderer>(true))
            {
                if (r.GetComponent<Collider>() == null) r.gameObject.AddComponent<BoxCollider>();
            }
        }

        private static void SpawnTrafficVehicle(Transform parent, string name, Vector3 pos, List<Vector3> route, bool ns, TrafficVehicleType type, Material mat)
        {
            string prefabPath = type == TrafficVehicleType.AutoRickshaw
                ? "Assets/Prefabs/Environment/PF_Karaikadu_AutoRickshaw.prefab"
                : type == TrafficVehicleType.Motorcycle
                    ? "Assets/Prefabs/Environment/PF_Karaikadu_Motorcycle.prefab"
                    : "Assets/Prefabs/Environment/PF_Karaikadu_Hatchback.prefab";

            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            GameObject go;
            if (prefab != null)
            {
                go = (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
                go.name = name;
                go.transform.position = pos;
                if (go.GetComponentInChildren<Collider>() == null)
                {
                    var bc = go.AddComponent<BoxCollider>();
                    bc.size = type == TrafficVehicleType.AutoRickshaw ? new Vector3(1.4f, 1.4f, 2.4f) : new Vector3(1.8f, 1.3f, 3.8f);
                    bc.center = new Vector3(0f, 0.7f, 0f);
                }
            }
            else
            {
                go = GameObject.CreatePrimitive(PrimitiveType.Cube);
                go.name = name;
                go.transform.SetParent(parent);
                go.transform.position = pos;
                go.transform.localScale = type == TrafficVehicleType.AutoRickshaw ? new Vector3(1.4f, 1.3f, 2.4f) : new Vector3(1.8f, 1.2f, 3.8f);
                go.GetComponent<Renderer>().sharedMaterial = mat;
            }
            var agent = go.AddComponent<CityTrafficAgent>();
            agent.SetRoute(route, ns, type);
        }

        private static void SpawnPedestrian(Transform parent, string name, Vector3 pos, List<Vector3> route, Material mat)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent);
            go.transform.position = new Vector3(pos.x, 0.16f, pos.z);
            var col = go.AddComponent<CapsuleCollider>();
            col.center = new Vector3(0f, 0.85f, 0f);
            col.radius = 0.28f;
            col.height = 1.70f;

            Material skinMat = GetOrCreateMat("M_Slice_NpcSkin", new Color(0.54f, 0.36f, 0.25f), 0.25f);
            Material pantMat = GetOrCreateMat("M_Slice_NpcTrousers", new Color(0.16f, 0.19f, 0.26f), 0.18f);
            Material hairMat = GetOrCreateMat("M_Slice_NpcHair", new Color(0.08f, 0.07f, 0.07f), 0.20f);

            CreateNpcPart(go.transform, "Torso", PrimitiveType.Cube, new Vector3(0f, 1.12f, 0f), new Vector3(0.40f, 0.56f, 0.22f), mat);
            CreateNpcPart(go.transform, "Head", PrimitiveType.Sphere, new Vector3(0f, 1.56f, 0f), new Vector3(0.22f, 0.24f, 0.22f), skinMat);
            CreateNpcPart(go.transform, "Hair", PrimitiveType.Sphere, new Vector3(0f, 1.62f, -0.02f), new Vector3(0.23f, 0.16f, 0.23f), hairMat);
            CreateNpcPart(go.transform, "Leg_L", PrimitiveType.Cube, new Vector3(-0.10f, 0.44f, 0f), new Vector3(0.14f, 0.78f, 0.16f), pantMat);
            CreateNpcPart(go.transform, "Leg_R", PrimitiveType.Cube, new Vector3(0.10f, 0.44f, 0f), new Vector3(0.14f, 0.78f, 0.16f), pantMat);
            CreateNpcPart(go.transform, "Arm_L", PrimitiveType.Cube, new Vector3(-0.27f, 1.12f, 0f), new Vector3(0.11f, 0.52f, 0.12f), skinMat);
            CreateNpcPart(go.transform, "Arm_R", PrimitiveType.Cube, new Vector3(0.27f, 1.12f, 0f), new Vector3(0.11f, 0.52f, 0.12f), skinMat);

            var ped = go.AddComponent<CityPedestrianAgent>();
            ped.SetSidewalkRoute(route);
            var npcAi = go.AddComponent<OfflineNpcIntelligence>();
            npcAi.Role = NpcCivicRole.Commuter;
        }

        private static void CreateNpcPart(Transform parent, string name, PrimitiveType type, Vector3 localPos, Vector3 scale, Material mat)
        {
            var part = GameObject.CreatePrimitive(type);
            part.name = name;
            part.transform.SetParent(parent, false);
            part.transform.localPosition = localPos;
            part.transform.localScale = scale;
            part.GetComponent<Renderer>().sharedMaterial = mat;
            var c = part.GetComponent<Collider>();
            if (c != null) Object.DestroyImmediate(c);
        }
    }
}
