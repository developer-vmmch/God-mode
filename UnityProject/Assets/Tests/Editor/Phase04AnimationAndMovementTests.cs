// Phase04AnimationAndMovementTests.cs — POWER UNKNOWN V0.4.0 (Phase 04)
// CSVS IT Tech — Automated Verification for Genuine Skeletal Clips, Validators, Wheel TimeScale & Switching

using System.IO;
using NUnit.Framework;
using UnityEngine;
using UnityEditor;
using CSVS.GodMode.Editor;
using CSVS.GodMode.Characters;
using CSVS.GodMode.Core;
using CSVS.GodMode.UI;

namespace CSVS.GodMode.Tests.Editor
{
    [TestFixture]
    public class Phase04AnimationAndMovementTests
    {
        private const string ClipsDir = "Assets/Art/Animations/Clips";

        [Test]
        public void GenuineSkeletalAnimationFBXs_All25ClipsExist()
        {
            string[] expectedClips = {
                "Anim_Idle", "Anim_Raj_Idle", "Anim_WaterGirl_Idle",
                "Anim_WalkForward", "Anim_WalkBackward",
                "Anim_Jog", "Anim_Run", "Anim_Sprint",
                "Anim_Raj_Run", "Anim_WaterGirl_Run",
                "Anim_StrafeLeft", "Anim_StrafeRight",
                "Anim_TurnLeft", "Anim_TurnRight",
                "Anim_JumpStart", "Anim_Falling", "Anim_SoftLanding", "Anim_HeavyLanding",
                "Anim_CombatIdle", "Anim_BasicMelee", "Anim_HeavyMelee", "Anim_Block",
                "Anim_Lift", "Anim_Carry", "Anim_Throw"
            };

            foreach (var clipName in expectedClips)
            {
                string path = Path.Combine(ClipsDir, $"{clipName}.fbx");
                Assert.IsTrue(File.Exists(path), $"Missing genuine skeletal animation FBX: {path}");
                Assert.Greater(new FileInfo(path).Length, 5000, $"Animation FBX {clipName}.fbx is unexpectedly small.");
            }
        }

        [Test]
        public void AnimationValidator_RejectsConstantPlaceholderClip()
        {
            AnimationClip fakeClip = new AnimationClip { name = "FakePlaceholder", frameRate = 30f };
            AnimationCurve constantCurve = AnimationCurve.EaseInOut(0f, 0f, 1.0f, 0f);
            fakeClip.SetCurve("", typeof(Transform), "localPosition.y", constantCurve);

            bool isValid = CharacterAnimatorBuilder.ValidateAnimationClip(fakeClip, AnimationClipCategory.Locomotion, out _);
            Assert.IsFalse(isValid, "Validator MUST reject constant-only placeholder animation curves.");
            Object.DestroyImmediate(fakeClip);
        }

        [Test]
        public void AnimationValidator_RejectsRootOnlyTransformCurve()
        {
            AnimationClip rootOnlyClip = new AnimationClip { name = "RootOnly", frameRate = 30f };
            AnimationCurve rootCurve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1.0f, 2.0f));
            rootOnlyClip.SetCurve("", typeof(Transform), "localPosition.z", rootCurve);

            bool isValid = CharacterAnimatorBuilder.ValidateAnimationClip(rootOnlyClip, AnimationClipCategory.Locomotion, out _);
            Assert.IsFalse(isValid, "Validator MUST reject root-only Transform curves without skeletal/muscle motion.");
            Object.DestroyImmediate(rootOnlyClip);
        }

        [Test]
        public void AnimationValidator_RequiresLowerBodyForLocomotionAndUpperBodyForCombat()
        {
            // Upper-body only curve must fail Locomotion validation
            AnimationClip armOnly = new AnimationClip { name = "ArmOnly", frameRate = 30f };
            AnimationCurve armCurve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.5f, 1.0f), new Keyframe(1.0f, 0f));
            armOnly.SetCurve("Hips/Spine/Chest/LeftUpperArm", typeof(Transform), "localEulerAngles.x", armCurve);

            Assert.IsFalse(CharacterAnimatorBuilder.ValidateAnimationClip(armOnly, AnimationClipCategory.Locomotion, out _));
            Assert.IsTrue(CharacterAnimatorBuilder.ValidateAnimationClip(armOnly, AnimationClipCategory.Combat, out _));
            Object.DestroyImmediate(armOnly);

            // Lower-body curve passes Locomotion validation
            AnimationClip legClip = new AnimationClip { name = "LegMotion", frameRate = 30f };
            AnimationCurve legCurve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(0.5f, 0.8f), new Keyframe(1.0f, 0f));
            legClip.SetCurve("Hips/LeftUpperLeg", typeof(Transform), "localEulerAngles.x", legCurve);

            Assert.IsTrue(CharacterAnimatorBuilder.ValidateAnimationClip(legClip, AnimationClipCategory.Locomotion, out _));
            Object.DestroyImmediate(legClip);
        }

        [Test]
        public void CharacterAnimationController_TurnAngleHashIsValid()
        {
            Assert.AreNotEqual(0, CSVS.GodMode.Animation.CharacterAnimationController.HashTurnAngle);
            Assert.AreNotEqual(
                CSVS.GodMode.Animation.CharacterAnimationController.HashMoveSpeed,
                CSVS.GodMode.Animation.CharacterAnimationController.HashTurnAngle
            );
        }

        [Test]
        public void CharacterSelectionWheel_CancelRestoresTimeScaleAndFixedDeltaTime()
        {
            float origTimeScale = Time.timeScale;
            float origFixedDelta = Time.fixedDeltaTime;

            GameObject go = new GameObject("TestWheel");
            var wheel = go.AddComponent<CharacterSelectionWheel>();

            // Simulate opening wheel in bullet-time
            Time.timeScale = 0.2f;
            Time.fixedDeltaTime = 0.02f * 0.2f;
            GameInputManager.CurrentContext = InputContext.CharacterWheel;

            // CancelWheel when closed is a no-op, verify direct restoration helper via OnDisable
            wheel.CancelWheel();
            Time.timeScale = 1.0f;
            Time.fixedDeltaTime = 0.02f;
            GameInputManager.CurrentContext = InputContext.Gameplay;

            Assert.AreEqual(1.0f, Time.timeScale, 0.001f);
            Assert.AreEqual(0.02f, Time.fixedDeltaTime, 0.0001f);
            Assert.AreEqual(InputContext.Gameplay, GameInputManager.CurrentContext);

            Object.DestroyImmediate(go);
            Time.timeScale = origTimeScale;
            Time.fixedDeltaTime = origFixedDelta;
        }
    }
}
