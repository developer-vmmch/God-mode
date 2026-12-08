using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace CSVS.GodMode.Editor
{
    /// <summary>
    /// Standalone Windows x64 automated builder for POWER UNKNOWN.
    /// Builds canonical executable PowerUnknown.exe into Builds/Windows/.
    /// </summary>
    public static class PowerUnknownWindowsBuilder
    {
        public static void BuildStandaloneWindows()
        {
            BuildToDirectory(@"D:\Development\CSVS-GodMode\Builds\Windows");
        }

        [MenuItem("Power Unknown/Phase 05/Build Phase 05A Windows")]
        public static void BuildPhase05AWindows()
        {
            BuildToDirectory(@"D:\Development\CSVS-GodMode\Builds\Windows_Phase05A");
        }

        [MenuItem("Power Unknown/Phase 05/Build Phase 05B Windows")]
        public static void BuildPhase05BWindows()
        {
            BuildToDirectory(@"D:\Development\CSVS-GodMode\Builds\Windows_Phase05B");
        }

        [MenuItem("Power Unknown/Phase 05/Build Phase 05B.1 Windows")]
        public static void BuildPhase05B1Windows()
        {
            BuildToDirectory(@"D:\Development\CSVS-GodMode\Builds\Windows_Phase05B1", new[]
            {
                "Assets/Scenes/Karaikadu_VisualSlice.unity",
                "Assets/Scenes/Phase04_PlayableTest.unity"
            });
        }

        [MenuItem("Power Unknown/Phase 05/Build Phase 05B.2 Windows")]
        public static void BuildPhase05B2Windows()
        {
            BuildToDirectory(@"D:\Development\CSVS-GodMode\Builds\Windows_Phase05B2", new[]
            {
                "Assets/Scenes/Karaikadu_VisualSlice.unity",
                "Assets/Scenes/Phase04_PlayableTest.unity"
            });
        }

        [MenuItem("Power Unknown/Phase 05/Build Phase 05B.3 Windows")]
        public static void BuildPhase05B3Windows()
        {
            BuildToDirectory(@"D:\Development\CSVS-GodMode\Builds\Windows_Phase05B3", new[]
            {
                "Assets/Scenes/Karaikadu_VisualSlice.unity",
                "Assets/Scenes/Phase04_PlayableTest.unity"
            });
        }

        [MenuItem("Power Unknown/Phase 06/Build Phase 06 Windows")]
        public static void BuildPhase06Windows()
        {
            BuildToDirectory(@"D:\Development\CSVS-GodMode\Builds\Windows_Phase06", new[]
            {
                "Assets/Scenes/Karaikadu_VisualSlice.unity",
                "Assets/Scenes/HumanSimulationLab.unity",
                "Assets/Scenes/PhysicsInteractionLab.unity",
                "Assets/Scenes/Phase04_PlayableTest.unity"
            });
        }

        [MenuItem("Power Unknown/Phase 06.1/Build Phase 06.1 Windows")]
        public static void BuildPhase061Windows()
        {
            BuildToDirectory(@"D:\Development\CSVS-GodMode\Builds\Windows_Phase06_1", new[]
            {
                "Assets/Scenes/Karaikadu_VisualSlice.unity",
                "Assets/Scenes/CharacterFaceLab.unity",
                "Assets/Scenes/HumanSimulationLab.unity",
                "Assets/Scenes/PhysicsInteractionLab.unity",
                "Assets/Scenes/CombatControlsLab.unity",
                "Assets/Scenes/Phase04_PlayableTest.unity"
            });
        }

        [MenuItem("Power Unknown/Phase 06.2/Build Phase 06.2 Windows")]
        public static void BuildPhase062Windows()
        {
            BuildToDirectory(@"D:\Development\CSVS-GodMode\Builds\Windows_Phase06_2", new[]
            {
                "Assets/Scenes/MainMenu.unity",
                "Assets/Scenes/Karaikadu_VisualSlice.unity",
                "Assets/Scenes/CharacterFaceLab.unity",
                "Assets/Scenes/HumanSimulationLab.unity",
                "Assets/Scenes/PhysicsInteractionLab.unity",
                "Assets/Scenes/CombatControlsLab.unity",
                "Assets/Scenes/Phase04_PlayableTest.unity"
            });
        }

        [MenuItem("Power Unknown/Phase 05/Build Phase 05CG Windows")]
        public static void BuildPhase05CGWindows()
        {
            BuildToDirectory(@"D:\Development\CSVS-GodMode\Builds\Windows_Phase05CG", new[]
            {
                "Assets/Scenes/MainMenu.unity",
                "Assets/Scenes/Karaikadu_VisualSlice.unity",
                "Assets/Scenes/CharacterFaceLab.unity",
                "Assets/Scenes/HumanSimulationLab.unity",
                "Assets/Scenes/PhysicsInteractionLab.unity",
                "Assets/Scenes/CombatControlsLab.unity",
                "Assets/Scenes/Phase04_PlayableTest.unity"
            });
        }

        [MenuItem("Power Unknown/Phase 07/Build Phase 07 Windows")]
        public static void BuildPhase07Windows()
        {
            BuildToDirectory(@"D:\Development\CSVS-GodMode\Builds\Windows_Phase07", new[]
            {
                "Assets/Scenes/MainMenu.unity",
                "Assets/Scenes/Karaikadu_VisualSlice.unity",
                "Assets/Scenes/CharacterFaceLab.unity",
                "Assets/Scenes/HumanSimulationLab.unity",
                "Assets/Scenes/PhysicsInteractionLab.unity",
                "Assets/Scenes/CombatControlsLab.unity",
                "Assets/Scenes/Phase04_PlayableTest.unity"
            });
        }

        [MenuItem("Power Unknown/Phase 07.1/Build Phase 07.1 Windows")]
        public static void BuildPhase071Windows()
        {
            BuildToDirectory(@"D:\Development\CSVS-GodMode\Builds\Windows_Phase07_1", new[]
            {
                "Assets/Scenes/MainMenu.unity",
                "Assets/Scenes/Karaikadu_VisualSlice.unity",
                "Assets/Scenes/CharacterFaceLab.unity",
                "Assets/Scenes/HumanSimulationLab.unity",
                "Assets/Scenes/PhysicsInteractionLab.unity",
                "Assets/Scenes/CombatControlsLab.unity",
                "Assets/Scenes/Phase04_PlayableTest.unity"
            });
        }

        [MenuItem("Power Unknown/Phase 09/Build Phase 09 Windows")]
        public static void BuildPhase09Windows()
        {
            BuildToDirectory(@"D:\Development\CSVS-GodMode\Builds\Windows_Phase09", new[]
            {
                "Assets/Scenes/MainMenu.unity",
                "Assets/Scenes/Karaikadu_VisualSlice.unity",
                "Assets/Scenes/CharacterFaceLab.unity",
                "Assets/Scenes/HumanSimulationLab.unity",
                "Assets/Scenes/PhysicsInteractionLab.unity",
                "Assets/Scenes/CombatControlsLab.unity",
                "Assets/Scenes/Phase04_PlayableTest.unity"
            });
        }

        [MenuItem("Power Unknown/Phase 08.1/Build Phase 08.1 Windows")]
        public static void BuildPhase081Windows()
        {
            BuildToDirectory(@"D:\Development\CSVS-GodMode\Builds\Windows_Phase08_1", new[]
            {
                "Assets/Scenes/MainMenu.unity",
                "Assets/Scenes/Karaikadu_VisualSlice.unity",
                "Assets/Scenes/CharacterFaceLab.unity",
                "Assets/Scenes/HumanSimulationLab.unity",
                "Assets/Scenes/PhysicsInteractionLab.unity",
                "Assets/Scenes/CombatControlsLab.unity",
                "Assets/Scenes/Phase04_PlayableTest.unity"
            });
        }

        [MenuItem("Power Unknown/Phase 08/Build Phase 08 Windows")]
        public static void BuildPhase08Windows()
        {
            BuildToDirectory(@"D:\Development\CSVS-GodMode\Builds\Windows_Phase08", new[]
            {
                "Assets/Scenes/MainMenu.unity",
                "Assets/Scenes/Karaikadu_VisualSlice.unity",
                "Assets/Scenes/CharacterFaceLab.unity",
                "Assets/Scenes/HumanSimulationLab.unity",
                "Assets/Scenes/PhysicsInteractionLab.unity",
                "Assets/Scenes/CombatControlsLab.unity",
                "Assets/Scenes/Phase04_PlayableTest.unity"
            });
        }

        [MenuItem("Power Unknown/Phase 07.2/Build Phase 07.2 Recovery Windows")]
        public static void BuildPhase072RecoveryWindows()
        {
            BuildToDirectory(@"D:\Development\CSVS-GodMode\Builds\Windows_Phase07_2_Recovery", new[]
            {
                "Assets/Scenes/MainMenu.unity",
                "Assets/Scenes/Karaikadu_VisualSlice.unity",
                "Assets/Scenes/CharacterFaceLab.unity",
                "Assets/Scenes/HumanSimulationLab.unity",
                "Assets/Scenes/PhysicsInteractionLab.unity",
                "Assets/Scenes/CombatControlsLab.unity",
                "Assets/Scenes/Phase04_PlayableTest.unity"
            });
        }

        [MenuItem("Power Unknown/Phase 07.2/Build Phase 07.2 Windows")]
        public static void BuildPhase072Windows()
        {
            BuildToDirectory(@"D:\Development\CSVS-GodMode\Builds\Windows_Phase07_2", new[]
            {
                "Assets/Scenes/MainMenu.unity",
                "Assets/Scenes/Karaikadu_VisualSlice.unity",
                "Assets/Scenes/CharacterFaceLab.unity",
                "Assets/Scenes/HumanSimulationLab.unity",
                "Assets/Scenes/PhysicsInteractionLab.unity",
                "Assets/Scenes/CombatControlsLab.unity",
                "Assets/Scenes/Phase04_PlayableTest.unity"
            });
        }

        private static void BuildToDirectory(string outputDirectory, string[] customScenes = null)
        {
            string executablePath = Path.Combine(outputDirectory, "PowerUnknown.exe");

            if (!Directory.Exists(outputDirectory))
            {
                Directory.CreateDirectory(outputDirectory);
            }

            string[] scenes = customScenes ?? new string[]
            {
                "Assets/Scenes/Phase04_PlayableTest.unity",
                "Assets/Scenes/MainCityScene.unity"
            };

            Debug.Log($"[PowerUnknownWindowsBuilder] Initiating Windows x64 build -> {executablePath}");

            // Configure player settings for Power Unknown
            PlayerSettings.companyName = "CSVS IT Tech";
            PlayerSettings.productName = "Power Unknown";

            BuildPlayerOptions buildPlayerOptions = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = executablePath,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(buildPlayerOptions);
            BuildSummary summary = report.summary;

            if (summary.result == BuildResult.Succeeded)
            {
                Debug.Log($"[PowerUnknownWindowsBuilder] SUCCESS: Build completed in {summary.totalTime.TotalSeconds:F1}s. Total size: {summary.totalSize} bytes.");
                EditorApplication.Exit(0);
            }
            else
            {
                Debug.LogError($"[PowerUnknownWindowsBuilder] FAILED: Result={summary.result}, Errors={summary.totalErrors}");
                EditorApplication.Exit(1);
            }
        }
    }
}
