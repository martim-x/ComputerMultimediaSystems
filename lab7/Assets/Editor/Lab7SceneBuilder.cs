using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using Lab7;

namespace Lab7.EditorTools
{
    /// <summary>
    /// Создаёт и сериализует две сцены лабораторной исключительно через Editor API.
    /// Ни один .unity/.asset файл не пишется вручную.
    /// </summary>
    internal static class Lab7SceneBuilder
    {
        private const int HeightmapResolution = 513;
        private const float TerrainSize = 100f;
        private const float TerrainHeight = 16f;

        // ------------------------------------------------------------------ Part 1

        public static void BuildPart1()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            ConfigureEnvironment();

            var floor = Primitive(PrimitiveType.Plane, "Part1_Floor", null, new Vector3(0f, 0f, 0f),
                new Vector3(6f, 1f, 6f), Material("M_FloorGround"));

            GameObject stands = Group("Stands", Vector3.zero, null);
            Camera camera = Camera("Camera_Part1", new Vector3(0f, 11f, -24f), new Vector3(0f, 1.6f, 0f), 52f);
            DirectionalLight();

            BuildStand1(stands.transform, camera);
            BuildStand2(stands.transform, camera);
            BuildStand3(stands.transform, camera);
            BuildStand4(stands.transform, camera);
            BuildStand5(stands.transform, camera);
            BuildStand6(stands.transform, camera);

            Save(scene, Lab7Paths.Part1Scene);
        }

        private static void BuildStand1(Transform floor, Camera camera)
        {
            GameObject root = Group("Stand1_DropCube", new Vector3(-12f, 0f, 0f), floor);
            Primitive(PrimitiveType.Cube, "Stand1_Platform", root.transform, new Vector3(0f, 0.4f, 0f),
                new Vector3(4f, 0.8f, 4f), Material("M_Concrete"));

            GameObject cube = Primitive(PrimitiveType.Cube, "Stand1_RigidbodyCube", root.transform,
                new Vector3(0f, 4.6f, 0f), Vector3.one, Material("M_MetalRed"));
            Rigidbody body = cube.AddComponent<Rigidbody>();
            body.mass = 1f;
            body.useGravity = true;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

            Label("Stand1_DropCube\nRigidbody + Use Gravity", new Vector3(0f, 2.6f, -3.2f), root.transform, camera);
        }

        private static void BuildStand2(Transform floor, Camera camera)
        {
            GameObject root = Group("Stand2_DropSphere", new Vector3(-7.2f, 0f, 0f), floor);
            Primitive(PrimitiveType.Cube, "Stand2_Platform", root.transform, new Vector3(0f, 0.4f, 0f),
                new Vector3(4f, 0.8f, 4f), Material("M_Concrete"));

            GameObject sphere = Primitive(PrimitiveType.Sphere, "Stand2_RigidbodySphere", root.transform,
                new Vector3(0f, 4.6f, 0f), Vector3.one, Material("M_MetalBlue"));
            Rigidbody body = sphere.AddComponent<Rigidbody>();
            body.mass = 1f;
            body.useGravity = true;

            Label("Stand2_DropSphere\nRigidbody + Use Gravity", new Vector3(0f, 2.6f, -3.2f), root.transform, camera);
        }

        private static void BuildStand3(Transform floor, Camera camera)
        {
            GameObject root = Group("Stand3_Bouncy", new Vector3(-2.4f, 0f, 0f), floor);
            GameObject platform = Primitive(PrimitiveType.Cube, "Stand3_Platform", root.transform,
                new Vector3(0f, 0.4f, 0f), new Vector3(4f, 0.8f, 4f), Material("M_Concrete"));
            platform.GetComponent<Collider>().sharedMaterial = PhysicsMaterial("PM_Bouncy");

            GameObject sphere = Primitive(PrimitiveType.Sphere, "Stand3_BouncySphere", root.transform,
                new Vector3(0f, 4.6f, 0f), Vector3.one, Material("M_RubberOrange"));
            sphere.GetComponent<Collider>().sharedMaterial = PhysicsMaterial("PM_Bouncy");
            Rigidbody body = sphere.AddComponent<Rigidbody>();
            body.mass = 1f;
            body.useGravity = true;

            Label("Stand3_Bouncy\nPhysics Material: Bounciness = 1", new Vector3(0f, 2.6f, -3.2f), root.transform, camera);
        }

