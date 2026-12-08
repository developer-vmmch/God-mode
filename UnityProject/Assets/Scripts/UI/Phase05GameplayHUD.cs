// Phase05GameplayHUD.cs — POWER UNKNOWN V0.5.0 (Phase 05B)
// CSVS IT Tech — Original Minimal Futuristic Karaikadu Gameplay HUD
// Self-contained uGUI HUD supporting 1280x720+, character switching, Officer mode, controls, and optional FPS.

using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
using CSVS.GodMode.Characters;
using CSVS.GodMode.Core;

namespace CSVS.GodMode.UI
{
    public class Phase05GameplayHUD : MonoBehaviour
    {
        [Header("Display Options")]
        [SerializeField] private bool showFPS = true;

        // Exposed for PlayMode verification
        public string ActiveCharacterLabel { get; private set; } = string.Empty;
        public string OfficerModeLabel { get; private set; } = string.Empty;
        public float HealthRatio { get; private set; } = 1f;
        public float EnergyRatio { get; private set; } = 1f;
        public float CurrentFPS { get; private set; } = 0f;

        private Canvas _canvas;
        private Text _nameText;
        private Text _modeText;
        private Text _healthText;
        private Text _energyText;
        private Image _healthFill;
        private Image _energyFill;
        private Text[] _slotLabels = new Text[3];
        private Image[] _slotBGs = new Image[3];
        private Text _controlsText;
        private Text _fpsText;

        private float _fpsAccum = 0f;
        private int _fpsFrames = 0;
        private float _fpsTimer = 0f;
        private Font _uiFont;
        private bool _isPaused = false;
        private bool _showMap = false;
        private bool _showControlsOverlay = false;
        private KaraikaduTutorialManager _tutorial;

        private static readonly Color PanelBG      = new Color(0.06f, 0.09f, 0.14f, 0.80f);
        private static readonly Color AccentCyan   = new Color(0.10f, 0.82f, 1.00f, 1.00f);
        private static readonly Color AccentGold   = new Color(0.95f, 0.74f, 0.18f, 1.00f);
        private static readonly Color HealthGreen  = new Color(0.16f, 0.84f, 0.42f, 1.00f);
        private static readonly Color EnergyBlue   = new Color(0.12f, 0.76f, 0.98f, 1.00f);
        private static readonly Color SlotInactive = new Color(0.12f, 0.16f, 0.22f, 0.78f);
        private static readonly Color SlotActive   = new Color(0.08f, 0.36f, 0.56f, 0.95f);

        private void Awake()
        {
            _uiFont = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (_uiFont == null)
                _uiFont = Resources.GetBuiltinResource<Font>("Arial.ttf");

            BuildHUDHierarchy();
        }

        private void Start()
        {
            if (CharacterSwitchManager.Instance != null)
            {
                CharacterSwitchManager.Instance.OnCharacterSwitchCompleted += HandleCharacterSwitched;
            }
            RefreshHUD();

            foreach (var arg in System.Environment.GetCommandLineArgs())
            {
                if (arg == "-phase05b-qa")
                {
                    StartCoroutine(RunQATelemetryRoutine());
                    break;
                }
                if (arg == "-phase05b1-bench")
                {
                    StartCoroutine(RunSustainedBenchmarkRoutine());
                    break;
                }
                if (arg == "-phase061-bench")
                {
                    StartCoroutine(RunPhase061BenchmarkRoutine());
                    break;
                }
                if (arg == "-phase062-bench" || arg == "-phase05cg-bench" || arg == "-phase07-bench" || arg == "-phase071-bench" || arg == "-phase072-bench" || arg == "-phase081-bench" || arg == "-phase09-bench")
                {
                    StartCoroutine(RunPhase062BenchmarkRoutine());
                    break;
                }
            }
        }

