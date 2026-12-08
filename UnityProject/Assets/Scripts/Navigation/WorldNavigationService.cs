using System;
using System.Collections.Generic;
using UnityEngine;
using CSVS.GodMode.Core;
using CSVS.GodMode.Characters;

namespace CSVS.GodMode.Navigation
{
    public enum NavigationProfile
    {
        Walking,
        Driving,
        PoliceArmor,
        Mehazode,
        WaterGirl
    }

    /// <summary>
    /// Offline A* road/bridge/coastal GPS routing service for Karaikadu 2040.
    /// Supports custom waypoints, landmark routing, off-route auto-recalculation,
    /// arrival detection, mode-aware routing profiles, and Kevin AI English+Tamil alerts.
    /// </summary>
    public class WorldNavigationService : MonoBehaviour
    {
        public static WorldNavigationService Instance { get; private set; }

        [Header("Dependencies")]
        [SerializeField] private KaraikaduMapData mapData;

        [Header("Navigation Tuning")]
        [SerializeField] private float arrivalThresholdMetres = 12f;
        [SerializeField] private float offRouteThresholdMetres = 45f;
        [SerializeField] private float recalculateCooldownSeconds = 2.0f;

        private readonly List<Vector3> _routePoints = new List<Vector3>();
        private readonly List<string> _traversedEdgeIds = new List<string>();
        private readonly List<string> _crossedBridgeEdgeIds = new List<string>();
        private NavigationProfile _activeProfile = NavigationProfile.Walking;
        private Vector3 _activeWaypoint;
        private string _destinationLabel = string.Empty;
        private bool _hasActiveRoute;
        private bool _hasCustomWaypoint;
        private bool _hasArrived;
        private bool _isOffRoute;
        private float _distanceRemaining;
        private float _estimatedTimeSeconds;
        private float _nextTurnBearingDelta;
        private string _currentInstruction = "No active route";
        private string _lastError = string.Empty;
        private float _lastRecalculateTime = -10f;
        private Vector3 _lastKnownPlayerPos;

        public NavigationProfile ActiveProfile
        {
            get => _activeProfile;
            set => _activeProfile = value;
        }

        public bool HasActiveRoute => _hasActiveRoute;
        public bool HasCustomWaypoint => _hasCustomWaypoint;
        public Vector3 ActiveWaypoint => _activeWaypoint;
        public string DestinationLabel => _destinationLabel;
        public IReadOnlyList<Vector3> RoutePoints => _routePoints;
        public IReadOnlyList<string> TraversedEdgeIds => _traversedEdgeIds;
        public IReadOnlyList<string> CrossedBridgeEdgeIds => _crossedBridgeEdgeIds;
        public float DistanceRemaining => _distanceRemaining;
        public float EstimatedTimeSeconds => _estimatedTimeSeconds;
        public float NextTurnBearingDelta => _nextTurnBearingDelta;
        public string CurrentInstruction => _currentInstruction;
        public bool IsOffRoute => _isOffRoute;
        public bool HasArrived => _hasArrived;
        public string LastError => _lastError;

        public event Action<Vector3> OnWaypointSet;
        public event Action OnWaypointCleared;
        public event Action OnArrived;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            EnsureMapData();
        }

        private void EnsureMapData()
        {
            if (mapData == null)
            {
                mapData = KaraikaduMapData.Instance != null
                    ? KaraikaduMapData.Instance
                    : FindFirstObjectByType<KaraikaduMapData>();
            }
            if (mapData == null)
            {
                mapData = gameObject.AddComponent<KaraikaduMapData>();
            }
            if (mapData.Dataset == null)
            {
                mapData.LoadFromResources();
            }
        }

        private void Update()
        {
            if (!_hasActiveRoute) return;

            Transform target = ResolveActivePlayerTransform();
            if (target != null)
            {
                UpdateNavigation(target.position, target.forward);
            }
        }

        private Transform ResolveActivePlayerTransform()
        {
            if (CharacterSwitchManager.Instance != null)
            {
                var activeId = CharacterSwitchManager.Instance.ActiveCharacterID;
                foreach (var pc in FindObjectsByType<CentralizedPlayerController>(FindObjectsSortMode.None))
                {
                    if (pc != null && pc.CharacterID == activeId) return pc.transform;
                }
            }
            var player = GameObject.FindWithTag("Player");
            return player != null ? player.transform : null;
        }

        public bool SetDestinationLandmark(string idOrName, Vector3? fromPosition = null)
        {
            EnsureMapData();
            var lm = mapData.GetLandmark(idOrName);
            if (lm == null)
            {
                _lastError = $"Unknown landmark '{idOrName}'.";
                return false;
            }
            return SetWaypoint(lm.WorldPosition, isCustom: false, label: lm.name, fromPosition: fromPosition);
        }

