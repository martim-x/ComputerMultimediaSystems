using UnityEngine;

namespace Lab10
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class RobotDriver : MonoBehaviour
    {
        [SerializeField] private float speed = 4f;
        private Rigidbody body;
        private Vector3 direction;

        private void Awake() => body = GetComponent<Rigidbody>();

        private void Update()
        {
            float x = Axis(KeyCode.E, KeyCode.T);
            float z = Axis(KeyCode.Y, KeyCode.R);
            direction = Vector3.ClampMagnitude(new Vector3(x, 0f, z), 1f);
        }

        private void FixedUpdate() => ArenaMovement.Move(body, direction, speed);

        private static int Axis(KeyCode negative, KeyCode positive) =>
            (Input.GetKey(positive) ? 1 : 0) - (Input.GetKey(negative) ? 1 : 0);
    }
}
