using System;
using System.Collections;
using System.IO;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Lab10.Tests
{
    public sealed class Lab10PlayModeTests
    {
        [UnityTest]
        public IEnumerator CollisionChangesBothColorsAndAppliesImportedTextures()
        {
            yield return Open("Столкновения");
            var capsule = Body("Capsule");
            Assert.That(capsule.isKinematic && !capsule.useGravity, Is.True);
            Assert.That(Body("Plane").isKinematic, Is.True);
            var driver = ComponentNamed("Capsule", "CollisionDriver");
            Assert.That(Field<bool>(driver, "useTextures"), Is.True);
            var texture1 = Field<Texture2D>(driver, "Texture1");
            var texture2 = Field<Texture2D>(driver, "Texture2");
            Assert.That(texture1, Is.Not.Null);
            Assert.That(texture2, Is.Not.Null);
            Assert.That(texture1, Is.Not.EqualTo(texture2));
            var names = new[] { "Cube1", "Cube2" };
            var textures = new[] { texture1, texture2 };
            var start = capsule.position;
            var renderers = names.Select(name => Find(name).GetComponent<Renderer>()).ToArray();
            var originals = renderers.Select(renderer => renderer.material.color).ToArray();
            Capture("01_столкновения_до");
            driver.GetType().GetField("useTextures").SetValue(driver, false);
            foreach (string name in names)
            {
                Assert.That(Body(name).isKinematic, Is.False, name);
                Assert.That(Field<GameObject>(driver, name), Is.EqualTo(Find(name)));
                yield return Hit(capsule, Body(name));
                Place(capsule, start);
                yield return Steps(3);
            }
            for (int i = 0; i < names.Length; i++)
                Assert.That(renderers[i].material.color, Is.Not.EqualTo(originals[i]), names[i]);
            Capture("02_столкновения_цвет");
            driver.GetType().GetField("useTextures").SetValue(driver, true);
            for (int i = 0; i < names.Length; i++)
            {
                yield return Hit(capsule, Body(names[i]));
                Assert.That(renderers[i].material.mainTexture, Is.EqualTo(textures[i]), names[i]);
                Place(capsule, start);
                yield return Steps(3);
            }
            Capture("03_столкновения_текстуры");
            var direct = driver.GetType().GetMethod("ApplyDirectTexture");
            Assert.That(direct, Is.Not.Null);
            foreach (var renderer in renderers) renderer.material.mainTexture = null;
            direct.Invoke(driver, new object[] { 1 });
            Assert.That(renderers[0].material.mainTexture, Is.EqualTo(texture1));
            Assert.That(renderers[1].material.mainTexture, Is.Null);
            direct.Invoke(driver, new object[] { 2 });
            Assert.That(renderers[1].material.mainTexture, Is.EqualTo(texture2));
        }

        [UnityTest]
        public IEnumerator PointLightIsEnabledOnlyWhilePlayerOverlaps()
        {
            yield return Open("Триггеры");
            var light = Find("Point").GetComponent<Light>();
            var player = Body("player");
            var robot = Body("robot");
            var trigger = Zone("PointTrigger");
            var start = player.position;
            Assert.That(player.isKinematic && !player.useGravity, Is.True);
            Assert.That(light.type, Is.EqualTo(LightType.Point));
            Assert.That(light.intensity, Is.EqualTo(10f));
            Assert.That(light.color, Is.EqualTo(Color.white));
            Assert.That(light.enabled, Is.False);
            Capture("04_триггеры_до");
            Place(robot, InZone(trigger, robot));
            yield return Steps(6);
            Assert.That(light.enabled, Is.False, "robot не должен включать Point");
            Place(robot, new Vector3(2f, robot.position.y, -4.5f));
            Place(player, InZone(trigger, player));
            yield return Steps(6);
            Assert.That(light.enabled, Is.True, "вход player");
            Capture("05_point_включён");
            Place(player, start);
            yield return Steps(6);
            Assert.That(light.enabled, Is.False, "выход player");
        }

        [UnityTest]
        public IEnumerator SpotRotatesAboutWorldVerticalOnlyWhilePlayerIsInside()
        {
            yield return Open("Триггеры");
            var spot = Find("Spot").GetComponent<Light>();
            var player = Body("player");
            var start = player.position;
            var trigger = Zone("SpotTrigger");
            Assert.That(spot.type, Is.EqualTo(LightType.Spot));
            Assert.That(spot.color, Is.Not.EqualTo(Color.white));
            var before = spot.transform.rotation;
            yield return Steps(8);
            Assert.That(Quaternion.Angle(before, spot.transform.rotation), Is.LessThan(0.1f));
            float elevation = spot.transform.forward.y;
            Place(player, InZone(trigger, player));
            yield return Steps(20);
            Assert.That(Quaternion.Angle(before, spot.transform.rotation), Is.GreaterThan(8f));
            Assert.That(spot.transform.forward.y, Is.EqualTo(elevation).Within(0.001f));
            Capture("06_spot_вращение");
            Place(player, start);
            yield return Steps(4);
            var outside = spot.transform.rotation;
            yield return Steps(8);
            Assert.That(Quaternion.Angle(outside, spot.transform.rotation), Is.LessThan(0.1f));
        }

        [UnityTest]
        public IEnumerator GateOpensForPlayerAndRotorFliesOnlyForRobot()
        {
            yield return Open("Триггеры");
            var trigger = Zone("GateTrigger");
            var player = Body("player");
            var robot = Body("robot");
            var start = player.position;
            var robotStart = robot.position;
            var driver = ComponentNamed("robot", "RobotDriver");
            Assert.That(driver, Is.Not.Null);
            var left = Find("GateLeft").transform;
            var right = Find("GateRight").transform;
            var rotor = Find("Rotor").transform;
            float closed = Vector3.Distance(left.position, right.position);
            var rotorOrigin = rotor.position;
            var rotorAngle = rotor.rotation;
            Place(player, InZone(trigger, player));
            yield return Steps(50);
            Assert.That(Vector3.Distance(left.position, right.position), Is.GreaterThan(closed + 1f));
            Assert.That(Vector3.Distance(rotor.position, rotorOrigin), Is.LessThan(0.01f));
            Capture("07_ворота_открыты");
            Place(player, start);
            yield return Steps(50);
            Assert.That(Vector3.Distance(left.position, right.position), Is.EqualTo(closed).Within(0.02f));
            Place(robot, InZone(trigger, robot));
            yield return Steps(50);
            Assert.That(Vector3.Distance(left.position, right.position), Is.EqualTo(closed).Within(0.02f));
            Assert.That(Vector3.Distance(rotor.position, rotorOrigin), Is.GreaterThan(0.2f));
            Assert.That(Quaternion.Angle(rotor.rotation, rotorAngle), Is.GreaterThan(8f));
            Capture("08_robot_и_пролёт");
            Place(robot, robotStart);
            yield return Steps(4);
            var stop = rotor.position;
            var restRotation = rotor.rotation;
            yield return Steps(10);
            Assert.That(Vector3.Distance(rotor.position, stop), Is.LessThan(0.01f));
            Assert.That(Quaternion.Angle(rotor.rotation, restRotation), Is.LessThan(0.1f));
        }

        [UnityTest]
        public IEnumerator MovementGoesThroughOpenGateButStopsAtWall()
        {
            yield return Open("Триггеры");
            var player = Body("player");
            var controller = ComponentNamed("player", "TriggerPlayer");
            var move = controller.GetType().Assembly.GetType("Lab10.ArenaMovement")
                ?.GetMethod("Move", BindingFlags.Static | BindingFlags.NonPublic);
            Assert.That(move, Is.Not.Null);
            float y = player.position.y;
            var wall = Find("Cube").GetComponent<BoxCollider>();
            Place(player, new Vector3(wall.bounds.max.x + 2f, y, -1.3f));
            for (int i = 0; i < 40; i++)
            {
                move.Invoke(null, new object[] { player, Vector3.left, 4.5f });
                yield return new WaitForFixedUpdate();
            }
            Assert.That(player.position.x, Is.GreaterThan(wall.bounds.max.x + 0.3f));
            Assert.That(player.position.x, Is.LessThan(wall.bounds.max.x + 0.7f));

            var trigger = Zone("GateTrigger").GetComponent<BoxCollider>();
            Place(player, new Vector3(trigger.bounds.center.x, y, trigger.bounds.min.z - 1.0f));
            for (int i = 0; i < 66; i++)
            {
                move.Invoke(null, new object[] { player, Vector3.forward, 4.5f });
                yield return new WaitForFixedUpdate();
            }
            Assert.That(player.position.z, Is.GreaterThan(Find("GateLeft").transform.position.z + 0.8f));
            Assert.That(player.position.y, Is.EqualTo(y).Within(0.01f));
        }

        [UnityTest]
        public IEnumerator CylinderRotatesWithThreeLightsAndTheirBrightnessRisesGradually()
        {
            yield return Open("Триггеры");
            var player = Body("player");
            var start = player.position;
            var trigger = Zone("RgbTrigger");
            var cylinder = Find("Cylinder").transform;
            var before = cylinder.rotation;
            var zone = ComponentNamed("RgbTrigger", "RgbZone");
            var max = Field<float>(zone, "maxIntensity");
            var lights = new[] { "Point1", "Point2", "Point3" }.Select(name => Find(name).GetComponent<Light>()).ToArray();
            var colors = new[] { Color.red, Color.green, Color.blue };
            var initial = lights.Select(light => light.intensity).ToArray();
            for (int i = 0; i < lights.Length; i++)
            {
                Assert.That(lights[i].transform.parent, Is.EqualTo(cylinder));
                Assert.That(lights[i].type, Is.EqualTo(LightType.Point));
                Assert.That(lights[i].color, Is.EqualTo(colors[i]));
                Assert.That(Vector3.Distance(lights[i].transform.position, lights[(i + 1) % 3].transform.position),
                    Is.EqualTo(Vector3.Distance(lights[0].transform.position, lights[1].transform.position)).Within(0.025f));
            }
            Place(player, InZone(trigger, player));
            yield return Steps(18);
            for (int i = 0; i < lights.Length; i++)
            {
                Assert.That(lights[i].intensity, Is.GreaterThan(initial[i] + 0.1f));
                Assert.That(lights[i].intensity, Is.LessThan(max));
            }
            Assert.That(Quaternion.Angle(before, cylinder.rotation), Is.GreaterThan(5f));
            yield return Steps(155);
            foreach (var light in lights) Assert.That(light.intensity, Is.EqualTo(max).Within(0.02f));
            Capture("09_rgb_максимум");
            Place(player, start);
            yield return Steps(5);
            var rotationOnExit = cylinder.rotation;
            yield return Steps(8);
            Assert.That(Quaternion.Angle(rotationOnExit, cylinder.rotation), Is.LessThan(0.1f));
        }

        private static IEnumerator Open(string sceneName)
        {
            Assert.That(Application.CanStreamedLevelBeLoaded(sceneName), Is.True, "Сцена не собрана: " + sceneName);
            yield return SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
            yield return Steps(5);
        }

        private static IEnumerator Hit(Rigidbody actor, Rigidbody target)
        {
            Vector3 origin = target.position;
            Vector3 start = new Vector3(origin.x, actor.position.y, origin.z - 1.65f);
            Place(actor, start);
            target.WakeUp();
            yield return Steps(3);
            for (int i = 1; i <= 10; i++)
            {
                actor.MovePosition(start + Vector3.forward * (i * 0.09f));
                yield return new WaitForFixedUpdate();
            }
            yield return Steps(3);
        }

        private static IEnumerator Steps(int count)
        {
            while (count-- > 0) yield return new WaitForFixedUpdate();
        }

        private static GameObject Find(string name)
        {
            GameObject obj = GameObject.Find(name);
            Assert.That(obj, Is.Not.Null, name);
            return obj;
        }

        private static Rigidbody Body(string name)
        {
            var body = Find(name).GetComponent<Rigidbody>();
            Assert.That(body, Is.Not.Null, name);
            return body;
        }

        private static Transform Zone(string name)
        {
            var zone = Find(name);
            Assert.That(zone.GetComponent<BoxCollider>().isTrigger, Is.True, name);
            Assert.That(zone.GetComponent<MeshRenderer>().enabled, Is.False, name);
            return zone.transform;
        }

        private static MonoBehaviour ComponentNamed(string objectName, string componentName)
        {
            var component = Find(objectName).GetComponents<MonoBehaviour>()
                .SingleOrDefault(entry => entry != null && entry.GetType().Name == componentName);
            Assert.That(component, Is.Not.Null, componentName);
            return component;
        }

        private static T Field<T>(MonoBehaviour component, string name)
        {
            var field = component.GetType().GetField(name);
            Assert.That(field, Is.Not.Null, name);
            return (T)field.GetValue(component);
        }

        private static Vector3 InZone(Transform zone, Rigidbody actor)
        {
            var p = zone.position;
            p.y = actor.position.y;
            return p;
        }

        private static void Place(Rigidbody body, Vector3 position)
        {
            body.position = position;
            Physics.SyncTransforms();
        }

        private static void Capture(string name)
        {
            var directory = Environment.GetEnvironmentVariable("LAB10_CAPTURE");
            if (string.IsNullOrEmpty(directory) || SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null) return;
            var camera = Camera.main;
            Assert.That(camera, Is.Not.Null);
            const int width = 2400, height = 1350;
            var target = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32);
            var image = new Texture2D(width, height, TextureFormat.RGB24, false);
            var previous = RenderTexture.active;
            var previousTarget = camera.targetTexture;
            try
            {
                camera.targetTexture = target;
                var request = new RenderPipeline.StandardRequest { destination = target };
                RenderPipeline.SubmitRenderRequest(camera, request);
                RenderPipeline.SubmitRenderRequest(camera, request);
                RenderTexture.active = target;
                image.ReadPixels(new Rect(0, 0, width, height), 0, 0);
                image.Apply();
                Directory.CreateDirectory(directory);
                File.WriteAllBytes(Path.Combine(directory, name + ".png"), image.EncodeToPNG());
            }
            finally
            {
                camera.targetTexture = previousTarget;
                RenderTexture.active = previous;
                target.Release();
                UnityEngine.Object.Destroy(target);
                UnityEngine.Object.Destroy(image);
            }
        }
    }
}
