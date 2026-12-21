using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using NUnit.Framework;
using System.Collections;
using System.Linq;

public class FiringTests
{
    [UnityTest] public IEnumerator CoverAndReload()
    {
        yield return SceneManager.LoadSceneAsync(0);
        yield return new WaitForSeconds(.4f);
        var bot = GameObject.Find("Bot 1");
        // Боковые танки тоже видят игрока, но стена перекрывает только центральную линию.
        foreach (var other in GameObject.FindGameObjectsWithTag("goal"))
            if (other != bot) other.SetActive(false);
        var turret = bot.transform.Find("Turret");
        var player = GameObject.Find("Hull");
        var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
        wall.transform.position = bot.transform.position + new Vector3(0,2,-11);
        wall.transform.localScale = new Vector3(10,5,1);
        player.GetComponent<Rigidbody>().position = bot.transform.position - Vector3.forward*25;
        yield return new WaitForSeconds(.2f);
        Assert.IsTrue(turret.GetComponent<AudioSource>().isPlaying, "Turret servo");
        yield return new WaitForSeconds(1.4f);
        var gun = turret.Find("Barrel").GetComponent<AudioSource>();
        Assert.IsFalse(gun.isPlaying);
        Assert.IsEmpty(GameObject.FindGameObjectsWithTag("core"));
        Object.Destroy(wall);
        yield return new WaitForSeconds(.15f);
        Assert.IsTrue(gun.isPlaying, "Bot cannon");
        Assert.AreEqual(1,GameObject.FindGameObjectsWithTag("core").Length);
        yield return new WaitForSeconds(2.5f);
        Assert.IsFalse(gun.isPlaying);
        yield return new WaitForSeconds(.6f);
        Assert.IsTrue(gun.isPlaying, "Second shot after reload");
        player.GetComponent<Rigidbody>().position = bot.transform.position - Vector3.forward*16;
        yield return new WaitForSeconds(.2f);
        Assert.IsTrue(bot.GetComponent<AudioSource>().isPlaying, "Tracks");
        var barrel = player.transform.Find("Turret/Barrel");
        barrel.SendMessage("Fire");
        yield return new WaitForSeconds(.12f);
        Assert.IsTrue(barrel.GetComponent<AudioSource>().isPlaying, "Player cannon");
    }
}
