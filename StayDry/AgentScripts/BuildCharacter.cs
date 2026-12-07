using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

public static class BuildCharacter
{
    const string Model = "Assets/StayDry/ThirdParty/QuaterniusHuman/AnimatedHuman.fbx";
    const float Scale = .27f;
    static Color Hex(string h) { ColorUtility.TryParseHtmlString(h, out var c); return c; }
    static AnimationClip Clip(string name)
    {
        foreach (var a in AssetDatabase.LoadAllAssetsAtPath(Model)) if (a is AnimationClip c && !c.name.StartsWith("__") && c.name.EndsWith("|" + name)) return c;
        throw new Exception("clip " + name);
    }
    static Transform Bone(GameObject g, string n) { foreach (var t in g.GetComponentsInChildren<Transform>(true)) if (t.name == n) return t; throw new Exception("bone " + n); }
    static GameObject Attach(Transform bone, string name, Mesh mesh, Material mat, Vector3 worldPos, Quaternion worldRot, Vector3 worldScale)
    {
        var g = new GameObject(name); g.transform.SetParent(bone, false); g.transform.position = worldPos; g.transform.rotation = worldRot;
        var ls = bone.lossyScale; g.transform.localScale = new Vector3(worldScale.x / ls.x, worldScale.y / ls.y, worldScale.z / ls.z);
        g.AddComponent<MeshFilter>().sharedMesh = mesh; var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = mat; return g;
    }
    // Palette bands (rows from bottom): 0-8 trousers, 9-14 top, 15-20 hair, 21-25 dark details, 26-31 skin.
    static Texture2D Palette(string name, Color top)
    {
        Color trousers = Hex("#2C3A56"), hair = Hex("#4A2C17"), dark = Hex("#222326"), skin = Hex("#EDBE98");
        return ArtKit.Tex(name, 32, (x, y) => y <= 8 ? trousers : y <= 14 ? top : y <= 20 ? hair : y <= 25 ? dark : skin);
    }

