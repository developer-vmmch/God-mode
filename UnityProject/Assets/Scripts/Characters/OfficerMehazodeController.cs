// OfficerMehazodeController.cs — POWER UNKNOWN V0.5C–0.5E
// CSVS IT Tech — Slot 01: Officer Lourduraj & Mehazode
// Real-time sequential Police Armor deployment, Armor Hover, VMM-112 -> Mehazode PZ-01
// mechanical transformation with clearance checks, and Kevin AI integration.

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using CSVS.GodMode.Combat;
using CSVS.GodMode.Core;
using CSVS.GodMode.Physics3D;
using CSVS.GodMode.Vehicles;

namespace CSVS.GodMode.Characters
{
    public enum MechTransformState
    {
        None,
        TransformPreparation,
        MechanicalDeployment,
        MehazodeActivation,
        MehazodeGameplay,
        ReverseTransform,
        VehicleRecovery
    }

    public class OfficerMehazodeController : MonoBehaviour
    {
        [Header("Current Mode")]
        [SerializeField] private OfficerGameplayMode currentMode = OfficerGameplayMode.NormalOfficer;
        public OfficerGameplayMode CurrentMode => currentMode;

        [Header("Durability & Energy")]
        [SerializeField] private float armorDurability = 250f;
        [SerializeField] private float maxArmorDurability = 250f;
        [SerializeField] private float mehazodeDurability = 1500f;
        [SerializeField] private float maxMehazodeDurability = 1500f;

        [Header("Mode Model Roots")]
        [SerializeField] private GameObject normalOfficerRoot;
        [SerializeField] private GameObject policeArmorRoot;
        [SerializeField] private GameObject mehazodeRoot;

        public float ArmorDurability => armorDurability;
        public float MaxArmorDurability => maxArmorDurability;
        public float MehazodeDurability => mehazodeDurability;
        public float MaxMehazodeDurability => maxMehazodeDurability;
        public bool IsTransforming { get; private set; }
        public float DeployProgress { get; private set; }
        public bool IsArmorHovering { get; private set; }
        public bool IsKevinScanning { get; private set; }
        public MechTransformState CurrentMechState { get; private set; } = MechTransformState.None;

        public event Action<OfficerGameplayMode> OnModeChanged;
        public event Action<string> OnKevinAITacticalScan;

        private CharacterRuntimeState _runtimeState;
        private CharacterController _cc;
        private CentralizedPlayerController _pc;
        private GravityReceiver _gravityReceiver;
        private VMM112VehicleController _linkedVehicle;
        private float _normalCcHeight = 1.82f;
        private float _normalCcRadius = 0.35f;
        private Vector3 _normalCcCenter = new Vector3(0f, 0.93f, 0f);

        private void Awake()
        {
            _cc = GetComponent<CharacterController>();
            _pc = GetComponent<CentralizedPlayerController>();
            _gravityReceiver = GetComponent<GravityReceiver>();
            if (_cc != null)
            {
                _normalCcHeight = _cc.height;
                _normalCcRadius = _cc.radius;
                _normalCcCenter = _cc.center;
            }
            if (normalOfficerRoot == null)
            {
                Transform modelChild = transform.Find("Model");
                if (modelChild != null) normalOfficerRoot = modelChild.gameObject;
            }
        }

        private void Start()
        {
            if (CharacterSwitchManager.Instance != null)
            {
                _runtimeState = CharacterSwitchManager.Instance.GetRuntimeState(PlayableCharacterID.OfficerLourduraj);
                if (_runtimeState != null)
                    currentMode = _runtimeState.CurrentOfficerMode;
            }
            ApplyVisualModeInstant(currentMode);
        }

        public void RegisterModeRoots(GameObject armorRoot, GameObject mechRoot)
        {
            if (armorRoot != null) policeArmorRoot = armorRoot;
            if (mechRoot != null) mehazodeRoot = mechRoot;
            ApplyVisualModeInstant(currentMode);
        }

