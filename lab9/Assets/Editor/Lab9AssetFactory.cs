using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Lab9.EditorTools
{
    /// <summary>Канонические пути ассетов лабораторной 9.</summary>
    internal static class Lab9Paths
    {
        public const string Materials = "Assets/Materials";
        public const string Prefabs = "Assets/Prefabs";
        public const string Scenes = "Assets/Scenes";

        public const string SpherePrefab = "Assets/Prefabs/Sphere_Spawn.prefab";
        public const string CubePrefab = "Assets/Prefabs/Cube_Click.prefab";

        // Имена сцен — по заданиям labs/lab9.pdf («кубики», «Генерация объектов») и labs/lab9a.pdf («Щелчки мышью»).
        public const string CubesScene = "Assets/Scenes/кубики.unity";
        public const string SpawnScene = "Assets/Scenes/Генерация объектов.unity";
        public const string ClicksScene = "Assets/Scenes/Щелчки мышью.unity";

        public const string PlaneMaterial = "M_Plane";
        public const string CubeMaterial = "M_Cube";
        public const string SphereMaterial = "M_Sphere";

        public static void EnsureFolders()
        {
            foreach (string dir in new[] { Materials, Prefabs, Scenes })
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
    }

    /// <summary>
    /// Создаёт ассеты лабораторной через Unity API: URP-материалы и два префаба —
    /// сферы с Rigidbody (тема 9) и куба с коллайдером, Rigidbody и скриптом ClickHandler (тема 9а).
    /// Ни один .unity/.asset/.prefab файл не пишется вручную.
    /// </summary>
    internal static class Lab9AssetFactory
    {
        public static void RebuildEverything()
        {
            // Временная пустая сцена — контейнер для временных объектов при создании префабов.
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            Lab9Paths.EnsureFolders();
            BuildMaterials();
            BuildPrefabs();
        }

        private static void BuildMaterials()
        {
            ColorMaterial(Lab9Paths.PlaneMaterial, new Color(0.32f, 0.62f, 0.29f));
            ColorMaterial(Lab9Paths.CubeMaterial, new Color(0.78f, 0.30f, 0.20f));
            ColorMaterial(Lab9Paths.SphereMaterial, new Color(0.92f, 0.76f, 0.22f));
        }

        private static void ColorMaterial(string name, Color color)
        {
            string path = Lab9Paths.Material(name);
            var material = new Material(Shader.Find("Universal Render Pipeline/Lit"))
            {
                name = name
            };
            material.SetColor("_BaseColor", color);
            material.SetColor("_SpecColor", new Color(0.35f, 0.35f, 0.35f));
            AssetDatabase.CreateAsset(material, path);
        }

        private static void BuildPrefabs()
        {
            // Тема 9, п. 7–8: Sphere с Rigidbody (остальные параметры по умолчанию) сохраняется как префаб.
            var sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            sphere.name = "Sphere";
            sphere.GetComponent<Renderer>().sharedMaterial = LoadMaterial(Lab9Paths.SphereMaterial);
            sphere.AddComponent<Rigidbody>();
            PrefabUtility.SaveAsPrefabAsset(sphere, Lab9Paths.SpherePrefab);
            UnityEngine.Object.DestroyImmediate(sphere);

            // Тема 9а, п. 16: префаб куба с коллайдером (у примитива), Rigidbody и скриптом ClickHandler.
            var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = "Cube";
            cube.GetComponent<Renderer>().sharedMaterial = LoadMaterial(Lab9Paths.CubeMaterial);
            cube.AddComponent<Rigidbody>();
            cube.AddComponent<ClickHandler>();
            PrefabUtility.SaveAsPrefabAsset(cube, Lab9Paths.CubePrefab);
            UnityEngine.Object.DestroyImmediate(cube);
        }

        private static Material LoadMaterial(string name)
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>(Lab9Paths.Material(name));
            if (material == null)
            {
                throw new InvalidOperationException("Не найден материал: " + name);
            }

            return material;
        }
    }
}
