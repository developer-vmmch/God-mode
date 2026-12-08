// CentralizedPlayerController.cs — POWER UNKNOWN
// Unified responsive locomotion controller respecting individual character movement profiles.
// Camera-relative navigation, diagonal normalization, slope handling, and step climbing.

using System;
using UnityEngine;
using CSVS.GodMode.Core;
using CSVS.GodMode.Physics3D;

namespace CSVS.GodMode.Characters
{
    public enum PlayerActionState
    {
        Idle,
        Walking,
        Jogging,
        Running,
        Sprinting,
        Crouching,
        CrouchWalking,
        Prone,
        Crawling,
        Sitting,
        SittingDown,
        StandingUp,
        Jumping,
        Falling,
        Landing,
        Dodging,
        Rolling,
        Vaulting,
        Interacting,
        Carrying,
        Fighting,
        Aiming,
        Shooting,
        Reloading,
        Blocking,
        HitReaction,
        Ragdoll,
        Recovering,
        Driving,
        Swimming
    }

    [RequireComponent(typeof(CharacterController))]
    public class CentralizedPlayerController : MonoBehaviour
    {
        [Header("Character Identity")]
        [SerializeField] private PlayableCharacterID characterID;
        public PlayableCharacterID CharacterID => characterID;

        [Header("Locomotion Tuning")]
        [SerializeField] private CharacterMovementProfile movementProfile = new CharacterMovementProfile();
        [SerializeField] private float coyoteTimeDuration = 0.15f;
        [SerializeField] private float jumpBufferDuration = 0.12f;
        [SerializeField] private float airControlFactor = 0.65f;

        [Header("State")]
        [SerializeField] private bool isGrounded = true;
        [SerializeField] private float currentSpeed = 0f;
        public float CurrentSpeed => currentSpeed;
        public bool IsGrounded => isGrounded;
        public Vector3 CurrentVelocity => _velocity;
        public float MaxSprintSpeed => movementProfile.SprintSpeed;
        public bool IsSprinting => !IsCrouching && !IsProne && !IsSitting && GameInputManager.IsSprintHeld() && currentSpeed > movementProfile.RunSpeed * 0.9f;
        public PlayerActionState CurrentActionState { get; private set; } = PlayerActionState.Idle;
        public bool IsCrouching { get; private set; }
        public bool IsProne { get; private set; }
        public bool IsSitting { get; private set; }
        public bool IsWalkToggled { get; private set; }
        public bool IsDodging { get; private set; }
        public bool IsVaulting { get; private set; }
        public bool IsAiming { get; set; }
        public bool IsInWater { get; set; }

        private CharacterController _cc;
        private GravityReceiver _gravityReceiver;
        private Transform _cameraTransform;
        private Vector3 _velocity;
        private Vector3 _currentMoveDir;
        private Vector3 _lastSafeGroundedPos;
        private bool _hasSafeGroundedPos = false;
        private bool _wasGrounded = true;
        private float _verticalVelocity = 0f;
        private float _coyoteTimer = 0f;
        private float _jumpBufferTimer = 0f;
        private float _standHeight = 1.85f;
        private Vector3 _standCenter = new Vector3(0f, 0.945f, 0f);
        private float _dodgeTimer = 0f;
        private float _dodgeCooldown = 0f;
        private Vector3 _dodgeDir = Vector3.zero;
        private InteractiveSeatAnchor _activeSeat;
        private Vector3 _preSitPosition;
        private PlayerActionState _combatOverride = PlayerActionState.Idle;
        private float _combatOverrideTimer = 0f;
        private const float Gravity = -19.62f;

        private void Awake()
        {
            _cc = GetComponent<CharacterController>();
            _standHeight = _cc.height;
            _standCenter = _cc.center;
            _gravityReceiver = GetComponent<GravityReceiver>();
            if (Camera.main != null)
                _cameraTransform = Camera.main.transform;
            _lastSafeGroundedPos = transform.position;
            _hasSafeGroundedPos = true;
        }

        private void Start()
        {
            // Sync profile from definition if available
            if (CharacterSwitchManager.Instance != null)
            {
                var def = CharacterSwitchManager.Instance.GetDefinition(characterID);
                if (def != null)
                {
                    movementProfile = def.Movement;
                }
            }
        }

        private void Update()
        {
            bool isActive = CharacterSwitchManager.Instance == null ||
                            CharacterSwitchManager.Instance.ActiveCharacterID == characterID;

            if (!isActive)
            {
                // Keep inactive characters grounded so they never float on spawn or after switching
                UpdateGroundStatus();
                if (!isGrounded && _cc != null && _cc.enabled && gameObject.activeInHierarchy)
                {
                    _verticalVelocity += Gravity * Time.deltaTime;
                    _cc.Move(Vector3.up * _verticalVelocity * Time.deltaTime);
                }
                else
                {
                    currentSpeed = 0f;
                    _velocity = Vector3.zero;
                }
                return;
            }

            if (_cameraTransform == null && Camera.main != null)
                _cameraTransform = Camera.main.transform;

            UpdateGroundStatus();
            ProcessLocomotion();
        }

