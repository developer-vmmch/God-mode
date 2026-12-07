// FacialExpressionController.cs — POWER UNKNOWN V0.6.0 (Phase 06C)
// CSVS IT Tech — Facial Blendshapes, Natural Blinking, Head/Eye Look-At & Viseme Lip-Sync Sequencer

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace CSVS.GodMode.Animation
{
    public enum FacialExpression
    {
        Neutral,
        Smile,
        Frown,
        Anger,
        Surprise,
        Concern,
        Concentration,
        Pain,
        Determination
    }

    public class FacialExpressionController : MonoBehaviour
    {
        [Header("Blink & Look-At")]
        [SerializeField] private bool autoBlink = true;
        [SerializeField] private float minBlinkInterval = 2.8f;
        [SerializeField] private float maxBlinkInterval = 5.4f;
        [SerializeField] private float expressionBlendSpeed = 8f;

        public FacialExpression CurrentExpression { get; private set; } = FacialExpression.Neutral;
        public float CurrentIntensity { get; private set; } = 0f;
        public int DiscoveredBlendShapeCount { get; private set; } = 0;
        public bool IsBlinking { get; private set; } = false;
        public bool HasLookTarget { get; private set; } = false;
        public Vector3 LookTargetPosition { get; private set; } = Vector3.zero;

        private SkinnedMeshRenderer _faceRenderer;
        private Animator _animator;
        private readonly Dictionary<string, int> _shapeIndices = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, float> _currentWeights = new Dictionary<string, float>();
        private float _blinkTimer = 2.0f;
        private float _blinkLeftWeight = 0f;
        private float _blinkRightWeight = 0f;
        private float _jawWeight = 0f;
        private float _aaWeight = 0f;
        private float _eeWeight = 0f;
        private float _ooWeight = 0f;
        private Coroutine _visemeRoutine;

        private static readonly string[] ExpressionKeys = { "Smile", "Frown", "Anger", "Surprise", "Concern", "Pain" };

        private void Awake()
        {
            _animator = GetComponent<Animator>();
            DiscoverFaceRenderer();
            _blinkTimer = UnityEngine.Random.Range(minBlinkInterval, maxBlinkInterval);
        }

        public void DiscoverFaceRenderer()
        {
            _shapeIndices.Clear();
            DiscoveredBlendShapeCount = 0;
            foreach (var smr in GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                if (smr.sharedMesh != null && smr.sharedMesh.blendShapeCount > 0)
                {
                    _faceRenderer = smr;
                    DiscoveredBlendShapeCount = smr.sharedMesh.blendShapeCount;
                    for (int i = 0; i < DiscoveredBlendShapeCount; i++)
                    {
                        string name = smr.sharedMesh.GetBlendShapeName(i);
                        _shapeIndices[name] = i;
                        if (!_currentWeights.ContainsKey(name))
                            _currentWeights[name] = 0f;
                    }
                    break;
                }
            }
        }

        public int GetBlendShapeIndex(string shapeName)
        {
            return _shapeIndices.TryGetValue(shapeName, out int idx) ? idx : -1;
        }

        public float GetBlendShapeWeight(string shapeName)
        {
            if (_faceRenderer == null) return 0f;
            int idx = GetBlendShapeIndex(shapeName);
            return idx >= 0 ? _faceRenderer.GetBlendShapeWeight(idx) : 0f;
        }

        public void SetExpression(FacialExpression expr, float intensity = 1.0f)
        {
            CurrentExpression = expr;
            CurrentIntensity = Mathf.Clamp01(intensity);
        }

        public void ResetToNeutral()
        {
            CurrentExpression = FacialExpression.Neutral;
            CurrentIntensity = 0f;
            _jawWeight = _aaWeight = _eeWeight = _ooWeight = 0f;
            HasLookTarget = false;
        }

        public void TriggerBlink(bool left = true, bool right = true)
        {
            if (!gameObject.activeInHierarchy) return;
            StartCoroutine(BlinkRoutine(left, right));
        }

        public void SetLookTarget(Vector3 worldPos)
        {
            LookTargetPosition = worldPos;
            HasLookTarget = true;
        }

        public void ClearLookTarget()
        {
            HasLookTarget = false;
        }

        public void PlayVisemeSequence(string[] visemes, float stepDuration = 0.14f)
        {
            if (_visemeRoutine != null) StopCoroutine(_visemeRoutine);
            if (gameObject.activeInHierarchy && visemes != null && visemes.Length > 0)
                _visemeRoutine = StartCoroutine(VisemeRoutine(visemes, stepDuration));
        }

        private IEnumerator BlinkRoutine(bool left, bool right)
        {
            IsBlinking = true;
            float t = 0f;
            while (t < 0.08f)
            {
                t += Time.deltaTime;
                float w = Mathf.Lerp(0f, 100f, t / 0.08f);
                if (left) _blinkLeftWeight = w;
                if (right) _blinkRightWeight = w;
                yield return null;
            }
            t = 0f;
            while (t < 0.10f)
            {
                t += Time.deltaTime;
                float w = Mathf.Lerp(100f, 0f, t / 0.10f);
                if (left) _blinkLeftWeight = w;
                if (right) _blinkRightWeight = w;
                yield return null;
            }
            _blinkLeftWeight = 0f;
            _blinkRightWeight = 0f;
            IsBlinking = false;
        }

        private IEnumerator VisemeRoutine(string[] visemes, float stepDuration)
        {
            foreach (var v in visemes)
            {
                _jawWeight = v == "JawOpen" ? 70f : 25f;
                _aaWeight  = v == "Viseme_AA" ? 85f : 0f;
                _eeWeight  = v == "Viseme_EE" ? 85f : 0f;
                _ooWeight  = v == "Viseme_OO" ? 85f : 0f;
                yield return new WaitForSeconds(stepDuration);
            }
            _jawWeight = _aaWeight = _eeWeight = _ooWeight = 0f;
            _visemeRoutine = null;
        }

        private void Update()
        {
            if (_faceRenderer == null) return;

            if (autoBlink && !IsBlinking)
            {
                _blinkTimer -= Time.deltaTime;
                if (_blinkTimer <= 0f)
                {
                    _blinkTimer = UnityEngine.Random.Range(minBlinkInterval, maxBlinkInterval);
                    TriggerBlink(true, true);
                }
            }

            // Smooth mutually exclusive expression blending
            string targetKey = CurrentExpression switch
            {
                FacialExpression.Smile         => "Smile",
                FacialExpression.Frown         => "Frown",
                FacialExpression.Anger         => "Anger",
                FacialExpression.Surprise      => "Surprise",
                FacialExpression.Concern       => "Concern",
                FacialExpression.Pain          => "Pain",
                FacialExpression.Determination => "Anger",
                FacialExpression.Concentration => "Concern",
                _                              => null
            };

            float targetPct = CurrentExpression == FacialExpression.Determination ? CurrentIntensity * 45f :
                              CurrentExpression == FacialExpression.Concentration ? CurrentIntensity * 40f :
                              CurrentIntensity * 100f;

            foreach (var key in ExpressionKeys)
            {
                float goal = (key == targetKey) ? targetPct : 0f;
                float cur = _currentWeights.TryGetValue(key, out float val) ? val : 0f;
                cur = Mathf.MoveTowards(cur, goal, expressionBlendSpeed * 100f * Time.deltaTime);
                _currentWeights[key] = cur;
                ApplyShapeWeight(key, cur);
            }

            ApplyShapeWeight("Blink_L", _blinkLeftWeight);
            ApplyShapeWeight("Blink_R", _blinkRightWeight);
            ApplyShapeWeight("JawOpen", _jawWeight);
            ApplyShapeWeight("Viseme_AA", _aaWeight);
            ApplyShapeWeight("Viseme_EE", _eeWeight);
            ApplyShapeWeight("Viseme_OO", _ooWeight);
        }

        private void ApplyShapeWeight(string key, float weight)
        {
            int idx = GetBlendShapeIndex(key);
            if (idx >= 0)
                _faceRenderer.SetBlendShapeWeight(idx, Mathf.Clamp(weight, 0f, 100f));
        }

        private void OnAnimatorIK(int layerIndex)
        {
            if (_animator == null || !HasLookTarget) return;
            _animator.SetLookAtWeight(0.85f, 0.25f, 0.85f, 1.0f, 0.5f);
            _animator.SetLookAtPosition(LookTargetPosition);
        }
    }
}
