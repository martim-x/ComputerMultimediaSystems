using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Lab7.EditorTools
{
    /// <summary>Все пути лабораторной сосредоточены здесь.</summary>
    internal static class Lab7Paths
    {
        public const string Textures = "Assets/Textures";
        public const string Materials = "Assets/Materials";
        public const string PhysicsMaterials = "Assets/PhysicsMaterials";
        public const string Models = "Assets/Models";
        public const string Terrain = "Assets/Terrain";
        public const string Prefabs = "Assets/Prefabs";
        public const string Scenes = "Assets/Scenes";

        public const string TankFbx = "Assets/Models/tank.fbx";
        public const string TankCamo = "Assets/Models/Textures/tank_camo.png";
        public const string TerrainDataAsset = "Assets/Terrain/Lab7Terrain.asset";
        public const string TreePrefab = "Assets/Prefabs/Tree_Lab7.prefab";

        public const string Part1Scene = "Assets/Scenes/Part_1.unity";
        public const string Part2Scene = "Assets/Scenes/Part_2.unity";

        public static void EnsureFolders()
        {
            foreach (string dir in new[] { Textures, Materials, PhysicsMaterials, Models, Terrain, Prefabs, Scenes })
            {
                if (!AssetDatabase.IsValidFolder(dir))
                {
                    string parent = System.IO.Path.GetDirectoryName(dir)?.Replace('\\', '/');
                    string leaf = System.IO.Path.GetFileName(dir);
                    if (!string.IsNullOrEmpty(parent))
                    {
                        AssetDatabase.CreateFolder(parent, leaf);
                    }
                }
            }
        }

        public static string Material(string name) => Materials + "/" + name + ".mat";
        public static string PhysicsMaterial(string name) => PhysicsMaterials + "/" + name + ".physicMaterial";
        public static string Texture(string name) => Textures + "/" + name + ".png";
    }

    /// <summary>
    /// Создаёт локальные исходники: процедурные текстуры, URP-материалы, физические материалы,
    /// skybox, Terrain Layers, настройки импорта FBX и prefab дерева. Только Editor API.
    /// </summary>
    internal static class Lab7AssetFactory
    {
        public const string LitShader = "Universal Render Pipeline/Lit";
        public const string TerrainShader = "Universal Render Pipeline/Terrain/Lit";
        public const string SkyboxShader = "Skybox/6 Sided";

        public static readonly string[] SkyFaces = { "Front", "Back", "Left", "Right", "Up", "Down" };

        public static void RebuildEverything()
        {
            Lab7Paths.EnsureFolders();
            GenerateTextures();
            BuildPhysicsMaterials();
            BuildSurfaceMaterials();
            BuildSkybox();
            BuildTerrainLayers();
            ConfigureTankModel();
            BuildTreePrefab();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        // ---------------------------------------------------------------- textures

        private static void GenerateTextures()
        {
            GenerateTexture("ground_dirt", 256, DirtColor, true);
            GenerateTexture("grass_green", 256, GrassColor, true);
            GenerateTexture("rock_gray", 256, RockColor, true);
            GenerateTexture("concrete", 256, ConcreteColor, true);
            GenerateTexture("metal_red", 256, RedMetalColor, true);
            GenerateTexture("metal_blue", 256, BlueMetalColor, true);
            GenerateTexture("rubber_orange", 256, OrangeRubberColor, true);
            GenerateTexture("metal_gray", 256, GrayMetalColor, true);
            GenerateTexture("bark_brown", 256, BarkColor, true);
            GenerateTexture("canopy_green", 256, CanopyColor, true);
            GenerateTexture("grass_blade", 128, GrassBladeColor, false, true);

            for (int i = 0; i < 6; i++)
            {
                int face = i;
                GenerateTexture("skybox_" + SkyFaces[i].ToLowerInvariant(), 256,
                    (u, v) => SkyColor(DirectionForFace(face, u, v)), false);
            }
        }

        private static void GenerateTexture(string name, int size, Func<float, float, Color> shader,
            bool repeat, bool alpha = false)
        {
            string path = Lab7Paths.Texture(name);
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false, false);
            var pixels = new Color[size * size];
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float u = (x + 0.5f) / size;
                    float v = (y + 0.5f) / size;
                    pixels[y * size + x] = shader(u, v);
                }
            }

            tex.SetPixels(pixels);
            tex.Apply();
            System.IO.File.WriteAllBytes(path, tex.EncodeToPNG());
            UnityEngine.Object.DestroyImmediate(tex);

            AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Default;
                importer.sRGBTexture = true;
                importer.wrapMode = repeat ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
                importer.mipmapEnabled = true;
                importer.alphaIsTransparency = alpha;
                importer.maxTextureSize = 512;
                importer.filterMode = FilterMode.Trilinear;
                importer.SaveAndReimport();
            }
        }

        private static Color DirtColor(float u, float v)
        {
            float n = Fbm(u * 6f, v * 6f, 6, 4, 11);
            float speck = Mathf.Pow(Hash(Mathf.FloorToInt(u * 64f), Mathf.FloorToInt(v * 64f), 21), 8f);
            Color c = Color.Lerp(new Color(0.31f, 0.24f, 0.16f), new Color(0.48f, 0.39f, 0.27f), n);
            return Color.Lerp(c, new Color(0.19f, 0.15f, 0.10f), speck * 0.7f);
        }

        private static Color GrassColor(float u, float v)
        {
            float n = Fbm(u * 8f, v * 8f, 8, 5, 31);
            float n2 = Fbm(u * 24f, v * 24f, 24, 3, 32);
            Color c = Color.Lerp(new Color(0.20f, 0.36f, 0.13f), new Color(0.42f, 0.55f, 0.24f), n * 0.8f + n2 * 0.2f);
            return Color.Lerp(c, new Color(0.33f, 0.44f, 0.18f), Mathf.Pow(n2, 3f) * 0.5f);
        }

        private static Color RockColor(float u, float v)
        {
            float n = Fbm(u * 10f, v * 10f, 10, 5, 41);
            float crack = Mathf.Abs(Fbm(u * 5f, v * 5f, 5, 2, 42) - 0.5f);
            Color c = Color.Lerp(new Color(0.35f, 0.35f, 0.34f), new Color(0.60f, 0.59f, 0.56f), n);
            return Color.Lerp(c, new Color(0.24f, 0.24f, 0.23f), crack < 0.03f ? 0.8f : 0f);
        }

        private static Color ConcreteColor(float u, float v)
        {
            float n = Fbm(u * 16f, v * 16f, 16, 4, 51);
            Color c = Color.Lerp(new Color(0.48f, 0.47f, 0.44f), new Color(0.66f, 0.65f, 0.61f), n);
            return Color.Lerp(c, new Color(0.40f, 0.39f, 0.37f), Mathf.Pow(Hash((int)(u * 40f), (int)(v * 40f), 52), 12f));
        }

        private static Color RedMetalColor(float u, float v)
        {
            float n = Fbm(u * 20f, v * 20f, 20, 3, 61);
            return Color.Lerp(new Color(0.50f, 0.10f, 0.09f), new Color(0.78f, 0.24f, 0.20f), n);
        }

        private static Color BlueMetalColor(float u, float v)
        {
            float n = Fbm(u * 20f, v * 20f, 20, 3, 71);
            return Color.Lerp(new Color(0.09f, 0.22f, 0.50f), new Color(0.26f, 0.47f, 0.82f), n);
        }

        private static Color OrangeRubberColor(float u, float v)
        {
            float n = Fbm(u * 14f, v * 14f, 14, 3, 81);
            return Color.Lerp(new Color(0.62f, 0.28f, 0.05f), new Color(0.94f, 0.55f, 0.15f), n);
        }

        private static Color GrayMetalColor(float u, float v)
        {
            float n = Fbm(u * 18f, v * 18f, 18, 3, 91);
            return Color.Lerp(new Color(0.34f, 0.35f, 0.37f), new Color(0.62f, 0.63f, 0.66f), n);
        }

        private static Color BarkColor(float u, float v)
        {
            float rings = Mathf.Abs(Mathf.Sin((u * 9f + Fbm(u * 4f, v * 4f, 4, 3, 101) * 2f) * Mathf.PI));
            return Color.Lerp(new Color(0.22f, 0.15f, 0.09f), new Color(0.40f, 0.28f, 0.17f), rings);
        }

        private static Color CanopyColor(float u, float v)
        {
            float n = Fbm(u * 12f, v * 12f, 12, 4, 111);
            return Color.Lerp(new Color(0.12f, 0.28f, 0.09f), new Color(0.31f, 0.49f, 0.17f), n);
        }

        private static Color GrassBladeColor(float u, float v)
        {
            float baseX = u * 9f;
            int blade = Mathf.FloorToInt(baseX);
            float local = baseX - blade;
            float jitter = Hash(blade, 0, 121);
            float center = 0.5f + (jitter - 0.5f) * 0.35f;
            float halfWidth = Mathf.Lerp(0.30f, 0.06f, v);
            bool inside = Mathf.Abs(local - center) < halfWidth && v > 0.02f;
            Color tip = new Color(0.55f, 0.68f, 0.26f);
            Color root = new Color(0.20f, 0.34f, 0.11f);
            Color c = Color.Lerp(root, tip, v);
            return inside ? c : new Color(c.r, c.g, c.b, 0f);
        }

        private static Vector3 DirectionForFace(int face, float u, float v)
        {
            float x = u * 2f - 1f;
            float y = v * 2f - 1f;
            switch (face)
            {
                case 0: return new Vector3(1f, -y, -x);   // +X
                case 1: return new Vector3(-1f, -y, x);   // -X
                case 2: return new Vector3(x, 1f, y);     // +Y
                case 3: return new Vector3(x, -1f, -y);   // -Y
                case 4: return new Vector3(x, -y, 1f);    // +Z
                default: return new Vector3(-x, -y, -1f); // -Z
            }
        }

        private static Color SkyColor(Vector3 direction)
        {
            Vector3 d = direction.normalized;
            Color zenith = new Color(0.10f, 0.26f, 0.58f);
            Color horizon = new Color(0.72f, 0.80f, 0.88f);
            Color below = new Color(0.26f, 0.29f, 0.25f);
            Color c = d.y >= 0f
                ? Color.Lerp(horizon, zenith, Mathf.Pow(Mathf.Clamp01(d.y), 0.65f))
                : Color.Lerp(horizon, below, Mathf.Clamp01(-d.y * 3f));

            Vector3 sun = new Vector3(-0.42f, 0.55f, -0.72f).normalized;
            float sunAmount = Mathf.Pow(Mathf.Max(0f, Vector3.Dot(d, sun)), 48f);
            c += new Color(1f, 0.86f, 0.62f) * sunAmount * 0.9f;

            if (d.y > 0.01f)
            {
                float px = d.x / (d.y + 0.18f) * 1.4f + 12f;
                float pz = d.z / (d.y + 0.18f) * 1.4f + 12f;
                float n = Fbm(px, pz, 1024, 5, 7);
                float clouds = Mathf.SmoothStep(0.50f, 0.72f, n) * Mathf.Clamp01((d.y - 0.01f) * 5f);
                c = Color.Lerp(c, new Color(0.97f, 0.97f, 0.99f), clouds * 0.85f);
            }

            c.a = 1f;
            return c;
        }

        private static int Mod(int value, int period)
        {
            int r = value % period;
            return r < 0 ? r + period : r;
        }

        private static float Hash(int x, int y, int seed)
        {
            unchecked
            {
                uint h = (uint)(x * 374761393) ^ (uint)(y * 668265263) ^ (uint)(seed * 1442695041);
                h ^= h >> 13;
                h *= 1274126177u;
                h ^= h >> 16;
                return (h & 0xFFFFFF) / 16777215f;
            }
        }

        private static float ValueNoise(float x, float y, int period, int seed)
        {
            int xi = Mathf.FloorToInt(x);
            int yi = Mathf.FloorToInt(y);
            float fx = x - xi;
            float fy = y - yi;
            fx = fx * fx * (3f - 2f * fx);
            fy = fy * fy * (3f - 2f * fy);
            float a = Hash(Mod(xi, period), Mod(yi, period), seed);
            float b = Hash(Mod(xi + 1, period), Mod(yi, period), seed);
            float c = Hash(Mod(xi, period), Mod(yi + 1, period), seed);
            float d = Hash(Mod(xi + 1, period), Mod(yi + 1, period), seed);
            return Mathf.Lerp(Mathf.Lerp(a, b, fx), Mathf.Lerp(c, d, fx), fy);
        }

        internal static float Fbm(float u, float v, int period, int octaves, int seed)
        {
            float sum = 0f;
            float amplitude = 0.5f;
            float norm = 0f;
            for (int i = 0; i < octaves; i++)
            {
                sum += ValueNoise(u, v, period, seed + i * 17) * amplitude;
                norm += amplitude;
                u *= 2f;
                v *= 2f;
                period *= 2;
                amplitude *= 0.5f;
            }

            return sum / Mathf.Max(norm, 0.0001f);
        }

        // --------------------------------------------------------------- materials

        private static void BuildPhysicsMaterials()
        {
            CreatePhysicsMaterial("PM_Bouncy", 1f, 0.25f, PhysicsMaterialCombine.Maximum, PhysicsMaterialCombine.Minimum);
            CreatePhysicsMaterial("PM_ZeroFriction", 0f, 0f, PhysicsMaterialCombine.Minimum, PhysicsMaterialCombine.Minimum);
        }

        private static void CreatePhysicsMaterial(string name, float bounciness, float friction,
            PhysicsMaterialCombine bounceCombine, PhysicsMaterialCombine frictionCombine)
        {
            string path = Lab7Paths.PhysicsMaterial(name);
            AssetDatabase.DeleteAsset(path);
            var material = new PhysicsMaterial(name)
            {
                bounciness = bounciness,
                dynamicFriction = friction,
                staticFriction = friction,
                bounceCombine = bounceCombine,
                frictionCombine = frictionCombine
            };
            AssetDatabase.CreateAsset(material, path);
        }

        private static void BuildSurfaceMaterials()
        {
            CreateLitMaterial("M_FloorGround", "ground_dirt", Color.white, 0.10f, 0f, new Vector2(6f, 6f));
            CreateLitMaterial("M_Concrete", "concrete", Color.white, 0.15f, 0f, new Vector2(2f, 2f));
            CreateLitMaterial("M_Rock", "rock_gray", Color.white, 0.20f, 0f, new Vector2(3f, 3f));
            CreateLitMaterial("M_MetalRed", "metal_red", Color.white, 0.55f, 0.35f, new Vector2(1f, 1f));
            CreateLitMaterial("M_MetalBlue", "metal_blue", Color.white, 0.55f, 0.35f, new Vector2(1f, 1f));
            CreateLitMaterial("M_RubberOrange", "rubber_orange", Color.white, 0.12f, 0f, new Vector2(1f, 1f));
            CreateLitMaterial("M_MetalGray", "metal_gray", Color.white, 0.50f, 0.30f, new Vector2(1f, 1f));
            CreateLitMaterial("M_Bark", "bark_brown", Color.white, 0.10f, 0f, new Vector2(2f, 3f));
            CreateLitMaterial("M_Canopy", "canopy_green", Color.white, 0.10f, 0f, new Vector2(1f, 1f));
            CreateLitMaterial("M_Label", null, new Color(0.95f, 0.95f, 0.90f), 0.1f, 0f, Vector2.one);

            CreateTankMaterials();
            CreateTerrainMaterial();
        }

        private static void CreateTerrainMaterial()
        {
            var shader = Shader.Find(TerrainShader);
            if (shader == null)
            {
                throw new InvalidOperationException("Не найден terrain-шейдер URP: " + TerrainShader);
            }

            string path = Lab7Paths.Material("M_Terrain_Lab7");
            AssetDatabase.DeleteAsset(path);
            var material = new Material(shader) { name = "M_Terrain_Lab7" };
            material.SetFloat("_Smoothness", 0.05f);
            AssetDatabase.CreateAsset(material, path);
        }

        private static Material CreateLitMaterial(string name, string textureName, Color tint,
            float smoothness, float metallic, Vector2 tiling)
        {
            var shader = Shader.Find(LitShader);
            if (shader == null)
            {
                throw new InvalidOperationException("Не найден шейдер URP Lit: " + LitShader);
            }

            string path = Lab7Paths.Material(name);
            AssetDatabase.DeleteAsset(path);
            var material = new Material(shader) { name = name };
            if (!string.IsNullOrEmpty(textureName))
            {
                var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(Lab7Paths.Texture(textureName));
                if (texture == null)
                {
                    throw new InvalidOperationException("Не найдена текстура: " + textureName);
                }

                material.SetTexture("_BaseMap", texture);
                material.SetTextureScale("_BaseMap", tiling);
            }

            material.SetColor("_BaseColor", tint);
            material.SetFloat("_Smoothness", smoothness);
            material.SetFloat("_Metallic", metallic);
            AssetDatabase.CreateAsset(material, path);
            return material;
        }

        private static void CreateTankMaterials()
        {
            var camo = AssetDatabase.LoadAssetAtPath<Texture2D>(Lab7Paths.TankCamo);
            if (camo == null)
            {
                throw new InvalidOperationException("Не найдена камуфляжная текстура танка: " + Lab7Paths.TankCamo);
            }

            CreateLitMaterial("M_TankCamo", null, Color.white, 0.35f, 0.15f, Vector2.one);
            var camoMat = AssetDatabase.LoadAssetAtPath<Material>(Lab7Paths.Material("M_TankCamo"));
            camoMat.SetTexture("_BaseMap", camo);

            CreateLitMaterial("M_TankTrack", "metal_gray", new Color(0.20f, 0.20f, 0.20f), 0.35f, 0.55f, new Vector2(2f, 2f));
            CreateLitMaterial("M_TankSteel", "metal_gray", new Color(0.62f, 0.63f, 0.62f), 0.60f, 0.70f, Vector2.one);
            CreateLitMaterial("M_TankRubber", "metal_gray", new Color(0.14f, 0.14f, 0.14f), 0.10f, 0.0f, Vector2.one);
            CreateLitMaterial("M_TankDetail", "metal_gray", new Color(0.30f, 0.36f, 0.24f), 0.35f, 0.25f, Vector2.one);
            CreateLitMaterial("M_TankLight", "metal_gray", new Color(1f, 0.93f, 0.72f), 0.85f, 0f, Vector2.one);
            CreateLitMaterial("M_TankDark", "metal_gray", new Color(0.05f, 0.05f, 0.05f), 0.05f, 0f, Vector2.one);

            var lightMat = AssetDatabase.LoadAssetAtPath<Material>(Lab7Paths.Material("M_TankLight"));
            lightMat.EnableKeyword("_EMISSION");
            lightMat.SetColor("_EmissionColor", new Color(1f, 0.85f, 0.55f) * 1.4f);
            lightMat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None;
            EditorUtility.SetDirty(lightMat);
        }

        private static void BuildSkybox()
        {
            var shader = Shader.Find(SkyboxShader);
            if (shader == null)
            {
                throw new InvalidOperationException("Не найден шейдер скайбокса: " + SkyboxShader);
            }

            string path = Lab7Paths.Material("M_Skybox_Lab7");
            AssetDatabase.DeleteAsset(path);
            var material = new Material(shader) { name = "M_Skybox_Lab7" };
            string[] properties = { "_FrontTex", "_BackTex", "_LeftTex", "_RightTex", "_UpTex", "_DownTex" };
            for (int i = 0; i < 6; i++)
            {
                var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(Lab7Paths.Texture("skybox_" + SkyFaces[i].ToLowerInvariant()));
                if (texture == null)
                {
                    throw new InvalidOperationException("Не найдена грань скайбокса: " + SkyFaces[i]);
                }

                material.SetTexture(properties[i], texture);
            }

            material.SetFloat("_Exposure", 1f);
            AssetDatabase.CreateAsset(material, path);
        }

        public static void BuildTerrainLayers()
        {
            CreateTerrainLayer("TL_Ground", "ground_dirt", new Vector2(22f, 22f));
            CreateTerrainLayer("TL_Grass", "grass_green", new Vector2(12f, 12f));
            CreateTerrainLayer("TL_Rock", "rock_gray", new Vector2(18f, 18f));
        }

        private static void CreateTerrainLayer(string name, string textureName, Vector2 tileSize)
        {
            string path = Lab7Paths.Terrain + "/" + name + ".terrainlayer";
            AssetDatabase.DeleteAsset(path);
            var diffuse = AssetDatabase.LoadAssetAtPath<Texture2D>(Lab7Paths.Texture(textureName));
            if (diffuse == null)
            {
                throw new InvalidOperationException("Не найдена текстура terrain layer: " + textureName);
            }

            var layer = new TerrainLayer
            {
                name = name,
                diffuseTexture = diffuse,
                tileSize = tileSize,
                metallic = 0f,
                smoothness = 0.1f
            };
            AssetDatabase.CreateAsset(layer, path);
        }

        // ------------------------------------------------------------------- FBX

        public static void ConfigureTankModel()
        {
            AssetDatabase.ImportAsset(Lab7Paths.TankFbx, ImportAssetOptions.ForceUpdate);
            var importer = AssetImporter.GetAtPath(Lab7Paths.TankFbx) as ModelImporter;
            if (importer == null)
            {
                throw new InvalidOperationException("FBX не импортировался: " + Lab7Paths.TankFbx);
            }

            importer.globalScale = 1f;
            importer.useFileScale = true;
            importer.addCollider = true;
            importer.importCameras = false;
            importer.importLights = false;
            importer.importAnimation = false;
            importer.importBlendShapes = false;
            importer.importVisibility = false;
            importer.materialImportMode = ModelImporterMaterialImportMode.ImportStandard;
            importer.materialLocation = ModelImporterMaterialLocation.InPrefab;
            importer.SaveAndReimport();

            var remap = new Dictionary<string, Material>();
            var embedded = AssetDatabase.LoadAllAssetsAtPath(Lab7Paths.TankFbx).OfType<Material>().ToList();
            foreach (var material in embedded)
            {
                if (material == null || remap.ContainsKey(material.name))
                {
                    continue;
                }

                remap[material.name] = ResolveTankMaterial(material.name);
            }

            bool remapped = false;
            foreach (var pair in remap)
            {
                importer.AddRemap(new AssetImporter.SourceAssetIdentifier(typeof(Material), pair.Key), pair.Value);
                remapped = true;
            }

            if (remapped)
            {
                importer.SaveAndReimport();
            }

            Debug.Log($"[Lab7] FBX tank imported: materials remapped = {remap.Count} ({string.Join(", ", remap.Keys)})");
        }

        private static Material ResolveTankMaterial(string fbxName)
        {
            string lower = fbxName.ToLowerInvariant();
            string target;
            if (lower.Contains("hull") || lower.Contains("turret"))
            {
                target = "M_TankCamo";
            }
            else if (lower.Contains("track"))
            {
                target = "M_TankTrack";
            }
            else if (lower.Contains("rubber"))
            {
                target = "M_TankRubber";
            }
            else if (lower.Contains("wheel") || lower.Contains("gunmetal") || lower.Contains("sprocket") || lower.Contains("idler"))
            {
                target = "M_TankSteel";
            }
            else if (lower.Contains("light"))
            {
                target = "M_TankLight";
            }
            else if (lower.Contains("hole") || lower.Contains("dark"))
            {
                target = "M_TankDark";
            }
            else
            {
                target = "M_TankDetail";
            }

            var material = AssetDatabase.LoadAssetAtPath<Material>(Lab7Paths.Material(target));
            if (material == null)
            {
                throw new InvalidOperationException("Не найден материал танка: " + target);
            }

            return material;
        }

        // ------------------------------------------------------------------ tree

        private static void BuildTreePrefab()
        {
            AssetDatabase.DeleteAsset(Lab7Paths.TreePrefab);

            // Terrain-деревья рисуются надёжнее, когда у корня префаба один Mesh с мешами,
            // а не набор дочерних объектов: дочерние примитивы в инстансах Terrain не рисовались.
            var root = new GameObject("Tree_Lab7");
            try
            {
                Mesh trunkMesh = PrimitiveMesh(PrimitiveType.Cylinder, new Vector3(0.24f, 1.7f, 0.24f), new Vector3(0f, 1.7f, 0f));
                Mesh canopyMesh = MergeMeshes(
                    new[] { PrimitiveMesh(PrimitiveType.Sphere, new Vector3(2.4f, 2.0f, 2.4f), new Vector3(0f, 4.1f, 0f)) },
                    new[] { PrimitiveMesh(PrimitiveType.Sphere, new Vector3(1.5f, 1.4f, 1.5f), new Vector3(0.2f, 5.4f, -0.1f)) });

                var combined = new Mesh { name = "Tree_Lab7_Mesh" };
                combined.CombineMeshes(new[]
                {
                    new CombineInstance { mesh = trunkMesh, transform = Matrix4x4.identity, subMeshIndex = 0 },
                    new CombineInstance { mesh = canopyMesh, transform = Matrix4x4.identity, subMeshIndex = 0 }
                }, false, false);

                // Меш обязан быть ассетом: рантайм-меш не сохраняется в префаб (получался m_Mesh: {fileID: 0}),
                // и Terrain не мог нарисовать ни одного дерева.
                const string meshAssetPath = "Assets/Prefabs/Tree_Lab7_Mesh.asset";
                AssetDatabase.DeleteAsset(meshAssetPath);
                AssetDatabase.CreateAsset(combined, meshAssetPath);
                UnityEngine.Object.DestroyImmediate(trunkMesh);
                UnityEngine.Object.DestroyImmediate(canopyMesh);

                root.AddComponent<MeshFilter>().sharedMesh = AssetDatabase.LoadAssetAtPath<Mesh>(meshAssetPath);
                var renderer = root.AddComponent<MeshRenderer>();
                renderer.sharedMaterials = new[]
                {
                    AssetDatabase.LoadAssetAtPath<Material>(Lab7Paths.Material("M_Bark")),
                    AssetDatabase.LoadAssetAtPath<Material>(Lab7Paths.Material("M_Canopy"))
                };

                PrefabUtility.SaveAsPrefabAsset(root, Lab7Paths.TreePrefab);
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(root);
            }
        }

        private static Mesh PrimitiveMesh(PrimitiveType type, Vector3 scale, Vector3 position)
        {
            GameObject temp = GameObject.CreatePrimitive(type);
            try
            {
                MeshFilter filter = temp.GetComponent<MeshFilter>();
                var clone = UnityEngine.Object.Instantiate(filter.sharedMesh);
                clone.name = type + "_Part";
                clone.RecalculateNormals();
                clone.RecalculateBounds();

                var vertices = clone.vertices;
                Matrix4x4 matrix = Matrix4x4.TRS(position, Quaternion.identity, scale);
                for (int i = 0; i < vertices.Length; i++)
                {
                    vertices[i] = matrix.MultiplyPoint3x4(vertices[i]);
                }

                clone.vertices = vertices;
                clone.RecalculateNormals();
                clone.RecalculateBounds();
                return clone;
            }
            finally
            {
                UnityEngine.Object.DestroyImmediate(temp);
            }
        }

        private static Mesh MergeMeshes(Mesh[] first, Mesh[] second)
        {
            var instances = new List<CombineInstance>();
            foreach (Mesh mesh in first)
            {
                instances.Add(new CombineInstance { mesh = mesh, transform = Matrix4x4.identity });
            }

            foreach (Mesh mesh in second)
            {
                instances.Add(new CombineInstance { mesh = mesh, transform = Matrix4x4.identity });
            }

            var merged = new Mesh { name = "Canopy_Merged" };
            merged.CombineMeshes(instances.ToArray(), true, false);
            merged.RecalculateNormals();
            merged.RecalculateBounds();
            return merged;
        }
    }
}