        public bool SetWaypoint(Vector3 worldPos, bool isCustom = true, string label = "", Vector3? fromPosition = null)
        {
            EnsureMapData();

            if (float.IsNaN(worldPos.x) || float.IsNaN(worldPos.z) ||
                float.IsInfinity(worldPos.x) || float.IsInfinity(worldPos.z))
            {
                _lastError = "Invalid waypoint coordinates (NaN/Infinity).";
                return false;
            }

            if (!mapData.IsInsidePlayableWorld(worldPos))
            {
                _lastError = $"Destination ({worldPos.x:F0}, {worldPos.z:F0}) is outside Karaikadu playable bounds.";
                KevinAISystem.Instance?.Notify(
                    "Destination outside Karaikadu navigation sector.",
                    "இலக்கு காரைக்காடு எல்லைக்கு வெளியே உள்ளது.",
                    KevinAlertLevel.Warning, 3.0f, false);
                return false;
            }

            Vector3 startPos = fromPosition ?? _lastKnownPlayerPos;
            var activeTransform = ResolveActivePlayerTransform();
            if (!fromPosition.HasValue && activeTransform != null)
            {
                startPos = activeTransform.position;
            }

            _activeWaypoint = new Vector3(worldPos.x, 0f, worldPos.z);
            _hasCustomWaypoint = isCustom;
            _destinationLabel = string.IsNullOrEmpty(label) ? "Custom Waypoint" : label;
            _hasArrived = false;
            _isOffRoute = false;
            _lastError = string.Empty;

            if (!ComputeAStarRoute(startPos, _activeWaypoint))
            {
                _lastError = "No navigable route found.";
                return false;
            }

            _hasActiveRoute = true;
            UpdateMetricsAndInstruction(startPos, Vector3.forward);
            OnWaypointSet?.Invoke(_activeWaypoint);

            KevinAISystem.Instance?.Notify(
                $"GPS route locked to {_destinationLabel} ({_distanceRemaining:F0}m).",
                $"{_destinationLabel} செல்லும் GPS பாதை அமைக்கப்பட்டது ({_distanceRemaining:F0}மீ).",
                KevinAlertLevel.Info, 3.0f, false);

            return true;
        }

        public void ClearWaypoint()
        {
            _hasActiveRoute = false;
            _hasCustomWaypoint = false;
            _isOffRoute = false;
            _routePoints.Clear();
            _traversedEdgeIds.Clear();
            _crossedBridgeEdgeIds.Clear();
            _distanceRemaining = 0f;
            _estimatedTimeSeconds = 0f;
            _nextTurnBearingDelta = 0f;
            _destinationLabel = string.Empty;
            _currentInstruction = "No active route";
            OnWaypointCleared?.Invoke();
        }

        public void UpdateNavigation(Vector3 playerPosition, Vector3 playerForward)
        {
            _lastKnownPlayerPos = playerPosition;
            if (!_hasActiveRoute) return;

            float distToDest = Vector2.Distance(
                new Vector2(playerPosition.x, playerPosition.z),
                new Vector2(_activeWaypoint.x, _activeWaypoint.z));

            if (distToDest <= arrivalThresholdMetres)
            {
                string reached = string.IsNullOrEmpty(_destinationLabel) ? "destination" : _destinationLabel;
                _hasArrived = true;
                ClearWaypoint();
                _currentInstruction = $"Arrived at {reached}";
                OnArrived?.Invoke();

                KevinAISystem.Instance?.Notify(
                    $"Arrived at {reached}.",
                    $"{reached} சென்றடைந்தீர்கள்.",
                    KevinAlertLevel.Tactical, 3.0f, false);
                return;
            }

            float minDistToRoute = DistanceToPolylineXZ(playerPosition, _routePoints);
            if (minDistToRoute > offRouteThresholdMetres)
            {
                _isOffRoute = true;
                if (Time.unscaledTime - _lastRecalculateTime >= recalculateCooldownSeconds)
                {
                    _lastRecalculateTime = Time.unscaledTime;
                    ComputeAStarRoute(playerPosition, _activeWaypoint);
                    KevinAISystem.Instance?.Notify(
                        "Off route — recalculating GPS path.",
                        "பாதை மாறியது — புதிய GPS பாதை கணக்கிடப்படுகிறது.",
                        KevinAlertLevel.Info, 2.5f, false);
                }
            }
            else
            {
                _isOffRoute = false;
            }

            UpdateMetricsAndInstruction(playerPosition, playerForward);
        }

