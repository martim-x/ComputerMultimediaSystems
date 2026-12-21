using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using NUnit.Framework;
using System.Collections;
using System.Linq;

public class SoundTests
{
    [UnityTest] public IEnumerator MixAndBombs()
    {
        yield return SceneManager.LoadSceneAsync(0);
        yield return new WaitForSeconds(.4f);
        var wind=GameObject.Find("Background ambience").GetComponent<AudioSource>();
        int start=wind.timeSamples;
        var samples=new float[1024];
        float peak=0;
        for(int i=0;i<40;i++) {
            yield return new WaitForSecondsRealtime(.025f);
            AudioListener.GetOutputData(samples,0);
            peak=Mathf.Max(peak, samples.Max(Mathf.Abs));
        }
        Debug.Log($"Mix peak={peak} wind={wind.isPlaying} samples={start}->{wind.timeSamples}");
        Assert.IsTrue(wind.isPlaying && start!=wind.timeSamples && peak>0);
        foreach(var source in Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None)) source.mute=true;
        GameObject.Find("Hull").SendMessage("Drop");
        yield return new WaitForSeconds(.15f);
        Assert.AreEqual(6,GameObject.FindObjectsByType<AudioSource>(FindObjectsSortMode.None).Count(a=>a.isPlaying && a.clip && a.clip.name=="fall"));
        yield return new WaitForSeconds(1.48f);
        Assert.IsNotNull(GameObject.Find("explosion1(Clone)"));
        peak=0;
        for(int i=0;i<12;i++) {
            AudioListener.GetOutputData(samples,0);
            peak=Mathf.Max(peak, samples.Max(Mathf.Abs));
            yield return new WaitForSecondsRealtime(.02f);
        }
        Debug.Log("Bomb peak="+peak);
        Assert.Greater(peak,0);
    }
}
