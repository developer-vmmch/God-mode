// PlayerCombatController.cs — POWER UNKNOWN V0.6.1 (Phase 06.1E)
// CSVS IT Tech — Fictional Melee Combo, Blocking, Officer Sidearm Aim/Shoot/Reload
// (with persistent ammo across character switches), Raj Lifting/Slam, and Water Girl Hydro Abilities.

using System.Collections.Generic;
using UnityEngine;
using CSVS.GodMode.Animation;
using CSVS.GodMode.Characters;
using CSVS.GodMode.Core;
using CSVS.GodMode.Physics3D;

namespace CSVS.GodMode.Combat
{
    public class PlayerCombatController : MonoBehaviour
    {
        [Header("Fictional Officer Blaster State (Persistent)")]
        [SerializeField] private int magazineSize = 12;
        [SerializeField] private int currentAmmo = 12;
        [SerializeField] private int reserveAmmo = 60;
        [SerializeField] private float fireRate = 0.18f;
        [SerializeField] private float reloadDuration = 1.1f;

        [Header("Melee & Ability Cooldowns")]
        [SerializeField] private float meleeCooldown = 0.38f;
        [SerializeField] private float abilityCooldown = 1.5f;

        public bool IsWeaponEquipped { get; private set; }
        public bool IsAiming { get; private set; }
        public bool IsBlocking { get; private set; }
        public bool IsReloading { get; private set; }
        public int CurrentAmmo => currentAmmo;
        public int ReserveAmmo => reserveAmmo;
        public int MagazineSize => magazineSize;
        public int ComboStep { get; private set; }
        public bool HasCarriedProp => _carriedProp != null;
        public int ShotsFired { get; private set; }
        public int MeleeSwings { get; private set; }

        private CentralizedPlayerController _pc;
        private CharacterAnimationController _animCtrl;
        private float _meleeTimer = 0f;
        private float _fireTimer = 0f;
        private float _reloadTimer = 0f;
        private float _abilityTimer = 0f;
        private int _attackEventCounter = 1;
        private InteractivePhysicsProp _carriedProp;
        private readonly HashSet<Collider> _swingHits = new HashSet<Collider>();

        private void Awake()
        {
            _pc = GetComponent<CentralizedPlayerController>();
            _animCtrl = GetComponent<CharacterAnimationController>();
            if (_pc != null && _pc.CharacterID == PlayableCharacterID.OfficerLourduraj)
                IsWeaponEquipped = true;
        }

        private void Update()
        {
            bool isActive = CharacterSwitchManager.Instance == null ||
                            (_pc != null && CharacterSwitchManager.Instance.ActiveCharacterID == _pc.CharacterID);
            if (!isActive || GameInputManager.IsInputLocked || GameInputManager.CurrentContext == InputContext.CharacterWheel)
            {
                if (_pc != null) _pc.IsAiming = false;
                IsAiming = false;
                IsBlocking = false;
                return;
            }

            float dt = Time.deltaTime;
            _meleeTimer = Mathf.Max(0f, _meleeTimer - dt);
            _fireTimer = Mathf.Max(0f, _fireTimer - dt);
            _abilityTimer = Mathf.Max(0f, _abilityTimer - dt);

            if (IsReloading)
            {
                _reloadTimer -= dt;
                if (_reloadTimer <= 0f) CompleteReload();
            }

            // Context guard: no shooting/combat while sitting
            if (_pc != null && _pc.IsSitting)
            {
                _pc.IsAiming = false;
                IsAiming = false;
                return;
            }

            // Weapon Holster / Equip toggle (Tab) for Officer
            if (_pc != null && _pc.CharacterID == PlayableCharacterID.OfficerLourduraj && GameInputManager.IsWeaponWheelHeld && Input.GetKeyDown(KeyCode.Alpha1))
                IsWeaponEquipped = !IsWeaponEquipped;

            // Aim / Block (RMB)
            bool rmb = GameInputManager.IsAimOrBlockHeld();
            if (_pc != null && _pc.CharacterID == PlayableCharacterID.OfficerLourduraj && IsWeaponEquipped)
            {
                IsAiming = rmb;
                IsBlocking = false;
                _pc.IsAiming = IsAiming;
            }
            else
            {
                IsAiming = false;
                IsBlocking = rmb;
                if (_pc != null) _pc.IsAiming = false;
                if (IsBlocking && _pc != null) _pc.SetActionOverrideState(PlayerActionState.Blocking, 0.1f);
            }

            // Reload (R)
            if (GameInputManager.WasReloadTriggered())
                TryStartReload();

            // Primary Fire / Shoot / Water Blast (LMB)
            if (GameInputManager.WasPrimaryFireTriggered)
                TryPrimaryAction();

            // Melee (F)
            if (GameInputManager.WasSuperPunchTriggered)
                TryMeleeAttack();

            // Character-Specific Power (Q)
            if (GameInputManager.WasGravityTetherTriggered)
                TryCharacterPower();

            // Interact / Lift / Carry / Throw (E)
            if (GameInputManager.WasGrabInteractTriggered)
                TryInteractOrCarry();

            UpdateCarriedPropPosition();
        }

