using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Lab8.EditorTools
{
    /// <summary>
    /// Точка входа: меню Unity и batchmode-команды.
    /// Меню: Lab8/Собрать сцены, Lab8/Проверить проект, Lab8/Открыть ...
    /// CLI: -executeMethod Lab8.EditorTools.Lab8ProjectBuilder.BuildAllBatch
    ///      -executeMethod Lab8.EditorTools.Lab8ProjectBuilder.ValidateBatch
    /// </summary>
    public static class Lab8ProjectBuilder
    {
        [MenuItem("Lab8/Собрать сцены", priority = 10)]
        public static void BuildAll()
        {
            ConfigureProject();
            CleanTemplateContent();
            Lab8AssetFactory.RebuildEverything();
            Lab8SceneBuilder.BuildMovement();
            Lab8SceneBuilder.BuildRotation();
            Lab8SceneBuilder.BuildScale();
            Lab8SceneBuilder.BuildKeyMove();
            Lab8SceneBuilder.BuildConstants();
            ConfigureBuildSettings();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Lab8] Сборка завершена: 5 сцен в Assets/Scenes (" + string.Join(", ", Lab8Paths.AllScenes) + ")");
        }

        [MenuItem("Lab8/Проверить проект", priority = 20)]
        public static void ValidateFromMenu()
        {
            bool ok = Lab8Validation.RunAll(logToConsole: true);
            EditorUtility.DisplayDialog("Lab8", ok ? "Все проверки пройдены." : "Есть ошибки — смотрите Console.", "OK");
        }

        [MenuItem("Lab8/Открыть Движение", priority = 30)]
        public static void OpenMovement() =>
            EditorSceneManager.OpenScene(Lab8Paths.MovementScene, OpenSceneMode.Single);

        [MenuItem("Lab8/Открыть Вращение", priority = 31)]
        public static void OpenRotation() =>
            EditorSceneManager.OpenScene(Lab8Paths.RotationScene, OpenSceneMode.Single);

        [MenuItem("Lab8/Открыть Масштабирование", priority = 32)]
        public static void OpenScale() =>
            EditorSceneManager.OpenScene(Lab8Paths.ScaleScene, OpenSceneMode.Single);

        [MenuItem("Lab8/Открыть Движ_клавишами", priority = 33)]
        public static void OpenKeyMove() =>
            EditorSceneManager.OpenScene(Lab8Paths.KeyMoveScene, OpenSceneMode.Single);

        [MenuItem("Lab8/Открыть Константы_движения", priority = 34)]
        public static void OpenConstants() =>
            EditorSceneManager.OpenScene(Lab8Paths.ConstantsScene, OpenSceneMode.Single);

        // -------------------------------------------------------------- batchmode

        public static void BuildAllBatch()
        {
            int exitCode = 0;
            try
            {
                BuildAll();
                Debug.Log("[Lab8][BUILD] OK");
            }
            catch (Exception exception)
            {
                Debug.LogError("[Lab8][BUILD] FAILED: " + exception);
                exitCode = 1;
            }

            EditorApplication.Exit(exitCode);
        }

        public static void ValidateBatch()
        {
            int exitCode = 0;
            try
            {
                bool ok = Lab8Validation.RunAll(logToConsole: true);
                Debug.Log("[Lab8][VALIDATE] " + (ok ? "OK" : "FAILED"));
                exitCode = ok ? 0 : 1;
            }
            catch (Exception exception)
            {
                Debug.LogError("[Lab8][VALIDATE] EXCEPTION: " + exception);
                exitCode = 1;
            }

            EditorApplication.Exit(exitCode);
        }

        // --------------------------------------------------------------- settings

        private static void ConfigureProject()
        {
            PlayerSettings.productName = "Лабораторная 8";
            PlayerSettings.companyName = "ComputerMultimediaSystems";
            SetActiveInputHandling(2); // 0 = legacy Input Manager, 1 = Input System, 2 = Both
        }

        /// <summary>Legacy Input (Input.GetKey/GetAxis) требует activeInputHandler = 2 (Both).</summary>
        private static void SetActiveInputHandling(int value)
        {
            var settings = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset");
            if (settings == null || settings.Length == 0)
            {
                Debug.LogWarning("[Lab8] ProjectSettings.asset не найден — input handling не изменён.");
                return;
            }

            var serialized = new SerializedObject(settings[0]);
            SerializedProperty property = serialized.FindProperty("activeInputHandler");
            if (property == null)
            {
                Debug.LogWarning("[Lab8] Поле activeInputHandler отсутствует в этой версии Unity.");
                return;
            }

            if (property.intValue != value)
            {
                property.intValue = value;
                serialized.ApplyModifiedProperties();
                AssetDatabase.SaveAssets();
                Debug.Log("[Lab8] activeInputHandler = 2 (Both: Input Manager + Input System).");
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
                else if (File.Exists(asset) || Directory.Exists(asset))
                {
                    AssetDatabase.DeleteAsset(asset);
                }
            }
        }

        private static void ConfigureBuildSettings()
        {
            var list = new EditorBuildSettingsScene[Lab8Paths.AllScenes.Length];
            for (int i = 0; i < Lab8Paths.AllScenes.Length; i++)
            {
                list[i] = new EditorBuildSettingsScene(Lab8Paths.AllScenes[i], true);
            }

            EditorBuildSettings.scenes = list;
            Debug.Log("[Lab8] Build settings scenes = " + string.Join(", ", Lab8Paths.AllScenes));
        }
    }
}
