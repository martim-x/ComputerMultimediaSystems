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


    void Awake() => body = GetComponent<Rigidbody>();

    void FixedUpdate() => body.MoveRotation(TrackGround.Attitude(body, body.rotation.eulerAngles.y));

    void OnTriggerStay(Collider other)
    {
        if (!other.isTrigger || !other.CompareTag("Player")) return;
        float distance = Vector3.Distance(other.transform.position, transform.position);
        if (distance > 30 || distance < .1f) return;
        Vector3 delta = other.transform.position + Vector3.up * 1.88f - turret.position;
        // В модели ЛР12 дуло уже направлено по локальной оси +Z.
        Quaternion aim = Quaternion.LookRotation(delta);
        turret.rotation = Quaternion.Slerp(turret.rotation, aim, Time.fixedDeltaTime * turretSpeed);
    }
}
