using System.Collections.Generic;
using System.Linq;
using UnityEngine;
public static class Perf
{
    public static string Count()
    {
        var by = new Dictionary<string, (int r, int sub, long tri, int shadow)>();
        foreach (var r in Object.FindObjectsByType<Renderer>(FindObjectsSortMode.None))
        {
            if (!r.enabled || !r.gameObject.activeInHierarchy || r is ParticleSystemRenderer) continue;
            Mesh m = r is SkinnedMeshRenderer s ? s.sharedMesh : r.GetComponent<MeshFilter>()?.sharedMesh; if (m == null) continue;
            var t = r.transform; string key = t.name; while (t.parent != null) { t = t.parent; if (t.name.Contains("Segment") || t.name.StartsWith("Vehicle") || t.name.StartsWith("Puddle") || t.name.StartsWith("Player") || t.name.StartsWith("Coin") || t.name.StartsWith("Splash") || t.name.StartsWith("Runner")) { key = t.name.Split('(')[0]; break; } key = t.name; }
            long tri = 0; for (int i = 0; i < m.subMeshCount; i++) tri += m.GetIndexCount(i) / 3;
            var v = by.TryGetValue(key, out var e) ? e : (0, 0, 0L, 0); by[key] = (v.Item1 + 1, v.Item2 + m.subMeshCount, v.Item3 + tri, v.Item4 + (r.shadowCastingMode != UnityEngine.Rendering.ShadowCastingMode.Off ? 1 : 0));
        }
        return string.Join("\n", by.OrderByDescending(k => k.Value.tri).Take(14).Select(k => $"{k.Key}: renderers={k.Value.r} submeshes={k.Value.sub} tris={k.Value.tri} shadowCasters={k.Value.shadow}"));
    }
}
