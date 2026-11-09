using System;
using UnityEditor;
using UnityEngine;

namespace Lab8.EditorTools
{
    /// <summary>Все пути лабораторной сосредоточены здесь.</summary>
    internal static class Lab8Paths
    {
        public const string Materials = "Assets/Materials";
        public const string Scripts = "Assets/Scripts";
        public const string Scenes = "Assets/Scenes";

        // имена сцен — строго как в labs/lab8.pdf
        public const string MovementScene = "Assets/Scenes/Движение.unity";
        public const string RotationScene = "Assets/Scenes/Вращение.unity";
        public const string ScaleScene = "Assets/Scenes/Масштабирование.unity";
        public const string KeyMoveScene = "Assets/Scenes/Движ_клавишами.unity";
        public const string ConstantsScene = "Assets/Scenes/Константы_движения.unity";

        public static readonly string[] AllScenes =
        {
            MovementScene, RotationScene, ScaleScene, KeyMoveScene, ConstantsScene
        };

        public static readonly string[] ScriptNames =
        {
            "ScriptPosition", "Rotation_Rotate", "Rotation_Euler", "Rotation_Quaternion",
            "ScriptScale", "Move_Key", "Input_GetAxis"
        };

        public static string Script(string name) => Scripts + "/" + name + ".cs";
        public static string Material(string name) => Materials + "/" + name + ".mat";

        public static void EnsureFolders()
        {
            foreach (string dir in new[] { Materials, Scripts, Scenes })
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
    }

    /// <summary>
    /// Создаёт локальные исходники проекта: URP-материалы для всех объектов сцен.
    /// Только Editor API, вручную YAML не пишется.
    /// </summary>
    internal static class Lab8AssetFactory
    {
        public const string LitShader = "Universal Render Pipeline/Lit";

        public static void RebuildEverything()
        {
            Lab8Paths.EnsureFolders();

            BuildMaterial("M_Floor", new Color(0.40f, 0.44f, 0.38f), 0.05f, 0.05f);
            BuildMaterial("M_CubeRed", new Color(0.80f, 0.18f, 0.14f));
            BuildMaterial("M_CubeBlue", new Color(0.16f, 0.38f, 0.78f));
            BuildMaterial("M_CubeGreen", new Color(0.18f, 0.62f, 0.30f));
            BuildMaterial("M_CubeOrange", new Color(0.92f, 0.51f, 0.12f));
            BuildMaterial("M_CubePurple", new Color(0.50f, 0.26f, 0.72f));
            BuildMaterial("M_CubeYellow", new Color(0.93f, 0.79f, 0.20f));
            BuildMaterial("M_CubeCyan", new Color(0.18f, 0.68f, 0.74f));
            BuildMaterial("M_SphereWhite", new Color(0.88f, 0.89f, 0.92f));
            BuildMaterial("M_Capsule", new Color(0.28f, 0.55f, 0.88f));

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        private static void BuildMaterial(string name, Color color, float metallic = 0.05f, float smoothness = 0.55f)
        {
            string path = Lab8Paths.Material(name);
            if (AssetDatabase.LoadAssetAtPath<Material>(path) != null)
            {
                AssetDatabase.DeleteAsset(path);
            }

            Shader shader = Shader.Find(LitShader);
            if (shader == null)
            {
                throw new InvalidOperationException("URP Lit шейдер не найден: " + LitShader);
            }

            var material = new Material(shader);
            material.SetColor("_BaseColor", color);
            material.SetFloat("_Metallic", metallic);
            material.SetFloat("_Smoothness", smoothness);
            AssetDatabase.CreateAsset(material, path);
        }
    }
}
