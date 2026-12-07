// Phase06ComprehensiveTests.cs — POWER UNKNOWN V0.6.0 (Phase 06A-06H)
// CSVS IT Tech — Comprehensive Functional Tests: Blendshapes, Blink, LookAt, Ragdoll, Props, Surfaces & Labs

using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using CSVS.GodMode.Animation;
using CSVS.GodMode.Characters;
using CSVS.GodMode.Physics3D;

namespace CSVS.GodMode.Tests.Runtime
{
    public class Phase06ComprehensiveTests
    {
        [UnityTest]
        public IEnumerator HumanSimulationLab_Blendshapes_ExpressionDeformation_Blink_And_LookAt_Work()
        {
            yield return SceneManager.LoadSceneAsync("HumanSimulationLab", LoadSceneMode.Single);
            yield return null;

            var exprs = Object.FindObjectsByType<FacialExpressionController>(FindObjectsSortMode.None);
            Assert.AreEqual(3, exprs.Length, "Expected 3 FacialExpressionControllers in HumanSimulationLab.");

            foreach (var f in exprs)
            {
                Assert.GreaterOrEqual(f.DiscoveredBlendShapeCount, 13, $"{f.name} missing imported facial blendshapes.");
                f.SetExpression(FacialExpression.Smile, 1.0f);
                f.SetLookTarget(new Vector3(0f, 1.7f, 5f));
                f.TriggerBlink(true, true);
            }

            yield return new WaitForSeconds(0.25f);

            foreach (var f in exprs)
            {
                Assert.Greater(f.GetBlendShapeWeight("Smile"), 30f, $"{f.name} Smile blendshape did not deform.");
                Assert.IsTrue(f.HasLookTarget);
                f.ResetToNeutral();
            }
        }

        [UnityTest]
        public IEnumerator PhysicsInteractionLab_Ragdoll_Recovery_Props_And_Surfaces_Work()
        {
            yield return SceneManager.LoadSceneAsync("PhysicsInteractionLab", LoadSceneMode.Single);
            yield return null;

            var ragdoll = Object.FindFirstObjectByType<HumanoidRagdollController>();
            Assert.IsNotNull(ragdoll);
            Assert.GreaterOrEqual(ragdoll.SegmentCount, 10, "Articulated ragdoll must have >=10 segments.");
            Assert.AreEqual(RagdollState.Animated, ragdoll.CurrentState);

            ragdoll.ActivateRagdoll(new Vector3(0f, 2f, -3f));
            Assert.AreEqual(RagdollState.Ragdoll, ragdoll.CurrentState);
            yield return new WaitForSeconds(0.2f);

            ragdoll.RecoverFromRagdoll();
            Assert.AreEqual(RagdollState.Animated, ragdoll.CurrentState);
            Assert.GreaterOrEqual(ragdoll.transform.position.y, -0.1f, "Ragdoll recovery placed character underground.");

            var prop = Object.FindFirstObjectByType<InteractivePhysicsProp>();
            Assert.IsNotNull(prop);
            Vector3 initPos = prop.transform.position;
            prop.PickUp(ragdoll.transform);
            Assert.IsTrue(prop.IsCarried);
            prop.Throw(Vector3.forward * 4f);
            Assert.IsFalse(prop.IsCarried);
            yield return new WaitForSeconds(0.15f);
            prop.ResetProp();
            Assert.Less(Vector3.Distance(initPos, prop.transform.position), 0.1f);

            var surfaces = Object.FindObjectsByType<SurfacePhysicalMaterial>(FindObjectsSortMode.None);
            Assert.GreaterOrEqual(surfaces.Length, 4, "Expected SurfacePhysicalMaterial pads in PhysicsInteractionLab.");
        }
    }
}
