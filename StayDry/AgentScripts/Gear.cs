using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

/// <summary>
/// Rain gear generated from the runner's own skinned mesh: selected body regions are copied,
/// pushed out along smoothed normals and re-skinned to the same bones, so clothing bends with
/// every animation clip. The hat is a rigid sou'wester lathe attached to the Head bone.
/// </summary>
public static class Gear
{
    sealed class Rig
    {
        public SkinnedMeshRenderer Smr; public Mesh Src; public Vector3[] V, N; public BoneWeight[] W; public string[] Bone; public Vector2[] Uv;
        public float M2U; // mesh units per metre
        public Vector3 Up, Fwd; public Dictionary<string, Vector3> P = new Dictionary<string, Vector3>();
        public float H(Vector3 v) => Vector3.Dot(v, Up); // height in mesh units
    }

    static Rig Read(SkinnedMeshRenderer smr)
    {
        var r = new Rig { Smr = smr, Src = smr.sharedMesh };
        r.V = r.Src.vertices; r.W = r.Src.boneWeights; r.Uv = r.Src.uv; var bp = r.Src.bindposes;
        r.Bone = new string[smr.bones.Length]; for (int i = 0; i < r.Bone.Length; i++) { r.Bone[i] = smr.bones[i].name; r.P[r.Bone[i]] = bp[i].inverse.MultiplyPoint(Vector3.zero); }
        // Smoothed normals welded by position so the shell has no seams cracks.
        var raw = r.Src.normals; var sum = new Dictionary<Vector3Int, Vector3>(); Vector3Int K(Vector3 v) => new Vector3Int(Mathf.RoundToInt(v.x * 2000), Mathf.RoundToInt(v.y * 2000), Mathf.RoundToInt(v.z * 2000));
        for (int i = 0; i < r.V.Length; i++) { var k = K(r.V[i]); sum[k] = (sum.TryGetValue(k, out var s) ? s : Vector3.zero) + raw[i]; }
        r.N = new Vector3[r.V.Length]; for (int i = 0; i < r.V.Length; i++) r.N[i] = sum[K(r.V[i])].normalized;
        r.Up = (r.P["Head"] - r.P["Hips"]).normalized;
        var f = r.P["LeftToeBase"] - r.P["LeftFoot"]; r.Fwd = Vector3.ProjectOnPlane(f, r.Up).normalized;
        float meshH = r.H(r.P["HeadTop_End"]) - Mathf.Min(r.H(r.P["LeftToe_End"]), r.H(r.P["LeftFoot"]));
        float worldH = smr.bones[Array.IndexOf(r.Bone, "HeadTop_End")].position.y - smr.bones[Array.IndexOf(r.Bone, "LeftFoot")].position.y;
        r.M2U = meshH / Mathf.Max(.01f, worldH);
        return r;
    }

    static string Dom(Rig r, int i) => r.Bone[r.W[i].boneIndex0];

