using UnityEngine;
using UnityEditor;
public static class Cam2
{
    public static string Intro(float ox, float oy, float oz, float lx, float ly, float lz, float fov, bool save)
    {
        var rc = GameObject.Find("MainCamera").GetComponent<StayDry.Presentation.RunnerCamera>();
        var so = new SerializedObject(rc); so.FindProperty("introOffset").vector3Value = new Vector3(ox, oy, oz); so.FindProperty("introLookOffset").vector3Value = new Vector3(lx, ly, lz); so.FindProperty("introFieldOfView").floatValue = fov; so.ApplyModifiedProperties();
        if (save && !Application.isPlaying) { UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(rc.gameObject.scene); UnityEditor.SceneManagement.EditorSceneManager.SaveScene(rc.gameObject.scene); }
        return "ok";
    }
}
