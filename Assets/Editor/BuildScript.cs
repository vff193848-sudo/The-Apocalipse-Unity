using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class BuildScript
{
    public static void BuildAndroid()
    {
        Directory.CreateDirectory("Assets/Scenes");
        const string scenePath = "Assets/Scenes/Main.unity";
        if (!File.Exists(scenePath))
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            EditorSceneManager.SaveScene(scene, scenePath);
        }
        PlayerSettings.companyName = "Eo_Nzx";
        PlayerSettings.productName = "The Apocalipse";
        PlayerSettings.bundleVersion = "0.10.20-Beta";
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.eonzx.theapocalipse.unity");
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64 | AndroidArchitecture.ARMv7;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel24;
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        EditorUserBuildSettings.buildAppBundle = false;
        Directory.CreateDirectory("build/Android");
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { scenePath },
            locationPathName = "build/Android/TheApocalipse.apk",
            target = BuildTarget.Android,
            options = BuildOptions.None,
        });
        Debug.Log("Resultado do build: " + report.summary.result);
        if (report.summary.result != UnityEditor.Build.Reporting.BuildResult.Succeeded)
            EditorApplication.Exit(1);
    }
}
