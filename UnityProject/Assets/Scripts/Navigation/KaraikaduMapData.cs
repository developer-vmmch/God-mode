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
        public string from;
        public string to;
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
    public class KaraikaduMapDataset
    {
        public string attribution;
        public float originLat = 10.9254f;
        public float originLon = 79.8380f;
        public float playableHalfSizeMetres = 1000f;
        public float expansionHalfSizeMetres = 2500f;
        public List<KaraikaduMapNode> nodes = new List<KaraikaduMapNode>();
        public List<KaraikaduMapEdge> edges = new List<KaraikaduMapEdge>();
        public List<KaraikaduLandmark> landmarks = new List<KaraikaduLandmark>();
        public List<KaraikaduPoint2D> arasalarRiver = new List<KaraikaduPoint2D>();
        public List<KaraikaduPoint2D> coastline = new List<KaraikaduPoint2D>();
    }

    /// <summary>
    /// Offline geographic dataset and coordinate projection service for Karaikadu 2040
    /// (geographically inspired by Karaikal, Puducherry, India).
    /// </summary>
    public class KaraikaduMapData : MonoBehaviour
    {
        public static KaraikaduMapData Instance { get; private set; }

        [SerializeField] private string resourceName = "KaraikaduMapData";
        private KaraikaduMapDataset _dataset;
        private readonly Dictionary<string, KaraikaduMapNode> _nodesById = new Dictionary<string, KaraikaduMapNode>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, List<string>> _adjacency = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);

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

            if (_dataset == null) return;

            foreach (var node in _dataset.nodes)
            {
                if (node == null || string.IsNullOrEmpty(node.id)) continue;
                _nodesById[node.id] = node;
                if (!_adjacency.ContainsKey(node.id))
                {
                    _adjacency[node.id] = new List<string>();
                }
            }

            foreach (var edge in _dataset.edges)
            {
                if (edge == null || string.IsNullOrEmpty(edge.from) || string.IsNullOrEmpty(edge.to)) continue;
                if (!_nodesById.ContainsKey(edge.from) || !_nodesById.ContainsKey(edge.to)) continue;

                if (!_adjacency[edge.from].Contains(edge.to)) _adjacency[edge.from].Add(edge.to);
                if (!_adjacency[edge.to].Contains(edge.from)) _adjacency[edge.to].Add(edge.from);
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

        public KaraikaduMapNode FindNearestNode(Vector3 worldPos, bool requireMehazodePassable = false)
        {
            if (Dataset == null || Dataset.nodes == null) return null;
            KaraikaduMapNode best = null;
            float bestDistSq = float.MaxValue;
            foreach (var node in Dataset.nodes)
            {
                if (node == null) continue;
                if (requireMehazodePassable && !node.mehazode) continue;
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

        /// <summary>
        /// Converts world XZ coordinates in [-half, +half] to normalized map coordinates in [0, 1].
        /// </summary>
        public Vector2 WorldToMap(Vector3 worldPos)
        {
            float half = PlayableHalfSizeMetres;
            float u = (worldPos.x + half) / (2f * half);
            float v = (worldPos.z + half) / (2f * half);
            return new Vector2(u, v);
        }

        /// <summary>
        /// Converts normalized map coordinates in [0, 1] back to world XZ coordinates.
        /// </summary>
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
            ds.nodes.Add(new KaraikaduMapNode { id = "central", name = "Karaikadu Central", x = 0f, z = 0f, roadClass = "Main", mehazode = true });
            ds.nodes.Add(new KaraikaduMapNode { id = "police_hq", name = "Police HQ", x = 260f, z = 180f, roadClass = "Main", mehazode = true });
            ds.nodes.Add(new KaraikaduMapNode { id = "beach", name = "Karaikadu Beach", x = 680f, z = 0f, roadClass = "Coastal", mehazode = true });
            ds.edges.Add(new KaraikaduMapEdge { from = "central", to = "police_hq" });
            ds.edges.Add(new KaraikaduMapEdge { from = "police_hq", to = "beach" });
            ds.landmarks.Add(new KaraikaduLandmark { id = "lm_central", name = "Karaikadu Central", category = "Shop", x = 0f, z = 0f, implemented = true });
            ds.landmarks.Add(new KaraikaduLandmark { id = "lm_police_hq", name = "Police HQ", category = "PoliceHQ", x = 260f, z = 180f, implemented = true });
            ds.landmarks.Add(new KaraikaduLandmark { id = "lm_beach", name = "Karaikadu Beach", category = "Beach", x = 680f, z = 0f, implemented = true });
            return ds;
        }
    }
}
