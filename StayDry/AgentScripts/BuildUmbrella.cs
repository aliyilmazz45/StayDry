using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class BuildUmbrella
{
    static Color Hex(string h) { ColorUtility.TryParseHtmlString(h, out var c); return c; }
    const int Panels = 8; const float R = .76f, Apex = 1.0f, RimY = .66f;

    static Mesh SaveMesh(string name, Action<Mesh> fill)
    {
        string path = ArtKit.Gen + "/Meshes/" + name + ".asset";
        var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path); bool create = mesh == null; if (create) mesh = new Mesh(); mesh.Clear(); mesh.name = name; fill(mesh);
        if (create) AssetDatabase.CreateAsset(mesh, path); else EditorUtility.SetDirty(mesh); return mesh;
    }

    static Vector3 CanopyPoint(float a0, float a1, float u, float v)
    {
        float ang = Mathf.Lerp(a0, a1, u), between = Mathf.Sin(u * Mathf.PI);
        float r = v * R * (1 - .035f * between * v);
        float y = Apex - (Apex - RimY) * Mathf.Pow(v, 1.55f) - .035f * between * v + .045f * between * Mathf.Pow(v, 6);
        return new Vector3(Mathf.Sin(ang) * r, y, Mathf.Cos(ang) * r);
    }

    /// <summary>Submeshes: 0 outer panel A, 1 outer panel B, 2 inner A, 3 inner B, 4 rim piping.</summary>
    static Mesh Canopy()
    {
        return SaveMesh("SM_UmbrellaCanopyV3", m =>
        {
            int nu = 7, nv = 7; var v = new List<Vector3>(); var subs = new List<int>[5]; for (int i = 0; i < 5; i++) subs[i] = new List<int>();
            for (int p = 0; p < Panels; p++)
            {
                float a0 = p * Mathf.PI * 2 / Panels, a1 = (p + 1) * Mathf.PI * 2 / Panels;
                foreach (bool inner in new[] { false, true })
                {
                    int start = v.Count;
                    for (int j = 0; j <= nv; j++) for (int i = 0; i <= nu; i++)
                        {
                            float u = i / (float)nu, w = j / (float)nv * .985f; var pt = CanopyPoint(a0, a1, u, w);
                            if (inner) pt += Vector3.down * .006f;
                            v.Add(pt);
                        }
                    var list = subs[(inner ? 2 : 0) + p % 2];
                    for (int j = 0; j < nv; j++) for (int i = 0; i < nu; i++)
                        {
                            int a = start + j * (nu + 1) + i, b = a + 1, c = a + nu + 1, d = c + 1;
                            if (!inner) list.AddRange(new[] { a, b, c, b, d, c }); else list.AddRange(new[] { a, c, b, b, c, d });
                        }
                }
                // Rim piping: a thin band along the scalloped edge.
                int rs = v.Count;
                for (int i = 0; i <= nu; i++) { float u = i / (float)nu; var e = CanopyPoint(a0, a1, u, .985f); var o = CanopyPoint(a0, a1, u, 1.02f); v.Add(e + Vector3.up * .004f); v.Add(o + Vector3.down * .012f); }
                for (int i = 0; i < nu; i++) { int a = rs + i * 2; subs[4].AddRange(new[] { a, a + 2, a + 1, a + 1, a + 2, a + 3, a, a + 1, a + 2, a + 1, a + 3, a + 2 }); }
            }
            m.SetVertices(v); m.subMeshCount = 5; for (int i = 0; i < 5; i++) m.SetTriangles(subs[i], i); m.RecalculateNormals(); m.RecalculateBounds();
        });
    }

    /// <summary>Tube swept along a polyline (handle, ribs).</summary>
    static Mesh Tube(string name, List<Vector3> path, float radius, int sides = 8)
    {
        return SaveMesh(name, m =>
        {
            var v = new List<Vector3>(); var t = new List<int>();
            for (int k = 0; k < path.Count; k++)
            {
                Vector3 dir = (path[Mathf.Min(k + 1, path.Count - 1)] - path[Mathf.Max(k - 1, 0)]).normalized;
                Vector3 side = Vector3.Cross(dir, Vector3.right); if (side.sqrMagnitude < 1e-4f) side = Vector3.Cross(dir, Vector3.forward); side.Normalize(); Vector3 up = Vector3.Cross(side, dir);
                for (int s = 0; s <= sides; s++) { float a = s * Mathf.PI * 2 / sides; v.Add(path[k] + (side * Mathf.Cos(a) + up * Mathf.Sin(a)) * radius); }
            }
            for (int k = 0; k < path.Count - 1; k++) for (int s = 0; s < sides; s++) { int a = k * (sides + 1) + s, b = a + 1, c = a + sides + 1, d = c + 1; t.AddRange(new[] { a, c, b, b, c, d }); }
            m.SetVertices(v); m.SetTriangles(t, 0); m.RecalculateNormals(); m.RecalculateBounds();
        });
    }

    static List<Vector3> HookPath()
    {
        var p = new List<Vector3>(); for (int i = 0; i <= 3; i++) p.Add(new Vector3(0, .02f - i * .045f, 0));
        float r = .058f; Vector3 c = new Vector3(0, -.115f, -r);
        for (int i = 1; i <= 12; i++) { float a = i / 12f * Mathf.PI * 1.08f; p.Add(c + new Vector3(0, -Mathf.Sin(a) * r, Mathf.Cos(a) * r)); }
        return p;
    }

    static Mesh Folded()
    {
        return SaveMesh("SM_UmbrellaFolded", m =>
        {
            var v = new List<Vector3>(); var t = new List<int>(); int rings = 10, sides = 16;
            for (int k = 0; k <= rings; k++)
            {
                float f = k / (float)rings, y = Mathf.Lerp(.2f, .9f, f), baseR = Mathf.Lerp(.065f, .014f, Mathf.Pow(f, .9f)) * (k == 0 ? .6f : 1);
                for (int s = 0; s <= sides; s++) { float a = s * Mathf.PI * 2 / sides; float r = baseR * (s % 2 == 0 ? 1f : .72f); v.Add(new Vector3(Mathf.Sin(a + f * .5f) * r, y, Mathf.Cos(a + f * .5f) * r)); }
            }
            for (int k = 0; k < rings; k++) for (int s = 0; s < sides; s++) { int a = k * (sides + 1) + s, b = a + 1, c = a + sides + 1, d = c + 1; t.AddRange(new[] { a, c, b, b, c, d }); }
            m.SetVertices(v); m.SetTriangles(t, 0); m.RecalculateNormals(); m.RecalculateBounds();
        });
    }

    static GameObject Build(string name, Material a, Material b, Material innerA, Material innerB, Material piping, bool open)
    {
        var metal = ArtKit.Mat("M_UmbrellaShaft", Hex("#2B2B30"), .75f, null, null, .8f);
        var rib = ArtKit.Mat("M_UmbrellaRib", Hex("#1E1F24"), .6f, null, null, .6f);
        var wood = ArtKit.Mat("M_UmbrellaHandle", Hex("#7A4A2A"), .65f);
        var sph = Resources.GetBuiltinResource<Mesh>("Sphere.fbx"); var cyl = Resources.GetBuiltinResource<Mesh>("Cylinder.fbx");
        var root = new GameObject(name);
        var shaft = ArtKit.Piece(root.transform, "Shaft", cyl, metal, new Vector3(0, open ? .5f : .45f, 0)); shaft.transform.localScale = new Vector3(.022f, open ? .5f : .47f, .022f);
        var hook = new GameObject("Handle"); hook.transform.SetParent(root.transform, false); hook.AddComponent<MeshFilter>().sharedMesh = Tube("SM_UmbrellaHook", HookPath(), .021f); hook.AddComponent<MeshRenderer>().sharedMaterial = wood;
        var cap = ArtKit.Piece(root.transform, "HookCap", sph, wood, HookPath()[HookPath().Count - 1]); cap.transform.localScale = Vector3.one * .043f;
        var collar = ArtKit.Piece(root.transform, "Collar", cyl, metal, new Vector3(0, .03f, 0)); collar.transform.localScale = new Vector3(.034f, .012f, .034f);
        if (open)
        {
            var g = new GameObject("Canopy"); g.transform.SetParent(root.transform, false); g.AddComponent<MeshFilter>().sharedMesh = Canopy();
            var mr = g.AddComponent<MeshRenderer>(); mr.sharedMaterials = new[] { a, b, innerA, innerB, piping };
            var finial = ArtKit.Piece(root.transform, "Finial", sph, metal, new Vector3(0, Apex + .035f, 0)); finial.transform.localScale = new Vector3(.03f, .07f, .03f);
            var runner = ArtKit.Piece(root.transform, "Runner", cyl, metal, new Vector3(0, .62f, 0)); runner.transform.localScale = new Vector3(.032f, .03f, .032f);
            for (int p = 0; p < Panels; p++)
            {
                float ang = p * Mathf.PI * 2 / Panels; var tip = CanopyPoint(ang, ang, 0, .985f) + Vector3.down * .012f;
                var path = new List<Vector3>(); for (int i = 0; i <= 6; i++) path.Add(CanopyPoint(ang, ang, 0, Mathf.Lerp(.06f, .985f, i / 6f)) + Vector3.down * .012f);
                var r = new GameObject("Rib" + p); r.transform.SetParent(root.transform, false); r.AddComponent<MeshFilter>().sharedMesh = Tube("SM_UmbrellaRib" + p, path, .0055f, 5); var rr = r.AddComponent<MeshRenderer>(); rr.sharedMaterial = rib; rr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                var stretcher = new GameObject("Stretcher" + p); stretcher.transform.SetParent(root.transform, false); stretcher.AddComponent<MeshFilter>().sharedMesh = Tube("SM_UmbrellaStretcher" + p, new List<Vector3> { new Vector3(0, .62f, 0), CanopyPoint(ang, ang, 0, .5f) + Vector3.down * .014f }, .004f, 4); var sr = stretcher.AddComponent<MeshRenderer>(); sr.sharedMaterial = rib; sr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                var end = ArtKit.Piece(root.transform, "RibTip" + p, sph, piping, tip, false); end.transform.localScale = Vector3.one * .022f;
            }
        }
        else
        {
            var f = new GameObject("Folded"); f.transform.SetParent(root.transform, false); f.AddComponent<MeshFilter>().sharedMesh = Folded(); f.AddComponent<MeshRenderer>().sharedMaterial = a;
            var strap = ArtKit.Piece(root.transform, "Strap", cyl, piping, new Vector3(0, .5f, 0)); strap.transform.localScale = new Vector3(.088f, .018f, .088f);
            var tip = ArtKit.Piece(root.transform, "Finial", sph, metal, new Vector3(0, .94f, 0)); tip.transform.localScale = new Vector3(.022f, .06f, .022f);
        }
        ArtCombine.ByMaterial(root.transform, "Umbrella_" + name, true);
        return ArtKit.SavePrefab(root, "Assets/StayDry/Prefabs/Visuals/" + name + ".prefab");
    }

    public static string Umbrellas()
    {
        Material Fab(string n, string hex, float sm) { var m = ArtKit.Mat(n, Hex(hex), sm); m.SetFloat("_Cull", 2); return m; }
        var red = Fab("M_UmbrellaRed", "#D3302A", .62f); var redIn = Fab("M_UmbrellaRedInner", "#8E1E1A", .3f);
        var red2 = Fab("M_UmbrellaRedDeep", "#B8231F", .62f); var red2In = Fab("M_UmbrellaRedDeepInner", "#7A1814", .3f);
        var white = Fab("M_UmbrellaWhite", "#F3F1EA", .6f); var whiteIn = Fab("M_UmbrellaWhiteInner", "#B9B6AD", .3f);
        var yellow = Fab("M_UmbrellaYellow", "#F6C430", .62f); var yellowIn = Fab("M_UmbrellaYellowInner", "#A9821C", .3f);
        var piping = Fab("M_UmbrellaPiping", "#F6F3EA", .5f); var pipingDark = Fab("M_UmbrellaPipingDark", "#2E3440", .5f);
        var dOpen = Build("UmbrellaV2_RedOpen", red, red2, redIn, red2In, piping, true);
        var dClosed = Build("UmbrellaV2_RedClosed", red, red2, redIn, red2In, piping, false);
        var mOpen = Build("UmbrellaV2_YellowOpen", yellow, white, yellowIn, whiteIn, pipingDark, true);
        var mClosed = Build("UmbrellaV2_YellowClosed", yellow, white, yellowIn, whiteIn, pipingDark, false);
        ArtKit.SetSlot("Assets/StayDry/Prefabs/Umbrella.prefab", dOpen);
        ArtKit.SetSlot("Assets/StayDry/Prefabs/RunEntryRoot.prefab", dClosed, "ClosedUmbrella");
        var ap = "Assets/StayDry/Prefabs/UmbrellaAppearanceRoot.prefab";
        var root = PrefabUtility.LoadPrefabContents(ap);
        try
        {
            var view = root.GetComponent<StayDry.Presentation.UmbrellaAppearanceView>(); var so = new SerializedObject(view);
            so.FindProperty("defaultOpen").objectReferenceValue = dOpen; so.FindProperty("defaultClosed").objectReferenceValue = dClosed;
            so.FindProperty("mintOpen").objectReferenceValue = mOpen; so.FindProperty("mintClosed").objectReferenceValue = mClosed;
            so.ApplyModifiedPropertiesWithoutUndo(); PrefabUtility.SaveAsPrefabAsset(root, ap);
        }
        finally { PrefabUtility.UnloadPrefabContents(root); }
        string log = "";
        foreach (var slot in UnityEngine.Object.FindObjectsByType<StayDry.Presentation.VisualSlot>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (slot.gameObject.name != "UmbrellaRoot" && slot.gameObject.name != "ClosedUmbrella") continue;
            var vr = slot.Root; for (int i = vr.childCount - 1; i >= 0; i--) { var c = vr.GetChild(i).gameObject; if (!PrefabUtility.IsPartOfPrefabInstance(c) || PrefabUtility.IsAddedGameObjectOverride(c)) { log += " removed " + c.name; UnityEngine.Object.DestroyImmediate(c); } }
        }
        var scene = EditorSceneManager.GetActiveScene(); EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        return "umbrella v3 ok" + log;
    }
}
