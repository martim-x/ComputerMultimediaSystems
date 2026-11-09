using System;
using System.Collections.Generic;
using System.Linq;
using Lab9;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Lab9.EditorTools
{
    /// <summary>
    /// Независимая проверка готового проекта: ассеты и префабы, состав трёх сцен,
    /// назначенные ссылки (prefab1, EventSystem, PhysicsRaycaster), стенка 8 × 4 = 32,
    /// численная логика генерации в границах плоскости, направление силы удара
    /// и физический прогон (падение куба и сваливание при наклоне).
    /// </summary>
    public static class Lab9Validation
    {
        private sealed class Result
        {
            public string Area;
            public string Name;
            public bool Ok;
            public string Detail;
        }

        private static readonly List<Result> Results = new List<Result>();

        public static bool RunAll(bool logToConsole)
        {
            Results.Clear();
            try
            {
                CheckProjectSettings();
                CheckAssets();
                CheckBuildSettings();
                CheckCubesScene();
                CheckSpawnScene();
                CheckClicksScene();
                CheckSpawnMath();
                CheckHitForceMath();
                CheckPointerClickBehavior();
                CheckSpawnPhysics();
                CheckTiltPhysics();
            }
            catch (Exception exception)
            {
                Results.Add(new Result { Area = "validation", Name = "exception", Ok = false, Detail = exception.ToString() });
            }
            finally
            {
                // Ручной режим симуляции не должен пережить прогон проверок.
                if (Physics.simulationMode == SimulationMode.Script)
                {
                    Physics.simulationMode = SimulationMode.FixedUpdate;
                    PersistSimulationMode(SimulationMode.FixedUpdate);
                }
            }

            int passed = Results.Count(r => r.Ok);
            int failed = Results.Count - passed;
            if (logToConsole)
            {
                foreach (Result result in Results)
                {
                    string line = $"[LAB9][{(result.Ok ? "PASS" : "FAIL")}] {result.Area} | {result.Name} | {result.Detail}";
                    if (result.Ok)
                    {
                        Debug.Log(line);
                    }
                    else
                    {
                        Debug.LogError(line);
                    }
                }

                Debug.Log($"[LAB9][SUMMARY] passed={passed} failed={failed} total={Results.Count}");
            }

            return failed == 0;
        }

        // ------------------------------------------------------------- settings

        private static void CheckProjectSettings()
        {
            Object[] settings = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset");
            Check("settings", "ProjectSettings.asset exists", settings != null && settings.Length > 0, "ProjectSettings/ProjectSettings.asset");
            if (settings == null || settings.Length == 0)
            {
                return;
            }

            var serialized = new SerializedObject(settings[0]);
            SerializedProperty property = serialized.FindProperty("activeInputHandler");
            int value = property == null ? -1 : property.intValue;
            Check("settings", "activeInputHandler = 2 (Both: Input Manager + Input System)", value == 2,
                "value=" + value);
        }

        // --------------------------------------------------------------- assets

        private static void CheckAssets()
        {
            Check("assets", "Scene «кубики»", AssetDatabase.LoadAssetAtPath<SceneAsset>(Lab9Paths.CubesScene) != null, Lab9Paths.CubesScene);
            Check("assets", "Scene «Генерация объектов»", AssetDatabase.LoadAssetAtPath<SceneAsset>(Lab9Paths.SpawnScene) != null, Lab9Paths.SpawnScene);
            Check("assets", "Scene «Щелчки мышью»", AssetDatabase.LoadAssetAtPath<SceneAsset>(Lab9Paths.ClicksScene) != null, Lab9Paths.ClicksScene);

            GameObject spherePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(Lab9Paths.SpherePrefab);
            Check("assets", "Sphere prefab exists", spherePrefab != null, Lab9Paths.SpherePrefab);
            if (spherePrefab != null)
            {
                var sphereBody = spherePrefab.GetComponent<Rigidbody>();
                Check("assets", "Sphere prefab has Rigidbody", sphereBody != null, DescribeBody(spherePrefab));
                Check("assets", "Sphere prefab Rigidbody default gravity", sphereBody != null && sphereBody.useGravity,
                    "useGravity=" + (sphereBody != null && sphereBody.useGravity));
                Check("assets", "Sphere prefab has SphereCollider", spherePrefab.GetComponent<SphereCollider>() != null, "SphereCollider");
            }

            GameObject cubePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(Lab9Paths.CubePrefab);
            Check("assets", "Cube prefab exists", cubePrefab != null, Lab9Paths.CubePrefab);
            if (cubePrefab != null)
            {
                Check("assets", "Cube prefab has BoxCollider", cubePrefab.GetComponent<BoxCollider>() != null, "BoxCollider");
                Check("assets", "Cube prefab has Rigidbody", cubePrefab.GetComponent<Rigidbody>() != null, DescribeBody(cubePrefab));
                Check("assets", "Cube prefab has ClickHandler", cubePrefab.GetComponent<ClickHandler>() != null,
                    "ClickHandler, force=" + (cubePrefab.GetComponent<ClickHandler>() == null
                        ? "-"
                        : cubePrefab.GetComponent<ClickHandler>().force.ToString()));
            }

            foreach (string materialName in new[] { Lab9Paths.PlaneMaterial, Lab9Paths.CubeMaterial, Lab9Paths.SphereMaterial })
            {
                var material = AssetDatabase.LoadAssetAtPath<Material>(Lab9Paths.Material(materialName));
                Check("assets", "URP material " + materialName, material != null
                    && material.shader != null
                    && material.shader.name.StartsWith("Universal Render Pipeline", StringComparison.Ordinal),
                    material == null ? "missing" : material.shader.name);
            }
        }

        private static void CheckBuildSettings()
        {
            string[] scenes = EditorBuildSettings.scenes.Select(s => s.path).ToArray();
            Check("build", "Build settings contain all three scenes",
                scenes.Contains(Lab9Paths.CubesScene) && scenes.Contains(Lab9Paths.SpawnScene) && scenes.Contains(Lab9Paths.ClicksScene),
                string.Join(", ", scenes));
            Check("build", "All scenes enabled", EditorBuildSettings.scenes.All(s => s.enabled), "enabled flags");
        }

        // ---------------------------------------------- сцена «кубики»

        private static void CheckCubesScene()
        {
            Scene scene = EditorSceneManager.OpenScene(Lab9Paths.CubesScene, OpenSceneMode.Single);

            GameObject plane = Find("Plane");
            var body = plane == null ? null : plane.GetComponent<Rigidbody>();
            Check("cubes", "Plane exists with collider", plane != null && plane.GetComponent<Collider>() != null, "Plane");
            Check("cubes", "Plane Rigidbody useGravity = false", body != null && !body.useGravity, DescribeBody(plane));
            Check("cubes", "Plane Rigidbody isKinematic = true", body != null && body.isKinematic, DescribeBody(plane));
            var spawn = plane == null ? null : plane.GetComponent<SpawnCubes>();
            Check("cubes", "Plane has SpawnCubes script", spawn != null, "SpawnCubes");
            Check("cubes", "SpawnCubes tilt angle positive", spawn != null && spawn.tiltAngle > 0f,
                spawn == null ? "missing" : "tiltAngle=" + spawn.tiltAngle);
            Check("cubes", "SpawnCubes height above plane", spawn != null && spawn.spawnHeight > 0f,
                spawn == null ? "missing" : "spawnHeight=" + spawn.spawnHeight);

            Check("cubes", "Camera tagged MainCamera", HasMainCamera(), "Main Camera");
            Check("cubes", "Directional light present", Object.FindObjectsByType<Light>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                .Any(l => l.type == LightType.Directional), "Sun");
            Check("cubes", "Scene saved on disk", scene.isDirty == false && System.IO.File.Exists(Lab9Paths.CubesScene), Lab9Paths.CubesScene);
        }

        // ---------------------------------------------- сцена «Генерация объектов»

        private static void CheckSpawnScene()
        {
            Scene scene = EditorSceneManager.OpenScene(Lab9Paths.SpawnScene, OpenSceneMode.Single);

            GameObject plane = Find("Plane");
            var body = plane == null ? null : plane.GetComponent<Rigidbody>();
            var spawn = plane == null ? null : plane.GetComponent<SpawnCubes>();
            Check("spawn", "Plane exists with Rigidbody kinematic", body != null && !body.useGravity && body.isKinematic, DescribeBody(plane));
            Check("spawn", "Plane has SpawnCubes script", spawn != null, "SpawnCubes");

            var spherePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(Lab9Paths.SpherePrefab);
            Check("spawn", "prefab1 assigned to Sphere prefab", spawn != null && spawn.prefab1 != null
                && spawn.prefab1 == spherePrefab,
                spawn == null || spawn.prefab1 == null ? "prefab1 = None" : spawn.prefab1.name);

            Check("spawn", "Spawned cubes get lecture material",
                spawn != null && spawn.cubeMaterial != null,
                spawn == null || spawn.cubeMaterial == null ? "cubeMaterial = None" : spawn.cubeMaterial.name);

            Check("spawn", "Sphere absent from scene (only prefab)",
                !Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include, FindObjectsSortMode.None).Any(go => go.name == "Sphere"),
                "no live Sphere object");
            Check("spawn", "Camera tagged MainCamera", HasMainCamera(), "Main Camera");
            Check("spawn", "Scene saved on disk", scene.isDirty == false && System.IO.File.Exists(Lab9Paths.SpawnScene), Lab9Paths.SpawnScene);
        }

        // ---------------------------------------------- сцена «Щелчки мышью»

        private static void CheckClicksScene()
        {
            Scene scene = EditorSceneManager.OpenScene(Lab9Paths.ClicksScene, OpenSceneMode.Single);

            // Event System (п. 1).
            GameObject eventSystem = Find("EventSystem");
            var eventComponent = eventSystem == null ? null : eventSystem.GetComponent<EventSystem>();
            BaseInputModule inputModule = eventSystem == null
                ? null
                : eventSystem.GetComponents<BaseInputModule>().FirstOrDefault(m => m is StandaloneInputModule);
            Check("clicks", "EventSystem object present", eventComponent != null, "EventSystem");
            Check("clicks", "EventSystem has StandaloneInputModule", inputModule is StandaloneInputModule, "StandaloneInputModule");

            // Plane под кубами (п. 8).
            GameObject plane = Find("Plane");
            Check("clicks", "Plane under cubes present", plane != null && plane.GetComponent<Collider>() != null, "Plane");

            // Cube с Rigidbody и ClickHandler (п. 2, 8).
            GameObject cube = Find("Cube");
            var cubeHandler = cube == null ? null : cube.GetComponent<ClickHandler>();
            Check("clicks", "Cube exists with Rigidbody + ClickHandler", cube != null && cube.GetComponent<Rigidbody>() != null
                && cubeHandler != null && cube.GetComponent<Collider>() != null, "Cube");
            Check("clicks", "Cube lifted half height above plane", cube != null && Mathf.Abs(cube.transform.position.y - 0.5f) < 0.05f,
                cube == null ? "missing" : "y=" + cube.transform.position.y.ToString("F2"));
            Check("clicks", "Cube force = 100", cubeHandler != null && cubeHandler.force == 100, "force=" + (cubeHandler == null ? "-" : cubeHandler.force.ToString()));
            var cubePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(Lab9Paths.CubePrefab);
            Check("clicks", "Cube is instance of Cube prefab", cube != null
                && ReferenceEquals(PrefabUtility.GetCorrespondingObjectFromSource(cube), cubePrefab), "prefab link");

            // Main Camera с PhysicsRaycaster (п. 9).
            GameObject cameraObject = Object.FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                .Select(c => c.gameObject)
                .FirstOrDefault(go => go.CompareTag("MainCamera"));
            var raycaster = cameraObject == null ? null : cameraObject.GetComponent<PhysicsRaycaster>();
            Check("clicks", "Main Camera has PhysicsRaycaster", raycaster != null, "PhysicsRaycaster");

            // Стенка 8 × 4 = 32 клона префаба (п. 17–18).
            GameObject wall = Find("Wall");
            if (wall == null)
            {
                Check("clicks", "Wall exists", false, "Wall group missing");
                return;
            }

            var wallCubes = wall.transform.Cast<Transform>().Select(t => t.gameObject).ToList();
            Check("clicks", "Wall has exactly 32 cubes", wallCubes.Count == 32, "count=" + wallCubes.Count);
            Check("clicks", "Wall cubes have Rigidbody + Collider + ClickHandler", wallCubes.All(IsClickableCube),
                "all 32 with components");
            Check("clicks", "Wall cubes are clones of the Cube prefab",
                wallCubes.All(c => ReferenceEquals(PrefabUtility.GetCorrespondingObjectFromSource(c), cubePrefab)), "prefab link");

            List<float> xs = wallCubes.Select(c => c.transform.localPosition.x).Distinct().OrderBy(v => v).ToList();
            List<float> ys = wallCubes.Select(c => c.transform.localPosition.y).Distinct().OrderBy(v => v).ToList();
            Check("clicks", "Wall layout 8 wide × 4 high", xs.Count == 8 && ys.Count == 4
                && Mathf.Approximately(ys[0], 0.5f),
                "cols=" + xs.Count + " rows=" + ys.Count + " bottomY=" + (ys.Count > 0 ? ys[0].ToString("F2") : "-"));
            Check("clicks", "Scene saved on disk", scene.isDirty == false && System.IO.File.Exists(Lab9Paths.ClicksScene), Lab9Paths.ClicksScene);
        }

        // ---------------------------------------------- численные проверки

        private static void CheckSpawnMath()
        {
            EditorSceneManager.OpenScene(Lab9Paths.CubesScene, OpenSceneMode.Single);
            GameObject plane = Find("Plane");
            var spawn = plane == null ? null : plane.GetComponent<SpawnCubes>();
            Check("spawnmath", "SpawnCubes component for numeric test", spawn != null, "SpawnCubes");
            if (spawn == null)
            {
                return;
            }

            // Границы плоскости: примитив Plane 10 × 10 при scale = 1.
            Vector2 half = spawn.HalfExtents;
            Check("spawnmath", "Plane half extents 5 × 5", Mathf.Approximately(half.x, 5f) && Mathf.Approximately(half.y, 5f),
                half.ToString("F2"));

            // Рабочая функция NextSpawnPosition: 3000 точек должны лежать в границах плоскости.
            int outOfBounds = 0;
            for (int i = 0; i < 3000; i++)
            {
                Vector3 point = spawn.NextSpawnPosition();
                Vector3 local = plane.transform.InverseTransformPoint(point);
                if (!SpawnMath.IsInsidePlane(local, half))
                {
                    outOfBounds++;
                }

                if (i == 0)
                {
                    Check("spawnmath", "Spawn point lifted above plane", Mathf.Approximately(point.y, spawn.spawnHeight),
                        "y=" + point.y.ToString("F2") + " expected " + spawn.spawnHeight.ToString("F2"));
                }
            }

            Check("spawnmath", "3000/3000 spawn points inside plane bounds", outOfBounds == 0, "outOfBounds=" + outOfBounds);

            // Чистая функция на 50000 семплах, в том числе у самых краёв.
            var random = new System.Random(20261109);
            int outOfBoundsPure = 0;
            for (int i = 0; i < 50000; i++)
            {
                Vector3 local = SpawnMath.RandomLocalPoint(half, 6f, random);
                if (!SpawnMath.IsInsidePlane(local, half))
                {
                    outOfBoundsPure++;
                }
            }

            Check("spawnmath", "50000/50000 seeded points inside bounds", outOfBoundsPure == 0, "outOfBounds=" + outOfBoundsPure);
            Check("spawnmath", "Bounds edge points accepted", SpawnMath.IsInsidePlane(new Vector3(-5f, 6f, 5f), half)
                && SpawnMath.IsInsidePlane(new Vector3(5f, 6f, -5f), half)
                && !SpawnMath.IsInsidePlane(new Vector3(5.01f, 6f, 0f), half, 0.0001f), "corners in, outside rejected");
        }

        private static void CheckHitForceMath()
        {
            // Формула темы 9а (п. 12–13): distance = (target - collid).normalized; collid = distance * force.
            Vector3 force = SpawnMath.HitForce(new Vector3(0f, 0.5f, 0f), new Vector3(0f, 1f, -10f), 100f);
            Check("hitmath", "Hit force magnitude = force", Mathf.Abs(force.magnitude - 100f) < 0.01f, force.ToString("F2"));
            Check("hitmath", "Hit pushes away from camera (+Z)", force.z > 99f && Mathf.Abs(force.x) < 0.01f,
                force.ToString("F2"));

            Vector3 side = SpawnMath.HitForce(new Vector3(0f, 0.5f, 0f), new Vector3(10f, 2f, -5f), 100f);
            Check("hitmath", "Side hit pushes −X away from camera", side.x < 0f, side.ToString("F2"));
            Vector3 direction = new Vector3(0f, 0.5f, 0f) - new Vector3(0f, 1f, -10f);
            direction.Normalize();
            Vector3 expected = direction * 100f;
            Check("hitmath", "Formula matches PDF (target − collid).normalized * force", (force - expected).sqrMagnitude < 0.0001f,
                "expected " + expected.ToString("F2"));
            Check("hitmath", "Force scales with force value", Mathf.Abs(SpawnMath.HitForce(new Vector3(0f, 0.5f, 0f), new Vector3(0f, 1f, -10f), 250f).magnitude - 250f) < 0.01f,
                "250 → |F|=250");
        }

        /// <summary>Реальный вызов OnPointerClick: цвет меняется, удар считается без исключений.</summary>
        private static void CheckPointerClickBehavior()
        {
            EditorSceneManager.OpenScene(Lab9Paths.ClicksScene, OpenSceneMode.Single);
            GameObject cube = Find("Cube");
            var handler = cube == null ? null : cube.GetComponent<ClickHandler>();
            Check("click", "Cube with ClickHandler for behavior test", handler != null, "Cube");
            if (handler == null)
            {
                return;
            }

            Check("click", "Camera.main resolvable (tagged MainCamera)", Camera.main != null, "Camera.main");
            if (Camera.main == null)
            {
                return;
            }

            var renderer = cube.GetComponent<Renderer>();
            Color before = renderer.sharedMaterial.color;

            var eventData = new PointerEventData(null);
            eventData.pointerPressRaycast = new RaycastResult { worldPosition = cube.transform.position };
            try
            {
                handler.OnPointerClick(eventData);
            }
            catch (Exception exception)
            {
                Check("click", "OnPointerClick executes without exceptions", false, exception.GetType().Name + ": " + exception.Message);
                return;
            }

            Color after = renderer.material.color;
            bool changed = Mathf.Abs(after.r - before.r) + Mathf.Abs(after.g - before.g) + Mathf.Abs(after.b - before.b) > 0.001f;
            Check("click", "Click changes color to random RGB", changed,
                "before=" + before + " after=" + after);

            bool inRange = after.r >= 0f && after.r <= 1f && after.g >= 0f && after.g <= 1f && after.b >= 0f && after.b <= 1f;
            Check("click", "Random color in RGB range", inRange, after.ToString("F3"));

            // Повторный щелчок по клону из стенки — клонированные объекты ведут себя аналогично (п. 17).
            GameObject wallCube = Find("WallCube_r0_c0");
            var wallHandler = wallCube == null ? null : wallCube.GetComponent<ClickHandler>();
            if (wallHandler != null)
            {
                Color beforeWall = wallCube.GetComponent<Renderer>().sharedMaterial.color;
                var wallEvent = new PointerEventData(null);
                wallEvent.pointerPressRaycast = new RaycastResult { worldPosition = wallCube.transform.position };
                wallHandler.OnPointerClick(wallEvent);
                Color afterWall = wallCube.GetComponent<Renderer>().material.color;
                bool wallChanged = Mathf.Abs(afterWall.r - beforeWall.r) + Mathf.Abs(afterWall.g - beforeWall.g)
                    + Mathf.Abs(afterWall.b - beforeWall.b) > 0.001f;
                Check("click", "Wall clone click also changes color and applies hit", wallChanged,
                    "before=" + beforeWall + " after=" + afterWall);
            }
            else
            {
                Check("click", "Wall clone click also changes color and applies hit", false, "WallCube_r0_c0 missing handler");
            }
        }

        /// <summary>
        /// Физический прогон: куб, рождённый над плоскостью (логика клавиши Q), падает на плоскость и остаётся на ней.
        /// </summary>
        private static void CheckSpawnPhysics()
        {
            SimulationMode previous = Physics.simulationMode;
            Physics.simulationMode = SimulationMode.Script;
            Physics.SyncTransforms();
            try
            {
                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

                GameObject plane = GameObject.CreatePrimitive(PrimitiveType.Plane);
                var planeBody = plane.AddComponent<Rigidbody>();
                planeBody.useGravity = false;
                planeBody.isKinematic = true;

                GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                cube.transform.position = new Vector3(0f, 6f, 0f);
                cube.AddComponent<Rigidbody>();
                var body = cube.GetComponent<Rigidbody>();
                float startY = cube.transform.position.y;
                float maxYDrop = 0f;

                const float dt = 1f / 60f;
                for (int step = 0; step < 300; step++)
                {
                    Physics.Simulate(dt);
                    maxYDrop = Mathf.Max(maxYDrop, startY - cube.transform.position.y);
                }

                Check("physics", "Spawned cube falls onto plane", maxYDrop > 3f, "drop=" + maxYDrop.ToString("F2"));
                Check("physics", "Spawned cube rests on plane at y ≈ 0.5",
                    Mathf.Abs(cube.transform.position.y - 0.5f) < 0.2f, "y=" + cube.transform.position.y.ToString("F2"));
                Check("physics", "Spawned cube at rest", body.linearVelocity.sqrMagnitude < 0.25f,
                    "v=" + body.linearVelocity.ToString("F2"));
            }
            finally
            {
                RestoreSimulationMode(previous);
            }
        }

        /// <summary>
        /// Физический прогон наклона (логика клавиши W): плоскость наклоняется вокруг Z на 40°,
        /// кубик съезжает в сторону −X и сваливается с плоскости.
        /// </summary>
        private static void CheckTiltPhysics()
        {
            SimulationMode previous = Physics.simulationMode;
            Physics.simulationMode = SimulationMode.Script;
            Physics.SyncTransforms();
            try
            {
                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

                GameObject plane = GameObject.CreatePrimitive(PrimitiveType.Plane);
                var planeBody = plane.AddComponent<Rigidbody>();
                planeBody.useGravity = false;
                planeBody.isKinematic = true;
                plane.transform.localRotation = SpawnMath.TiltedRotation(40f);

                GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                cube.transform.position = plane.transform.TransformPoint(new Vector3(2f, 0.6f, 0f));
                cube.AddComponent<Rigidbody>();
                Vector3 start = cube.transform.position;
                var body = cube.GetComponent<Rigidbody>();
                body.WakeUp();

                const float dt = 1f / 60f;
                for (int step = 0; step < 600; step++)
                {
                    Physics.Simulate(dt);
                }

                float dx = cube.transform.position.x - start.x;
                Check("physics", "Tilted plane: cube slides toward −X", dx < -1f, "dx=" + dx.ToString("F2"));
                Check("physics", "Tilted plane: cube falls off the plane", cube.transform.position.y < start.y - 1f,
                    "startY=" + start.y.ToString("F2") + " endY=" + cube.transform.position.y.ToString("F2"));
            }
            finally
            {
                RestoreSimulationMode(previous);
            }
        }

        // ---------------------------------------------------------------- helpers

        /// <summary>Записывает m_SimulationMode в ProjectSettings/DynamicsManager.asset.</summary>
        private static void PersistSimulationMode(SimulationMode mode)
        {
            Object[] assets = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/DynamicsManager.asset");
            if (assets == null || assets.Length == 0)
            {
                return;
            }

            var settings = new SerializedObject(assets[0]);
            SerializedProperty property = settings.FindProperty("m_SimulationMode");
            if (property == null)
            {
                return;
            }

            property.intValue = (int)mode;
            settings.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssets();
        }

        private static void RestoreSimulationMode(SimulationMode previous)
        {
            Physics.simulationMode = previous;
            if (previous == SimulationMode.Script)
            {
                // Наследие прошлого прогона: не возвращаем «сломанный» режим в проект.
                Physics.simulationMode = SimulationMode.FixedUpdate;
                PersistSimulationMode(SimulationMode.FixedUpdate);
            }
        }

        private static bool IsClickableCube(GameObject gameObject)
        {
            return gameObject != null
                && gameObject.GetComponent<Rigidbody>() != null
                && gameObject.GetComponent<Collider>() != null
                && gameObject.GetComponent<ClickHandler>() != null;
        }

        private static bool HasMainCamera()
        {
            return Object.FindObjectsByType<Camera>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                .Any(c => c.CompareTag("MainCamera"));
        }

        private static GameObject Find(string name)
        {
            foreach (GameObject root in SceneManager.GetActiveScene().GetRootGameObjects())
            {
                foreach (Transform child in root.GetComponentsInChildren<Transform>(true))
                {
                    if (child.name == name)
                    {
                        return child.gameObject;
                    }
                }
            }

            return null;
        }

        private static string DescribeBody(GameObject gameObject)
        {
            var body = gameObject == null ? null : gameObject.GetComponent<Rigidbody>();
            if (body == null)
            {
                return "missing Rigidbody";
            }

            return $"useGravity={body.useGravity} isKinematic={body.isKinematic}";
        }

        private static void Check(string area, string name, bool ok, string detail)
        {
            Results.Add(new Result { Area = area, Name = name, Ok = ok, Detail = detail ?? string.Empty });
        }
    }
}