        public bool TryMeleeAttack()
        {
            if (_meleeTimer > 0f || IsReloading || (_pc != null && _pc.IsSitting)) return false;

            _meleeTimer = meleeCooldown;
            ComboStep = (ComboStep % 3) + 1;
            MeleeSwings++;
            int eventId = _attackEventCounter++;
            _swingHits.Clear();

            if (_animCtrl != null) _animCtrl.SetCombatState(ComboStep);
            if (_pc != null) _pc.SetActionOverrideState(PlayerActionState.Fighting, 0.35f);

            float dmg = (_pc != null && _pc.CharacterID == PlayableCharacterID.StrengthHeroRaj) ? 45f : 22f;
            float range = (_pc != null && _pc.CharacterID == PlayableCharacterID.StrengthHeroRaj) ? 2.4f : 1.9f;
            Vector3 origin = transform.position + Vector3.up * 1.1f + transform.forward * 0.9f;

            Collider[] hits = Physics.OverlapSphere(origin, range, ~0, QueryTriggerInteraction.Ignore);
            foreach (var col in hits)
            {
                if (col.transform.IsChildOf(transform) || _swingHits.Contains(col)) continue;
                _swingHits.Add(col);

                var target = col.GetComponentInParent<CombatTrainingTarget>();
                if (target != null)
                {
                    target.TakeDamage(dmg, (transform.forward + Vector3.up * 0.25f) * (dmg * 0.18f), eventId);
                }
                else if (col.GetComponentInParent<PatrolTrainingOpponent>() is PatrolTrainingOpponent opp && opp != null)
                {
                    opp.TakeDamage(dmg, (transform.forward + Vector3.up * 0.25f) * (dmg * 0.18f), eventId);
                }
                else
                {
                    var prop = col.GetComponentInParent<InteractivePhysicsProp>();
                    if (prop != null) prop.ApplyImpulse((transform.forward + Vector3.up * 0.2f) * (dmg * 0.25f));
                }
            }
            return true;
        }

        public bool TryPrimaryAction()
        {
            if (IsReloading || _fireTimer > 0f || (_pc != null && _pc.IsSitting)) return false;

            if (_pc != null && _pc.CharacterID == PlayableCharacterID.OfficerLourduraj)
            {
                if (!IsWeaponEquipped) IsWeaponEquipped = true;
                if (currentAmmo <= 0)
                {
                    TryStartReload();
                    return false;
                }

                currentAmmo--;
                ShotsFired++;
                _fireTimer = fireRate;
                if (_pc != null) _pc.SetActionOverrideState(PlayerActionState.Shooting, 0.2f);

                Vector3 rayOrigin = Camera.main != null ? Camera.main.transform.position : transform.position + Vector3.up * 1.55f;
                Vector3 rayDir = Camera.main != null ? Camera.main.transform.forward : transform.forward;
                int eventId = _attackEventCounter++;

                if (Physics.Raycast(rayOrigin, rayDir, out RaycastHit hit, 80f, ~0, QueryTriggerInteraction.Ignore))
                {
                    var target = hit.collider.GetComponentInParent<CombatTrainingTarget>();
                    if (target != null)
                        target.TakeDamage(25f, rayDir * 6f, eventId);
                    else if (hit.collider.GetComponentInParent<PatrolTrainingOpponent>() is PatrolTrainingOpponent opp && opp != null)
                        opp.TakeDamage(25f, rayDir * 6f, eventId);
                    else
                    {
                        var prop = hit.collider.GetComponentInParent<InteractivePhysicsProp>();
                        if (prop != null) prop.ApplyImpulse(rayDir * 8f);
                    }
                }
                return true;
            }
            else if (_pc != null && _pc.CharacterID == PlayableCharacterID.WaterGirl)
            {
                // Hydro-kinetic jet pulse
                _fireTimer = 0.35f;
                Vector3 origin = transform.position + Vector3.up * 1.25f;
                if (Physics.Raycast(origin, transform.forward, out RaycastHit hit, 22f, ~0, QueryTriggerInteraction.Ignore))
                {
                    var target = hit.collider.GetComponentInParent<CombatTrainingTarget>();
                    if (target != null)
                        target.TakeDamage(20f, transform.forward * 10f, _attackEventCounter++);
                }
                return true;
            }

            return TryMeleeAttack();
        }