        private IEnumerator RunPhase062BenchmarkRoutine()
        {
            // Phase 1: Cold-start warmup (first 3 seconds: shader compilation + initial asset upload)
            var coldTimes = new List<float>(300);
            float coldElapsed = 0f;
            while (coldElapsed < 3.0f)
            {
                float dt = Time.unscaledDeltaTime;
                coldTimes.Add(dt);
                coldElapsed += dt;
                yield return null;
            }
            coldTimes.Sort();
            float coldMaxMs = coldTimes.Count > 0 ? coldTimes[coldTimes.Count - 1] * 1000f : 0f;

            // Phase 2: Warmed-up 120-second representative gameplay benchmark
            var frameTimes = new List<float>(8000);
            float elapsed = 0f;
            float switchMsSum = 0f;
            int switchCount = 0;
            PlayableCharacterID[] order = {
                PlayableCharacterID.OfficerLourduraj,
                PlayableCharacterID.StrengthHeroRaj,
                PlayableCharacterID.WaterGirl
            };
            int nextHero = 1;
            float nextSwitchAt = 18f;
            float nextActionAt = 8f;

            while (elapsed < 120f)
            {
                float dt = Time.unscaledDeltaTime;
                frameTimes.Add(dt);
                elapsed += dt;

                float yawDelta = (elapsed % 8f < 4f) ? 2.0f : -2.0f;
                bool sprint = (elapsed % 30f) > 10f && (elapsed % 30f) < 22f;
                bool jump = (Mathf.FloorToInt(elapsed) % 15 == 6) && (elapsed - Mathf.Floor(elapsed) < 0.05f);
                GameInputManager.SetTestOverride(new Vector2(0f, 1f), new Vector2(yawDelta, 0f), 0f, sprint, jump);

                if (elapsed >= nextActionAt)
                {
                    var activePc = FindFirstObjectByType<CentralizedPlayerController>();
                    if (activePc != null)
                    {
                        var combat = activePc.GetComponent<CSVS.GodMode.Combat.PlayerCombatController>();
                        if (combat != null)
                        {
                            combat.TryMeleeAttack();
                            combat.TryPrimaryAction();
                        }
                    }
                    nextActionAt += 9f;
                }

                if (elapsed >= nextSwitchAt)
                {
                    var sw = Stopwatch.StartNew();
                    CharacterSwitchManager.Instance?.SwitchImmediate(order[nextHero]);
                    yield return null; // Include player-facing frame render after switch
                    sw.Stop();
                    switchMsSum += (float)sw.Elapsed.TotalMilliseconds;
                    switchCount++;
                    nextHero = (nextHero + 1) % 3;
                    nextSwitchAt += 20f;
                }
                yield return null;
            }

            GameInputManager.ClearTestOverride();
            frameTimes.Sort();
            int n = frameTimes.Count;
            float sum = 0f;
            for (int i = 0; i < n; i++) sum += frameTimes[i];
            float avgDt = sum / Mathf.Max(1, n);
            float avgFps = 1f / Mathf.Max(0.0001f, avgDt);
            int p95Idx = Mathf.Clamp(Mathf.FloorToInt(n * 0.95f), 0, n - 1);
            int p99Idx = Mathf.Clamp(Mathf.FloorToInt(n * 0.99f), 0, n - 1);
            int lowStart = Mathf.Clamp(Mathf.FloorToInt(n * 0.99f), 0, n - 1);
            float lowSum = 0f; int lowCnt = 0;
            for (int i = lowStart; i < n; i++) { lowSum += frameTimes[i]; lowCnt++; }
            float slowest1PctFps = lowCnt > 0 ? (lowCnt / Mathf.Max(0.0001f, lowSum)) : avgFps;
            long gcMemMB = System.GC.GetTotalMemory(false) / (1024 * 1024);
            float avgSwitchMs = switchCount > 0 ? switchMsSum / switchCount : 0f;

            UnityEngine.Debug.Log($"[Phase062 Benchmark] ColdMaxMs={coldMaxMs:F2} Frames={n} AvgFPS={avgFps:F1} Slowest1PctFPS={slowest1PctFps:F1} P95FrameMs={frameTimes[p95Idx]*1000f:F2} P99FrameMs={frameTimes[p99Idx]*1000f:F2} AvgFrameMs={avgDt*1000f:F2} GCMemMB={gcMemMB} AvgSwitchMs={avgSwitchMs:F2}");
            Application.Quit();
        }

