using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
public static class Tune
{
    public static string Go(float lateral, float fov, float far, float shadowDistance)
    {
        var cam = GameObject.Find("MainCamera"); var rc = cam.GetComponent<StayDry.Presentation.RunnerCamera>();
        var so = new SerializedObject(rc); so.FindProperty("lateralFollow").floatValue = lateral; so.ApplyModifiedPropertiesWithoutUndo();
        var c = cam.GetComponent<Camera>(); c.fieldOfView = fov; c.farClipPlane = far; EditorUtility.SetDirty(c);
        var coins = Object.FindFirstObjectByType<StayDry.Economy.RunCoinController>(); var cs = new SerializedObject(coins); cs.FindProperty("roadLines").boolValue = true; cs.ApplyModifiedPropertiesWithoutUndo();
        string log = "";
        foreach (var guid in AssetDatabase.FindAssets("t:UniversalRenderPipelineAsset"))
        {
            var a = AssetDatabase.LoadAssetAtPath<UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset>(AssetDatabase.GUIDToAssetPath(guid));
            a.shadowDistance = shadowDistance; EditorUtility.SetDirty(a); log += a.name + " ";
        }
        AssetDatabase.SaveAssets();
        var s = cam.scene; EditorSceneManager.MarkSceneDirty(s); EditorSceneManager.SaveScene(s);
        return "tuned " + log;
    }
}
