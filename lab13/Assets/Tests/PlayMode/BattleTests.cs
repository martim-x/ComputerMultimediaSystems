using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Linq;

public class BattleTests
{
    [UnityTest] public IEnumerator Radar()
    {
        yield return SceneManager.LoadSceneAsync(0);
        yield return new WaitForSeconds(.4f);
        var player = GameObject.Find("Hull");
        var radar = player.GetComponent<SphereCollider>();
        Assert.IsNotNull(radar, "Missing player radar");
        Assert.IsTrue(radar.isTrigger && radar.radius == 30);
        var enemies = GameObject.FindGameObjectsWithTag("goal");
        Assert.AreEqual(13 < 15 ? 1 : 13 == 15 ? 3 : 4, enemies.Length);
        foreach (var enemy in enemies) {
            Assert.Greater(Vector3.Distance(enemy.transform.position,player.transform.position), 30);
            Assert.IsNull(enemy.GetComponent<SphereCollider>());
            Assert.IsNull(enemy.GetComponent("TankController"));
        }
        var bot = GameObject.Find("Bot 1");
        var turret = bot.transform.Find("Turret");
        var pos = bot.transform.position;
        player.GetComponent<Rigidbody>().position = pos - Vector3.forward*25;
        yield return new WaitForSeconds(2);
        Assert.Greater(Vector3.Dot(turret.forward,Vector3.back),.99f);
        Assert.Less(Vector3.Distance(pos,bot.transform.position),.2f);
        var ai = bot.GetComponent("Bot");
        Assert.AreEqual(13 >= 14, !(bool)ai.GetType().GetField("canShoot").GetValue(ai));
        player.GetComponent<Rigidbody>().position = pos - Vector3.forward*16;
        yield return new WaitForSeconds(.75f);
        Assert.AreEqual(13 >= 14, bot.transform.position.z < pos.z-1);
    }
}
