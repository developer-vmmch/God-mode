// CharacterRuntimeState.cs — POWER UNKNOWN
// Independent persistent state container for each playable character.
// Guarantees zero loss of health, energy, position or mode during character switching.

using System;
using UnityEngine;

namespace CSVS.GodMode.Characters
{
    [Serializable]
    public class CharacterRuntimeState
    {
        public PlayableCharacterID CharacterID;

        [Header("Transform")]
        public Vector3 Position;
        public Quaternion Rotation = Quaternion.identity;
        public Vector3 Velocity;

        [Header("Vitals")]
        public float CurrentHealth;
        public float MaxHealth;
        public float CurrentEnergy;
        public float MaxEnergy;

        [Header("Officer Lourduraj Specific Modes & Durabilities")]
        public OfficerGameplayMode CurrentOfficerMode = OfficerGameplayMode.NormalOfficer;
        public float ArmorDurability = 250f;
        public float MaxArmorDurability = 250f;
        public float MehazodeDurability = 1500f;
        public float MaxMehazodeDurability = 1500f;

        [Header("Activity & Status")]
        public bool IsInVehicle = false;
        public string CurrentVehicleName = "";
        public string CurrentActivity = "Idle";
        public bool IsUnlocked = true;
        public bool IsAvailableInMission = true;

        public event Action<float, float> OnHealthChanged;
        public event Action<float, float> OnEnergyChanged;

        public CharacterRuntimeState(PlayableCharacterID id, Vector3 spawnPosition)
        {
            CharacterID = id;
            Position = spawnPosition;
            Rotation = Quaternion.identity;
            Velocity = Vector3.zero;

            switch (id)
            {
                case PlayableCharacterID.OfficerLourduraj:
                    MaxHealth = 150f;
                    CurrentHealth = 150f;
                    MaxEnergy = 100f;
                    CurrentEnergy = 100f;
                    CurrentOfficerMode = OfficerGameplayMode.NormalOfficer;
                    break;

                case PlayableCharacterID.StrengthHeroRaj:
                    MaxHealth = 300f; // Tankier baseline
                    CurrentHealth = 300f;
                    MaxEnergy = 100f;
                    CurrentEnergy = 100f;
                    break;

                case PlayableCharacterID.WaterGirl:
                    MaxHealth = 125f;
                    CurrentHealth = 125f;
                    MaxEnergy = 150f; // Higher energy capacity for elemental attacks
                    CurrentEnergy = 150f;
                    break;
            }
        }

        public void SaveFromTransform(Transform t, Vector3 vel)
        {
            if (t == null) return;
            Position = t.position;
            Rotation = t.rotation;
            Velocity = vel;
        }

        public void ApplyToTransform(Transform t)
        {
            if (t == null) return;
            var cc = t.GetComponent<CharacterController>();
            bool wasEnabled = cc != null && cc.enabled;
            if (wasEnabled) cc.enabled = false;
            t.position = Position;
            t.rotation = Rotation;
            if (wasEnabled) cc.enabled = true;
        }

        public void TakeDamage(float amount)
        {
            CurrentHealth = Mathf.Max(0f, CurrentHealth - amount);
            OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
        }

        public void Heal(float amount)
        {
            CurrentHealth = Mathf.Min(MaxHealth, CurrentHealth + amount);
            OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
        }

        public bool ConsumeEnergy(float amount)
        {
            if (CurrentEnergy >= amount)
            {
                CurrentEnergy -= amount;
                OnEnergyChanged?.Invoke(CurrentEnergy, MaxEnergy);
                return true;
            }
            return false;
        }

        public void RechargeEnergy(float amount)
        {
            CurrentEnergy = Mathf.Min(MaxEnergy, CurrentEnergy + amount);
            OnEnergyChanged?.Invoke(CurrentEnergy, MaxEnergy);
        }
    }
}