    /// <summary>Builds and attaches a shell. include/offset decide region and thickness (metres); sub picks a submesh per triangle.</summary>
    static GameObject Shell(Rig r, string name, Func<int, bool> include, Func<int, float> offsetMetres, Func<int, int, int, int> sub, Material[] mats)
    {
        var map = new Dictionary<int, int>(); var v = new List<Vector3>(); var w = new List<BoneWeight>(); var uv = new List<Vector2>();
        var tris = new List<int>[mats.Length]; for (int s = 0; s < mats.Length; s++) tris[s] = new List<int>();
        int Map(int i) { if (map.TryGetValue(i, out var j)) return j; j = v.Count; map[i] = j; v.Add(r.V[i] + r.N[i] * offsetMetres(i) * r.M2U); w.Add(r.W[i]); uv.Add(r.Uv != null && r.Uv.Length > i ? r.Uv[i] : Vector2.zero); return j; }
        for (int s = 0; s < r.Src.subMeshCount; s++)
        {
            var t = r.Src.GetTriangles(s);
            for (int k = 0; k < t.Length; k += 3)
            {
                int a = t[k], b = t[k + 1], c = t[k + 2]; if (!include(a) || !include(b) || !include(c)) continue;
                int sm = Mathf.Clamp(sub(a, b, c), 0, mats.Length - 1); tris[sm].Add(Map(a)); tris[sm].Add(Map(b)); tris[sm].Add(Map(c));
            }
        }
        string path = ArtKit.Gen + "/Meshes/SM_Gear_" + name + ".asset";
        var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path); bool create = mesh == null; if (create) mesh = new Mesh(); mesh.Clear(); mesh.name = name;
        mesh.SetVertices(v); mesh.boneWeights = w.ToArray(); mesh.bindposes = r.Src.bindposes; mesh.SetUVs(0, uv);
        mesh.subMeshCount = mats.Length; for (int s = 0; s < mats.Length; s++) mesh.SetTriangles(tris[s], s);
        mesh.RecalculateNormals(); mesh.RecalculateBounds();
        if (create) AssetDatabase.CreateAsset(mesh, path); else EditorUtility.SetDirty(mesh);
        var go = new GameObject(name); go.transform.SetParent(r.Smr.transform.parent, false);
        go.transform.localPosition = r.Smr.transform.localPosition; go.transform.localRotation = r.Smr.transform.localRotation; go.transform.localScale = r.Smr.transform.localScale;
        var smr = go.AddComponent<SkinnedMeshRenderer>(); smr.bones = r.Smr.bones; smr.rootBone = r.Smr.rootBone; smr.sharedMesh = mesh; smr.sharedMaterials = mats; smr.updateWhenOffscreen = false;
        return go;
    }

    static float Avg(Rig r, int a, int b, int c) => (r.H(r.V[a]) + r.H(r.V[b]) + r.H(r.V[c])) / 3f;

    public static void Raincoat(SkinnedMeshRenderer body, Material coat, Material band, bool hood, Material hoodMat)
    {
        var r = Read(body);
        float hip = r.H(r.P["LeftUpLeg"]), knee = r.H(r.P["LeftLeg"]), hem = knee + .2f * (hip - knee);
        var torso = new HashSet<string> { "Hips", "Spine", "Spine1", "Spine2", "Neck", "LeftShoulder", "RightShoulder", "LeftArm", "RightArm", "LeftForeArm", "RightForeArm" };
        Vector3 lw = r.P["LeftHand"], rw = r.P["RightHand"]; float cuff = .055f * r.M2U;
        bool In(int i) { string b = Dom(r, i); if (torso.Contains(b)) return true; if (b == "LeftUpLeg" || b == "RightUpLeg") return r.H(r.V[i]) > hem; return false; }
        float Off(int i)
        {
            string b = Dom(r, i); float h = r.H(r.V[i]);
            if (b == "Neck") return .03f;
            if (b.EndsWith("UpLeg") || (b == "Hips" && h < hip)) { float t = Mathf.Clamp01((h - hem) / Mathf.Max(1e-4f, hip - hem)); return .02f + .03f * (1 - t); }
            if (b.EndsWith("ForeArm")) { float d = Mathf.Min((r.V[i] - lw).magnitude, (r.V[i] - rw).magnitude); return d < cuff ? .02f : .015f; }
            return .018f;
        }
        float bandLo = hem + .08f * (hip - hem), bandHi = hem + .2f * (hip - hem);
        int Sub(int a, int b, int c)
        {
            float h = Avg(r, a, b, c); if (h > bandLo && h < bandHi) return 1;
            foreach (int i in new[] { a, b, c }) if (Dom(r, i).EndsWith("ForeArm") && Mathf.Min((r.V[i] - lw).magnitude, (r.V[i] - rw).magnitude) < cuff) return 1;
            return 0;
        }
        Shell(r, "Raincoat", In, Off, Sub, new[] { coat, band });
        if (hood)
        {
            Vector3 hc = r.P["Head"] + r.Up * (.06f * r.M2U);
            bool InHood(int i) { if (Dom(r, i) != "Head") return false; var d = r.V[i] - hc; return Vector3.Dot(d, r.Fwd) < .055f * r.M2U && r.H(r.V[i]) > r.H(r.P["Head"]) - .03f * r.M2U; }
            Shell(r, "RaincoatHood", InHood, i => .05f, (a, b, c) => 0, new[] { hoodMat });
        }
    }

    public static void Footwear(SkinnedMeshRenderer body, bool boots, Material upper, Material sole, Material accent)
    {
        var r = Read(body);
        float ankle = r.H(r.P["LeftFoot"]), knee = r.H(r.P["LeftLeg"]);
        float top = boots ? ankle + .62f * (knee - ankle) : ankle + .09f * r.M2U;
        float cuffLo = boots ? top - .12f * (top - ankle) : top;
        float floor = float.MaxValue; for (int i = 0; i < r.V.Length; i++) { var b = Dom(r, i); if (b.Contains("Foot") || b.Contains("Toe")) floor = Mathf.Min(floor, r.H(r.V[i])); }
        bool In(int i) { var b = Dom(r, i); if (b.Contains("Foot") || b.Contains("Toe")) return true; if (b == "LeftLeg" || b == "RightLeg") return r.H(r.V[i]) < top; return false; }
        float Off(int i) { float h = r.H(r.V[i]); if (boots) return h > cuffLo ? .03f : .018f; return .014f; }
        float soleTop = floor + (boots ? .025f : .014f) * r.M2U;
        int Sub(int a, int b, int c) { float h = Avg(r, a, b, c); if (h < soleTop) return 1; if (boots && h > cuffLo) return 2; if (!boots && h > ankle - .01f * r.M2U && h < ankle + .015f * r.M2U) return 2; return 0; }
        Shell(r, boots ? "RainBoots" : "Sneakers", In, Off, Sub, new[] { upper, sole, accent });
    }

    static Mesh Lathe(string name, float crownR, float crownH, Func<float, float> brimR, Func<float, float> brimY)
    {
        string path = ArtKit.Gen + "/Meshes/SM_Gear_" + name + ".asset";
        var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path); bool create = mesh == null; if (create) mesh = new Mesh(); mesh.Clear(); mesh.name = name;
        int seg = 48; var v = new List<Vector3>(); var main = new List<Int32>(); var band = new List<int>();
        Vector2[] crown = { new Vector2(1f, 0), new Vector2(1.03f, .3f), new Vector2(.98f, .62f), new Vector2(.8f, .86f), new Vector2(.45f, .99f), new Vector2(0, 1.02f) };
        int Ring(Func<float, Vector3> p) { int start = v.Count; for (int s = 0; s <= seg; s++) v.Add(p(s * Mathf.PI * 2 / seg)); return start; }
        void Strip(int a, int b, List<int> into, bool flip) { for (int s = 0; s < seg; s++) { int a0 = a + s, a1 = a + s + 1, b0 = b + s, b1 = b + s + 1; if (!flip) into.AddRange(new[] { a0, b0, a1, a1, b0, b1 }); else into.AddRange(new[] { a0, a1, b0, a1, b1, b0 }); } }
        Vector3 P(float r, float y, float th) => new Vector3(Mathf.Sin(th) * r, y, Mathf.Cos(th) * r);
        // Crown (outside + inside so it reads from below).
        int prev = -1;
        for (int k = 0; k < crown.Length; k++) { var c = crown[k]; int ring = Ring(th => P(c.x * crownR, c.y * crownH, th)); if (prev >= 0) Strip(prev, ring, main, false); prev = ring; }
        // Hat band just above the brim.
        int b0 = Ring(th => P(crownR * 1.012f, .02f, th)), b1 = Ring(th => P(crownR * 1.022f, .055f, th)); Strip(b0, b1, band, false);
        // Brim: sou'wester, longer and drooping at the back. Upper and lower faces + rolled edge.
        int i0 = Ring(th => P(crownR, 0, th));
        int i1 = Ring(th => P(Mathf.Lerp(crownR, brimR(th), .55f), brimY(th) * .45f, th));
        int i2 = Ring(th => P(brimR(th), brimY(th), th));
        int i3 = Ring(th => P(brimR(th) + .008f, brimY(th) - .012f, th));
        Strip(i0, i1, main, false); Strip(i1, i2, main, false); Strip(i2, i3, main, false);

        mesh.SetVertices(v); mesh.subMeshCount = 2; mesh.SetTriangles(main, 0); mesh.SetTriangles(band, 1); mesh.RecalculateNormals(); mesh.RecalculateBounds();
        if (create) AssetDatabase.CreateAsset(mesh, path); else EditorUtility.SetDirty(mesh);
        return mesh;
    }

    public static void Souwester(Transform head, Transform headTop, Transform facing, Material hat, Material band)
    {
        // th = 0 faces the character's forward; brim grows towards the back (th = PI).
        var mesh = Lathe("Souwester", .128f, .125f, th => Mathf.Lerp(.185f, .25f, (1 - Mathf.Cos(th)) * .5f), th => Mathf.Lerp(-.015f, -.075f, (1 - Mathf.Cos(th)) * .5f));
        var go = new GameObject("RainHat"); go.transform.SetParent(head, false);
        go.transform.position = Vector3.Lerp(head.position, headTop.position, .6f) - facing.forward * .012f;
        go.transform.rotation = Quaternion.LookRotation(facing.forward, Vector3.up) * Quaternion.Euler(-7, 0, 0);
        var ls = head.lossyScale; go.transform.localScale = new Vector3(1 / ls.x, 1 / ls.y, 1 / ls.z);
        go.AddComponent<MeshFilter>().sharedMesh = mesh; var r = go.AddComponent<MeshRenderer>(); r.sharedMaterials = new[] { hat, band };
    }
}
