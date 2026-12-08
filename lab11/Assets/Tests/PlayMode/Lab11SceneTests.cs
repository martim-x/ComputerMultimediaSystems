using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public sealed class Lab11SceneTests
{
    const string SceneName = "Управление танком";

    [UnitySetUp]
    public IEnumerator LoadArena()
    {
        yield return SceneManager.LoadSceneAsync(SceneName, LoadSceneMode.Single);
        yield return new WaitForFixedUpdate();
    }

    [Test]
    public void ArenaContainsFunctionalTankModelAndHillyTerrain()
    {
        var hull = GameObject.Find("Hull");
        Assert.That(hull, Is.Not.Null);
        var barrel = hull.transform.Find("Turret/Barrel");
        Assert.That(barrel, Is.Not.Null);
        Assert.That(barrel.Find("Muzzle").localPosition.z, Is.Positive);
        Assert.That(hull.GetComponent<Rigidbody>().mass, Is.EqualTo(1000f));
        Assert.That(hull.GetComponentsInChildren<MeshFilter>().Length, Is.GreaterThan(3), "Imported model is not used");
        Assert.That(barrel.Find("Tank_GunBarrel").GetComponent<MeshFilter>().sharedMesh, Is.Not.Null);
        Assert.That(barrel.parent.Find("Tank_Turret").GetComponent<MeshFilter>().sharedMesh, Is.Not.Null);
        var terrain = Terrain.activeTerrain;
        Assert.That(terrain, Is.Not.Null);
        var data = terrain.terrainData;
        Assert.That(data.GetInterpolatedHeight(.4f,.4f), Is.EqualTo(data.GetInterpolatedHeight(.6f,.6f)).Within(.05f));
        Assert.That(data.GetInterpolatedHeight(.05f,.05f), Is.GreaterThan(data.GetInterpolatedHeight(.5f,.5f) + .5f));
    }

    [UnityTest]
    public IEnumerator PointLightsRespondToPhysicalTriggerEnterAndExit()
    {
        var body = GameObject.Find("Hull").GetComponent<Rigidbody>();
        var lights = Object.FindObjectsByType<Light>(FindObjectsSortMode.None)
            .Where(item => item.type == LightType.Point && item.range == 100f).ToArray();
        Assert.That(lights.Length, Is.EqualTo(2));
        var start = body.position;
        foreach (var light in lights)
        {
            Assert.That(light.intensity, Is.Zero);
            var zone = Object.FindObjectsByType<BoxCollider>(FindObjectsSortMode.None)
                .Where(box => box.isTrigger)
                .Single(box => box.GetComponents<MonoBehaviour>().Any(script => script != null &&
                    script.GetType().GetFields().Any(field => field.FieldType == typeof(Light) && (Light)field.GetValue(script) == light)));
            body.position = zone.bounds.center;
            Physics.SyncTransforms();
            yield return new WaitForFixedUpdate();
            yield return new WaitForFixedUpdate();
            Assert.That(light.intensity, Is.EqualTo(100f));
            body.position = start;
            Physics.SyncTransforms();
            yield return new WaitForFixedUpdate();
            yield return new WaitForFixedUpdate();
            Assert.That(light.intensity, Is.Zero);
        }
    }

    [UnityTest]
    public IEnumerator PhysicalWallTriggerTurnsWallOnlyWhileTankOverlaps()
    {
        var body=GameObject.Find("Hull").GetComponent<Rigidbody>();
        var zone=GameObject.Find("Wall trigger");
        var wall=GameObject.Find("Box").GetComponent<Rigidbody>();
        var start=body.position;
        var rotation=wall.rotation;
        body.position=zone.transform.position;
        Physics.SyncTransforms();
        for(int i=0;i<8;i++) yield return new WaitForFixedUpdate();
        Assert.That(Quaternion.Angle(rotation,wall.rotation),Is.GreaterThan(1));
        body.position=start;
        Physics.SyncTransforms();
        for(int i=0;i<3;i++) yield return new WaitForFixedUpdate();
        rotation=wall.rotation;
        for(int i=0;i<5;i++) yield return new WaitForFixedUpdate();
        Assert.That(Quaternion.Angle(rotation,wall.rotation),Is.LessThan(.05f));
    }

    [UnityTest]
    public IEnumerator SixCapsulesStartWithinDropAreaAndDisappearAtTerrain()
    {
        var hull=GameObject.Find("Hull");
        var size=hull.GetComponent<BoxCollider>().size;
        var center=hull.transform.position+hull.transform.forward*(size.z*2)+Vector3.up*12;
        var spawner=hull.GetComponents<MonoBehaviour>().Single(c=>c.GetType().Name=="BombSpawner");
        spawner.GetType().GetMethod("Drop").Invoke(spawner,null);
        var bombs=GameObject.FindObjectsByType<Rigidbody>(FindObjectsSortMode.None).Where(b=>b.name=="Bomb(Clone)").ToArray();
        Assert.That(bombs.Length,Is.EqualTo(6));
        Assert.That(bombs.Select(b=>b.position).Distinct().Count(),Is.EqualTo(6));
        foreach(var bomb in bombs)
        {
            var delta=bomb.position-center;
            Assert.That(Mathf.Abs(Vector3.Dot(delta,hull.transform.right)),Is.LessThanOrEqualTo(size.x+.001f));
            Assert.That(Mathf.Abs(Vector3.Dot(delta,hull.transform.forward)),Is.LessThanOrEqualTo(size.z+.001f));
        }
        yield return new WaitForSeconds(2.4f);
        Assert.That(bombs.All(b=>b==null),Is.True);
    }
}
