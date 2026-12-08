using UnityEngine;

namespace Lab10
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class TriggerPlayer : MonoBehaviour
    {
        [SerializeField] private float speed = 4.5f;
        [SerializeField] private float mouseSensitivity = 3f;

        private Rigidbody body;
        private Vector2 axes;
        private float pendingYaw;

        private void Awake() => body = GetComponent<Rigidbody>();

        private void Update()
        {
            axes = Vector2.ClampMagnitude(new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical")), 1f);
            pendingYaw += Input.GetAxis("Mouse X") * mouseSensitivity;
        }

        private void FixedUpdate()
        {
            Quaternion heading = body.rotation;
            if (pendingYaw != 0f)
            {
                heading = Quaternion.Euler(0f, pendingYaw, 0f) * heading;
                body.MoveRotation(heading);
                pendingYaw = 0f;
            }
            ArenaMovement.Move(body, heading * new Vector3(axes.x, 0f, axes.y), speed);
        }
    }

    internal static class ArenaMovement
    {
        internal static void Move(Rigidbody body, Vector3 direction, float speed)
        {
            if (direction.sqrMagnitude == 0f) return;
            Vector3 start = body.position;
            Vector3 next = start + direction * (speed * Time.fixedDeltaTime);
            next.x = Mathf.Clamp(next.x, -9.5f, 9.5f);
            next.z = Mathf.Clamp(next.z, -7.5f, 7.5f);
            Vector3 delta = next - start;
            if (delta.sqrMagnitude == 0f) return;
            float distance = delta.magnitude;
            direction = delta / distance;
            if (body.SweepTest(direction, out RaycastHit hit, distance, QueryTriggerInteraction.Ignore))
                distance = Mathf.Max(0f, hit.distance - 0.012f);
            if (distance > 0f) body.MovePosition(start + direction * distance);
        }
    }
}
