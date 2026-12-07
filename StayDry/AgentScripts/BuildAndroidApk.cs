public static class BuildAndroidApk
{
    public static string PrepareTestUpdate()
    {
        UnityEditor.PlayerSettings.bundleVersion="0.1.1";
        UnityEditor.PlayerSettings.Android.bundleVersionCode=2;
        UnityEditor.AssetDatabase.SaveAssets();
        return "Prepared 0.1.1 (2)";
    }
    public static string Build()
    {
        return StayDry.EditorTools.AndroidTestBuild.Build();
    }
}
