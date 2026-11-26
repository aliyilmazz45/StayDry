using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class FixPreview
{
    static void OnlyFirstVariant(string prefabPath)
    {
        var root = PrefabUtility.LoadPrefabContents(prefabPath);
        try
        {
            foreach (var rv in root.GetComponentsInChildren<StayDry.Presentation.RandomVariant>(true))
                for (int i = 0; i < rv.transform.childCount; i++) rv.transform.GetChild(i).gameObject.SetActive(i == 0);
            PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
        }
        finally { PrefabUtility.UnloadPrefabContents(root); }
    }

    public static string Go()
    {
        OnlyFirstVariant("Assets/StayDry/Prefabs/Visuals/EnvironmentArtV2.prefab");
        OnlyFirstVariant("Assets/StayDry/Prefabs/Visuals/CarArtV2.prefab");
        var scene = EditorSceneManager.GetActiveScene();
        GameObject street = null; foreach (var g in scene.GetRootGameObjects()) if (g.name == "StreetRoot") street = g;
        for (int i = street.transform.childCount - 1; i >= 0; i--) Object.DestroyImmediate(street.transform.GetChild(i).gameObject);
        var seg = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/StayDry/Prefabs/StreetSegment.prefab");
        var env = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/StayDry/Prefabs/EnvironmentSegment.prefab");
        for (int i = 0; i < 34; i++)
        {
            var s = (GameObject)PrefabUtility.InstantiatePrefab(seg, street.transform); s.name = $"StreetSegment_{i:00}"; s.transform.localPosition = new Vector3(0, 0, -16 + i * 4);
            foreach (var c in s.GetComponentsInChildren<Collider>()) c.enabled = false; // preview only; runtime pool owns walkable colliders
        }
        for (int i = 0; i < 10; i++)
        {
            var e = (GameObject)PrefabUtility.InstantiatePrefab(env, street.transform); e.name = $"EnvironmentSegment_{i:00}"; e.transform.localPosition = new Vector3(0, 0, -12 + i * 12);
            int k = 0; foreach (var rv in e.GetComponentsInChildren<StayDry.Presentation.RandomVariant>(true)) { int pick = (i * 3 + k++ * 5) % rv.transform.childCount; for (int j = 0; j < rv.transform.childCount; j++) rv.transform.GetChild(j).gameObject.SetActive(j == pick); }
        }
        street.SetActive(true);
        // Show the entry house in edit mode too (runtime RunEntryController decides visibility).
        var entry = Object.FindFirstObjectByType<StayDry.Run.RunEntryController>();
        entry.transform.Find("EntryStage").gameObject.SetActive(true);
        // Hide the UI layer in the Scene view so screen-space canvases don't cover the street.
        Tools.visibleLayers &= ~(1 << LayerMask.NameToLayer("UI"));
        EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
        return "preview rebuilt: " + street.transform.childCount + " children";
    }
}
