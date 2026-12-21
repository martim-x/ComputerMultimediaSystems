using UnityEngine;
using UnityEditor;
using UnityEditor.Build.Reporting;

public static class BattleExport
{
    [MenuItem("Lab 15/Экспорт/macOS")]
    public static void Mac() => Export(BuildTarget.StandaloneOSX, "Build/macOS/Battle15.app");

    [MenuItem("Lab 15/Экспорт/WebGL")]
    public static void Web()
    {
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
        Export(BuildTarget.WebGL, "Build/WebGL");
    }

    [MenuItem("Lab 15/Экспорт/Windows x64")]
    public static void Windows() => Export(BuildTarget.StandaloneWindows64, "Build/Windows/Battle15.exe");

    static void Export(BuildTarget target, string path)
    {
        var report = BuildPipeline.BuildPlayer(new[]{"Assets/Scenes/Battle15.unity"}, path, target, BuildOptions.None);
        Debug.Log("[EXPORT] " + target + " " + report.summary.result + " " + report.summary.totalSize);
        if (report.summary.result != BuildResult.Succeeded) throw new System.Exception("Build failed: " + target);
    }
}
