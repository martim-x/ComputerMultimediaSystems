using System;
using System.IO;
using System.Reflection;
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
            MarkMaterialsUpgraded();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Lab9] Сборка завершена: " + string.Join(", ", AllScenes));
        }

        /// <summary>
        /// URP хранит в ProjectSettings/URPProjectSettings.asset номер применённых апгрейдов материалов.
        /// Сцены и материалы у нас создаются в batch-режиме, где URP не успевает записать этот маркер,
        /// и при первом открытии проекта Unity показывает диалог «материалы созданы в старой версии URP».
        /// Ставим маркер в актуальное значение сами.
        /// </summary>
        private static void MarkMaterialsUpgraded()
        {
            // У UniversalProjectSettings нет публичного API: пишем через рефлексию и сразу сохраняем
            // на диск, иначе маркер остаётся только в памяти редактора.
            Type settingsType = Type.GetType(
                "UnityEditor.Rendering.Universal.UniversalProjectSettings, Unity.RenderPipelines.Universal.Editor");
            if (settingsType == null)
            {
                return;
            }

            PropertyInfo versionProperty = settingsType.GetProperty(
                "materialVersionForUpgrade", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public);
            MethodInfo save = settingsType.GetMethod(
                "Save", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public);
            if (versionProperty == null || save == null)
            {
                return;
            }

            int expected = UrpMaterialUpgraderCount();
            int current = (int)(versionProperty.GetValue(null) ?? -1);
            if (current == expected)
            {
                return;
            }

            versionProperty.SetValue(null, expected);
            save.Invoke(null, null);
            Debug.Log($"[Lab9] URP material version marker: {current} -> {expected}");
        }

        /// <summary>Число апгрейдов материалов в установленной версии URP (в URP 17.5 — 10).</summary>
        private static int UrpMaterialUpgraderCount()
        {
            Type postprocessor = Type.GetType(
                "UnityEditor.Rendering.Universal.MaterialPostprocessor, Unity.RenderPipelines.Universal.Editor");
            FieldInfo field = postprocessor?.GetField(
                "k_Upgraders", BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public);
            if (field?.GetValue(null) is Array upgraders)
            {
                return upgraders.Length;
            }

            return 10;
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
