// PhysicsInteractionLabBuilder.cs — POWER UNKNOWN V0.6.0 (Phase 06F)
// CSVS IT Tech — Controlled Physics, Surface Friction, Props, Ragdoll & Gravity Testing Lab

using UnityEngine;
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
    public static class PhysicsInteractionLabBuilder
    {
        private const string ScenePath = "Assets/Scenes/PhysicsInteractionLab.unity";

        [MenuItem("Power Unknown/Phase 06/Create Physics Interaction Lab")]
        public static void CreatePhysicsInteractionLab()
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

            var floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.name = "PhysicsLab_Floor";
            floor.transform.position = new Vector3(0f, -0.5f, 0f);
            floor.transform.localScale = new Vector3(70f, 1f, 70f);
            floor.AddComponent<SurfacePhysicalMaterial>().ApplyPhysicsMaterial(SurfaceMaterialType.Concrete);

            // Surface Friction Pads (Asphalt, WetPavement, Ice)
            var surfaces = new (SurfaceMaterialType type, float x)[] {
                (SurfaceMaterialType.Asphalt, -8f),
                (SurfaceMaterialType.WetPavement, 0f),
                (SurfaceMaterialType.Ice, 8f)
            };
            foreach (var (sType, sx) in surfaces)
            {
                var pad = GameObject.CreatePrimitive(PrimitiveType.Cube);
                pad.name = $"SurfacePad_{sType}";
                pad.transform.position = new Vector3(sx, 0.02f, 8f);
                pad.transform.localScale = new Vector3(6f, 0.04f, 6f);
                pad.AddComponent<SurfacePhysicalMaterial>().ApplyPhysicsMaterial(sType);
            }

            // Interactive Pushable/Liftable Crates
            for (int i = 0; i < 4; i++)
            {
                var crate = GameObject.CreatePrimitive(PrimitiveType.Cube);
                crate.name = $"PhysicsProp_Crate_{i + 1}";
                crate.transform.position = new Vector3(-4.5f + i * 3.0f, 0.55f, 3.5f);
                crate.transform.localScale = new Vector3(1.1f, 1.1f, 1.1f);
                crate.AddComponent<InteractivePhysicsProp>();
                crate.AddComponent<GravityReceiver>();
            }

            // Reduced Gravity & Zero Gravity Chambers with Dynamic Test Cubes
            var gvRed = GameObject.CreatePrimitive(PrimitiveType.Cube);
            gvRed.name = "Lab_GravityZone_Reduced";
            gvRed.transform.position = new Vector3(-12f, 2.5f, -6f);
            gvRed.transform.localScale = new Vector3(7f, 5f, 7f);
            gvRed.GetComponent<Collider>().isTrigger = true;
            Object.DestroyImmediate(gvRed.GetComponent<MeshRenderer>());
            gvRed.AddComponent<GravityVolume>().Configure(GravityProfile.CreateReduced(0.35f), 10);

            var gvZero = GameObject.CreatePrimitive(PrimitiveType.Cube);
            gvZero.name = "Lab_GravityZone_Zero";
            gvZero.transform.position = new Vector3(12f, 2.5f, -6f);
            gvZero.transform.localScale = new Vector3(7f, 5f, 7f);
            gvZero.GetComponent<Collider>().isTrigger = true;
            Object.DestroyImmediate(gvZero.GetComponent<MeshRenderer>());
            gvZero.AddComponent<GravityVolume>().Configure(GravityProfile.CreateZero(), 20);

            Camera mainCam = Camera.main;
            ImprovedCameraController camCtrl = mainCam != null ? mainCam.gameObject.AddComponent<ImprovedCameraController>() : null;

            var mgrs = new GameObject("GameManagers");
            var switchMgr = mgrs.AddComponent<CharacterSwitchManager>();
            switchMgr.InitializeRegistry();
            mgrs.AddComponent<CharacterSelectionWheel>();
            mgrs.AddComponent<Phase05GameplayHUD>();
            mgrs.AddComponent<Phase06LabInspectorHUD>();

            Vector3[] spawns = { new Vector3(0f, 0f, -2f), new Vector3(3.2f, 0f, -2f), new Vector3(-3.2f, 0f, -2f) };
            for (int i = 0; i < 3; i++)
            {
                GameObject inst = (GameObject)PrefabUtility.InstantiatePrefab(heroes[i]);
                inst.transform.position = spawns[i];
                switchMgr.RegisterCharacterTransform((PlayableCharacterID)i, inst.transform);
                if (i == 0 && camCtrl != null) camCtrl.SetTarget(inst.transform);
            }

            AssetDatabase.SaveAssets();
            EditorSceneManager.SaveScene(scene, ScenePath);
            Debug.Log($"[Phase 06F] Created PhysicsInteractionLab -> {ScenePath}");
        }
    }
}
