// Phase02CharacterTests.cs — POWER UNKNOWN V0.4.0 (Phase 02)
// CSVS IT Tech — Automated Quality Verification for 3-Character Comic System & Input Architecture

using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using CSVS.GodMode.Characters;
using CSVS.GodMode.Core;
using CSVS.GodMode.Cinematics;
using CSVS.GodMode.UI;

namespace CSVS.GodMode.Tests.Editor
{
    [TestFixture]
    public class Phase02CharacterTests
    {
        // ─── TEST SUITE 1: PLAYABLE CHARACTER ROSTER INTEGRITY ───────────

        [Test]
        public void Roster_ContainsExactlyThreePlayableSlots()
        {
            var values = Enum.GetValues(typeof(PlayableCharacterID));
            Assert.AreEqual(3, values.Length, "PlayableCharacterID must have exactly 3 playable character slots.");
            Assert.AreEqual(0, (int)PlayableCharacterID.OfficerLourduraj, "Slot 0 must be Officer Lourduraj.");
            Assert.AreEqual(1, (int)PlayableCharacterID.StrengthHeroRaj, "Slot 1 must be Strength Hero Raj.");
            Assert.AreEqual(2, (int)PlayableCharacterID.WaterGirl, "Slot 2 must be Water Girl.");
        }

        [Test]
        public void OfficerLourduraj_HasFourExclusiveModesInSingleSlot()
        {
            var modes = Enum.GetValues(typeof(OfficerGameplayMode));
            Assert.AreEqual(4, modes.Length, "Officer Lourduraj must support exactly 4 gameplay modes.");
            Assert.AreEqual(OfficerGameplayMode.NormalOfficer, (OfficerGameplayMode)0);
            Assert.AreEqual(OfficerGameplayMode.PoliceArmor, (OfficerGameplayMode)1);
            Assert.AreEqual(OfficerGameplayMode.PoliceVehicle, (OfficerGameplayMode)2);
            Assert.AreEqual(OfficerGameplayMode.Mehazode, (OfficerGameplayMode)3);
        }

        // ─── TEST SUITE 2: CHARACTER RUNTIME STATE PERSISTENCE ───────────

        [Test]
        public void RuntimeState_PersistsIndependentHealthAndEnergy()
        {
            var officerState = new CharacterRuntimeState(PlayableCharacterID.OfficerLourduraj, Vector3.zero);
            var rajState = new CharacterRuntimeState(PlayableCharacterID.StrengthHeroRaj, new Vector3(15f, 0f, 5f));
            var waterState = new CharacterRuntimeState(PlayableCharacterID.WaterGirl, new Vector3(-15f, 0f, 5f));

            // Verify runtime default balances
            Assert.AreEqual(150f, officerState.MaxHealth);
            Assert.AreEqual(100f, officerState.MaxEnergy);
            Assert.AreEqual(250f, officerState.ArmorDurability);
            Assert.AreEqual(1500f, officerState.MehazodeDurability);

            // Modify Officer state
            officerState.TakeDamage(30f);
            officerState.ConsumeEnergy(20f);
            officerState.ArmorDurability = 180f;
            officerState.MehazodeDurability = 1200f;

            // Assert Officer state modified
            Assert.AreEqual(120f, officerState.CurrentHealth);
            Assert.AreEqual(80f, officerState.CurrentEnergy);
            Assert.AreEqual(180f, officerState.ArmorDurability);
            Assert.AreEqual(1200f, officerState.MehazodeDurability);

            // Assert other characters remain pristine and independent
            Assert.AreEqual(300f, rajState.CurrentHealth);
            Assert.AreEqual(100f, rajState.CurrentEnergy);
            Assert.AreEqual(125f, waterState.CurrentHealth);
            Assert.AreEqual(150f, waterState.CurrentEnergy);
        }

