#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class BBSBuild
{
    [MenuItem("BBS/Configure Android + Build APK")]
    public static void ConfigureAndBuild()
    {
        ConfigureAndroid();
        BuildApk();
    }

    [MenuItem("BBS/Configure Android (Firestick)")]
    public static void ConfigureAndroid()
    {
        PlayerSettings.companyName = "Joshes Boss Games";
        PlayerSettings.productName = "BOSS BATTLE SIMULATOR";
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.joshesbossgames.bbs");
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.allowedAutorotateToPortrait = false;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
        PlayerSettings.allowedAutorotateToLandscapeLeft = true;
        PlayerSettings.allowedAutorotateToLandscapeRight = true;
        PlayerSettings.Android.androidTVCompatibility = true;
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        EditorUserBuildSettings.buildAppBundle = false;
        Debug.Log("BBS: Android/Firestick settings configured.");
    }

    [MenuItem("BBS/Build APK")]
    public static void BuildApk()
    {
        string[] scenes = EditorBuildSettingsScene.GetActiveSceneList(EditorBuildSettings.scenes);
        if (scenes == null || scenes.Length == 0)
        {
            Debug.LogError("BBS: No enabled scenes in Build Settings.");
            return;
        }

        string buildDir = "Builds/Android";
        if (!System.IO.Directory.Exists(buildDir)) System.IO.Directory.CreateDirectory(buildDir);
        string location = System.IO.Path.Combine(buildDir, "BOSS-BATTLE-SIMULATOR.apk");

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = location,
            target = BuildTarget.Android,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        Debug.Log("BBS: Build result " + report.summary.result + " -> " + location);
    }

    [MenuItem("BBS/Configure iOS")]
    public static void ConfigureIOS()
    {
        PlayerSettings.companyName = "Joshes Boss Games";
        PlayerSettings.productName = "BOSS BATTLE SIMULATOR";
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.iOS, "com.joshesbossgames.bbs");
        PlayerSettings.iOS.targetDevice = iOSTargetDevice.iPhoneAndiPad;
        PlayerSettings.iOS.sdkVersion = iOSSdkVersion.DeviceSDK;
        PlayerSettings.iOS.targetOSVersionString = "13.0";
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.iOS, ScriptingImplementation.IL2CPP);
        PlayerSettings.iOS.appleEnableAutomaticSigning = false;
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
        PlayerSettings.allowedAutorotateToPortrait = false;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
        PlayerSettings.allowedAutorotateToLandscapeLeft = true;
        PlayerSettings.allowedAutorotateToLandscapeRight = true;
        Debug.Log("BBS: iOS settings configured.");
    }

    public static void BuildIOSXcode()
    {
        ConfigureIOS();
        string[] scenes = EditorBuildSettingsScene.GetActiveSceneList(EditorBuildSettings.scenes);
        if (scenes == null || scenes.Length == 0)
        {
            Debug.LogError("BBS: No enabled scenes in Build Settings.");
            EditorApplication.Exit(1);
            return;
        }

        string buildDir = "build/iOS";
        if (!System.IO.Directory.Exists(buildDir)) System.IO.Directory.CreateDirectory(buildDir);

        BuildPlayerOptions options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = buildDir,
            target = BuildTarget.iOS,
            options = BuildOptions.None
        };

        BuildReport report = BuildPipeline.BuildPlayer(options);
        Debug.Log("BBS: iOS build result " + report.summary.result + " -> " + buildDir);
        if (report.summary.result != BuildResult.Succeeded)
        {
            EditorApplication.Exit(1);
            return;
        }
        Debug.Log("Build succeeded!");
    }
}
#endif
