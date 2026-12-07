// Phase061FaceLabInspectorHUD.cs — POWER UNKNOWN V0.6.1 (Phase 06.1A A8)
// CSVS IT Tech — Dedicated Facial Inspection Studio HUD for CharacterFaceLab.unity (F4).
// Supports Face Close-Up, Full-Body Front/Side/Rear cameras, Expression + Intensity slider,
// Blink preview, Eye Look-At direction controls, and Character switching.

using UnityEngine;
using UnityEngine.SceneManagement;
using CSVS.GodMode.Animation;
using CSVS.GodMode.Characters;
using CSVS.GodMode.Core;

namespace CSVS.GodMode.UI
{
    public class Phase061FaceLabInspectorHUD : MonoBehaviour
    {
        public enum CameraPreset { FaceCloseUp, FullBodyFront, SideView, RearView }

        private FacialExpressionController[] _exprs;
        private Transform[] _chars;
        private int _activeCharIndex = 1; // Default to Strength Hero Raj for immediate facial audit
        private CameraPreset _camPreset = CameraPreset.FaceCloseUp;
        private string _selectedExpression = "Neutral";
        private float _expressionIntensity = 1.0f;
        private float _eyeYaw = 0f;
        private float _eyePitch = 0f;
        private Transform _lookTarget;

        private static readonly string[] Expressions = {
            "Neutral", "Smile", "Frown", "Anger", "Surprise", "Concern", "Pain", "JawOpen",
            "Viseme_AA", "Viseme_EE", "Viseme_OO"
        };

