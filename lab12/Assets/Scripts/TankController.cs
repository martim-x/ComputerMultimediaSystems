using UnityEngine;
namespace Lab11
{
    public class TankController : MonoBehaviour
    {
        public Transform turret, barrel;
        public float moveSpeed=7, turnSpeed=55, turretSpeed=2, barrelSpeed=1.5f;
        Rigidbody body;
        AudioSource engine;
        float throttle, steering, pitch;
        float engineVolume;
        const float EngineFadeSeconds=.18f;

        void Awake()
        {
            body=GetComponent<Rigidbody>(); engine=GetComponent<AudioSource>();
            if(engine) { engineVolume=engine.volume; engine.volume=0; }
        }
        void Update()
        {
            ApplyControls(Input.GetAxis("Vertical"),Input.GetAxis("Horizontal"),
                Input.GetAxis("Mouse X"),Input.GetAxis("Mouse Y"),Time.deltaTime);
            if(Input.GetKeyDown(KeyCode.B)) GetComponent<BombSpawner>()?.Drop();
        }
        void ApplyControls(float drive,float turn,float yaw,float aim,float deltaTime)
        {
            throttle=drive; steering=turn;
            if(turret) turret.Rotate(0,yaw*turretSpeed,0,Space.Self);
            pitch=Mathf.Clamp(pitch-aim*barrelSpeed,-18,8);
            if(barrel) barrel.localRotation=Quaternion.Euler(pitch,0,0);
            if(!engine || !engine.clip) return;
            bool moving=Mathf.Abs(throttle)+Mathf.Abs(steering)>.03f;
            if(moving && !engine.isPlaying) engine.Play();
            engine.volume=Mathf.MoveTowards(engine.volume,moving?engineVolume:0,engineVolume*deltaTime/EngineFadeSeconds);
            if(!moving && engine.isPlaying && engine.volume==0) engine.Stop();
        }
        void FixedUpdate()
        {
            var velocity=body.rotation*Vector3.forward*(throttle*moveSpeed);
            velocity.y=body.linearVelocity.y;
            body.linearVelocity=velocity;
            if(Mathf.Abs(steering)>.001f)
                body.MoveRotation(body.rotation*Quaternion.Euler(0,steering*turnSpeed*Time.fixedDeltaTime,0));
        }
    }
}