        private void Update()
        {
            if (CharacterSwitchManager.Instance != null &&
                CharacterSwitchManager.Instance.ActiveCharacterID != PlayableCharacterID.OfficerLourduraj)
                return;

            if (GameInputManager.IsInputLocked || GameInputManager.CurrentContext == InputContext.CharacterWheel)
                return;

            // Armor Thruster Hover (H or hold Space while in PoliceArmor)
            if (currentMode == OfficerGameplayMode.PoliceArmor && !IsTransforming)
            {
                if (GameInputManager.WasHoverOrSirenTriggered)
                {
                    IsArmorHovering = !IsArmorHovering;
                    ApplyHoverGravity(IsArmorHovering);
                }
                if (IsArmorHovering && _runtimeState != null)
                {
                    _runtimeState.CurrentEnergy = Mathf.Max(0f, _runtimeState.CurrentEnergy - 6f * Time.deltaTime);
                    if (_runtimeState.CurrentEnergy <= 0.1f)
                    {
                        IsArmorHovering = false;
                        ApplyHoverGravity(false);
                    }
                }
            }
            else if (IsArmorHovering)
            {
                IsArmorHovering = false;
                ApplyHoverGravity(false);
            }

            // Transformation Trigger (T key)
            if (!IsTransforming && GameInputManager.WasTransformTriggered)
            {
                if (currentMode == OfficerGameplayMode.NormalOfficer)
                    StartCoroutine(DeployPoliceArmorSequence(true));
                else if (currentMode == OfficerGameplayMode.PoliceArmor)
                    StartCoroutine(DeployPoliceArmorSequence(false));
                else if (currentMode == OfficerGameplayMode.Mehazode)
                    StartCoroutine(ReverseMehazodeToVehicleSequence());
            }

            // Mehazode Plasma Attack (Q or LMB)
            if (currentMode == OfficerGameplayMode.Mehazode && !IsTransforming &&
                (GameInputManager.WasGravityTetherTriggered || GameInputManager.WasPrimaryFireTriggered))
            {
                FireMehazodePlasma();
            }

            // Kevin AI Tactical Scan (RMB in Armor/Mehazode)
            if (GameInputManager.WasSecondaryFireTriggered &&
                (currentMode == OfficerGameplayMode.PoliceArmor || currentMode == OfficerGameplayMode.Mehazode))
            {
                TriggerKevinAIScan();
            }
        }

        public void SwitchMode(OfficerGameplayMode newMode)
        {
            if (currentMode == newMode) return;
            if (newMode == OfficerGameplayMode.PoliceArmor && armorDurability <= 0f)
            {
                KevinAISystem.Instance?.Notify("Armor power cells depleted.", "கவச சக்தி தீர்ந்துவிட்டது.", KevinAlertLevel.Warning);
                return;
            }
            if (newMode == OfficerGameplayMode.Mehazode && mehazodeDurability <= 0f)
            {
                KevinAISystem.Instance?.Notify("Mehazode core offline.", "Mehazode மையம் செயலிழந்தது.", KevinAlertLevel.Warning);
                return;
            }

            currentMode = newMode;
            if (_runtimeState != null) _runtimeState.CurrentOfficerMode = newMode;
            ApplyVisualModeInstant(newMode);
            OnModeChanged?.Invoke(newMode);
        }

        public bool TryDeployArmorInstantOrAnimated(bool deploy)
        {
            if (IsTransforming) return false;
            if (gameObject.activeInHierarchy)
            {
                StartCoroutine(DeployPoliceArmorSequence(deploy));
                return true;
            }
            SwitchMode(deploy ? OfficerGameplayMode.PoliceArmor : OfficerGameplayMode.NormalOfficer);
            return true;
        }