        private IEnumerator RunPhase061BenchmarkRoutine()
        {
            var frameTimes = new List<float>(8000);
            yield return new WaitForSecondsRealtime(1.0f);

            float elapsed = 0f;
            float switchMsSum = 0f;
            int switchCount = 0;
            PlayableCharacterID[] order = {
                PlayableCharacterID.OfficerLourduraj,
                PlayableCharacterID.StrengthHeroRaj,
                PlayableCharacterID.WaterGirl
            };
            int nextHero = 1;
            float nextSwitchAt = 18f;
            float nextActionAt = 8f;

            while (elapsed < 120f)
            {
                float dt = Time.unscaledDeltaTime;
                frameTimes.Add(dt);
                elapsed += dt;

                float yawDelta = (elapsed % 8f < 4f) ? 2.0f : -2.0f;
                bool sprint = (elapsed % 30f) > 10f && (elapsed % 30f) < 22f;
                bool jump = (Mathf.FloorToInt(elapsed) % 15 == 6) && (elapsed - Mathf.Floor(elapsed) < 0.05f);
                GameInputManager.SetTestOverride(new Vector2(0f, 1f), new Vector2(yawDelta, 0f), 0f, sprint, jump);

                if (elapsed >= nextActionAt)
                {
                    var activePc = FindFirstObjectByType<CentralizedPlayerController>();
                    if (activePc != null)
                    {
                        var combat = activePc.GetComponent<CSVS.GodMode.Combat.PlayerCombatController>();
                        if (combat != null)
                        {
                            combat.TryMeleeAttack();
                            combat.TryPrimaryAction();
                        }
                    }
                    nextActionAt += 9f;
                }

                if (elapsed >= nextSwitchAt)
                {
                    var sw = Stopwatch.StartNew();
                    CharacterSwitchManager.Instance?.SwitchImmediate(order[nextHero]);
                    sw.Stop();
                    switchMsSum += (float)sw.Elapsed.TotalMilliseconds;
                    switchCount++;
                    nextHero = (nextHero + 1) % 3;
                    nextSwitchAt += 20f;
                }
                yield return null;
            }

            GameInputManager.ClearTestOverride();
            frameTimes.Sort();
            int n = frameTimes.Count;
            float sum = 0f;
            for (int i = 0; i < n; i++) sum += frameTimes[i];
            float avgDt = sum / Mathf.Max(1, n);
            float avgFps = 1f / Mathf.Max(0.0001f, avgDt);
            int p95Idx = Mathf.Clamp(Mathf.FloorToInt(n * 0.95f), 0, n - 1);
            int p99Idx = Mathf.Clamp(Mathf.FloorToInt(n * 0.99f), 0, n - 1);
            int lowStart = Mathf.Clamp(Mathf.FloorToInt(n * 0.99f), 0, n - 1);
            float lowSum = 0f; int lowCnt = 0;
            for (int i = lowStart; i < n; i++) { lowSum += frameTimes[i]; lowCnt++; }
            float slowest1PctFps = lowCnt > 0 ? (lowCnt / Mathf.Max(0.0001f, lowSum)) : avgFps;
            long gcMemMB = System.GC.GetTotalMemory(false) / (1024 * 1024);
            float wsMB = Process.GetCurrentProcess().WorkingSet64 / (1024f * 1024f);
            float avgSwitchMs = switchCount > 0 ? switchMsSum / switchCount : 0f;

            UnityEngine.Debug.Log($"[Phase061 Benchmark] Frames={n} AvgFPS={avgFps:F1} Slowest1PctFPS={slowest1PctFps:F1} P95FrameMs={frameTimes[p95Idx]*1000f:F2} P99FrameMs={frameTimes[p99Idx]*1000f:F2} AvgFrameMs={avgDt*1000f:F2} WorkingSetMB={wsMB:F1} GCMemMB={gcMemMB} AvgSwitchMs={avgSwitchMs:F2}");
            Application.Quit();
        }

