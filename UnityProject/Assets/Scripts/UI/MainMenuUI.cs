// MainMenuUI.cs — POWER UNKNOWN V0.6.2 (Phase 06.2G)
// CSVS IT Tech — Player-Facing Main Menu (Play, Settings, Controls, Exit).

using UnityEngine;
using UnityEngine.SceneManagement;
using CSVS.GodMode.Audio;
using CSVS.GodMode.Core;

namespace CSVS.GodMode.UI
{
    public class MainMenuUI : MonoBehaviour
    {
        public enum MenuPage { Main, Settings, Controls }
        public MenuPage ActivePage { get; private set; } = MenuPage.Main;

        private void Start()
        {
            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            GameInputManager.CurrentContext = InputContext.Menu;

            foreach (var arg in System.Environment.GetCommandLineArgs())
            {
                if (arg == "-phase062-bench" || arg == "-phase061-bench" || arg == "-phase05b1-bench" || arg == "-phase05cg-bench")
                {
                    StartPlay();
                    break;
                }
            }
        }

        public void StartPlay()
        {
            GameInputManager.CurrentContext = InputContext.Gameplay;
            SceneManager.LoadScene("Karaikadu_VisualSlice");
        }

        public void OpenPage(MenuPage page) => ActivePage = page;

        private void OnGUI()
        {
            float w = 440f, h = 420f;
            float x = (Screen.width - w) * 0.5f;
            float y = (Screen.height - h) * 0.5f;

            GUI.Box(new Rect(x, y, w, h), "POWER UNKNOWN — KARAIKADU 2040 (CSVS IT TECH)");
            GUILayout.BeginArea(new Rect(x + 24f, y + 38f, w - 48f, h - 56f));

            if (ActivePage == MenuPage.Main)
            {
                GUILayout.Space(16);
                if (GUILayout.Button("PLAY (Karaikadu Free-Roam & Tutorial)", GUILayout.Height(42))) StartPlay();
                GUILayout.Space(10);
                if (GUILayout.Button("SETTINGS (Graphics / Audio / Sensitivity)", GUILayout.Height(36))) ActivePage = MenuPage.Settings;
                GUILayout.Space(10);
                if (GUILayout.Button("CONTROLS (PC & Gamepad)", GUILayout.Height(36))) ActivePage = MenuPage.Controls;
                GUILayout.Space(10);
                if (GUILayout.Button("EXIT", GUILayout.Height(36))) Application.Quit();
                GUILayout.Space(18);
                GUILayout.Label("Official Playable Slots: [1] Officer Lourduraj  [2] Strength Hero Raj  [3] Water Girl");
            }
            else if (ActivePage == MenuPage.Settings)
            {
                GUILayout.Label($"Graphics Profile: {GraphicsProfileManager.CurrentProfile}");
                GUILayout.BeginHorizontal();
                if (GUILayout.Button("Low (UHD 630)")) GraphicsProfileManager.ApplyProfile(GraphicsQualityProfile.Low);
                if (GUILayout.Button("Medium")) GraphicsProfileManager.ApplyProfile(GraphicsQualityProfile.Medium);
                if (GUILayout.Button("High")) GraphicsProfileManager.ApplyProfile(GraphicsQualityProfile.High);
                GUILayout.EndHorizontal();

                GUILayout.Space(10);
                GUILayout.Label($"Mouse Sensitivity: {GameInputManager.MouseSensitivity:F2}");
                GameInputManager.MouseSensitivity = GUILayout.HorizontalSlider(GameInputManager.MouseSensitivity, 0.2f, 2.5f);
                GameInputManager.InvertY = GUILayout.Toggle(GameInputManager.InvertY, "Invert Y Axis");

                GUILayout.Space(10);
                GUILayout.Label($"Master Audio Volume: {ProceduralGameAudio.MasterVolume:P0}");
                ProceduralGameAudio.MasterVolume = GUILayout.HorizontalSlider(ProceduralGameAudio.MasterVolume, 0f, 1f);

                GUILayout.Space(18);
                if (GUILayout.Button("Back to Main Menu", GUILayout.Height(34))) ActivePage = MenuPage.Main;
            }
            else
            {
                GUILayout.Label("WASD: Move | Shift: Sprint | CapsLock: Walk/Run | Space: Jump/Vault");
                GUILayout.Label("C: Crouch | X: Prone | Z: Sit/Stand | B: Dodge | E: Interact/Lift");
                GUILayout.Label("F: Melee | LMB: Shoot/Water | RMB: Aim/Block | R: Reload");
                GUILayout.Label("Q: Hero Power | T: Officer Mode | G: Vehicle | H: Siren/Hover");
                GUILayout.Label("1/2/3: Switch Hero | Alt: Wheel | Tab: Abilities | M: Map | V: Camera");
                GUILayout.Label("F3: Telemetry | F4-F8: Dev Labs | Esc: Pause Menu");
                GUILayout.Space(14);
                if (GUILayout.Button("Back to Main Menu", GUILayout.Height(34))) ActivePage = MenuPage.Main;
            }

            GUILayout.EndArea();
        }
    }
}
