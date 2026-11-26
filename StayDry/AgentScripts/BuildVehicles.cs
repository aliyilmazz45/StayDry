using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

public static class BuildVehicles
{
    const string TP = "Assets/StayDry/ThirdParty";
    static Color Hex(string h) { ColorUtility.TryParseHtmlString(h, out var c); return c; }
    static Bounds Measure(GameObject g) { var rs = g.GetComponentsInChildren<Renderer>(); var b = rs[0].bounds; foreach (var r in rs) b.Encapsulate(r.bounds); return b; }

    static Material Beam()
    {
        var tex = ArtKit.Tex("T_HeadlightBeam", 128, (x, y) =>
        {
            float u = (x / 127f - .5f) * 2, v = y / 127f; // v=0 at car, 1 far
            float width = .25f + .75f * v; float a = Mathf.Clamp01(1 - Mathf.Abs(u) / width); a = a * a * Mathf.Clamp01((1 - v) * 1.4f) * Mathf.Clamp01(v * 6);
            return new Color(1, .93f, .75f, a * .55f);
        });
        var m = ArtKit.Mat("M_HeadlightBeam", Color.white, 0, tex, Hex("#FFE7B0") * .8f, 0, null, true);
        m.SetTexture("_EmissionMap", tex); return m;
    }

    static void Lights(Transform parent, float halfWidth, float frontZ, float height, Material lamp, Material tail, Material beam, float backZ)
    {
        var cube = Resources.GetBuiltinResource<Mesh>("Cube.fbx"); var quad = Resources.GetBuiltinResource<Mesh>("Quad.fbx");
        foreach (float s in new[] { -1f, 1f })
        {
            var h = ArtKit.Piece(parent, "Headlight", cube, lamp, new Vector3(s * halfWidth * .68f, height, frontZ + .01f), false); h.transform.localScale = new Vector3(.32f, .14f, .04f);
            var t = ArtKit.Piece(parent, "Taillight", cube, tail, new Vector3(s * halfWidth * .72f, height + .05f, backZ - .01f), false); t.transform.localScale = new Vector3(.3f, .12f, .04f);
        }
        var b = ArtKit.Piece(parent, "HeadlightBeam", quad, beam, new Vector3(0, .03f, frontZ + 3.2f), false);
        b.transform.localRotation = Quaternion.Euler(90, 0, 0); b.transform.localScale = new Vector3(halfWidth * 2.6f, 6.4f, 1);
    }

    static GameObject Variants(string name, string[] models, float scale, Material lamp, Material tail, Material beam)
    {
        var root = new GameObject(name);
        var group = new GameObject("BodyVariants"); group.transform.SetParent(root.transform, false);
        group.AddComponent<StayDry.Presentation.RandomVariant>();
        foreach (var path in models)
        {
            var holder = new GameObject(System.IO.Path.GetFileNameWithoutExtension(path)); holder.transform.SetParent(group.transform, false);
            var g = ArtKit.Model(holder.transform, path, Vector3.zero, 0, scale);
            var b = Measure(g);
            g.transform.localPosition = new Vector3(-b.center.x, -b.min.y, -b.center.z);
            Lights(holder.transform, b.extents.x, b.extents.z, b.size.y * .36f, lamp, tail, beam, -b.extents.z);
        }
        var rig = root.AddComponent<StayDry.Presentation.VehicleVisualRig>();
        var so = new SerializedObject(rig); so.FindProperty("body").objectReferenceValue = group.transform; so.FindProperty("wheelRadius").floatValue = .3f * scale; so.ApplyModifiedPropertiesWithoutUndo();
        return root;
    }

    public static string Vehicles()
    {
        var lamp = ArtKit.Mat("M_Headlamp", Hex("#FFF6DD"), .9f, null, Hex("#FFF1C8") * 4f);
        var tail = ArtKit.Mat("M_Taillamp", Hex("#B01818"), .8f, null, Hex("#FF2A1A") * 2.5f);
        var beam = Beam();
        var cars = new[] { "sedan", "taxi", "suv", "hatchback-sports", "police", "sedan-sports", "van" };
        var carPaths = new List<string>(); foreach (var c in cars) carPaths.Add($"{TP}/KenneyCars/{c}.fbx");
        var car = Variants("CarArtV2", carPaths.ToArray(), 1.45f, lamp, tail, beam);
        var carPrefab = ArtKit.SavePrefab(car, "Assets/StayDry/Prefabs/Visuals/CarArtV2.prefab");
        ArtKit.SetSlot("Assets/StayDry/Prefabs/VehicleCar.prefab", carPrefab);

        var bus = Variants("MinibusArtV2", new[] { $"{TP}/KenneyCars/delivery.fbx" }, 1.6f, lamp, tail, beam);
        var busPrefab = ArtKit.SavePrefab(bus, "Assets/StayDry/Prefabs/Visuals/MinibusArtV2.prefab");
        ArtKit.SetSlot("Assets/StayDry/Prefabs/VehicleMinibus.prefab", busPrefab);

        ArtKit.SetSlot("Assets/StayDry/Prefabs/VehicleMotorcycle.prefab", Motorcycle(lamp, tail, beam));
        AssetDatabase.SaveAssets();
        return "vehicles ok";
    }

