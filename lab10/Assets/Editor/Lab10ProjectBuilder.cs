using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Lab10.EditorTools
{
    public static class Lab10ProjectBuilder
    {
        [MenuItem("Lab10/Собрать сцены", priority = 10)]
        public static void BuildAll()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                throw new InvalidOperationException("Остановите Play Mode перед пересборкой сцен.");
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            PlayerSettings.productName = "Обработка событий";
            Lab10AssetFactory.Rebuild();
            Lab10SceneBuilder.BuildCollisions();
            Lab10SceneBuilder.BuildTriggers();
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(Lab10SceneBuilder.CollisionScene, true),
                new EditorBuildSettingsScene(Lab10SceneBuilder.TriggerScene, true),
            };
            AssetDatabase.SaveAssets();
            OpenCollisions();
            Debug.Log("[LAB10][BUILD] OK: Столкновения, Триггеры");
        }

        public static void BuildAllBatch()
        {
            try { BuildAll(); EditorApplication.Exit(0); }
            catch (Exception error) { Debug.LogException(error); EditorApplication.Exit(1); }
        }

        [MenuItem("Lab10/Открыть «Столкновения»", priority = 20)]
        public static void OpenCollisions() => Open(Lab10SceneBuilder.CollisionScene);

        [MenuItem("Lab10/Открыть «Триггеры»", priority = 21)]
        public static void OpenTriggers() => Open(Lab10SceneBuilder.TriggerScene);

        private static void Open(string path)
        {
            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            EditorSceneManager.OpenScene(path);
        }
    }
}
