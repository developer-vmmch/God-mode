// ImprovedCameraController.cs — POWER UNKNOWN V0.5.0 (Phase 05B.1)
// CSVS IT Tech — Original Professional Third-Person Camera
// Frame-rate-independent mouse orbit, normalized scroll zoom, multi-character collision exclusion,
// ground-clearance protection, safe distant-switch snapping, and finite-pose recovery.

using System;
using UnityEngine;
using UnityEngine.InputSystem;
using CSVS.GodMode.Characters;
using CSVS.GodMode.Core;

namespace CSVS.GodMode.Player
{
    public class ImprovedCameraController : MonoBehaviour
    {
        public enum CameraMode
        {
            ThirdPerson,
            FirstPerson,
            Flight,
            HighSpeedFlight,
            Vehicle,
            Motorcycle,
            Combat,
        }

        [Header("Target")]
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 shoulderOffset = new Vector3(0.42f, 1.52f, 0f);

        [Header("Distance")]
        [SerializeField] private float defaultDistance  = 3.8f;
        [SerializeField] private float flightDistance   = 5.5f;
        [SerializeField] private float vehicleDistance  = 5.2f;
        [SerializeField] private float minDistance      = 2.0f;
        [SerializeField] private float maxDistance      = 7.5f;
        [SerializeField] private float distanceScrollSpeed = 0.55f;

        [Header("Sensitivity")]
        [SerializeField] private float lookSensitivity  = 0.14f;
        [SerializeField] private float gamepadSensitivity = 1.0f;
        [SerializeField] private bool invertY = false;
        [SerializeField] private float smoothTime       = 0.05f;

        [Header("Clamp")]
        [SerializeField] private float minPitch = -10f;
        [SerializeField] private float maxPitch =  65f;

        [Header("Collision")]
        [SerializeField] private LayerMask collisionMask = ~0;
        [SerializeField] private float cameraRadius    = 0.25f;
        [SerializeField] private float collisionBuffer = 0.18f;
        [SerializeField] private float minGroundClearance = 0.35f;

        [Header("FOV")]
        [SerializeField] private float defaultFOV         = 62f;
        [SerializeField] private float highSpeedFOV       = 82f;
        [SerializeField] private float combatFOV          = 56f;
        [SerializeField] private float fovTransitionSpeed = 5f;

        public CameraMode ActiveMode { get; private set; } = CameraMode.ThirdPerson;
        public Transform Target => target;
        public float CurrentDistance => _currentDistance;
        public Vector3 ShoulderOffset => shoulderOffset;
        public bool IsCursorCaptured => _cursorCaptured;
        public float Yaw => _yaw;
        public float Pitch => _pitch;

        private float _yaw = 0f;
        private float _pitch = 14f;
        private float _currentDistance;
        private float _zoomOffset = 0f;
        private float _shoulderSide = 1f;
        private Vector3 _velocitySmooth;
        private Vector3 _smoothedTargetPos;
        private bool _hasTargetPos = false;
        private Camera _cam;
        private bool _firstPerson = false;
        private bool _cursorCaptured = false;

        private void Awake()
        {
            _cam = GetComponent<Camera>() ?? Camera.main;
            _currentDistance = defaultDistance;
            if (collisionMask.value == 0)
                collisionMask = ~LayerMask.GetMask("Ignore Raycast");

            if (target != null)
            {
                _yaw = target.eulerAngles.y;
                _smoothedTargetPos = target.position;
                _hasTargetPos = true;
            }

            if (!Application.isBatchMode)
                SetCursorCaptured(true);
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            if (Application.isBatchMode) return;
            GameInputManager.SetWindowFocus(hasFocus);
            if (!hasFocus)
                SetCursorCaptured(false);
        }

        public void SetCursorCaptured(bool captured)
        {
            _cursorCaptured = captured;
            if (Application.isBatchMode) return;
            Cursor.lockState = captured ? CursorLockMode.Locked : CursorLockMode.None;
            Cursor.visible = !captured;
        }

        private void LateUpdate()
        {
            if (GameInputManager.WasPauseTriggered && GameInputManager.CurrentContext == InputContext.Gameplay)
            {
                SetCursorCaptured(!_cursorCaptured);
            }
            else if (!_cursorCaptured && GameInputManager.CurrentContext == InputContext.Gameplay &&
                     Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame && !Application.isBatchMode)
            {
                SetCursorCaptured(true);
            }

            if (!target)
            {
                RecoverSafeTarget();
                if (!target) return;
            }

            HandleInput();
            UpdateDistance();
            PositionCamera();
            UpdateFOV();
        }

