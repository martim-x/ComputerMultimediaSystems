using UnityEngine;
using System.Collections;
using Lab12;

public class Bot : MonoBehaviour
{
    public Transform turret, barrel;
    public GameObject core;
    public float moveSpeed = .28f, turnSpeed = 3, turretSpeed = 4;
    public bool canShoot = true;
    public AudioSource motor, gun;
    Rigidbody body;
    BotDrive drive;
    public string State => drive?.State ?? "";

    void Awake()
    {
        body = GetComponent<Rigidbody>();
        drive = new BotDrive(body, motor);
    }

    void FixedUpdate()
    {
        drive.Step(false, false, moveSpeed, turnSpeed);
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
}