        private bool ComputeAStarRoute(Vector3 startWorld, Vector3 endWorld)
        {
            _routePoints.Clear();
            _traversedEdgeIds.Clear();
            _crossedBridgeEdgeIds.Clear();
            EnsureMapData();

            bool requireMehazode = _activeProfile == NavigationProfile.Mehazode;
            bool requireVehicle = _activeProfile == NavigationProfile.Driving;
            var startNode = mapData.FindNearestNode(startWorld, requireMehazode, requireVehicle);
            var endNode = mapData.FindNearestNode(endWorld, requireMehazode, requireVehicle);

            if (startNode == null || endNode == null)
            {
                _lastError = "No accessible road node for active navigation profile.";
                return false;
            }

            var edgeUsed = new Dictionary<string, KaraikaduMapEdge>(StringComparer.OrdinalIgnoreCase);
            var nodePath = RunAStar(startNode, endNode, requireMehazode, requireVehicle, edgeUsed);
            if (nodePath == null || nodePath.Count == 0)
            {
                _lastError = "No connected road route found (disconnected component or one-way restriction).";
                return false;
            }

            _routePoints.Add(new Vector3(startWorld.x, 0f, startWorld.z));
            for (int idx = 0; idx < nodePath.Count; idx++)
            {
                var n = nodePath[idx];
                Vector3 p = n.WorldPosition;
                if (_routePoints.Count == 0 || Vector3.Distance(_routePoints[_routePoints.Count - 1], p) > 1f)
                {
                    _routePoints.Add(p);
                }
                if (idx > 0 && edgeUsed.TryGetValue(n.id, out var e) && e != null)
                {
                    if (!string.IsNullOrEmpty(e.id)) _traversedEdgeIds.Add(e.id);
                    if (e.bridge && !string.IsNullOrEmpty(e.id)) _crossedBridgeEdgeIds.Add(e.id);
                }
            }

            Vector3 endFlat = new Vector3(endWorld.x, 0f, endWorld.z);
            if (!mapData.IsPointInsideBuilding(endFlat) &&
                (_routePoints.Count == 0 || Vector3.Distance(_routePoints[_routePoints.Count - 1], endFlat) > 1f))
            {
                _routePoints.Add(endFlat);
            }
            return _routePoints.Count >= 2;
        }

        private List<KaraikaduMapNode> RunAStar(
            KaraikaduMapNode start,
            KaraikaduMapNode goal,
            bool requireMehazode,
            bool requireVehicle,
            Dictionary<string, KaraikaduMapEdge> edgeUsed)
        {
            var open = new List<string> { start.id };
            var cameFrom = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            var gScore = new Dictionary<string, float>(StringComparer.OrdinalIgnoreCase) { [start.id] = 0f };
            var fScore = new Dictionary<string, float>(StringComparer.OrdinalIgnoreCase)
            {
                [start.id] = Heuristic(start, goal)
            };
            var closed = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            while (open.Count > 0)
            {
                string currentId = open[0];
                float bestF = fScore.TryGetValue(currentId, out var f0) ? f0 : float.MaxValue;
                for (int i = 1; i < open.Count; i++)
                {
                    float fi = fScore.TryGetValue(open[i], out var val) ? val : float.MaxValue;
                    if (fi < bestF)
                    {
                        bestF = fi;
                        currentId = open[i];
                    }
                }

                if (string.Equals(currentId, goal.id, StringComparison.OrdinalIgnoreCase))
                {
                    return ReconstructPath(cameFrom, currentId);
                }

                open.Remove(currentId);
                closed.Add(currentId);

                var currentNode = mapData.GetNode(currentId);
                if (currentNode == null) continue;

                foreach (var dn in mapData.GetDirectedNeighbors(currentId))
                {
                    if (closed.Contains(dn.TargetNodeId)) continue;
                    var edge = dn.Edge;
                    if (edge == null) continue;
                    if (requireVehicle && (!edge.vehicle || dn.IsReverseOfOneway)) continue;
                    if (!requireVehicle && !edge.pedestrian) continue;
                    if (requireMehazode && !edge.mehazode) continue;

                    var neighbor = mapData.GetNode(dn.TargetNodeId);
                    if (neighbor == null) continue;

                    float edgeCost = EdgeCost(currentNode, neighbor);
                    float tentativeG = gScore[currentId] + edgeCost;

                    if (!gScore.TryGetValue(dn.TargetNodeId, out float existingG) || tentativeG < existingG)
                    {
                        cameFrom[dn.TargetNodeId] = currentId;
                        edgeUsed[dn.TargetNodeId] = edge;
                        gScore[dn.TargetNodeId] = tentativeG;
                        fScore[dn.TargetNodeId] = tentativeG + Heuristic(neighbor, goal);
                        if (!open.Contains(dn.TargetNodeId))
                        {
                            open.Add(dn.TargetNodeId);
                        }
                    }
                }
            }

            return null;
        }

