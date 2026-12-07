using System;
using System.IO;
using StayDry.Presentation;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace StayDry.EditorTools
{
    [InitializeOnLoad]
    public static class AndroidTestBuild
    {
        private const string ScenePath="Assets/StayDry/Scenes/RunLoop.unity";
        private static readonly string ProjectRoot=Directory.GetParent(Application.dataPath).FullName;
        private static readonly string RequestPath=Path.Combine(ProjectRoot,"Temp/ShareableAndroidBuild/request.txt");
        private static readonly string BuildDirectory=Path.Combine(Directory.GetParent(ProjectRoot).FullName,"Builds");

        static AndroidTestBuild()
        {
            EditorApplication.delayCall+=RunQueuedBuild;
            EditorApplication.playModeStateChanged+=state=>
            {
                if(state==PlayModeStateChange.EnteredEditMode)
                    EditorApplication.delayCall+=RunQueuedBuild;
            };
        }

        private static void RunQueuedBuild()
        {
            if(!File.Exists(RequestPath))return;
            if(EditorApplication.isCompiling||EditorApplication.isUpdating)
            {
                EditorApplication.delayCall+=RunQueuedBuild;
                return;
            }
            if(EditorApplication.isPlayingOrWillChangePlaymode)
            {
                EditorApplication.isPlaying=false;
                return;
            }
            File.Delete(RequestPath);
            BuildAndWriteResult();
        }

        [MenuItem("StayDry/Build Android Test APK")]
        public static void BuildAndWriteResult()
        {
            if(BuildPipeline.isBuildingPlayer)return;
            Directory.CreateDirectory(BuildDirectory);
            var result=new Result{state="Building",version=PlayerSettings.bundleVersion};
            WriteResult(result);
            try
            {
                result.path=Build();
                result.sizeBytes=new FileInfo(result.path).Length;
                result.state="Succeeded";
                Debug.Log("Android test APK ready at "+result.path);
            }
            catch(Exception error)
            {
                result.state="Failed";
                result.error=error.ToString();
                Debug.LogException(error);
            }
            WriteResult(result);
        }

        public static string Build()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)
                throw new InvalidOperationException("Stop Play Mode before building.");
            if(!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Android,BuildTarget.Android))
                throw new InvalidOperationException("Android Build Support is required.");
            if(EditorUserBuildSettings.activeBuildTarget!=BuildTarget.Android)
                throw new InvalidOperationException("The active build target must be Android.");
            if(AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath)==null)
                throw new InvalidOperationException("RunLoop scene is missing.");

            var player=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/StayDry/Prefabs/Player.prefab");
            var presentation=new SerializedObject(player.GetComponent<CharacterPresentation>());
            if(Mathf.Abs(presentation.FindProperty("runningVisualScale").floatValue-1.5f)>.001f)
                throw new InvalidOperationException("The requested 1.50 runner visual scale must be imported before building.");

            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android,"com.staydry.kurukal");
            PlayerSettings.defaultInterfaceOrientation=UIOrientation.Portrait;
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android,ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARM64;
            PlayerSettings.Android.splitApplicationBinary=false;
            EditorUserBuildSettings.buildAppBundle=false;
            EditorUserBuildSettings.exportAsGoogleAndroidProject=false;
            EditorUserBuildSettings.development=false;
            EditorUserBuildSettings.allowDebugging=false;
            EditorUserBuildSettings.connectProfiler=false;

            Directory.CreateDirectory(BuildDirectory);
            string apkPath=Path.Combine(BuildDirectory,"KuruKal-Test-"+PlayerSettings.bundleVersion+".apk");
            var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes=new[]{ScenePath},
                locationPathName=apkPath,
                target=BuildTarget.Android,
                options=BuildOptions.None
            });
            var summary=report.summary;
            File.WriteAllText(Path.Combine(BuildDirectory,"unity-build-summary.txt"),
                $"result={summary.result}\nerrors={summary.totalErrors}\nwarnings={summary.totalWarnings}\nseconds={summary.totalTime.TotalSeconds:F1}\nbytes={summary.totalSize}\n");
            if(summary.result!=BuildResult.Succeeded)
                throw new InvalidOperationException($"Android build {summary.result}, errors={summary.totalErrors}, warnings={summary.totalWarnings}.");
            return apkPath;
        }

        private static void WriteResult(Result result)
        {
            File.WriteAllText(Path.Combine(BuildDirectory,"build-result.json"),JsonUtility.ToJson(result,true));
        }

        [Serializable]
        private sealed class Result
        {
            public string state,version,path,error;
            public long sizeBytes;
        }
    }
}
