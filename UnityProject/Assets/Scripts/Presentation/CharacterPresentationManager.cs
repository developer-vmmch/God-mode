// CharacterPresentationManager.cs — POWER UNKNOWN V0.4.0 (Phase 03)
// CSVS IT Tech — Character Showcase, Orbit Camera, Lighting Toggle & Scale Verification

using UnityEngine;
using UnityEngine.InputSystem;

namespace CSVS.GodMode.Presentation
{
    public class CharacterPresentationManager : MonoBehaviour
    {
        [Header("Character Slots")]
        [SerializeField] private GameObject[] characterModels;
        [SerializeField] private string[] characterNames = {
            "Officer Lourduraj (Normal)",
            "Officer Lourduraj (Police Armor)",
            "Strength Hero Raj",
            "Water Girl",
            "Mehazode Design Placeholder"
        };

        [Header("Camera Inspection")]
        [SerializeField] private Transform cameraPivot;
        [SerializeField] private Camera inspectCamera;
        [SerializeField] private float orbitSpeed = 120f;
        [SerializeField] private float zoomSpeed = 2f;
        [SerializeField] private float currentDistance = 3.0f;
        [SerializeField] private float minDistance = 0.9f;
        [SerializeField] private float maxDistance = 6.0f;

        [Header("Lighting Modes")]
        [SerializeField] private Light directionalSunLight;
        [SerializeField] private bool isEveningLighting = false;

        private int _currentIndex = 0;
        private float _yaw = 180f;
        private float _pitch = 10f;
        private Vector3 _focusOffset = new Vector3(0f, 1.0f, 0f);

        private void Start()
        {
            SelectCharacter(0);
            ApplyLightingMode(false);
        }

        private void Update()
        {
            HandleKeyboardShortcuts();
            HandleCameraOrbit();
        }

        private void HandleKeyboardShortcuts()
        {
            var kb = Keyboard.current;
            if (kb == null) return;

            if (kb.digit1Key.wasPressedThisFrame) SelectCharacter(0);
            if (kb.digit2Key.wasPressedThisFrame) SelectCharacter(1);
            if (kb.digit3Key.wasPressedThisFrame) SelectCharacter(2);
            if (kb.digit4Key.wasPressedThisFrame) SelectCharacter(3);
            if (kb.digit5Key.wasPressedThisFrame) SelectCharacter(4);

            // Standard Views
            if (kb.f1Key.wasPressedThisFrame) SetPresetView(180f, 5f, 3.0f, 1.0f);   // Front
            if (kb.f2Key.wasPressedThisFrame) SetPresetView(90f, 5f, 3.0f, 1.0f);    // Side
            if (kb.f3Key.wasPressedThisFrame) SetPresetView(0f, 5f, 3.0f, 1.0f);     // Back
            if (kb.f4Key.wasPressedThisFrame) SetPresetView(180f, 2f, 1.15f, 1.55f); // Close-up

            // Lighting Toggle
            if (kb.lKey.wasPressedThisFrame)
            {
                isEveningLighting = !isEveningLighting;
                ApplyLightingMode(isEveningLighting);
            }
        }

        private void HandleCameraOrbit()
        {
            if (inspectCamera == null || cameraPivot == null) return;

            var mouse = Mouse.current;
            if (mouse != null)
            {
                if (mouse.leftButton.isPressed)
                {
                    Vector2 delta = mouse.delta.ReadValue();
                    _yaw += delta.x * orbitSpeed * Time.deltaTime * 0.1f;
                    _pitch = Mathf.Clamp(_pitch - delta.y * orbitSpeed * Time.deltaTime * 0.1f, -35f, 75f);
                }

                float scroll = mouse.scroll.ReadValue().y;
                if (Mathf.Abs(scroll) > 0.01f)
                {
                    currentDistance = Mathf.Clamp(currentDistance - scroll * zoomSpeed * 0.01f, minDistance, maxDistance);
                }
            }

            Quaternion rot = Quaternion.Euler(_pitch, _yaw, 0f);
            Vector3 targetPos = cameraPivot.position + _focusOffset;
            inspectCamera.transform.position = targetPos - (rot * Vector3.forward * currentDistance);
            inspectCamera.transform.LookAt(targetPos);
        }

        public void SelectCharacter(int index)
        {
            if (characterModels == null || characterModels.Length == 0) return;
            _currentIndex = Mathf.Clamp(index, 0, characterModels.Length - 1);

            for (int i = 0; i < characterModels.Length; i++)
            {
                if (characterModels[i] != null)
                    characterModels[i].SetActive(i == _currentIndex);
            }

            // Adjust framing for Mehazode placeholder scale
            if (_currentIndex == 4)
            {
                SetPresetView(160f, 12f, 10.0f, 3.5f);
                maxDistance = 20.0f;
            }
            else
            {
                SetPresetView(180f, 8f, 3.0f, 1.0f);
                maxDistance = 6.0f;
            }
        }

        public void SetPresetView(float yaw, float pitch, float dist, float heightOffset)
        {
            _yaw = yaw;
            _pitch = pitch;
            currentDistance = dist;
            _focusOffset = new Vector3(0f, heightOffset, 0f);
        }

        public void ApplyLightingMode(bool evening)
        {
            if (directionalSunLight == null) return;

            if (evening)
            {
                directionalSunLight.color = new Color(1.0f, 0.58f, 0.35f); // Warm coastal sunset
                directionalSunLight.intensity = 1.8f;
                directionalSunLight.transform.rotation = Quaternion.Euler(18f, -45f, 0f);
                RenderSettings.ambientLight = new Color(0.20f, 0.25f, 0.38f);
            }
            else
            {
                directionalSunLight.color = new Color(1.0f, 0.96f, 0.90f); // Neutral daylight
                directionalSunLight.intensity = 2.4f;
                directionalSunLight.transform.rotation = Quaternion.Euler(50f, -35f, 0f);
                RenderSettings.ambientLight = new Color(0.55f, 0.58f, 0.64f);
            }
        }
    }
}
