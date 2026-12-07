// InteractiveSeatAnchor.cs — POWER UNKNOWN V0.6.1 (Phase 06.1C C4 / 06.1G G3)
// CSVS IT Tech — Designated Seating Anchor for Benches, Chairs, and Ledges.

using UnityEngine;

namespace CSVS.GodMode.Physics3D
{
    public class InteractiveSeatAnchor : MonoBehaviour
    {
        [SerializeField] private Vector3 seatLocalOffset = new Vector3(0f, 0.45f, 0f);
        [SerializeField] private Vector3 seatForwardLocal = Vector3.forward;
        [SerializeField] private float interactionRadius = 2.2f;

        public bool IsOccupied { get; private set; }
        public Vector3 SeatWorldPosition => transform.TransformPoint(seatLocalOffset);
        public Vector3 SeatForward => transform.TransformDirection(seatForwardLocal).normalized;
        public float InteractionRadius => interactionRadius;

        public void SetOccupied(bool occupied)
        {
            IsOccupied = occupied;
        }

        public static InteractiveSeatAnchor FindNearestAvailable(Vector3 pos, float maxDist = 2.4f)
        {
            var all = FindObjectsByType<InteractiveSeatAnchor>(FindObjectsSortMode.None);
            InteractiveSeatAnchor best = null;
            float bestDist = maxDist;
            foreach (var s in all)
            {
                if (s == null || s.IsOccupied) continue;
                float d = Vector3.Distance(pos, s.SeatWorldPosition);
                if (d <= s.InteractionRadius && d < bestDist)
                {
                    bestDist = d;
                    best = s;
                }
            }
            return best;
        }
    }
}
