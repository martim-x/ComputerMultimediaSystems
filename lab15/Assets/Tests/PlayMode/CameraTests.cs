using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

public class CameraTests
{
    [UnityTest] public IEnumerator BarrelStaysCenteredDuringTurns()
    {
        yield return SceneManager.LoadSceneAsync(0);
        // Дождаться контакта корпуса с землёй до сравнения позиций между кадрами.
        yield return new WaitForSeconds(.4f);
        var turret = GameObject.Find("Hull").transform.Find("Turret");
        var muzzle = turret.Find("Barrel/Muzzle");
        var camera = Camera.main;
        foreach (float yaw in new[] { 0f, 90f, -45f })
        {
            turret.localRotation = Quaternion.Euler(0, yaw, 0);
            yield return null;
            var offset = turret.InverseTransformPoint(camera.transform.position);
            Assert.AreEqual(0, offset.x, .001f, "Side offset");
            Assert.AreEqual(6.5f, offset.y, .001f);
            Assert.AreEqual(-10, offset.z, .001f);
            Assert.AreEqual(.5f, camera.WorldToViewportPoint(muzzle.position).x, .001f);
        }
    }
}
