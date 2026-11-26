using UnityEngine;
using UnityEditor;
using System.Text;
public static class Probe2
{
    public static string Mats(string path)
    {
        var sb = new StringBuilder();
        var go = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        foreach (var r in go.GetComponentsInChildren<Renderer>(true))
        {
            sb.Append(r.name + " " + r.GetType().Name + ": ");
            foreach (var m in r.sharedMaterials) sb.Append(m == null ? "null; " : $"{m.name}({m.shader.name}, col={(m.HasProperty("_BaseColor") ? m.GetColor("_BaseColor") : (m.HasProperty("_Color")? m.GetColor("_Color"):Color.clear))}, tex={(m.mainTexture? m.mainTexture.name:"-")}); ");
            sb.AppendLine();
        }
        var bones = go.GetComponentInChildren<SkinnedMeshRenderer>(true);
        if (bones != null) { foreach (var b in bones.bones) sb.Append(b.name + ","); }
        return sb.ToString();
    }
}
