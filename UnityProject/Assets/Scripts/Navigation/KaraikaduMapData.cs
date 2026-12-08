using System;
using System.Collections.Generic;
using UnityEngine;

namespace CSVS.GodMode.Navigation
{
    [Serializable]
    public class KaraikaduMapNode
    {
        public string id;
        public string name;
        public float x;
        public float z;
        public string roadClass;
        public bool mehazode;

        public Vector3 WorldPosition => new Vector3(x, 0f, z);
    }

    [Serializable]
    public class KaraikaduMapEdge
    {
        public string id;
        public string from;
        public string to;
        public bool oneway;
        public string roadClass;
        public float width = 6f;
        public float lengthMetres;
        public bool bridge;
        public bool pedestrian = true;
        public bool vehicle = true;
        public bool mehazode = true;
    }

    [Serializable]
    public class KaraikaduLandmark
    {
        public string id;
        public string name;
        public string category;
        public float x;
        public float z;
        public bool implemented;
        public string source;

        public Vector3 WorldPosition => new Vector3(x, 0f, z);
    }

    [Serializable]
    public class KaraikaduPoint2D
    {
        public float x;
        public float z;

        public Vector3 WorldPosition => new Vector3(x, 0f, z);
    }

    [Serializable]
    public class KaraikaduRoadPolyline
    {
        public string osmId;
        public string roadClass;
        public string name;
        public float width = 6f;
        public bool bridge;
        public List<KaraikaduPoint2D> points = new List<KaraikaduPoint2D>();
    }

    [Serializable]
    public class KaraikaduBuildingFootprint
    {
        public string osmId;
        public float x;
        public float z;
        public float w;
        public float d;
    }

    [Serializable]
    public class KaraikaduMapDataset
    {
        public string attribution;
        public float originLat = 10.9254f;
        public float originLon = 79.8380f;
        public string utmZone = "44N";
        public double originUtmEasting;
        public double originUtmNorthing;
        public float projectionRoundTripErrorMetres;
        public float playableHalfSizeMetres = 1000f;
        public float expansionHalfSizeMetres = 2500f;
        public int connectedComponents = 1;
        public List<KaraikaduMapNode> nodes = new List<KaraikaduMapNode>();
        public List<KaraikaduMapEdge> edges = new List<KaraikaduMapEdge>();
        public List<KaraikaduRoadPolyline> roadPolylines = new List<KaraikaduRoadPolyline>();
        public List<KaraikaduBuildingFootprint> buildings = new List<KaraikaduBuildingFootprint>();
        public List<KaraikaduLandmark> landmarks = new List<KaraikaduLandmark>();
        public List<KaraikaduPoint2D> arasalarRiver = new List<KaraikaduPoint2D>();
        public List<KaraikaduPoint2D> coastline = new List<KaraikaduPoint2D>();
    }

    public struct DirectedNeighbor
    {
        public string TargetNodeId;
        public KaraikaduMapEdge Edge;
        public bool IsReverseOfOneway;
    }

    /// <summary>
    /// Offline geographic dataset and coordinate projection service for Karaikadu 2040
    /// (real Karaikal OpenStreetMap vector data projected via WGS84 UTM Zone 44N).
    /// </summary>
    public class KaraikaduMapData : MonoBehaviour
    {
        public static KaraikaduMapData Instance { get; private set; }

        [SerializeField] private string resourceName = "KaraikaduMapData";
        private KaraikaduMapDataset _dataset;
        private readonly Dictionary<string, KaraikaduMapNode> _nodesById = new Dictionary<string, KaraikaduMapNode>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, List<string>> _adjacency = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, List<DirectedNeighbor>> _directedAdjacency = new Dictionary<string, List<DirectedNeighbor>>(StringComparer.OrdinalIgnoreCase);

        public KaraikaduMapDataset Dataset
        {
            get
            {
                if (_dataset == null) LoadFromResources();
                return _dataset;
            }
        }

        public float PlayableHalfSizeMetres => Dataset != null && Dataset.playableHalfSizeMetres > 0f ? Dataset.playableHalfSizeMetres : 1000f;
        public float ExpansionHalfSizeMetres => Dataset != null && Dataset.expansionHalfSizeMetres > 0f ? Dataset.expansionHalfSizeMetres : 2500f;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            LoadFromResources();
        }

        public void LoadFromResources()
        {
            var asset = Resources.Load<TextAsset>(resourceName);
            if (asset != null && !string.IsNullOrEmpty(asset.text))
            {
                _dataset = JsonUtility.FromJson<KaraikaduMapDataset>(asset.text);
            }

            if (_dataset == null)
            {
                _dataset = CreateFallbackDataset();
            }

            RebuildGraphIndex();
        }

