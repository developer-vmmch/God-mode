// InteractiveDoor.cs — POWER UNKNOWN V0.6.1 (Phase 06.1G G3)
// CSVS IT Tech — Hinged Open/Close Interactive Door on [E].

using UnityEngine;

namespace CSVS.GodMode.Physics3D
{
    public class InteractiveDoor : MonoBehaviour
    {
        [SerializeField] private float openAngle = 90f;
        [SerializeField] private float speed = 180f;

        public bool IsOpen { get; private set; }
        private Quaternion _closedRot;
        private Quaternion _openRot;

        private void Awake()
        {
            _closedRot = transform.localRotation;
            _openRot = _closedRot * Quaternion.Euler(0f, openAngle, 0f);
        }

        private void Update()
        {
            Quaternion target = IsOpen ? _openRot : _closedRot;
            transform.localRotation = Quaternion.RotateTowards(transform.localRotation, target, speed * Time.deltaTime);
        }

        public void ToggleDoor() => IsOpen = !IsOpen;
    }
}
