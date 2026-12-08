using UnityEngine;

namespace Lab10
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class RgbZone : MonoBehaviour
    {
        public Transform Cylinder;
        public Light Point1;
        public Light Point2;
        public Light Point3;
        public float maxIntensity = 10f;
        [SerializeField] private float risePerSecond = 4f;
        [SerializeField] private float degreesPerSecond = 70f;

        private Light[] lights;
        private float[] initial;
        private bool playerInside;

        private void Awake()
        {
            lights = new[] { Point1, Point2, Point3 };
            initial = new[] { Point1.intensity, Point2.intensity, Point3.intensity };
        }

        private void OnTriggerEnter(Collider col)
        {
            if (col.name == "player") playerInside = true;
        }

        private void OnTriggerStay(Collider col)
        {
            if (col.name != "player") return;
            for (int i = 0; i < lights.Length; i++)
                lights[i].intensity = Mathf.MoveTowards(lights[i].intensity, maxIntensity, risePerSecond * Time.fixedDeltaTime);
            Cylinder.Rotate(Vector3.up, degreesPerSecond * Time.fixedDeltaTime, Space.Self);
        }

        private void OnTriggerExit(Collider col)
        {
            if (col.name == "player") playerInside = false;
        }

        private void FixedUpdate()
        {
            if (playerInside) return;
            for (int i = 0; i < lights.Length; i++)
                lights[i].intensity = Mathf.MoveTowards(lights[i].intensity, initial[i], risePerSecond * Time.fixedDeltaTime);
        }
    }
}
