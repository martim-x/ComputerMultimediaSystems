using UnityEngine;

namespace Lab10
{
    [RequireComponent(typeof(BoxCollider))]
    public sealed class PointZone : MonoBehaviour
    {
        public Light Point;

        private void OnTriggerEnter(Collider col)
        {
            if (col.name == "player") Point.enabled = true;
        }

        private void OnTriggerExit(Collider col)
        {
            if (col.name == "player") Point.enabled = false;
        }
    }
}
