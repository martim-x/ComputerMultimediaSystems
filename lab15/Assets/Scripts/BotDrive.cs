using UnityEngine;

// Движение корпуса не зависит от того, пришёл ли OnTriggerStay в этот кадр.
public sealed class BotDrive
{
    readonly Rigidbody body;
    readonly Transform player;
    readonly AudioSource motor;
    readonly float flank;
    bool attacking, backing = true;
    float avoidUntil;
    Vector3 bypass;
    public string State { get; private set; } = "";

    public BotDrive(Rigidbody tank, AudioSource engine)
    {
        body = tank;
        motor = engine;
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
        flank = body.position.x < 0 ? -1 : 1;
    }

    public void Step(bool battle, bool damaged, float speed, float turnSpeed)
    {
        if (!player) return;
        Vector3 delta = player.position - body.position;
        delta.y = 0;
        float range = delta.magnitude;
        Vector3 toward = delta.normalized;
        Vector3 side = Vector3.Cross(Vector3.up, toward) * flank;
        Vector3 course;
        float pace;
        if (damaged)
        {
            // Отход задним ходом, сохраняя пушку направленной на игрока.
            if (range < 23) backing = true;
            if (range > 28) backing = false;
            course = backing ? -toward : (side + toward * Mathf.Clamp((range-26f)*.4f, -.8f, .8f)).normalized;
            pace = backing ? 5.2f : 3.2f;
            State = backing ? Caption("Отход", "Retreat") : Caption("Манёвр", "Flank");
        }
        else
        {
            if (range < 10) attacking = true;
            if (range > 16) attacking = false;
            if (attacking && battle)
            {
                course = (side + toward * Mathf.Clamp((range-13)*.32f,-1,1)).normalized;
                pace = 3.7f;
                State = Caption("Обход", "Flank");
            }
            else if (attacking)
            {
                course = range < 8 ? -toward : Vector3.zero;
                pace = 3;
                State = Caption("Держит дистанцию", "Hold");
            }
            else
            {
                course = toward;
                pace = range > 30 ? 4.5f : range > 20 ? 3f : 6f;
                State = range > 30 ? Caption("Сближение", "Approach") : Caption("Погоня", "Chase");
            }
        }

        // Фиксируем край стены на время объезда, чтобы не метаться между сторонами.
        if (Time.time < avoidUntil && (bypass-body.position).sqrMagnitude > 2f)
        {
            course = (bypass-body.position).normalized;
            State = Caption("Объезд", "Detour");
        }
        else if (course.sqrMagnitude > .1f && Physics.SphereCast(body.position + Vector3.up*1.6f,
            1.25f, course, out var hit, 5f, ~(1<<8), QueryTriggerInteraction.Ignore)
            && hit.collider.name == "Cover")
        {
            var wall = hit.collider.bounds;
            float sign = body.position.x < wall.center.x ? -1 : 1;
            bypass = new Vector3(wall.center.x + sign*(wall.extents.x+4), body.position.y, body.position.z);
            course = (bypass-body.position).normalized;
            avoidUntil = Time.time + 3f;
        }
        course.y = 0;
        course.Normalize();
        float yaw = body.rotation.eulerAngles.y;
        bool reverse = Vector3.Dot(body.rotation * Vector3.forward, course) < -.45f;
        Vector3 facing = reverse ? -course : course;
        if (facing.sqrMagnitude > .1f)
            yaw = Mathf.MoveTowardsAngle(yaw, Mathf.Atan2(facing.x,facing.z)*Mathf.Rad2Deg,
                turnSpeed*33f*Time.fixedDeltaTime);
        var pose = TrackGround.Attitude(body,yaw);
        body.MoveRotation(pose);
        var forward = pose * Vector3.forward;
        float drive = Mathf.Clamp01(Vector3.Dot(forward,facing)) * pace * (speed/.28f);
        var up = pose * Vector3.up;
        body.linearVelocity = forward * (reverse ? -drive : drive) + up * Mathf.Min(0,Vector3.Dot(body.linearVelocity,up));
        if (!motor) return;
        if (drive > .1f && !motor.isPlaying) motor.Play();
        if (drive <= .1f && motor.isPlaying) motor.Stop();
    }

    static string Caption(string ru, string en)
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        return en;
#else
        return ru;
#endif
    }
}