        private void RecoverSafeTarget()
        {
            if (CharacterSwitchManager.Instance != null)
            {
                var activeCtrl = FindFirstObjectByType<CentralizedPlayerController>();
                if (activeCtrl != null)
                    SetTarget(activeCtrl.transform);
            }
        }

        private void HandleInput()
        {
            if (GameInputManager.WasCameraToggleTriggered)
                ToggleFirstPerson();

            if (!_firstPerson && (_cursorCaptured || Application.isBatchMode || Application.isEditor))
            {
                // Frame-rate-independent mouse pixel delta + time-scaled gamepad stick
                Vector2 mouse = GameInputManager.MouseLookDelta * lookSensitivity;
                Vector2 pad   = GameInputManager.GamepadLookDelta * gamepadSensitivity * Time.deltaTime;
                Vector2 look  = mouse + pad;

                _yaw   = Mathf.Repeat(_yaw + look.x, 360f);
                float ySign = invertY ? 1f : -1f;
                _pitch = Mathf.Clamp(_pitch + look.y * ySign, minPitch, maxPitch);
            }

            float scroll = GameInputManager.ScrollDelta;
            if (Mathf.Abs(scroll) > 0.001f)
            {
                _zoomOffset = Mathf.Clamp(
                    _zoomOffset - scroll * distanceScrollSpeed,
                    minDistance - defaultDistance,
                    maxDistance - defaultDistance
                );
            }
        }

        private void UpdateDistance()
        {
            float baseDist = ActiveMode switch
            {
                CameraMode.Flight          => flightDistance,
                CameraMode.HighSpeedFlight => flightDistance + 2f,
                CameraMode.Vehicle         => vehicleDistance,
                CameraMode.Motorcycle      => vehicleDistance - 1f,
                _                          => defaultDistance,
            };

            var pc = target != null ? target.GetComponent<CentralizedPlayerController>() : null;
            var mechCtrl = target != null ? target.GetComponent<OfficerMehazodeController>() : null;
            bool aiming = pc != null && pc.IsAiming;
            bool isMech = mechCtrl != null && mechCtrl.CurrentMode == OfficerGameplayMode.Mehazode;
            float targetDist = isMech ? 11.5f : (_firstPerson ? 0.45f : (aiming ? 1.85f : Mathf.Clamp(baseDist + _zoomOffset, minDistance, maxDistance)));
            _currentDistance = Mathf.Lerp(_currentDistance, targetDist, Time.deltaTime * 10f);
        }

        private void PositionCamera()
        {
            Vector3 targetPos = target.position;
            if (!IsFinite(targetPos))
                return;

            if (!_hasTargetPos)
            {
                _smoothedTargetPos = targetPos;
                _hasTargetPos = true;
            }
            else
            {
                _smoothedTargetPos = Vector3.Lerp(_smoothedTargetPos, targetPos, 1f - Mathf.Exp(-16f * Time.deltaTime));
            }

            Quaternion rotation = Quaternion.Euler(_pitch, _yaw, 0f);
            float effectiveHeight = shoulderOffset.y;
            var cc = target.GetComponent<CharacterController>();
            if (cc != null && cc.height > 0.5f)
                effectiveHeight = cc.height * 0.82f;

            Vector3 worldShoulder = rotation * new Vector3(shoulderOffset.x * _shoulderSide, 0f, 0f) + Vector3.up * effectiveHeight;
            Vector3 pivotPoint = _smoothedTargetPos + worldShoulder;
            Vector3 desiredPos = pivotPoint - rotation * Vector3.forward * _currentDistance;

            Vector3 actualPos = SolveCollision(pivotPoint, desiredPos);
            actualPos = ClampAboveGround(actualPos);

            if (!IsFinite(actualPos) || !IsFinite(pivotPoint))
            {
                actualPos = targetPos - target.forward * defaultDistance + Vector3.up * effectiveHeight;
                pivotPoint = targetPos + Vector3.up * effectiveHeight;
                _velocitySmooth = Vector3.zero;
            }

            transform.position = Vector3.SmoothDamp(transform.position, actualPos, ref _velocitySmooth, smoothTime);
            transform.LookAt(pivotPoint);
        }

