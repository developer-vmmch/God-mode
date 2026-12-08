// CityTrafficAgent.cs — POWER UNKNOWN V0.7D
// CSVS IT Tech — Indian Left-Hand Traffic Agent with Lane Following,
// Vehicle Spacing, Obstacle Braking, and Traffic Signal Compliance.

using System.Collections.Generic;
using UnityEngine;
using CSVS.GodMode.World;

namespace CSVS.GodMode.AI
{
    public enum TrafficVehicleType { Car, AutoRickshaw, Motorcycle, PoliceCruiser, DeliveryVan }

    public class CityTrafficAgent : MonoBehaviour
    {
        [SerializeField] private TrafficVehicleType vehicleType = TrafficVehicleType.Car;
        [SerializeField] private float cruiseSpeed = 8.5f;
        [SerializeField] private float detectionDistance = 7.5f;
        [SerializeField] private bool isNorthSouthLane = true;

        public TrafficVehicleType VehicleType => vehicleType;
        public float CurrentSpeed { get; private set; }
        public bool IsStoppedAtSignal { get; private set; }
        public bool IsStoppedForObstacle { get; private set; }

        [SerializeField] private List<Vector3> _waypoints = new List<Vector3>();
        private int _wpIndex = 0;
        private TrafficSignalController _signal;

        public void SetRoute(List<Vector3> waypoints, bool northSouth, TrafficVehicleType type)
        {
            _waypoints.Clear();
            _waypoints.AddRange(waypoints);
            _wpIndex = 0;
            isNorthSouthLane = northSouth;
            vehicleType = type;
        }

        private void Start()
        {
            _signal = FindFirstObjectByType<TrafficSignalController>();
        }

        private void Update()
        {
            if (_waypoints.Count == 0) return;

            IsStoppedAtSignal = false;
            IsStoppedForObstacle = false;

            // 1. Traffic Signal Compliance near main intersection (Z in [-12, 12], X in [-12, 12])
            if (_signal != null && Mathf.Abs(transform.position.z) < 16f && Mathf.Abs(transform.position.x) < 16f)
            {
                bool green = isNorthSouthLane ? _signal.IsNorthSouthGreen : _signal.IsEastWestGreen;
                if (!green) IsStoppedAtSignal = true;
            }

            // 2. Forward Obstacle & Spacing Raycast (ignoring flat road/ground colliders)
            RaycastHit[] hits = Physics.RaycastAll(transform.position + Vector3.up * 0.75f, transform.forward, detectionDistance, ~0, QueryTriggerInteraction.Ignore);
            foreach (var hit in hits)
            {
                if (hit.collider.transform.IsChildOf(transform)) continue;
                string n = hit.collider.gameObject.name;
                if (n.Contains("Road") || n.Contains("Ground") || n.Contains("Boulevard") || n.Contains("Asphalt")) continue;
                IsStoppedForObstacle = true;
                break;
            }

            float targetSpeed = (IsStoppedAtSignal || IsStoppedForObstacle) ? 0f : cruiseSpeed;
            CurrentSpeed = Mathf.MoveTowards(CurrentSpeed, targetSpeed, 14f * Time.deltaTime);

            Vector3 target = _waypoints[_wpIndex];
            Vector3 toTarget = target - transform.position;
            toTarget.y = 0f;
            if (toTarget.magnitude < 1.8f)
            {
                _wpIndex = (_wpIndex + 1) % _waypoints.Count;
                return;
            }

            if (CurrentSpeed > 0.05f && toTarget.sqrMagnitude > 0.01f)
            {
                Quaternion look = Quaternion.LookRotation(toTarget.normalized);
                transform.rotation = Quaternion.Slerp(transform.rotation, look, Time.deltaTime * 5f);
                transform.position += transform.forward * (CurrentSpeed * Time.deltaTime);
            }
        }
    }
}
