using UnityEngine;
using UnityEngine.InputSystem;
using CSVS.GodMode.Core;
using CSVS.GodMode.Characters;

namespace CSVS.GodMode.World
{
    public enum BuildingServiceType
    {
        PoliceHQBriefing,
        HospitalHeal,
        CoreChargingStation,
        ShopSupply,
        SafeHouseRest
    }

    /// <summary>
    /// Interactive building service anchor (Hospital heal, Core Charging Bay, Police HQ, Shop).
    /// Press E within interactionRadius to trigger offline service + Kevin AI bilingual alert.
    /// </summary>
    public class InteractiveBuildingPortal : MonoBehaviour
    {
        [SerializeField] private string buildingName = "Karaikadu Service";
        [SerializeField] private BuildingServiceType serviceType = BuildingServiceType.ShopSupply;
        [SerializeField] private float interactionRadius = 4.5f;
        [SerializeField] private bool hasInterior = false;
        [SerializeField] private Vector3 destinationWorldPos;

        public string BuildingName => buildingName;
        public BuildingServiceType ServiceType => serviceType;
        public bool HasInterior => hasInterior;
        public int InteractionCount { get; private set; }
        public bool IsPlayerInside { get; private set; }

        public void Configure(string bName, BuildingServiceType type, bool interiorPortal = false, Vector3 teleportTarget = default)
        {
            buildingName = bName;
            serviceType = type;
            hasInterior = interiorPortal;
            destinationWorldPos = teleportTarget;
        }

        private void Update()
        {
            var kb = Keyboard.current;
            if (kb != null && kb.eKey.wasPressedThisFrame && !GameInputManager.IsInputLocked)
            {
                TryInteractIfInRange();
            }
        }

        public bool TryInteractIfInRange()
        {
            if (CharacterSwitchManager.Instance == null) return false;
            var activeId = CharacterSwitchManager.Instance.ActiveCharacterID;
            foreach (var pc in FindObjectsByType<CentralizedPlayerController>(FindObjectsSortMode.None))
            {
                if (pc != null && pc.CharacterID == activeId &&
                    Vector3.Distance(pc.transform.position, transform.position) <= interactionRadius)
                {
                    if (hasInterior)
                    {
                        var cc = pc.GetComponent<CharacterController>();
                        if (cc != null) cc.enabled = false;
                        pc.transform.position = destinationWorldPos;
                        if (cc != null) cc.enabled = true;
                        IsPlayerInside = !IsPlayerInside;
                    }
                    return ExecuteService(activeId);
                }
            }
            return false;
        }

        public bool ExecuteService(PlayableCharacterID heroId)
        {
            var mgr = CharacterSwitchManager.Instance;
            if (mgr == null) return false;
            var state = mgr.GetRuntimeState(heroId);
            if (state == null) return false;

            InteractionCount++;
            switch (serviceType)
            {
                case BuildingServiceType.HospitalHeal:
                    state.CurrentHealth = state.MaxHealth;
                    KevinAISystem.Instance?.Notify(
                        $"{buildingName}: Medical treatment complete. Health restored.",
                        $"{buildingName}: மருத்துவ உதவி முடிந்தது. உடல்நலம் மீட்கப்பட்டது.",
                        KevinAlertLevel.Tactical, 3.0f, false);
                    break;
                case BuildingServiceType.CoreChargingStation:
                    state.CurrentEnergy = state.MaxEnergy;
                    KevinAISystem.Instance?.Notify(
                        $"{buildingName}: Core energy recharged to 100%.",
                        $"{buildingName}: ஆற்றல் மையம் 100% நிரப்பப்பட்டது.",
                        KevinAlertLevel.Tactical, 3.0f, false);
                    break;
                default:
                    KevinAISystem.Instance?.Notify(
                        $"{buildingName}: Sector briefing & supplies updated.",
                        $"{buildingName}: தகவல் மற்றும் பொருட்கள் புதுப்பிக்கப்பட்டன.",
                        KevinAlertLevel.Info, 2.5f, false);
                    break;
            }
            return true;
        }
    }
}