        private Vector3 SolveCollision(Vector3 pivot, Vector3 desired)
        {
            Vector3 delta = desired - pivot;
            float dist = delta.magnitude;
            if (dist < 0.001f) return desired;
            Vector3 dir = delta / dist;

            RaycastHit[] hits = Physics.SphereCastAll(pivot, cameraRadius, dir, dist, collisionMask, QueryTriggerInteraction.Ignore);
            float closestValid = dist;
            for (int i = 0; i < hits.Length; i++)
            {
                var h = hits[i];
                if (h.collider == null) continue;
                // Exclude ALL playable character hierarchies so another hero never blocks the camera
                if (h.collider.GetComponentInParent<CentralizedPlayerController>() != null) continue;
                if (h.collider is CharacterController) continue;
                if (h.distance < closestValid)
                    closestValid = h.distance;
            }

            if (closestValid < dist)
            {
                float safeDist = Mathf.Max(0.55f, closestValid - collisionBuffer);
                return pivot + dir * safeDist;
            }

            return desired;
        }

        private Vector3 ClampAboveGround(Vector3 camPos)
        {
            if (Physics.Raycast(camPos + Vector3.up * 2.0f, Vector3.down, out RaycastHit hit, 3.5f, collisionMask, QueryTriggerInteraction.Ignore))
            {
                if (hit.collider != null && hit.collider.GetComponentInParent<CentralizedPlayerController>() == null)
                {
                    float minY = hit.point.y + minGroundClearance;
                    if (camPos.y < minY)
                        camPos.y = minY;
                }
            }
            return camPos;
        }

        private void UpdateFOV()
        {
            if (!_cam) return;
            float targetFOV = ActiveMode switch
            {
                CameraMode.HighSpeedFlight => highSpeedFOV,
                CameraMode.Combat          => combatFOV,
                _                          => defaultFOV,
            };
            _cam.fieldOfView = Mathf.Lerp(_cam.fieldOfView, targetFOV, Time.deltaTime * fovTransitionSpeed);
        }

        private static bool IsFinite(Vector3 v) => float.IsFinite(v.x) && float.IsFinite(v.y) && float.IsFinite(v.z);

        public void SetPlayerMode(PlayerMode mode)
        {
            ActiveMode = mode == PlayerMode.Superhero ? CameraMode.Flight : CameraMode.ThirdPerson;
        }

        public void SetTarget(Transform newTarget)
        {
            bool wasNull = target == null;
            target = newTarget;
            if (target != null)
            {
                // Snap smoothed position & camera transform on first init or distant character switch (>4m)
                // so camera never travels through buildings or ground
                if (wasNull || !_hasTargetPos || Vector3.Distance(_smoothedTargetPos, target.position) > 4.0f)
                {
                    _yaw = target.eulerAngles.y;
                    _smoothedTargetPos = target.position;
                    _hasTargetPos = true;
                    _velocitySmooth = Vector3.zero;
                    Quaternion rot = Quaternion.Euler(_pitch, _yaw, 0f);
                    Vector3 pivot = _smoothedTargetPos + rot * new Vector3(shoulderOffset.x * _shoulderSide, 0f, 0f) + Vector3.up * shoulderOffset.y;
                    Vector3 desired = pivot - rot * Vector3.forward * _currentDistance;
                    transform.position = ClampAboveGround(SolveCollision(pivot, desired));
                    transform.LookAt(pivot);
                }
            }
        }

        public void SetCameraMode(CameraMode mode) => ActiveMode = mode;
        public void SetSensitivity(float sens) => lookSensitivity = Mathf.Clamp(sens, 0.02f, 2.0f);
        public void SetInvertY(bool invert) => invertY = invert;
        public void ToggleShoulder() => _shoulderSide = -_shoulderSide;

        public void SetHighSpeedMode(bool highSpeed)
        {
            if (ActiveMode == CameraMode.Flight || ActiveMode == CameraMode.HighSpeedFlight)
                ActiveMode = highSpeed ? CameraMode.HighSpeedFlight : CameraMode.Flight;
        }

        private void ToggleFirstPerson()
        {
            _firstPerson = !_firstPerson;
            ActiveMode = _firstPerson ? CameraMode.FirstPerson : CameraMode.ThirdPerson;
        }
    }
}