    static GameObject Motorcycle(Material lamp, Material tail, Material beam)
    {
        var paint = ArtKit.Mat("M_MotoPaint", Hex("#D23B2E"), .8f, null, null, .3f);
        var dark = ArtKit.Mat("M_MotoDark", Hex("#22252A"), .5f, null, null, .4f);
        var chrome = ArtKit.Mat("M_MotoChrome", Hex("#C8CCD2"), .9f, null, null, .9f);
        var tyre = ArtKit.Mat("M_Tyre", Hex("#141416"), .3f);
        var helmetMat = ArtKit.Mat("M_Helmet", Hex("#F2C230"), .85f);
        var cube = Resources.GetBuiltinResource<Mesh>("Cube.fbx"); var cyl = Resources.GetBuiltinResource<Mesh>("Cylinder.fbx"); var sph = Resources.GetBuiltinResource<Mesh>("Sphere.fbx");
        var root = new GameObject("MotorcycleArtV2");
        var body = new GameObject("Body"); body.transform.SetParent(root.transform, false);
        foreach (float z in new[] { .72f, -.72f })
        {
            var w = new GameObject(z > 0 ? "wheel-front" : "wheel-back"); w.transform.SetParent(root.transform, false); w.transform.localPosition = new Vector3(0, .36f, z);
            var t = ArtKit.Piece(w.transform, "Tyre", cyl, tyre, Vector3.zero); t.transform.localRotation = Quaternion.Euler(0, 0, 90); t.transform.localScale = new Vector3(.72f, .07f, .72f);
            var hub = ArtKit.Piece(w.transform, "Hub", cyl, chrome, Vector3.zero); hub.transform.localRotation = Quaternion.Euler(0, 0, 90); hub.transform.localScale = new Vector3(.34f, .08f, .34f);
            var spoke = ArtKit.Piece(w.transform, "Spoke", cube, dark, Vector3.zero); spoke.transform.localScale = new Vector3(.17f, .6f, .06f);
        }
        void P(string n, Mesh m, Material mat, Vector3 pos, Vector3 scl, Vector3 rot) { var g = ArtKit.Piece(body.transform, n, m, mat, pos); g.transform.localScale = scl; g.transform.localRotation = Quaternion.Euler(rot); }
        P("Frame", cube, dark, new Vector3(0, .62f, 0), new Vector3(.22f, .22f, 1.15f), Vector3.zero);
        P("Engine", cube, chrome, new Vector3(0, .48f, -.02f), new Vector3(.3f, .3f, .42f), Vector3.zero);
        P("Tank", cube, paint, new Vector3(0, .86f, .28f), new Vector3(.34f, .24f, .5f), new Vector3(-8, 0, 0));
        P("Seat", cube, dark, new Vector3(0, .84f, -.3f), new Vector3(.3f, .1f, .62f), Vector3.zero);
        P("Fork", cube, chrome, new Vector3(0, .66f, .62f), new Vector3(.08f, .62f, .08f), new Vector3(-22, 0, 0));
        P("Bars", cyl, chrome, new Vector3(0, 1.02f, .52f), new Vector3(.05f, .36f, .05f), new Vector3(0, 0, 90));
        P("FrontFender", cube, paint, new Vector3(0, .76f, .74f), new Vector3(.18f, .05f, .5f), new Vector3(-10, 0, 0));
        P("RearFender", cube, paint, new Vector3(0, .78f, -.78f), new Vector3(.2f, .06f, .45f), new Vector3(12, 0, 0));
        P("Exhaust", cyl, chrome, new Vector3(.17f, .42f, -.45f), new Vector3(.08f, .32f, .08f), new Vector3(90, 0, 0));
        var hl = ArtKit.Piece(body.transform, "Headlight", sph, lamp, new Vector3(0, .9f, .74f), false); hl.transform.localScale = new Vector3(.16f, .16f, .1f);
        var tl = ArtKit.Piece(body.transform, "Taillight", cube, tail, new Vector3(0, .84f, -1.0f), false); tl.transform.localScale = new Vector3(.14f, .06f, .03f);
        var quad = Resources.GetBuiltinResource<Mesh>("Quad.fbx");
        ArtCombine.ByMaterial(body.transform, "MotoBody", true);
        foreach (Transform wt in root.transform) if (wt.name.StartsWith("wheel")) ArtCombine.ByMaterial(wt, "MotoWheel", true);
        var bm = ArtKit.Piece(body.transform, "HeadlightBeam", quad, beam, new Vector3(0, .03f - .0f, 3.6f), false); bm.transform.localRotation = Quaternion.Euler(90, 0, 0); bm.transform.localScale = new Vector3(1.6f, 6f, 1);

        // Rider: Quaternius character frozen in a seated pose, hands forward.
        var riderAsset = $"{TP}/Quaternius/Casual2_Male.fbx";
        var rider = ArtKit.Model(body.transform, riderAsset, new Vector3(0, .5f, -.28f), 0, .46f);
        rider.name = "Rider";
        AnimationClip sit = null; foreach (var a in AssetDatabase.LoadAllAssetsAtPath(riderAsset)) if (a is AnimationClip c && c.name.EndsWith("SitDown")) sit = c;
        if (sit != null) sit.SampleAnimation(rider, sit.length);
        foreach (var an in rider.GetComponentsInChildren<Animator>()) UnityEngine.Object.DestroyImmediate(an);
        Transform Find(string n) { foreach (var t in rider.GetComponentsInChildren<Transform>()) if (t.name == n) return t; return null; }
        // Reach the handle bars with both upper arms.
        foreach (var side in new[] { "L", "R" })
        {
            var up = Find("UpperArm." + side); if (up != null) up.localRotation = up.localRotation * Quaternion.Euler(-55, 0, 0);
        }
        var head = Find("Head");
        // Size the helmet from the rider's actual head bounds (bone scales in this rig are not metric).
        var riderSmr = rider.GetComponentInChildren<SkinnedMeshRenderer>();
        if (riderSmr != null)
        {
            var map = new Dictionary<string, Material> { ["Skin"] = ArtKit.Mat("M_Rider_Skin", Hex("#D9A27C"), .3f), ["Shirt"] = ArtKit.Mat("M_Rider_Jacket", Hex("#3A3F4A"), .6f), ["Pants"] = ArtKit.Mat("M_Rider_Pants", Hex("#22252B"), .3f), ["Hair"] = ArtKit.Mat("M_Char_Hair", Hex("#3B2416"), .35f) };
            var mats = riderSmr.sharedMaterials; for (int i = 0; i < mats.Length; i++) if (mats[i] != null && map.TryGetValue(mats[i].name, out var mm)) mats[i] = mm; riderSmr.sharedMaterials = mats;
        }
        if (head != null)
        {
            float top = riderSmr != null ? riderSmr.bounds.max.y : head.position.y + .25f;
            var hm = ArtKit.Piece(head, "Helmet", sph, helmetMat, Vector3.zero);
            hm.transform.position = new Vector3(head.position.x, Mathf.Lerp(head.position.y, top, .55f), head.position.z);
            hm.transform.localScale = Vector3.one; float cur = hm.GetComponent<Renderer>().bounds.size.y; hm.transform.localScale = Vector3.one * (Mathf.Min(.34f, (top - head.position.y) * 1.05f) / Mathf.Max(.0001f, cur));
            var visor = ArtKit.Piece(head, "Visor", cube, dark, Vector3.zero); visor.transform.position = hm.transform.position + root.transform.forward * .16f; visor.transform.rotation = root.transform.rotation;
            visor.transform.localScale = Vector3.one; var vb = visor.GetComponent<Renderer>().bounds.size; visor.transform.localScale = new Vector3(.24f / vb.x, .08f / vb.y, .06f / vb.z);
        }
        var rig = root.AddComponent<StayDry.Presentation.VehicleVisualRig>();
        var so = new SerializedObject(rig); so.FindProperty("body").objectReferenceValue = body.transform; so.FindProperty("wheelRadius").floatValue = .36f; so.FindProperty("bobAmplitude").floatValue = .015f; so.ApplyModifiedPropertiesWithoutUndo();
        return ArtKit.SavePrefab(root, "Assets/StayDry/Prefabs/Visuals/MotorcycleArtV2.prefab");
    }
}
