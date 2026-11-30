// CharacterDefinition.cs — POWER UNKNOWN
// Modular character configuration for the three official playable heroes.

using System;
using UnityEngine;

namespace CSVS.GodMode.Characters
{
    [Serializable]
    public class CharacterMovementProfile
    {
        [Header("Locomotion Speeds (m/s)")]
        public float WalkSpeed   = 2.0f;
        public float JogSpeed    = 3.5f;
        public float RunSpeed    = 5.5f;
        public float SprintSpeed = 7.0f;
        public float JumpForce   = 7.5f;

        [Header("Responsiveness & Physics")]
        public float Acceleration  = 18.0f;
        public float Deceleration  = 22.0f;
        public float RotationSpeed = 14.0f;
        public float CharacterMass = 75.0f;
        public float StepOffset    = 0.35f;
    }

    [Serializable]
    public class CharacterAbilityProfile
    {
        public string PrimaryAbilityName;
        public string SecondaryAbilityName;
        public string SpecialAbilityName;
        public string TransformModeName;
        public float MaxEnergy = 100f;
        public float EnergyRechargeRate = 15f; // per second
    }

    [Serializable]
    public class CharacterCameraProfile
    {
        public float DefaultDistance = 3.6f;
        public Vector3 ShoulderOffset = new Vector3(0.35f, 1.45f, 0f);
        public float FieldOfView = 65f;
        public float MinPitch = -65f;
        public float MaxPitch = 75f;
        public float FollowDamping = 12.0f;
    }

    [Serializable]
    public class CharacterDefinition
    {
        public PlayableCharacterID CharacterID;
        public string DisplayName;
        public string Codename;
        [TextArea(2, 4)]
        public string Biography;
        public Color ThemeColor = Color.cyan;

        public CharacterMovementProfile Movement = new CharacterMovementProfile();
        public CharacterAbilityProfile  Abilities = new CharacterAbilityProfile();
        public CharacterCameraProfile   CameraSettings = new CharacterCameraProfile();

        public bool IsInitiallyUnlocked = true;
        public bool IsInitiallyAvailable = true;

        public static CharacterDefinition CreateDefault(PlayableCharacterID id)
        {
            var def = new CharacterDefinition { CharacterID = id };
            switch (id)
            {
                case PlayableCharacterID.OfficerLourduraj:
                    def.DisplayName = "Officer Lourduraj";
                    def.Codename = "Guardian of Karaikadu";
                    def.Biography = "Veteran Karaikadu police officer equipped with prototype blue-and-black powered armor and transformable Mehazode combat platform with Kevin AI assistance.";
                    def.ThemeColor = new Color(0.1f, 0.45f, 0.95f); // Deep Cobalt/Navy
                    def.Movement.WalkSpeed = 2.0f;
                    def.Movement.JogSpeed = 3.6f;
                    def.Movement.RunSpeed = 5.5f;
                    def.Movement.SprintSpeed = 7.2f;
                    def.Movement.CharacterMass = 80f;
                    def.Abilities.PrimaryAbilityName = "Tactical Energy Blaster";
                    def.Abilities.SecondaryAbilityName = "Kevin AI Scan";
                    def.Abilities.SpecialAbilityName = "Operation Glassing Beam";
                    def.Abilities.TransformModeName = "Police Armor / Mehazode";
                    def.CameraSettings.DefaultDistance = 3.8f;
                    def.CameraSettings.ShoulderOffset = new Vector3(0.35f, 1.45f, 0f);
                    break;

                case PlayableCharacterID.StrengthHeroRaj:
                    def.DisplayName = "Strength Hero Raj";
                    def.Codename = "The Iron Titan";
                    def.Biography = "Arul Raj — extraordinarily muscular human superhero in black and gold armor, capable of ground-shattering seismic strikes, lifting massive debris, and civilian rescue.";
                    def.ThemeColor = new Color(0.95f, 0.75f, 0.1f); // Gold / Black
                    def.Movement.WalkSpeed = 1.9f;
                    def.Movement.JogSpeed = 3.3f;
                    def.Movement.RunSpeed = 5.2f;
                    def.Movement.SprintSpeed = 6.8f;
                    def.Movement.Acceleration = 15.0f;
                    def.Movement.Deceleration = 20.0f;
                    def.Movement.CharacterMass = 110f; // Distinct heavy presence
                    def.Abilities.PrimaryAbilityName = "Seismic Shockwave Punch";
                    def.Abilities.SecondaryAbilityName = "Super Strength Heavy Grab";
                    def.Abilities.SpecialAbilityName = "Ground Impact Cataclysm";
                    def.Abilities.TransformModeName = "Kinetic Overcharge";
                    def.CameraSettings.DefaultDistance = 4.2f;
                    def.CameraSettings.ShoulderOffset = new Vector3(0.45f, 1.6f, 0f);
                    break;

                case PlayableCharacterID.WaterGirl:
                    def.DisplayName = "Water Girl";
                    def.Codename = "Aquatic Tempest";
                    def.Biography = "Original female elemental superhero with azure hair and costume. Manipulates coastal water currents, creates defensive hydro-barriers, and executes Operation Freeze.";
                    def.ThemeColor = new Color(0.0f, 0.85f, 0.95f); // Cyan / Ocean Blue
                    def.Movement.WalkSpeed = 2.1f;
                    def.Movement.JogSpeed = 3.8f;
                    def.Movement.RunSpeed = 5.8f;
                    def.Movement.SprintSpeed = 7.5f;
                    def.Movement.Acceleration = 22.0f; // Smooth and graceful
                    def.Movement.Deceleration = 24.0f;
                    def.Movement.CharacterMass = 60f;
                    def.Abilities.PrimaryAbilityName = "Hydro-Kinetic Torrent";
                    def.Abilities.SecondaryAbilityName = "Water Shield Barrier";
                    def.Abilities.SpecialAbilityName = "Operation Freeze Cryo-Tide";
                    def.Abilities.TransformModeName = "Aquatic Glide";
                    def.CameraSettings.DefaultDistance = 3.5f;
                    def.CameraSettings.ShoulderOffset = new Vector3(0.3f, 1.35f, 0f);
                    break;
            }
            return def;
        }
    }
}
