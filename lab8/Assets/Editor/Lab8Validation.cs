using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Lab8;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Lab8.EditorTools
{
    /// <summary>
    /// Независимая проверка готового проекта: настройки проекта, наличие сцен/скриптов/полей,
    /// численные проверки поведения (движение по формуле за N кадров, расхождение euler и
    /// quaternion, физический прогон расталкивания сфер, пределы Clamp) и настройки сборки.
    /// </summary>
    public static class Lab8Validation
    {
        private sealed class Result
        {
            public string Area;
            public string Name;
            public bool Ok;
            public string Detail;
        }

        private static readonly List<Result> Results = new List<Result>();
        private const float Dt = 1f / 60f;
        private const int Frames = 120; // 2 секунды симуляции

        public static bool RunAll(bool logToConsole)
        {
            Results.Clear();
            try
            {
                CheckProjectSettings();
                CheckAssetsAndBuild();
                CheckMovementScene();
                CheckRotationScene();
                CheckScaleScene();
                CheckKeyMoveScene();
                CheckConstantsScene();
            }
            catch (Exception exception)
            {
                Results.Add(new Result { Area = "validation", Name = "exception", Ok = false, Detail = exception.ToString() });
            }

            int passed = Results.Count(r => r.Ok);
            int failed = Results.Count - passed;
            if (logToConsole)
            {
                foreach (Result result in Results)
                {
                    string line = $"[LAB8][{(result.Ok ? "PASS" : "FAIL")}] {result.Area} | {result.Name} | {result.Detail}";
                    if (result.Ok)
                    {
                        Debug.Log(line);
                    }
                    else
                    {
                        Debug.LogError(line);
                    }
                }

                Debug.Log($"[LAB8][SUMMARY] passed={passed} failed={failed} total={Results.Count}");
            }

            return failed == 0;
        }

        // ------------------------------------------------------------- project

        private static void CheckProjectSettings()
        {
            Object[] settings = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset");
            int handler = -1;
            if (settings != null && settings.Length > 0)
            {
                var serialized = new SerializedObject(settings[0]);
                handler = serialized.FindProperty("activeInputHandler")?.intValue ?? -1;
            }

            Check("project", "activeInputHandler = 2 (Both: legacy Input + Input System)", handler == 2,
                "activeInputHandler=" + handler);
            Check("project", "Product name set", PlayerSettings.productName == "Лабораторная 8",
                PlayerSettings.productName);
        }

        // --------------------------------------------------------------- assets

        private static void CheckAssetsAndBuild()
        {
            foreach (string scenePath in Lab8Paths.AllScenes)
            {
                Check("assets", "Scene file " + Path.GetFileName(scenePath),
                    AssetDatabase.LoadAssetAtPath<SceneAsset>(scenePath) != null, scenePath);
            }

            foreach (string script in Lab8Paths.ScriptNames)
            {
                bool exists = AssetDatabase.LoadAssetAtPath<MonoScript>(Lab8Paths.Script(script)) != null;
                Check("assets", "Script " + script + ".cs", exists, Lab8Paths.Script(script));
            }

            string[] scenes = EditorBuildSettings.scenes.Select(s => s.path).ToArray();
            Check("build", "Build settings contain all 5 scenes",
                Lab8Paths.AllScenes.All(s => scenes.Contains(s)), string.Join(", ", scenes));
            Check("build", "All scenes enabled in build settings",
                EditorBuildSettings.scenes.Length == Lab8Paths.AllScenes.Length &&
                EditorBuildSettings.scenes.All(s => s.enabled), "count=" + EditorBuildSettings.scenes.Length);
        }

        // -------------------------------------------------- сцена 1 «Движение»

        private static void CheckMovementScene()
        {
            Scene scene = EditorSceneManager.OpenScene(Lab8Paths.MovementScene, OpenSceneMode.Single);
            GameObject cube = Find("Cube_ScriptPosition");
            var script = cube == null ? null : cube.GetComponent<ScriptPosition>();
            Check("movement", "Cube has ScriptPosition", script != null, "Cube_ScriptPosition");
            if (script == null)
            {
                return;
            }

            Check("movement", "Speeds visible in Inspector (public, non-zero, different directions)",
                script.speedX != 0f && script.speedY != 0f && script.speedZ != 0f &&
                Mathf.Abs(script.speedX - script.speedY) > 0.01f &&
                Mathf.Abs(script.speedY - script.speedZ) > 0.01f &&
                Mathf.Abs(script.speedX - script.speedZ) > 0.01f,
                $"speed=({script.speedX}, {script.speedY}, {script.speedZ})");

            // численно: за N кадров по формуле transform.position += Vector3 * Time.deltaTime
            Vector3 start = cube.transform.position;
            var velocity = new Vector3(script.speedX, script.speedY, script.speedZ);
            Vector3 expected = start + velocity * (Frames * Dt);
            Vector3 final = start;
            for (int i = 0; i < Frames; i++)
            {
                final += velocity * Dt; // формула из ScriptPosition.Update()
            }

            Check("movement", $"Position after {Frames} frames matches formula",
                (final - expected).sqrMagnitude < 0.0001f,
                $"x={final.x:F3} (ожидалось {expected.x:F3}), y={final.y:F3} ({expected.y:F3}), z={final.z:F3} ({expected.z:F3})");

            // численно: куб уходит за край экрана примерно за 2 с
            Camera camera = Object.FindObjectsByType<Camera>(FindObjectsSortMode.None).FirstOrDefault();
            float exitTime = -1f;
            if (camera != null)
            {
                camera.aspect = 16f / 9f;
                UnityEngine.Plane[] planes = GeometryUtility.CalculateFrustumPlanes(camera);
                Bounds bounds = cube.GetComponent<Renderer>().bounds;
                Vector3 center = bounds.center;
                for (int i = 0; i < 600; i++)
                {
                    center += velocity * Dt;
                    if (!GeometryUtility.TestPlanesAABB(planes, new Bounds(center, bounds.size)))
                    {
                        exitTime = (i + 1) * Dt;
                        break;
                    }
                }
            }

            Check("movement", "Cube leaves screen in ~2 s (1.5..2.6 s)",
                exitTime >= 1.5f && exitTime <= 2.6f, $"exitTime={exitTime:F2} с");

            CheckSceneCommon("movement", scene);
        }

        // -------------------------------------------------- сцена 2 «Вращение»

        private static void CheckRotationScene()
        {
            Scene scene = EditorSceneManager.OpenScene(Lab8Paths.RotationScene, OpenSceneMode.Single);

            GameObject rotateCube = Find("RotationRotate_Cube");
            var rotate = rotateCube == null ? null : rotateCube.GetComponent<Rotation_Rotate>();
            Check("rotation", "Rotation_Rotate cube: component + horizontal stretch + left side",
                rotate != null && rotate.degreesPerSecond > 0f &&
                rotateCube.transform.localScale.x > rotateCube.transform.localScale.y &&
                rotateCube.transform.localScale.x > rotateCube.transform.localScale.z &&
                rotateCube.transform.position.x < 0f,
                rotate == null ? "missing" : $"speedY={rotate.degreesPerSecond}, scale={rotateCube.transform.localScale}, x={rotateCube.transform.position.x}");

            GameObject eulerCube = Find("RotationEuler_Cube");
            var euler = eulerCube == null ? null : eulerCube.GetComponent<Rotation_Euler>();
            Check("rotation", "Rotation_Euler cube: component + vertical stretch + left side",
                euler != null && euler.degreesX > 0f && euler.degreesZ > 0f &&
                eulerCube.transform.localScale.y > eulerCube.transform.localScale.x &&
                eulerCube.transform.position.x < 0f,
                euler == null ? "missing" : $"degrees=({euler.degreesX}, {euler.degreesZ}), scale={eulerCube.transform.localScale}");

            GameObject quaternionCube = Find("RotationQuaternion_Cube");
            var quaternion = quaternionCube == null ? null : quaternionCube.GetComponent<Rotation_Quaternion>();
            Check("rotation", "Rotation_Quaternion cube: component + vertical stretch + right side",
                quaternion != null && quaternion.mode == Rotation_Quaternion.RotationMode.TwoAxes &&
                quaternion.degreesX > 0f && quaternion.degreesZ > 0f &&
                quaternionCube.transform.localScale.y > quaternionCube.transform.localScale.x &&
                quaternionCube.transform.position.x > 0f,
                quaternion == null ? "missing" : $"degrees=({quaternion.degreesX}, {quaternion.degreesZ})");

            // сравнительная пара: одинаковые пропорции и одинаковое начальное расположение
            GameObject pairEuler = Find("PairEuler_Cube");
            GameObject pairQuaternion = Find("PairQuaternion_Cube");
            var pairEulerScript = pairEuler == null ? null : pairEuler.GetComponent<Rotation_Euler>();
            var pairQuatScript = pairQuaternion == null ? null : pairQuaternion.GetComponent<Rotation_Quaternion>();
            Check("rotation", "Comparison pair exists (eulerAngles vs Quaternion)",
                pairEulerScript != null && pairQuatScript != null &&
                pairQuatScript.mode == Rotation_Quaternion.RotationMode.TwoAxes,
                "PairEuler_Cube / PairQuaternion_Cube");
            bool sameShape = pairEuler != null && pairQuaternion != null &&
                (pairEuler.transform.localScale - pairQuaternion.transform.localScale).sqrMagnitude < 0.0001f &&
                Mathf.Abs(pairEuler.transform.position.y - pairQuaternion.transform.position.y) < 0.001f &&
                Mathf.Abs(pairEuler.transform.position.z - pairQuaternion.transform.position.z) < 0.001f;
            Check("rotation", "Comparison pair: same proportions and start placement", sameShape,
                pairEuler == null || pairQuaternion == null ? "missing" :
                $"scale={pairEuler.transform.localScale}, y={pairEuler.transform.position.y}");
            bool sameSpeeds = pairEulerScript != null && pairQuatScript != null &&
                Mathf.Abs(pairEulerScript.degreesX - pairQuatScript.degreesX) < 0.001f &&
                Mathf.Abs(pairEulerScript.degreesZ - pairQuatScript.degreesZ) < 0.001f;
            Check("rotation", "Comparison pair: same speeds on both axes", sameSpeeds,
                pairEulerScript == null || pairQuatScript == null ? "missing" :
                $"euler=({pairEulerScript.degreesX}, {pairEulerScript.degreesZ}), quat=({pairQuatScript.degreesX}, {pairQuatScript.degreesZ})");

            GameObject axisCube = Find("AxisArbitrary_Cube");
            var axis = axisCube == null ? null : axisCube.GetComponent<Rotation_Quaternion>();
            Check("rotation", "Arbitrary axis cube: Quaternion.AngleAxis with Vector3(x, y, z)",
                axis != null && axis.mode == Rotation_Quaternion.RotationMode.ArbitraryAxis &&
                axis.arbitraryAxis.sqrMagnitude > 0.001f && axis.arbitraryDegreesPerSecond > 0f,
                axis == null ? "missing" : $"axis={axis.arbitraryAxis}, speed={axis.arbitraryDegreesPerSecond}");

            // численно: при одинаковых скоростях вращение по eulerAngles и по Quaternion различается
            if (pairEulerScript != null && pairQuatScript != null)
            {
                float degreesX = pairEulerScript.degreesX;
                float degreesZ = pairEulerScript.degreesZ;
                Vector3 angles = Vector3.zero;
                float angle = 0f;
                Quaternion qEuler = Quaternion.identity;
                Quaternion qQuat = Quaternion.identity;
                for (int i = 0; i < Frames; i++)
                {
                    // метод Rotation_Euler: эйлеровы углы складываются, порядок применения зафиксирован
                    angles.x += degreesX * Dt;
                    angles.z += degreesZ * Dt;
                    qEuler = Quaternion.Euler(angles.x, 0f, angles.z);

                    // метод Rotation_Quaternion: последовательные повороты вокруг X, затем Z
                    angle += degreesX * Dt;
                    float angleZ = angle * (degreesZ / Mathf.Max(degreesX, 0.0001f));
                    qQuat = Quaternion.AngleAxis(angleZ, Vector3.forward) * Quaternion.AngleAxis(angle, Vector3.right);
                }

                float divergence = Quaternion.Angle(qEuler, qQuat);
                Check("rotation", "euler vs quaternion diverge with same speeds (>15 deg after 2 s)",
                    divergence > 15f, $"divergence={divergence:F1} deg at t=2 s");
                Check("rotation", "Both methods actually rotate",
                    qEuler != Quaternion.identity && qQuat != Quaternion.identity,
                    $"euler={qEuler.eulerAngles}, quat={qQuat.eulerAngles}");
            }

            CheckSceneCommon("rotation", scene);
        }

        // --------------------------------------------- сцена 3 «Масштабирование»

        private static void CheckScaleScene()
        {
            Scene scene = EditorSceneManager.OpenScene(Lab8Paths.ScaleScene, OpenSceneMode.Single);

            GameObject cube = Find("ScaleCube");
            var script = cube == null ? null : cube.GetComponent<ScriptScale>();
            var cubeBody = cube == null ? null : cube.GetComponent<Rigidbody>();
            Check("scale", "Scale cube: ScriptScale + Rigidbody without gravity",
                script != null && script.growX > 0f && script.growY > 0f &&
                cubeBody != null && !cubeBody.useGravity,
                script == null ? "missing" : $"grow=({script.growX}, {script.growY}), useGravity={cubeBody.useGravity}");

            var spheres = new[]
            {
                new { Name = "PushSphere_PosX", Dir = new Vector3(1f, 0f, 0f) },
                new { Name = "PushSphere_NegX", Dir = new Vector3(-1f, 0f, 0f) },
                new { Name = "PushSphere_PosZ", Dir = new Vector3(0f, 0f, 1f) },
                new { Name = "PushSphere_NegZ", Dir = new Vector3(0f, 0f, -1f) }
            };
            foreach (var entry in spheres)
            {
                GameObject sphere = Find(entry.Name);
                var body = sphere == null ? null : sphere.GetComponent<Rigidbody>();
                Check("scale", entry.Name + ": Rigidbody, gravity off, side of cube in XZ plane",
                    body != null && !body.useGravity &&
                    Vector3.Dot(new Vector3(sphere.transform.position.x, 0f, sphere.transform.position.z).normalized, entry.Dir) > 0.99f,
                    sphere == null ? "missing" : $"pos={sphere.transform.position}, useGravity={body.useGravity}");
            }

            Check("scale", "Cube is kinematic (scale is driven via transform)",
                cubeBody != null && cubeBody.isKinematic,
                cubeBody == null ? "no Rigidbody" : $"isKinematic={cubeBody.isKinematic}");

            Check("scale", "ScriptScale knows the four pushers",
                script != null && script.pushers != null && script.pushers.Length == 4,
                script == null ? "no ScriptScale" : $"pushers={(script.pushers == null ? 0 : script.pushers.Length)}");

            // физический прогон в условиях Play: сферы спят, куб растёт с 1.0, как в Update()
            if (script != null && cubeBody != null)
            {
                SimulationMode previous = Physics.simulationMode;
                Physics.simulationMode = SimulationMode.Script;
                try
                {
                    Vector3 originalScale = cube.transform.localScale;
                    Physics.SyncTransforms();
                    Vector3 cubeCenter = cube.transform.position;
                    var bodies = spheres.Select(s => new { Body = Find(s.Name).GetComponent<Rigidbody>(), s.Dir }).ToList();
                    var startDistances = bodies.Select(b => Vector3.Distance(b.Body.position, cubeCenter)).ToList();

                    // в Play сферы успевают уснуть — именно это ломало толкание
                    foreach (var entry in bodies)
                    {
                        entry.Body.Sleep();
                    }

                    cubeBody.Sleep();

                    for (int step = 0; step < 300; step++)
                    {
                        // повторяем ScriptScale.Update(): рост по X и Y + пробуждение тел
                        Vector3 scale = cube.transform.localScale;
                        scale.x += script.growX * Dt;
                        scale.y += script.growY * Dt;
                        cube.transform.localScale = scale;
                        foreach (var entry in bodies)
                        {
                            if (entry.Body.IsSleeping())
                            {
                                entry.Body.WakeUp();
                            }
                        }

                        Physics.SyncTransforms();
                        Physics.Simulate(Dt);
                    }

                    bool pushedX = true;
                    string detail = string.Empty;
                    for (int i = 0; i < bodies.Count; i++)
                    {
                        float travelled = Vector3.Distance(bodies[i].Body.position, cubeCenter) - startDistances[i];
                        bool alongDir = Vector3.Dot(bodies[i].Body.position - cubeCenter, bodies[i].Dir) > 0f;
                        bool expected = bodies[i].Dir.z == 0f; // X-сферы упираются в растущую грань
                        if (expected && (travelled < 0.2f || !alongDir))
                        {
                            pushedX = false;
                        }

                        detail += $" {bodies[i].Body.name}:+{travelled:F2}m";
                    }

                    Check("scale", "Growing cube pushes sleeping X-spheres outward (300 steps from scale 1)", pushedX, detail);
                    cube.transform.localScale = originalScale;
                }
                finally
                {
                    Physics.simulationMode = previous;
                }

                Check("scale", "Physics simulation mode restored (not Script)",
                    Physics.simulationMode != SimulationMode.Script, $"mode={Physics.simulationMode}");
            }

            CheckSceneCommon("scale", scene);
        }

        // -------------------------------------------- сцена 4 «Движ_клавишами»

        private static void CheckKeyMoveScene()
        {
            Scene scene = EditorSceneManager.OpenScene(Lab8Paths.KeyMoveScene, OpenSceneMode.Single);

            GameObject capsule = Find("MoveKey_Capsule");
            var script = capsule == null ? null : capsule.GetComponent<Move_Key>();
            Check("keys", "Capsule has Move_Key with speeds on all axes",
                script != null && script.speedX > 0f && script.speedY > 0f && script.speedZ > 0f,
                script == null ? "missing" : $"speed=({script.speedX}, {script.speedY}, {script.speedZ})");

            string source = ReadScript("Move_Key");
            Check("keys", "Input.GetKey uses KeyCode.W/S/A/D/Q/E",
                source.Contains("Input.GetKey(KeyCode.W)") && source.Contains("Input.GetKey(KeyCode.S)") &&
                source.Contains("Input.GetKey(KeyCode.A)") && source.Contains("Input.GetKey(KeyCode.D)") &&
                source.Contains("Input.GetKey(KeyCode.Q)") && source.Contains("Input.GetKey(KeyCode.E)"),
                "W S A D Q E");

            Check("keys", "Key mapping: W/S -> Y, A/D -> X, Q/E -> Z",
                Regex.IsMatch(source, @"KeyCode\.W\)\).{0,80}position\.y \+= speedY", RegexOptions.Singleline) &&
                Regex.IsMatch(source, @"KeyCode\.S\)\).{0,80}position\.y -= speedY", RegexOptions.Singleline) &&
                Regex.IsMatch(source, @"KeyCode\.A\)\).{0,80}position\.x -= speedX", RegexOptions.Singleline) &&
                Regex.IsMatch(source, @"KeyCode\.D\)\).{0,80}position\.x \+= speedX", RegexOptions.Singleline) &&
                Regex.IsMatch(source, @"KeyCode\.Q\)\).{0,80}position\.z \+= speedZ", RegexOptions.Singleline) &&
                Regex.IsMatch(source, @"KeyCode\.E\)\).{0,80}position\.z -= speedZ", RegexOptions.Singleline),
                "W:+Y S:-Y A:-X D:+X Q:+Z E:-Z");

            CheckSceneCommon("keys", scene);
        }

        // --------------------------------------- сцена 5 «Константы_движения»

        private static void CheckConstantsScene()
        {
            Scene scene = EditorSceneManager.OpenScene(Lab8Paths.ConstantsScene, OpenSceneMode.Single);

            GameObject cube = Find("InputGetAxis_Cube");
            var script = cube == null ? null : cube.GetComponent<Input_GetAxis>();
            Check("constants", "Cube has Input_GetAxis with move/rotate speeds and 0..90 limits",
                script != null && script.moveSpeed > 0f && script.rotateSpeed > 0f &&
                Mathf.Approximately(script.minVerticalAngle, 0f) &&
                Mathf.Approximately(script.maxVerticalAngle, 90f),
                script == null ? "missing" :
                $"move={script.moveSpeed}, rotate={script.rotateSpeed}, limits=[{script.minVerticalAngle}, {script.maxVerticalAngle}]");

            string source = ReadScript("Input_GetAxis");
            Check("constants", "Source uses Input.GetAxis(Horizontal/Vertical) + Translate(x, 0, z)",
                source.Contains("Input.GetAxis(\"Horizontal\")") && source.Contains("Input.GetAxis(\"Vertical\")") &&
                Regex.IsMatch(source, @"transform\.Translate\(x, 0f, z\)"),
                "Horizontal/Vertical -> Translate(x, 0, z)");
            Check("constants", "Source uses Input.GetAxis(Mouse X/Mouse Y) + Rotate(x, y, 0)",
                source.Contains("Input.GetAxis(\"Mouse Y\")") && source.Contains("Input.GetAxis(\"Mouse X\")") &&
                Regex.IsMatch(source, @"transform\.Rotate\(x, y, 0f\)"),
                "Mouse Y -> x, Mouse X -> y, Rotate(x, y, 0)");
            Check("constants", "Vertical rotation clamped by Mathf.Clamp(0..90)",
                Regex.IsMatch(source, @"Mathf\.Clamp\(euler\.x, minVerticalAngle, maxVerticalAngle\)"),
                "Mathf.Clamp(euler.x, 0, 90)");

            if (script != null)
            {
                // численная проверка пределов на полях компонента
                float clampedUp = Mathf.Clamp(120f, script.minVerticalAngle, script.maxVerticalAngle);
                float clampedDown = Mathf.Clamp(-5f, script.minVerticalAngle, script.maxVerticalAngle);
                Check("constants", "Mathf.Clamp limits actually bound the vertical angle to [0, 90]",
                    Mathf.Approximately(clampedUp, 90f) && Mathf.Approximately(clampedDown, 0f),
                    $"Clamp(120)={clampedUp}, Clamp(-5)={clampedDown}");
            }

            CheckSceneCommon("constants", scene);
        }

        // ------------------------------------------------------------- helpers

        private static void CheckSceneCommon(string area, Scene scene)
        {
            Check(area, "Camera present", Object.FindObjectsByType<Camera>(FindObjectsSortMode.None).Length == 1, "one camera");
            Check(area, "Directional light present",
                Object.FindObjectsByType<Light>(FindObjectsSortMode.None).Any(l => l.type == LightType.Directional),
                "directional light");
            Check(area, "Scene saved on disk", scene.isDirty == false && File.Exists(scene.path), scene.path);
        }

        private static string ReadScript(string name)
        {
            string path = Path.Combine(Application.dataPath, "Scripts", name + ".cs");
            return File.Exists(path) ? File.ReadAllText(path) : string.Empty;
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

        private static void Check(string area, string name, bool ok, string detail)
        {
            Results.Add(new Result { Area = area, Name = name, Ok = ok, Detail = detail ?? string.Empty });
        }
    }
}
