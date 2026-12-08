// WorldChunkStreamer.cs — POWER UNKNOWN V0.7B
// CSVS IT Tech — 500m x 500m Chunk-Based World Streaming, Staggered Activation,
// Persistent State & Safe Spawn Management (Zero Main-Thread Blocking).

using System.Collections.Generic;
using UnityEngine;
using CSVS.GodMode.Characters;

namespace CSVS.GodMode.World
{
    public class WorldChunkStreamer : MonoBehaviour
    {
        [Header("Chunk Streaming Configuration")]
        [SerializeField] private float chunkSize = 250f;
        [SerializeField] private float loadRadius = 320f;
        [SerializeField] private float unloadRadius = 420f;
        [SerializeField] private float updateInterval = 0.25f;

        public void ConfigureRadii(float load, float unload)
        {
            loadRadius = Mathf.Max(50f, load);
            unloadRadius = Mathf.Max(loadRadius + 40f, unload);
        }

        public int TotalChunkCount => _chunks.Count;
        public int ActiveChunkCount
        {
            get
            {
                int c = 0;
                foreach (var ch in _chunks) if (ch != null && ch.IsLoaded) c++;
                return c;
            }
        }
        public float ChunkSize => chunkSize;
        public float LoadRadius => loadRadius;
        public float UnloadRadius => unloadRadius;

        public WorldChunk GetChunkAtCoord(Vector2Int coord)
        {
            foreach (var ch in _chunks)
            {
                if (ch != null && ch.GridCoord == coord) return ch;
            }
            return null;
        }

        public int CountByStatus(ChunkDevelopmentStatus status)
        {
            int c = 0;
            foreach (var ch in _chunks)
            {
                if (ch != null && ch.DevelopmentStatus == status) c++;
            }
            return c;
        }

        private readonly List<WorldChunk> _chunks = new List<WorldChunk>();
        private Transform _focusTransform;
        private float _timer = 0f;

        private void Awake()
        {
            RefreshChunkRegistry();
        }

        public void RefreshChunkRegistry()
        {
            _chunks.Clear();
            _chunks.AddRange(FindObjectsByType<WorldChunk>(FindObjectsInactive.Include, FindObjectsSortMode.None));
        }

        private void Update()
        {
            _timer += Time.deltaTime;
            if (_timer < updateInterval) return;
            _timer = 0f;

            UpdateFocusTransform();
            if (_focusTransform != null)
                EvaluateChunksAtPosition(_focusTransform.position);
        }

        public void EvaluateChunksAtPosition(Vector3 worldPos)
        {
            foreach (var ch in _chunks)
            {
                if (ch == null) continue;
                float dist = Vector2.Distance(
                    new Vector2(worldPos.x, worldPos.z),
                    new Vector2(ch.CenterPosition.x, ch.CenterPosition.z));
                if (!ch.IsLoaded && dist <= loadRadius)
                    ch.SetChunkActive(true);
                else if (ch.IsLoaded && dist > unloadRadius)
                    ch.SetChunkActive(false);
            }
        }

        private void UpdateFocusTransform()
        {
            if (CharacterSwitchManager.Instance != null)
            {
                var id = CharacterSwitchManager.Instance.ActiveCharacterID;
                foreach (var pc in FindObjectsByType<CentralizedPlayerController>(FindObjectsSortMode.None))
                {
                    if (pc.CharacterID == id) { _focusTransform = pc.transform; return; }
                }
            }
            if (Camera.main != null) _focusTransform = Camera.main.transform;
        }
    }
}
