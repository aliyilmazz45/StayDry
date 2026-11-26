using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class FixScene
{
    public static string Player()
    {
        var p = GameObject.Find("PlayerRoot");
        var vr = p.transform.Find("VisualRoot");
        string log = "";
        for (int i = vr.childCount - 1; i >= 0; i--)
        {
            var c = vr.GetChild(i).gameObject;
            if (!PrefabUtility.IsPartOfPrefabInstance(c) || PrefabUtility.IsAddedGameObjectOverride(c)) { log += "removed " + c.name + "; "; Object.DestroyImmediate(c); }
        }
        var slot = p.GetComponent<StayDry.Presentation.VisualSlot>();
        var so = new SerializedObject(slot);
        foreach (var n in new[] { "currentVisual", "visualPrefab" }) PrefabUtility.RevertPropertyOverride(so.FindProperty(n), InteractionMode.AutomatedAction);
        var pres = p.GetComponent<StayDry.Presentation.CharacterPresentation>();
        PrefabUtility.RevertPropertyOverride(new SerializedObject(pres).FindProperty("outfitPrefabs"), InteractionMode.AutomatedAction);
        so.Update();
        log += "current=" + so.FindProperty("currentVisual").objectReferenceValue;
        EditorSceneManager.MarkSceneDirty(p.scene); EditorSceneManager.SaveScene(p.scene);
        return log;
    }
}