        private void UpdateGroundStatus()
        {
            bool prevGrounded = _wasGrounded;
            isGrounded = _cc.isGrounded;
            _wasGrounded = isGrounded;
            if (isGrounded)
            {
                _coyoteTimer = coyoteTimeDuration;
                if (_verticalVelocity < 0f)
                    _verticalVelocity = -2f; // Slight downward snap to stick to slopes
                _lastSafeGroundedPos = transform.position;
                _hasSafeGroundedPos = true;

                if (_gravityReceiver != null)
                    _gravityReceiver.SetMovementState(prevGrounded ? GravityMovementState.Grounded : GravityMovementState.Landing);
            }
            else
            {
                _coyoteTimer = Mathf.Max(0f, _coyoteTimer - Time.deltaTime);
                if (_gravityReceiver != null)
                {
                    if (_gravityReceiver.IsInGravityVolume)
                        _gravityReceiver.SetMovementState(GravityMovementState.GravityAffected);
                    else
                        _gravityReceiver.SetMovementState(_verticalVelocity > 0.1f ? GravityMovementState.Jumping : GravityMovementState.Falling);
                }

                // Safe recovery if character ever falls below playable world bounds
                if (transform.position.y < -25f && _hasSafeGroundedPos)
                {
                    _cc.enabled = false;
                    transform.position = _lastSafeGroundedPos + Vector3.up * 0.25f;
                    _cc.enabled = true;
                    _verticalVelocity = 0f;
                }
            }
        }

        private void ProcessLocomotion()
        {
            float dt = Time.deltaTime;
            _dodgeCooldown = Mathf.Max(0f, _dodgeCooldown - dt);
            if (_combatOverrideTimer > 0f)
                _combatOverrideTimer = Mathf.Max(0f, _combatOverrideTimer - dt);

            // Handle posture & interaction inputs
            if (GameInputManager.WasWalkToggleTriggered()) IsWalkToggled = !IsWalkToggled;
            if (GameInputManager.WasSitTriggered()) TrySitOrStand();
            if (!IsSitting)
            {
                if (GameInputManager.WasCrouchTriggered()) ToggleCrouch();
                if (GameInputManager.WasProneTriggered()) ToggleProne();
                if (GameInputManager.WasDodgeTriggered()) TryDodge(Vector3.zero);
            }

            if (IsSitting)
            {
                currentSpeed = 0f;
                _velocity = Vector3.zero;
                CurrentActionState = PlayerActionState.Sitting;
                // Allow standing up with Jump as well
                if (GameInputManager.WasJumpTriggered()) StandUpFromSeat();
                return;
            }

            if (IsDodging)
            {
                _dodgeTimer -= dt;
                Vector3 dodgeMotion = _dodgeDir * (movementProfile.SprintSpeed * 1.15f) + Vector3.up * _verticalVelocity;
                _verticalVelocity += Gravity * dt;
                _cc.Move(dodgeMotion * dt);
                currentSpeed = movementProfile.SprintSpeed;
                CurrentActionState = PlayerActionState.Dodging;
                if (_dodgeTimer <= 0f) IsDodging = false;
                return;
            }

            Vector2 input = GameInputManager.MoveInput;
            bool isSprint = !IsCrouching && !IsProne && GameInputManager.IsSprintHeld();

            // Track jump buffering / low-obstacle vault
            if (GameInputManager.WasJumpTriggered())
            {
                if (IsProne) ToggleProne();
                else if (IsCrouching) ToggleCrouch();
                else if (!TryVault())
                    _jumpBufferTimer = jumpBufferDuration;
            }
            else
                _jumpBufferTimer = Mathf.Max(0f, _jumpBufferTimer - dt);

            // Determine target speed based on posture, walk toggle, and sprint
            float targetSpeed = 0f;
            if (input.sqrMagnitude > 0.01f)
            {
                if (IsProne)
                    targetSpeed = movementProfile.WalkSpeed * 0.45f;
                else if (IsCrouching)
                    targetSpeed = movementProfile.WalkSpeed * 0.72f;
                else if (isSprint)
                    targetSpeed = movementProfile.SprintSpeed;
                else if (IsWalkToggled || input.magnitude <= 0.7f)
                    targetSpeed = movementProfile.WalkSpeed;
                else
                    targetSpeed = movementProfile.RunSpeed;
            }

            // Smooth acceleration / deceleration
            float accelRate = (targetSpeed > currentSpeed) ? movementProfile.Acceleration : movementProfile.Deceleration;
            if (!isGrounded) accelRate *= airControlFactor;
            currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, accelRate * dt);

