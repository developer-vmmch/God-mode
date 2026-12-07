// MainMenuBuilder.cs — POWER UNKNOWN V0.6.2 (Phase 06.2G)
// CSVS IT Tech — Builds Assets/Scenes/MainMenu.unity at build index 0.

using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using CSVS.GodMode.UI;

namespace CSVS.GodMode.Editor
{
    public static class MainMenuBuilder
    {
        private const string ScenePath = "Assets/Scenes/MainMenu.unity";

        [MenuItem("POWER UNKNOWN/Build Main Menu Scene")]
        public static void BuildMainMenu()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            GameObject camObj = new GameObject("MainCamera");
            camObj.tag = "MainCamera";
            Camera cam = camObj.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.06f, 0.09f, 0.15f, 1f);
            camObj.AddComponent<AudioListener>();

            GameObject uiObj = new GameObject("MainMenuUI");
            uiObj.AddComponent<MainMenuUI>();

            EditorSceneManager.SaveScene(scene, ScenePath);

            var list = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            list.RemoveAll(s => s.path == ScenePath);
            list.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
            EditorBuildSettings.scenes = list.ToArray();

            AssetDatabase.SaveAssets();
            Debug.Log($"[MainMenuBuilder] Built {ScenePath} at build index 0");
        }
    }
}