        private IEnumerator RunSustainedBenchmarkRoutine()
        {
            string outDir = @"D:\Development\CSVS-GodMode\UnityProject\Assets\Art\Screenshots";
            Directory.CreateDirectory(outDir);
            var frameTimes = new List<float>(4000);

            yield return new WaitForSecondsRealtime(1.0f);
            yield return StartCoroutine(CaptureFrameTGA(Path.Combine(outDir, "Phase05B1_Karaikadu_Officer.tga")));

            float elapsed = 0f;
            float switchMsSum = 0f;
            int switchCount = 0;
            PlayableCharacterID[] order = {
                PlayableCharacterID.OfficerLourduraj,
                PlayableCharacterID.StrengthHeroRaj,
                PlayableCharacterID.WaterGirl
            };
            int nextHero = 1;
            float nextSwitchAt = 12f;
            bool capturedRaj = false, capturedWater = false;

            // 60-second sustained interactive gameplay & traversal benchmark
            while (elapsed < 60f)
            {
                float dt = Time.unscaledDeltaTime;
                frameTimes.Add(dt);
                elapsed += dt;

                // Simulate natural walking, camera orbit, and periodic jumps
                float yawDelta = (elapsed % 8f < 4f) ? 2.0f : -2.0f;
                bool doJump = (Mathf.FloorToInt(elapsed) % 10 == 5) && (elapsed - Mathf.Floor(elapsed) < 0.05f);
                GameInputManager.SetTestOverride(new Vector2(0f, 1f), new Vector2(yawDelta, 0f), 0f, elapsed > 20f && elapsed < 35f, doJump);

                if (elapsed >= nextSwitchAt)
                {
                    var sw = Stopwatch.StartNew();
                    CharacterSwitchManager.Instance?.SwitchImmediate(order[nextHero]);
                    sw.Stop();
                    switchMsSum += (float)sw.Elapsed.TotalMilliseconds;
                    switchCount++;

                    if (order[nextHero] == PlayableCharacterID.StrengthHeroRaj && !capturedRaj)
                    {
                        capturedRaj = true;
                        yield return StartCoroutine(CaptureFrameTGA(Path.Combine(outDir, "Phase05B1_Karaikadu_Raj.tga")));
                    }
                    else if (order[nextHero] == PlayableCharacterID.WaterGirl && !capturedWater)
                    {
                        capturedWater = true;
                        yield return StartCoroutine(CaptureFrameTGA(Path.Combine(outDir, "Phase05B1_Karaikadu_WaterGirl.tga")));
                    }

                    nextHero = (nextHero + 1) % 3;
                    nextSwitchAt += 14f;
                }
                yield return null;
            }

            GameInputManager.ClearTestOverride();
            frameTimes.Sort();
            float sum = 0f;
            foreach (float f in frameTimes) sum += f;
            float avgDt = sum / Mathf.Max(1, frameTimes.Count);
            float avgFps = 1f / avgDt;

            int top1Count = Mathf.Max(1, frameTimes.Count / 100);
            float slowSum = 0f;
            for (int i = frameTimes.Count - top1Count; i < frameTimes.Count; i++) slowSum += frameTimes[i];
            float onePercentLowAvgFps = 1f / (slowSum / top1Count);
            float p99Ms = frameTimes[Mathf.Clamp(Mathf.FloorToInt(frameTimes.Count * 0.99f), 0, frameTimes.Count - 1)] * 1000f;
            long gcMB = System.GC.GetTotalMemory(false) / (1024 * 1024);
            float avgSwitchMs = switchCount > 0 ? switchMsSum / switchCount : 0f;

            UnityEngine.Debug.Log($"[Phase05B.1 Sustained Benchmark 60s] Frames={frameTimes.Count} AvgFPS={avgFps:F1} Slowest1PctFPS={onePercentLowAvgFps:F1} P99FrameMs={p99Ms:F2} AvgFrameMs={avgDt * 1000f:F2} GCMemMB={gcMB} AvgSwitchMs={avgSwitchMs:F2}");
            Application.Quit();
        }

