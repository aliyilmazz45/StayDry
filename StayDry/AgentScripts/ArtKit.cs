using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEditor;

/// <summary>Editor-side helpers to generate textures, materials and box meshes as assets.</summary>
public static class ArtKit
{
    public const string Gen = "Assets/StayDry/Art/Generated";
    public static void Dirs()
    {
        foreach (var d in new[] { Gen, Gen + "/Textures", Gen + "/Materials", Gen + "/Meshes" })
            if (!AssetDatabase.IsValidFolder(d)) { var p = Path.GetDirectoryName(d).Replace('\\', '/'); AssetDatabase.CreateFolder(p, Path.GetFileName(d)); }
    }

    public static float Hash(int x, int y, int s = 0) { unchecked { int h = x * 374761393 + y * 668265263 + s * 982451653; h = (h ^ (h >> 13)) * 1274126177; return ((h ^ (h >> 16)) & 0xffff) / 65535f; } }
    public static float Noise(float x, float y, int s = 0)
    {
        int xi = Mathf.FloorToInt(x), yi = Mathf.FloorToInt(y); float fx = x - xi, fy = y - yi; fx = fx * fx * (3 - 2 * fx); fy = fy * fy * (3 - 2 * fy);
        float a = Hash(xi, yi, s), b = Hash(xi + 1, yi, s), c = Hash(xi, yi + 1, s), d = Hash(xi + 1, yi + 1, s);
        return Mathf.Lerp(Mathf.Lerp(a, b, fx), Mathf.Lerp(c, d, fx), fy);
    }

    public static Texture2D Tex(string name, int size, Func<int, int, Color> f, bool normal = false)
    {
        Dirs();
        var t = new Texture2D(size, size, TextureFormat.RGBA32, true);
        var px = new Color[size * size];
        for (int y = 0; y < size; y++) for (int x = 0; x < size; x++) px[y * size + x] = f(x, y);
        t.SetPixels(px); t.Apply();
        string path = $"{Gen}/Textures/{name}.png";
        File.WriteAllBytes(path, t.EncodeToPNG()); UnityEngine.Object.DestroyImmediate(t);
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
        var imp = (TextureImporter)AssetImporter.GetAtPath(path);
        imp.wrapMode = TextureWrapMode.Repeat; imp.anisoLevel = 4; imp.mipmapEnabled = true; imp.maxTextureSize = size;
        if (normal) imp.textureType = TextureImporterType.NormalMap;
        imp.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    }

