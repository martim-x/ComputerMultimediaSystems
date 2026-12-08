using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public sealed class Lab12SceneTests
{
    [UnitySetUp]
    public IEnumerator LoadArena()
    {
        yield return SceneManager.LoadSceneAsync("выстрелы", LoadSceneMode.Single);
        yield return new WaitForFixedUpdate();
    }

    static MonoBehaviour Launcher() => GameObject.Find("Hull").transform.Find("Turret/Barrel")
        .GetComponents<MonoBehaviour>().Single(c=>c.GetType().Name=="TankFireController");
    static GameObject Fire(MonoBehaviour launcher) => (GameObject)launcher.GetType().GetMethod("Fire").Invoke(launcher,null);

    [UnityTest]
    public IEnumerator CollisionPushesGoalHidesShellAndProducesEffect()
    {
        var launcher = Launcher();
        var goal = GameObject.Find("Goal 1");
        var startZ = goal.transform.position.z;
        Assert.That(GameObject.FindGameObjectsWithTag("goal").Length, Is.EqualTo(3));
        Assert.That(Object.FindObjectsByType<ParticleSystem>(FindObjectsSortMode.None).Count(p => p.main.loop), Is.EqualTo(3));
        var shell=Fire(launcher);
        Assert.That(shell.GetComponent<Rigidbody>().isKinematic, Is.True);
        Assert.That(shell.GetComponent<Renderer>().enabled, Is.True);
        GameObject effect=null;
        for (int i=0;i<60 && !effect;i++)
        {
            yield return new WaitForFixedUpdate();
            effect=GameObject.Find("explosion1(Clone)");
        }
        Assert.That(effect, Is.Not.Null, "Real collision did not generate the effect");
        Assert.That(shell.GetComponent<Renderer>().enabled, Is.False);
        Assert.That(effect.GetComponent<AudioSource>().clip, Is.Not.Null);
        Assert.That(effect.transform.position.z, Is.EqualTo(startZ).Within(1.0f));
        yield return new WaitForSeconds(.25f);
        Assert.That(goal.transform.position.z, Is.GreaterThan(startZ+.2f));
        Assert.That(shell == null, Is.True);
    }

    [UnityTest]
    public IEnumerator RotatedMuzzleSpawnsForwardAndMissExpires()
    {
        var launcher=Launcher();
        launcher.transform.parent.localRotation=Quaternion.Euler(0,90,0);
        var muzzle=launcher.transform.Find("Muzzle");
        var direction=muzzle.forward;
        var start=muzzle.position;
        var shell=Fire(launcher);
        Assert.That(Vector3.Distance(start,shell.transform.position), Is.LessThan(.001f));
        Assert.That(Vector3.Dot(direction,shell.transform.forward), Is.GreaterThan(.999f));
        var projectile=shell.GetComponents<MonoBehaviour>().Single(c=>c.GetType().Name=="ShellProjectile");
        projectile.GetType().GetField("lifetime").SetValue(projectile,.35f);
        yield return new WaitForSeconds(.12f);
        Assert.That(Vector3.Dot(direction,shell.transform.position-start), Is.GreaterThan(.5f));
        yield return new WaitForSeconds(.5f);
        Assert.That(shell == null, Is.True);
    }
}
