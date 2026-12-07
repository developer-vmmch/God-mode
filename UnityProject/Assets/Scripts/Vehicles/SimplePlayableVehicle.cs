// SimplePlayableVehicle.cs — POWER UNKNOWN V0.6.2 (Phase 06.2D / 06.2C)
// CSVS IT Tech — Playable Police Cruiser with Entry/Exit (G), Acceleration, Steering, Braking & Siren (H).

using UnityEngine;
using CSVS.GodMode.Characters;
using CSVS.GodMode.Core;

namespace CSVS.GodMode.Vehicles
{
    [RequireComponent(typeof(Rigidbody))]
    public class SimplePlayableVehicle : MonoBehaviour
    {
        [Header("Vehicle Handling")]
        [SerializeField] private float maxSpeed = 16f;
        [SerializeField] private float acceleration = 12f;
        [SerializeField] private float turnSpeed = 75f;
        [SerializeField] private float enterRadius = 3.5f;

        public bool IsDriven { get; private set; }
        public bool IsSirenActive { get; private set; }
        public float CurrentSpeed { get; private set; }

        private Rigidbody _rb;
        private CentralizedPlayerController _driver;
        private Transform[] _wheels;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            _rb.mass = 1450f;
            _rb.centerOfMass = new Vector3(0f, -0.35f, 0f);
            _rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;
        }

        private void Update()
        {
            if (GameInputManager.WasVehicleInteractTriggered)
            {
                if (IsDriven) ExitVehicle();
                else TryEnterNearestPlayer();
            }

            if (!IsDriven) return;

            if (GameInputManager.WasHoverOrSirenTriggered)
                IsSirenActive = !IsSirenActive;

            Vector2 move = GameInputManager.MoveInput;
            float targetSpeed = move.y * maxSpeed;
            CurrentSpeed = Mathf.MoveTowards(CurrentSpeed, targetSpeed, acceleration * Time.deltaTime);

            transform.position += transform.forward * (CurrentSpeed * Time.deltaTime);
            if (Mathf.Abs(CurrentSpeed) > 0.2f)
            {
                float steerSign = CurrentSpeed >= 0f ? 1f : -1f;
                transform.Rotate(Vector3.up, move.x * turnSpeed * steerSign * Time.deltaTime);
            }

            if (_driver != null)
            {
                _driver.transform.position = transform.position + Vector3.up * 0.6f;
                _driver.transform.rotation = transform.rotation;
            }
        }

        public bool TryEnterNearestPlayer()
        {
            if (IsDriven || CharacterSwitchManager.Instance == null) return false;
            var activeId = CharacterSwitchManager.Instance.ActiveCharacterID;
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
            var cc = _driver.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;
            _driver.enabled = false;
            GameInputManager.CurrentContext = InputContext.Vehicle;
            return true;
        }

        public void ExitVehicle()
        {
            if (!IsDriven || _driver == null) return;
            _driver.transform.position = transform.position - transform.right * 1.8f;
            var cc = _driver.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = true;
            _driver.enabled = true;
            _driver.ResetMotion();
            _driver = null;
            IsDriven = false;
            CurrentSpeed = 0f;
            GameInputManager.CurrentContext = InputContext.Gameplay;
        }
    }
}
