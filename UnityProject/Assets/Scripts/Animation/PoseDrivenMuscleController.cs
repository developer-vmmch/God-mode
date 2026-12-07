// PoseDrivenMuscleController.cs — POWER UNKNOWN V0.6.0 (Phase 06E)
// CSVS IT Tech — Affordable Pose-Driven Muscle Flex Blendshape Controller

using UnityEngine;
using CSVS.GodMode.Characters;

namespace CSVS.GodMode.Animation
{
    public class PoseDrivenMuscleController : MonoBehaviour
    {
        [SerializeField] private float flexBlendSpeed = 6f;

        private FacialExpressionController _expr;
        private CentralizedPlayerController _pc;
        private Animator _animator;
        private float _currentFlex = 0f;

        private void Awake()
        {
            _expr = GetComponent<FacialExpressionController>();
            _pc = GetComponent<CentralizedPlayerController>();
            _animator = GetComponent<Animator>();
        }

        private void Update()
        {
            if (_expr == null) return;
            int idx = _expr.GetBlendShapeIndex("Muscle_Flex");
            if (idx < 0) return;

            float targetFlex = 0f;
            if (_pc != null && _pc.IsSprinting) targetFlex = 55f;
            if (_animator != null && _animator.GetInteger(CharacterAnimationController.HashCombatState) > 0)
                targetFlex = 100f;

            _currentFlex = Mathf.MoveTowards(_currentFlex, targetFlex, flexBlendSpeed * 100f * Time.deltaTime);
            var smr = GetComponentInChildren<SkinnedMeshRenderer>();
            if (smr != null && idx < smr.sharedMesh.blendShapeCount)
                smr.SetBlendShapeWeight(idx, _currentFlex);
        }
    }
}
