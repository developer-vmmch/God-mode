// ImprovedCameraController.cs
// CSVS GOD MODE — V0.3 Professional Third-Person Camera
// Smooth orbit, collision prevention, FOV transitions,
// mode-aware switching (ground / flight / vehicle / combat).

using UnityEngine;
using CSVS.GodMode.Player;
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

        // ─── Inspector ─────────────────────────────────────────────────────
        [Header("Target")]
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 shoulderOffset = new Vector3(0.42f, 1.52f, 0f);

        [Header("Distance")]
        [SerializeField] private float defaultDistance  = 3.6f;
        [SerializeField] private float flightDistance   = 5.5f;
        [SerializeField] private float vehicleDistance  = 5.2f;
        [SerializeField] private float minDistance      = 1.4f;
        [SerializeField] private float maxDistance      = 10f;
        [SerializeField] private float distanceScrollSpeed = 2.0f;

        [Header("Sensitivity")]
        [SerializeField] private float lookSensitivity  = 2.5f;
        [SerializeField] private float smoothTime       = 0.06f;

        [Header("Clamp")]
        [SerializeField] private float minPitch = -20f;
        [SerializeField] private float maxPitch =  55f;

        [Header("Collision")]
        [SerializeField] private LayerMask collisionMask = ~0;
        [SerializeField] private float cameraRadius    = 0.25f;
        [SerializeField] private float collisionBuffer = 0.15f;
        [SerializeField] private float minGroundClearance = 0.28f;

        [Header("FOV")]
        [SerializeField] private float defaultFOV         = 60f;
        [SerializeField] private float highSpeedFOV       = 85f;
        [SerializeField] private float combatFOV          = 55f;
        [SerializeField] private float fovTransitionSpeed = 5f;

        // ─── State ─────────────────────────────────────────────────────────
        public CameraMode ActiveMode { get; private set; } = CameraMode.ThirdPerson;
        public Transform Target => target;
        public float CurrentDistance => _currentDistance;
        public Vector3 ShoulderOffset => shoulderOffset;

        private float _yaw, _pitch = 12f;
        private float _currentDistance;
        private float _zoomOffset = 0f;
        private Vector3 _velocitySmooth;
        private Vector3 _smoothedTargetPos;
        private bool _hasTargetPos = false;
        private Camera _cam;
        private bool _firstPerson;

        // ─── Lifecycle ─────────────────────────────────────────────────────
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

            // Hide & lock cursor in-game (only in actual gameplay, harmless in tests)
            if (!Application.isBatchMode)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible   = false;
            }
        }

        private void LateUpdate()
        {
            if (!target) return;

            HandleInput();
            UpdateDistance();
            PositionCamera();
            UpdateFOV();
        }

        // ─── Input ─────────────────────────────────────────────────────────
        private void HandleInput()
        {
            if (GameInputManager.WasCameraToggleTriggered)
                ToggleFirstPerson();

            if (!_firstPerson)
            {
                Vector2 look = GameInputManager.LookDelta * lookSensitivity * Time.deltaTime * 60f;
                _yaw   += look.x;
                _pitch -= look.y;
                _pitch  = Mathf.Clamp(_pitch, minPitch, maxPitch);
            }

            // Scroll zoom (preserved across frames via _zoomOffset)
            float scroll = GameInputManager.ScrollDelta;
            if (Mathf.Abs(scroll) > 0.001f)
            {
                _zoomOffset = Mathf.Clamp(_zoomOffset - scroll * distanceScrollSpeed, minDistance - defaultDistance, maxDistance - defaultDistance);
            }
        }

        // ─── Distance by mode ──────────────────────────────────────────────
        private void UpdateDistance()
        {
            float baseDist = ActiveMode switch {
                CameraMode.Flight          => flightDistance,
                CameraMode.HighSpeedFlight => flightDistance + 2f,
                CameraMode.Vehicle         => vehicleDistance,
                CameraMode.Motorcycle      => vehicleDistance - 1f,
                _                          => defaultDistance,
            };

            float targetDist = _firstPerson ? 0f : Mathf.Clamp(baseDist + _zoomOffset, minDistance, maxDistance);
            _currentDistance = Mathf.Lerp(_currentDistance, targetDist, Time.deltaTime * 8f);
        }

        // ─── Camera position & collision ───────────────────────────────────
        private void PositionCamera()
        {
            if (!_hasTargetPos)
            {
                _smoothedTargetPos = target.position;
                _hasTargetPos = true;
            }
            else
            {
                _smoothedTargetPos = Vector3.Lerp(_smoothedTargetPos, target.position, 1f - Mathf.Exp(-14f * Time.deltaTime));
            }

            if (_firstPerson)
            {
                transform.position = _smoothedTargetPos + Vector3.up * shoulderOffset.y;
                transform.rotation = Quaternion.Euler(_pitch, _yaw, 0f);
                return;
            }

            Quaternion rotation = Quaternion.Euler(_pitch, _yaw, 0f);
            Vector3 worldShoulder = rotation * new Vector3(shoulderOffset.x, 0f, 0f) + Vector3.up * shoulderOffset.y;
            Vector3 pivotPoint = _smoothedTargetPos + worldShoulder;
            Vector3 desiredPos = pivotPoint - rotation * Vector3.forward * _currentDistance;

            // Sphere-cast collision check + ground clearance clamp
            Vector3 actualPos = SolveCollision(pivotPoint, desiredPos);
            actualPos = ClampAboveGround(actualPos);

            transform.position = Vector3.SmoothDamp(transform.position, actualPos, ref _velocitySmooth, smoothTime);
            transform.LookAt(pivotPoint);
        }

        private Vector3 SolveCollision(Vector3 pivot, Vector3 desired)
        {
            Vector3 delta = desired - pivot;
            float dist = delta.magnitude;
            if (dist < 0.001f) return desired;
            Vector3 dir = delta / dist;

            if (Physics.SphereCast(pivot, cameraRadius, dir, out RaycastHit hit, dist, collisionMask, QueryTriggerInteraction.Ignore))
            {
                // Ignore hits against the character's own collider
                if (target == null || !hit.transform.IsChildOf(target))
                    return pivot + dir * Mathf.Max(0.35f, hit.distance - collisionBuffer);
            }

            return desired;
        }

        private Vector3 ClampAboveGround(Vector3 camPos)
        {
            if (Physics.Raycast(camPos + Vector3.up * 1.5f, Vector3.down, out RaycastHit hit, 3.0f, collisionMask, QueryTriggerInteraction.Ignore))
            {
                if (target == null || !hit.transform.IsChildOf(target))
                {
                    float minY = hit.point.y + minGroundClearance;
                    if (camPos.y < minY)
                        camPos.y = minY;
                }
            }
            return camPos;
        }

        // ─── FOV ───────────────────────────────────────────────────────────
        private void UpdateFOV()
        {
            if (!_cam) return;
            float targetFOV = ActiveMode switch {
                CameraMode.HighSpeedFlight => highSpeedFOV,
                CameraMode.Combat          => combatFOV,
                _                          => defaultFOV,
            };
            _cam.fieldOfView = Mathf.Lerp(_cam.fieldOfView, targetFOV, Time.deltaTime * fovTransitionSpeed);
        }

        // ─── API ───────────────────────────────────────────────────────────
        public void SetPlayerMode(PlayerMode mode)
        {
            ActiveMode = mode == PlayerMode.Superhero ? CameraMode.Flight : CameraMode.ThirdPerson;
        }

        public void SetTarget(Transform newTarget)
        {
            bool wasNull = target == null;
            target = newTarget;
            if (wasNull && target != null)
            {
                _yaw = target.eulerAngles.y;
                _smoothedTargetPos = target.position;
                _hasTargetPos = true;
            }
        }

        public void SetCameraMode(CameraMode mode)
        {
            ActiveMode = mode;
        }

        public void SetHighSpeedMode(bool highSpeed)
        {
            if (ActiveMode == CameraMode.Flight || ActiveMode == CameraMode.HighSpeedFlight)
                ActiveMode = highSpeed ? CameraMode.HighSpeedFlight : CameraMode.Flight;
        }

        private void ToggleFirstPerson()
        {
            _firstPerson = !_firstPerson;
            ActiveMode   = _firstPerson ? CameraMode.FirstPerson : CameraMode.ThirdPerson;
        }
    }
}