        private IEnumerator DeployPoliceArmorSequence(bool deploy)
        {
            IsTransforming = true;
            DeployProgress = 0f;

            if (deploy)
            {
                KevinAISystem.Instance?.Notify(
                    "Deploying Police Armor: Core -> Chest -> Gauntlets -> Greaves -> Visor.",
                    "காவல் கவசம் பொருத்தப்படுகிறது.", KevinAlertLevel.Tactical, 2.5f);

                if (policeArmorRoot != null)
                {
                    policeArmorRoot.SetActive(true);
                    var plates = CollectArmorPlates(policeArmorRoot);
                    foreach (var p in plates) p.localScale = Vector3.one * 0.05f;
                    for (int i = 0; i < plates.Count; i++)
                    {
                        float t = 0f;
                        while (t < 1f)
                        {
                            t += Time.deltaTime * 14f;
                            plates[i].localScale = Vector3.Lerp(Vector3.one * 0.05f, Vector3.one, Mathf.Clamp01(t));
                            DeployProgress = (i + Mathf.Clamp01(t)) / Mathf.Max(1, plates.Count);
                            yield return null;
                        }
                        plates[i].localScale = Vector3.one;
                    }
                }
                SwitchMode(OfficerGameplayMode.PoliceArmor);
            }
            else
            {
                KevinAISystem.Instance?.Notify(
                    "Retracting Police Armor. Returning to Normal Officer.",
                    "காவல் கவசம் விலக்கப்படுகிறது.", KevinAlertLevel.Info, 2.5f);

                if (policeArmorRoot != null)
                {
                    var plates = CollectArmorPlates(policeArmorRoot);
                    for (int i = plates.Count - 1; i >= 0; i--)
                    {
                        plates[i].localScale = Vector3.one * 0.05f;
                        DeployProgress = 1f - (i / (float)Mathf.Max(1, plates.Count));
                        yield return null;
                    }
                    foreach (var p in plates) p.localScale = Vector3.one;
                }
                SwitchMode(OfficerGameplayMode.NormalOfficer);
            }

            DeployProgress = 1f;
            IsTransforming = false;
        }

        public bool HasMehazodeClearance()
        {
            return !Physics.SphereCast(transform.position + Vector3.up * 1.2f, 0.9f, Vector3.up, out _, 5.2f, ~0, QueryTriggerInteraction.Ignore);
        }

        public bool TryTransformVehicleToMehazode(VMM112VehicleController vehicle)
        {
            if (IsTransforming || vehicle == null) return false;
            if (!HasMehazodeClearance())
            {
                KevinAISystem.Instance?.Notify(
                    "Insufficient overhead clearance for Mehazode PZ-01 deployment!",
                    "Mehazode விரிவாக்கத்திற்கு போதிய உயரம் இல்லை!", KevinAlertLevel.Warning, 3.0f, true);
                return false;
            }
            _linkedVehicle = vehicle;
            StartCoroutine(TransformVehicleToMehazodeSequence(vehicle));
            return true;
        }

        private IEnumerator TransformVehicleToMehazodeSequence(VMM112VehicleController vehicle)
        {
            IsTransforming = true;
            CurrentMechState = MechTransformState.TransformPreparation;
            KevinAISystem.Instance?.Notify(
                "VMM-112 -> Mehazode PZ-01 Transformation Initiated!",
                "VMM-112 -> Mehazode PZ-01 இயந்திர மாற்றம் தொடங்குகிறது!", KevinAlertLevel.Tactical, 3.0f, true);

            Vector3 spawnPos = vehicle.transform.position;
            Quaternion spawnRot = vehicle.transform.rotation;
            vehicle.gameObject.SetActive(false);

            CurrentMechState = MechTransformState.MechanicalDeployment;
            if (_cc != null) _cc.enabled = false;
            transform.position = spawnPos;
            transform.rotation = spawnRot;
            foreach (var r in GetComponentsInChildren<Renderer>(true)) r.enabled = true;
            if (_pc != null) _pc.enabled = true;

            if (mehazodeRoot != null)
            {
                mehazodeRoot.SetActive(true);
                mehazodeRoot.transform.localScale = new Vector3(1f, 0.35f, 1f);
                float t = 0f;
                while (t < 1f)
                {
                    t += Time.deltaTime * 1.5f;
                    mehazodeRoot.transform.localScale = Vector3.Lerp(new Vector3(1f, 0.35f, 1f), Vector3.one, Mathf.Clamp01(t));
                    yield return null;
                }
                mehazodeRoot.transform.localScale = Vector3.one;
            }

            CurrentMechState = MechTransformState.MehazodeActivation;
            if (_cc != null)
            {
                _cc.height = 6.0f;
                _cc.radius = 1.05f;
                _cc.center = new Vector3(0f, 3.02f, 0f);
                _cc.enabled = true;
            }
            GameInputManager.CurrentContext = InputContext.Mehazode;
            SwitchMode(OfficerGameplayMode.Mehazode);
            CurrentMechState = MechTransformState.MehazodeGameplay;
            IsTransforming = false;
        }

