#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class ShooterBatch
{
    public static void BuildScene() => ShooterSceneSetup.BuildScene();

    public static void BuildSceneAndLinux()
    {
        ShooterSceneSetup.BuildScene();
        BuildLinux();
    }

    public static void BuildSceneAndWebGL()
    {
        ShooterSceneSetup.BuildScene();
        BuildWebGL();
    }

    public static void BuildSceneLinuxAndWebGL()
    {
        ShooterSceneSetup.BuildScene();
        BuildLinux();
        BuildWebGL();
    }

    public static void BuildLinux()
    {
        PlayerSettings.runInBackground = true;
        PlayerSettings.productName = "shooter3d";
        var r = BuildPipeline.BuildPlayer(
            new[] { "Assets/Scenes/Shooter3D.unity" },
            "Build/Linux/Shooter3D.x86_64",
            BuildTarget.StandaloneLinux64,
            BuildOptions.None);
        Debug.Log("[Shooter3D] Linux build: " + r.summary.result);
        if (r.summary.result != BuildResult.Succeeded) EditorApplication.Exit(1);
    }

    public static void BuildWebGL()
    {
        PlayerSettings.runInBackground = true;
        PlayerSettings.productName = "shooter3d";
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
        PlayerSettings.WebGL.decompressionFallback = false;
        PlayerSettings.WebGL.dataCaching = true;
        PlayerSettings.defaultWebScreenWidth = 1280;
        PlayerSettings.defaultWebScreenHeight = 720;
        PlayerSettings.WebGL.exceptionSupport = WebGLExceptionSupport.ExplicitlyThrownExceptionsOnly;
        var r = BuildPipeline.BuildPlayer(
            new[] { "Assets/Scenes/Shooter3D.unity" },
            "Build/WebGL",
            BuildTarget.WebGL,
            BuildOptions.None);
        Debug.Log("[Shooter3D] WebGL build: " + r.summary.result);
        if (r.summary.result != BuildResult.Succeeded) EditorApplication.Exit(1);
    }
}
#endif
