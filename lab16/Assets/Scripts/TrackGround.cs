using UnityEngine;

// Четыре опорные точки, по две на гусеницу. Стены и другие танки не считаются грунтом.
public static class TrackGround
{
    public static Quaternion Attitude(Rigidbody body, float yaw)
    {
        var terrain = Terrain.activeTerrain;
        var heading = Quaternion.Euler(0, yaw, 0);
        if (!terrain) return heading;
        var f = heading * Vector3.forward;
        var r = heading * Vector3.right;
        var p = body.position;
        const float span = 1.4f, length = 2.45f;
        float Height(float x, float z) => terrain.SampleHeight(p + r*x + f*z);
        float fl = Height(-span,length), fr = Height(span,length);
        float bl = Height(-span,-length), br = Height(span,-length);
        f.y = (fl+fr-bl-br)/(4*length);
        r.y = (fr+br-fl-bl)/(4*span);
        var up = Vector3.Cross(f,r).normalized;
        body.angularVelocity = Vector3.zero;
        return Quaternion.RotateTowards(body.rotation, Quaternion.LookRotation(f, up), 130*Time.fixedDeltaTime);
    }
}
