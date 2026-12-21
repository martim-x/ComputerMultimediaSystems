using UnityEngine;

namespace Lab12
{
    public sealed class TankFireController : MonoBehaviour
    {
        public Transform muzzle;
        public GameObject shellPrefab;
        public KeyCode fireKey = KeyCode.Space;
        public float muzzleOffset;
        public const float ReloadSeconds = 4f;
        double readyAt;
        public float Remaining => Mathf.Max(0f, (float)(readyAt - Time.timeAsDouble));
        private void Update()
        {
            if (Input.GetKeyDown(fireKey) || (Input.GetMouseButtonDown(0) && AimCursor.CanFire)) Fire();
        }
        public GameObject Fire()
        {
            if (!muzzle || !shellPrefab || Time.timeAsDouble < readyAt) return null;
            Vector3 position = muzzle.position + muzzle.forward * muzzleOffset;
            var round = Instantiate(shellPrefab, position, muzzle.rotation);
            readyAt = Time.timeAsDouble + ReloadSeconds;
            var gun = GetComponent<AudioSource>();
            if (gun) gun.PlayOneShot(gun.clip);
            return round;
        }
    }
}
