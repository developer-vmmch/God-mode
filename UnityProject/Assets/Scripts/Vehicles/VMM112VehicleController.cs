// VMM112VehicleController.cs — POWER UNKNOWN V0.5D
// CSVS IT Tech — VMM-112 Futuristic Police Cruiser Physics, Wheel Spin/Steering,
// Hinged Doors (G), Handbrake (Space), Siren/Lightbar (H), and Mehazode PZ-01 Transform (T).

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using CSVS.GodMode.Characters;
using CSVS.GodMode.Core;

namespace CSVS.GodMode.Vehicles
{
    [RequireComponent(typeof(Rigidbody))]
    public class VMM112VehicleController : MonoBehaviour
    {
        [Header("VMM-112 Physics Tuning")]
        [SerializeField] private float maxForwardSpeed = 22f;
        [SerializeField] private float maxReverseSpeed = 8f;
        [SerializeField] private float acceleration = 15f;
        [SerializeField] private float brakingDecel = 26f;
        [SerializeField] private float steerSpeedDeg = 82f;
        [SerializeField] private float enterRadius = 4.0f;

        public bool IsDriven { get; private set; }
        public bool IsSirenActive { get; private set; }
        public bool IsBraking { get; private set; }
        public bool IsReversing { get; private set; }
        public bool IsDoorOpen { get; private set; }
        public float CurrentSpeed { get; private set; }
        public float VehicleHealth { get; private set; } = 500f;
        public float MaxVehicleHealth => 500f;

        private Rigidbody _rb;
        private CentralizedPlayerController _driver;
        private Transform _doorL, _doorR;
        private readonly List<Transform> _wheels = new List<Transform>();
        private readonly List<Transform> _frontWheels = new List<Transform>();
        private Renderer _redBar, _blueBar, _tailL, _tailR;
        private float _steerAngle = 0f;
        private float _sirenTimer = 0f;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            _rb.mass = 1550f;
            _rb.centerOfMass = new Vector3(0f, -0.38f, 0f);
            _rb.linearDamping = 0.4f;
            _rb.angularDamping = 2.5f;
            _rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;

            CacheVehicleParts();
        }

        private void CacheVehicleParts()
        {
            foreach (Transform t in GetComponentsInChildren<Transform>(true))
            {
                if (t.name.Contains("Door_L")) _doorL = t;
                else if (t.name.Contains("Door_R")) _doorR = t;
                else if (t.name.Contains("VMM112_Wheel_"))
                {
                    _wheels.Add(t);
                    if (t.name.Contains("FL") || t.name.Contains("FR"))
                        _frontWheels.Add(t);
                }
                else if (t.name.Contains("Lightbar_Red")) _redBar = t.GetComponent<Renderer>();
                else if (t.name.Contains("Lightbar_Blue")) _blueBar = t.GetComponent<Renderer>();
                else if (t.name.Contains("Taillight"))
                {
                    if (_tailL == null) _tailL = t.GetComponent<Renderer>();
                    else _tailR = t.GetComponent<Renderer>();
                }
            }
        }

        private void Update()
        {
            // Smooth Door Animation
            Quaternion targetDoorL = Quaternion.Euler(0f, IsDoorOpen ? -58f : 0f, 0f);
            Quaternion targetDoorR = Quaternion.Euler(0f, IsDoorOpen ? 58f : 0f, 0f);
            if (_doorL != null) _doorL.localRotation = Quaternion.Slerp(_doorL.localRotation, targetDoorL, Time.deltaTime * 8f);
            if (_doorR != null) _doorR.localRotation = Quaternion.Slerp(_doorR.localRotation, targetDoorR, Time.deltaTime * 8f);

            // Siren Lightbar Flash
            if (IsSirenActive)
            {
                _sirenTimer += Time.deltaTime * 8f;
                bool phase = Mathf.Sin(_sirenTimer) > 0f;
                if (_redBar != null && _redBar.material != null) _redBar.material.SetColor("_EmissionColor", phase ? Color.red * 4f : Color.black);
                if (_blueBar != null && _blueBar.material != null) _blueBar.material.SetColor("_EmissionColor", !phase ? Color.cyan * 4f : Color.black);
            }

            if (GameInputManager.WasVehicleInteractTriggered)
            {
                if (IsDriven) ExitVehicle();
                else TryEnterNearestPlayer();
            }

            if (!IsDriven) return;

            if (GameInputManager.WasHoverOrSirenTriggered)
            {
                IsSirenActive = !IsSirenActive;
                KevinAISystem.Instance?.Notify(
                    IsSirenActive ? "VMM-112 police siren engaged." : "VMM-112 siren disengaged.",
                    IsSirenActive ? "VMM-112 காவல் சைரன் இயக்கப்பட்டது." : "VMM-112 சைரன் நிறுத்தப்பட்டது.");
            }

            // Contextual T -> Transform VMM-112 into Mehazode PZ-01
            if (GameInputManager.WasTransformTriggered && _driver != null)
            {
                var mechCtrl = _driver.GetComponent<OfficerMehazodeController>();
                if (mechCtrl != null)
                    mechCtrl.TryTransformVehicleToMehazode(this);
            }

            // Wheel & Steering Visuals
            Vector2 move = GameInputManager.MoveInput;
            _steerAngle = Mathf.Lerp(_steerAngle, move.x * 26f, Time.deltaTime * 10f);
            foreach (var fw in _frontWheels)
            {
                if (fw != null) fw.localRotation = Quaternion.Euler(0f, _steerAngle, 0f);
            }
            foreach (var w in _wheels)
            {
                if (w != null) w.Rotate(Vector3.right, CurrentSpeed * 160f * Time.deltaTime, Space.Self);
            }
        }

