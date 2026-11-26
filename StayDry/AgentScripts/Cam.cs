using UnityEngine;
using UnityEditor;
public static class Cam
{
    public static string Set(float y, float z, float look, float fov)
    {
        var cam = GameObject.Find("MainCamera"); var rc = cam.GetComponent<StayDry.Presentation.RunnerCamera>();
        var so = new SerializedObject(rc); so.FindProperty("offset").vector3Value = new Vector3(0, y, z); so.FindProperty("lookAhead").floatValue = look; so.ApplyModifiedProperties();
        cam.GetComponent<Camera>().fieldOfView = fov; rc.Snap();
        if (!Application.isPlaying) { EditorUtility.SetDirty(cam); UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(cam.scene); UnityEditor.SceneManagement.EditorSceneManager.SaveScene(cam.scene); }
        return "ok";
    }
}
