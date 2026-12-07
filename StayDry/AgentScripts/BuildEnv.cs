using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

public static class BuildEnv
{
    const string TP = "Assets/StayDry/ThirdParty";
    const float Front = 10.2f; // building facade line |x| outside the 2-lane road (1.90..7.50) + outer pavement (7.75..10.15)
    static Color Hex(string h) { ColorUtility.TryParseHtmlString(h, out var c); return c; }

    static Bounds Measure(GameObject g)
    {
        var rs = g.GetComponentsInChildren<Renderer>(); var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds); return b;
    }

    /// <summary>Fills one 12 m frontage with models placed facing the street.</summary>
    static void Fill(Transform parent, int side, string[] models, float scale, int seed, bool fences)
    {
        float z = .2f; int k = seed;
        var rnd = new System.Random(seed * 7919 + side);
        int guard = 0;
        while (z < 11.6f && guard++ < 12)
        {
            string path = models[rnd.Next(models.Length)];
            var g = ArtKit.Model(parent, path, Vector3.zero, side > 0 ? -90 : 90, scale);
            var b = Measure(g);
            float along = b.size.z, depth = b.size.x;
            if (z + along > 11.9f && guard > 1) { UnityEngine.Object.DestroyImmediate(g); break; }
            // Re-centre: after rotation the renderer bounds are in world space of the temp parent at origin.
            Vector3 off = g.transform.position - b.center;
            g.transform.localPosition = new Vector3(side * (Front + depth * .5f), 0, z + along * .5f) + new Vector3(off.x, 0, off.z);
            if (fences)
            {
                var f = ArtKit.Model(parent, TP + "/KenneySuburban/fence-low.fbx", Vector3.zero, side > 0 ? -90 : 90, 3.2f);
                var fb = Measure(f); Vector3 fo = f.transform.position - fb.center;
                f.transform.localPosition = new Vector3(side * (Front - .15f), 0, z + along * .5f) + new Vector3(fo.x, 0, fo.z);
            }
            z += along + .35f + (float)rnd.NextDouble() * .4f;
        }
    }

    static GameObject Lamp(Transform parent, int side, float z, Material pole, Material glow)
    {
        var root = new GameObject("StreetLamp"); root.transform.SetParent(parent, false); root.transform.localPosition = new Vector3(side * 8.05f, 0, z);
        var cyl = Resources.GetBuiltinResource<Mesh>("Cylinder.fbx"); var cube = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
        var p = ArtKit.Piece(root.transform, "Pole", cyl, pole, new Vector3(0, 2.1f, 0)); p.transform.localScale = new Vector3(.12f, 2.1f, .12f);
        var arm = ArtKit.Piece(root.transform, "Arm", cube, pole, new Vector3(-side * .45f, 4.15f, 0)); arm.transform.localScale = new Vector3(.95f, .08f, .1f);
        var head = ArtKit.Piece(root.transform, "Head", cube, pole, new Vector3(-side * .9f, 4.08f, 0)); head.transform.localScale = new Vector3(.5f, .14f, .28f);
        var bulb = ArtKit.Piece(root.transform, "Glow", cube, glow, new Vector3(-side * .9f, 4.0f, 0), false); bulb.transform.localScale = new Vector3(.42f, .04f, .22f);
        var basePlate = ArtKit.Piece(root.transform, "Base", cyl, pole, new Vector3(0, .15f, 0)); basePlate.transform.localScale = new Vector3(.24f, .15f, .24f);
        return root;
    }

    public static string Environment()
    {
        var pole = ArtKit.Mat("M_LampPole", Hex("#2E3338"), .6f, null, null, .6f);
        var glow = ArtKit.Mat("M_LampGlow", Hex("#FFE2A8"), .2f, null, Hex("#FFC870") * 3.2f);
        var benchWood = ArtKit.Mat("M_BenchWood", Hex("#8A5A3C"), .5f);
        var bin = ArtKit.Mat("M_Bin", Hex("#3D6B4F"), .5f, null, null, .3f);
        string[] shops = new string[14]; for (int i = 0; i < 14; i++) shops[i] = $"{TP}/KenneyCommercial/building-{(char)('a' + i)}.fbx";
        var houseList = new List<string>(); foreach (char c in "abcdefjklnorstu") houseList.Add($"{TP}/KenneySuburban/building-type-{c}.fbx");
        string[] houses = houseList.ToArray();

        var root = new GameObject("EnvironmentArtV2");
        var props = new GameObject("Props").transform; props.SetParent(root.transform, false);
        BuildStreet.Surface(root.transform, 12f, 6f, "StreetSurface12");
        foreach (int side in new[] { -1, 1 })
        {
            var group = new GameObject(side < 0 ? "Frontage_Left" : "Frontage_Right"); group.transform.SetParent(root.transform, false);
            group.AddComponent<StayDry.Presentation.RandomVariant>();
            for (int v = 0; v < 8; v++)
            {
                var variant = new GameObject("Variant" + v); variant.transform.SetParent(group.transform, false);
                bool shop = v % 2 == 0 || v == 5;
                Fill(variant.transform, side, shop ? shops : houses, shop ? 4.6f : 4.4f, v * 31 + (side > 0 ? 3 : 0), !shop);
                if (shop)
                {
                    // Awnings over shop doors for a lively street level.
                    var aw = ArtKit.Model(variant.transform, $"{TP}/KenneyCommercial/detail-awning-wide.fbx", Vector3.zero, side > 0 ? -90 : 90, 4.6f);
                    aw.transform.localPosition = new Vector3(side * (Front + .05f), 1.75f, 3.2f + v % 3);
                }
                // One renderer per variant (mobile draw-call budget).
                ArtCombine.ByMaterial(variant.transform, $"EnvFrontage_{(side < 0 ? "L" : "R")}{v}", false);
                variant.SetActive(v == 0);
            }
            // Props shared by every variant.
            Lamp(props, side, 6f, pole, glow);
            var tree = ArtKit.Model(props, $"{TP}/KenneySuburban/tree-large.fbx", new Vector3(side * 8.7f, 0, side > 0 ? 1.5f : 10.5f), 0, 5.2f);
            tree.name = "Tree";
            var planter = ArtKit.Model(props, $"{TP}/KenneySuburban/planter.fbx", new Vector3(side * 8.7f, 0, side > 0 ? 1.5f : 10.5f), 0, 3.6f);
            var cube = Resources.GetBuiltinResource<Mesh>("Cube.fbx"); var cyl = Resources.GetBuiltinResource<Mesh>("Cylinder.fbx");
            if (side > 0)
            {
                var bench = new GameObject("Bench"); bench.transform.SetParent(props, false); bench.transform.localPosition = new Vector3(side * 9.5f, 0, 9f); bench.transform.localRotation = Quaternion.Euler(0, side > 0 ? -90 : 90, 0);
                var seat = ArtKit.Piece(bench.transform, "Seat", cube, benchWood, new Vector3(0, .45f, 0)); seat.transform.localScale = new Vector3(1.6f, .08f, .45f);
                var back = ArtKit.Piece(bench.transform, "Back", cube, benchWood, new Vector3(0, .75f, -.2f)); back.transform.localScale = new Vector3(1.6f, .35f, .06f);
                foreach (float lx in new[] { -.7f, .7f }) { var leg = ArtKit.Piece(bench.transform, "Leg", cube, pole, new Vector3(lx, .22f, 0)); leg.transform.localScale = new Vector3(.08f, .44f, .4f); }
            }
            else
            {
                var b = ArtKit.Piece(props, "Bin", cyl, bin, new Vector3(side * 8.2f, .45f, 3f)); b.transform.localScale = new Vector3(.45f, .45f, .45f);
            }
        }
        ArtCombine.ByMaterial(props, "EnvProps", true);
        var prefab = ArtKit.SavePrefab(root, "Assets/StayDry/Prefabs/Visuals/EnvironmentArtV2.prefab");
        ArtKit.SetSlot("Assets/StayDry/Prefabs/EnvironmentSegment.prefab", prefab);
        AssetDatabase.SaveAssets();
        return "env ok";
    }
}
