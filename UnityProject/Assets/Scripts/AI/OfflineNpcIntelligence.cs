using UnityEngine;

namespace CSVS.GodMode.AI
{
    public enum NpcCivicRole
    {
        Commuter,
        Shopkeeper,
        BeachVisitor,
        DockWorker,
        PolicePatrol
    }

    public enum NpcActivityState
    {
        PatrolWalk,
        WaitingAtCrossing,
        BrowsingShop,
        Resting,
        FleeingDanger
    }

    /// <summary>
    /// 100% offline rule-based civilian intelligence for Karaikadu 2040 NPCs.
    /// Zero external/paid AI dependencies.
    /// </summary>
    public class OfflineNpcIntelligence : MonoBehaviour
    {
        [SerializeField] private NpcCivicRole role = NpcCivicRole.Commuter;
        [SerializeField] private NpcActivityState currentState = NpcActivityState.PatrolWalk;
        [SerializeField] private float dangerAlertRadius = 22f;

        public NpcCivicRole Role
        {
            get => role;
            set => role = value;
        }

        public NpcActivityState CurrentState => currentState;

        public void EvaluateEnvironment(Vector3 hazardPos, bool hazardActive, bool atRedSignal)
        {
            if (hazardActive && Vector3.Distance(transform.position, hazardPos) <= dangerAlertRadius)
            {
                currentState = NpcActivityState.FleeingDanger;
                return;
            }

            if (atRedSignal)
            {
                currentState = NpcActivityState.WaitingAtCrossing;
                return;
            }

            currentState = role == NpcCivicRole.Shopkeeper
                ? NpcActivityState.BrowsingShop
                : NpcActivityState.PatrolWalk;
        }

        public void SetState(NpcActivityState state)
        {
            currentState = state;
        }
    }
}
