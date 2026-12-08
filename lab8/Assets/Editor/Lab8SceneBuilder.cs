using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using Lab8;

namespace Lab8.EditorTools
{
    /// <summary>
    /// Создаёт и сериализует пять сцен лабораторной исключительно через Editor API.
    /// Ни один .unity/.asset файл не пишется вручную. Имена сцен — строго из PDF.
    /// </summary>
    internal static class Lab8SceneBuilder
    {
        // ------------------------------------------------------------- сцена 1

        /// <summary>«Движение»: куб уходит за край экрана примерно за 2 с, движение по X, Y и Z.</summary>
        public static void BuildMovement()
        {
            Scene scene = NewScene();

            Camera camera = Camera("Camera_Main", new Vector3(0f, 1.6f, -10f), new Vector3(0f, 0.5f, 0f), 60f);
            DirectionalLight();
            Floor(new Vector3(8f, 1f, 8f));

            GameObject cube = Primitive(PrimitiveType.Cube, "Cube_ScriptPosition", null,
                new Vector3(0f, 0.5f, 0f), Vector3.one, Material("M_CubeRed"));
            var script = cube.AddComponent<ScriptPosition>();
            script.speedX = 5f;   // вправо — за край примерно за 2 с
            script.speedY = 1.5f; // вверх
            script.speedZ = -1f;  // к камере

            Label("Движение\ntransform.position += new Vector3(x, y, z) * Time.deltaTime",
                new Vector3(0f, 2.4f, 1.5f), camera);

            Save(scene, Lab8Paths.MovementScene);
        }

        // ------------------------------------------------------------- сцена 2

        /// <summary>«Вращение»: три основных куба, сравнительная пара, вращение вокруг произвольной оси.</summary>
        public static void BuildRotation()
        {
            Scene scene = NewScene();

            Camera camera = Camera("Camera_Main", new Vector3(0f, 3.4f, -13.5f), new Vector3(0.4f, 1.4f, 0f), 55f);
            DirectionalLight();
            Floor(new Vector3(16f, 1f, 10f));

            // 1) куб слева, растянут по горизонтали: вращение вокруг Y методом Rotate()
            GameObject rotateCube = Primitive(PrimitiveType.Cube, "RotationRotate_Cube", null,
                new Vector3(-6.5f, 0.9f, 0f), new Vector3(2.6f, 0.7f, 0.7f), Material("M_CubeRed"));
            rotateCube.AddComponent<Rotation_Rotate>().degreesPerSecond = 90f;

            // 2) второй куб слева, растянут по вертикали: eulerAngles, X и Z одновременно
            GameObject eulerCube = Primitive(PrimitiveType.Cube, "RotationEuler_Cube", null,
                new Vector3(-2.4f, 1.8f, 0f), new Vector3(0.7f, 2.6f, 0.7f), Material("M_CubeGreen"));
            eulerCube.AddComponent<Rotation_Euler>().degreesX = 60f;
            eulerCube.GetComponent<Rotation_Euler>().degreesZ = 40f;

            // 3) третий куб справа, растянут по вертикали: Quaternion, X и Z независимо
            GameObject quaternionCube = Primitive(PrimitiveType.Cube, "RotationQuaternion_Cube", null,
                new Vector3(2.4f, 1.8f, 0f), new Vector3(0.7f, 2.6f, 0.7f), Material("M_CubeBlue"));
            ConfigureTwoAxes(quaternionCube.AddComponent<Rotation_Quaternion>(), 60f, 40f);

            // 4) сравнительная пара: одинаковые пропорции и одинаковое начальное
            //    расположение (одна высота, соседние позиции), разные методы
            GameObject pairEuler = Primitive(PrimitiveType.Cube, "PairEuler_Cube", null,
                new Vector3(5.6f, 1.8f, 0f), new Vector3(0.7f, 2.6f, 0.7f), Material("M_CubeOrange"));
            pairEuler.AddComponent<Rotation_Euler>().degreesX = 60f;
            pairEuler.GetComponent<Rotation_Euler>().degreesZ = 40f;

            GameObject pairQuaternion = Primitive(PrimitiveType.Cube, "PairQuaternion_Cube", null,
                new Vector3(7.6f, 1.8f, 0f), new Vector3(0.7f, 2.6f, 0.7f), Material("M_CubeYellow"));
            ConfigureTwoAxes(pairQuaternion.AddComponent<Rotation_Quaternion>(), 60f, 40f);

            // 5) вращение вокруг произвольной оси: Quaternion.AngleAxis + Vector3(x, y, z)
            GameObject axisCube = Primitive(PrimitiveType.Cube, "AxisArbitrary_Cube", null,
                new Vector3(10.4f, 1.6f, 0f), Vector3.one, Material("M_CubeCyan"));
            var arbitrary = axisCube.AddComponent<Rotation_Quaternion>();
            arbitrary.mode = Rotation_Quaternion.RotationMode.ArbitraryAxis;
            arbitrary.arbitraryAxis = new Vector3(1f, 1f, 1f);
            arbitrary.arbitraryDegreesPerSecond = 80f;

            Label("Rotation_Rotate\ntransform.Rotate вокруг Y", new Vector3(-6.5f, 2.6f, -1.5f), camera);
            Label("Rotation_Euler\neulerAngles: X и Z одновременно", new Vector3(-2.4f, 3.6f, -1.5f), camera);
            Label("Rotation_Quaternion\nQuaternion: X и Z независимо", new Vector3(2.4f, 3.6f, -1.5f), camera);
            Label("Пара: eulerAngles против Quaternion\nодинаковые пропорции — вращение различается",
                new Vector3(6.6f, 3.6f, -1.5f), camera);
            Label("Quaternion.AngleAxis\nпроизвольная ось Vector3(1, 1, 1)", new Vector3(10.4f, 3.2f, -1.5f), camera);

            Save(scene, Lab8Paths.RotationScene);
        }

