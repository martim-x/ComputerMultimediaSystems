using UnityEngine;

namespace Lab12
{
    [RequireComponent(typeof(Rigidbody), typeof(Collider))]
    public sealed class ShellProjectile : MonoBehaviour
    {
        [Min(0.1f)] public float speed = 24f;
        [Min(0.1f)] public float lifetime = 6f;
        public GameObject explosion1;
        private Rigidbody body;
        private Renderer visual;
        private bool spent;

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            body.isKinematic = true;
            visual = GetComponent<Renderer>();
        }
        private void Start() { Destroy(gameObject, lifetime); }
        private void FixedUpdate()
        {
            if (!spent) body.MovePosition(body.position + transform.forward * speed * Time.fixedDeltaTime);
        }
        private void OnCollisionEnter(Collision collision)
        {
            if (spent || !collision.collider.CompareTag("goal")) return;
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
