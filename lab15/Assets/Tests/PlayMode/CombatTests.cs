using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.SceneManagement;
using NUnit.Framework;
using System.Collections;
using System.Linq;

public class CombatTests
{
    [UnityTest] public IEnumerator ClearArenaWithLiveRounds()
    {
        yield return SceneManager.LoadSceneAsync(0);
        yield return new WaitForSeconds(.4f);
        var player = GameObject.Find("Hull");
        var gun = player.transform.Find("Turret/Barrel").GetComponent("TankFireController");
        foreach (var target in GameObject.FindGameObjectsWithTag("goal").OrderBy(t => t.transform.position.z))
        {
            var ai = target.GetComponent("Bot");
            player.GetComponent<Rigidbody>().position = target.transform.position-Vector3.forward*24;
            yield return new WaitForSeconds(.2f);
            for(int i=1;i<=3;i++)
            {
                gun.GetType().GetMethod("Fire").Invoke(gun,null);
                yield return new WaitForSeconds(1.05f);
                if(i<3) Assert.AreEqual(3-i,(float)ai.GetType().GetField("life").GetValue(ai));
            }
            Assert.IsTrue(target==null,"Target survived three shells");
        }
        Assert.IsTrue(player != null);
        Assert.IsEmpty(GameObject.FindGameObjectsWithTag("goal"));
        Assert.IsTrue(GameObject.Find("Battle").GetComponent<AudioSource>().isPlaying);
    }
}
