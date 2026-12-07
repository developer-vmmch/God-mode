// CharacterAIController.cs — POWER UNKNOWN
// Lightweight ambient behavior for inactive playable heroes.
// Ensures inactive heroes don't freeze unnaturally, drift into physics glitches, or duplicate inputs.

using UnityEngine;

namespace CSVS.GodMode.Characters
{
    public class CharacterAIController : MonoBehaviour
    {
        [Header("Character Identity")]
        [SerializeField] private PlayableCharacterID characterID;
        public PlayableCharacterID CharacterID => characterID;

        [Header("State")]
        [SerializeField] private bool isStandby = true;
        public bool IsStandby => isStandby;

        private Rigidbody _rb;
        private Vector3 _homePosition;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            _homePosition = transform.position;
        }

        private void Start()
        {
            // Register self with manager
            if (CharacterSwitchManager.Instance != null)
            {
                CharacterSwitchManager.Instance.RegisterCharacterTransform(characterID, transform);
            }
        }

        public void SetCharacterID(PlayableCharacterID id)
        {
            characterID = id;
        }

        public void SetStandby(bool standby)
        {
            isStandby = standby;
            if (isStandby)
            {
                // Put character in stable grounded stance
                if (_rb != null)
                {
                    _rb.linearVelocity = Vector3.zero;
                    _rb.angularVelocity = Vector3.zero;
                }
            }
        }

        private void Update()
        {
            if (!isStandby) return;

            // Ambient gentle idle breathing or micro-adjustments
            // Keeps character grounded without active player input
            if (_rb != null && !_rb.isKinematic)
            {
                if (Mathf.Abs(_rb.linearVelocity.y) < 0.1f)
                {
                    _rb.linearVelocity = new Vector3(0f, _rb.linearVelocity.y, 0f);
                }
            }
        }
    }
}
