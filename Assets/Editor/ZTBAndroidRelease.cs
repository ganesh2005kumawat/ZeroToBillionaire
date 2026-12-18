using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using System.IO;
public static class ZTBAndroidRelease
{
    [MenuItem("ZTB/Android/Configure Android Release")]
    public static void Configure(){EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android,BuildTarget.Android);PlayerSettings.companyName="Independent Studio";PlayerSettings.productName="Zero To Billionaire";PlayerSettings.bundleVersion="0.1.0";PlayerSettings.defaultInterfaceOrientation=UIOrientation.LandscapeLeft;PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android,"com.independentstudio.zerotobillionaire");PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARM64;PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android,ScriptingImplementation.IL2CPP);PlayerSettings.Android.minSdkVersion=AndroidSdkVersions.AndroidApiLevel26;EditorUserBuildSettings.androidBuildSystem=AndroidBuildSystem.Gradle;}
    [MenuItem("ZTB/Android/Build Development APK")]
    public static void BuildDevelopmentAPK(){Configure();string scene="Assets/Scenes/BusinessDistrict.unity";if(!File.Exists(scene)){Debug.LogError("Scene missing. Run ZTB > Build Ultimate First Playable.");return;}Directory.CreateDirectory("Builds/Android");var o=new BuildPlayerOptions{scenes=new[]{scene},locationPathName="Builds/Android/ZeroToBillionaire-dev.apk",target=BuildTarget.Android,options=BuildOptions.Development};var r=BuildPipeline.BuildPlayer(o);Debug.Log("Android build result: "+r.summary.result);}
}