        private static void BuildStand4(Transform floor, Camera camera)
        {
            GameObject root = Group("Stand4_ZeroFrictionSlope", new Vector3(2.4f, 0f, 0f), floor);
            Primitive(PrimitiveType.Cube, "Stand4_Base", root.transform, new Vector3(0f, 0.4f, 0f),
                new Vector3(4f, 0.8f, 4f), Material("M_Concrete"));

            GameObject ramp = Primitive(PrimitiveType.Cube, "Stand4_SlopeRamp", root.transform,
                new Vector3(0f, 0.95f, 0f), new Vector3(3.4f, 0.3f, 5.2f), Material("M_MetalGray"));
            ramp.transform.localRotation = Quaternion.Euler(20f, 0f, 0f);
            ramp.GetComponent<Collider>().sharedMaterial = PhysicsMaterial("PM_ZeroFriction");

            Vector3 spherePosition = ramp.transform.TransformPoint(new Vector3(0f, 0.8f, -1.9f));
            GameObject sphere = Primitive(PrimitiveType.Sphere, "Stand4_SliderSphere", root.transform,
                spherePosition, Vector3.one, Material("M_MetalBlue"));
            sphere.GetComponent<Collider>().sharedMaterial = PhysicsMaterial("PM_ZeroFriction");
            Rigidbody body = sphere.AddComponent<Rigidbody>();
            body.mass = 1f;
            body.useGravity = true;

            Label("Stand4_ZeroFrictionSlope\nStatic = Dynamic = 0, наклон 20°",
                new Vector3(0f, 2.6f, -3.2f), root.transform, camera);
        }

        private static void BuildStand5(Transform floor, Camera camera)
        {
            GameObject root = Group("Stand5_ExpandedCollider", new Vector3(7.2f, 0f, 0f), floor);
            GameObject cube = Primitive(PrimitiveType.Cube, "Stand5_SmallCubeMesh", root.transform,
                new Vector3(0f, 0.4f, 0f), new Vector3(0.8f, 0.8f, 0.8f), Material("M_Concrete"));
            var box = cube.GetComponent<BoxCollider>();
            box.size = new Vector3(4f, 1.2f, 4f);
            box.center = new Vector3(0f, 0.2f, 0f);

            GameObject sphere = Primitive(PrimitiveType.Sphere, "Stand5_SphereOnExpandedCollider", root.transform,
                new Vector3(0f, 5f, 1.1f), Vector3.one, Material("M_RubberOrange"));
            Rigidbody body = sphere.AddComponent<Rigidbody>();
            body.mass = 1f;
            body.useGravity = true;

            Label("Stand5_ExpandedCollider\nBox Collider 4 × 1.2 × 4", new Vector3(0f, 2.6f, -3.2f), root.transform, camera);
        }

        private static void BuildStand6(Transform floor, Camera camera)
        {
            GameObject root = Group("Stand6_HiddenCollider", new Vector3(12f, 0f, 0f), floor);
            GameObject block = Primitive(PrimitiveType.Cube, "Stand6_InvisibleColliderBlock", root.transform,
                new Vector3(0f, 1f, 0f), new Vector3(3f, 2f, 3f), Material("M_Concrete"));
            block.GetComponent<MeshRenderer>().enabled = false;

            GameObject probe = Primitive(PrimitiveType.Cube, "Stand6_ProbeCube", root.transform,
                new Vector3(0f, 5f, 0f), new Vector3(0.8f, 0.8f, 0.8f), Material("M_MetalBlue"));
            Rigidbody body = probe.AddComponent<Rigidbody>();
            body.mass = 1f;
            body.useGravity = true;

            Label("Stand6_HiddenCollider\nMesh Renderer выключен, Collider включён",
                new Vector3(0f, 3.2f, -3.2f), root.transform, camera);
        }

        // ------------------------------------------------------------------ Part 2

        public static void BuildPart2()
        {
            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            ConfigureEnvironment();

            TerrainData data = BuildTerrainData();
            GameObject terrainObject = Terrain.CreateTerrainGameObject(data);
            terrainObject.name = "Terrain";
            terrainObject.transform.position = Vector3.zero;
            var terrain = terrainObject.GetComponent<Terrain>();
            terrain.materialTemplate = Material("M_Terrain_Lab7");
            terrain.drawInstanced = true;
            terrain.heightmapPixelError = 3f;
            terrain.detailObjectDistance = 140f;
            terrain.detailObjectDensity = 1f;
            terrain.treeDistance = 5000f;
            terrain.treeBillboardDistance = 250f;

            Camera camera = null;
            GameObject player = BuildPlayer(terrain, out camera);
            DirectionalLight();

            GameObject tank = PlaceTank(terrain);
            Vector3 tankView = tank.transform.position + new Vector3(-7f, 0f, -7f);
            tankView.y = terrain.SampleHeight(tankView) + terrain.transform.position.y;

            Transform markers = Group("Route_Markers", Vector3.zero, null).transform;
            CreateMarker("Route_Start", player.transform.position, markers);
            CreateMarker("Route_Mid", new Vector3(58f, SampleTerrainHeight(terrain, 58f, 46f) + 0.2f, 46f), markers);
            CreateMarker("Route_Tank", tankView, markers);

            Debug.Log("[Lab7] Part_2 terrain size = " + data.size + ", layers = " + data.terrainLayers.Length
                      + ", trees = " + data.treeInstanceCount + ", details = " + data.detailPrototypes.Length);

            Save(scene, Lab7Paths.Part2Scene);
        }