        private void RebuildGraphIndex()
        {
            _nodesById.Clear();
            _adjacency.Clear();
            _directedAdjacency.Clear();

            if (_dataset == null) return;

            foreach (var node in _dataset.nodes)
            {
                if (node == null || string.IsNullOrEmpty(node.id)) continue;
                _nodesById[node.id] = node;
                if (!_adjacency.ContainsKey(node.id)) _adjacency[node.id] = new List<string>();
                if (!_directedAdjacency.ContainsKey(node.id)) _directedAdjacency[node.id] = new List<DirectedNeighbor>();
            }

            foreach (var edge in _dataset.edges)
            {
                if (edge == null || string.IsNullOrEmpty(edge.from) || string.IsNullOrEmpty(edge.to)) continue;
                if (!_nodesById.ContainsKey(edge.from) || !_nodesById.ContainsKey(edge.to)) continue;

                if (!_adjacency[edge.from].Contains(edge.to)) _adjacency[edge.from].Add(edge.to);
                if (!_adjacency[edge.to].Contains(edge.from)) _adjacency[edge.to].Add(edge.from);

                _directedAdjacency[edge.from].Add(new DirectedNeighbor { TargetNodeId = edge.to, Edge = edge, IsReverseOfOneway = false });
                _directedAdjacency[edge.to].Add(new DirectedNeighbor { TargetNodeId = edge.from, Edge = edge, IsReverseOfOneway = edge.oneway });
            }
        }

        public KaraikaduMapNode GetNode(string id)
        {
            if (Dataset == null || string.IsNullOrEmpty(id)) return null;
            _nodesById.TryGetValue(id, out var node);
            return node;
        }

        public IReadOnlyList<string> GetNeighbors(string nodeId)
        {
            if (Dataset == null || string.IsNullOrEmpty(nodeId)) return Array.Empty<string>();
            return _adjacency.TryGetValue(nodeId, out var list) ? (IReadOnlyList<string>)list : Array.Empty<string>();
        }

        public IReadOnlyList<DirectedNeighbor> GetDirectedNeighbors(string nodeId)
        {
            if (Dataset == null || string.IsNullOrEmpty(nodeId)) return Array.Empty<DirectedNeighbor>();
            return _directedAdjacency.TryGetValue(nodeId, out var list) ? (IReadOnlyList<DirectedNeighbor>)list : Array.Empty<DirectedNeighbor>();
        }

        public KaraikaduLandmark GetLandmark(string idOrName)
        {
            if (Dataset == null || string.IsNullOrEmpty(idOrName)) return null;
            foreach (var lm in Dataset.landmarks)
            {
                if (lm == null) continue;
                if (string.Equals(lm.id, idOrName, StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(lm.name, idOrName, StringComparison.OrdinalIgnoreCase))
                {
                    return lm;
                }
            }
            return null;
        }

        public KaraikaduMapNode FindNearestNode(Vector3 worldPos, bool requireMehazodePassable = false, bool requireVehicle = false)
        {
            if (Dataset == null || Dataset.nodes == null) return null;
            KaraikaduMapNode best = null;
            float bestDistSq = float.MaxValue;
            foreach (var node in Dataset.nodes)
            {
                if (node == null) continue;
                if (requireMehazodePassable && !node.mehazode) continue;
                if (!_directedAdjacency.TryGetValue(node.id, out var edges) || edges.Count == 0) continue;

                if (requireVehicle)
                {
                    bool hasVeh = false;
                    foreach (var dn in edges) if (dn.Edge != null && dn.Edge.vehicle) { hasVeh = true; break; }
                    if (!hasVeh) continue;
                }

                float dx = node.x - worldPos.x;
                float dz = node.z - worldPos.z;
                float dSq = dx * dx + dz * dz;
                if (dSq < bestDistSq)
                {
                    bestDistSq = dSq;
                    best = node;
                }
            }
            return best;
        }

        public bool IsPointInsideBuilding(Vector3 worldPos)
        {
            if (Dataset == null || Dataset.buildings == null) return false;
            foreach (var b in Dataset.buildings)
            {
                if (b == null) continue;
                if (Mathf.Abs(worldPos.x - b.x) <= b.w * 0.5f &&
                    Mathf.Abs(worldPos.z - b.z) <= b.d * 0.5f)
                {
                    return true;
                }
            }
            return false;
        }

        public Vector2 WorldToMap(Vector3 worldPos)
        {
            float half = PlayableHalfSizeMetres;
            float u = (worldPos.x + half) / (2f * half);
            float v = (worldPos.z + half) / (2f * half);
            return new Vector2(u, v);
        }

        public Vector3 MapToWorld(Vector2 mapNorm)
        {
            float half = PlayableHalfSizeMetres;
            float x = (mapNorm.x * 2f * half) - half;
            float z = (mapNorm.y * 2f * half) - half;
            return new Vector3(x, 0f, z);
        }

        public bool IsInsidePlayableWorld(Vector3 worldPos)
        {
            float half = PlayableHalfSizeMetres;
            return worldPos.x >= -half && worldPos.x <= half &&
                   worldPos.z >= -half && worldPos.z <= half;
        }

        private static KaraikaduMapDataset CreateFallbackDataset()
        {
            var ds = new KaraikaduMapDataset();
            ds.nodes.Add(new KaraikaduMapNode { id = "central", name = "Karaikadu Central", x = 0f, z = 0f, roadClass = "primary", mehazode = true });
            ds.nodes.Add(new KaraikaduMapNode { id = "police_hq", name = "Police HQ", x = -120f, z = 22f, roadClass = "primary", mehazode = true });
            ds.edges.Add(new KaraikaduMapEdge { id = "e_fb_1", from = "central", to = "police_hq", roadClass = "primary", width = 12f, mehazode = true });
            return ds;
        }
    }
}
