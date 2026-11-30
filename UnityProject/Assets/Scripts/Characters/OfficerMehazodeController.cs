// OfficerMehazodeController.cs — POWER UNKNOWN
// Section 5: Officer Lourduraj & Mehazode (Slot 01)
// Four connected gameplay modes: Normal Officer, Police Armor, Police Vehicle, Mehazode.

using System;
using UnityEngine;
using CSVS.GodMode.Core;

namespace CSVS.GodMode.Characters
{
    public class OfficerMehazodeController : MonoBehaviour
    {
        [Header("Current Mode")]
        [SerializeField] private OfficerGameplayMode currentMode = OfficerGameplayMode.NormalOfficer;
        public OfficerGameplayMode CurrentMode => currentMode;

        [Header("Durability Pools")]
        [SerializeField] private float armorDurability = 250f;
        [SerializeField] private float maxArmorDurability = 250f;
        [SerializeField] private float mehazodeDurability = 1500f;
        [SerializeField] private float maxMehazodeDurability = 1500f;

        [Header("Kevin AI Interface")]
        [SerializeField] private bool isKevinScanning = false;
        public bool IsKevinScanning => isKevinScanning;

        // Visual mode GameObjects
        [Header("Mode Model Roots")]
        [SerializeField] private GameObject normalOfficerRoot;
        [SerializeField] private GameObject policeArmorRoot;
        [SerializeField] private GameObject mehazodeRoot;

        public event Action<OfficerGameplayMode> OnModeChanged;
        public event Action<string> OnKevinAITacticalScan;

        private CharacterRuntimeState _runtimeState;

        private void Start()
        {
            if (CharacterSwitchManager.Instance != null)
            {
                _runtimeState = CharacterSwitchManager.Instance.GetRuntimeState(PlayableCharacterID.OfficerLourduraj);
                if (_runtimeState != null)
                {
                    currentMode = _runtimeState.CurrentOfficerMode;
                }
            }
            ApplyVisualMode(currentMode);
        }

        private void Update()
        {
            // Only process input if Officer Lourduraj is the active character
            if (CharacterSwitchManager.Instance != null && 
                CharacterSwitchManager.Instance.ActiveCharacterID != PlayableCharacterID.OfficerLourduraj)
                return;

            if (GameInputManager.IsInputLocked || GameInputManager.CurrentContext == InputContext.CharacterWheel)
                return;

            // Transformation Trigger (T key)
            if (GameInputManager.WasTransformTriggered)
            {
                CycleNextOfficerMode();
            }

            // Kevin AI Tactical Scan (Secondary Fire in Armor/Mehazode mode)
            if (GameInputManager.WasSecondaryFireTriggered && (currentMode == OfficerGameplayMode.PoliceArmor || currentMode == OfficerGameplayMode.Mehazode))
            {
                TriggerKevinAIScan();
            }
        }

        public void SwitchMode(OfficerGameplayMode newMode)
        {
            if (currentMode == newMode) return;

            // Validate requirements (e.g. Armor must have durability > 0)
            if (newMode == OfficerGameplayMode.PoliceArmor && armorDurability <= 0f)
            {
                OnKevinAITacticalScan?.Invoke("Kevin AI: Armor power cells depleted. Recharge required.");
                return;
            }

            if (newMode == OfficerGameplayMode.Mehazode && mehazodeDurability <= 0f)
            {
                OnKevinAITacticalScan?.Invoke("Kevin AI: Mehazode core offline. Emergency cooling active.");
                return;
            }

            currentMode = newMode;
            if (_runtimeState != null)
            {
                _runtimeState.CurrentOfficerMode = newMode;
            }

            ApplyVisualMode(newMode);
            OnModeChanged?.Invoke(newMode);
            Debug.Log($"[OfficerMehazodeController] Officer Lourduraj transformed to: {newMode}");
        }

        private void CycleNextOfficerMode()
        {
            switch (currentMode)
            {
                case OfficerGameplayMode.NormalOfficer:
                    SwitchMode(OfficerGameplayMode.PoliceArmor);
                    break;
                case OfficerGameplayMode.PoliceArmor:
                    SwitchMode(OfficerGameplayMode.Mehazode);
                    break;
                case OfficerGameplayMode.Mehazode:
                    SwitchMode(OfficerGameplayMode.NormalOfficer);
                    break;
                case OfficerGameplayMode.PoliceVehicle:
                    SwitchMode(OfficerGameplayMode.NormalOfficer);
                    break;
            }
        }

        private void ApplyVisualMode(OfficerGameplayMode mode)
        {
            if (normalOfficerRoot) normalOfficerRoot.SetActive(mode == OfficerGameplayMode.NormalOfficer);
            if (policeArmorRoot)   policeArmorRoot.SetActive(mode == OfficerGameplayMode.PoliceArmor);
            if (mehazodeRoot)      mehazodeRoot.SetActive(mode == OfficerGameplayMode.Mehazode);
        }

        private void TriggerKevinAIScan()
        {
            isKevinScanning = true;
            OnKevinAITacticalScan?.Invoke("Kevin AI: Scanning Karaikadu municipal grid... Threats analyzed.");
            Debug.Log("[Kevin AI] Tactical scan active. Highlighting structural weak points and civilian distress signals.");
        }
    }
}
