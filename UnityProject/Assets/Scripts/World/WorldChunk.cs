// WorldChunk.cs — POWER UNKNOWN V0.7B
// CSVS IT Tech — Streamable District Chunk Component.

using UnityEngine;

namespace CSVS.GodMode.World
{
    public class WorldChunk : MonoBehaviour
    {
        public string ChunkId;
        public Vector2Int GridCoord;
        public Vector3 CenterPosition;
        public string DistrictName;
        public bool IsLoaded { get; private set; } = true;

        public void SetChunkActive(bool active)
        {
            if (IsLoaded == active) return;
            IsLoaded = active;
            gameObject.SetActive(active);
        }
    }
}