        private float EdgeCost(KaraikaduMapNode a, KaraikaduMapNode b)
        {
            float dist = Vector2.Distance(new Vector2(a.x, a.z), new Vector2(b.x, b.z));
            float multiplier = 1.0f;

            if (_activeProfile == NavigationProfile.Driving &&
                (string.Equals(b.roadClass, "Main", StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(b.roadClass, "Bridge", StringComparison.OrdinalIgnoreCase)))
            {
                multiplier = 0.85f;
            }
            else if (_activeProfile == NavigationProfile.WaterGirl &&
                     string.Equals(b.roadClass, "Coastal", StringComparison.OrdinalIgnoreCase))
            {
                multiplier = 0.8f;
            }

            return dist * multiplier;
        }

        private static float Heuristic(KaraikaduMapNode a, KaraikaduMapNode b)
        {
            return Vector2.Distance(new Vector2(a.x, a.z), new Vector2(b.x, b.z));
        }

        private List<KaraikaduMapNode> ReconstructPath(Dictionary<string, string> cameFrom, string currentId)
        {
            var result = new List<KaraikaduMapNode>();
            while (!string.IsNullOrEmpty(currentId))
            {
                var node = mapData.GetNode(currentId);
                if (node != null) result.Add(node);
                if (!cameFrom.TryGetValue(currentId, out currentId)) break;
            }
            result.Reverse();
            return result;
        }

        private void UpdateMetricsAndInstruction(Vector3 playerPos, Vector3 playerForward)
        {
            float total = 0f;
            if (_routePoints.Count >= 2)
            {
                for (int i = 0; i < _routePoints.Count - 1; i++)
                {
                    total += Vector2.Distance(
                        new Vector2(_routePoints[i].x, _routePoints[i].z),
                        new Vector2(_routePoints[i + 1].x, _routePoints[i + 1].z));
                }
            }
            _distanceRemaining = total;

            float speed = GetProfileSpeedMetresPerSecond(_activeProfile);
            _estimatedTimeSeconds = speed > 0.1f ? total / speed : 0f;

            Vector3 nextTarget = _routePoints.Count >= 2 ? _routePoints[1] : _activeWaypoint;
            Vector2 fwd = new Vector2(playerForward.x, playerForward.z);
            if (fwd.sqrMagnitude < 0.001f) fwd = Vector2.up;
            fwd.Normalize();

            Vector2 toNext = new Vector2(nextTarget.x - playerPos.x, nextTarget.z - playerPos.z);
            if (toNext.sqrMagnitude > 0.01f)
            {
                toNext.Normalize();
                float angle = Vector2.SignedAngle(fwd, toNext);
                _nextTurnBearingDelta = angle;

                if (Mathf.Abs(angle) < 22f)
                    _currentInstruction = $"Continue straight • {_distanceRemaining:F0}m";
                else if (angle > 22f)
                    _currentInstruction = $"Turn left • {_distanceRemaining:F0}m";
                else
                    _currentInstruction = $"Turn right • {_distanceRemaining:F0}m";
            }
            else
            {
                _nextTurnBearingDelta = 0f;
                _currentInstruction = $"Approaching {_destinationLabel}";
            }
        }

        private static float GetProfileSpeedMetresPerSecond(NavigationProfile profile)
        {
            switch (profile)
            {
                case NavigationProfile.Driving: return 18f;
                case NavigationProfile.Mehazode: return 11f;
                case NavigationProfile.PoliceArmor: return 8f;
                case NavigationProfile.WaterGirl: return 9f;
                default: return 5.5f;
            }
        }

        private static float DistanceToPolylineXZ(Vector3 p, List<Vector3> line)
        {
            if (line == null || line.Count == 0) return 0f;
            if (line.Count == 1)
            {
                return Vector2.Distance(new Vector2(p.x, p.z), new Vector2(line[0].x, line[0].z));
            }

            Vector2 pt = new Vector2(p.x, p.z);
            float minDist = float.MaxValue;
            for (int i = 0; i < line.Count - 1; i++)
            {
                Vector2 a = new Vector2(line[i].x, line[i].z);
                Vector2 b = new Vector2(line[i + 1].x, line[i + 1].z);
                float d = DistancePointToSegment(pt, a, b);
                if (d < minDist) minDist = d;
            }
            return minDist;
        }

        private static float DistancePointToSegment(Vector2 p, Vector2 a, Vector2 b)
        {
            Vector2 ab = b - a;
            float lenSq = ab.sqrMagnitude;
            if (lenSq < 1e-5f) return Vector2.Distance(p, a);
            float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / lenSq);
            Vector2 proj = a + t * ab;
            return Vector2.Distance(p, proj);
        }
    }
}
