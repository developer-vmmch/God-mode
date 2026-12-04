// CinematicManager.cs — POWER UNKNOWN V0.4.0 (Phase 02)
// CSVS IT Tech — Zero-Cost Comic & AI Cutscene Playback Architecture
// Manages video playback, Tamil dialogue subtitles, input locking, and skip functionality.

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;
using CSVS.GodMode.Core;

namespace CSVS.GodMode.Cinematics
{
    [System.Serializable]
    public struct SubtitleLine
    {
        public float timeStamp;
        public float duration;
        [TextArea(2, 4)]
        public string textTamil;
        [TextArea(2, 4)]
        public string textEnglish;
    }

    [System.Serializable]
    public class CutsceneSequence
    {
        public string sequenceID;
        public VideoClip videoClip;
        public string videoUrlOrRelativePath; // For streaming assets or local files
        public List<SubtitleLine> subtitles = new List<SubtitleLine>();
        public bool allowSkip = true;
        public float minWatchTimeBeforeSkip = 1.0f;
    }

    public class CinematicManager : MonoBehaviour
    {
        public static CinematicManager Instance { get; private set; }

        [Header("Components")]
        [SerializeField] private VideoPlayer videoPlayer;
        [SerializeField] private CanvasGroup cinematicCanvasGroup;
        [SerializeField] private TMPro.TextMeshProUGUI subtitleTextUI;
        [SerializeField] private TMPro.TextMeshProUGUI skipPromptUI;

        [Header("Configuration")]
        [SerializeField] private bool preferTamilSubtitles = true;
        [SerializeField] private float fadeDuration = 0.5f;

        private CutsceneSequence _currentCutscene;
        private Action _onCompleteCallback;
        private Coroutine _subtitleCoroutine;
        private float _playbackStartTime;
        private bool _isPlaying;

        public bool IsPlaying => _isPlaying;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            EnsureComponents();
        }

        private void EnsureComponents()
        {
            if (videoPlayer == null)
            {
                videoPlayer = GetComponent<VideoPlayer>();
                if (videoPlayer == null)
                    videoPlayer = gameObject.AddComponent<VideoPlayer>();
            }

            videoPlayer.playOnAwake = false;
            videoPlayer.renderMode = VideoRenderMode.CameraNearPlane;
            videoPlayer.loopPointReached += OnVideoFinished;
            videoPlayer.errorReceived += OnVideoError;

            if (cinematicCanvasGroup != null)
            {
                cinematicCanvasGroup.alpha = 0f;
                cinematicCanvasGroup.blocksRaycasts = false;
                cinematicCanvasGroup.interactable = false;
            }
        }

        private void Update()
        {
            if (!_isPlaying || _currentCutscene == null) return;

            // Handle Skip Input
            if (_currentCutscene.allowSkip && (Time.unscaledTime - _playbackStartTime) >= _currentCutscene.minWatchTimeBeforeSkip)
            {
                if (skipPromptUI != null && !skipPromptUI.gameObject.activeSelf)
                    skipPromptUI.gameObject.SetActive(true);

                // Space or Return or Gamepad South/Start skips
                bool skipTriggered = UnityEngine.InputSystem.Keyboard.current != null &&
                    (UnityEngine.InputSystem.Keyboard.current.spaceKey.wasPressedThisFrame ||
                     UnityEngine.InputSystem.Keyboard.current.enterKey.wasPressedThisFrame ||
                     UnityEngine.InputSystem.Keyboard.current.escapeKey.wasPressedThisFrame);

                if (!skipTriggered && UnityEngine.InputSystem.Gamepad.current != null)
                {
                    skipTriggered = UnityEngine.InputSystem.Gamepad.current.buttonSouth.wasPressedThisFrame ||
                                    UnityEngine.InputSystem.Gamepad.current.startButton.wasPressedThisFrame;
                }

                if (skipTriggered)
                {
                    Debug.Log($"[CinematicManager] Cutscene skipped by player: {_currentCutscene.sequenceID}");
                    StopAndCleanup();
                }
            }
        }

        public void PlayCutscene(CutsceneSequence cutscene, Action onComplete = null)
        {
            if (cutscene == null)
            {
                Debug.LogWarning("[CinematicManager] Attempted to play null cutscene sequence.");
                onComplete?.Invoke();
                return;
            }

            _currentCutscene = cutscene;
            _onCompleteCallback = onComplete;
            _playbackStartTime = Time.unscaledTime;
            _isPlaying = true;

            // Lock Input to Cutscene Context
            GameInputManager.CurrentContext = InputContext.Cutscene;

            StartCoroutine(PlayRoutine(cutscene));
        }

