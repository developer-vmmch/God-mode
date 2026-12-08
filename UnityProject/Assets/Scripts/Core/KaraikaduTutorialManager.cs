// KaraikaduTutorialManager.cs — POWER UNKNOWN V0.5G
// CSVS IT Tech — Real-Action Playable Tutorial Progression covering Officer, Police Armor,
// VMM-112 Cruiser, Mehazode PZ-01, Strength Hero Raj, and Water Girl.

using UnityEngine;
using CSVS.GodMode.Characters;
using CSVS.GodMode.Combat;
using CSVS.GodMode.Navigation;
using CSVS.GodMode.Vehicles;

namespace CSVS.GodMode.Core
{
    public class KaraikaduTutorialManager : MonoBehaviour
    {
        public int CurrentStepIndex { get; private set; } = 0; // 0..11 (11 = Free-Roam Unlocked)
        public bool IsCompleted => CurrentStepIndex >= 11;

        private static readonly string[] StepDescriptions = {
            "1/12: Start as Officer Lourduraj — Walk & Run (WASD + Shift)",
            "2/12: Sit & Stand on a roadside bench (Z near bench)",
            "3/12: Interact with a door or street crate (E)",
            "4/12: Deploy Police Armor (Press T)",
            "5/12: Return to Normal Officer mode (Press T)",
            "6/12: Enter VMM-112 Police Cruiser (G), Drive & Brake (WASD + Space)",
            "7/12: Transform VMM-112 into Mehazode PZ-01 (Press T)",
            "8/12: Move in Mehazode & return to VMM-112 / Officer (T -> G)",
            "9/12: Switch to Strength Hero Raj (Press 2) & Lift/Throw a crate (E)",
            "10/12: Switch to Water Girl (Press 3)",
            "11/12: Demonstrate a Water Girl hydro ability (Q or LMB)",
            "12/12: Free-Roam Karaikadu Unlocked! All 4 Officer Modes & 3 Heroes Ready."
        };

        public string CurrentObjectiveText => StepDescriptions[Mathf.Clamp(CurrentStepIndex, 0, StepDescriptions.Length - 1)];

        private bool _wasSitting = false;
        private bool _droveVehicle = false;
        private bool _movedMech = false;
        private bool _hadCarried = false;

        private void Update()
        {
            if (IsCompleted || CharacterSwitchManager.Instance == null) return;

            if (CurrentStepIndex == 1 &&
                WorldNavigationService.Instance != null &&
                !WorldNavigationService.Instance.HasActiveRoute)
            {
                WorldNavigationService.Instance.SetWaypoint(new Vector3(-6.2f, 0f, 3.0f), false, "Roadside Bench");
            }

            var activeId = CharacterSwitchManager.Instance.ActiveCharacterID;
            CentralizedPlayerController activePc = null;
            PlayerCombatController activeCombat = null;
            OfficerMehazodeController officerMech = null;
            foreach (var pc in FindObjectsByType<CentralizedPlayerController>(FindObjectsSortMode.None))
            {
                if (pc.CharacterID == activeId)
                {
                    activePc = pc;
                    activeCombat = pc.GetComponent<PlayerCombatController>();
                    officerMech = pc.GetComponent<OfficerMehazodeController>();
                    break;
                }
            }
            var vmm = FindFirstObjectByType<VMM112VehicleController>();

            switch (CurrentStepIndex)
            {
                case 0:
                    if (activeId == PlayableCharacterID.OfficerLourduraj && activePc != null && activePc.CurrentSpeed > 2.0f)
                        AdvanceStep();
                    break;
                case 1:
                    if (activePc != null && activePc.IsSitting) _wasSitting = true;
                    else if (_wasSitting) AdvanceStep();
                    break;
                case 2:
                    if (GameInputManager.WasGrabInteractTriggered) AdvanceStep();
                    break;
                case 3:
                    if (officerMech != null && officerMech.CurrentMode == OfficerGameplayMode.PoliceArmor) AdvanceStep();
                    break;
                case 4:
                    if (officerMech != null && officerMech.CurrentMode == OfficerGameplayMode.NormalOfficer) AdvanceStep();
                    break;
                case 5:
                    if (vmm != null && vmm.IsDriven && Mathf.Abs(vmm.CurrentSpeed) > 1.5f) _droveVehicle = true;
                    if (_droveVehicle && vmm != null && (vmm.IsBraking || Mathf.Abs(vmm.CurrentSpeed) < 0.2f)) AdvanceStep();
                    break;
                case 6:
                    if (officerMech != null && officerMech.CurrentMode == OfficerGameplayMode.Mehazode) AdvanceStep();
                    break;
                case 7:
                    if (officerMech != null && officerMech.CurrentMode == OfficerGameplayMode.Mehazode && activePc != null && activePc.CurrentSpeed > 1.0f)
                        _movedMech = true;
                    if (_movedMech && officerMech != null && officerMech.CurrentMode != OfficerGameplayMode.Mehazode)
                        AdvanceStep();
                    break;
                case 8:
                    if (activeId == PlayableCharacterID.StrengthHeroRaj && activeCombat != null)
                    {
                        if (activeCombat.HasCarriedProp) _hadCarried = true;
                        else if (_hadCarried) AdvanceStep();
                    }
                    break;
                case 9:
                    if (activeId == PlayableCharacterID.WaterGirl) AdvanceStep();
                    break;
                case 10:
                    if (activeId == PlayableCharacterID.WaterGirl && (GameInputManager.WasGravityTetherTriggered || GameInputManager.WasPrimaryFireTriggered))
                        AdvanceStep();
                    break;
            }
        }

        public void AdvanceStep()
        {
            if (CurrentStepIndex < 11) CurrentStepIndex++;
        }

        public void ForceSetStep(int step)
        {
            CurrentStepIndex = Mathf.Clamp(step, 0, 11);
        }
    }
}
