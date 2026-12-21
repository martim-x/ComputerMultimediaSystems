using UnityEngine;
namespace Lab11
{
    public sealed class TankCamera : MonoBehaviour
    {
        public Transform target;
        TankController driver;
        Lab12.TankFireController gun;
        Lab12.ShellProjectile round;
        float yaw, pitch = 7.8f;
        float distance = 10f, normalFov;
        bool sight;
        Camera view;
        float sightFov = 30f;
        Vector3 aimPoint;
        public Vector3 Impact { get; private set; }

        void Start()
        {
            if (!target) return;
            yaw = target.eulerAngles.y;
            view = GetComponent<Camera>();
            normalFov = view.fieldOfView;

            driver = target.GetComponentInParent<TankController>();
            gun = target.GetComponentInChildren<Lab12.TankFireController>();
            if (gun && gun.shellPrefab) round = gun.shellPrefab.GetComponent<Lab12.ShellProjectile>();
        }

        void LateUpdate()
        {
            if (!target || !driver) return;
            bool captured = Cursor.lockState == CursorLockMode.Locked;
            bool toggle = captured && (Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift));
            if (toggle) sight = !sight;
            if (captured)
            {
                float wheel = Input.mouseScrollDelta.y;
                if (sight) sightFov = Mathf.Clamp(sightFov - wheel * 3f, 10f, 45f);
                else distance = Mathf.Clamp(distance - wheel, 4f, 24f);
                view.fieldOfView = sight ? sightFov : normalFov;
                float sensitivity = sight ? .9f * sightFov / normalFov : 1f;
                yaw += Input.GetAxisRaw("Mouse X") * driver.turretSpeed * sensitivity;
                pitch = Mathf.Clamp(pitch - Input.GetAxisRaw("Mouse Y") * driver.barrelSpeed * sensitivity, -18, 38);

            }
            // Сохраняем цель при смене точки наблюдения, а не угол старой камеры.
            if (toggle && (aimPoint-target.position).sqrMagnitude > 1f)
            {
                for (int i=0; i<3; i++)
                {
                    Vector3 delta = aimPoint - Eye();
                    yaw = Mathf.Atan2(delta.x,delta.z)*Mathf.Rad2Deg;
                    pitch = Mathf.Clamp(-Mathf.Asin(delta.normalized.y)*Mathf.Rad2Deg,-18,38);
                }
            }
            Vector3 eye = Eye();
            transform.SetPositionAndRotation(eye, Quaternion.Euler(pitch, yaw, 0));
            aimPoint = eye + transform.forward * 200;
            if (Physics.Raycast(eye, transform.forward, out var hit, 200, ~(1 << 8), QueryTriggerInteraction.Ignore)
                && hit.transform.root != driver.transform) aimPoint = hit.point;
            if (captured && !Input.GetMouseButton(1))
                driver.TrackSight(aimPoint, round ? round.speed : 80f);
            // После поворота башни дульный срез уже сменил положение.
            if (sight) transform.position = Eye();
            if (round) Impact = round.PredictImpact(gun.muzzle);
        }

        Vector3 Eye()
        {
            if (sight && gun && gun.muzzle)
                return gun.muzzle.position + gun.muzzle.up * .32f;
            var orbit = Quaternion.Euler(pitch - 7.8f, yaw, 0);
            var eye = target.position + orbit * new Vector3(0, 2f + .45f * distance, -distance);
            var ground = Terrain.activeTerrain;
            if (ground) eye.y = Mathf.Max(eye.y, ground.SampleHeight(eye) + ground.transform.position.y + 1.5f);
            return eye;
        }
    }
}
