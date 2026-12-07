// SecondarySpringBone.cs — POWER UNKNOWN V0.6.0 (Phase 06E)
// CSVS IT Tech — Clamped, Distance-Culled Secondary Hair & Accessory Motion

using UnityEngine;

namespace CSVS.GodMode.Physics3D
{
    public class SecondarySpringBone : MonoBehaviour
    {
        [SerializeField] private Transform targetBone;
        [SerializeField] private float stiffness = 18f;
        [SerializeField] private float damping = 6f;
        [SerializeField] private float maxAngleDeg = 14f;
        [SerializeField] private float maxCullDistance = 28f;

        private Quaternion _restLocalRot;
        private Vector3 _lastWorldPos;
        private Vector3 _springVel;
        private Camera _mainCam;

        private void Start()
        {
            if (targetBone == null)
            {
                var anim = GetComponent<Animator>();
                if (anim != null && anim.isHuman)
                    targetBone = anim.GetBoneTransform(HumanBodyBones.Head);
            }
            if (targetBone != null)
            {
                _restLocalRot = targetBone.localRotation;
                _lastWorldPos = transform.position;
            }
            _mainCam = Camera.main;
        }

        private void LateUpdate()
        {
            if (targetBone == null) return;
            if (_mainCam != null && Vector3.SqrMagnitude(_mainCam.transform.position - transform.position) > maxCullDistance * maxCullDistance)
                return;

            float dt = Mathf.Min(Time.deltaTime, 0.033f);
            Vector3 moveDelta = (transform.position - _lastWorldPos) / Mathf.Max(0.001f, dt);
            _lastWorldPos = transform.position;

            Vector3 localForce = transform.InverseTransformDirection(-Vector3.ClampMagnitude(moveDelta, 8f));
            _springVel = Vector3.Lerp(_springVel, localForce * 0.5f, stiffness * dt);
            _springVel *= Mathf.Exp(-damping * dt);

            float pitchOffset = Mathf.Clamp(_springVel.z * 3.5f, -maxAngleDeg, maxAngleDeg);
            float rollOffset  = Mathf.Clamp(-_springVel.x * 3.0f, -maxAngleDeg, maxAngleDeg);
            targetBone.localRotation = _restLocalRot * Quaternion.Euler(pitchOffset, 0f, rollOffset);
        }
    }
}
