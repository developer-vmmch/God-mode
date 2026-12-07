// CharacterSwitchManager.cs — POWER UNKNOWN
// Central coordinator for the three official playable heroes.
// Provides safe input ownership, camera retargeting, and zero-loss state persistence.

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using CSVS.GodMode.Core;
using CSVS.GodMode.Player;

namespace CSVS.GodMode.Characters
{
    public class CharacterSwitchManager : MonoBehaviour
    {
        public static CharacterSwitchManager Instance { get; private set; }

        [Header("Active Selection")]
        [SerializeField] private PlayableCharacterID activeCharacterID = PlayableCharacterID.OfficerLourduraj;
        public PlayableCharacterID ActiveCharacterID => activeCharacterID;

        [Header("Character Registry (Exactly 3 Heroes)")]
        [SerializeField] private List<CharacterDefinition> characterDefinitions = new List<CharacterDefinition>();
        public IReadOnlyList<CharacterDefinition> RegisteredCharacters => characterDefinitions;

        [Header("Scene References")]
        [SerializeField] private Transform[] characterTransforms = new Transform[3];
        [SerializeField] private SuperheroCameraController cameraController;
        [SerializeField] private ImprovedCameraController improvedCameraController;

        // Runtime states dictionary
        private Dictionary<PlayableCharacterID, CharacterRuntimeState> _runtimeStates = new Dictionary<PlayableCharacterID, CharacterRuntimeState>();
        private bool _isSwitching = false;

        // Events
        public event Action<PlayableCharacterID> OnCharacterSwitchStarted;
        public event Action<PlayableCharacterID> OnCharacterSwitchCompleted;
        public event Action<string> OnCharacterSwitchFailed;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            InitializeRegistry();
        }

        private void Start()
        {
            if (cameraController == null)
                cameraController = FindFirstObjectByType<SuperheroCameraController>();
            if (improvedCameraController == null)
                improvedCameraController = FindFirstObjectByType<ImprovedCameraController>();

            // Sync runtime states to actual scene spawn transforms so switching never teleports to stale offsets
            for (int i = 0; i < characterTransforms.Length; i++)
            {
                if (characterTransforms[i] != null && _runtimeStates.TryGetValue((PlayableCharacterID)i, out var st))
                {
                    st.SaveFromTransform(characterTransforms[i], Vector3.zero);
                }
            }

            // Ensure only active character has player control at startup
            ApplyControlToActiveCharacter(true);
        }

        private void Update()
        {
            // Direct hotkey character switching (1, 2, 3)
            if (GameInputManager.CurrentContext == InputContext.Gameplay)
            {
                if (GameInputManager.WasCharacterSlot1Triggered)
                    RequestSwitch(PlayableCharacterID.OfficerLourduraj);
                else if (GameInputManager.WasCharacterSlot2Triggered)
                    RequestSwitch(PlayableCharacterID.StrengthHeroRaj);
                else if (GameInputManager.WasCharacterSlot3Triggered)
                    RequestSwitch(PlayableCharacterID.WaterGirl);
            }
        }

        public void InitializeRegistry()
        {
            if (characterDefinitions.Count == 0)
            {
                characterDefinitions.Add(CharacterDefinition.CreateDefault(PlayableCharacterID.OfficerLourduraj));
                characterDefinitions.Add(CharacterDefinition.CreateDefault(PlayableCharacterID.StrengthHeroRaj));
                characterDefinitions.Add(CharacterDefinition.CreateDefault(PlayableCharacterID.WaterGirl));
            }

            // Spawn default initial runtime states spaced out in world
            Vector3[] spawnOffsets = new Vector3[]
            {
                new Vector3(0f, 0f, 0f),      // Officer Lourduraj: Town Center
                new Vector3(15f, 0f, 5f),     // Strength Hero Raj: Bazaar Alley
                new Vector3(-15f, 0f, 5f)     // Water Girl: Canal Promenade
            };

            for (int i = 0; i < characterDefinitions.Count; i++)
            {
                var def = characterDefinitions[i];
                if (!_runtimeStates.ContainsKey(def.CharacterID))
                {
                    _runtimeStates[def.CharacterID] = new CharacterRuntimeState(def.CharacterID, spawnOffsets[i]);
                }
            }
        }

        public CharacterDefinition GetDefinition(PlayableCharacterID id)
        {
            return characterDefinitions.Find(c => c.CharacterID == id);
        }

        public CharacterRuntimeState GetRuntimeState(PlayableCharacterID id)
        {
            if (_runtimeStates.TryGetValue(id, out var state))
                return state;
            return null;
        }