        public bool TryReverseMehazodeToVehicleImmediate()
        {
            if (currentMode != OfficerGameplayMode.Mehazode || IsTransforming) return false;
            if (gameObject.activeInHierarchy)
            {
                StartCoroutine(ReverseMehazodeToVehicleSequence());
                return true;
            }
            return false;
        }

        private IEnumerator ReverseMehazodeToVehicleSequence()
        {
            IsTransforming = true;
            CurrentMechState = MechTransformState.ReverseTransform;
            KevinAISystem.Instance?.Notify(
                "Mehazode PZ-01 -> VMM-112 Recovery Sequence.",
                "Mehazode PZ-01 மீண்டும் VMM-112 ஆக மாறுகிறது.", KevinAlertLevel.Info, 2.5f);

            if (mehazodeRoot != null)
            {
                float t = 0f;
                while (t < 1f)
                {
                    t += Time.deltaTime * 2.0f;
                    mehazodeRoot.transform.localScale = Vector3.Lerp(Vector3.one, new Vector3(1f, 0.35f, 1f), Mathf.Clamp01(t));
                    yield return null;
                }
                mehazodeRoot.transform.localScale = Vector3.one;
            }

            CurrentMechState = MechTransformState.VehicleRecovery;
            RestoreNormalCollider();
            if (_linkedVehicle != null)
            {
                _linkedVehicle.transform.position = transform.position;
                _linkedVehicle.transform.rotation = transform.rotation;
                _linkedVehicle.gameObject.SetActive(true);
                _linkedVehicle.ExitVehicle();
                _linkedVehicle.EnterVehicle(_pc);
            }
            else
            {
                SwitchMode(OfficerGameplayMode.NormalOfficer);
                GameInputManager.CurrentContext = InputContext.Gameplay;
            }

            CurrentMechState = MechTransformState.None;
            IsTransforming = false;
        }

        private void RestoreNormalCollider()
        {
            if (_cc == null) return;
            _cc.enabled = false;
            _cc.height = _normalCcHeight;
            _cc.radius = _normalCcRadius;
            _cc.center = _normalCcCenter;
            _cc.enabled = true;
        }

        private void ApplyVisualModeInstant(OfficerGameplayMode mode)
        {
            if (normalOfficerRoot != null) normalOfficerRoot.SetActive(mode == OfficerGameplayMode.NormalOfficer);
            if (policeArmorRoot != null)   policeArmorRoot.SetActive(mode == OfficerGameplayMode.PoliceArmor);
            if (mehazodeRoot != null)      mehazodeRoot.SetActive(mode == OfficerGameplayMode.Mehazode);
            if (mode != OfficerGameplayMode.Mehazode) RestoreNormalCollider();
        }

        private void ApplyHoverGravity(bool hovering)
        {
            if (_gravityReceiver == null) return;
            var profile = GravityProfile.CreateNormal();
            profile.GravityMultiplier = hovering ? 0.15f : 1.0f;
            _gravityReceiver.SetBaselineProfile(profile);
        }

        private void FireMehazodePlasma()
        {
            Vector3 origin = transform.position + Vector3.up * 3.8f;
            if (Physics.Raycast(origin, transform.forward, out RaycastHit hit, 35f, ~0, QueryTriggerInteraction.Ignore))
            {
                var t = hit.collider.GetComponentInParent<CombatTrainingTarget>();
                if (t != null) t.TakeDamage(85f, transform.forward * 18f);
                var opp = hit.collider.GetComponentInParent<PatrolTrainingOpponent>();
                if (opp != null) opp.TakeDamage(85f, transform.forward * 18f);
            }
            if (_runtimeState != null)
                _runtimeState.CurrentEnergy = Mathf.Max(0f, _runtimeState.CurrentEnergy - 12f);
        }

        private static List<Transform> CollectArmorPlates(GameObject root)
        {
            var list = new List<Transform>();
            foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
            {
                if (t.name.StartsWith("Armor_")) list.Add(t);
            }
            return list;
        }

        private void TriggerKevinAIScan()
        {
            IsKevinScanning = true;
            string msg = "Kevin AI: Scanning Karaikadu municipal grid... Threats analyzed.";
            OnKevinAITacticalScan?.Invoke(msg);
            KevinAISystem.Instance?.Notify(msg, "கெவின் AI: காரைக்காடு நகரப் பாதுகாப்பு சோதனை முடிந்தது.", KevinAlertLevel.Tactical);
        }
    }
}
