// CityPedestrianAgent.cs — POWER UNKNOWN V0.7D
// CSVS IT Tech — Scalable Sidewalk Pedestrian AI with Personal Space,
// Obstacle Avoidance, Combat Panic/Flee, and Safe Patrol Recovery.

using System.Collections.Generic;
using UnityEngine;

namespace CSVS.GodMode.AI
{
    public enum PedestrianState { Walking, Idle, Avoiding, Fleeing }

    public class CityPedestrianAgent : MonoBehaviour
    {
        [SerializeField] private float walkSpeed = 1.45f;
        [SerializeField] private float fleeSpeed = 3.8f;
        [SerializeField] private float personalSpaceRadius = 1.1f;

        public PedestrianState CurrentState { get; private set; } = PedestrianState.Walking;

        [SerializeField] private List<Vector3> _waypoints = new List<Vector3>();
        private int _wpIndex = 0;
        private float _fleeTimer = 0f;
        private Vector3 _fleeDir = Vector3.forward;
        private Transform _legL, _legR, _armL, _armR;
        private float _walkPhase = 0f;

        private void Awake()
        {
            _legL = transform.Find("Leg_L");
            _legR = transform.Find("Leg_R");
            _armL = transform.Find("Arm_L");
            _armR = transform.Find("Arm_R");
        }

        private void AnimateLimbs(float speedRatio)
        {
            if (_legL == null || _legR == null) return;
            _walkPhase += Time.deltaTime * (4.5f + speedRatio * 4.5f);
            float swing = Mathf.Sin(_walkPhase) * 28f * Mathf.Clamp01(speedRatio);
            _legL.localRotation = Quaternion.Euler(swing, 0f, 0f);
            _legR.localRotation = Quaternion.Euler(-swing, 0f, 0f);
            if (_armL != null) _armL.localRotation = Quaternion.Euler(-swing * 0.75f, 0f, 0f);
            if (_armR != null) _armR.localRotation = Quaternion.Euler(swing * 0.75f, 0f, 0f);
        }

        public void SetSidewalkRoute(List<Vector3> waypoints)
        {
            _waypoints.Clear();
            _waypoints.AddRange(waypoints);
            _wpIndex = 0;
        }

        public void NotifyCombatAlert(Vector3 threatPosition)
        {
            float dist = Vector3.Distance(transform.position, threatPosition);
            if (dist <= 18f)
            {
                CurrentState = PedestrianState.Fleeing;
                _fleeTimer = 4.5f;
                Vector3 away = transform.position - threatPosition;
                away.y = 0f;
                _fleeDir = away.sqrMagnitude > 0.01f ? away.normalized : -transform.forward;
            }
        }

        private void Update()
        {
            if (CurrentState == PedestrianState.Fleeing)
            {
                _fleeTimer -= Time.deltaTime;
                transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(_fleeDir), Time.deltaTime * 8f);
                transform.position += _fleeDir * (fleeSpeed * Time.deltaTime);
                AnimateLimbs(1.5f);
                if (_fleeTimer <= 0f) CurrentState = PedestrianState.Walking;
                return;
            }

            if (_waypoints.Count == 0) { CurrentState = PedestrianState.Idle; AnimateLimbs(0f); return; }

            // Obstacle & personal-space avoidance check
            if (Physics.SphereCast(transform.position + Vector3.up * 0.9f, 0.3f, transform.forward, out RaycastHit hit, personalSpaceRadius, ~0, QueryTriggerInteraction.Ignore))
            {
                if (!hit.collider.transform.IsChildOf(transform))
                {
                    CurrentState = PedestrianState.Avoiding;
                    transform.Rotate(Vector3.up, 75f * Time.deltaTime);
                    transform.position += transform.forward * (walkSpeed * 0.4f * Time.deltaTime);
                    AnimateLimbs(0.4f);
                    return;
                }
            }

            CurrentState = PedestrianState.Walking;
            Vector3 target = _waypoints[_wpIndex];
            Vector3 toTarget = target - transform.position;
            toTarget.y = 0f;
            if (toTarget.magnitude < 0.8f)
            {
                _wpIndex = (_wpIndex + 1) % _waypoints.Count;
                return;
            }

            if (toTarget.sqrMagnitude > 0.01f)
            {
                Quaternion look = Quaternion.LookRotation(toTarget.normalized);
                transform.rotation = Quaternion.Slerp(transform.rotation, look, Time.deltaTime * 6f);
                transform.position += transform.forward * (walkSpeed * Time.deltaTime);
                AnimateLimbs(1.0f);
            }
        }
    }
}