        private IEnumerator PlayRoutine(CutsceneSequence cutscene)
        {
            // Fade UI In
            if (cinematicCanvasGroup != null)
            {
                float t = 0;
                while (t < fadeDuration)
                {
                    t += Time.unscaledDeltaTime;
                    cinematicCanvasGroup.alpha = Mathf.Lerp(0f, 1f, t / fadeDuration);
                    yield return null;
                }
                cinematicCanvasGroup.alpha = 1f;
            }

            // Configure video
            bool videoReady = false;
            if (cutscene.videoClip != null)
            {
                videoPlayer.source = VideoSource.VideoClip;
                videoPlayer.clip = cutscene.videoClip;
                videoReady = true;
            }
            else if (!string.IsNullOrEmpty(cutscene.videoUrlOrRelativePath))
            {
                videoPlayer.source = VideoSource.Url;
                string fullPath = cutscene.videoUrlOrRelativePath;
                if (!fullPath.Contains("://") && !System.IO.Path.IsPathRooted(fullPath))
                {
                    fullPath = System.IO.Path.Combine(Application.streamingAssetsPath, fullPath);
                }

                if (System.IO.File.Exists(fullPath) || fullPath.Contains("://"))
                {
                    videoPlayer.url = fullPath;
                    videoReady = true;
                }
            }

            if (videoReady)
            {
                videoPlayer.Prepare();
                while (!videoPlayer.isPrepared)
                    yield return null;

                videoPlayer.Play();
            }
            else
            {
                Debug.Log($"[CinematicManager] No video media found for '{cutscene.sequenceID}'. Running subtitle/timeline fallback.");
            }

            // Start subtitle tracking coroutine
            if (_subtitleCoroutine != null) StopCoroutine(_subtitleCoroutine);
            _subtitleCoroutine = StartCoroutine(SubtitleRoutine(cutscene));

            // If no video was loaded, wait based on subtitle duration or default 5s
            if (!videoReady)
            {
                float totalFallbackDuration = 5.0f;
                if (cutscene.subtitles != null && cutscene.subtitles.Count > 0)
                {
                    var last = cutscene.subtitles[cutscene.subtitles.Count - 1];
                    totalFallbackDuration = Mathf.Max(totalFallbackDuration, last.timeStamp + last.duration + 0.5f);
                }
                yield return new WaitForSecondsRealtime(totalFallbackDuration);
                StopAndCleanup();
            }
        }

        private IEnumerator SubtitleRoutine(CutsceneSequence cutscene)
        {
            if (cutscene.subtitles == null || cutscene.subtitles.Count == 0 || subtitleTextUI == null)
                yield break;

            subtitleTextUI.text = "";
            subtitleTextUI.gameObject.SetActive(true);

            float elapsed = 0f;
            int currentSubIndex = 0;

            while (_isPlaying && currentSubIndex < cutscene.subtitles.Count)
            {
                elapsed = Time.unscaledTime - _playbackStartTime;
                var currentSub = cutscene.subtitles[currentSubIndex];

                if (elapsed >= currentSub.timeStamp && elapsed <= (currentSub.timeStamp + currentSub.duration))
                {
                    string text = preferTamilSubtitles && !string.IsNullOrEmpty(currentSub.textTamil)
                        ? $"{currentSub.textTamil}\n<size=70%><color=#B0BEC5>{currentSub.textEnglish}</color></size>"
                        : currentSub.textEnglish;
                    subtitleTextUI.text = text;
                }
                else if (elapsed > (currentSub.timeStamp + currentSub.duration))
                {
                    subtitleTextUI.text = "";
                    currentSubIndex++;
                }

                yield return null;
            }

            if (subtitleTextUI != null)
                subtitleTextUI.text = "";
        }

        private void OnVideoFinished(VideoPlayer source)
        {
            Debug.Log($"[CinematicManager] Video completed: {_currentCutscene?.sequenceID}");
            StopAndCleanup();
        }

        private void OnVideoError(VideoPlayer source, string message)
        {
            Debug.LogError($"[CinematicManager] Video Error: {message}. Falling back gracefully.");
            StopAndCleanup();
        }

        private void StopAndCleanup()
        {
            if (!_isPlaying) return;
            _isPlaying = false;

            if (_subtitleCoroutine != null)
            {
                StopCoroutine(_subtitleCoroutine);
                _subtitleCoroutine = null;
            }

            if (videoPlayer != null && videoPlayer.isPlaying)
            {
                videoPlayer.Stop();
            }

            if (subtitleTextUI != null)
            {
                subtitleTextUI.text = "";
                subtitleTextUI.gameObject.SetActive(false);
            }

            if (skipPromptUI != null)
            {
                skipPromptUI.gameObject.SetActive(false);
            }

            StartCoroutine(FadeOutRoutine());
        }

        private IEnumerator FadeOutRoutine()
        {
            if (cinematicCanvasGroup != null)
            {
                float t = 0;
                while (t < fadeDuration)
                {
                    t += Time.unscaledDeltaTime;
                    cinematicCanvasGroup.alpha = Mathf.Lerp(1f, 0f, t / fadeDuration);
                    yield return null;
                }
                cinematicCanvasGroup.alpha = 0f;
            }

            // Wait one frame so skip input (Space/Enter) cannot bleed into gameplay jump/attack
            yield return null;

            // Restore Input Context
            GameInputManager.CurrentContext = InputContext.Gameplay;

            Action cb = _onCompleteCallback;
            _currentCutscene = null;
            _onCompleteCallback = null;

            cb?.Invoke();
        }

        private void OnDestroy()
        {
            if (videoPlayer != null)
            {
                videoPlayer.loopPointReached -= OnVideoFinished;
                videoPlayer.errorReceived -= OnVideoError;
            }
        }
    }
}
