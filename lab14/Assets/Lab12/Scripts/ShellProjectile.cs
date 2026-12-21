using UnityEngine;

namespace Lab12
{
    [RequireComponent(typeof(Rigidbody), typeof(Collider))]
    public sealed class ShellProjectile : MonoBehaviour
    {
        [Min(0.1f)] public float speed = 80f;
        [Min(0.1f)] public float lifetime = 6f;
        public GameObject explosion1;
        public bool enemy;
        private Rigidbody body;
        private Renderer visual;
        private bool spent;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            // Встречные снаряды не должны сбивать друг друга с траектории.
            gameObject.layer = 8;
            Physics.IgnoreLayerCollision(8, 8);
            body.isKinematic = false;
            body.useGravity = true;
            body.linearVelocity = transform.forward * speed;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            visual = GetComponent<Renderer>();
            ShellVisual.Fit(gameObject, visual);
        }
        private void Start() { Destroy(gameObject, lifetime); }
        private void FixedUpdate()
        {
            if (!spent && body.linearVelocity.sqrMagnitude > .01f)
                body.MoveRotation(Quaternion.LookRotation(body.linearVelocity));
        }

        public Vector3 PredictImpact(Transform muzzle)
        {
            Vector3 start = muzzle.position, previous = start;
            Vector3 velocity = muzzle.forward * speed;
            float step = Time.fixedDeltaTime * 3;
            for (float t = step; t <= lifetime + step; t += step)
            {
                float elapsed = Mathf.Min(t, lifetime);
                Vector3 next = start + velocity * elapsed + Physics.gravity * (.5f * elapsed * (elapsed + Time.fixedDeltaTime));
                Vector3 segment = next - previous;
                if (Physics.SphereCast(previous, ShellVisual.Radius, segment.normalized, out var hit,
                    segment.magnitude, ~(1 << 8), QueryTriggerInteraction.Ignore)) return hit.point;
                previous = next;
                if (elapsed >= lifetime) break;
            }
            return previous;
        }
        private void OnCollisionEnter(Collision collision)
        {

            if (spent || collision.collider.CompareTag("core")) return;
            spent = true;
            if (visual != null) visual.enabled = false;
            body.detectCollisions = false;
            ContactPoint contact = collision.contactCount > 0 ? collision.GetContact(0) : default;
            if (explosion1 != null)
            {
                GameObject effect = Instantiate(explosion1, contact.point, Quaternion.identity);
                Destroy(effect, 5f);
            }
            Destroy(gameObject, 0.1f);
        }
    }
}
