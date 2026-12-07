// Phase06LabInspectorHUD.cs — POWER UNKNOWN V0.6.0 (Phase 06A/06C/06F/06H)
// CSVS IT Tech — Developer Inspection & Scene Switcher Overlay (HumanSimulationLab / PhysicsInteractionLab / Karaikadu)

using UnityEngine;
using UnityEngine.SceneManagement;
using CSVS.GodMode.Animation;
using CSVS.GodMode.Characters;
using CSVS.GodMode.Physics3D;

namespace CSVS.GodMode.UI
{
    public class Phase06LabInspectorHUD : MonoBehaviour
    {
        [SerializeField] private bool showLabPanel = true;
        private bool _isPhysicsLab = false;

        private void Awake()
        {
            string s = SceneManager.GetActiveScene().name;
            _isPhysicsLab = s.Contains("Physics");
        }

        private void OnGUI()
        {
            if (!showLabPanel) return;

            GUI.Box(new Rect(18f, 150f, 250f, _isPhysicsLab ? 230f : 270f),
                _isPhysicsLab ? "PHYSICS INTERACTION LAB (06F)" : "HUMAN SIMULATION LAB (06A-06C)");

            float y = 180f;
            if (GUI.Button(new Rect(28f, y, 230f, 26f), "Return to Karaikadu Street"))
                SceneManager.LoadScene("Karaikadu_VisualSlice");
            y += 30f;

            if (!_isPhysicsLab)
            {
                if (GUI.Button(new Rect(28f, y, 112f, 24f), "Smile")) SetExpr(FacialExpression.Smile);
                if (GUI.Button(new Rect(146f, y, 112f, 24f), "Anger")) SetExpr(FacialExpression.Anger);
                y += 28f;
                if (GUI.Button(new Rect(28f, y, 112f, 24f), "Surprise")) SetExpr(FacialExpression.Surprise);
                if (GUI.Button(new Rect(146f, y, 112f, 24f), "Concern")) SetExpr(FacialExpression.Concern);
                y += 28f;
                if (GUI.Button(new Rect(28f, y, 112f, 24f), "Frown")) SetExpr(FacialExpression.Frown);
                if (GUI.Button(new Rect(146f, y, 112f, 24f), "Neutral")) SetExpr(FacialExpression.Neutral);
                y += 28f;
                if (GUI.Button(new Rect(28f, y, 230f, 24f), "Trigger Natural Blink"))
                {
                    foreach (var f in FindObjectsByType<FacialExpressionController>(FindObjectsSortMode.None))
                        f.TriggerBlink(true, true);
                }
                y += 28f;
                if (GUI.Button(new Rect(28f, y, 230f, 24f), "Preview Viseme Lip-Sync"))
                {
                    foreach (var f in FindObjectsByType<FacialExpressionController>(FindObjectsSortMode.None))
                        f.PlayVisemeSequence(new[] { "Viseme_AA", "Viseme_EE", "Viseme_OO", "JawOpen", "Viseme_AA" }, 0.16f);
                }
                y += 28f;
                if (GUI.Button(new Rect(28f, y, 230f, 24f), "Open Physics Interaction Lab"))
                    SceneManager.LoadScene("PhysicsInteractionLab");
            }
            else
            {
                if (GUI.Button(new Rect(28f, y, 230f, 26f), "Trigger Ragdoll on Active Hero"))
                {
                    var active = GetActiveRagdoll();
                    if (active != null) active.ActivateRagdoll(new Vector3(0f, 3f, -5f));
                }
                y += 32f;
                if (GUI.Button(new Rect(28f, y, 230f, 26f), "Recover From Ragdoll"))
                {
                    foreach (var r in FindObjectsByType<HumanoidRagdollController>(FindObjectsSortMode.None))
                        r.RecoverFromRagdoll();
                }
                y += 32f;
                if (GUI.Button(new Rect(28f, y, 230f, 26f), "Reset All Physics Props"))
                {
                    foreach (var p in FindObjectsByType<InteractivePhysicsProp>(FindObjectsSortMode.None))
                        p.ResetProp();
                }
                y += 32f;
                if (GUI.Button(new Rect(28f, y, 230f, 26f), "Open Human Simulation Lab"))
                    SceneManager.LoadScene("HumanSimulationLab");
            }
        }

        private void SetExpr(FacialExpression expr)
        {
            foreach (var f in FindObjectsByType<FacialExpressionController>(FindObjectsSortMode.None))
                f.SetExpression(expr, 1.0f);
        }

        private HumanoidRagdollController GetActiveRagdoll()
        {
            var mgr = CharacterSwitchManager.Instance;
            if (mgr == null) return FindFirstObjectByType<HumanoidRagdollController>();
            foreach (var pc in FindObjectsByType<CentralizedPlayerController>(FindObjectsSortMode.None))
            {
                if (pc.CharacterID == mgr.ActiveCharacterID)
                    return pc.GetComponent<HumanoidRagdollController>();
            }
            return null;
        }
    }
}