        private void Start()
        {
            _exprs = FindObjectsByType<FacialExpressionController>(FindObjectsSortMode.None);
            var pcs = FindObjectsByType<CentralizedPlayerController>(FindObjectsSortMode.None);
            _chars = new Transform[pcs.Length];
            for (int i = 0; i < pcs.Length; i++)
                _chars[i] = pcs[i].transform;

            GameObject lt = new GameObject("FaceLab_LookTarget");
            _lookTarget = lt.transform;

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            ApplyCameraPreset();
        }

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Alpha1) && _chars != null && _chars.Length > 0) { _activeCharIndex = 0; ApplyCameraPreset(); }
            if (Input.GetKeyDown(KeyCode.Alpha2) && _chars != null && _chars.Length > 1) { _activeCharIndex = 1; ApplyCameraPreset(); }
            if (Input.GetKeyDown(KeyCode.Alpha3) && _chars != null && _chars.Length > 2) { _activeCharIndex = 2; ApplyCameraPreset(); }
            if (Input.GetKeyDown(KeyCode.F5)) SceneManager.LoadScene("Karaikadu_VisualSlice");
            if (Input.GetKeyDown(KeyCode.F6)) SceneManager.LoadScene("HumanSimulationLab");
            if (Input.GetKeyDown(KeyCode.F7)) SceneManager.LoadScene("PhysicsInteractionLab");

            UpdateLookTarget();
        }

        private void UpdateLookTarget()
        {
            if (_chars == null || _chars.Length == 0 || _lookTarget == null) return;
            int idx = Mathf.Clamp(_activeCharIndex, 0, _chars.Length - 1);
            Transform t = _chars[idx];
            if (t == null) return;

            Vector3 headPos = t.position + Vector3.up * 1.65f;
            Vector3 dir = Quaternion.Euler(_eyePitch, _eyeYaw, 0f) * t.forward;
            _lookTarget.position = headPos + dir * 2.0f;

            var expr = t.GetComponent<FacialExpressionController>();
            if (expr != null) expr.SetLookTarget(_lookTarget.position);
        }

        public void SelectCharacter(int index)
        {
            if (_chars == null || _chars.Length == 0) return;
            _activeCharIndex = Mathf.Clamp(index, 0, _chars.Length - 1);
            ApplyCameraPreset();
        }

        public void SetCameraPreset(CameraPreset preset)
        {
            _camPreset = preset;
            ApplyCameraPreset();
        }

        private void ApplyCameraPreset()
        {
            if (Camera.main == null || _chars == null || _chars.Length == 0) return;
            Transform t = _chars[Mathf.Clamp(_activeCharIndex, 0, _chars.Length - 1)];
            if (t == null) return;

            float headY = t.name.Contains("Raj") ? 1.82f : (t.name.Contains("Water") ? 1.54f : 1.66f);
            Vector3 focus = t.position + Vector3.up * headY;
            Vector3 camPos = focus + t.forward * 0.65f;

            switch (_camPreset)
            {
                case CameraPreset.FaceCloseUp:
                    camPos = focus + t.forward * 0.65f + Vector3.up * 0.02f;
                    break;
                case CameraPreset.FullBodyFront:
                    focus = t.position + Vector3.up * 1.0f;
                    camPos = focus + t.forward * 3.1f + Vector3.up * 0.15f;
                    break;
                case CameraPreset.SideView:
                    focus = t.position + Vector3.up * 1.05f;
                    camPos = focus + t.right * 2.8f + Vector3.up * 0.1f;
                    break;
                case CameraPreset.RearView:
                    focus = t.position + Vector3.up * 1.05f;
                    camPos = focus - t.forward * 2.9f + Vector3.up * 0.15f;
                    break;
            }

            Camera.main.transform.position = camPos;
            Camera.main.transform.LookAt(focus);
        }

        private void ApplyExpressionToActive()
        {
            if (_chars == null || _chars.Length == 0) return;
            Transform t = _chars[Mathf.Clamp(_activeCharIndex, 0, _chars.Length - 1)];
            var expr = t != null ? t.GetComponent<FacialExpressionController>() : null;
            if (expr != null)
            {
                if (System.Enum.TryParse<FacialExpression>(_selectedExpression, out var parsed))
                    expr.SetExpression(parsed, _expressionIntensity);
                else
                    expr.SetExpression(FacialExpression.Neutral, 0f);
            }
        }

        private void OnGUI()
        {
            GUI.Box(new Rect(12, 12, 340, 470), "PHASE 06.1A — CHARACTER FACE LAB (F4)");
            GUILayout.BeginArea(new Rect(22, 38, 320, 435));

            GUILayout.Label("Character Selection (Keys 1 / 2 / 3):");
            GUILayout.BeginHorizontal();
            if (_chars != null)
            {
                for (int i = 0; i < _chars.Length; i++)
                {
                    if (_chars[i] != null && GUILayout.Button(_chars[i].name.Replace("PF_", "")))
                        SelectCharacter(i);
                }
            }
            GUILayout.EndHorizontal();

            GUILayout.Space(6);
            GUILayout.Label("Camera View:");
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Face Close-Up")) SetCameraPreset(CameraPreset.FaceCloseUp);
            if (GUILayout.Button("Front Full")) SetCameraPreset(CameraPreset.FullBodyFront);
            GUILayout.EndHorizontal();
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Side View")) SetCameraPreset(CameraPreset.SideView);
            if (GUILayout.Button("Rear View")) SetCameraPreset(CameraPreset.RearView);
            GUILayout.EndHorizontal();

            GUILayout.Space(6);
            GUILayout.Label($"Expression: {_selectedExpression} ({_expressionIntensity:P0})");
            float newInt = GUILayout.HorizontalSlider(_expressionIntensity, 0f, 1f);
            if (Mathf.Abs(newInt - _expressionIntensity) > 0.001f)
            {
                _expressionIntensity = newInt;
                ApplyExpressionToActive();
            }

            int col = 0;
            foreach (var ex in Expressions)
            {
                if (col % 3 == 0) GUILayout.BeginHorizontal();
                if (GUILayout.Button(ex))
                {
                    _selectedExpression = ex;
                    ApplyExpressionToActive();
                }
                col++;
                if (col % 3 == 0) GUILayout.EndHorizontal();
            }
            if (col % 3 != 0) GUILayout.EndHorizontal();

            GUILayout.Space(6);
            if (GUILayout.Button("Trigger Blink Preview"))
            {
                if (_chars != null && _activeCharIndex < _chars.Length && _chars[_activeCharIndex] != null)
                {
                    var expr = _chars[_activeCharIndex].GetComponent<FacialExpressionController>();
                    if (expr != null) expr.TriggerBlink();
                }
            }

            GUILayout.Label($"Eye Look Yaw: {_eyeYaw:F0} deg");
            _eyeYaw = GUILayout.HorizontalSlider(_eyeYaw, -40f, 40f);
            GUILayout.Label($"Eye Look Pitch: {_eyePitch:F0} deg");
            _eyePitch = GUILayout.HorizontalSlider(_eyePitch, -25f, 25f);

            GUILayout.Space(8);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("[F5] Karaikadu")) SceneManager.LoadScene("Karaikadu_VisualSlice");
            if (GUILayout.Button("[F6] HumanLab")) SceneManager.LoadScene("HumanSimulationLab");
            if (GUILayout.Button("[F7] PhysLab")) SceneManager.LoadScene("PhysicsInteractionLab");
            GUILayout.EndHorizontal();

            GUILayout.EndArea();
        }
    }
}