        // ------------------------------------------------------------- сцена 3

        /// <summary>«Масштабирование»: растущий куб раздвигает 4 сферы (Rigidbody, гравитация выключена).</summary>
        public static void BuildScale()
        {
            Scene scene = NewScene();

            Camera camera = Camera("Camera_Main", new Vector3(0f, 7f, -11f), new Vector3(0f, 1f, 0f), 50f);
            DirectionalLight();
            Floor(new Vector3(12f, 1f, 12f));

            GameObject cube = Primitive(PrimitiveType.Cube, "ScaleCube", null,
                new Vector3(0f, 1f, 0f), Vector3.one, Material("M_CubeRed"));
            var scaleScript = cube.AddComponent<ScriptScale>();
            scaleScript.growX = 1.2f;
            scaleScript.growY = 0.8f;
            Rigidbody cubeBody = cube.AddComponent<Rigidbody>();
            cubeBody.useGravity = false; // галочка Gravity снята — объекты не падают
            cubeBody.isKinematic = true; // масштаб меняется через transform, поэтому тело кинематическое

            scaleScript.pushers = new[]
            {
                BuildPushSphere("PushSphere_PosX", new Vector3(2.3f, 1f, 0f)),
                BuildPushSphere("PushSphere_NegX", new Vector3(-2.3f, 1f, 0f)),
                BuildPushSphere("PushSphere_PosZ", new Vector3(0f, 1f, 2.3f)),
                BuildPushSphere("PushSphere_NegZ", new Vector3(0f, 1f, -2.3f))
            };

            Label("Масштабирование\ntransform.localScale: X, затем Y\nрасширяющийся куб толкает сферы",
                new Vector3(0f, 3.4f, -2.5f), camera);

            Save(scene, Lab8Paths.ScaleScene);
        }

        private static Rigidbody BuildPushSphere(string name, Vector3 position)
        {
            GameObject sphere = Primitive(PrimitiveType.Sphere, name, null,
                position, new Vector3(0.8f, 0.8f, 0.8f), Material("M_SphereWhite"));
            Rigidbody body = sphere.AddComponent<Rigidbody>();
            body.useGravity = false;
            body.mass = 0.25f;
            body.linearDamping = 2f;
            return body;
        }

        // ------------------------------------------------------------- сцена 4

        /// <summary>«Движ_клавишами»: Capsule перемещается по X, Y, Z от клавиш W/S, A/D, Q/E.</summary>
        public static void BuildKeyMove()
        {
            Scene scene = NewScene();

            Camera camera = Camera("Camera_Main", new Vector3(0f, 2.6f, -9f), new Vector3(0f, 1f, 0f), 55f);
            DirectionalLight();
            Floor(new Vector3(10f, 1f, 10f));

            GameObject capsule = Primitive(PrimitiveType.Capsule, "MoveKey_Capsule", null,
                new Vector3(0f, 1f, 0f), Vector3.one, Material("M_Capsule"));
            var script = capsule.AddComponent<Move_Key>();
            script.speedX = 3f;
            script.speedY = 2f;
            script.speedZ = 3f;

            Label("Движ_клавишами\nW/S — ось Y, A/D — ось X, Q/E — ось Z\nInput.GetKey(KeyCode.Q)",
                new Vector3(0f, 3f, -2f), camera);

            Save(scene, Lab8Paths.KeyMoveScene);
        }

        // ------------------------------------------------------------- сцена 5