        public bool TryStartReload()
        {
            if (IsReloading || currentAmmo >= magazineSize || reserveAmmo <= 0) return false;
            if (_pc != null && _pc.CharacterID != PlayableCharacterID.OfficerLourduraj) return false;

            IsReloading = true;
            _reloadTimer = reloadDuration;
            if (_pc != null) _pc.SetActionOverrideState(PlayerActionState.Reloading, reloadDuration);
            return true;
        }

        public void CompleteReload()
        {
            int needed = magazineSize - currentAmmo;
            int transfer = Mathf.Min(needed, reserveAmmo);
            currentAmmo += transfer;
            reserveAmmo -= transfer;
            IsReloading = false;
            _reloadTimer = 0f;
        }

        public bool TryCharacterPower()
        {
            if (_abilityTimer > 0f || (_pc != null && _pc.IsSitting)) return false;
            _abilityTimer = abilityCooldown;

            if (_pc != null && _pc.CharacterID == PlayableCharacterID.StrengthHeroRaj)
            {
                // Seismic Ground Slam
                int eventId = _attackEventCounter++;
                Collider[] cols = Physics.OverlapSphere(transform.position, 5.5f, ~0, QueryTriggerInteraction.Ignore);
                foreach (var c in cols)
                {
                    if (c.transform.IsChildOf(transform)) continue;
                    var t = c.GetComponentInParent<CombatTrainingTarget>();
                    if (t != null) t.TakeDamage(55f, (c.transform.position - transform.position).normalized * 12f + Vector3.up * 5f, eventId);
                    var p = c.GetComponentInParent<InteractivePhysicsProp>();
                    if (p != null) p.ApplyImpulse((c.transform.position - transform.position).normalized * 14f + Vector3.up * 6f);
                }
                return true;
            }
            else if (_pc != null && _pc.CharacterID == PlayableCharacterID.WaterGirl)
            {
                // Cryo-Freeze wave
                Collider[] cols = Physics.OverlapSphere(transform.position + transform.forward * 2.5f, 4.5f, ~0, QueryTriggerInteraction.Ignore);
                foreach (var c in cols)
                {
                    var t = c.GetComponentInParent<CombatTrainingTarget>();
                    if (t != null) t.ApplyCryoFreeze(3.5f);
                }
                return true;
            }
            return false;
        }

        public bool TryInteractOrCarry()
        {
            if (_carriedProp != null)
            {
                // Throw carried prop (Raj throws harder)
                float throwForce = (_pc != null && _pc.CharacterID == PlayableCharacterID.StrengthHeroRaj) ? 24f : 8f;
                var rb = _carriedProp.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    rb.isKinematic = false;
                    rb.AddForce((transform.forward + Vector3.up * 0.25f).normalized * throwForce, ForceMode.Impulse);
                }
                _carriedProp = null;
                return true;
            }

            // Try Door interaction first
            Collider[] nearby = Physics.OverlapSphere(transform.position + Vector3.up * 1f, 2.3f);
            foreach (var c in nearby)
            {
                var door = c.GetComponentInParent<InteractiveDoor>();
                if (door != null) { door.ToggleDoor(); return true; }
            }

            // Try Prop lifting (Raj can lift heavy props; normal humans lift light props <= 35kg)
            float maxMass = (_pc != null && _pc.CharacterID == PlayableCharacterID.StrengthHeroRaj) ? 5000f : 35f;
            foreach (var c in nearby)
            {
                var prop = c.GetComponentInParent<InteractivePhysicsProp>();
                if (prop != null)
                {
                    var rb = prop.GetComponent<Rigidbody>();
                    if (rb != null && rb.mass <= maxMass)
                    {
                        rb.isKinematic = true;
                        _carriedProp = prop;
                        return true;
                    }
                }
            }
            return false;
        }

        private void UpdateCarriedPropPosition()
        {
            if (_carriedProp == null) return;
            _carriedProp.transform.position = transform.position + transform.forward * 0.9f + Vector3.up * 1.35f;
            _carriedProp.transform.rotation = transform.rotation;
        }
    }
}