    public static Material Mat(string name, Color color, float smooth, Texture2D tex = null, Color? emission = null, float metallic = 0, Texture2D normal = null, bool transparent = false)
    {
        Dirs();
        string path = $"{Gen}/Materials/{name}.mat";
        var m = AssetDatabase.LoadAssetAtPath<Material>(path);
        var shader = Shader.Find("Universal Render Pipeline/Lit");
        if (m == null) { m = new Material(shader); AssetDatabase.CreateAsset(m, path); }
        m.shader = shader;
        m.SetColor("_BaseColor", color); m.SetFloat("_Smoothness", smooth); m.SetFloat("_Metallic", metallic);
        m.SetTexture("_BaseMap", tex); m.mainTexture = tex;
        if (normal != null) { m.SetTexture("_BumpMap", normal); m.EnableKeyword("_NORMALMAP"); } else { m.SetTexture("_BumpMap", null); m.DisableKeyword("_NORMALMAP"); }
        if (emission.HasValue) { m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", emission.Value); m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None; }
        else { m.DisableKeyword("_EMISSION"); m.SetColor("_EmissionColor", Color.black); }
        if (transparent)
        {
            m.SetFloat("_Surface", 1); m.SetFloat("_Blend", 0); m.SetOverrideTag("RenderType", "Transparent");
            m.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha); m.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha); m.SetFloat("_ZWrite", 0);
            m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); m.renderQueue = 3000;
        }
        else
        {
            m.SetFloat("_Surface", 0); m.SetOverrideTag("RenderType", "Opaque"); m.SetFloat("_SrcBlend", 1); m.SetFloat("_DstBlend", 0); m.SetFloat("_ZWrite", 1);
            m.DisableKeyword("_SURFACE_TYPE_TRANSPARENT"); m.renderQueue = -1;
        }
        EditorUtility.SetDirty(m);
        return m;
    }

    /// <summary>Box mesh whose UVs are metric (world size / tile) so textures never stretch.</summary>
    public static Mesh Box(string name, Vector3 size, float tile)
    {
        Dirs();
        string path = $"{Gen}/Meshes/{name}.asset";
        var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path);
        bool create = mesh == null; if (create) mesh = new Mesh();
        mesh.Clear(); mesh.name = name;
        Vector3 h = size * .5f;
        var v = new System.Collections.Generic.List<Vector3>(); var n = new System.Collections.Generic.List<Vector3>(); var uv = new System.Collections.Generic.List<Vector2>(); var tri = new System.Collections.Generic.List<int>();
        void Face(Vector3 normal, Vector3 u, Vector3 w, float su, float sw)
        {
            int b = v.Count; Vector3 c = Vector3.Scale(normal, h);
            Vector3 du = u * (su * .5f), dw = w * (sw * .5f);
            v.Add(c - du - dw); v.Add(c + du - dw); v.Add(c + du + dw); v.Add(c - du + dw);
            for (int i = 0; i < 4; i++) n.Add(normal);
            Vector3 p0 = c - du - dw;
            foreach (var p in new[] { c - du - dw, c + du - dw, c + du + dw, c - du + dw })
            { var q = p + h; uv.Add(new Vector2(Vector3.Dot(q, u), Vector3.Dot(q, w)) / tile); }
            tri.AddRange(new[] { b, b + 2, b + 1, b, b + 3, b + 2 });
        }
        Face(Vector3.up, Vector3.right, Vector3.forward, size.x, size.z);
        Face(Vector3.down, Vector3.right, Vector3.back, size.x, size.z);
        Face(Vector3.forward, Vector3.left, Vector3.up, size.x, size.y);
        Face(Vector3.back, Vector3.right, Vector3.up, size.x, size.y);
        Face(Vector3.right, Vector3.forward, Vector3.up, size.z, size.y);
        Face(Vector3.left, Vector3.back, Vector3.up, size.z, size.y);
        mesh.SetVertices(v); mesh.SetNormals(n); mesh.SetUVs(0, uv); mesh.SetTriangles(tri, 0); mesh.RecalculateBounds(); mesh.RecalculateTangents();
        if (create) AssetDatabase.CreateAsset(mesh, path); else EditorUtility.SetDirty(mesh);
        return mesh;
    }

    public static GameObject Piece(Transform parent, string name, Mesh mesh, Material mat, Vector3 center, bool shadows = true)
    {
        var g = new GameObject(name); g.transform.SetParent(parent, false); g.transform.localPosition = center;
        g.AddComponent<MeshFilter>().sharedMesh = mesh;
        var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = mat;
        r.shadowCastingMode = shadows ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off;
        return g;
    }

    public static GameObject Model(Transform parent, string path, Vector3 pos, float yaw, float scale)
    {
        var a = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (a == null) throw new Exception("missing " + path);
        var g = (GameObject)PrefabUtility.InstantiatePrefab(a, parent);
        g.transform.localPosition = pos; g.transform.localRotation = Quaternion.Euler(0, yaw, 0); g.transform.localScale = Vector3.one * scale;
        return g;
    }

    public static GameObject SavePrefab(GameObject root, string path)
    {
        var p = PrefabUtility.SaveAsPrefabAsset(root, path);
        UnityEngine.Object.DestroyImmediate(root);
        return p;
    }

    /// <summary>Opens a behaviour prefab and swaps the VisualSlot content to a new visual prefab.</summary>
    public static void SetSlot(string behaviourPrefab, GameObject visual, string childPath = null)
    {
        var root = PrefabUtility.LoadPrefabContents(behaviourPrefab);
        try
        {
            var host = childPath == null ? root.transform : root.transform.Find(childPath);
            var slot = host.GetComponent<StayDry.Presentation.VisualSlot>();
            if (slot == null) throw new Exception("no VisualSlot on " + behaviourPrefab + "/" + childPath);
            var so = new SerializedObject(slot);
            so.FindProperty("localPosition").vector3Value = Vector3.zero;
            so.FindProperty("localEulerAngles").vector3Value = Vector3.zero;
            so.FindProperty("localScale").vector3Value = Vector3.one;
            so.ApplyModifiedPropertiesWithoutUndo();
            // Remove every stale child under VisualRoot (old nested visuals).
            var vr = slot.Root;
            for (int i = vr.childCount - 1; i >= 0; i--) UnityEngine.Object.DestroyImmediate(vr.GetChild(i).gameObject);
            so.Update(); so.FindProperty("currentVisual").objectReferenceValue = null; so.ApplyModifiedPropertiesWithoutUndo();
            slot.Replace(visual);
            // Replace() instantiates a plain clone; relink as a prefab instance so later visual edits propagate.
            var clone = slot.CurrentVisual;
            var inst = (GameObject)PrefabUtility.InstantiatePrefab(visual, vr);
            inst.transform.localPosition = Vector3.zero; inst.transform.localRotation = Quaternion.identity; inst.transform.localScale = Vector3.one;
            UnityEngine.Object.DestroyImmediate(clone);
            so.Update(); so.FindProperty("currentVisual").objectReferenceValue = inst; so.FindProperty("visualPrefab").objectReferenceValue = visual; so.ApplyModifiedPropertiesWithoutUndo();
            PrefabUtility.SaveAsPrefabAsset(root, behaviourPrefab);
        }
        finally { PrefabUtility.UnloadPrefabContents(root); }
    }
}

