// StrengthHeroRajController.cs — POWER UNKNOWN
// Section 6: Strength Hero Raj / Arul Raj (Slot 02)
// Muscular human superhero, black & gold armor, seismic shocks, heavy lifting.

using System;
using UnityEngine;
using CSVS.GodMode.Core;
using CSVS.GodMode.Animation;

namespace CSVS.GodMode.Characters
{
    public class StrengthHeroRajController : MonoBehaviour
    {
        [Header("Seismic Power Configuration")]
        [SerializeField] private float shockwaveRadius = 16f;
        [SerializeField] private float shockwaveImpactForce = 450f;
        [SerializeField] private float liftStrengthCapacity = 5000f; // kg

        [Header("State")]
        [SerializeField] private bool isChargingGroundSlam = false;
        [SerializeField] private Rigidbody carriedObject = null;

        public event Action OnSeismicGroundSlamExecuted;
        public event Action<Rigidbody> OnHeavyObjectLifted;
        public event Action OnHeavyObjectThrown;

        private Rigidbody _rb;
        private CharacterRuntimeState _runtimeState;
        private CharacterAnimationController _animController;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            _animController = GetComponent<CharacterAnimationController>();
        }

        private void Start()
        {
            if (CharacterSwitchManager.Instance != null)
            {
                _runtimeState = CharacterSwitchManager.Instance.GetRuntimeState(PlayableCharacterID.StrengthHeroRaj);
            }
        }

        private void Update()
        {
            // Only process input if Strength Hero Raj is active
            if (CharacterSwitchManager.Instance != null && 
                CharacterSwitchManager.Instance.ActiveCharacterID != PlayableCharacterID.StrengthHeroRaj)
                return;

            if (GameInputManager.IsInputLocked || GameInputManager.CurrentContext == InputContext.CharacterWheel)
                return;

            // Ground Slam Shockwave (Q key or Primary Attack while airborne)
            if (GameInputManager.WasGravityTetherTriggered || (GameInputManager.WasPrimaryFireTriggered && !IsGrounded()))
            {
                ExecuteGroundImpact();
            }

            // Heavy Lifting / Throwing (E key)
            if (GameInputManager.WasGrabInteractTriggered)
            {
                if (carriedObject == null)
                    TryLiftNearbyDebris();
                else
                    ThrowCarriedDebris();
            }
        }

        public void ExecuteGroundImpact()
        {
            if (_runtimeState != null && !_runtimeState.ConsumeEnergy(25f))
                return;

            Debug.Log("[StrengthHeroRaj] Ground impact executed! Radiating seismic shockwave.");
            if (_animController != null) _animController.SetCombatState(2); // HeavyMelee animation
            Collider[] colliders = Physics.OverlapSphere(transform.position, shockwaveRadius);
            foreach (var col in colliders)
            {
                if (col.gameObject == gameObject) continue;
                var rb = col.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    rb.AddExplosionForce(shockwaveImpactForce, transform.position, shockwaveRadius, 2.5f, ForceMode.Impulse);
                }
            }
            OnSeismicGroundSlamExecuted?.Invoke();
        }

        private void TryLiftNearbyDebris()
        {
            RaycastHit hit;
            if (Physics.SphereCast(transform.position + Vector3.up, 1.2f, transform.forward, out hit, 3.5f))
            {
                var targetRb = hit.collider.GetComponent<Rigidbody>();
                if (targetRb != null && targetRb.mass <= liftStrengthCapacity)
                {
                    carriedObject = targetRb;
                    carriedObject.isKinematic = true;
                    carriedObject.transform.SetParent(transform);
                    carriedObject.transform.localPosition = new Vector3(0f, 2.2f, 1.0f);
                    if (_animController != null) _animController.SetCombatState(4); // Lift -> Carry
                    OnHeavyObjectLifted?.Invoke(carriedObject);
                    Debug.Log($"[StrengthHeroRaj] Lifted heavy object: {carriedObject.name} ({carriedObject.mass}kg)");
                }
            }
        }

        private void ThrowCarriedDebris()
        {
            if (carriedObject == null) return;
            carriedObject.transform.SetParent(null);
            carriedObject.isKinematic = false;
            carriedObject.linearVelocity = transform.forward * 28f + Vector3.up * 4f;
            Debug.Log($"[StrengthHeroRaj] Hurled heavy object: {carriedObject.name}");
            carriedObject = null;
            if (_animController != null) _animController.SetCombatState(6); // Throw animation
            OnHeavyObjectThrown?.Invoke();
        }

        private bool IsGrounded()
        {
            return Physics.Raycast(transform.position + Vector3.up * 0.1f, Vector3.down, 0.35f);
        }
    }
}
