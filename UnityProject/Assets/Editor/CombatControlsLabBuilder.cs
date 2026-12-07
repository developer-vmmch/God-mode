// CombatControlsLabBuilder.cs — POWER UNKNOWN V0.6.1 (Phase 06.1E E8)
// CSVS IT Tech — Builds Assets/Scenes/CombatControlsLab.unity (F8) with training targets,
// lifting crates, seating bench, crouch tunnel, low vault obstacle, and water test pool.

using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using CSVS.GodMode.Combat;
using CSVS.GodMode.Physics3D;
using CSVS.GodMode.Characters;
using CSVS.GodMode.Core;
using CSVS.GodMode.Player;

namespace CSVS.GodMode.Editor
{
    public static class CombatControlsLabBuilder
    {
        private const string ScenePath = "Assets/Scenes/CombatControlsLab.unity";

        [MenuItem("POWER UNKNOWN/Build Combat & Controls Lab (F8)")]
        public static void BuildCombatControlsLab()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            GameObject camObj = new GameObject("MainCamera");
            camObj.tag = "MainCamera";
            camObj.AddComponent<Camera>();
            camObj.AddComponent<AudioListener>();
            camObj.AddComponent<ImprovedCameraController>();

            GameObject sun = new GameObject("Directional Light");
            Light l = sun.AddComponent<Light>();
            l.type = LightType.Directional;
            l.intensity = 1.15f;
            l.shadows = LightShadows.Soft;
            sun.transform.rotation = Quaternion.Euler(45f, -35f, 0f);

            // Ground
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ground.name = "CombatLab_Floor";
            ground.transform.position = new Vector3(0f, -0.25f, 0f);
            ground.transform.localScale = new Vector3(50f, 0.5f, 50f);
            ground.AddComponent<SurfacePhysicalMaterial>();

            // 1. Fictional Training Targets (Melee & Aiming/Shooting)
            for (int i = 0; i < 4; i++)
            {
                GameObject tgt = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                tgt.name = $"TrainingTarget_{i + 1}";
                tgt.transform.position = new Vector3(-4.5f + i * 3.0f, 1.0f, 9f);
                var rb = tgt.AddComponent<Rigidbody>();
                rb.mass = 45f;
                tgt.AddComponent<CombatTrainingTarget>();
            }

            // 2. Lifting Crates (Light 20kg + Heavy 250kg for Raj)
            GameObject lightCrate = GameObject.CreatePrimitive(PrimitiveType.Cube);
            lightCrate.name = "Crate_Light_20kg";
            lightCrate.transform.position = new Vector3(-4f, 0.5f, 3f);
            var lrb = lightCrate.AddComponent<Rigidbody>();
            lrb.mass = 20f;
            lightCrate.AddComponent<InteractivePhysicsProp>();

            GameObject heavyCrate = GameObject.CreatePrimitive(PrimitiveType.Cube);
            heavyCrate.name = "Crate_Heavy_250kg";
            heavyCrate.transform.position = new Vector3(-2f, 0.6f, 3f);
            heavyCrate.transform.localScale = new Vector3(1.2f, 1.2f, 1.2f);
            var hrb = heavyCrate.AddComponent<Rigidbody>();
            hrb.mass = 250f;
            heavyCrate.AddComponent<InteractivePhysicsProp>();

            // 3. Seating Bench (InteractiveSeatAnchor)
            GameObject bench = GameObject.CreatePrimitive(PrimitiveType.Cube);
            bench.name = "Lab_Bench";
            bench.transform.position = new Vector3(4.5f, 0.25f, 2f);
            bench.transform.localScale = new Vector3(2.0f, 0.5f, 0.7f);
            bench.AddComponent<InteractiveSeatAnchor>();

            // 4. Low Vault Obstacle (0.8m high)
            GameObject vaultWall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            vaultWall.name = "Vault_Obstacle";
            vaultWall.transform.position = new Vector3(4f, 0.4f, 7f);
            vaultWall.transform.localScale = new Vector3(3.5f, 0.8f, 0.5f);

            // 5. Crouch Clearance Tunnel (ceiling at y = 1.45m)
            GameObject tunnelRoof = GameObject.CreatePrimitive(PrimitiveType.Cube);
            tunnelRoof.name = "Crouch_Tunnel_Roof";
            tunnelRoof.transform.position = new Vector3(-6f, 1.70f, 7f);
            tunnelRoof.transform.localScale = new Vector3(3.0f, 0.5f, 3.0f);

            // 6. Breakable Prop & Hinged Door
            GameObject breakBox = GameObject.CreatePrimitive(PrimitiveType.Cube);
            breakBox.name = "Breakable_Prop";
            breakBox.transform.position = new Vector3(0f, 0.5f, 6f);
            breakBox.AddComponent<BreakablePhysicsProp>();

            GameObject door = GameObject.CreatePrimitive(PrimitiveType.Cube);
            door.name = "Interactive_Door";
            door.transform.position = new Vector3(7f, 1.1f, 4f);
            door.transform.localScale = new Vector3(1.1f, 2.2f, 0.15f);
            door.AddComponent<InteractiveDoor>();

            // 7. Water Volume Test Pool
            GameObject pool = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pool.name = "Water_Test_Pool";
            pool.transform.position = new Vector3(11f, 0.25f, 6f);
            pool.transform.localScale = new Vector3(5f, 0.6f, 5f);
            pool.AddComponent<WaterVolume>();

            // 8. Character Switch Manager + Heroes + Gameplay HUD
            GameObject mgrObj = new GameObject("CharacterSwitchManager");
            var csm = mgrObj.AddComponent<CharacterSwitchManager>();
            GameObject hudObj = new GameObject("GameplayHUD");
            hudObj.AddComponent<CSVS.GodMode.UI.Phase05GameplayHUD>();

            string[] prefabs = {
                "Assets/Prefabs/Characters/PF_OfficerLourduraj.prefab",
                "Assets/Prefabs/Characters/PF_StrengthHeroRaj.prefab",
                "Assets/Prefabs/Characters/PF_WaterGirl.prefab"
            };
            Vector3[] pos = { new Vector3(0f, 0f, 0f), new Vector3(-2.5f, 0f, -1.5f), new Vector3(2.5f, 0f, -1.5f) };
            for (int i = 0; i < prefabs.Length; i++)
            {
                GameObject pf = AssetDatabase.LoadAssetAtPath<GameObject>(prefabs[i]);
                if (pf != null)
                {
                    GameObject inst = (GameObject)PrefabUtility.InstantiatePrefab(pf);
                    inst.transform.position = pos[i];
                }
            }

            EditorSceneManager.SaveScene(scene, ScenePath);

            var list = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            if (!list.Exists(s => s.path == ScenePath))
            {
                list.Add(new EditorBuildSettingsScene(ScenePath, true));
                EditorBuildSettings.scenes = list.ToArray();
            }
            AssetDatabase.SaveAssets();
            Debug.Log($"[CombatControlsLabBuilder] Built {ScenePath}");
        }
    }
}
