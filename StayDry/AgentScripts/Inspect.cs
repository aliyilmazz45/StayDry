using UnityEngine;
using UnityEditor;
using System.Text;
public static class Inspect
{
    static void Dump(Transform t, int d, StringBuilder sb, int maxDepth)
    {
        var comps = t.GetComponents<Component>();
        var names = new System.Collections.Generic.List<string>();
        foreach (var c in comps) if (c != null && !(c is Transform)) names.Add(c.GetType().Name);
        var r = t.GetComponent<Renderer>();
        string b = r != null ? $" bounds c={r.bounds.center} s={r.bounds.size}" : "";
        sb.AppendLine(new string(' ', d * 2) + t.name + (t.gameObject.activeSelf ? "" : " [off]") + $" lp={t.localPosition} lr={t.localEulerAngles} ls={t.localScale} [{string.Join(",", names)}]" + b);
        if (d < maxDepth) foreach (Transform c in t) Dump(c, d + 1, sb, maxDepth);
    }
    public static string Prefab(string path, int depth)
    {
        var root = PrefabUtility.LoadPrefabContents(path);
        var sb = new StringBuilder();
        Dump(root.transform, 0, sb, depth);
        PrefabUtility.UnloadPrefabContents(root);
        return sb.ToString();
    }
    public static string SceneObj(string name, int depth)
    {
        var go = GameObject.Find(name);
        if (go == null) return "missing";
        var sb = new StringBuilder(); Dump(go.transform, 0, sb, depth); return sb.ToString();
    }
}
