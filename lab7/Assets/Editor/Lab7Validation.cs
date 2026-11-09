using System;
using System.Collections.Generic;
using System.Linq;
using Lab7;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Lab7.EditorTools
{
    /// <summary>
    /// Независимая проверка готового проекта: компоненты и значения сцен, физический прогон,
    /// импорт FBX, настройки сборки и чистая математика контроллера.
    /// </summary>
    public static class Lab7Validation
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
                EnsurePhysicsSimulationMode();
                CheckMotionMath();
                CheckTankImporter();
                CheckScenesAssets();
                CheckPart1();
                CheckPart1Physics();
                CheckPart2();
            }
            catch (Exception exception)
            {
                Results.Add(new Result { Area = "validation", Name = "exception", Ok = false, Detail = exception.ToString() });
            }
            finally
            {
                // Страховка: ручной режим симуляции не должен пережить прогон проверок.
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
                    string line = $"[LAB7][{(result.Ok ? "PASS" : "FAIL")}] {result.Area} | {result.Name} | {result.Detail}";
                    if (result.Ok)
                    {
                        Debug.Log(line);
                    }
                    else
                    {
                        Debug.LogError(line);
                    }
                }

                Debug.Log($"[LAB7][SUMMARY] passed={passed} failed={failed} total={Results.Count}");
            }

            return failed == 0;
        }

        // ------------------------------------------------------------------ math

        private static void CheckMotionMath()
        {
            Check("motion", "WASD forward at yaw 0", Close(FirstPersonMotion.PlanarDirection(0f, new Vector2(0f, 1f)), Vector3.forward),
                "expected +Z");
            Check("motion", "WASD forward at yaw 90", Close(FirstPersonMotion.PlanarDirection(90f, new Vector2(0f, 1f)), Vector3.right),
                "expected +X");
            Check("motion", "Diagonal normalized", Mathf.Abs(FirstPersonMotion.PlanarDirection(0f, new Vector2(1f, 1f)).magnitude - 1f) < 0.001f,
                "diagonal speed must equal straight speed");
            Check("motion", "Pitch clamp up", Mathf.Approximately(FirstPersonMotion.ClampPitch(120f, 85f), 85f), "clamped to 85");
            Check("motion", "Pitch clamp down", Mathf.Approximately(FirstPersonMotion.ClampPitch(-120f, 85f), -85f), "clamped to -85");
            Check("motion", "Jump velocity positive", FirstPersonMotion.JumpVelocity(1.1f, -19.62f) > 0f,
                "sqrt(2*g*h)");
        }

        // ------------------------------------------------------------------- FBX

        private static void CheckTankImporter()
        {
            var importer = AssetImporter.GetAtPath(Lab7Paths.TankFbx) as ModelImporter;
            Check("fbx", "ModelImporter exists", importer != null, Lab7Paths.TankFbx);
            if (importer == null)
            {
                return;
            }

            Check("fbx", "Generate Colliders enabled", importer.addCollider, "ModelImporter.addCollider");
            Check("fbx", "Scale Factor non-zero", Mathf.Abs(importer.globalScale) > 0.0001f,
                "globalScale=" + importer.globalScale);
            Check("fbx", "Materials imported as URP remaps", importer.materialImportMode == ModelImporterMaterialImportMode.ImportStandard,
                importer.materialImportMode.ToString());
            var camo = AssetDatabase.LoadAssetAtPath<Texture2D>(Lab7Paths.TankCamo);
            Check("fbx", "Camo texture imported", camo != null, Lab7Paths.TankCamo);
        }

        private static void CheckScenesAssets()
        {
            Check("assets", "Part_1 scene file", AssetDatabase.LoadAssetAtPath<SceneAsset>(Lab7Paths.Part1Scene) != null, Lab7Paths.Part1Scene);
            Check("assets", "Part_2 scene file", AssetDatabase.LoadAssetAtPath<SceneAsset>(Lab7Paths.Part2Scene) != null, Lab7Paths.Part2Scene);
            Check("assets", "TerrainData asset", AssetDatabase.LoadAssetAtPath<TerrainData>(Lab7Paths.TerrainDataAsset) != null, Lab7Paths.TerrainDataAsset);
            Check("assets", "Skybox material", AssetDatabase.LoadAssetAtPath<Material>(Lab7Paths.Material("M_Skybox_Lab7")) != null,
                Lab7Paths.Material("M_Skybox_Lab7"));

            var bouncy = AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(Lab7Paths.PhysicsMaterial("PM_Bouncy"));
            Check("assets", "PhysicsMaterial Bouncy=1", bouncy != null && Mathf.Approximately(bouncy.bounciness, 1f),
                bouncy == null ? "missing" : "bounciness=" + bouncy.bounciness);
            var zero = AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(Lab7Paths.PhysicsMaterial("PM_ZeroFriction"));
            Check("assets", "PhysicsMaterial zero friction",
                zero != null && Mathf.Approximately(zero.staticFriction, 0f) && Mathf.Approximately(zero.dynamicFriction, 0f),
                zero == null ? "missing" : "static=" + zero.staticFriction + " dynamic=" + zero.dynamicFriction);

            string[] scenes = EditorBuildSettings.scenes.Select(s => s.path).ToArray();
            Check("build", "Build settings contain both scenes",
                scenes.Contains(Lab7Paths.Part1Scene) && scenes.Contains(Lab7Paths.Part2Scene),
                string.Join(", ", scenes));
            Check("build", "Both scenes enabled", EditorBuildSettings.scenes.All(s => s.enabled), "enabled flags");
        }

        // ---------------------------------------------------------------- Part_1

        private static void CheckPart1()
        {
            Scene scene = EditorSceneManager.OpenScene(Lab7Paths.Part1Scene, OpenSceneMode.Single);

            GameObject floor = Find("Part1_Floor");
            Check("part1", "Floor exists", floor != null && floor.GetComponent<Collider>() != null, "Part1_Floor with collider");

            GameObject dropCube = Find("Stand1_RigidbodyCube");
            Check("part1", "Drop cube has Rigidbody + gravity", HasGravity(dropCube), DescribeBody(dropCube));
            GameObject dropSphere = Find("Stand2_RigidbodySphere");
            Check("part1", "Drop sphere has Rigidbody + gravity", HasGravity(dropSphere), DescribeBody(dropSphere));

            GameObject bouncySphere = Find("Stand3_BouncySphere");
            Check("part1", "Bouncy sphere uses Bouncy material", UsesMaterial(bouncySphere, "PM_Bouncy"), "Stand3_BouncySphere");
            Check("part1", "Bouncy platform uses Bouncy material", UsesMaterial(Find("Stand3_Platform"), "PM_Bouncy"), "Stand3_Platform");

            GameObject ramp = Find("Stand4_SlopeRamp");
            Check("part1", "Slope is inclined", ramp != null && Mathf.Abs(Mathf.DeltaAngle(0f, ramp.transform.eulerAngles.x)) > 10f,
                ramp == null ? "missing" : "rotX=" + ramp.transform.eulerAngles.x);
            Check("part1", "Slope uses Zero Friction", UsesMaterial(ramp, "PM_ZeroFriction"), "Stand4_SlopeRamp");
            Check("part1", "Slider sphere uses Zero Friction", UsesMaterial(Find("Stand4_SliderSphere"), "PM_ZeroFriction"),
                "Stand4_SliderSphere");

            GameObject expanded = Find("Stand5_SmallCubeMesh");
            var expandedCollider = expanded == null ? null : expanded.GetComponent<BoxCollider>();
            Check("part1", "Expanded BoxCollider", expandedCollider != null &&
                expandedCollider.size.x > 2f && expandedCollider.size.z > 2f &&
                expandedCollider.size.x > expanded.transform.localScale.x * 1.5f,
                expandedCollider == null ? "missing" : "size=" + expandedCollider.size);
            Check("part1", "Sphere above expanded collider has Rigidbody", HasGravity(Find("Stand5_SphereOnExpandedCollider")),
                DescribeBody(Find("Stand5_SphereOnExpandedCollider")));

            GameObject hidden = Find("Stand6_InvisibleColliderBlock");
            var hiddenRenderer = hidden == null ? null : hidden.GetComponent<MeshRenderer>();
            var hiddenCollider = hidden == null ? null : hidden.GetComponent<Collider>();
            Check("part1", "Hidden stand renderer disabled", hiddenRenderer != null && !hiddenRenderer.enabled, "MeshRenderer.enabled=false");
            Check("part1", "Hidden stand collider enabled", hiddenCollider != null && hiddenCollider.enabled, "Collider.enabled=true");
            Check("part1", "Probe above hidden collider has Rigidbody", HasGravity(Find("Stand6_ProbeCube")), DescribeBody(Find("Stand6_ProbeCube")));

            Check("part1", "Visible URP materials assigned", CheckVisibleMaterials(scene), "shader + _BaseMap");
            Check("part1", "Camera present", Object.FindObjectsByType<Camera>().Length == 1, "one camera");
            Check("part1", "Directional light present", Object.FindObjectsByType<Light>().Any(l => l.type == LightType.Directional),
                "directional light");
            Check("part1", "Scene saved on disk", scene.isDirty == false && System.IO.File.Exists(Lab7Paths.Part1Scene), Lab7Paths.Part1Scene);
        }

        private static bool CheckVisibleMaterials(Scene scene)
        {
            var renderers = scene.GetRootGameObjects()
                .SelectMany(g => g.GetComponentsInChildren<MeshRenderer>(true))
                .Where(r => r.enabled)
                .ToList();
            if (renderers.Count < 6)
            {
                return false;
            }

            return renderers.All(r =>
            {
                Material material = r.sharedMaterial;
                if (material == null || material.shader == null)
                {
                    return false;
                }

                if (material.shader.name == "GUI/Text Shader" || material.name.StartsWith("Font"))
                {
                    return true;
                }

                if (!material.shader.name.StartsWith("Universal Render Pipeline", StringComparison.Ordinal))
                {
                    return false;
                }

                return material.HasProperty("_BaseMap") && material.GetTexture("_BaseMap") != null;
            });
        }

        // ------------------------------------------------------- Part_1 physics

        /// <summary>
        /// Физика должна оставаться в автоматическом режиме. Если предыдущий прогон оставил
        /// SimulationMode.Script (это значение пишется в ProjectSettings/DynamicsManager.asset),
        /// Play-режим перестаёт считать физику и объекты «висят» в воздухе. Поэтому режим
        /// принудительно возвращается к FixedUpdate и сохраняется на диск.
        /// </summary>
        private static void EnsurePhysicsSimulationMode()
        {
            if (Physics.simulationMode != SimulationMode.Script)
            {
                return;
            }

            Physics.simulationMode = SimulationMode.FixedUpdate;
            PersistSimulationMode(SimulationMode.FixedUpdate);
            Debug.LogWarning("[Lab7] Project physics simulation mode was left as Script — restored to FixedUpdate.");
        }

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

        private static void CheckPart1Physics()
        {
            EditorSceneManager.OpenScene(Lab7Paths.Part1Scene, OpenSceneMode.Single);
            SimulationMode previous = Physics.simulationMode;
            Physics.simulationMode = SimulationMode.Script;
            Physics.SyncTransforms();

            Rigidbody dropCube = Body("Stand1_RigidbodyCube");
            Rigidbody dropSphere = Body("Stand2_RigidbodySphere");
            Rigidbody bouncySphere = Body("Stand3_BouncySphere");
            Rigidbody slider = Body("Stand4_SliderSphere");
            Rigidbody expandedSphere = Body("Stand5_SphereOnExpandedCollider");
            Rigidbody probe = Body("Stand6_ProbeCube");
            if (dropCube == null || dropSphere == null || bouncySphere == null || slider == null || expandedSphere == null || probe == null)
            {
                Check("physics", "All six test bodies present", false, "one or more rigidbodies missing");
                RestoreSimulationMode(previous);
                return;
            }

            foreach (Rigidbody body in new[] { dropCube, dropSphere, bouncySphere, slider, expandedSphere, probe })
            {
                body.WakeUp();
            }

            float cubeStartY = dropCube.position.y;
            float sphereStartY = dropSphere.position.y;
            Vector3 sliderStart = slider.position;
            float maxBounceVelocity = 0f;
            float maxSliderDistance = 0f;

            const float dt = 1f / 60f;
            for (int step = 0; step < 300; step++)
            {
                Physics.Simulate(dt);
                if (bouncySphere.linearVelocity.y > maxBounceVelocity)
                {
                    maxBounceVelocity = bouncySphere.linearVelocity.y;
                }

                float travelled = Vector3.Distance(slider.position, sliderStart);
                if (travelled > maxSliderDistance)
                {
                    maxSliderDistance = travelled;
                }
            }

            RestoreSimulationMode(previous);

            Check("physics", "Project physics simulation mode stays automatic",
                Physics.simulationMode != SimulationMode.Script, $"mode={Physics.simulationMode}");
            Check("physics", "Cube falls under gravity", dropCube.position.y < cubeStartY - 1f,
                $"startY={cubeStartY:F2} endY={dropCube.position.y:F2}");
            Check("physics", "Sphere falls under gravity", dropSphere.position.y < sphereStartY - 1f,
                $"startY={sphereStartY:F2} endY={dropSphere.position.y:F2}");
            Check("physics", "Bouncy sphere rebounds", maxBounceVelocity > 1f, $"maxUpVelocity={maxBounceVelocity:F2}");
            Check("physics", "Zero-friction slider moves down slope", maxSliderDistance > 0.5f,
                $"travelled={maxSliderDistance:F2}");
            Check("physics", "Sphere rests above expanded collider", expandedSphere.position.y > 1.25f,
                $"y={expandedSphere.position.y:F2} (mesh top = 0.8)");
            Check("physics", "Probe rests above invisible collider", probe.position.y > 1.9f,
                $"y={probe.position.y:F2} (collider top = 2.0)");
            Check("physics", "Cube stopped by platform", Mathf.Abs(dropCube.linearVelocity.y) < 1f,
                $"vy={dropCube.linearVelocity.y:F2}");
        }

        // ---------------------------------------------------------------- Part_2

        private static int DetailDensityAt(TerrainData data, float worldX, float worldZ)
        {
            int x = Mathf.Clamp(Mathf.FloorToInt(worldX / data.size.x * data.detailWidth), 0, data.detailWidth - 1);
            int y = Mathf.Clamp(Mathf.FloorToInt(worldZ / data.size.z * data.detailHeight), 0, data.detailHeight - 1);
            return data.GetDetailLayer(x, y, 1, 1, 0)[0, 0];
        }

        private static void CheckPart2()
        {
            Scene scene = EditorSceneManager.OpenScene(Lab7Paths.Part2Scene, OpenSceneMode.Single);

            var terrain = Object.FindAnyObjectByType<Terrain>();
            Check("part2", "Terrain exists", terrain != null, "scene object");
            if (terrain == null)
            {
                return;
            }

            TerrainData data = terrain.terrainData;
            Check("part2", "Terrain size 100 x 100",
                Mathf.Approximately(data.size.x, 100f) && Mathf.Approximately(data.size.z, 100f), data.size.ToString());
            Check("part2", "Heightmap resolution", data.heightmapResolution >= 129, "res=" + data.heightmapResolution);

            float[,] heights = data.GetHeights(0, 0, data.heightmapResolution, data.heightmapResolution);
            float min = float.MaxValue;
            float max = float.MinValue;
            foreach (float h in heights)
            {
                min = Mathf.Min(min, h);
                max = Mathf.Max(max, h);
            }

            Check("part2", "Heightmap has hills and plateau", max - min > 0.3f, $"relief={max - min:F3}");

            var collider = terrain.GetComponent<TerrainCollider>();
            Check("part2", "TerrainCollider enabled", collider != null && collider.enabled, "TerrainCollider");

            Check("part2", "Terrain layers >= 2", data.terrainLayers.Length >= 2 &&
                data.terrainLayers.All(l => l != null && l.diffuseTexture != null),
                "layers=" + data.terrainLayers.Length);

            float[,,] splat = data.GetAlphamaps(0, 0, data.alphamapWidth, data.alphamapHeight);
            float secondLayerMax = 0f;
            int secondLayerPixels = 0;
            for (int y = 0; y < splat.GetLength(0); y++)
            {
                for (int x = 0; x < splat.GetLength(1); x++)
                {
                    float weight = splat[y, x, 1];
                    if (weight > 0.05f)
                    {
                        secondLayerPixels++;
                    }

                    if (weight > secondLayerMax)
                    {
                        secondLayerMax = weight;
                    }
                }
            }

            Check("part2", "Second terrain layer painted", secondLayerPixels > 100 && secondLayerMax > 0.5f,
                $"pixels={secondLayerPixels} max={secondLayerMax:F2}");

            Check("part2", "Grass detail prototype", data.detailPrototypes.Length >= 1 &&
                data.detailPrototypes[0].prototypeTexture != null, "detail prototype texture");
            int[,] detail = data.GetDetailLayer(0, 0, data.detailWidth, data.detailHeight, 0);
            int detailInstances = 0;
            foreach (int value in detail)
            {
                detailInstances += value;
            }

            Check("part2", "Grass detail instances", detailInstances > 500, "instances=" + detailInstances);

            int spawnGrass = DetailDensityAt(data, 50f, 40f);
            Check("part2", "Grass under player spawn", spawnGrass > 0, $"density={spawnGrass} at (50, 40)");
            int centreGrass = DetailDensityAt(data, 50f, 50f);
            Check("part2", "Grass on terrain centre", centreGrass > 0, $"density={centreGrass} at (50, 50)");

            Check("part2", "Tree prototype", data.treePrototypes.Length >= 1 &&
                data.treePrototypes.Any(p => p != null && p.prefab != null), "prefab prototype");
            Check("part2", "Tree instances", data.treeInstanceCount > 0, "trees=" + data.treeInstanceCount);

            Material skybox = RenderSettings.skybox;
            Check("part2", "Skybox material is 6 Sided", skybox != null && skybox.shader != null &&
                skybox.shader.name == "Skybox/6 Sided", skybox == null ? "missing" : skybox.shader.name);
            string[] faces = { "_FrontTex", "_BackTex", "_LeftTex", "_RightTex", "_UpTex", "_DownTex" };
            int assignedFaces = skybox == null ? 0 : faces.Count(face => skybox.HasProperty(face) && skybox.GetTexture(face) != null);
            Check("part2", "Skybox has 6 textured faces", assignedFaces == 6, "faces=" + assignedFaces);

            GameObject player = Find("Player");
            var controller = player == null ? null : player.GetComponent<CharacterController>();
            var fps = player == null ? null : player.GetComponent<FirstPersonController>();
            Check("part2", "Player CharacterController", controller != null && controller.height > 1.5f,
                controller == null ? "missing" : "height=" + controller.height);
            Check("part2", "FPS controller component", fps != null && fps.cameraPivot != null, "FirstPersonController with camera pivot");
            Camera camera = Object.FindAnyObjectByType<Camera>();
            Check("part2", "Player camera", camera != null && camera.CompareTag("MainCamera") &&
                camera.transform.parent != null && camera.transform.parent.name == "CameraPivot", "MainCamera under CameraPivot");

            float playerGround = terrain.SampleHeight(player == null ? Vector3.zero : player.transform.position) + terrain.transform.position.y;
            Check("part2", "Player stands on terrain", player != null && player.transform.position.y >= playerGround - 0.3f,
                player == null ? "missing" : $"playerY={player.transform.position.y:F2} ground={playerGround:F2}");

            GameObject tank = Find("Tank");
            Check("part2", "Tank instance exists", tank != null, "Tank");
            if (tank != null)
            {
                Renderer[] renderers = tank.GetComponentsInChildren<Renderer>();
                Collider[] colliders = tank.GetComponentsInChildren<Collider>();
                int urpMaterials = renderers.Count(r => r.sharedMaterial != null && r.sharedMaterial.shader != null &&
                    r.sharedMaterial.shader.name.StartsWith("Universal Render Pipeline", StringComparison.Ordinal));
                int camoRenderers = renderers.Count(r => r.sharedMaterial != null &&
                    r.sharedMaterial.HasProperty("_BaseMap") && r.sharedMaterial.GetTexture("_BaseMap") != null &&
                    r.sharedMaterial.GetTexture("_BaseMap").name.StartsWith("tank_camo", StringComparison.OrdinalIgnoreCase));

                Check("part2", "Tank renderers", renderers.Length > 0, "renderers=" + renderers.Length);
                Check("part2", "Tank colliders generated", colliders.Length > 0, "colliders=" + colliders.Length);
                Check("part2", "Tank materials are URP", urpMaterials == renderers.Length,
                    $"urp={urpMaterials}/{renderers.Length}");
                Check("part2", "Tank camo material assigned", camoRenderers > 0, "camo renderers=" + camoRenderers);

                Bounds bounds = MeshBounds(tank.transform);

                float tankGround = terrain.SampleHeight(tank.transform.position) + terrain.transform.position.y;
                Check("part2", "Tank sits on terrain", Mathf.Abs(bounds.min.y - tankGround) < 0.75f,
                    $"boundsMinY={bounds.min.y:F2} ground={tankGround:F2} size={bounds.size}");

                var importer = AssetImporter.GetAtPath(Lab7Paths.TankFbx) as ModelImporter;
                Check("part2", "Tank scene scale non-zero", Mathf.Abs(tank.transform.localScale.x) > 0f,
                    "scale=" + tank.transform.localScale);
                Check("part2", "Tank import Generate Colliders", importer != null && importer.addCollider, "addCollider");
            }

            Check("part2", "Route markers", Find("Route_Start") != null && Find("Route_Mid") != null && Find("Route_Tank") != null,
                "Route_Start / Route_Mid / Route_Tank");
            Check("part2", "Scene saved on disk", scene.isDirty == false && System.IO.File.Exists(Lab7Paths.Part2Scene), Lab7Paths.Part2Scene);
        }

        // ---------------------------------------------------------------- helpers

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

        private static Rigidbody Body(string name)
        {
            GameObject gameObject = Find(name);
            return gameObject == null ? null : gameObject.GetComponent<Rigidbody>();
        }

        private static bool HasGravity(GameObject gameObject)
        {
            var body = gameObject == null ? null : gameObject.GetComponent<Rigidbody>();
            return body != null && body.useGravity;
        }

        private static string DescribeBody(GameObject gameObject)
        {
            var body = gameObject == null ? null : gameObject.GetComponent<Rigidbody>();
            return body == null ? "missing Rigidbody" : $"mass={body.mass} useGravity={body.useGravity}";
        }

        private static bool UsesMaterial(GameObject gameObject, string physicsMaterialName)
        {
            var collider = gameObject == null ? null : gameObject.GetComponent<Collider>();
            if (collider == null || collider.sharedMaterial == null)
            {
                return false;
            }

            return collider.sharedMaterial.name.StartsWith(physicsMaterialName, StringComparison.Ordinal);
        }

        private static bool Close(Vector3 a, Vector3 b)
        {
            return Vector3.Distance(a, b) < 0.001f;
        }

        private static Bounds MeshBounds(Transform root)
        {
            var bounds = new Bounds(root.position, Vector3.zero);
            bool hasBounds = false;
            foreach (MeshFilter filter in root.GetComponentsInChildren<MeshFilter>())
            {
                if (filter.sharedMesh == null)
                {
                    continue;
                }

                Bounds local = filter.sharedMesh.bounds;
                for (int corner = 0; corner < 8; corner++)
                {
                    var point = new Vector3(
                        (corner & 1) == 0 ? local.min.x : local.max.x,
                        (corner & 2) == 0 ? local.min.y : local.max.y,
                        (corner & 4) == 0 ? local.min.z : local.max.z);
                    Vector3 world = filter.transform.TransformPoint(point);
                    if (!hasBounds)
                    {
                        bounds = new Bounds(world, Vector3.zero);
                        hasBounds = true;
                    }
                    else
                    {
                        bounds.Encapsulate(world);
                    }
                }
            }

            return bounds;
        }


        private static void Check(string area, string name, bool ok, string detail)
        {
            Results.Add(new Result { Area = area, Name = name, Ok = ok, Detail = detail ?? string.Empty });
        }
    }
}
