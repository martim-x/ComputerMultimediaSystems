using System;
using Lab10;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Lab10.EditorTools
{
    internal static class Lab10SceneBuilder
    {
        public const string CollisionScene = "Assets/Scenes/Столкновения.unity";
        public const string TriggerScene = "Assets/Scenes/Триггеры.unity";
        private static readonly Color WarmWhite = new Color(1f, 0.96f, 0.88f);

        internal static void BuildCollisions()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Floor(14f, 12f);
            GameObject first = Primitive(PrimitiveType.Cube, "Cube1", new Vector3(-2.4f, .55f, 0f), Vector3.one, "Lab10_White");
            GameObject second = Primitive(PrimitiveType.Cube, "Cube2", new Vector3(2.4f, .55f, 0f), Vector3.one, "Lab10_White");
            AddDynamicCubeBody(first);
            AddDynamicCubeBody(second);
            GameObject capsule = Primitive(PrimitiveType.Capsule, "Capsule", new Vector3(0f, 1.02f, -3.4f), Vector3.one, "Lab10_Blue");
            Rigidbody capsuleBody = capsule.AddComponent<Rigidbody>(); capsuleBody.isKinematic = true; capsuleBody.useGravity = false;
            CollisionDriver driver = capsule.AddComponent<CollisionDriver>();
            driver.Cube1 = first; driver.Cube2 = second;
            driver.Texture1 = Lab10AssetFactory.Texture("Lab10_CobaltGrid");
            driver.Texture2 = Lab10AssetFactory.Texture("Lab10_CoralWeave");
            driver.useTextures = true;
            Label("Cube1", -2.4f, -1.15f);
            Label("Cube2", 2.4f, -1.15f);
            CameraAt(new Vector3(0f, 9f, -13f), new Vector3(0f, 0f, .1f), 49f);
            Lighting(); Save(scene, CollisionScene);
        }

        internal static void BuildTriggers()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Floor(20f, 16f);
            Primitive(PrimitiveType.Cube, "Cube", new Vector3(-7.5f, 1.5f, 0f), new Vector3(.35f, 3f, 10f), "Lab10_Coral");

            GameObject player = Primitive(PrimitiveType.Capsule, "player", new Vector3(0f, 1.02f, -5.4f), Vector3.one, "Lab10_Blue");
            Rigidbody pb = player.AddComponent<Rigidbody>(); pb.isKinematic = true; pb.useGravity = false;
            player.AddComponent<TriggerPlayer>();
            GameObject robot = Primitive(PrimitiveType.Cube, "robot", new Vector3(3.8f, .38f, -5.2f), Vector3.one * .72f, "Lab10_Coral");
            Rigidbody rb = robot.AddComponent<Rigidbody>(); rb.isKinematic = true; rb.useGravity = false;
            robot.AddComponent<RobotDriver>();

            Light point = AddLight("Point", LightType.Point, new Vector3(-6.6f, 2.3f, -3.2f), Color.white, 10f, 9f);
            point.enabled = false;
            Light spot = AddLight("Spot", LightType.Spot, new Vector3(-6.4f, 2.5f, 1.1f), new Color(1f, .78f, .18f), 22f, 15f);
            spot.transform.rotation = Quaternion.Euler(34f, 83f, 0f); spot.spotAngle = 65f;
            Zone("PointTrigger", new Vector3(-6.25f, 1f, -3.2f), new Vector3(2f, 2f, 2.2f)).AddComponent<PointZone>().Point = point;
            Zone("SpotTrigger", new Vector3(-4f, 1f, .8f), new Vector3(2.1f, 2f, 2.2f)).AddComponent<SpotZone>().Spot = spot;

            GameObject left = Primitive(PrimitiveType.Cube, "GateLeft", new Vector3(-1.6f, 1.35f, 5.5f), new Vector3(1.6f, 2.7f, .28f), "Lab10_Coral");
            GameObject right = Primitive(PrimitiveType.Cube, "GateRight", new Vector3(0f, 1.35f, 5.5f), new Vector3(1.6f, 2.7f, .28f), "Lab10_Blue");
            GameObject rotor = Primitive(PrimitiveType.Cube, "Rotor", new Vector3(5.4f, 3.9f, 5.8f), new Vector3(2.8f, .18f, .55f), "Lab10_Coral");
            GateZone gate = Zone("GateTrigger", new Vector3(-.8f, 1f, 4.55f), new Vector3(3.2f, 2f, 3.8f)).AddComponent<GateZone>();
            gate.LeftLeaf = left.transform; gate.RightLeaf = right.transform; gate.Rotor = rotor.transform;

            GameObject cylinder = Primitive(PrimitiveType.Cylinder, "Cylinder", new Vector3(5.4f, 1.55f, 5.8f), new Vector3(1.8f, .18f, 1.8f), "Lab10_Blue");
            cylinder.transform.rotation = Quaternion.Euler(-90f, 0f, 0f);
            Light l1 = ParentPoint(cylinder.transform, "Point1", 0f, Color.red);
            Light l2 = ParentPoint(cylinder.transform, "Point2", 120f, Color.green);
            Light l3 = ParentPoint(cylinder.transform, "Point3", 240f, Color.blue);
            RgbZone rgb = Zone("RgbTrigger", new Vector3(5.4f, 1f, 3.55f), new Vector3(3f, 2f, 1.6f)).AddComponent<RgbZone>();
            rgb.Cylinder = cylinder.transform; rgb.Point1 = l1; rgb.Point2 = l2; rgb.Point3 = l3;
            Label("Point", -6.25f, -3.2f);
            Label("Spot", -4f, .8f);
            Label("Gate", -.8f, 3.9f);
            Label("RGB", 5.4f, 3.45f);
            CameraAt(new Vector3(0f, 12.5f, -16f), new Vector3(-.3f, 0f, .5f), 52f);
            Lighting(); Save(scene, TriggerScene);
        }

        private static GameObject Floor(float width, float depth)
        {
            GameObject plane = Primitive(PrimitiveType.Plane, "Plane", Vector3.zero,
                new Vector3(width / 10f, 1f, depth / 10f), "Lab10_Floor");
            UnityEngine.Object.DestroyImmediate(plane.GetComponent<MeshCollider>());
            BoxCollider collider = plane.AddComponent<BoxCollider>();
            collider.size = new Vector3(10f, .2f, 10f);
            collider.center = new Vector3(0f, -.1f, 0f);
            Rigidbody body = plane.AddComponent<Rigidbody>(); body.isKinematic = true; body.useGravity = false;
            return plane;
        }

        private static GameObject Primitive(PrimitiveType type, string name, Vector3 pos, Vector3 scale, string material)
        {
            GameObject go = GameObject.CreatePrimitive(type); go.name = name; go.transform.position = pos; go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = Lab10AssetFactory.Material(material); return go;
        }
        private static void AddDynamicCubeBody(GameObject go)
        {
            Rigidbody body = go.AddComponent<Rigidbody>();
            body.mass = 6f;
            body.linearDamping = 5f;
            body.constraints = RigidbodyConstraints.FreezeRotation;
        }
        private static GameObject Zone(string name, Vector3 position, Vector3 size)
        { GameObject zone = GameObject.CreatePrimitive(PrimitiveType.Cube); zone.name = name; zone.transform.position = position; zone.transform.localScale = size; zone.GetComponent<Renderer>().enabled = false; zone.GetComponent<BoxCollider>().isTrigger = true; return zone; }
        private static Light AddLight(string name, LightType type, Vector3 pos, Color color, float intensity, float range)
        { GameObject go = new GameObject(name); go.transform.position = pos; Light light = go.AddComponent<Light>(); light.type = type; light.color = color; light.intensity = intensity; light.range = range; return light; }
        private static Light ParentPoint(Transform parent, string name, float degrees, Color color)
        {
            float a = degrees * Mathf.Deg2Rad;
            Light light = AddLight(name, LightType.Point, Vector3.zero, color, .25f, 5f);
            light.transform.SetParent(parent, false);
            light.transform.localPosition = new Vector3(.65f * Mathf.Cos(a), 1.3f, .65f * Mathf.Sin(a));
            return light;
        }
        private static void Label(string title, float x, float z)
        {
            var obj = new GameObject("Marker_" + title);
            obj.transform.SetPositionAndRotation(new Vector3(x, .018f, z), Quaternion.Euler(90f, 0f, 0f));
            var text = obj.AddComponent<TextMesh>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            obj.GetComponent<MeshRenderer>().sharedMaterial = text.font.material;
            text.text = title;
            text.fontSize = 72;
            text.characterSize = .09f;
            text.anchor = TextAnchor.MiddleCenter;
            text.color = new Color(.035f, .073f, .13f);
        }
        private static void CameraAt(Vector3 position, Vector3 target, float fov)
        { GameObject go = new GameObject("Main Camera"); go.tag = "MainCamera"; go.transform.position = position; go.transform.rotation = Quaternion.LookRotation(target - position); Camera cam = go.AddComponent<Camera>(); cam.fieldOfView = fov; cam.nearClipPlane = .1f; cam.farClipPlane = 100f; go.AddComponent<AudioListener>(); }
        private static void Lighting()
        { RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat; RenderSettings.ambientLight = new Color(.38f, .41f, .46f); GameObject go = new GameObject("Sun"); go.transform.rotation = Quaternion.Euler(48f, -32f, 0f); Light light = go.AddComponent<Light>(); light.type = LightType.Directional; light.color = WarmWhite; light.intensity = 1.15f; light.shadows = LightShadows.Soft; RenderSettings.sun = light; }
        private static void Save(Scene scene, string path)
        {
            if (!AssetDatabase.IsValidFolder("Assets/Scenes")) AssetDatabase.CreateFolder("Assets", "Scenes");
            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene, path)) throw new InvalidOperationException("Не удалось сохранить сцену: " + path);
        }
    }
}
