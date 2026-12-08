using UnityEngine;

namespace Lab10
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class SpotZone : MonoBehaviour
    {
        public Light Spot;
        [SerializeField] private float degreesPerSecond = 90f;

        private void OnTriggerStay(Collider col)
        {
            if (col.name == "player")
                Spot.transform.Rotate(Vector3.up, degreesPerSecond * Time.fixedDeltaTime, Space.World);
        }
    }
}