        private void FixedUpdate()
        {
            if (!IsDriven) return;

            Vector2 move = GameInputManager.MoveInput;
            bool handbrake = Input.GetKey(KeyCode.Space) || GameInputManager.WasJumpTriggered();
            IsBraking = handbrake || (move.y < -0.1f && CurrentSpeed > 0.5f);
            IsReversing = !handbrake && move.y < -0.1f && CurrentSpeed <= 0.5f;

            float targetSpeed = handbrake ? 0f : (move.y >= 0f ? move.y * maxForwardSpeed : move.y * maxReverseSpeed);
            float rate = (IsBraking || Mathf.Abs(targetSpeed) < Mathf.Abs(CurrentSpeed)) ? brakingDecel : acceleration;
            CurrentSpeed = Mathf.MoveTowards(CurrentSpeed, targetSpeed, rate * Time.fixedDeltaTime);

            Vector3 planarVel = transform.forward * CurrentSpeed;
            _rb.linearVelocity = new Vector3(planarVel.x, _rb.linearVelocity.y, planarVel.z);

            if (Mathf.Abs(CurrentSpeed) > 0.25f)
            {
                float steerSign = CurrentSpeed >= 0f ? 1f : -1f;
                Quaternion deltaRot = Quaternion.Euler(0f, move.x * steerSpeedDeg * steerSign * Time.fixedDeltaTime, 0f);
                _rb.MoveRotation(_rb.rotation * deltaRot);
            }

            if (_driver != null)
            {
                _driver.transform.position = transform.position + Vector3.up * 0.5f;
                _driver.transform.rotation = transform.rotation;
            }
        }

        public bool TryEnterNearestPlayer()
        {
            if (IsDriven || CharacterSwitchManager.Instance == null) return false;
            var activeId = CharacterSwitchManager.Instance.ActiveCharacterID;
            if (activeId != PlayableCharacterID.OfficerLourduraj) return false;

            foreach (var pc in FindObjectsByType<CentralizedPlayerController>(FindObjectsSortMode.None))
            {
                if (pc.CharacterID != activeId) continue;
                if (Vector3.Distance(pc.transform.position, transform.position) <= enterRadius)
                    return EnterVehicle(pc);
            }
            return false;
        }

        public bool EnterVehicle(CentralizedPlayerController player)
        {
            if (player == null || IsDriven) return false;
            _driver = player;
            IsDriven = true;
            StartCoroutine(DoorOpenClosePulse());

            var cc = _driver.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;
            _driver.enabled = false;
            foreach (var r in _driver.GetComponentsInChildren<Renderer>(true)) r.enabled = false;

            var mechCtrl = _driver.GetComponent<OfficerMehazodeController>();
            if (mechCtrl != null) mechCtrl.SwitchMode(OfficerGameplayMode.PoliceVehicle);

            GameInputManager.CurrentContext = InputContext.Vehicle;
            KevinAISystem.Instance?.Notify(
                "VMM-112 Cruiser engaged. WASD Drive, Space Brake, T Transform to Mehazode.",
                "VMM-112 வாகனம் இயக்கப்பட்டது. Mehazode ஆக மாற T அழுத்தவும்.");
            return true;
        }

        public void ExitVehicle()
        {
            if (!IsDriven || _driver == null) return;
            StartCoroutine(DoorOpenClosePulse());

            _driver.transform.position = transform.position - transform.right * 2.1f;
            foreach (var r in _driver.GetComponentsInChildren<Renderer>(true)) r.enabled = true;
            var cc = _driver.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = true;
            _driver.enabled = true;
            _driver.ResetMotion();

            var mechCtrl = _driver.GetComponent<OfficerMehazodeController>();
            if (mechCtrl != null) mechCtrl.SwitchMode(OfficerGameplayMode.NormalOfficer);

            _driver = null;
            IsDriven = false;
            CurrentSpeed = 0f;
            _rb.linearVelocity = Vector3.zero;
            GameInputManager.CurrentContext = InputContext.Gameplay;
        }

        public void ApplyTestDriveStep(float throttle, float steer, float duration)
        {
            CurrentSpeed = Mathf.Clamp(throttle * maxForwardSpeed, -maxReverseSpeed, maxForwardSpeed);
            _rb.linearVelocity = transform.forward * CurrentSpeed;
            transform.Rotate(Vector3.up, steer * steerSpeedDeg * duration);
        }

        private IEnumerator DoorOpenClosePulse()
        {
            IsDoorOpen = true;
            yield return new WaitForSeconds(0.45f);
            IsDoorOpen = false;
        }
    }
}