            // Camera-relative direction calculation
            if (input.sqrMagnitude > 0.01f && _cameraTransform != null)
            {
                Vector3 camForward = _cameraTransform.forward;
                Vector3 camRight = _cameraTransform.right;
                camForward.y = 0f;
                camRight.y = 0f;
                camForward.Normalize();
                camRight.Normalize();

                Vector3 desiredDir = (camForward * input.y + camRight * input.x).normalized;
                float turnRate = isGrounded ? movementProfile.RotationSpeed : movementProfile.RotationSpeed * airControlFactor;
                _currentMoveDir = Vector3.Slerp(_currentMoveDir.sqrMagnitude > 0.001f ? _currentMoveDir : desiredDir, desiredDir, turnRate * dt).normalized;

                if (!IsAiming)
                {
                    Quaternion targetRot = Quaternion.LookRotation(_currentMoveDir);
                    transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, turnRate * dt);
                }
            }
            else if (currentSpeed < 0.05f)
            {
                _currentMoveDir = transform.forward;
            }

            if (IsAiming && _cameraTransform != null)
            {
                Vector3 aimFwd = _cameraTransform.forward;
                aimFwd.y = 0f;
                if (aimFwd.sqrMagnitude > 0.001f)
                    transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(aimFwd.normalized), 16f * dt);
            }

            // Jump (with Coyote Time & Jump Buffering)
            if (_jumpBufferTimer > 0f && _coyoteTimer > 0f && !IsCrouching && !IsProne)
            {
                _verticalVelocity = Mathf.Sqrt(movementProfile.JumpForce * -2f * Gravity);
                _coyoteTimer = 0f;
                _jumpBufferTimer = 0f;
                isGrounded = false;
            }

            // Apply gravity (respecting per-entity GravityReceiver profile without altering global Physics.gravity)
            float gravMult = _gravityReceiver != null ? _gravityReceiver.ActiveProfile.GravityMultiplier : 1.0f;
            float effGravity = Gravity * gravMult;
            if (gravMult <= 0.001f && _gravityReceiver != null && _gravityReceiver.ActiveProfile.Mode == GravityMode.Zero)
            {
                _verticalVelocity = Mathf.MoveTowards(_verticalVelocity, 0f, _gravityReceiver.ActiveProfile.LinearDamping * 5f * dt);
            }
            else
            {
                _verticalVelocity += effGravity * dt;
            }

            // Combined motion vector
            Vector3 finalMotion = (_currentMoveDir * currentSpeed) + (Vector3.up * _verticalVelocity);
            _velocity = finalMotion;
            if (_cc != null && _cc.enabled && gameObject.activeInHierarchy)
                _cc.Move(finalMotion * dt);

            UpdateActionState(isSprint);
        }

        private void UpdateActionState(bool isSprint)
        {
            if (_combatOverrideTimer > 0f)
            {
                CurrentActionState = _combatOverride;
                return;
            }
            if (IsInWater)
            {
                CurrentActionState = PlayerActionState.Swimming;
                return;
            }
            if (IsAiming)
            {
                CurrentActionState = PlayerActionState.Aiming;
                return;
            }
            if (!isGrounded)
            {
                CurrentActionState = _verticalVelocity > 0.2f ? PlayerActionState.Jumping : PlayerActionState.Falling;
                return;
            }
            if (IsProne)
            {
                CurrentActionState = currentSpeed > 0.15f ? PlayerActionState.Crawling : PlayerActionState.Prone;
                return;
            }
            if (IsCrouching)
            {
                CurrentActionState = currentSpeed > 0.15f ? PlayerActionState.CrouchWalking : PlayerActionState.Crouching;
                return;
            }
            if (currentSpeed < 0.15f) CurrentActionState = PlayerActionState.Idle;
            else if (isSprint) CurrentActionState = PlayerActionState.Sprinting;
            else if (currentSpeed > movementProfile.WalkSpeed * 1.15f) CurrentActionState = PlayerActionState.Running;
            else CurrentActionState = PlayerActionState.Walking;
        }

        public bool HasOverheadClearance(float targetHeight)
        {
            float currentTop = transform.position.y + _cc.height;
            float needed = targetHeight - _cc.height;
            if (needed <= 0.05f) return true;
            float r = _cc.radius * 0.85f;
            Vector3 origin = new Vector3(transform.position.x, currentTop + r + 0.02f, transform.position.z);
            RaycastHit[] hits = Physics.SphereCastAll(origin, r, Vector3.up, needed, ~0, QueryTriggerInteraction.Ignore);
            foreach (var h in hits)
            {
                if (h.collider != _cc && !h.collider.transform.IsChildOf(transform))
                    return false;
            }
            return true;
        }

        public bool ToggleCrouch()
        {
            if (IsSitting) return false;
            if (!IsCrouching)
            {
                IsProne = false;
                IsCrouching = true;
                ApplyCapsuleHeight(1.15f);
                return true;
            }
            if (!HasOverheadClearance(_standHeight)) return false;
            IsCrouching = false;
            ApplyCapsuleHeight(_standHeight);
            return true;
        }

        public bool ToggleProne()
        {
            if (IsSitting) return false;
            if (!IsProne)
            {
                IsCrouching = false;
                IsProne = true;
                ApplyCapsuleHeight(0.55f);
                return true;
            }
            if (!HasOverheadClearance(_standHeight)) return false;
            IsProne = false;
            ApplyCapsuleHeight(_standHeight);
            return true;
        }

        private void ApplyCapsuleHeight(float h)
        {
            if (_cc == null) return;
            _cc.height = h;
            _cc.center = new Vector3(0f, h * 0.5f + _cc.skinWidth, 0f);
        }

        public bool TrySitOrStand()
        {
            if (IsSitting) return StandUpFromSeat();
            var seat = InteractiveSeatAnchor.FindNearestAvailable(transform.position);
            if (seat == null) return false;
            IsCrouching = false;
            IsProne = false;
            ApplyCapsuleHeight(1.15f);
            _preSitPosition = transform.position;
            _activeSeat = seat;
            _activeSeat.SetOccupied(true);
            _cc.enabled = false;
            transform.position = new Vector3(seat.SeatWorldPosition.x, seat.SeatWorldPosition.y - 0.42f, seat.SeatWorldPosition.z);
            transform.rotation = Quaternion.LookRotation(seat.SeatForward, Vector3.up);
            _cc.enabled = true;
            IsSitting = true;
            GameInputManager.CurrentContext = InputContext.Sitting;
            CurrentActionState = PlayerActionState.Sitting;
            return true;
        }

        public bool StandUpFromSeat()
        {
            if (!IsSitting) return false;
            if (!HasOverheadClearance(_standHeight)) return false;
            IsSitting = false;
            if (_activeSeat != null) _activeSeat.SetOccupied(false);
            _activeSeat = null;
            _cc.enabled = false;
            transform.position = _preSitPosition;
            _cc.enabled = true;
            ApplyCapsuleHeight(_standHeight);
            isGrounded = true;
            _verticalVelocity = -2f;
            GameInputManager.CurrentContext = InputContext.Gameplay;
            CurrentActionState = PlayerActionState.Idle;
            return true;
        }

        public bool TryDodge(Vector3 explicitDir)
        {
            if (IsDodging || _dodgeCooldown > 0f || IsSitting || !isGrounded) return false;
            Vector3 dir = explicitDir.sqrMagnitude > 0.01f ? explicitDir.normalized : (_currentMoveDir.sqrMagnitude > 0.01f ? _currentMoveDir : transform.forward);
            // Prevent dodging through solid walls (ignoring self collider)
            RaycastHit[] hits = Physics.SphereCastAll(transform.position + Vector3.up * 0.8f, 0.25f, dir, 1.2f, ~0, QueryTriggerInteraction.Ignore);
            foreach (var h in hits)
            {
                if (h.collider != _cc && !h.collider.transform.IsChildOf(transform))
                    return false;
            }
            _dodgeDir = dir;
            IsDodging = true;
            _dodgeTimer = 0.28f;
            _dodgeCooldown = 0.75f;
            CurrentActionState = PlayerActionState.Dodging;
            return true;
        }

        public bool TryVault()
        {
            if (!isGrounded || IsCrouching || IsProne || IsSitting) return false;
            Vector3 lowOrigin = transform.position + Vector3.up * 0.45f;
            Vector3 highOrigin = transform.position + Vector3.up * 1.35f;
            if (Physics.Raycast(lowOrigin, transform.forward, out _, 1.1f, ~0, QueryTriggerInteraction.Ignore) &&
                !Physics.Raycast(highOrigin, transform.forward, 1.3f, ~0, QueryTriggerInteraction.Ignore))
            {
                _verticalVelocity = Mathf.Sqrt(1.35f * -2f * Gravity);
                CurrentActionState = PlayerActionState.Vaulting;
                return true;
            }
            return false;
        }

        public void SetActionOverrideState(PlayerActionState state, float duration)
        {
            _combatOverride = state;
            _combatOverrideTimer = duration;
            CurrentActionState = state;
        }

        public void SetCharacterID(PlayableCharacterID id)
        {
            characterID = id;
        }

        public void ResetMotion()
        {
            currentSpeed = 0f;
            _velocity = Vector3.zero;
            _verticalVelocity = -2f;
            _coyoteTimer = 0f;
            _jumpBufferTimer = 0f;
        }

        public void SetMovementProfile(CharacterMovementProfile profile)
        {
            movementProfile = profile;
        }
    }
}