        private IEnumerator CaptureFrameTGA(string fullPath)
        {
            yield return new WaitForEndOfFrame();
            int w = Screen.width;
            int h = Screen.height;
            var tex = new Texture2D(w, h, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
            tex.Apply();
            Color32[] px = tex.GetPixels32();
            Destroy(tex);

            byte[] tga = new byte[18 + w * h * 3];
            tga[2] = 2; // Uncompressed true-color
            tga[12] = (byte)(w & 0xFF); tga[13] = (byte)((w >> 8) & 0xFF);
            tga[14] = (byte)(h & 0xFF); tga[15] = (byte)((h >> 8) & 0xFF);
            tga[16] = 24;
            int idx = 18;
            for (int i = 0; i < px.Length; i++)
            {
                tga[idx++] = px[i].b;
                tga[idx++] = px[i].g;
                tga[idx++] = px[i].r;
            }
            File.WriteAllBytes(fullPath, tga);
        }

        private IEnumerator RunQATelemetryRoutine()
        {
            string outDir = @"D:\Development\CSVS-GodMode\UnityProject\Assets\Art\Screenshots";
            Directory.CreateDirectory(outDir);
            var frameTimes = new List<float>(400);

            yield return new WaitForSecondsRealtime(1.5f);
            yield return StartCoroutine(CaptureFrameTGA(Path.Combine(outDir, "Phase05B_Gameplay_Officer.tga")));

            // Measure 120 frames on Officer
            for (int i = 0; i < 120; i++)
            {
                frameTimes.Add(Time.unscaledDeltaTime);
                yield return null;
            }

            // Switch to Raj and measure switch duration
            var sw = Stopwatch.StartNew();
            CharacterSwitchManager.Instance?.RequestSwitch(PlayableCharacterID.StrengthHeroRaj);
            yield return new WaitForSecondsRealtime(0.4f);
            sw.Stop();
            float switchMs = (float)sw.Elapsed.TotalMilliseconds;
            yield return StartCoroutine(CaptureFrameTGA(Path.Combine(outDir, "Phase05B_Gameplay_Raj.tga")));

            for (int i = 0; i < 90; i++)
            {
                frameTimes.Add(Time.unscaledDeltaTime);
                yield return null;
            }

            // Switch to Water Girl
            CharacterSwitchManager.Instance?.RequestSwitch(PlayableCharacterID.WaterGirl);
            yield return new WaitForSecondsRealtime(0.4f);
            yield return StartCoroutine(CaptureFrameTGA(Path.Combine(outDir, "Phase05B_Gameplay_WaterGirl.tga")));

            for (int i = 0; i < 90; i++)
            {
                frameTimes.Add(Time.unscaledDeltaTime);
                yield return null;
            }

            // Switch back to Officer
            CharacterSwitchManager.Instance?.RequestSwitch(PlayableCharacterID.OfficerLourduraj);
            yield return new WaitForSecondsRealtime(0.3f);

            // Compute actual Avg FPS & 1% Low FPS
            frameTimes.Sort();
            float sum = 0f;
            foreach (float dt in frameTimes) sum += dt;
            float avgDt = sum / Mathf.Max(1, frameTimes.Count);
            float avgFps = avgDt > 0.0001f ? 1f / avgDt : 0f;
            int idx99 = Mathf.Clamp(Mathf.FloorToInt(frameTimes.Count * 0.99f), 0, frameTimes.Count - 1);
            float onePercentLowFps = frameTimes[idx99] > 0.0001f ? 1f / frameTimes[idx99] : 0f;
            long gcMemMB = System.GC.GetTotalMemory(false) / (1024 * 1024);

            UnityEngine.Debug.Log($"[Phase05B QA Telemetry] Frames={frameTimes.Count} AvgFPS={avgFps:F1} 1PercentLowFPS={onePercentLowFps:F1} AvgFrameMs={avgDt * 1000f:F2} GCMemMB={gcMemMB} SwitchMs={switchMs:F1}");
            Application.Quit();
        }

        private void OnDestroy()
        {
            if (CharacterSwitchManager.Instance != null)
            {
                CharacterSwitchManager.Instance.OnCharacterSwitchCompleted -= HandleCharacterSwitched;
            }
        }

        private void HandleCharacterSwitched(PlayableCharacterID newId)
        {
            RefreshHUD();
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.F3))
            {
                showFPS = !showFPS;
                if (_fpsText != null) _fpsText.gameObject.SetActive(showFPS);
            }
            if (GameInputManager.WasMapToggleTriggered)
            {
                if (KaraikaduWorldMapUI.Instance == null)
                    _showMap = !_showMap;
            }
            if (Input.GetKeyDown(KeyCode.F9))
            {
                if (OpenWorldSaveSystem.SaveGame())
                    KevinAISystem.Instance?.Notify("Game state saved.", "விளையாட்டு நிலை சேமிக்கப்பட்டது.");
            }
            if (Input.GetKeyDown(KeyCode.F10))
            {
                if (OpenWorldSaveSystem.LoadGame())
                    KevinAISystem.Instance?.Notify("Saved game loaded.", "சேமித்த நிலை ஏற்றப்பட்டது.");
            }
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                _isPaused = !_isPaused;
                _showControlsOverlay = false;
                Time.timeScale = _isPaused ? 0f : 1f;
                GameInputManager.CurrentContext = _isPaused ? InputContext.Menu : InputContext.Gameplay;
                Cursor.lockState = _isPaused ? CursorLockMode.None : CursorLockMode.Locked;
                Cursor.visible = _isPaused;
            }
            if (Input.GetKeyDown(KeyCode.F4))
                UnityEngine.SceneManagement.SceneManager.LoadScene("CharacterFaceLab");
            else if (Input.GetKeyDown(KeyCode.F5))
                UnityEngine.SceneManagement.SceneManager.LoadScene("Karaikadu_VisualSlice");
            else if (Input.GetKeyDown(KeyCode.F6))
                UnityEngine.SceneManagement.SceneManager.LoadScene("HumanSimulationLab");
            else if (Input.GetKeyDown(KeyCode.F7))
                UnityEngine.SceneManagement.SceneManager.LoadScene("PhysicsInteractionLab");
            else if (Input.GetKeyDown(KeyCode.F8))
                UnityEngine.SceneManagement.SceneManager.LoadScene("CombatControlsLab");