        private static TerrainData BuildTerrainData()
        {
            AssetDatabase.DeleteAsset(Lab7Paths.TerrainDataAsset);
            var data = new TerrainData
            {
                heightmapResolution = HeightmapResolution,
                size = new Vector3(TerrainSize, TerrainHeight, TerrainSize),
                alphamapResolution = 256,
                baseMapResolution = 1024
            };

            var heights = new float[HeightmapResolution, HeightmapResolution];
            for (int y = 0; y < HeightmapResolution; y++)
            {
                for (int x = 0; x < HeightmapResolution; x++)
                {
                    heights[y, x] = HeightAt((float)x / (HeightmapResolution - 1), (float)y / (HeightmapResolution - 1));
                }
            }

            data.SetHeights(0, 0, heights);
            data.SetDetailResolution(128, 8);
            AssetDatabase.CreateAsset(data, Lab7Paths.TerrainDataAsset);

            var layers = new[]
            {
                AssetDatabase.LoadAssetAtPath<TerrainLayer>(Lab7Paths.Terrain + "/TL_Ground.terrainlayer"),
                AssetDatabase.LoadAssetAtPath<TerrainLayer>(Lab7Paths.Terrain + "/TL_Grass.terrainlayer"),
                AssetDatabase.LoadAssetAtPath<TerrainLayer>(Lab7Paths.Terrain + "/TL_Rock.terrainlayer")
            };
            foreach (TerrainLayer layer in layers)
            {
                if (layer == null)
                {
                    throw new InvalidOperationException("Не найден TerrainLayer в Assets/Terrain");
                }
            }

            data.terrainLayers = layers;
            PaintSplatmap(data);

            data.detailPrototypes = new[]
            {
                new DetailPrototype
                {
                    prototypeTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(Lab7Paths.Texture("grass_blade")),
                    usePrototypeMesh = false,
                    renderMode = DetailRenderMode.GrassBillboard,
                    minWidth = 0.7f,
                    maxWidth = 1.3f,
                    minHeight = 0.8f,
                    maxHeight = 1.6f,
                    noiseSpread = 0.4f,
                    healthyColor = new Color(0.55f, 0.72f, 0.32f),
                    dryColor = new Color(0.62f, 0.60f, 0.28f)
                }
            };
            PaintDetails(data);

            var treePrefab = AssetDatabase.LoadAssetAtPath<GameObject>(Lab7Paths.TreePrefab);
            if (treePrefab == null)
            {
                throw new InvalidOperationException("Не найден prefab дерева: " + Lab7Paths.TreePrefab);
            }

            data.treePrototypes = new[] { new TreePrototype { prefab = treePrefab, bendFactor = 0.2f } };
            data.treeInstances = BuildTreeInstances(data);
            data.RefreshPrototypes();

            EditorUtility.SetDirty(data);
            AssetDatabase.SaveAssets();
            return data;
        }

        private static float HeightAt(float u, float v)
        {
            float cx = u * 2f - 1f;
            float cz = v * 2f - 1f;
            float distance = Mathf.Sqrt(cx * cx + cz * cz);
            float noise = Lab7AssetFactory.Fbm(u * 9f, v * 9f, 9, 5, 501);
            float ring = Mathf.SmoothStep(0.52f, 1.02f, distance);
            float height = 0.11f + noise * 0.035f + ring * (0.44f + noise * 0.26f);
            if (distance < 0.38f)
            {
                height = Mathf.Lerp(0.095f, height, Mathf.SmoothStep(0.12f, 0.38f, distance));
            }

            return Mathf.Clamp01(height);
        }