        public bool RequestSwitch(PlayableCharacterID targetID)
        {
            if (targetID == activeCharacterID)
                return true; // Already active

            if (_isSwitching)
            {
                OnCharacterSwitchFailed?.Invoke("Switch currently in progress.");
                return false;
            }

            if (GameInputManager.IsInputLocked)
            {
                OnCharacterSwitchFailed?.Invoke("Cannot switch characters during cutscenes or menus.");
                return false;
            }

            var targetState = GetRuntimeState(targetID);
            if (targetState == null || !targetState.IsUnlocked || !targetState.IsAvailableInMission)
            {
                OnCharacterSwitchFailed?.Invoke($"Character {targetID} is unavailable in this mission.");
                return false;
            }

            int targetIdx = (int)targetID;
            if (targetIdx < 0 || targetIdx >= characterTransforms.Length || characterTransforms[targetIdx] == null)
            {
                OnCharacterSwitchFailed?.Invoke($"Character {targetID} has no registered scene transform.");
                return false;
            }

            Transform targetTransform = characterTransforms[targetIdx];
            if (!float.IsFinite(targetTransform.position.x) || !float.IsFinite(targetTransform.position.y) || !float.IsFinite(targetTransform.position.z))
            {
                OnCharacterSwitchFailed?.Invoke($"Character {targetID} has non-finite world position.");
                return false;
            }

            if (targetTransform.GetComponent<CentralizedPlayerController>() == null)
            {
                OnCharacterSwitchFailed?.Invoke($"Character {targetID} missing CentralizedPlayerController.");
                return false;
            }

            StartCoroutine(ExecuteSwitchRoutine(targetID));
            return true;
        }

        public bool SwitchImmediate(PlayableCharacterID targetID)
        {
            if (targetID == activeCharacterID) return true;
            int idx = (int)targetID;
            if (idx < 0 || idx >= characterTransforms.Length || characterTransforms[idx] == null)
                return false;
            activeCharacterID = targetID;
            ApplyControlToActiveCharacter(false);
            GameInputManager.CurrentContext = InputContext.Gameplay;
            OnCharacterSwitchCompleted?.Invoke(targetID);
            return true;
        }

        private IEnumerator ExecuteSwitchRoutine(PlayableCharacterID targetID)
        {
            _isSwitching = true;
            OnCharacterSwitchStarted?.Invoke(targetID);

            // 1. Save current character state
            int oldIndex = (int)activeCharacterID;
            if (oldIndex >= 0 && oldIndex < characterTransforms.Length && characterTransforms[oldIndex] != null)
            {
                var curState = GetRuntimeState(activeCharacterID);
                var rb = characterTransforms[oldIndex].GetComponent<Rigidbody>();
                Vector3 vel = rb != null ? rb.linearVelocity : Vector3.zero;
                curState.SaveFromTransform(characterTransforms[oldIndex], vel);

                // Enable AI standby on old character
                var oldAI = characterTransforms[oldIndex].GetComponent<CharacterAIController>();
                if (oldAI != null) oldAI.SetStandby(true);

                // Disable player flight/locomotion controllers on old character
                var flight = characterTransforms[oldIndex].GetComponent<SuperheroFlightController>();
                if (flight != null) flight.enabled = false;

                var pc = characterTransforms[oldIndex].GetComponent<CentralizedPlayerController>();
                if (pc != null) pc.ResetMotion();
            }

            // 2. Set new active ID
            activeCharacterID = targetID;
            int newIndex = (int)targetID;

            // 3. Setup new character
            if (newIndex >= 0 && newIndex < characterTransforms.Length && characterTransforms[newIndex] != null)
            {
                var newTrans = characterTransforms[newIndex];
                var newState = GetRuntimeState(targetID);
                newState.ApplyToTransform(newTrans);

                // Disable AI on new character
                var newAI = newTrans.GetComponent<CharacterAIController>();
                if (newAI != null) newAI.SetStandby(false);

                // Enable player controllers
                var flight = newTrans.GetComponent<SuperheroFlightController>();
                if (flight != null) flight.enabled = true;

                // Retarget Camera with smooth damping (supports both camera rigs without duplicating cameras)
                if (improvedCameraController != null)
                    improvedCameraController.SetTarget(newTrans);
                else if (cameraController != null)
                    cameraController.SetTarget(newTrans);
            }

            yield return new WaitForSecondsRealtime(0.15f);

            _isSwitching = false;
            OnCharacterSwitchCompleted?.Invoke(targetID);
            Debug.Log($"[CharacterSwitchManager] Switched active character to: {targetID}");
        }

        public void RegisterCharacterTransform(PlayableCharacterID id, Transform t)
        {
            int idx = (int)id;
            if (idx >= 0 && idx < characterTransforms.Length)
            {
                characterTransforms[idx] = t;
                if (t != null && _runtimeStates.TryGetValue(id, out var st))
                {
                    st.SaveFromTransform(t, Vector3.zero);
                }
            }
        }

        private void ApplyControlToActiveCharacter(bool initial)
        {
            for (int i = 0; i < characterTransforms.Length; i++)
            {
                if (characterTransforms[i] == null) continue;
                bool isActive = (i == (int)activeCharacterID);

                var ai = characterTransforms[i].GetComponent<CharacterAIController>();
                if (ai != null) ai.SetStandby(!isActive);

                var flight = characterTransforms[i].GetComponent<SuperheroFlightController>();
                if (flight != null) flight.enabled = isActive;

                if (isActive)
                {
                    if (improvedCameraController != null)
                        improvedCameraController.SetTarget(characterTransforms[i]);
                    else if (cameraController != null)
                        cameraController.SetTarget(characterTransforms[i]);
                }
            }
        }
    }
}
