// WaterGirlController.cs — POWER UNKNOWN
// Section 7: Water Girl (Slot 03)
// Original elemental heroine, azure hair, fluid locomotion, hydro-kinetic abilities, Operation Freeze.

using System;
using UnityEngine;
using CSVS.GodMode.Core;

namespace CSVS.GodMode.Characters
{
    public class WaterGirlController : MonoBehaviour
    {
        [Header("Hydro Abilities")]
        [SerializeField] private float waterTorrentRange = 25f;
        [SerializeField] private float waterForce = 320f;
        [SerializeField] private bool isShieldActive = false;
        public bool IsShieldActive => isShieldActive;

        [Header("Cryo / Freeze Interaction (Operation Freeze)")]
        [SerializeField] private bool isFreezeReady = false;
        public bool IsFreezeReady => isFreezeReady;

        public event Action OnWaterTorrentFired;
        public event Action<bool> OnWaterShieldToggled;
        public event Action OnOperationFreezeExecuted;

        private CharacterRuntimeState _runtimeState;

        private void Start()
        {
            if (CharacterSwitchManager.Instance != null)
            {
                _runtimeState = CharacterSwitchManager.Instance.GetRuntimeState(PlayableCharacterID.WaterGirl);
            }
        }

        private void Update()
        {
            // Only process input if Water Girl is active
            if (CharacterSwitchManager.Instance != null && 
                CharacterSwitchManager.Instance.ActiveCharacterID != PlayableCharacterID.WaterGirl)
                return;

            if (GameInputManager.IsInputLocked || GameInputManager.CurrentContext == InputContext.CharacterWheel)
                return;

            // Primary Attack: Hydro Torrent (LMB)
            if (GameInputManager.WasPrimaryFireTriggered)
            {
                FireWaterTorrent();
            }

            // Secondary Ability: Water Shield Barrier (RMB)
            if (GameInputManager.WasSecondaryFireTriggered)
            {
                ToggleWaterShield(!isShieldActive);
            }

            // Operation Freeze / Cryo-Tide (Q key)
            if (GameInputManager.WasGravityTetherTriggered)
            {
                ExecuteOperationFreeze();
            }
        }

        public void FireWaterTorrent()
        {
            if (_runtimeState != null && !_runtimeState.ConsumeEnergy(12f))
                return;

            RaycastHit hit;
            if (Physics.Raycast(transform.position + Vector3.up * 1.2f, transform.forward, out hit, waterTorrentRange))
            {
                var rb = hit.collider.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    rb.AddForce(transform.forward * waterForce, ForceMode.Impulse);
                }
            }
            OnWaterTorrentFired?.Invoke();
            Debug.Log("[WaterGirl] Hydro-Kinetic Torrent projected!");
        }

        public void ToggleWaterShield(bool active)
        {
            isShieldActive = active;
            OnWaterShieldToggled?.Invoke(isShieldActive);
            Debug.Log($"[WaterGirl] Water Shield {(isShieldActive ? "ACTIVE" : "COLLAPSED")}");
        }

        public void ExecuteOperationFreeze()
        {
            if (_runtimeState != null && !_runtimeState.ConsumeEnergy(40f))
                return;

            isFreezeReady = true;
            Debug.Log("[WaterGirl] Operation Freeze initiated! Coastal hydro currents crystalized.");
            OnOperationFreezeExecuted?.Invoke();
        }
    }
}
