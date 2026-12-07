// CharacterPersonalSpace.cs — POWER UNKNOWN V0.5.0 (Phase 05B.3)
// CSVS IT Tech — Personal-Space Separation & Anti-Overlap for Inactive Playable Heroes

using UnityEngine;

namespace CSVS.GodMode.Characters
{
    [RequireComponent(typeof(CharacterController))]
    public class CharacterPersonalSpace : MonoBehaviour
    {
        [SerializeField] private float minSeparation = 1.85f;
        [SerializeField] private float separationSpeed = 2.4f;

        private CharacterController _cc;
        private CentralizedPlayerController _pc;

        private void Awake()
        {
            _cc = GetComponent<CharacterController>();
            _pc = GetComponent<CentralizedPlayerController>();
        }

        private void LateUpdate()
        {
            if (_cc == null || !_cc.enabled || _pc == null) return;
            if (CharacterSwitchManager.Instance != null &&
                CharacterSwitchManager.Instance.ActiveCharacterID == _pc.CharacterID)
                return; // Active character is controlled by player

            var others = FindObjectsByType<CentralizedPlayerController>(FindObjectsSortMode.None);
            Vector3 push = Vector3.zero;
            for (int i = 0; i < others.Length; i++)
            {
                if (others[i] == null || others[i] == _pc) continue;
                Vector3 delta = transform.position - others[i].transform.position;
                delta.y = 0f;
                float dist = delta.magnitude;
                if (dist < minSeparation)
                {
                    Vector3 dir = dist > 0.01f ? (delta / dist) : transform.right;
                    push += dir * ((minSeparation - dist) * separationSpeed);
                }
            }

            if (push.sqrMagnitude > 0.0001f)
            {
                _cc.Move(push * Time.deltaTime);
            }
        }
    }
}
