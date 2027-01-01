using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace Solaria.CameraSystem
{
    public sealed class ThirdPersonCameraFollow : MonoBehaviour
    {
        [SerializeField] private Vector3 offset = new Vector3(0f, 3.2f, -5.5f);
        [SerializeField] private float followSharpness = 9f;
        [SerializeField] private float lookSensitivity = 0.12f;
        [SerializeField] private float minPitch = -12f;
        [SerializeField] private float maxPitch = 55f;
        [SerializeField] private float collisionRadius = .22f;
        [SerializeField] private float collisionPadding = .12f;
        private Transform target;
        private float yaw;
        private float pitch = 18f;
        private Vector2 lookInput;

        public void SetTarget(Transform value)
        {
            target = value;
            yaw = value != null ? value.eulerAngles.y : 0f;
        }

        public void AddLookInput(Vector2 delta)
        {
            lookInput += delta;
        }

        private void LateUpdate()
        {
            if (target == null) return;
            yaw += lookInput.x * lookSensitivity;
            pitch = Mathf.Clamp(pitch - lookInput.y * lookSensitivity, minPitch, maxPitch);
            lookInput = Vector2.zero;

#if ENABLE_INPUT_SYSTEM
            if (!Application.isMobilePlatform && Mouse.current != null && Mouse.current.rightButton.isPressed)
            {
                Vector2 delta = Mouse.current.delta.ReadValue();
                yaw += delta.x * 0.12f;
                pitch = Mathf.Clamp(pitch - delta.y * 0.12f, minPitch, maxPitch);
            }
#else
            if (!Application.isMobilePlatform && Input.GetMouseButton(1))
            {
                yaw += Input.GetAxis("Mouse X") * 3f;
                pitch = Mathf.Clamp(pitch - Input.GetAxis("Mouse Y") * 3f, minPitch, maxPitch);
            }
#endif

            Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
            Vector3 focus = target.position + Vector3.up * 1.35f;
            Vector3 desired = focus + rotation * offset;
            Vector3 ray = desired - focus;
            float distance = ray.magnitude;
            if (distance > .01f && Physics.SphereCast(focus, collisionRadius, ray.normalized, out RaycastHit hit, distance, ~0, QueryTriggerInteraction.Ignore))
                desired = focus + ray.normalized * Mathf.Max(.35f, hit.distance - collisionPadding);
            transform.position = Vector3.Lerp(transform.position, desired, followSharpness * Time.deltaTime);
            transform.rotation = Quaternion.LookRotation(target.position + Vector3.up * 1.35f - transform.position, Vector3.up);
        }
    }
}
