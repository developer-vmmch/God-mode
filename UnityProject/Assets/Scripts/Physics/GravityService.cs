// GravityService.cs — POWER UNKNOWN V0.5.0 (Phase 05B.2)
// CSVS IT Tech — Authoritative Per-Entity 3D Gravity Registry (Never alters global Physics.gravity)

using System.Collections.Generic;
using UnityEngine;

namespace CSVS.GodMode.Physics3D
{
    public static class GravityService
    {
        public const float StandardCharacterGravity = 19.62f;

        private static readonly Dictionary<int, GravityReceiver> _receivers = new Dictionary<int, GravityReceiver>();

        public static int RegisteredCount => _receivers.Count;

        public static void RegisterReceiver(GravityReceiver receiver)
        {
            if (receiver == null) return;
            _receivers[receiver.GetInstanceID()] = receiver;
        }

        public static void UnregisterReceiver(GravityReceiver receiver)
        {
            if (receiver == null) return;
            _receivers.Remove(receiver.GetInstanceID());
        }

        public static void ClearVolumeFromAll(GravityVolume volume)
        {
            if (volume == null) return;
            foreach (var kvp in _receivers)
            {
                if (kvp.Value != null)
                    kvp.Value.ForceRemoveVolume(volume);
            }
        }

        public static void ClearAll()
        {
            _receivers.Clear();
        }
    }
}
