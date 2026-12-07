using System;
using UnityEngine;
using UnityEditor;

public static class BuildStreet
{
    const string Vis = "Assets/StayDry/Prefabs/Visuals";

    static Color Hex(string h) { ColorUtility.TryParseHtmlString(h, out var c); return c; }

    public static string Textures()
    {
        // Outer walk lanes: terracotta running-bond pavers (tile = 1.2 m => 6x12 bricks of 0.2x0.1).
        ArtKit.Tex("T_PaverTerracotta", 512, (x, y) =>
        {
            float u = x / 512f * 6, v = y / 512f * 12; int row = Mathf.FloorToInt(v); float uu = u + (row % 2) * .5f; int col = Mathf.FloorToInt(uu);
            float fu = uu - col, fv = v - row; float edge = Mathf.Min(Mathf.Min(fu, 1 - fu) * 2.0f, Mathf.Min(fv, 1 - fv));
            float tone = .86f + .2f * ArtKit.Hash(col, row, 3) + .06f * ArtKit.Noise(x * .08f, y * .08f, 1);
            Color brick = Hex("#B4553F") * tone; brick.a = 1;
            Color mortar = Hex("#5E4A43");
            return Color.Lerp(mortar, brick, Mathf.SmoothStep(0, 1, edge / .06f));
        });
        // Middle lane: large light stone slabs (tile = 1.1 m => 2x2 slabs).
        ArtKit.Tex("T_SlabStone", 512, (x, y) =>
        {
            float u = x / 512f * 2, v = y / 512f * 2; int c = Mathf.FloorToInt(u), r = Mathf.FloorToInt(v); float fu = u - c, fv = v - r;
            float edge = Mathf.Min(Mathf.Min(fu, 1 - fu), Mathf.Min(fv, 1 - fv));
            float tone = .92f + .1f * ArtKit.Hash(c, r, 7) + .07f * ArtKit.Noise(x * .05f, y * .05f, 2) + .04f * ArtKit.Noise(x * .3f, y * .3f, 5);
            Color slab = Hex("#D9D2C3") * tone; slab.a = 1;
            return Color.Lerp(Hex("#7E786E"), slab, Mathf.SmoothStep(0, 1, edge / .012f));
        });
        // Asphalt: speckled dark grey (tile = 3 m).
        ArtKit.Tex("T_Asphalt", 512, (x, y) =>
        {
            float n = .55f * ArtKit.Noise(x * .02f, y * .02f, 11) + .3f * ArtKit.Noise(x * .15f, y * .15f, 12) + .15f * ArtKit.Hash(x, y, 13);
            float g = .17f + .09f * n; return new Color(g, g, g * 1.06f, 1);
        });
        // Outer pavement: grey concrete squares (tile = 1 m).
        ArtKit.Tex("T_Concrete", 256, (x, y) =>
        {
            float fu = x / 256f, fv = y / 256f; float edge = Mathf.Min(Mathf.Min(fu, 1 - fu), Mathf.Min(fv, 1 - fv));
            float tone = .9f + .1f * ArtKit.Noise(x * .06f, y * .06f, 21) + .05f * ArtKit.Hash(x, y, 4);
            Color c = Hex("#9A9DA0") * tone; c.a = 1; return Color.Lerp(Hex("#5E6266"), c, Mathf.SmoothStep(0, 1, edge / .02f));
        });
        AssetDatabase.SaveAssets();
        return "ok";
    }

