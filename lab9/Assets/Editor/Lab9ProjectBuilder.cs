using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Lab9.EditorTools
{
    /// <summary>
    /// Точка входа: меню Unity и batchmode-команды.
    /// Меню: Lab9/Собрать сцены, Lab9/Проверить проект, Lab9/Открыть …
    /// CLI: -executeMethod Lab9.EditorTools.Lab9ProjectBuilder.BuildAllBatch
    ///      -executeMethod Lab9.EditorTools.Lab9ProjectBuilder.ValidateBatch
    /// </summary>
    public static class Lab9ProjectBuilder
    {
        private static readonly string[] AllScenes =
        {
            Lab9Paths.CubesScene,
            Lab9Paths.SpawnScene,
            Lab9Paths.ClicksScene
        };

        [MenuItem("Lab9/Собрать сцены", priority = 10)]
        public static void BuildAll()
        {
            ConfigureProject();
            CleanTemplateContent();
            Lab9AssetFactory.RebuildEverything();
            Lab9SceneBuilder.BuildCubes();
            Lab9SceneBuilder.BuildSpawnObjects();
            Lab9SceneBuilder.BuildMouseClicks();
            ConfigureBuildSettings();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Lab9] Сборка завершена: " + string.Join(", ", AllScenes));
        }

        [MenuItem("Lab9/Проверить проект", priority = 20)]
        public static void ValidateFromMenu()
        {
            bool ok = Lab9Validation.RunAll(logToConsole: true);
            EditorUtility.DisplayDialog("Lab9", ok ? "Все проверки пройдены." : "Есть ошибки — смотрите Console.", "OK");
        }

        [MenuItem("Lab9/Открыть «кубики»", priority = 30)]
        public static void OpenCubes()
        {
            EditorSceneManager.OpenScene(Lab9Paths.CubesScene, OpenSceneMode.Single);
        }

        [MenuItem("Lab9/Открыть «Генерация объектов»", priority = 31)]
        public static void OpenSpawnObjects()
        {
            EditorSceneManager.OpenScene(Lab9Paths.SpawnScene, OpenSceneMode.Single);
        }

        [MenuItem("Lab9/Открыть «Щелчки мышью»", priority = 32)]
        public static void OpenMouseClicks()
        {
            EditorSceneManager.OpenScene(Lab9Paths.ClicksScene, OpenSceneMode.Single);
        }

        // -------------------------------------------------------------- batchmode

        public static void BuildAllBatch()
        {
            int exitCode = 0;
            try
            {
                BuildAll();
                Debug.Log("[Lab9][BUILD] OK");
            }
            catch (Exception exception)
            {
                Debug.LogError("[Lab9][BUILD] FAILED: " + exception);
                exitCode = 1;
            }

            EditorApplication.Exit(exitCode);
        }

        public static void ValidateBatch()
        {
            int exitCode = 0;
            try
            {
                bool ok = Lab9Validation.RunAll(logToConsole: true);
                Debug.Log("[Lab9][VALIDATE] " + (ok ? "OK" : "FAILED"));
                exitCode = ok ? 0 : 1;
            }
            catch (Exception exception)
            {
                Debug.LogError("[Lab9][VALIDATE] EXCEPTION: " + exception);
                exitCode = 1;
            }

            EditorApplication.Exit(exitCode);
        }

        // --------------------------------------------------------------- settings

        private static void ConfigureProject()
        {
            PlayerSettings.productName = "Лабораторная 9";
            PlayerSettings.companyName = "ComputerMultimediaSystems";
            SetActiveInputHandling(2); // 0 = legacy, 1 = Input System, 2 = both
        }

        private static void SetActiveInputHandling(int value)
        {
            var settings = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset");
            if (settings == null || settings.Length == 0)
            {
                Debug.LogWarning("[Lab9] ProjectSettings.asset не найден — input handling не изменён.");
                return;
            }

            var serialized = new SerializedObject(settings[0]);
            SerializedProperty property = serialized.FindProperty("activeInputHandler");
            if (property == null)
            {
                Debug.LogWarning("[Lab9] Поле activeInputHandler отсутствует в этой версии Unity.");
                return;
            }

            if (property.intValue != value)
            {
                property.intValue = value;
                serialized.ApplyModifiedProperties();
                AssetDatabase.SaveAssets();
                Debug.Log("[Lab9] activeInputHandler = 2 (Both: Input Manager + Input System).");
            }
        }

        private static void CleanTemplateContent()
        {
            foreach (string asset in new[]
                     {
                         "Assets/Scenes/SampleScene.unity",
                         "Assets/Scenes/SampleScene.unity.meta",
                         "Assets/Readme.asset",
                         "Assets/Readme.asset.meta",
                         "Assets/TutorialInfo"
                     })
            {
                if (AssetDatabase.IsValidFolder(asset))
                {
                    AssetDatabase.DeleteAsset(asset);
                }
                else if (File.Exists(asset))
                {
                    AssetDatabase.DeleteAsset(asset);
                }
            }
        }

        private static void ConfigureBuildSettings()
        {
            var list = new EditorBuildSettingsScene[AllScenes.Length];
            for (int i = 0; i < AllScenes.Length; i++)
            {
                list[i] = new EditorBuildSettingsScene(AllScenes[i], true);
            }

            EditorBuildSettings.scenes = list;
            Debug.Log("[Lab9] Build settings scenes = " + string.Join(", ", AllScenes));
        }
    }
}
