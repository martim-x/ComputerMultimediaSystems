using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Lab7.EditorTools
{
    /// <summary>
    /// Точка входа: меню Unity и batchmode-команды.
    /// Меню: Lab7/Собрать сцены, Lab7/Проверить проект.
    /// CLI: -executeMethod Lab7.EditorTools.Lab7ProjectBuilder.BuildAllBatch
    ///      -executeMethod Lab7.EditorTools.Lab7ProjectBuilder.ValidateBatch
    /// </summary>
    public static class Lab7ProjectBuilder
    {
        [MenuItem("Lab7/Собрать сцены", priority = 10)]
        public static void BuildAll()
        {
            ConfigureProject();
            CleanTemplateContent();
            Lab7AssetFactory.RebuildEverything();
            Lab7SceneBuilder.BuildPart1();
            Lab7SceneBuilder.BuildPart2();
            ConfigureBuildSettings();
            MarkMaterialsUpgraded();
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[Lab7] Сборка завершена: Assets/Scenes/Part_1.unity, Assets/Scenes/Part_2.unity");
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
            Debug.Log($"[Lab7] URP material version marker: {current} -> {expected}");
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

        [MenuItem("Lab7/Проверить проект", priority = 20)]
        public static void ValidateFromMenu()
        {
            bool ok = Lab7Validation.RunAll(logToConsole: true);
            EditorUtility.DisplayDialog("Lab7", ok ? "Все проверки пройдены." : "Есть ошибки — смотрите Console.", "OK");
        }

        [MenuItem("Lab7/Открыть Part_1", priority = 30)]
        public static void OpenPart1()
        {
            EditorSceneManager.OpenScene(Lab7Paths.Part1Scene, OpenSceneMode.Single);
        }

        [MenuItem("Lab7/Открыть Part_2", priority = 31)]
        public static void OpenPart2()
        {
            EditorSceneManager.OpenScene(Lab7Paths.Part2Scene, OpenSceneMode.Single);
        }

        // -------------------------------------------------------------- batchmode

        public static void BuildAllBatch()
        {
            int exitCode = 0;
            try
            {
                BuildAll();
                Debug.Log("[Lab7][BUILD] OK");
            }
            catch (Exception exception)
            {
                Debug.LogError("[Lab7][BUILD] FAILED: " + exception);
                exitCode = 1;
            }

            EditorApplication.Exit(exitCode);
        }

        public static void BuildAssetsOnlyBatch()
        {
            int exitCode = 0;
            try
            {
                ConfigureProject();
                CleanTemplateContent();
                Lab7AssetFactory.RebuildEverything();
                Debug.Log("[Lab7][ASSETS] OK");
            }
            catch (Exception exception)
            {
                Debug.LogError("[Lab7][ASSETS] FAILED: " + exception);
                exitCode = 1;
            }

            EditorApplication.Exit(exitCode);
        }

        public static void BuildPart1Batch()
        {
            int exitCode = 0;
            try
            {
                Lab7SceneBuilder.BuildPart1();
                ConfigureBuildSettings(new[] { Lab7Paths.Part1Scene, Lab7Paths.Part2Scene });
                Debug.Log("[Lab7][PART1] OK");
            }
            catch (Exception exception)
            {
                Debug.LogError("[Lab7][PART1] FAILED: " + exception);
                exitCode = 1;
            }

            EditorApplication.Exit(exitCode);
        }

        public static void BuildPart2Batch()
        {
            int exitCode = 0;
            try
            {
                Lab7SceneBuilder.BuildPart2();
                ConfigureBuildSettings(new[] { Lab7Paths.Part1Scene, Lab7Paths.Part2Scene });
                Debug.Log("[Lab7][PART2] OK");
            }
            catch (Exception exception)
            {
                Debug.LogError("[Lab7][PART2] FAILED: " + exception);
                exitCode = 1;
            }

            EditorApplication.Exit(exitCode);
        }

        public static void ValidateBatch()
        {
            int exitCode = 0;
            try
            {
                bool ok = Lab7Validation.RunAll(logToConsole: true);
                Debug.Log("[Lab7][VALIDATE] " + (ok ? "OK" : "FAILED"));
                exitCode = ok ? 0 : 1;
            }
            catch (Exception exception)
            {
                Debug.LogError("[Lab7][VALIDATE] EXCEPTION: " + exception);
                exitCode = 1;
            }

            EditorApplication.Exit(exitCode);
        }

        // --------------------------------------------------------------- settings

        private static void ConfigureProject()
        {
            PlayerSettings.productName = "Лабораторная 7";
            PlayerSettings.companyName = "ComputerMultimediaSystems";
            PlayerSettings.colorSpace = ColorSpace.Linear;
            SetActiveInputHandling(2); // 0 = legacy, 1 = Input System, 2 = both
        }

        private static void SetActiveInputHandling(int value)
        {
            var settings = AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset");
            if (settings == null || settings.Length == 0)
            {
                Debug.LogWarning("[Lab7] ProjectSettings.asset не найден — input handling не изменён.");
                return;
            }

            var serialized = new SerializedObject(settings[0]);
            SerializedProperty property = serialized.FindProperty("activeInputHandler");
            if (property == null)
            {
                Debug.LogWarning("[Lab7] Поле activeInputHandler отсутствует в этой версии Unity.");
                return;
            }

            if (property.intValue != value)
            {
                property.intValue = value;
                serialized.ApplyModifiedProperties();
                AssetDatabase.SaveAssets();
                Debug.Log("[Lab7] activeInputHandler = 2 (Both: Input Manager + Input System).");
            }
        }

        private static void CleanTemplateContent()
        {
            foreach (string asset in new[]
                     {
                         "Assets/Scenes/SampleScene.unity",
                         "Assets/Scenes/SampleScene.unity.meta",
                         "Assets/Readme.asset",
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
            ConfigureBuildSettings(new[] { Lab7Paths.Part1Scene, Lab7Paths.Part2Scene });
        }

        private static void ConfigureBuildSettings(string[] scenes)
        {
            var list = new EditorBuildSettingsScene[scenes.Length];
            for (int i = 0; i < scenes.Length; i++)
            {
                list[i] = new EditorBuildSettingsScene(scenes[i], true);
            }

            EditorBuildSettings.scenes = list;
            Debug.Log("[Lab7] Build settings scenes = " + string.Join(", ", scenes));
        }
    }
}