    public static string Outfits()
    {
        var palette = Palette("T_Runner_Hoodie", Hex("#3B7CC4"));
        var paletteCoat = Palette("T_Runner_Raincoat", Hex("#F5C431"));
        foreach (var t in new[] { palette, paletteCoat }) { var imp = (TextureImporter)AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(t)); imp.filterMode = FilterMode.Point; imp.mipmapEnabled = false; imp.SaveAndReimport(); }
        palette = AssetDatabase.LoadAssetAtPath<Texture2D>(AssetDatabase.GetAssetPath(palette)); paletteCoat = AssetDatabase.LoadAssetAtPath<Texture2D>(AssetDatabase.GetAssetPath(paletteCoat));
        var body = ArtKit.Mat("M_Runner_Body", Color.white, .25f, palette);
        var bodyCoat = ArtKit.Mat("M_Runner_BodyRaincoat", Color.white, .7f, paletteCoat);
        var coat = ArtKit.Mat("M_Char_Raincoat", Hex("#F6C12E"), .78f);
        var reflect = ArtKit.Mat("M_Char_ReflectBand", Hex("#DCE1E6"), .92f, null, Hex("#3A3F45"), .55f);
        var rubber = ArtKit.Mat("M_Char_RubberBoot", Hex("#C8322B"), .86f);
        var bootSole = ArtKit.Mat("M_Char_BootSole", Hex("#2B2E33"), .3f);
        var bootCuff = ArtKit.Mat("M_Char_BootCuff", Hex("#EDE6D6"), .4f);
        var sneaker = ArtKit.Mat("M_Char_Sneaker", Hex("#F4F4F2"), .35f);
        var sole = ArtKit.Mat("M_Char_Sole", Hex("#3FB8B0"), .3f);
        var stripe = ArtKit.Mat("M_Char_SneakerStripe", Hex("#2E3440"), .4f);
        var hatMat = ArtKit.Mat("M_Char_RainHat", Hex("#F6C12E"), .8f);
        var hatBand = ArtKit.Mat("M_Char_RainHatBand", Hex("#2E3440"), .5f);
        foreach (var m in new[] { hatMat, hatBand, coat }) { m.SetFloat("_Cull", 0); m.doubleSidedGI = true; EditorUtility.SetDirty(m); }
        var cyl = Resources.GetBuiltinResource<Mesh>("Cylinder.fbx"); var cube = Resources.GetBuiltinResource<Mesh>("Cube.fbx");
        var clips = new[] { Clip("Idle"), Clip("Run"), Clip("Run"), Clip("Run"), Clip("Run"), Clip("Run"), Clip("Death"), Clip("Idle") };
        int[] maskOf = { 0, 4, 1, 2, 5, 6, 3, 7 }; // outfit index -> gear mask (1 raincoat, 2 boots, 4 hat)
        var outfits = new GameObject[8];
        for (int i = 0; i < 8; i++)
        {
            int mask = maskOf[i];
            var root = new GameObject("RunnerOutfitV2_" + i);
            var lean = new GameObject("LeanRoot"); lean.transform.SetParent(root.transform, false);
            var model = ArtKit.Model(lean.transform, Model, Vector3.zero, 0, Scale); model.name = "Character";
            foreach (var an in model.GetComponentsInChildren<Animator>(true))
            {
                an.applyRootMotion = false;
                an.enabled = false;
            }
            var smr = model.GetComponentInChildren<SkinnedMeshRenderer>(); smr.sharedMaterial = body; smr.updateWhenOffscreen = false;
            clips[0].SampleAnimation(model, 0);
            if ((mask & 1) != 0) Gear.Raincoat(smr, coat, reflect, (mask & 4) == 0, coat);
            Gear.Footwear(smr, (mask & 2) != 0, (mask & 2) != 0 ? rubber : sneaker, (mask & 2) != 0 ? bootSole : sole, (mask & 2) != 0 ? bootCuff : stripe);
            if ((mask & 4) != 0) Gear.Souwester(Bone(model, "Head"), Bone(model, "HeadTop_End"), model.transform, hatMat, hatBand);
            foreach (var s in new string[0])
            {
                var leg = Bone(model, s + "Leg"); var foot = Bone(model, s + "Foot"); var toe = Bone(model, s + "ToeBase");
                Vector3 fwd = model.transform.forward; Vector3 ankle = foot.position; Vector3 toeP = toe.position;
                Vector3 shoeCenter = (ankle + toeP) * .5f; shoeCenter.y = Mathf.Max(.05f, shoeCenter.y - .02f);
                if ((mask & 2) != 0)
                {
                    Vector3 dir = (leg.position - ankle); float h = Mathf.Min(.3f, dir.magnitude * .7f);
                    Attach(leg, "Boot_" + s, cyl, rubber, ankle + dir.normalized * (h * .5f), Quaternion.FromToRotation(Vector3.up, dir.normalized), new Vector3(.13f, h * .5f, .13f));
                    Attach(foot, "BootFoot_" + s, cube, rubber, shoeCenter + Vector3.up * .01f, Quaternion.LookRotation(fwd), new Vector3(.12f, .1f, .26f));
                }
                else
                {
                    Attach(foot, "Sneaker_" + s, cube, sneaker, shoeCenter + Vector3.up * .015f, Quaternion.LookRotation(fwd), new Vector3(.11f, .08f, .25f));
                    Attach(foot, "Sole_" + s, cube, sole, shoeCenter - Vector3.up * .025f, Quaternion.LookRotation(fwd), new Vector3(.115f, .025f, .26f));
                }
            }
            if (false)
            {
                var head = Bone(model, "Head"); var top = Bone(model, "HeadTop_End");
                Vector3 c = Vector3.Lerp(head.position, top.position, .78f);
                Attach(head, "RainHatCrown", cyl, hatMat, c, Quaternion.Euler(-8, 0, 0), new Vector3(.25f, .06f, .26f));
                Attach(head, "RainHatBrim", cyl, hatMat, c - Vector3.up * .05f - model.transform.forward * .01f, Quaternion.Euler(-10, 0, 0), new Vector3(.42f, .01f, .44f));
            }
            var bind = root.AddComponent<StayDry.Presentation.CharacterVisualBindings>();
            var so = new SerializedObject(bind);
            so.FindProperty("animationRoot").objectReferenceValue = model;
            var cp = so.FindProperty("clips"); cp.arraySize = 8; for (int k = 0; k < 8; k++) cp.GetArrayElementAtIndex(k).objectReferenceValue = clips[k];
            so.FindProperty("upperArm").objectReferenceValue = Bone(model, "RightArm");
            so.FindProperty("forearm").objectReferenceValue = Bone(model, "RightForeArm");
            so.FindProperty("hand").objectReferenceValue = Bone(model, "RightHand");
            foreach (var f in new[] { "pelvis", "leftThigh", "leftShin", "leftFoot", "rightThigh", "rightShin", "rightFoot" }) so.FindProperty(f).objectReferenceValue = null;
            so.FindProperty("runCycleMetres").floatValue = 2.3f;
            so.FindProperty("leanRoot").objectReferenceValue = lean.transform;
            // 120 samples of Idle/Run per outfit; remeasure with RepairRunnerVisuals after changing the rig or footwear.
            so.FindProperty("groundOffset").floatValue = (mask & 2) != 0 ? .038343478f : .034075074f;
            so.ApplyModifiedPropertiesWithoutUndo();
            outfits[i] = ArtKit.SavePrefab(root, $"Assets/StayDry/Prefabs/Visuals/RunnerOutfitV2_{i}.prefab");
        }
        var pp = "Assets/StayDry/Prefabs/Player.prefab";
        var pr = PrefabUtility.LoadPrefabContents(pp);
        try
        {
            var pres = pr.GetComponent<StayDry.Presentation.CharacterPresentation>();
            var so = new SerializedObject(pres); var arr = so.FindProperty("outfitPrefabs"); arr.arraySize = 8;
            for (int k = 0; k < 8; k++) arr.GetArrayElementAtIndex(k).objectReferenceValue = outfits[k];
            so.ApplyModifiedPropertiesWithoutUndo(); PrefabUtility.SaveAsPrefabAsset(pr, pp);
        }
        finally { PrefabUtility.UnloadPrefabContents(pr); }
        ArtKit.SetSlot(pp, outfits[0]);
        AssetDatabase.SaveAssets();
        return "outfits ok";
    }
}
