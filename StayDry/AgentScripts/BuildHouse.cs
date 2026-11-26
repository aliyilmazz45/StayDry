using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class BuildHouse
{
    const string TP = "Assets/StayDry/ThirdParty";
    static Color Hex(string h) { ColorUtility.TryParseHtmlString(h, out var c); return c; }
    static Mesh cube => Resources.GetBuiltinResource<Mesh>("Cube.fbx");

    static GameObject B(Transform p, string n, Material m, Vector3 c, Vector3 s, bool shadows = true)
    {
        var g = ArtKit.Piece(p, n, cube, m, c, shadows); g.transform.localScale = s; return g;
    }
    static GameObject Box(Transform p, string n, Material m, Vector3 c, Vector3 s, float tile)
    {
        var mesh = ArtKit.Box("SM_House_" + n.Replace(" ", ""), s, tile); return ArtKit.Piece(p, n, mesh, m, c);
    }

    static Mesh Prism(string name, float w, float d, float h)
    {
        string path = ArtKit.Gen + "/Meshes/" + name + ".asset";
        var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path); bool create = mesh == null; if (create) mesh = new Mesh(); mesh.Clear();
        float x = w * .5f, z = d * .5f;
        var v = new List<Vector3>(); var t = new List<int>(); var uv = new List<Vector2>();
        void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 e) { int i = v.Count; v.AddRange(new[] { a, b, c, e }); float lu = (b - a).magnitude, lv = (e - a).magnitude; uv.AddRange(new[] { new Vector2(0, 0), new Vector2(lu, 0), new Vector2(lu, lv), new Vector2(0, lv) }); t.AddRange(new[] { i, i + 2, i + 1, i, i + 3, i + 2 }); }
        void Tri(Vector3 a, Vector3 b, Vector3 c) { int i = v.Count; v.AddRange(new[] { a, b, c }); uv.AddRange(new[] { Vector2.zero, Vector2.right, Vector2.up }); t.AddRange(new[] { i, i + 1, i + 2 }); }
        // Ridge runs along x so the gable faces the street (+z).
        Vector3 ridgeL = new Vector3(-x, h, 0), ridgeR = new Vector3(x, h, 0);
        Quad(new Vector3(-x, 0, z), new Vector3(x, 0, z), ridgeR, ridgeL);      // front slope
        Quad(new Vector3(x, 0, -z), new Vector3(-x, 0, -z), ridgeL, ridgeR);    // back slope
        Tri(new Vector3(-x, 0, -z), new Vector3(-x, 0, z), ridgeL);
        Tri(new Vector3(x, 0, z), new Vector3(x, 0, -z), ridgeR);
        mesh.SetVertices(v); mesh.SetTriangles(t, 0); mesh.SetUVs(0, uv); mesh.RecalculateNormals(); mesh.RecalculateBounds();
        if (create) AssetDatabase.CreateAsset(mesh, path); else EditorUtility.SetDirty(mesh);
        return mesh;
    }

    static void Window(Transform p, Vector3 c, Vector2 size, Material frame, Material glass, Material sill)
    {
        B(p, "WindowFrame", frame, c + new Vector3(0, 0, .04f), new Vector3(size.x + .2f, size.y + .2f, .1f));
        B(p, "WindowGlass", glass, c + new Vector3(0, 0, .095f), new Vector3(size.x, size.y, .02f), false);
        B(p, "WindowBarV", frame, c + new Vector3(0, 0, .11f), new Vector3(.06f, size.y, .03f), false);
        B(p, "WindowBarH", frame, c + new Vector3(0, size.y * .12f, .11f), new Vector3(size.x, .06f, .03f), false);
        B(p, "WindowSill", sill, c + new Vector3(0, -size.y * .5f - .13f, .12f), new Vector3(size.x + .35f, .08f, .26f));
    }

    public static string House()
    {
        var plasterTex = ArtKit.Tex("T_Plaster", 256, (x, y) => { float n = .7f * ArtKit.Noise(x * .05f, y * .05f, 31) + .3f * ArtKit.Noise(x * .3f, y * .3f, 32); float g = .9f + .1f * n; return new Color(g, g, g, 1); });
        var brickTex = ArtKit.Tex("T_Brick", 256, (x, y) =>
        {
            float u = x / 256f * 4, v = y / 256f * 8; int row = Mathf.FloorToInt(v); float uu = u + (row % 2) * .5f; int col = Mathf.FloorToInt(uu); float fu = uu - col, fv = v - row;
            float e = Mathf.Min(Mathf.Min(fu, 1 - fu) * 2, Mathf.Min(fv, 1 - fv)); float tone = .82f + .25f * ArtKit.Hash(col, row, 9);
            Color b = Hex("#9C4A36") * tone; b.a = 1; return Color.Lerp(Hex("#B9AFA2"), b, Mathf.SmoothStep(0, 1, e / .08f));
        });
        var roofTex = ArtKit.Tex("T_RoofTiles", 256, (x, y) =>
        {
            float v = y / 256f * 8, u = x / 256f * 8; int row = Mathf.FloorToInt(v); float fv = v - row; float uu = u + (row % 2) * .5f; float fu = uu - Mathf.Floor(uu);
            float shade = .55f + .45f * fv; float edge = Mathf.Min(fu, 1 - fu); float tone = .85f + .15f * ArtKit.Hash(Mathf.FloorToInt(uu), row, 5);
            Color c = Hex("#3E4A5C") * shade * tone; c.a = 1; return Color.Lerp(Hex("#232933"), c, Mathf.SmoothStep(0, 1, edge / .04f));
        });
        var plaster = ArtKit.Mat("M_HousePlaster", Hex("#E9D9BC"), .25f, plasterTex);
        var brick = ArtKit.Mat("M_HouseBrick", Color.white, .35f, brickTex);
        var roof = ArtKit.Mat("M_HouseRoof", Color.white, .6f, roofTex);
        var trim = ArtKit.Mat("M_HouseTrim", Hex("#F4F2EC"), .4f);
        var warmGlass = ArtKit.Mat("M_WindowWarm", Hex("#FFD58A"), .9f, null, Hex("#FFB547") * 1.6f);
        var darkGlass = ArtKit.Mat("M_WindowDark", Hex("#2C3D52"), .95f, null, null, .4f);
        var interior = ArtKit.Mat("M_HouseInterior", Hex("#C98B4F"), .2f, null, Hex("#FFB25C") * 1.1f);
        var doorWood = ArtKit.Mat("M_DoorWood", Hex("#2F5D7C"), .55f);
        var brass = ArtKit.Mat("M_Brass", Hex("#D9A441"), .85f, null, null, .9f);
        var lampGlow = ArtKit.Mat("M_LampGlow", Hex("#FFE2A8"), .2f, null, Hex("#FFC870") * 3.2f);
        var awning = ArtKit.Mat("M_HouseAwning", Hex("#B8352B"), .5f);
        var mat = ArtKit.Mat("M_DoorMat", Hex("#5B4636"), .1f);
        var stone = ArtKit.Mat("M_PorchStone", Hex("#B9B5AC"), .35f);

        // ---- Door visual (child of the animated hinge) ----
        var door = new GameObject("HouseDoorV2");
        B(door.transform, "Panel", doorWood, new Vector3(0, 1.1f, 0), new Vector3(1.08f, 2.18f, .07f));
        B(door.transform, "PanelInsetTop", doorWood, new Vector3(0, 1.6f, .045f), new Vector3(.8f, .7f, .03f));
        B(door.transform, "PanelInsetLow", doorWood, new Vector3(0, .55f, .045f), new Vector3(.8f, .6f, .03f));
        B(door.transform, "Glass", warmGlass, new Vector3(0, 1.62f, .065f), new Vector3(.6f, .5f, .01f), false);
        var knob = B(door.transform, "Knob", brass, new Vector3(.4f, 1.05f, .07f), new Vector3(.07f, .07f, .07f)); knob.GetComponent<MeshFilter>().sharedMesh = Resources.GetBuiltinResource<Mesh>("Sphere.fbx");
        var doorPrefab = ArtKit.SavePrefab(door, "Assets/StayDry/Prefabs/Visuals/HouseDoorV2.prefab");
        ArtKit.SetSlot("Assets/StayDry/Prefabs/RunEntryRoot.prefab", doorPrefab, "EntryStage/DoorHinge/ShopDoor");

        // ---- House shell on the stage ----
        var root = PrefabUtility.LoadPrefabContents("Assets/StayDry/Prefabs/RunEntryRoot.prefab");
        try
        {
            var stage = root.transform.Find("EntryStage");
            stage.localPosition = new Vector3(0, 0, -7.75f);
            var old = stage.Find("House"); if (old != null) UnityEngine.Object.DestroyImmediate(old.gameObject);
            var h = new GameObject("House").transform; h.SetParent(stage, false);
            float W = 7.6f, H = 6.6f, D = 6f;
            Box(h, "WallLeft", plaster, new Vector3(-(W * .5f + .7f) * .5f, H * .5f, -.1f), new Vector3(W * .5f - .7f, H, .2f), 2f);
            Box(h, "WallRight", plaster, new Vector3((W * .5f + .7f) * .5f, H * .5f, -.1f), new Vector3(W * .5f - .7f, H, .2f), 2f);
            Box(h, "WallLintel", plaster, new Vector3(0, (H + 2.3f) * .5f, -.1f), new Vector3(1.4f, H - 2.3f, .2f), 2f);
            Box(h, "Body", plaster, new Vector3(0, H * .5f, -D * .5f - .2f), new Vector3(W, H, D), 2f);
            Box(h, "Plinth", brick, new Vector3(0, .35f, .02f), new Vector3(W + .1f, .7f, .26f), 1f);
            B(h, "Interior", interior, new Vector3(0, 1.15f, -.69f), new Vector3(1.3f, 2.3f, 1.1f), false);
            // Door frame
            B(h, "FrameL", trim, new Vector3(-.68f, 1.2f, .03f), new Vector3(.16f, 2.4f, .16f));
            B(h, "FrameR", trim, new Vector3(.68f, 1.2f, .03f), new Vector3(.16f, 2.4f, .16f));
            B(h, "FrameTop", trim, new Vector3(0, 2.38f, .03f), new Vector3(1.52f, .16f, .16f));
            // Awning over the door
            var aw = B(h, "Awning", awning, new Vector3(0, 2.78f, .5f), new Vector3(2.1f, .07f, 1.05f)); aw.transform.localRotation = Quaternion.Euler(14, 0, 0);
            foreach (float s in new[] { -1f, 1f }) { var br = B(h, "AwningBracket", trim, new Vector3(s * .95f, 2.6f, .35f), new Vector3(.05f, .05f, .7f)); br.transform.localRotation = Quaternion.Euler(-30, 0, 0); }
            // Lamps beside the door
            foreach (float s in new[] { -1f, 1f })
            {
                B(h, "WallLampBox", trim, new Vector3(s * 1.05f, 2.05f, .12f), new Vector3(.2f, .3f, .2f));
                B(h, "WallLampGlow", lampGlow, new Vector3(s * 1.05f, 2.02f, .2f), new Vector3(.16f, .22f, .1f), false);
            }
            // Windows
            foreach (float x in new[] { -2.4f, 2.4f }) Window(h, new Vector3(x, 1.75f, 0), new Vector2(1.3f, 1.4f), trim, x < 0 ? warmGlass : darkGlass, trim);
            foreach (float x in new[] { -2.4f, 0f, 2.4f }) Window(h, new Vector3(x, 4.7f, 0), new Vector2(1.15f, 1.35f), trim, x > 0 ? warmGlass : darkGlass, trim);
            B(h, "FloorBand", trim, new Vector3(0, 3.35f, .02f), new Vector3(W + .1f, .14f, .24f));
            B(h, "Cornice", trim, new Vector3(0, H - .05f, .05f), new Vector3(W + .3f, .2f, .3f));
            // Roof + chimney
            var rg = new GameObject("Roof"); rg.transform.SetParent(h, false); rg.transform.localPosition = new Vector3(0, H, -D * .5f);
            rg.AddComponent<MeshFilter>().sharedMesh = Prism("SM_HouseRoof", W + .8f, D + 1.4f, 2.6f); rg.AddComponent<MeshRenderer>().sharedMaterial = roof;
            B(h, "Chimney", brick, new Vector3(2.4f, H + 2.2f, -3.6f), new Vector3(.7f, 2f, .7f));
            // Porch
            B(h, "Porch", stone, new Vector3(0, .015f, .7f), new Vector3(2.4f, .05f, 1.4f));
            B(h, "DoorMat", mat, new Vector3(0, .045f, .45f), new Vector3(1.0f, .02f, .6f), false);
            var p1 = ArtKit.Model(h, TP + "/KenneySuburban/planter.fbx", new Vector3(-1.5f, 0, .55f), 0, 2.4f);
            var t1 = ArtKit.Model(h, TP + "/KenneySuburban/tree-small.fbx", new Vector3(-1.5f, .25f, .55f), 0, 2.4f);
            var p2 = ArtKit.Model(h, TP + "/KenneySuburban/planter.fbx", new Vector3(1.5f, 0, .55f), 0, 2.4f);
            var t2 = ArtKit.Model(h, TP + "/KenneySuburban/tree-small.fbx", new Vector3(1.5f, .25f, .55f), 0, 2.4f);
            PrefabUtility.SaveAsPrefabAsset(root, "Assets/StayDry/Prefabs/RunEntryRoot.prefab");
        }
        finally { PrefabUtility.UnloadPrefabContents(root); }

        // ---- Scene wiring: opt into the house exit and the front intro camera ----
        var entry = UnityEngine.Object.FindFirstObjectByType<StayDry.Run.RunEntryController>();
        string log = "";
        var es = new SerializedObject(entry); es.FindProperty("stageInReady").boolValue = true; es.FindProperty("exitDistance").floatValue = 7f; es.ApplyModifiedPropertiesWithoutUndo();
        // Drop stale scene overrides of the stage transform / door visual.
        var stageT = entry.transform.Find("EntryStage");
        foreach (var p in new[] { "m_LocalPosition.x", "m_LocalPosition.y", "m_LocalPosition.z" }) { }
        PrefabUtility.RevertObjectOverride(stageT, InteractionMode.AutomatedAction);
        var doorSlot = entry.transform.Find("EntryStage/DoorHinge/ShopDoor");
        if (doorSlot != null)
        {
            var slot = doorSlot.GetComponent<StayDry.Presentation.VisualSlot>(); var vr = slot.Root;
            for (int i = vr.childCount - 1; i >= 0; i--) { var c = vr.GetChild(i).gameObject; if (!PrefabUtility.IsPartOfPrefabInstance(c) || PrefabUtility.IsAddedGameObjectOverride(c)) { log += " removed " + c.name; UnityEngine.Object.DestroyImmediate(c); } }
            PrefabUtility.RevertObjectOverride(slot, InteractionMode.AutomatedAction);
        }
        var camGo = GameObject.Find("MainCamera"); var rc = camGo.GetComponent<StayDry.Presentation.RunnerCamera>();
        var cs = new SerializedObject(rc); cs.FindProperty("introOrbit").boolValue = true;
        cs.FindProperty("introFocus").objectReferenceValue = GameObject.Find("PlayerRoot").transform.Find("VisualRoot");
        cs.FindProperty("introOffset").vector3Value = new Vector3(1.2f, 1.3f, 6.8f); cs.FindProperty("introLookOffset").vector3Value = new Vector3(0, -1.7f, 0); cs.FindProperty("introSheetLookOffset").vector3Value = new Vector3(0, -2.9f, 0); cs.FindProperty("introFlow").objectReferenceValue = UnityEngine.Object.FindFirstObjectByType<StayDry.Run.RunFlowController>(); cs.FindProperty("introFieldOfView").floatValue = 60; cs.FindProperty("introSeconds").floatValue = 1.7f;
        cs.ApplyModifiedPropertiesWithoutUndo();
        var scene = EditorSceneManager.GetActiveScene(); EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        return "house ok stage=" + stageT.localPosition + log;
    }
}