        private static void PaintSplatmap(TerrainData data)
        {
            int resolution = data.alphamapResolution;
            var splat = new float[resolution, resolution, 3];
            for (int y = 0; y < resolution; y++)
            {
                for (int x = 0; x < resolution; x++)
                {
                    float u = (x + 0.5f) / resolution;
                    float v = (y + 0.5f) / resolution;
                    float height = data.GetInterpolatedHeight(u * TerrainSize, v * TerrainSize) / TerrainHeight;
                    float slope = data.GetSteepness(u, v) / 90f;
                    float patch = Lab7AssetFactory.Fbm(u * 6f, v * 6f, 6, 4, 601);
                    float grass = Mathf.Clamp01((patch - 0.42f) * 7f) * Mathf.Clamp01(1f - slope * 1.6f);
                    float rock = Mathf.Clamp01((height - 0.55f) * 3f + slope * 1.4f);
                    grass = Mathf.Clamp01(grass - rock);
                    float ground = Mathf.Clamp01(1f - grass - rock);
                    splat[y, x, 0] = ground;
                    splat[y, x, 1] = grass;
                    splat[y, x, 2] = rock;
                }
            }

            data.SetAlphamaps(0, 0, splat);
        }

        private static void PaintDetails(TerrainData data)
        {
            int width = data.detailWidth;
            int height = data.detailHeight;
            var detail = new int[height, width];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    float u = (x + 0.5f) / width;
                    float v = (y + 0.5f) / height;
                    float distance = Vector2.Distance(new Vector2(u, v), new Vector2(0.5f, 0.5f));
                    float noise = Lab7AssetFactory.Fbm(u * 14f, v * 14f, 14, 3, 701);
                    // Трава по всей чаше плато, включая точку появления игрока: центр больше не пустой.
                    bool grassy = distance < 0.47f && noise > 0.34f;
                    detail[y, x] = grassy ? (noise > 0.55f ? 9 : 5) : 0;
                }
            }

            data.SetDetailLayer(0, 0, 0, detail);
        }

        private static TreeInstance[] BuildTreeInstances(TerrainData data)
        {
            var instances = new List<TreeInstance>();
            var random = new System.Random(20261102);
            int attempts = 0;
            while (instances.Count < 80 && attempts < 2000)
            {
                attempts++;
                float angle = (float)(random.NextDouble() * Math.PI * 2.0);
                float radius = Mathf.Lerp(0.16f, 0.47f, (float)random.NextDouble());
                float u = 0.5f + Mathf.Cos(angle) * radius;
                float v = 0.5f + Mathf.Sin(angle) * radius;
                if (u < 0.06f || u > 0.94f || v < 0.06f || v > 0.94f)
                {
                    continue;
                }

                Vector3 world = new Vector3(u * TerrainSize, 0f, v * TerrainSize);
                if (Vector3.Distance(world, new Vector3(62f, 0f, 62f)) < 11f)
                {
                    continue;
                }

                // не загораживаем точку старта игрока
                if (Vector3.Distance(world, new Vector3(50f, 0f, 40f)) < 7f)
                {
                    continue;
                }

                float slope = data.GetSteepness(u, v);
                if (slope > 32f)
                {
                    continue;
                }

                float normalizedHeight = data.GetInterpolatedHeight(u * TerrainSize, v * TerrainSize) / TerrainHeight;
                instances.Add(new TreeInstance
                {
                    position = new Vector3(u, normalizedHeight, v),
                    widthScale = Mathf.Lerp(0.8f, 1.35f, (float)random.NextDouble()),
                    heightScale = Mathf.Lerp(0.9f, 1.5f, (float)random.NextDouble()),
                    rotation = (float)(random.NextDouble() * Math.PI * 2.0),
                    prototypeIndex = 0,
                    color = Color.white,
                    lightmapColor = Color.white
                });
            }

            return instances.ToArray();
        }

        private static GameObject BuildPlayer(Terrain terrain, out Camera camera)
        {
            var player = new GameObject("Player");
            float ground = SampleTerrainHeight(terrain, 50f, 40f);
            player.transform.position = new Vector3(50f, ground + 0.2f, 40f);
            player.transform.rotation = Quaternion.Euler(0f, 0f, 0f);

            var controller = player.AddComponent<CharacterController>();
            controller.height = 1.8f;
            controller.radius = 0.35f;
            controller.center = new Vector3(0f, 0.95f, 0f);
            controller.slopeLimit = 50f;
            controller.stepOffset = 0.45f;
            controller.skinWidth = 0.05f;

            var pivot = new GameObject("CameraPivot");
            pivot.transform.SetParent(player.transform, false);
            pivot.transform.localPosition = new Vector3(0f, 1.65f, 0f);

            var cameraObject = new GameObject("MainCamera");
            cameraObject.tag = "MainCamera";
            cameraObject.transform.SetParent(pivot.transform, false);
            camera = cameraObject.AddComponent<Camera>();
            camera.fieldOfView = 70f;
            camera.nearClipPlane = 0.05f;
            camera.farClipPlane = 600f;
            camera.clearFlags = CameraClearFlags.Skybox;
            cameraObject.AddComponent<AudioListener>();

            var fps = player.AddComponent<FirstPersonController>();
            fps.cameraPivot = pivot.transform;
            fps.moveSpeed = 5f;
            fps.lookSensitivity = 2f;
            fps.jumpHeight = 1.1f;
            fps.gravity = -19.62f;
            fps.maxPitch = 85f;
            return player;
        }

        private static GameObject PlaceTank(Terrain terrain)
        {
            var asset = AssetDatabase.LoadAssetAtPath<GameObject>(Lab7Paths.TankFbx);
            if (asset == null)
            {
                throw new InvalidOperationException("Не найден FBX танка: " + Lab7Paths.TankFbx);
            }

            var tank = (GameObject)PrefabUtility.InstantiatePrefab(asset);
            tank.name = "Tank";
            tank.transform.position = new Vector3(62f, 0f, 62f);
            tank.transform.rotation = Quaternion.Euler(0f, 35f, 0f);
            tank.transform.localScale = Vector3.one * 1.15f;

            Physics.SyncTransforms();
            Bounds bounds = BoundsOf(tank.transform);
            float ground = SampleTerrainHeight(terrain, 62f, 62f);
            tank.transform.position += Vector3.up * (ground - bounds.min.y + 0.02f);

            Debug.Log($"[Lab7] Tank placed at {tank.transform.position}, bounds size = {BoundsOf(tank.transform).size}");
            return tank;
        }

        private static Bounds BoundsOf(Transform root)
        {
            MeshFilter[] filters = root.GetComponentsInChildren<MeshFilter>();
            bool hasBounds = false;
            Bounds bounds = new Bounds(root.position, Vector3.zero);
            foreach (MeshFilter filter in filters)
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

        private static float SampleTerrainHeight(Terrain terrain, float x, float z)
        {
            return terrain.SampleHeight(new Vector3(x, 0f, z)) + terrain.transform.position.y;
        }

        private static void CreateMarker(string name, Vector3 position, Transform parent)
        {
            var marker = new GameObject(name);
            marker.transform.SetParent(parent, false);
            marker.transform.position = position;
        }

        // ------------------------------------------------------------------ helpers

        private static void ConfigureEnvironment()
        {
            Material skybox = Material("M_Skybox_Lab7");
            if (skybox == null)
            {
                throw new InvalidOperationException("Не найден материал скайбокса M_Skybox_Lab7");
            }

            RenderSettings.skybox = skybox;
            RenderSettings.ambientMode = AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.55f, 0.65f, 0.80f);
            RenderSettings.ambientEquatorColor = new Color(0.45f, 0.46f, 0.42f);
            RenderSettings.ambientGroundColor = new Color(0.22f, 0.21f, 0.18f);
            RenderSettings.ambientIntensity = 1f;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.Linear;
            RenderSettings.fogColor = new Color(0.72f, 0.78f, 0.84f);
            RenderSettings.fogStartDistance = 120f;
            RenderSettings.fogEndDistance = 340f;
            DynamicGI.UpdateEnvironment();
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
            light.intensity = 1.35f;
            light.shadows = LightShadows.Soft;
            light.shadowStrength = 0.85f;
            RenderSettings.sun = light;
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

        private static GameObject Group(string name, Vector3 position, Transform parent)
        {
            var group = new GameObject(name);
            group.transform.SetParent(parent, false);
            group.transform.localPosition = position;
            return group;
        }

        private static void Label(string text, Vector3 position, Transform parent, Camera camera)
        {
            var gameObject = new GameObject("Label_" + text.Split('\n')[0]);
            gameObject.transform.SetParent(parent, false);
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
            var material = AssetDatabase.LoadAssetAtPath<Material>(Lab7Paths.Material(name));
            if (material == null)
            {
                throw new InvalidOperationException("Не найден материал: " + name);
            }

            return material;
        }

        private static PhysicsMaterial PhysicsMaterial(string name)
        {
            var material = AssetDatabase.LoadAssetAtPath<PhysicsMaterial>(Lab7Paths.PhysicsMaterial(name));
            if (material == null)
            {
                throw new InvalidOperationException("Не найден физический материал: " + name);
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
