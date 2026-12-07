// KaraikaduTutorialManager.cs — POWER UNKNOWN V0.6.2 (Phase 06.2G)
// CSVS IT Tech — 10-Step Playable Free-Roam Tutorial Progression Tracker.

using UnityEngine;
using CSVS.GodMode.Characters;
using CSVS.GodMode.Combat;
using CSVS.GodMode.Core;

namespace CSVS.GodMode.Core
{
    public class KaraikaduTutorialManager : MonoBehaviour
    {
        public int CurrentStepIndex { get; private set; } = 0; // 0..9 (9 = completed free-roam)
        public bool IsCompleted => CurrentStepIndex >= 9;

        private static readonly string[] StepDescriptions = {
            "1/10: Start as Officer Lourduraj — Look around with Mouse",
            "2/10: Walk & Run down Karaikadu Street (WASD + Left Shift)",
            "3/10: Sit & Stand on a roadside bench (Z near bench)",
            "4/10: Interact with a door or street crate (E)",
            "5/10: Complete fictional combat training (F melee or RMB+LMB shoot)",
            "6/10: Switch to Strength Hero Raj (Press 2)",
            "7/10: Lift & Throw a heavy crate as Raj (E)",
            "8/10: Switch to Water Girl (Press 3)",
            "9/10: Demonstrate a Water Girl hydro ability (Q or LMB)",
            "10/10: Free-Roam Karaikadu Unlocked! Explore, Fight, Drive (G)"
        };

        public string CurrentObjectiveText => StepDescriptions[Mathf.Clamp(CurrentStepIndex, 0, StepDescriptions.Length - 1)];

        private bool _wasSitting = false;
        private bool _hadCarried = false;

        private void Update()
        {
            if (IsCompleted || CharacterSwitchManager.Instance == null) return;

            var activeId = CharacterSwitchManager.Instance.ActiveCharacterID;
            CentralizedPlayerController activePc = null;
            PlayerCombatController activeCombat = null;
            foreach (var pc in FindObjectsByType<CentralizedPlayerController>(FindObjectsSortMode.None))
            {
                if (pc.CharacterID == activeId)
                {
                    activePc = pc;
                    activeCombat = pc.GetComponent<PlayerCombatController>();
                    break;
                }
            }
            if (activePc == null) return;

            switch (CurrentStepIndex)
            {
                case 0:
                    if (activeId == PlayableCharacterID.OfficerLourduraj) AdvanceStep();
                    break;
                case 1:
                    if (activePc.CurrentSpeed > 2.0f) AdvanceStep();
                    break;
                case 2:
                    if (activePc.IsSitting) _wasSitting = true;
                    else if (_wasSitting) AdvanceStep();
                    break;
                case 3:
                    if (GameInputManager.WasGrabInteractTriggered) AdvanceStep();
                    break;
                case 4:
                    if (activeCombat != null && (activeCombat.MeleeSwings > 0 || activeCombat.ShotsFired > 0))
                        AdvanceStep();
                    break;
                case 5:
                    if (activeId == PlayableCharacterID.StrengthHeroRaj) AdvanceStep();
                    break;
                case 6:
                    if (activeCombat != null)
                    {
                        if (activeCombat.HasCarriedProp) _hadCarried = true;
                        else if (_hadCarried) AdvanceStep();
                    }
                    break;
                case 7:
                    if (activeId == PlayableCharacterID.WaterGirl) AdvanceStep();
                    break;
                case 8:
                    if (activeId == PlayableCharacterID.WaterGirl && (GameInputManager.WasGravityTetherTriggered || GameInputManager.WasPrimaryFireTriggered))
                        AdvanceStep();
                    break;
            }
        }

        public void AdvanceStep()
        {
            if (CurrentStepIndex < 9) CurrentStepIndex++;
        }

        public void ForceSetStep(int step)
        {
            CurrentStepIndex = Mathf.Clamp(step, 0, 9);
        }
    }
}
