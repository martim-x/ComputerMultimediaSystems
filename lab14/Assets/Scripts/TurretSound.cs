using UnityEngine;

public class TurretSound : MonoBehaviour
{
    public AudioSource servo;
    Quaternion previous;
    float stopAfter = -1;
    void OnEnable() => previous = transform.localRotation;
    void LateUpdate()
    {
        // Между шагами физики может пройти несколько кадров отрисовки.
        if (Quaternion.Angle(previous, transform.localRotation) > .05f)
        {
            previous = transform.localRotation;
            stopAfter = Time.time + .1f;
        }
        bool moving = Time.time < stopAfter;
        if (moving && !servo.isPlaying) servo.Play();
        servo.volume = Mathf.MoveTowards(servo.volume, moving ? .085f : 0, Time.deltaTime*.65f);
        if (servo.volume == 0 && servo.isPlaying) servo.Stop();
    }
}