public static class ArtCombine
{
    /// <summary>Merges every MeshRenderer under 'group' into one child mesh with one submesh per material, then deletes the sources.</summary>
    public static GameObject ByMaterial(Transform group, string meshName, bool castShadows)
    {
        foreach (var inst in group.GetComponentsInChildren<Transform>(true))
            if (PrefabUtility.IsOutermostPrefabInstanceRoot(inst.gameObject)) PrefabUtility.UnpackPrefabInstance(inst.gameObject, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
        var groups = new Dictionary<Material, List<CombineInstance>>(); var order = new List<Material>();
        Matrix4x4 toLocal = group.worldToLocalMatrix;
        foreach (var mf in group.GetComponentsInChildren<MeshFilter>(false))
        {
            var r = mf.GetComponent<MeshRenderer>(); if (r == null || !r.enabled || mf.sharedMesh == null) continue;
            var mats = r.sharedMaterials;
            for (int s = 0; s < mf.sharedMesh.subMeshCount; s++)
            {
                var m = mats[Mathf.Min(s, mats.Length - 1)]; if (m == null) continue;
                if (!groups.TryGetValue(m, out var list)) { list = new List<CombineInstance>(); groups[m] = list; order.Add(m); }
                list.Add(new CombineInstance { mesh = mf.sharedMesh, subMeshIndex = s, transform = toLocal * mf.transform.localToWorldMatrix });
            }
        }
        var parts = new List<CombineInstance>(); var temp = new List<Mesh>();
        foreach (var m in order) { var sub = new Mesh { indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 }; sub.CombineMeshes(groups[m].ToArray(), true, true); temp.Add(sub); parts.Add(new CombineInstance { mesh = sub, transform = Matrix4x4.identity }); }
        string path = ArtKit.Gen + "/Meshes/SMC_" + meshName + ".asset";
        var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path); bool create = mesh == null; if (create) mesh = new Mesh(); mesh.Clear(); mesh.name = meshName; mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
        mesh.CombineMeshes(parts.ToArray(), false, false); mesh.RecalculateBounds(); mesh.UploadMeshData(false);
        if (create) AssetDatabase.CreateAsset(mesh, path); else EditorUtility.SetDirty(mesh);
        foreach (var t in temp) UnityEngine.Object.DestroyImmediate(t);
        for (int i = group.childCount - 1; i >= 0; i--) UnityEngine.Object.DestroyImmediate(group.GetChild(i).gameObject);
        var go = new GameObject("Combined"); go.transform.SetParent(group, false);
        go.AddComponent<MeshFilter>().sharedMesh = mesh; var mr = go.AddComponent<MeshRenderer>(); mr.sharedMaterials = order.ToArray();
        mr.shadowCastingMode = castShadows ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off;
        return go;
    }
}

public static class ArtPalette
{
    /// <summary>Box with every UV on one swatch of a horizontal palette texture (flat colours share one material).</summary>
    public static Mesh Box(string name, Vector3 size, int swatch, int swatches)
    {
        var m = ArtKit.Box(name, size, 1f); var uv = m.uv; var u = new Vector2((swatch + .5f) / swatches, .5f);
        for (int i = 0; i < uv.Length; i++) uv[i] = u; m.uv = uv; EditorUtility.SetDirty(m); return m;
    }
}
