using UnityEngine;
using UnityEditor;
using System.Text;
public static class Probe
{
    public static string Models(string folder)
    {
        var sb = new StringBuilder();
        foreach (var guid in AssetDatabase.FindAssets("t:Model", new[] { folder }))
        {
            var path = AssetDatabase.GUIDToAssetPath(guid);
            var go = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            var inst = (GameObject)Object.Instantiate(go);
            var b = new Bounds(); bool first = true;
            foreach (var r in inst.GetComponentsInChildren<Renderer>()) { if (first) { b = r.bounds; first = false; } else b.Encapsulate(r.bounds); }
            var clips = new System.Collections.Generic.List<string>();
            foreach (var a in AssetDatabase.LoadAllAssetsAtPath(path)) if (a is AnimationClip c && !c.name.StartsWith("__preview")) clips.Add(c.name + ":" + c.length.ToString("0.00"));
            var kids = new System.Collections.Generic.List<string>(); foreach (Transform t in inst.transform) kids.Add(t.name);
            sb.AppendLine($"{System.IO.Path.GetFileName(path)} c={b.center} s={b.size} kids=[{string.Join(",", kids)}] clips=[{string.Join(",", clips)}]");
            Object.DestroyImmediate(inst);
        }
        return sb.ToString();
    }
}
