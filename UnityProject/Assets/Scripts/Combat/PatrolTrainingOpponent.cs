// PatrolTrainingOpponent.cs — POWER UNKNOWN V0.6.2 (Phase 06.2E)
// CSVS IT Tech — Fictional Training Opponent with Idle, Patrol, Detection, Approach,
// Attack, Defense/Block, HitReaction, and Recovery states.

using UnityEngine;
using CSVS.GodMode.Characters;

namespace CSVS.GodMode.Combat
{
    public enum OpponentAIState
    {
        Idle,
        Patrol,
        Approach,
        Attack,
        Defend,
        HitReaction,
        Recovering
    }

    public class PatrolTrainingOpponent : MonoBehaviour
    {
        [Header("Patrol & Detection")]
        [SerializeField] private float patrolRadius = 4.5f;
        [SerializeField] private float patrolSpeed = 1.6f;
        [SerializeField] private float chaseSpeed = 3.2f;
        [SerializeField] private float detectionRange = 10.0f;
        [SerializeField] private float attackRange = 2.0f;
        [SerializeField] private float maxHealth = 150f;

        public OpponentAIState CurrentState { get; private set; } = OpponentAIState.Patrol;
        public float CurrentHealth { get; private set; }
        public bool IsDefending => CurrentState == OpponentAIState.Defend;
        public int HitsTaken { get; private set; }

        private Vector3 _origin;
        private Vector3 _patrolTarget;
        private float _stateTimer = 0f;
        private int _lastAttackEventId = -1;
        private Transform _playerTarget;
        private Renderer _rend;
        private Color _baseColor = new Color(0.75f, 0.28f, 0.24f);

        private void Awake()
        {
            _origin = transform.position;
            CurrentHealth = maxHealth;
            PickNextPatrolPoint();
            _rend = GetComponentInChildren<Renderer>();
            if (_rend != null && _rend.material != null && _rend.material.HasProperty("_BaseColor"))
                _rend.material.SetColor("_BaseColor", _baseColor);
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            _stateTimer = Mathf.Max(0f, _stateTimer - dt);

            if (CurrentState == OpponentAIState.HitReaction)
            {
                if (_stateTimer <= 0f)
                {
                    CurrentState = OpponentAIState.Recovering;
                    _stateTimer = 0.6f;
                    SetTint(new Color(0.85f, 0.65f, 0.25f));
                }
                return;
            }

            if (CurrentState == OpponentAIState.Recovering)
            {
                if (_stateTimer <= 0f)
                {
                    if (CurrentHealth <= 0f) CurrentHealth = maxHealth;
                    CurrentState = OpponentAIState.Patrol;
                    SetTint(_baseColor);
                }
                return;
            }

            FindActivePlayer();

            if (_playerTarget != null)
            {
                float dist = Vector3.Distance(transform.position, _playerTarget.position);
                if (dist <= attackRange)
                {
                    Vector3 look = _playerTarget.position - transform.position;
                    look.y = 0f;
                    if (look.sqrMagnitude > 0.01f) transform.rotation = Quaternion.LookRotation(look.normalized);

                    if (_stateTimer <= 0f)
                    {
                        CurrentState = (HitsTaken % 3 == 2) ? OpponentAIState.Defend : OpponentAIState.Attack;
                        _stateTimer = 1.2f;
                        SetTint(CurrentState == OpponentAIState.Defend ? new Color(0.25f, 0.55f, 0.90f) : new Color(0.95f, 0.45f, 0.15f));
                    }
                    return;
                }
                else if (dist <= detectionRange)
                {
                    CurrentState = OpponentAIState.Approach;
                    Vector3 dir = (_playerTarget.position - transform.position);
                    dir.y = 0f;
                    if (dir.sqrMagnitude > 0.01f)
                    {
                        dir.Normalize();
                        transform.position += dir * (chaseSpeed * dt);
                        transform.rotation = Quaternion.LookRotation(dir);
                    }
                    return;
                }
            }

            // Patrol
            CurrentState = OpponentAIState.Patrol;
            Vector3 toPatrol = _patrolTarget - transform.position;
            toPatrol.y = 0f;
            if (toPatrol.magnitude < 0.4f)
            {
                CurrentState = OpponentAIState.Idle;
                PickNextPatrolPoint();
            }
            else
            {
                toPatrol.Normalize();
                transform.position += toPatrol * (patrolSpeed * dt);
                transform.rotation = Quaternion.LookRotation(toPatrol);
            }
        }

        public bool TakeDamage(float amount, Vector3 impulse, int attackEventId = -1)
        {
            if (attackEventId >= 0 && attackEventId == _lastAttackEventId) return false;
            if (attackEventId >= 0) _lastAttackEventId = attackEventId;

            float mult = IsDefending ? 0.35f : 1.0f;
            CurrentHealth = Mathf.Max(0f, CurrentHealth - amount * mult);
            HitsTaken++;
            CurrentState = OpponentAIState.HitReaction;
            _stateTimer = 0.5f;
            SetTint(Color.white);
            return true;
        }

        private void PickNextPatrolPoint()
        {
            Vector2 rnd = Random.insideUnitCircle * patrolRadius;
            _patrolTarget = new Vector3(_origin.x + rnd.x, _origin.y, _origin.z + rnd.y);
        }

        private void FindActivePlayer()
        {
            if (CharacterSwitchManager.Instance != null)
            {
                var id = CharacterSwitchManager.Instance.ActiveCharacterID;
                foreach (var pc in FindObjectsByType<CentralizedPlayerController>(FindObjectsSortMode.None))
                {
                    if (pc.CharacterID == id) { _playerTarget = pc.transform; return; }
                }
            }
        }

        private void SetTint(Color c)
        {
            if (_rend != null && _rend.material != null && _rend.material.HasProperty("_BaseColor"))
                _rend.material.SetColor("_BaseColor", c);
        }
    }
}
