using UnityEngine;
namespace Lab11
{
    public class TankController : MonoBehaviour
    {
        public Transform turret, barrel;
        public float moveSpeed=10.5f, turnSpeed=55, turretSpeed=2, barrelSpeed=1.5f;
        float trackSpeed;
        const float Acceleration = 9f, Braking = 12f, ReverseBraking = 44f;
        Rigidbody body;
        AudioSource engine;
        float throttle, steering;
        public float traverseDegrees = 65f, elevationDegrees = 32f;
        float engineVolume;
        const float EngineFadeSeconds=.18f;

        void Awake()
        {
            body=GetComponent<Rigidbody>(); engine=GetComponent<AudioSource>();
            if(engine) { engineVolume=engine.volume; engine.volume=0; }
        }
        void Update()
        {
            ApplyControls(Input.GetAxisRaw("Vertical"), Input.GetAxisRaw("Horizontal"), Time.deltaTime);
            if(Input.GetKeyDown(KeyCode.B)) GetComponent<BombSpawner>()?.Drop();
        }
        public void TrackSight(Vector3 point, float speed)
        {
            Vector3 local = transform.InverseTransformDirection(point - turret.position);
            float yaw = Mathf.Atan2(local.x, local.z) * Mathf.Rad2Deg;
            turret.localRotation = Quaternion.RotateTowards(turret.localRotation,
                Quaternion.Euler(0, yaw, 0), traverseDegrees * Time.deltaTime);

            // Угол отсчитывается от оси цапф, а время полёта — от дульного среза.
            Vector3 toPoint = point - barrel.position;
            float time = Mathf.Max(0, toPoint.magnitude - 3.04f) / speed;
            Vector3 lead = toPoint - .5f * Physics.gravity * time * (time + Time.fixedDeltaTime);
            Vector3 direction = transform.InverseTransformDirection(lead.normalized);
            float pitch = -Mathf.Asin(Mathf.Clamp(direction.y,-1,1)) * Mathf.Rad2Deg;
            barrel.localRotation = Quaternion.RotateTowards(barrel.localRotation,
                Quaternion.Euler(Mathf.Clamp(pitch,-24,10),0,0), elevationDegrees * Time.deltaTime);
        }

        void ApplyControls(float drive,float turn,float deltaTime)
        {
            throttle=drive; steering=turn;

            if(!engine || !engine.clip) return;
            bool moving=Mathf.Abs(throttle)+Mathf.Abs(steering)>.03f;
            if(moving && !engine.isPlaying) engine.Play();
            engine.volume=Mathf.MoveTowards(engine.volume,moving?engineVolume:0,engineVolume*deltaTime/EngineFadeSeconds);
            if(!moving && engine.isPlaying && engine.volume==0) engine.Stop();
        }
        void FixedUpdate()
        {
            // При торможении сохраняем направление поворота до смены хода.
            bool reversing = Mathf.Abs(trackSpeed) > .01f ? trackSpeed < 0 : throttle < -.01f;
            float turn = reversing ? -steering : steering;
            float yaw = body.rotation.eulerAngles.y + turn * turnSpeed * Time.fixedDeltaTime;
            var pose = TrackGround.Attitude(body, yaw);
            body.MoveRotation(pose);
            var normal = pose * Vector3.up;
            var forward = pose * Vector3.forward;
            float dt = Time.fixedDeltaTime;
            float requested = throttle * moveSpeed;
            if (Mathf.Abs(throttle) < .01f)
            {
                trackSpeed = Mathf.MoveTowards(trackSpeed, 0, Braking * dt);
            }
            else if (trackSpeed * requested < 0)
            {
                // При смене направления переходим через ноль без паузы на нейтрали.
                trackSpeed = Mathf.MoveTowards(trackSpeed, requested, ReverseBraking * dt);
            }
            else
            {
                // Проекция силы тяжести на направление гусениц меняет скорость
                // и при движении задним ходом. Поперечный уклон тягу не меняет.
                float slope = Vector3.Dot(Physics.gravity, forward);
                float traction = Mathf.Clamp((requested - trackSpeed) * .9f, -Acceleration, Acceleration);
                float limit = moveSpeed * 1.55f;
                trackSpeed = Mathf.Clamp(trackSpeed + (traction + slope) * dt, -limit, limit);
            }
            float fall = Mathf.Min(0, Vector3.Dot(body.linearVelocity, normal));
            body.linearVelocity = forward * trackSpeed + normal * fall;
        }

        void OnCollisionStay(Collision collision)
        {
            // Не накапливать скорость, когда танк упёрся в стену или другой танк.
            for (int i=0; i<collision.contactCount; i++)
            {
                var normal = collision.GetContact(i).normal;
                if (Vector3.Dot(normal, transform.forward) * Mathf.Sign(trackSpeed) < -.7f)
                {
                    trackSpeed = 0;
                    break;
                }
            }
        }
    }
}