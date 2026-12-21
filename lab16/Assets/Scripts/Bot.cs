using UnityEngine;
using System.Collections;
using Lab12;

public class Bot : MonoBehaviour
{
    public Transform turret, barrel;
    public GameObject core;
    public float moveSpeed = .28f, turnSpeed = 3, turretSpeed = 4;
    public bool canShoot = true;
    public bool Engage { get; set; } = true;
    public bool Damageable { get; set; } = true;
    public AudioSource motor, gun;
    Rigidbody body;
    BotDrive drive;
    public string State => !Engage ? "" : drive?.State ?? "";

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        drive = new BotDrive(body, motor);
    }

    void FixedUpdate()
    {
        if (!Engage)
        {
            body.MoveRotation(TrackGround.Attitude(body, body.rotation.eulerAngles.y));
            return;
        }
        drive.Step(Damageable, Damageable && life <= 1, moveSpeed, turnSpeed);
    }

    void OnTriggerStay(Collider other)
    {
        if (!other.isTrigger || !other.CompareTag("Player")) return;
        float distance = Vector3.Distance(other.transform.position, transform.position);
        if (distance > 30 || distance < .1f) return;
        Vector3 toHull = other.transform.position + Vector3.up * 1.88f - turret.position;
        // В модели ЛР12 дуло уже направлено по локальной оси +Z.
        Quaternion aim = Quaternion.LookRotation(toHull);
        turret.rotation = Quaternion.Slerp(turret.rotation, aim, Time.fixedDeltaTime * turretSpeed);
        if (!Engage) return;
        if (canShoot && Physics.Raycast(turret.position, barrel.forward, out var hit, 35,
            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) && hit.collider.CompareTag("Player"))
            StartCoroutine(BotShoot());
    }

    IEnumerator BotShoot()
    {
        canShoot = false;
        var muzzle = barrel.Find("Muzzle");
        var shell = Instantiate(core, muzzle.position, muzzle.rotation);
        shell.GetComponent<ShellProjectile>().enemy = true;
        gun.PlayOneShot(gun.clip);
        yield return new WaitForSeconds(3);
        canShoot = true;
    }

    public float life = 3;
    public AudioClip wreck;
    public GameObject explosion;

    void OnCollisionEnter(Collision collision)
    {
        if (!Damageable || !collision.gameObject.CompareTag("core") || life <= 0) return;
        var shell = collision.gameObject.GetComponent<ShellProjectile>();
        if (!shell || shell.enemy || --life > 0) return;
        var burst = Instantiate(explosion, turret.position, Quaternion.identity);
        burst.transform.localScale = Vector3.one * 3;
        var source = burst.GetComponent<AudioSource>();
        source.clip = wreck;
        source.Play();
        Destroy(burst, 5);
        Destroy(gameObject);
    }
}
