using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using NUnit.Framework;

public class ValleyTests
{
    [UnityTest] public IEnumerator FieldAndModel()
    {
        yield return SceneManager.LoadSceneAsync(0);
        yield return new WaitForSeconds(.4f);
        var data = Terrain.activeTerrain.terrainData;
        Assert.GreaterOrEqual(data.size.x, 300);
        Assert.Greater(data.treeInstanceCount, 100);
        Assert.GreaterOrEqual(data.terrainLayers.Length, 3);
        Assert.Greater(data.detailPrototypes.Length, 0);
        Assert.IsNotNull(GameObject.Find("Hull/Turret/Sight"));
        Assert.IsNotNull(GameObject.Find("Bot 1/Turret/Sight"));
        Assert.IsNotNull(Camera.main.GetComponent("AimCursor"));
        var glass = GameObject.Find("Hull/Turret/Sight").GetComponent<Renderer>();
        Assert.That(glass.bounds.size.x, Is.InRange(.7f, 3f));
        Assert.That(glass.bounds.center.y, Is.InRange(2.5f, 4f));
    }

    [UnityTest] public IEnumerator ClimbBankAndLevel()
    {
        yield return SceneManager.LoadSceneAsync(0);
        var hull = GameObject.Find("Hull").GetComponent<Rigidbody>();
        var terrain = Terrain.activeTerrain;
        foreach (float yaw in new[]{90f,0f,270f})
        {
            var p = new Vector3(39,0,0);
            p.y = terrain.SampleHeight(p) + terrain.transform.position.y + 1;
            hull.position = p;
            hull.rotation = Quaternion.Euler(0,yaw,0);
            yield return new WaitForSeconds(1);
            Debug.Log($"Bank {yaw}: {hull.transform.up}, position {hull.position}");
            Assert.Less(hull.transform.up.x,-.12f);
            Assert.Less(Mathf.Abs(Camera.main.transform.right.y), .001f);
            Assert.Less(Mathf.Abs(hull.position.y-p.y+1),.7f);
        }
        hull.position = new Vector3(0,1.3f,0);
        yield return new WaitForSeconds(1);
        Assert.Greater(hull.transform.up.y,.999f);
    }
}
