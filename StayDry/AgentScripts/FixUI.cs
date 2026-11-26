using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
public static class FixUI
{
    static void Stretch(Transform b, float left, float right, TextAnchor a)
    {
        var t = b.GetComponentInChildren<Text>(true); if (t == null) return; var r = (RectTransform)t.transform;
        r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = new Vector2(left, 0); r.offsetMax = new Vector2(-right, 0); t.alignment = a;
        t.horizontalOverflow = HorizontalWrapMode.Wrap; t.verticalOverflow = VerticalWrapMode.Overflow;
        PrefabUtility.RecordPrefabInstancePropertyModifications(r); PrefabUtility.RecordPrefabInstancePropertyModifications(t);
    }
    static CanvasGroup Group(Transform t) { var g = t.GetComponent<CanvasGroup>(); if (g == null) g = t.gameObject.AddComponent<CanvasGroup>(); return g; }
    public static string Go()
    {
        var card = GameObject.Find("BoostPreparationCanvas").transform.Find("PreparationOverlay/SafeArea/PreparationCard");
        for (int i = 0; i < 5; i++) Stretch(card.Find("Boost" + i), 22, 12, TextAnchor.MiddleLeft);
        foreach (var n in new[] { "ClearSelection", "StartRun", "Cancel", "OpenShop" }) Stretch(card.Find(n), 6, 6, TextAnchor.MiddleCenter);
        var clear = card.Find("ClearSelection").GetComponentInChildren<Text>(true); clear.text = "Temizle"; PrefabUtility.RecordPrefabInstancePropertyModifications(clear);
        var flowGo = GameObject.Find("RunFlowCanvas");
        var nav = flowGo.transform.Find("SafeArea/PreparationNavigation"); var nr = (RectTransform)nav;
        nr.anchorMin = nr.anchorMax = new Vector2(0, 1); nr.pivot = new Vector2(0, 1); nr.anchoredPosition = new Vector2(14, -14); nr.sizeDelta = new Vector2(150, 46);
        var flow = flowGo.GetComponentInChildren<StayDry.Run.RunFlowController>(true) ?? Object.FindFirstObjectByType<StayDry.Run.RunFlowController>();
        var hud = GameObject.Find("HealthHudCanvas").transform; var ctl = GameObject.Find("RunControlsCanvas").transform;
        var groups = new[] { Group(hud.Find("SafeArea/HealthCard")), Group(hud.Find("SafeArea/CoinCounter")), Group(ctl.Find("SafeArea/RightUmbrellaControls")) };
        var prep = Group(GameObject.Find("BoostPreparationCanvas").transform.Find("PreparationOverlay"));
        var so = new SerializedObject(flow); var arr = so.FindProperty("gameplayGroups"); arr.arraySize = groups.Length; for (int i = 0; i < groups.Length; i++) arr.GetArrayElementAtIndex(i).objectReferenceValue = groups[i];
        so.FindProperty("preparationGroup").objectReferenceValue = prep; so.ApplyModifiedPropertiesWithoutUndo();
        var sc = EditorSceneManager.GetActiveScene(); EditorSceneManager.MarkSceneDirty(sc); EditorSceneManager.SaveScene(sc);
        return "ok " + flow.name;
    }
}