        /// <summary>«Константы_движения»: куб перемещается от Horizontal/Vertical, вращается мышью, вертикаль 0..90.</summary>
        public static void BuildConstants()
        {
            Scene scene = NewScene();

            Camera camera = Camera("Camera_Main", new Vector3(0f, 3f, -9f), new Vector3(0f, 0.6f, 0f), 55f);
            DirectionalLight();
            Floor(new Vector3(10f, 1f, 10f));

            GameObject cube = Primitive(PrimitiveType.Cube, "InputGetAxis_Cube", null,
                new Vector3(0f, 0.5f, 0f), Vector3.one, Material("M_CubePurple"));
            var script = cube.AddComponent<Input_GetAxis>();
            script.moveSpeed = 5f;
            script.rotateSpeed = 100f;
            script.minVerticalAngle = 0f;
            script.maxVerticalAngle = 90f;

            Label("Константы_движения\nTranslate(x, 0, z) от Horizontal/Vertical\nRotate(x, y, 0) от мыши, вертикаль Clamp 0..90",
                new Vector3(0f, 2.8f, -2f), camera);

            Save(scene, Lab8Paths.ConstantsScene);
        }

        // ------------------------------------------------------------- helpers

        private static Scene NewScene()
        {
            return EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        }

        private static void ConfigureTwoAxes(Rotation_Quaternion script, float degreesX, float degreesZ)
        {
            script.mode = Rotation_Quaternion.RotationMode.TwoAxes;
            script.degreesX = degreesX;
            script.degreesZ = degreesZ;
        }

        private static GameObject Floor(Vector3 scale)
        {
            return Primitive(PrimitiveType.Plane, "Floor", null, Vector3.zero, scale, Material("M_Floor"));
        }

        private static Camera Camera(string name, Vector3 position, Vector3 target, float fieldOfView)
        {
            var gameObject = new GameObject(name);
            gameObject.tag = "MainCamera";
            gameObject.transform.position = position;
            gameObject.transform.rotation = Quaternion.LookRotation((target - position).normalized, Vector3.up);
            var camera = gameObject.AddComponent<Camera>();
            camera.fieldOfView = fieldOfView;
            camera.nearClipPlane = 0.1f;
            camera.farClipPlane = 600f;
            camera.clearFlags = CameraClearFlags.Skybox;
            gameObject.AddComponent<AudioListener>();
            return camera;
        }

        private static void DirectionalLight()
        {
            var gameObject = new GameObject("Sun");
            gameObject.transform.rotation = Quaternion.Euler(48f, -35f, 0f);
            var light = gameObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(1f, 0.96f, 0.88f);
            light.intensity = 1.3f;
            light.shadows = LightShadows.Soft;
        }

        private static GameObject Primitive(PrimitiveType type, string name, Transform parent, Vector3 position,
            Vector3 scale, Material material)
        {
            var gameObject = GameObject.CreatePrimitive(type);
            gameObject.name = name;
            gameObject.transform.SetParent(parent, false);
            gameObject.transform.localPosition = position;
            gameObject.transform.localScale = scale;
            var renderer = gameObject.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.sharedMaterial = material;
            }

            return gameObject;
        }

        private static void Label(string text, Vector3 position, Camera camera)
        {
            var gameObject = new GameObject("Label_" + text.Split('\n')[0]);
            gameObject.transform.position = position;
            Vector3 face = position - camera.transform.position;
            gameObject.transform.rotation = Quaternion.LookRotation(face.sqrMagnitude > 0.0001f ? face : Vector3.forward, Vector3.up);

            var textMesh = gameObject.AddComponent<TextMesh>();
            textMesh.text = text;
            textMesh.fontSize = 64;
            textMesh.characterSize = 0.10f;
            textMesh.anchor = TextAnchor.MiddleCenter;
            textMesh.alignment = TextAlignment.Center;
            textMesh.color = new Color(0.08f, 0.08f, 0.08f);

            var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font != null)
            {
                textMesh.font = font;
                var renderer = gameObject.GetComponent<MeshRenderer>();
                renderer.sharedMaterial = font.material;
                renderer.shadowCastingMode = ShadowCastingMode.Off;
                renderer.receiveShadows = false;
            }
        }

        private static Material Material(string name)
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>(Lab8Paths.Material(name));
            if (material == null)
            {
                throw new InvalidOperationException("Не найден материал: " + name);
            }

            return material;
        }

        private static void Save(Scene scene, string path)
        {
            EditorSceneManager.MarkSceneDirty(scene);
            if (!EditorSceneManager.SaveScene(scene, path))
            {
                throw new InvalidOperationException("Не удалось сохранить сцену: " + path);
            }
        }
    }
}
