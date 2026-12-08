using UnityEngine;

namespace Lab12
{
    public sealed class TankFireController : MonoBehaviour
    {
        public Transform muzzle;
        public GameObject shellPrefab;
        public KeyCode fireKey = KeyCode.Space;
        public float muzzleOffset;
        private void Update()
        {
            if (Input.GetKeyDown(fireKey)) Fire();
        }
        public GameObject Fire()
        {
            if (muzzle == null || shellPrefab == null) return null;
            Vector3 position = muzzle.position + muzzle.forward * muzzleOffset;
            return Instantiate(shellPrefab, position, muzzle.rotation);
        }
    }
}
