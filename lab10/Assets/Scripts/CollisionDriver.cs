using UnityEngine;

namespace Lab10
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class CollisionDriver : MonoBehaviour
    {
        public GameObject Cube1;
        public GameObject Cube2;
        public Texture2D Texture1;
        public Texture2D Texture2;
        public bool useTextures = true;
        [SerializeField] private float speed = 4.5f;

        private Rigidbody body;
        private Vector3 direction;

        private void Awake() => body = GetComponent<Rigidbody>();

        private void Update()
        {
            direction = Vector3.ClampMagnitude(new Vector3(Input.GetAxis("Horizontal"), 0f, Input.GetAxis("Vertical")), 1f);
            if (Input.GetKeyDown(KeyCode.C)) useTextures = !useTextures;
            if (Input.GetKeyDown(KeyCode.Alpha1)) ApplyDirectTexture(1);
            if (Input.GetKeyDown(KeyCode.Alpha2)) ApplyDirectTexture(2);
        }

        private void FixedUpdate()
        {
            if (direction.sqrMagnitude == 0f) return;
            Vector3 next = body.position + direction * (speed * Time.fixedDeltaTime);
            next.x = Mathf.Clamp(next.x, -6.5f, 6.5f);
            next.z = Mathf.Clamp(next.z, -5.5f, 5.5f);
            body.MovePosition(next);
        }

        private void OnCollisionEnter(Collision col)
        {
            if (col.gameObject != Cube1 && col.gameObject != Cube2) return;
            bool first = col.gameObject == Cube1;
            Material material = col.gameObject.GetComponent<Renderer>().material;
            if (useTextures)
            {
                material.color = Color.white;
                material.mainTexture = first ? Texture1 : Texture2;
            }
            else
            {
                material.mainTexture = null;
                material.color = first ? new Color(0.93f, 0.26f, 0.10f) : new Color(0.10f, 0.66f, 0.26f);
            }
        }

        public void ApplyDirectTexture(int cubeNumber)
        {
            switch (cubeNumber)
            {
                case 1: SetTexture(Cube1.GetComponent<Renderer>().material, Texture1); break;
                case 2: SetTexture(Cube2.GetComponent<Renderer>().material, Texture2); break;
            }
        }

        private static void SetTexture(Material material, Texture2D texture)
        {
            material.color = Color.white;
            material.mainTexture = texture;
        }
    }
}
