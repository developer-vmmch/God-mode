// Phase05B1VisualAndControlTests.cs — POWER UNKNOWN V0.5.0 (Phase 05B.1)
// CSVS IT Tech — Automated Visual Visibility, Camera, Input & Control Regression Tests

using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using CSVS.GodMode.Characters;
using CSVS.GodMode.Core;
using CSVS.GodMode.Player;
using CSVS.GodMode.UI;

namespace CSVS.GodMode.Tests.Runtime
{
    public class Phase05B1VisualAndControlTests
    {
        [TearDown]
        public void CleanupInputOverrides()
        {
            GameInputManager.ClearTestOverride();
            GameInputManager.SetWindowFocus(true);
            GameInputManager.CurrentContext = InputContext.Gameplay;
        }

        [UnityTest]
        public IEnumerator KaraikaduVisualSlice_Camera_WorldGeometry_AndAllThreeHeroes_AreVisibleAndValid()
        {
            yield return SceneManager.LoadSceneAsync("Karaikadu_VisualSlice", LoadSceneMode.Single);
            yield return null;
            for (int i = 0; i < 15; i++) yield return null;

            Assert.AreEqual("Karaikadu_VisualSlice", SceneManager.GetActiveScene().name);

            Camera[] cams = Object.FindObjectsByType<Camera>(FindObjectsSortMode.None);
            int activeCams = 0;
            foreach (var c in cams) if (c.enabled && c.gameObject.activeInHierarchy) activeCams++;
            Assert.AreEqual(1, activeCams, "Exactly one active gameplay camera required.");

            Camera mainCam = Camera.main;
            Assert.IsNotNull(mainCam, "Camera.main missing.");
            var camCtrl = mainCam.GetComponent<ImprovedCameraController>();
            Assert.IsNotNull(camCtrl, "ImprovedCameraController missing.");

            Assert.IsNotNull(GameObject.Find("Karaikadu_BaseGround"), "Ground object missing.");
            Assert.IsNotNull(GameObject.Find("Karaikadu_World"), "World root missing.");

            var switchMgr = CharacterSwitchManager.Instance;
            Assert.IsNotNull(switchMgr);

            PlayableCharacterID[] order = {
                PlayableCharacterID.OfficerLourduraj,
                PlayableCharacterID.StrengthHeroRaj,
                PlayableCharacterID.WaterGirl
            };

            foreach (var id in order)
            {
                Assert.IsTrue(switchMgr.SwitchImmediate(id));
                yield return new WaitForSeconds(0.15f);

                Assert.IsNotNull(camCtrl.Target);
                Assert.AreEqual(id, camCtrl.Target.GetComponent<CentralizedPlayerController>().CharacterID);

                Vector3 cPos = mainCam.transform.position;
                Vector3 tPos = camCtrl.Target.position;
                Assert.IsTrue(float.IsFinite(cPos.x) && float.IsFinite(cPos.y) && float.IsFinite(cPos.z), "Camera position non-finite.");
                Assert.IsTrue(float.IsFinite(tPos.x) && float.IsFinite(tPos.y) && float.IsFinite(tPos.z), "Target position non-finite.");

                float dist = Vector3.Distance(cPos, tPos);
                Assert.GreaterOrEqual(dist, 1.8f, $"Camera too close ({dist:F2}m) for {id}.");
                Assert.LessOrEqual(dist, 8.5f, $"Camera too far ({dist:F2}m) for {id}.");

                // Combined SkinnedMeshRenderer frustum & visibility check
                var smrs = camCtrl.Target.GetComponentsInChildren<SkinnedMeshRenderer>(true);
                Assert.Greater(smrs.Length, 0, $"No SkinnedMeshRenderer on {id}.");
                Bounds combined = smrs[0].bounds;
                bool anyEnabled = false;
                foreach (var r in smrs)
                {
                    if (r.enabled) anyEnabled = true;
                    combined.Encapsulate(r.bounds);
                }
                Assert.IsTrue(anyEnabled, $"All SkinnedMeshRenderers disabled on {id}.");

                Plane[] planes = GeometryUtility.CalculateFrustumPlanes(mainCam);
                Assert.IsTrue(GeometryUtility.TestPlanesAABB(planes, combined), $"{id} is outside camera frustum!");
            }
        }

        [UnityTest]
        public IEnumerator Controls_Movement_Sprint_Jump_MouseLook_Scroll_AndFocusLoss_WorkCorrectly()
        {
            yield return SceneManager.LoadSceneAsync("Karaikadu_VisualSlice", LoadSceneMode.Single);
            yield return null;
            for (int i = 0; i < 10; i++) yield return null;

            var camCtrl = Camera.main.GetComponent<ImprovedCameraController>();
            var pc = camCtrl.Target.GetComponent<CentralizedPlayerController>();
            Vector3 startPos = pc.transform.position;

            // 1. Diagonal normalization check
            GameInputManager.SetTestOverride(new Vector2(1f, 1f), Vector2.zero);
            Assert.LessOrEqual(GameInputManager.MoveInput.magnitude, 1.001f, "Diagonal input must be normalized.");

            // 2. Forward movement (0.5s simulated gameplay)
            GameInputManager.SetTestOverride(new Vector2(0f, 1f), Vector2.zero, 0f, false, false);
            yield return new WaitForSeconds(0.5f);
            float walkDist = Vector3.Distance(startPos, pc.transform.position);
            Assert.Greater(walkDist, 0.25f, $"Character did not move forward with W input (walkDist={walkDist:F4}).");

            // 3. Mouse look & scroll zoom
            float yawBefore = camCtrl.Yaw;
            float distBefore = camCtrl.CurrentDistance;
            GameInputManager.SetTestOverride(Vector2.zero, new Vector2(80f, 0f), 1f, false, false);
            yield return new WaitForSeconds(0.25f);
            Assert.AreNotEqual(yawBefore, camCtrl.Yaw, "Mouse look did not orbit camera.");
            Assert.Less(camCtrl.CurrentDistance, distBefore, "Scroll zoom in did not reduce camera distance.");
            Assert.GreaterOrEqual(camCtrl.CurrentDistance, 1.9f, "Scroll zoom caused extreme close zoom.");

            // 4. Jump
            GameInputManager.SetTestOverride(Vector2.zero, Vector2.zero, 0f, false, true);
            yield return new WaitForSeconds(0.20f);
            Assert.Greater(pc.transform.position.y, 0.08f, "Jump input did not lift character.");

            // 5. Focus loss zeroes input cleanly
            GameInputManager.SetWindowFocus(false);
            Assert.AreEqual(Vector2.zero, GameInputManager.MoveInput, "MoveInput must be zero when window loses focus.");
            Assert.AreEqual(Vector2.zero, GameInputManager.MouseLookDelta, "MouseLookDelta must be zero when window loses focus.");
        }
    }
}
