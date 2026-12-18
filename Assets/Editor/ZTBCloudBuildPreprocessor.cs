using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using System.IO;
public class ZTBCloudBuildPreprocessor : IPreprocessBuildWithReport
{
    public int callbackOrder => -1000;
    public void OnPreprocessBuild(BuildReport report)
    {
        if (!File.Exists("Assets/Scenes/BusinessDistrict.unity")) ZTBUltimateSetup.Build();
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene("Assets/Scenes/BusinessDistrict.unity", true) };
    }
}
