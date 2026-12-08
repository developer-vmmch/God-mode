// KevinAISystem.cs — POWER UNKNOWN V0.5F
// CSVS IT Tech — Local Offline Tactical AI Assistant for Officer Lourduraj, VMM-112 & Mehazode PZ-01
// Supports bilingual English + Tamil dialogue/subtitles, speaker ID, interruption, and status alerts.

using System.Collections.Generic;
using UnityEngine;

namespace CSVS.GodMode.Core
{
    public enum KevinAlertLevel { Info, Tactical, Warning }

    public class KevinAISystem : MonoBehaviour
    {
        public static KevinAISystem Instance { get; private set; }

        public string ActiveEnglishLine { get; private set; } = string.Empty;
        public string ActiveTamilLine { get; private set; } = string.Empty;
        public KevinAlertLevel ActiveLevel { get; private set; } = KevinAlertLevel.Info;
        public bool HasActiveMessage => _displayTimer > 0f;
        public int TotalMessagesDelivered { get; private set; }

        private float _displayTimer = 0f;
        private readonly Queue<(string en, string ta, KevinAlertLevel lvl, float dur)> _queue =
            new Queue<(string, string, KevinAlertLevel, float)>();

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        private void Start()
        {
            Notify(
                "Kevin AI online. All Karaikadu tactical channels nominal.",
                "கெவின் AI தயார். காரைக்காடு தந்திரோபாய அமைப்புகள் இயங்குகின்றன.",
                KevinAlertLevel.Info, 4.0f);
        }

        private void Update()
        {
            if (_displayTimer > 0f)
            {
                _displayTimer -= Time.unscaledDeltaTime;
                if (_displayTimer <= 0f && _queue.Count > 0)
                    DequeueNext();
            }
            else if (_queue.Count > 0)
            {
                DequeueNext();
            }
        }

        public void Notify(string english, string tamil, KevinAlertLevel level = KevinAlertLevel.Info, float duration = 3.5f, bool interrupt = false)
        {
            if (interrupt)
            {
                _queue.Clear();
                ShowImmediate(english, tamil, level, duration);
                return;
            }

            if (_displayTimer <= 0f)
                ShowImmediate(english, tamil, level, duration);
            else
                _queue.Enqueue((english, tamil, level, duration));
        }

        private void DequeueNext()
        {
            var next = _queue.Dequeue();
            ShowImmediate(next.en, next.ta, next.lvl, next.dur);
        }

        private void ShowImmediate(string en, string ta, KevinAlertLevel lvl, float dur)
        {
            ActiveEnglishLine = en;
            ActiveTamilLine = ta;
            ActiveLevel = lvl;
            _displayTimer = dur;
            TotalMessagesDelivered++;
        }

        private void OnGUI()
        {
            if (!HasActiveMessage) return;
            Color prev = GUI.color;
            GUI.color = ActiveLevel == KevinAlertLevel.Warning ? new Color(1f, 0.7f, 0.3f) : new Color(0.75f, 0.95f, 1f);
            GUI.Box(new Rect(18f, Screen.height - 132f, 540f, 64f),
                $"[KEVIN AI] {ActiveEnglishLine}\n{ActiveTamilLine}");
            GUI.color = prev;
        }
    }
}