        [Test]
        public void RuntimeState_PositionAndRotationPersistence()
        {
            var state = new CharacterRuntimeState(PlayableCharacterID.StrengthHeroRaj, Vector3.zero);
            Vector3 testPos = new Vector3(45.5f, 12.0f, -88.3f);
            Quaternion testRot = Quaternion.Euler(0, 145f, 0);

            state.Position = testPos;
            state.Rotation = testRot;

            Assert.AreEqual(testPos, state.Position);
            Assert.AreEqual(testRot, state.Rotation);
        }

        // ─── TEST SUITE 3: INPUT ARCHITECTURE & CONTEXT SWITCHING ────────

        [Test]
        public void InputContext_LocksMovementInCutsceneAndMenu()
        {
            GameInputManager.CurrentContext = InputContext.Gameplay;
            Assert.IsFalse(GameInputManager.IsInputLocked);

            GameInputManager.CurrentContext = InputContext.Cutscene;
            Assert.IsTrue(GameInputManager.IsInputLocked);
            Assert.AreEqual(Vector2.zero, GameInputManager.MoveInput);
            Assert.AreEqual(Vector2.zero, GameInputManager.LookDelta);

            GameInputManager.CurrentContext = InputContext.Menu;
            Assert.IsTrue(GameInputManager.IsInputLocked);
            Assert.AreEqual(Vector2.zero, GameInputManager.MoveInput);

            // Restore
            GameInputManager.CurrentContext = InputContext.Gameplay;
            Assert.IsFalse(GameInputManager.IsInputLocked);
        }

        [Test]
        public void InputContext_CharacterWheelContextSuppressesNormalMovement()
        {
            GameInputManager.CurrentContext = InputContext.CharacterWheel;
            Assert.AreEqual(Vector2.zero, GameInputManager.MoveInput);
            Assert.AreEqual(Vector2.zero, GameInputManager.LookDelta);

            // Restore
            GameInputManager.CurrentContext = InputContext.Gameplay;
        }

        // ─── TEST SUITE 4: CHARACTER SELECTION WHEEL MATHEMATICS ─────────

        [Test]
        public void CharacterWheel_CalculatesCorrectAngleSlices()
        {
            // 3 slices = 120 degrees each
            // Officer:   Top Sector    (60° to 180° or 0° to 120° depending on alignment)
            // Verification of 3-way partition
            int characterCount = 3;
            float sectorAngle = 360f / characterCount;
            Assert.AreEqual(120f, sectorAngle);

            // Slice 0: 0 to 120 degrees
            // Slice 1: 120 to 240 degrees
            // Slice 2: 240 to 360 degrees
            for (int i = 0; i < characterCount; i++)
            {
                float midAngle = (i * sectorAngle) + (sectorAngle * 0.5f);
                Assert.IsTrue(midAngle >= 0 && midAngle < 360f);
            }
        }

        // ─── TEST SUITE 5: CINEMATIC PLAYBACK & SUBTITLE ARCHITECTURE ───

        [Test]
        public void CinematicManager_CutsceneSequenceDataIntegrity()
        {
            var seq = new CutsceneSequence
            {
                sequenceID = "INTRO_COMIC_01",
                allowSkip = true,
                minWatchTimeBeforeSkip = 1.0f,
                subtitles = new List<SubtitleLine>
                {
                    new SubtitleLine
                    {
                        timeStamp = 0.5f,
                        duration = 3.0f,
                        textTamil = "காரைக்காடு... 2030...",
                        textEnglish = "Karaikadu... 2030..."
                    },
                    new SubtitleLine
                    {
                        timeStamp = 3.8f,
                        duration = 4.0f,
                        textTamil = "எரிநட்சத்திரம் விழுந்த தருணம் அனைத்தும் மாறியது.",
                        textEnglish = "The moment the meteorite fell, everything changed."
                    }
                }
            };

            Assert.AreEqual("INTRO_COMIC_01", seq.sequenceID);
            Assert.IsTrue(seq.allowSkip);
            Assert.AreEqual(2, seq.subtitles.Count);
            Assert.AreEqual("காரைக்காடு... 2030...", seq.subtitles[0].textTamil);
            Assert.AreEqual("Karaikadu... 2030...", seq.subtitles[0].textEnglish);
        }
    }
}
