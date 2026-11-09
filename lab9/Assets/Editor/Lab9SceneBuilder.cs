using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using Lab9;

namespace Lab9.EditorTools
{
    /// <summary>
    /// Создаёт и сериализует три сцены лабораторной исключительно через Editor API:
    /// «кубики» и «Генерация объектов» (labs/lab9.pdf), «Щелчки мышью» (labs/lab9a.pdf).
    /// </summary>
    internal static class Lab9SceneBuilder
    {
        private const int WallWidth = 8;  // стенка 8 в ширину
        private const int WallHeight = 4; // и 4 в высоту (п. 18 темы 9а)

        // ------------------------------------------------------- сцена «кубики»

        public static void BuildCubes()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            BuildSpawnPlane().GetComponent<SpawnCubes>().cubeMaterial =
                AssetDatabase.LoadAssetAtPath<Material>(Lab9Paths.Material(Lab9Paths.CubeMaterial));

            AddHint("Q — родить куб   W — наклонить плоскость", new Vector3(0f, 2.2f, 0f));
            Camera("Main Camera", new Vector3(0f, 12f, -17f), new Vector3(0f, 0f, 0f), 55f);
            DirectionalLight();

            Save(scene, Lab9Paths.CubesScene);
        }

        // --------------------------------------------- сцена «Генерация объектов»

        public static void BuildSpawnObjects()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            GameObject plane = BuildSpawnPlane();

            // П. 10 темы 9: в компоненте Spawn Cubes в строке Prefab 1 указан префаб Sphere.
            var spherePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(Lab9Paths.SpherePrefab);
            if (spherePrefab == null)
            {
                throw new InvalidOperationException("Не найден префаб сферы: " + Lab9Paths.SpherePrefab);
            }

            plane.GetComponent<SpawnCubes>().prefab1 = spherePrefab;
            plane.GetComponent<SpawnCubes>().cubeMaterial =
                AssetDatabase.LoadAssetAtPath<Material>(Lab9Paths.Material(Lab9Paths.CubeMaterial));

            AddHint("Q — куб   Space — сфера из префаба   W — наклон", new Vector3(0f, 2.2f, 0f));
            Camera("Main Camera", new Vector3(0f, 12f, -17f), new Vector3(0f, 0f, 0f), 55f);
            DirectionalLight();

            Save(scene, Lab9Paths.SpawnScene);
        }

        // --------------------------------------------- сцена «Щелчки мышью»

        public static void BuildMouseClicks()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // П. 1 темы 9а: объект обработки событий Create/UI/Event System (на сцене невидим).
            var eventSystem = new GameObject("EventSystem");
            eventSystem.AddComponent<EventSystem>();
            eventSystem.AddComponent<StandaloneInputModule>();

            // П. 8 темы 9а: Plane, чтобы куб опирался на плоскость и не падал.
            GameObject plane = GameObject.CreatePrimitive(PrimitiveType.Plane);
            plane.name = "Plane";
            plane.GetComponent<Renderer>().sharedMaterial = Material(Lab9Paths.PlaneMaterial);

            var cubePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(Lab9Paths.CubePrefab);
            if (cubePrefab == null)
            {
                throw new InvalidOperationException("Не найден префаб куба: " + Lab9Paths.CubePrefab);
            }

            // П. 2 и 8 темы 9а: куб с Rigidbody и ClickHandler, поднят на половину высоты
            // (стоит перед стенкой, чтобы был виден и доступен щелчкам).
            var cube = (GameObject)PrefabUtility.InstantiatePrefab(cubePrefab);
            cube.name = "Cube";
            cube.transform.position = new Vector3(0f, 0.5f, -3.5f);

            // П. 17–18 темы 9а: стенка 8 × 4 = 32 клона префаба куба.
            var wall = new GameObject("Wall");
            for (int row = 0; row < WallHeight; row++)
            {
                for (int column = 0; column < WallWidth; column++)
                {
                    var clone = (GameObject)PrefabUtility.InstantiatePrefab(cubePrefab);
                    clone.name = "WallCube_r" + row + "_c" + column;
                    clone.transform.SetParent(wall.transform, false);
                    clone.transform.localPosition = new Vector3(column - (WallWidth - 1) * 0.5f, row + 0.5f, 0f);
                }
            }

            // П. 9 темы 9а: Main Camera с компонентой Physics Raycaster.
            Camera camera = Camera("Main Camera", new Vector3(0f, 3.2f, -11f), new Vector3(0f, 1.8f, 0f), 60f);
            camera.gameObject.AddComponent<PhysicsRaycaster>();

            DirectionalLight();
            AddHint("Щёлкай по кубам мышью", new Vector3(0f, 5.4f, 0f), camera.transform.position);

            Save(scene, Lab9Paths.ClicksScene);
        }

        // ------------------------------------------------------------------ helpers

        /// <summary>
        /// Плоскость с Rigidbody без гравитации в режиме Is Kinematic и скриптом SpawnCubes (п. 1–3 темы 9).
        /// </summary>
        private static GameObject BuildSpawnPlane()
        {
            GameObject plane = GameObject.CreatePrimitive(PrimitiveType.Plane);
            plane.name = "Plane";
            plane.transform.position = Vector3.zero;
            plane.GetComponent<Renderer>().sharedMaterial = Material(Lab9Paths.PlaneMaterial);

            Rigidbody body = plane.AddComponent<Rigidbody>();
            body.useGravity = false;  // гравитация убрана (п. 2 темы 9)
            body.isKinematic = true;  // режим управления из программного кода (п. 2 темы 9)

            plane.AddComponent<SpawnCubes>();
            return plane;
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
            RenderSettings.sun = light;
        }

        private static void AddHint(string text, Vector3 position, Vector3 cameraPosition)
        {
            var gameObject = new GameObject("Label_Hint");
            gameObject.transform.position = position;
            Vector3 face = position - cameraPosition;
            gameObject.transform.rotation = Quaternion.LookRotation(
                face.sqrMagnitude > 0.0001f ? face : Vector3.forward, Vector3.up);

            var textMesh = gameObject.AddComponent<TextMesh>();
            textMesh.text = text;
            textMesh.fontSize = 64;
            textMesh.characterSize = 0.08f;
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

        private static void AddHint(string text, Vector3 position)
        {
            // Камеры ещё нет — подпись смотрит в сторону −Z (куда смотрит будущая камера).
            AddHint(text, position, position + Vector3.forward);
        }

        private static Material Material(string name)
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>(Lab9Paths.Material(name));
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
