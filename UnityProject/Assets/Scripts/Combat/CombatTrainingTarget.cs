// CombatTrainingTarget.cs — POWER UNKNOWN V0.6.1 (Phase 06.1E)
// CSVS IT Tech — Fictional Training Target with Duplicate-Hit Guard, Knockback & Auto-Reset.

using UnityEngine;

namespace CSVS.GodMode.Combat
{
    public class CombatTrainingTarget : MonoBehaviour
    {
        [SerializeField] private float maxHealth = 150f;
        [SerializeField] private float autoResetDelay = 4f;

        public float CurrentHealth { get; private set; }
        public float MaxHealth => maxHealth;
        public int HitCount { get; private set; }
        public bool IsFrozen { get; private set; }

        private int _lastAttackInstanceId = -1;
        private float _resetTimer = 0f;
        private float _freezeTimer = 0f;
        private Rigidbody _rb;
        private Vector3 _spawnPos;
        private Quaternion _spawnRot;
        private Renderer _rend;
        private Color _baseColor = Color.white;

        private void Awake()
        {
            CurrentHealth = maxHealth;
            _rb = GetComponent<Rigidbody>();
            _spawnPos = transform.position;
            _spawnRot = transform.rotation;
            _rend = GetComponentInChildren<Renderer>();
            if (_rend != null && _rend.sharedMaterial != null && _rend.sharedMaterial.HasProperty("_BaseColor"))
                _baseColor = _rend.sharedMaterial.GetColor("_BaseColor");
        }

        private void Update()
        {
            if (IsFrozen)
            {
                _freezeTimer -= Time.deltaTime;
                if (_freezeTimer <= 0f)
                {
                    IsFrozen = false;
                    SetTint(_baseColor);
                }
            }

            if (CurrentHealth <= 0f)
            {
                _resetTimer -= Time.deltaTime;
                if (_resetTimer <= 0f) ResetTarget();
            }
        }

        public bool TakeDamage(float amount, Vector3 impulse, int attackEventId = -1)
        {
            if (attackEventId >= 0 && attackEventId == _lastAttackInstanceId)
                return false; // Prevent duplicate damage from a single attack event

            if (attackEventId >= 0)
                _lastAttackInstanceId = attackEventId;

            CurrentHealth = Mathf.Max(0f, CurrentHealth - Mathf.Max(0f, amount));
            HitCount++;

            if (_rb != null && !_rb.isKinematic)
                _rb.AddForce(impulse, ForceMode.Impulse);

            if (CurrentHealth <= 0f)
            {
                _resetTimer = autoResetDelay;
                SetTint(new Color(0.5f, 0.5f, 0.5f));
            }
            else if (!IsFrozen)
            {
                SetTint(new Color(0.95f, 0.35f, 0.25f));
            }
            return true;
        }

        public void ApplyCryoFreeze(float duration)
        {
            IsFrozen = true;
            _freezeTimer = duration;
            SetTint(new Color(0.35f, 0.85f, 1.0f));
        }

        public void ResetTarget()
        {
            CurrentHealth = maxHealth;
            IsFrozen = false;
            _lastAttackInstanceId = -1;
            if (_rb != null)
            {
                _rb.linearVelocity = Vector3.zero;
                _rb.angularVelocity = Vector3.zero;
            }
            transform.position = _spawnPos;
            transform.rotation = _spawnRot;
            SetTint(_baseColor);
        }

        private void SetTint(Color c)
        {
            if (_rend != null && _rend.material != null && _rend.material.HasProperty("_BaseColor"))
                _rend.material.SetColor("_BaseColor", c);
        }
    }
}
