// PoseDrivenMuscleController.cs — POWER UNKNOWN V0.6.1 (Phase 06.1B B4)
// CSVS IT Tech — Multi-Region Pose-Driven Muscle Tension (Arms/Deltoids + Chest/Torso)

using UnityEngine;
using CSVS.GodMode.Characters;

namespace CSVS.GodMode.Animation
{
    public class PoseDrivenMuscleController : MonoBehaviour
    {
        [SerializeField] private float flexBlendSpeed = 6f;

        public float CurrentArmFlex { get; private set; }
        public float CurrentChestFlex { get; private set; }

        private FacialExpressionController _expr;
        private CentralizedPlayerController _pc;
        private Animator _animator;
        private SkinnedMeshRenderer _bodySmr;

        private void Awake()
        {
            _expr = GetComponent<FacialExpressionController>();
            _pc = GetComponent<CentralizedPlayerController>();
            _animator = GetComponent<Animator>();
            foreach (var smr in GetComponentsInChildren<SkinnedMeshRenderer>(true))
            {
                if (smr.sharedMesh != null && smr.sharedMesh.blendShapeCount > 0)
                {
                    _bodySmr = smr;
                    break;
                }
            }
        }

        private void Update()
        {
            if (_expr == null || _bodySmr == null || _bodySmr.sharedMesh == null) return;

            bool isRaj = _pc != null && _pc.CharacterID == PlayableCharacterID.StrengthHeroRaj;
            bool sprinting = _pc != null && _pc.IsSprinting;
            int combatState = _animator != null ? _animator.GetInteger(CharacterAnimationController.HashCombatState) : 0;

            float targetArm = 0f;
            float targetChest = 0f;

            if (sprinting)
            {
                targetArm = isRaj ? 65f : 35f;
                targetChest = isRaj ? 55f : 30f;
            }
            if (combatState > 0)
            {
                targetArm = 100f;
                targetChest = isRaj ? 95f : 65f;
            }

            CurrentArmFlex = Mathf.MoveTowards(CurrentArmFlex, targetArm, flexBlendSpeed * 100f * Time.deltaTime);
            CurrentChestFlex = Mathf.MoveTowards(CurrentChestFlex, targetChest, flexBlendSpeed * 100f * Time.deltaTime);

            int armIdx = _expr.GetBlendShapeIndex("Muscle_Flex");
            if (armIdx >= 0 && armIdx < _bodySmr.sharedMesh.blendShapeCount)
                _bodySmr.SetBlendShapeWeight(armIdx, CurrentArmFlex);

            int chestIdx = _expr.GetBlendShapeIndex("Muscle_Chest");
            if (chestIdx >= 0 && chestIdx < _bodySmr.sharedMesh.blendShapeCount)
                _bodySmr.SetBlendShapeWeight(chestIdx, CurrentChestFlex);
        }
    }
}