            UpdateFPS();
            RefreshHUD();
        }

        private void OnGUI()
        {
            if (_tutorial == null) _tutorial = FindFirstObjectByType<KaraikaduTutorialManager>();
            if (_tutorial != null && !_isPaused)
            {
                GUI.Box(new Rect(Screen.width * 0.5f - 260f, 12f, 520f, 34f), _tutorial.CurrentObjectiveText);
            }

            if (_showMap && !_isPaused && KaraikaduWorldMapUI.Instance == null)
            {
                Vector3 pPos = Vector3.zero;
                if (CharacterSwitchManager.Instance != null)
                {
                    var id = CharacterSwitchManager.Instance.ActiveCharacterID;
                    foreach (var pc in FindObjectsByType<CentralizedPlayerController>(FindObjectsSortMode.None))
                        if (pc.CharacterID == id) { pPos = pc.transform.position; break; }
                }
                GUI.Box(new Rect(Screen.width - 280f, 52f, 268f, 220f),
                    $"KARAIKADU 500x500m CITY MAP (M)\n\n" +
                    $"Player Pos: ({pPos.x:F0}m, {pPos.z:F0}m)\n" +
                    $"North: Coastal Promenade (Z +150)\n" +
                    $"Center: Commercial Avenue (0, 0)\n" +
                    $"West: Police HQ (-120, 0)\n" +
                    $"East: Residential Quarter (+125, 0)\n" +
                    $"SW: Port & Warehouse (-140, -150)\n" +
                    $"SE: Research & Hospital (+140, -150)\n" +
                    $"[F9] Quick Save | [F10] Quick Load");
            }

            if (GameInputManager.IsWeaponWheelHeld && !_isPaused)
            {
                GUI.Box(new Rect(Screen.width * 0.5f - 180f, Screen.height - 150f, 360f, 90f),
                    "ABILITY & WEAPON LOADOUT (TAB)\nOfficer: Tactical Sidearm (RMB Aim / LMB Shoot / R Reload)\nRaj: Heavy Lift (E) & Ground Slam (Q) | Water Girl: Hydro Jet & Cryo (Q)");
            }

            if (!_isPaused) return;
            GUI.Box(new Rect(Screen.width * 0.5f - 175f, Screen.height * 0.5f - 205f, 350f, 410f), "POWER UNKNOWN — PAUSE MENU");
            GUILayout.BeginArea(new Rect(Screen.width * 0.5f - 155f, Screen.height * 0.5f - 170f, 310f, 360f));
            if (GUILayout.Button("Resume (Esc)"))
            {
                _isPaused = false;
                Time.timeScale = 1f;
                GameInputManager.CurrentContext = InputContext.Gameplay;
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
            if (GUILayout.Button("Restart Checkpoint"))
            {
                _isPaused = false;
                Time.timeScale = 1f;
                GameInputManager.CurrentContext = InputContext.Gameplay;
                UnityEngine.SceneManagement.SceneManager.LoadScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
            }
            GUILayout.Space(6);
            GUILayout.Label($"Graphics Profile: {GraphicsProfileManager.CurrentProfile}");
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Low")) GraphicsProfileManager.ApplyProfile(GraphicsQualityProfile.Low);
            if (GUILayout.Button("Medium")) GraphicsProfileManager.ApplyProfile(GraphicsQualityProfile.Medium);
            if (GUILayout.Button("High")) GraphicsProfileManager.ApplyProfile(GraphicsQualityProfile.High);
            GUILayout.EndHorizontal();

            GUILayout.Space(6);
            GUILayout.Label($"Mouse Sensitivity: {GameInputManager.MouseSensitivity:F2}");
            GameInputManager.MouseSensitivity = GUILayout.HorizontalSlider(GameInputManager.MouseSensitivity, 0.2f, 2.5f);
            GameInputManager.InvertY = GUILayout.Toggle(GameInputManager.InvertY, "Invert Y Axis");

            GUILayout.Space(6);
            GUILayout.Label($"Audio Volume: {CSVS.GodMode.Audio.ProceduralGameAudio.MasterVolume:P0}");
            CSVS.GodMode.Audio.ProceduralGameAudio.MasterVolume = GUILayout.HorizontalSlider(CSVS.GodMode.Audio.ProceduralGameAudio.MasterVolume, 0f, 1f);

            if (GUILayout.Button(_showControlsOverlay ? "Hide Controls" : "Controls"))
                _showControlsOverlay = !_showControlsOverlay;
            if (_showControlsOverlay)
                GUILayout.Label("WASD Move | Shift Sprint | C Crouch | X Prone | Z Sit | B Dodge | E Interact | F Melee | RMB/LMB Aim/Shoot | R Reload | Q Power | G Vehicle");

            GUILayout.Space(6);
            if (GUILayout.Button("Return to Main Menu"))
            {
                _isPaused = false;
                Time.timeScale = 1f;
                GameInputManager.CurrentContext = InputContext.Menu;
                UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
            }
            GUILayout.EndArea();
        }

        private void UpdateFPS()
        {
            _fpsAccum += Time.unscaledDeltaTime;
            _fpsFrames++;
            _fpsTimer += Time.unscaledDeltaTime;
            if (_fpsTimer >= 0.25f && _fpsFrames > 0)
            {
                CurrentFPS = _fpsFrames / _fpsAccum;
                if (_fpsText != null && showFPS)
                {
                    _fpsText.text = $"{Mathf.RoundToInt(CurrentFPS)} FPS";
                }
                _fpsAccum = 0f;
                _fpsFrames = 0;
                _fpsTimer = 0f;
            }
        }

        public void RefreshHUD()
        {
            var mgr = CharacterSwitchManager.Instance;
            PlayableCharacterID activeId = mgr != null ? mgr.ActiveCharacterID : PlayableCharacterID.OfficerLourduraj;

            string displayName = activeId switch
            {
                PlayableCharacterID.OfficerLourduraj => "OFFICER LOURDURAJ",
                PlayableCharacterID.StrengthHeroRaj  => "STRENGTH HERO RAJ",
                PlayableCharacterID.WaterGirl        => "WATER GIRL",
                _ => activeId.ToString()
            };

            ActiveCharacterLabel = displayName;
            if (_nameText != null) _nameText.text = displayName;

            float hp = 100f, maxHp = 100f, en = 100f, maxEn = 100f;
            if (mgr != null)
            {
                var st = mgr.GetRuntimeState(activeId);
                if (st != null)
                {
                    hp = st.CurrentHealth;
                    maxHp = Mathf.Max(1f, st.MaxHealth);
                    en = st.CurrentEnergy;
                    maxEn = Mathf.Max(1f, st.MaxEnergy);
                }
            }

            HealthRatio = Mathf.Clamp01(hp / maxHp);
            EnergyRatio = Mathf.Clamp01(en / maxEn);

            if (_healthFill != null) _healthFill.fillAmount = HealthRatio;
            if (_energyFill != null) _energyFill.fillAmount = EnergyRatio;
            if (_healthText != null) _healthText.text = $"HP {Mathf.RoundToInt(hp)}/{Mathf.RoundToInt(maxHp)}";
            if (_energyText != null) _energyText.text = $"EN {Mathf.RoundToInt(en)}/{Mathf.RoundToInt(maxEn)}";

            // Officer mode / Hero role
            string modeLabel = "HERO MODE";
            if (activeId == PlayableCharacterID.OfficerLourduraj)
            {
                var officer = FindFirstObjectByType<OfficerMehazodeController>();
                modeLabel = officer != null ? $"MODE: {officer.CurrentMode.ToString().ToUpper()}" : "MODE: PATROL";
            }
            else if (activeId == PlayableCharacterID.StrengthHeroRaj)
            {
                modeLabel = "POWER: SUPER STRENGTH";
            }
            else if (activeId == PlayableCharacterID.WaterGirl)
            {
                modeLabel = "POWER: HYDRO KINETIC";
            }

            OfficerModeLabel = modeLabel;
            if (_modeText != null) _modeText.text = modeLabel;

            // Highlight active slot
            for (int i = 0; i < 3; i++)
            {
                bool isSelected = i == (int)activeId;
                if (_slotBGs[i] != null) _slotBGs[i].color = isSelected ? SlotActive : SlotInactive;
                if (_slotLabels[i] != null) _slotLabels[i].color = isSelected ? AccentGold : Color.white;
            }

            if (_controlsText != null)
            {
                _controlsText.text = activeId == PlayableCharacterID.OfficerLourduraj
                    ? "WASD: Move  |  Shift: Sprint  |  Space: Jump  |  1/2/3: Switch  |  Alt: Wheel  |  F3: FPS"
                    : "WASD: Move  |  Shift: Sprint  |  Space: Jump  |  Mouse: Orbit  |  1/2/3: Switch  |  Alt: Wheel";
            }
        }

        private void BuildHUDHierarchy()
        {
            GameObject canvasObj = new GameObject("Phase05_HUD_Canvas");
            canvasObj.transform.SetParent(transform, false);
            _canvas = canvasObj.AddComponent<Canvas>();
            _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            _canvas.sortingOrder = 50;

            var scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            canvasObj.AddComponent<GraphicRaycaster>();

            // Top-Left Character Status Card
            var statusPanel = CreatePanel(canvasObj.transform, "StatusPanel", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(20f, -20f), new Vector2(320f, 114f), PanelBG);
            _nameText = CreateText(statusPanel.transform, "CharName", "OFFICER LOURDURAJ", 18, FontStyle.Bold, AccentGold, new Vector2(14f, -10f), new Vector2(292f, 24f), TextAnchor.MiddleLeft);
            _modeText = CreateText(statusPanel.transform, "CharMode", "MODE: PATROL", 12, FontStyle.Bold, AccentCyan, new Vector2(14f, -34f), new Vector2(292f, 18f), TextAnchor.MiddleLeft);

            _healthFill = CreateBar(statusPanel.transform, "HealthBar", new Vector2(14f, -58f), new Vector2(200f, 14f), HealthGreen);
            _healthText = CreateText(statusPanel.transform, "HealthText", "HP 100/100", 12, FontStyle.Normal, Color.white, new Vector2(222f, -56f), new Vector2(88f, 18f), TextAnchor.MiddleRight);

            _energyFill = CreateBar(statusPanel.transform, "EnergyBar", new Vector2(14f, -82f), new Vector2(200f, 14f), EnergyBlue);
            _energyText = CreateText(statusPanel.transform, "EnergyText", "EN 100/100", 12, FontStyle.Normal, Color.white, new Vector2(222f, -80f), new Vector2(88f, 18f), TextAnchor.MiddleRight);

            // Top-Right FPS Counter
            var fpsPanel = CreatePanel(canvasObj.transform, "FPSPanel", new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-20f, -20f), new Vector2(94f, 30f), PanelBG);
            _fpsText = CreateText(fpsPanel.transform, "FPSText", "60 FPS", 13, FontStyle.Bold, AccentCyan, new Vector2(6f, -4f), new Vector2(82f, 22f), TextAnchor.MiddleCenter);
            _fpsText.gameObject.SetActive(showFPS);

            // Bottom-Right Character Switcher Strip (1, 2, 3)
            string[] names = { "[1] OFFICER", "[2] RAJ", "[3] WATER GIRL" };
            for (int i = 0; i < 3; i++)
            {
                float xOff = -20f - (2 - i) * 114f;
                var slot = CreatePanel(canvasObj.transform, $"Slot_{i + 1}", new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(xOff, 20f), new Vector2(108f, 34f), SlotInactive);
                _slotBGs[i] = slot.GetComponent<Image>();
                _slotLabels[i] = CreateText(slot.transform, $"Label_{i + 1}", names[i], 12, FontStyle.Bold, Color.white, new Vector2(4f, -5f), new Vector2(100f, 24f), TextAnchor.MiddleCenter);
            }

            // Bottom-Left Contextual Controls Bar
            var ctrlPanel = CreatePanel(canvasObj.transform, "ControlsPanel", new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(20f, 20f), new Vector2(640f, 30f), PanelBG);
            _controlsText = CreateText(ctrlPanel.transform, "ControlsText", "WASD: Move  |  Shift: Sprint  |  Space: Jump", 12, FontStyle.Normal, new Color(0.88f, 0.92f, 0.98f), new Vector2(12f, -4f), new Vector2(616f, 22f), TextAnchor.MiddleLeft);
        }

        private GameObject CreatePanel(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 anchoredPos, Vector2 size, Color color)
        {
            var obj = new GameObject(name);
            obj.transform.SetParent(parent, false);
            var rt = obj.AddComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.pivot = anchorMin;
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;
            var img = obj.AddComponent<Image>();
            img.color = color;
            return obj;
        }

        private Text CreateText(Transform parent, string name, string content, int fontSize, FontStyle style, Color color, Vector2 pos, Vector2 size, TextAnchor align)
        {
            var obj = new GameObject(name);
            obj.transform.SetParent(parent, false);
            var rt = obj.AddComponent<RectTransform>();
            rt.anchorMin = new Vector2(0f, 1f);
            rt.anchorMax = new Vector2(0f, 1f);
            rt.pivot = new Vector2(0f, 1f);
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            var txt = obj.AddComponent<Text>();
            txt.font = _uiFont;
            txt.text = content;
            txt.fontSize = fontSize;
            txt.fontStyle = style;
            txt.color = color;
            txt.alignment = align;
            txt.horizontalOverflow = HorizontalWrapMode.Overflow;
            return txt;
        }

        private Image CreateBar(Transform parent, string name, Vector2 pos, Vector2 size, Color fillColor)
        {
            var bg = CreatePanel(parent, name + "_BG", new Vector2(0f, 1f), new Vector2(0f, 1f), pos, size, new Color(0.15f, 0.18f, 0.24f, 0.95f));
            var fillObj = new GameObject(name + "_Fill");
            fillObj.transform.SetParent(bg.transform, false);
            var rt = fillObj.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            var img = fillObj.AddComponent<Image>();
            img.color = fillColor;
            img.type = Image.Type.Filled;
            img.fillMethod = Image.FillMethod.Horizontal;
            img.fillAmount = 1f;
            return img;
        }
    }
}
