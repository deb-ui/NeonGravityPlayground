using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class WebGLBuilder
{
    [MenuItem("Neon Gravity/Build Compressed WebGL")]
    public static void Build()
    {
        if (EditorApplication.isPlaying)
            throw new InvalidOperationException("Stop Play mode before building WebGL.");

        string[] scenes = EditorBuildSettings.scenes.Where(scene => scene.enabled)
            .Select(scene => scene.path).ToArray();
        if (!scenes.Contains("Assets/Scenes/MainPlayground.unity"))
            throw new InvalidOperationException("MainPlayground must be enabled in EditorBuildSettings.");

        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback = true;
        AssetDatabase.SaveAssets();

        string output = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "WebGLBuild"));
        BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = output,
            target = BuildTarget.WebGL,
            options = BuildOptions.StrictMode | BuildOptions.DetailedBuildReport
        });
        if (report.summary.result != BuildResult.Succeeded)
            throw new InvalidOperationException("WebGL build failed: " + report.summary.result);
        if (!File.Exists(Path.Combine(output, "index.html")))
            throw new InvalidOperationException("WebGL build is missing index.html.");

        FileInfo largest = Directory.GetFiles(output, "*", SearchOption.AllDirectories)
            .Select(path => new FileInfo(path)).OrderByDescending(file => file.Length).First();
        if (largest.Length >= 50_000_000)
            throw new InvalidOperationException("Published file exceeds the 50 MB budget: " + largest.FullName);

        Debug.Log("Compressed WebGL build succeeded at " + output + "; largest file: " +
            largest.Name + " (" + largest.Length + " bytes); errors: " +
            report.summary.totalErrors + "; warnings: " + report.summary.totalWarnings);
    }
}
