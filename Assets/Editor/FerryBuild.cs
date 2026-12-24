using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using System.IO;

public static class FerryBuild
{
    const string Scene = "Assets/Scenes/Ferry.unity";

    [MenuItem("GYH/Open Ferry")]
    public static void OpenScene()
    {
        if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            EditorSceneManager.OpenScene(Scene);
    }

    [MenuItem("GYH/Build Android APK")]
    public static void Android()
    {
        if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
            throw new System.InvalidOperationException("Switch to Android in Build Profiles first.");

        PlayerSettings.productName = "귀야행";
        var target = UnityEditor.Build.NamedBuildTarget.Android;
        PlayerSettings.SetScriptingBackend(target, ScriptingImplementation.IL2CPP);
        PlayerSettings.SetApplicationIdentifier(target, "com.gyh.ferry");
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
        PlayerSettings.Android.targetSdkVersion = (AndroidSdkVersions)36;
        PlayerSettings.Android.bundleVersionCode = 63;
        PlayerSettings.Android.useCustomKeystore = false;
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
        PlayerSettings.allowedAutorotateToPortrait = false;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
        PlayerSettings.allowedAutorotateToLandscapeLeft = true;
        PlayerSettings.allowedAutorotateToLandscapeRight = true;
        EditorUserBuildSettings.buildAppBundle = false;
        EditorUserBuildSettings.exportAsGoogleAndroidProject = false;
        Directory.CreateDirectory("Builds/Android");
        var report = BuildPipeline.BuildPlayer(new[] { Scene }, "Builds/Android/GYH.apk",
                                               BuildTarget.Android, BuildOptions.None);
        if (report.summary.result != BuildResult.Succeeded)
            throw new System.Exception("Android build failed: " + report.summary.result);
    }

    [MenuItem("GYH/Build Windows")]
    public static void Windows()
    {
        Directory.CreateDirectory("Builds/Windows");
        var report=BuildPipeline.BuildPlayer(new []{Scene}, "Builds/Windows/GYH.exe",
                                             BuildTarget.StandaloneWindows64, BuildOptions.None);
        if (report.summary.result!=BuildResult.Succeeded)
            throw new System.Exception("Ferry build failed: "+report.summary.result);
    }
}
