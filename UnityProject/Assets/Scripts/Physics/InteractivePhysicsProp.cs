// InteractivePhysicsProp.cs — POWER UNKNOWN V0.6.0 (Phase 06F)
// CSVS IT Tech — Pushable, Liftable, Throwable & Resettable Environmental Props

using UnityEngine;

namespace CSVS.GodMode.Physics3D
{
    [RequireComponent(typeof(Rigidbody))]
    public class InteractivePhysicsProp : MonoBehaviour
    {
        [SerializeField] private float propMass = 35f;
        [SerializeField] private bool isHeavy = false;

        public bool IsHeavy => isHeavy;
        public bool IsCarried { get; private set; } = false;

        private Rigidbody _rb;
        private Vector3 _initialPos;
        private Quaternion _initialRot;
        private Transform _carryAnchor;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            _rb.mass = propMass;
            _initialPos = transform.position;
            _initialRot = transform.rotation;
        }

        public void PickUp(Transform anchor)
        {
            if (anchor == null) return;
            _carryAnchor = anchor;
            IsCarried = true;
            _rb.isKinematic = true;
            transform.SetParent(anchor);
            transform.localPosition = new Vector3(0f, 0.2f, 0.85f);
        }

        public void Throw(Vector3 velocity)
        {
            IsCarried = false;
            transform.SetParent(null);
            _rb.isKinematic = false;
            _rb.linearVelocity = velocity;
        }

        public void ApplyImpulse(Vector3 impulse)
        {
            if (_rb != null && !_rb.isKinematic)
                _rb.AddForce(impulse, ForceMode.Impulse);
        }

        public void ResetProp()
        {
            IsCarried = false;
            transform.SetParent(null);
            _rb.isKinematic = false;
            _rb.linearVelocity = Vector3.zero;
            _rb.angularVelocity = Vector3.zero;
            transform.position = _initialPos;
            transform.rotation = _initialRot;
        }
    }
}
