// CharacterSelectionWheel.cs — POWER UNKNOWN
// Section 10: Original Three-Hero Radial Selection Wheel inspired by GTA V usability.
// Hold Left Alt to open, highlight slice via mouse or right stick, release to switch.

using System;
using UnityEngine;
using CSVS.GodMode.Core;
using CSVS.GodMode.Characters;

namespace CSVS.GodMode.UI
{
    public class CharacterSelectionWheel : MonoBehaviour
    {
        [Header("Wheel UI Settings")]
        [SerializeField] private bool isOpen = false;
        [SerializeField] private float slowMotionTimeScale = 0.2f;
        [SerializeField] private int highlightedSlot = 0; // 0: Officer, 1: Raj, 2: Water Girl

        public bool IsOpen => isOpen;
        public int HighlightedSlot => highlightedSlot;

        private float _defaultFixedDeltaTime = 0.02f;

        private void Awake()
        {
            _defaultFixedDeltaTime = Time.fixedDeltaTime > 0f ? Time.fixedDeltaTime : 0.02f;
        }

        private void Update()
        {
            // Open on Left Alt press
            if (GameInputManager.WasCharacterWheelOpened && !GameInputManager.IsInputLocked)
            {
                OpenWheel();
            }

            // Cancel on Pause/Escape while wheel is open
            if (isOpen && GameInputManager.WasPauseTriggered)
            {
                CancelWheel();
                return;
            }

            // Close on Left Alt release
            if (GameInputManager.WasCharacterWheelClosed && isOpen)
            {
                CloseAndConfirmSwitch();
            }

            if (isOpen)
            {
                ProcessRadialSelection();
            }
        }

        private void OpenWheel()
        {
            isOpen = true;
            GameInputManager.CurrentContext = InputContext.CharacterWheel;
            Time.timeScale = slowMotionTimeScale;
            Time.fixedDeltaTime = _defaultFixedDeltaTime * slowMotionTimeScale;

            if (CharacterSwitchManager.Instance != null)
            {
                highlightedSlot = (int)CharacterSwitchManager.Instance.ActiveCharacterID;
            }
        }

        private void CloseAndConfirmSwitch()
        {
            RestoreTimeAndContext();

            if (CharacterSwitchManager.Instance != null)
            {
                PlayableCharacterID targetID = (PlayableCharacterID)highlightedSlot;
                CharacterSwitchManager.Instance.RequestSwitch(targetID);
            }
        }

        public void CancelWheel()
        {
            if (!isOpen) return;
            RestoreTimeAndContext();
        }

        private void RestoreTimeAndContext()
        {
            isOpen = false;
            Time.timeScale = 1.0f;
            Time.fixedDeltaTime = _defaultFixedDeltaTime;
            if (GameInputManager.CurrentContext == InputContext.CharacterWheel)
            {
                GameInputManager.CurrentContext = InputContext.Gameplay;
            }
        }

        private void OnDisable()
        {
            if (isOpen) RestoreTimeAndContext();
        }

        private void OnApplicationPause(bool pauseStatus)
        {
            if (pauseStatus && isOpen) CancelWheel();
        }

        private void ProcessRadialSelection()
        {
            Vector2 dir = GameInputManager.WheelSelectionVector;
            if (dir.sqrMagnitude > 0.05f)
            {
                // Calculate angle: 0° is Right, 90° is Up, 180° is Left, 270° is Down
                float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
                if (angle < 0) angle += 360f;

                // 3 Slices (120° each):
                // Slot 0 (Officer Lourduraj): Left (90° to 210°)
                // Slot 1 (Strength Hero Raj): Up/Right (330° to 90°)
                // Slot 2 (Water Girl): Down/Right (210° to 330°)
                if (angle >= 90f && angle < 210f)
                    highlightedSlot = 0; // Officer Lourduraj
                else if (angle >= 330f || angle < 90f)
                    highlightedSlot = 1; // Strength Hero Raj
                else
                    highlightedSlot = 2; // Water Girl
            }
        }

        private void OnGUI()
        {
            if (!isOpen) return;

            // Draw radial selection overlay
            float centerX = Screen.width * 0.5f;
            float centerY = Screen.height * 0.5f;

            GUIStyle titleStyle = new GUIStyle(GUI.skin.box);
            titleStyle.fontSize = 16;
            titleStyle.fontStyle = FontStyle.Bold;
            titleStyle.normal.textColor = Color.white;
            titleStyle.alignment = TextAnchor.MiddleCenter;

            GUI.Box(new Rect(centerX - 180, centerY - 160, 360, 40), "SELECT CHARACTER [HOLD ALT]", titleStyle);

            string[] names = new string[] { "OFFICER LOURDURAJ", "STRENGTH HERO RAJ", "WATER GIRL" };
            string[] subtitles = new string[] { "Guardian & Mehazode", "The Iron Titan", "Elemental Tempest" };
            Color[] colors = new Color[] { new Color(0.1f, 0.5f, 1f), new Color(1f, 0.8f, 0.1f), new Color(0f, 0.9f, 1f) };

            // Draw 3 character cards
            Vector2[] cardPositions = new Vector2[]
            {
                new Vector2(centerX - 240, centerY - 40), // Left: Officer
                new Vector2(centerX + 60, centerY - 100), // Top Right: Raj
                new Vector2(centerX + 60, centerY + 20)   // Bottom Right: Water Girl
            };

            for (int i = 0; i < 3; i++)
            {
                bool isSelected = (i == highlightedSlot);
                GUIStyle cardStyle = new GUIStyle(GUI.skin.box);
                cardStyle.normal.textColor = isSelected ? Color.white : Color.gray;
                cardStyle.fontSize = 13;
                cardStyle.fontStyle = isSelected ? FontStyle.Bold : FontStyle.Normal;

                if (isSelected)
                {
                    GUI.color = colors[i];
                }
                else
                {
                    GUI.color = new Color(0.25f, 0.25f, 0.25f, 0.85f);
                }

                Rect cardRect = new Rect(cardPositions[i].x, cardPositions[i].y, 180, 80);
                GUI.Box(cardRect, "");
                GUI.color = Color.white;

                var state = CharacterSwitchManager.Instance?.GetRuntimeState((PlayableCharacterID)i);
                float hpPercent = state != null ? (state.CurrentHealth / state.MaxHealth) * 100f : 100f;
                float enPercent = state != null ? (state.CurrentEnergy / state.MaxEnergy) * 100f : 100f;

                GUI.Label(new Rect(cardRect.x + 8, cardRect.y + 6, 164, 20), $"[{i + 1}] {names[i]}", cardStyle);
                GUI.Label(new Rect(cardRect.x + 8, cardRect.y + 26, 164, 18), subtitles[i]);
                GUI.Label(new Rect(cardRect.x + 8, cardRect.y + 44, 164, 18), $"HP: {hpPercent:F0}%  EN: {enPercent:F0}%");
                if (isSelected)
                {
                    GUI.Label(new Rect(cardRect.x + 8, cardRect.y + 60, 164, 18), "▶ ACTIVE SELECTION", cardStyle);
                }
            }
        }
    }
}