    /// <summary>Two-lane-per-side street cross-section of length L centred at zCenter under parent, merged to one renderer (no shadows).</summary>
    public static GameObject Surface(Transform parent, float L, float zCenter, string meshName)
    {
        ArtKit.Dirs();
        var tPaver = AssetDatabase.LoadAssetAtPath<Texture2D>(ArtKit.Gen + "/Textures/T_PaverTerracotta.png");
        var tSlab = AssetDatabase.LoadAssetAtPath<Texture2D>(ArtKit.Gen + "/Textures/T_SlabStone.png");
        var tAsph = AssetDatabase.LoadAssetAtPath<Texture2D>(ArtKit.Gen + "/Textures/T_Asphalt.png");
        var tConc = AssetDatabase.LoadAssetAtPath<Texture2D>(ArtKit.Gen + "/Textures/T_Concrete.png");
        var mOuter = ArtKit.Mat("M_WalkOuterLane", Color.white, .55f, tPaver);
        var mMiddle = ArtKit.Mat("M_WalkMiddleLane", Color.white, .5f, tSlab);
        var mAsph = ArtKit.Mat("M_RoadAsphaltWet", Color.white, .78f, tAsph);
        var mConc = ArtKit.Mat("M_PavementConcrete", Color.white, .45f, tConc);
        // Flat colours share one palette material: 0 curb, 1 lane strip, 2 road line, 3 gutter.
        var pal = new[] { Hex("#C9C8C2"), Hex("#F4F1E6"), Hex("#F2F2EE"), Hex("#2A2C30") };
        var tPal = ArtKit.Tex("T_StreetPalette", 16, (x, y) => pal[Mathf.Min(3, x / 4)]);
        var imp = (TextureImporter)AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(tPal)); imp.filterMode = FilterMode.Point; imp.mipmapEnabled = false; imp.wrapMode = TextureWrapMode.Clamp; imp.SaveAndReimport();
        tPal = AssetDatabase.LoadAssetAtPath<Texture2D>(AssetDatabase.GetAssetPath(tPal));
        var mPal = ArtKit.Mat("M_StreetPalette", Color.white, .5f, tPal);
        float ry = StayDry.World.StreetLayout.RoadSurfaceY; string k = "_" + L.ToString("0");
        var root = new GameObject("StreetSurface"); root.transform.SetParent(parent, false); root.transform.localPosition = new Vector3(0, 0, zCenter);
        var outer = ArtKit.Box("SM_WalkOuterLane" + k, new Vector3(1.1f, .2f, L), 1.2f);
        var middle = ArtKit.Box("SM_WalkMiddleLane" + k, new Vector3(1.1f, .2f, L), 1.1f);
        ArtKit.Piece(root.transform, "Lane_Left", outer, mOuter, new Vector3(-1.1f, -.1f, 0));
        ArtKit.Piece(root.transform, "Lane_Middle", middle, mMiddle, new Vector3(0, -.1f, 0));
        ArtKit.Piece(root.transform, "Lane_Right", outer, mOuter, new Vector3(1.1f, -.1f, 0));
        var strip = ArtPalette.Box("SM_LaneStrip" + k, new Vector3(.07f, .012f, L), 1, 4);
        ArtKit.Piece(root.transform, "LaneStrip_L", strip, mPal, new Vector3(-.55f, .004f, 0), false);
        ArtKit.Piece(root.transform, "LaneStrip_R", strip, mPal, new Vector3(.55f, .004f, 0), false);
        var curb = ArtPalette.Box("SM_Curb" + k, new Vector3(.25f, .26f, L), 0, 4);
        var road = ArtKit.Box("SM_RoadLane" + k, new Vector3(5.6f, .2f, L), 3f);
        var gutter = ArtPalette.Box("SM_Gutter" + k, new Vector3(.22f, .01f, L), 3, 4);
        var line = ArtPalette.Box("SM_RoadEdgeLine" + k, new Vector3(.12f, .01f, L), 2, 4);
        var dash = ArtPalette.Box("SM_RoadLaneDash" + k, new Vector3(.13f, .01f, 3.2f), 2, 4);
        var pave = ArtKit.Box("SM_OuterPavement" + k, new Vector3(2.4f, .2f, L), 1f);
        int dashCount = Mathf.Max(1, Mathf.RoundToInt(L / 6f));
        float dashStep = L / dashCount;
        foreach (int s in new[] { -1, 1 })
        {
            string n = s < 0 ? "L" : "R";
            ArtKit.Piece(root.transform, "CurbInner_" + n, curb, mPal, new Vector3(s * 1.775f, -.1f, 0));
            ArtKit.Piece(root.transform, "Road_" + n, road, mAsph, new Vector3(s * 4.70f, ry - .1f, 0));
            ArtKit.Piece(root.transform, "Gutter_" + n, gutter, mPal, new Vector3(s * 2.01f, ry + .003f, 0), false);
            ArtKit.Piece(root.transform, "EdgeLineInner_" + n, line, mPal, new Vector3(s * 2.18f, ry + .004f, 0), false);
            for (int d = 0; d < dashCount; d++)
            {
                float dz = -L * .5f + (d + .5f) * dashStep;
                ArtKit.Piece(root.transform, $"LaneDivider_{n}_{d}", dash, mPal, new Vector3(s * StayDry.World.StreetLayout.LaneDividerX, ry + .005f, dz), false);
            }
            ArtKit.Piece(root.transform, "EdgeLineOuter_" + n, line, mPal, new Vector3(s * 7.22f, ry + .004f, 0), false);
            ArtKit.Piece(root.transform, "CurbOuter_" + n, curb, mPal, new Vector3(s * 7.625f, -.1f, 0));
            ArtKit.Piece(root.transform, "Pavement_" + n, pave, mConc, new Vector3(s * 8.95f, -.1f, 0));
        }
        ArtCombine.ByMaterial(root.transform, meshName, false);
        return root;
    }

    /// <summary>2026-11-26 perf: the 4 m behaviour segment keeps only its walkable collider; the surface art lives in the 12 m environment piece.</summary>
    public static string Street()
    {
        var path = "Assets/StayDry/Prefabs/StreetSegment.prefab"; var root = PrefabUtility.LoadPrefabContents(path);
        try
        {
            var slot = root.GetComponent<StayDry.Presentation.VisualSlot>(); var so = new SerializedObject(slot);
            for (int i = slot.Root.childCount - 1; i >= 0; i--) UnityEngine.Object.DestroyImmediate(slot.Root.GetChild(i).gameObject);
            so.FindProperty("currentVisual").objectReferenceValue = null; so.FindProperty("visualPrefab").objectReferenceValue = null; so.ApplyModifiedPropertiesWithoutUndo();
            PrefabUtility.SaveAsPrefabAsset(root, path);
        }
        finally { PrefabUtility.UnloadPrefabContents(root); }
        AssetDatabase.SaveAssets(); return "street segment visual cleared";
    }
}
