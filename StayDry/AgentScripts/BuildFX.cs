using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class BuildFX
{
    static Color Hex(string h) { ColorUtility.TryParseHtmlString(h, out var c); return c; }

    static Material Particle(string name, Texture2D tex, Color tint, bool additive)
    {
        string path = ArtKit.Gen + "/Materials/" + name + ".mat";
        var sh = Shader.Find("Universal Render Pipeline/Particles/Unlit");
        var m = AssetDatabase.LoadAssetAtPath<Material>(path); if (m == null) { m = new Material(sh); AssetDatabase.CreateAsset(m, path); }
        m.shader = sh; m.SetTexture("_BaseMap", tex); m.SetColor("_BaseColor", tint);
        m.SetFloat("_Surface", 1); m.SetFloat("_Blend", additive ? 2 : 0);
        m.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha); m.SetFloat("_DstBlend", additive ? (float)UnityEngine.Rendering.BlendMode.One : (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        m.SetFloat("_ZWrite", 0); m.SetOverrideTag("RenderType", "Transparent"); m.renderQueue = 3000; m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
        EditorUtility.SetDirty(m); return m;
    }

    static Mesh Blob(string name, float rx, float rz, int seed)
    {
        string path = ArtKit.Gen + "/Meshes/" + name + ".asset";
        var mesh = AssetDatabase.LoadAssetAtPath<Mesh>(path); bool create = mesh == null; if (create) mesh = new Mesh(); mesh.Clear(); mesh.name = name;
        int n = 40; var v = new List<Vector3> { Vector3.zero }; var uv = new List<Vector2> { new Vector2(.5f, .5f) }; var t = new List<int>();
        for (int i = 0; i < n; i++)
        {
            float a = i * Mathf.PI * 2 / n;
            float k = .82f + .12f * Mathf.Sin(a * 3 + seed) + .07f * Mathf.Sin(a * 5 + seed * 2.3f) + .04f * Mathf.Sin(a * 9 + seed);
            v.Add(new Vector3(Mathf.Sin(a) * rx * k, 0, Mathf.Cos(a) * rz * k)); uv.Add(new Vector2(.5f + Mathf.Sin(a) * .5f * k, .5f + Mathf.Cos(a) * .5f * k));
            t.AddRange(new[] { 0, 1 + i, 1 + (i + 1) % n });
        }
        mesh.SetVertices(v); mesh.SetUVs(0, uv); mesh.SetTriangles(t, 0); mesh.RecalculateNormals(); mesh.RecalculateBounds();
        if (create) AssetDatabase.CreateAsset(mesh, path); else EditorUtility.SetDirty(mesh);
        return mesh;
    }

    static Mesh LowDrop()
    {
        string path = ArtKit.Gen + "/Meshes/SM_DropLow.asset"; var m = AssetDatabase.LoadAssetAtPath<Mesh>(path); bool create = m == null; if (create) m = new Mesh(); m.Clear(); m.name = "DropLow";
        float r = .5f; m.vertices = new[] { new Vector3(0, r, 0), new Vector3(r, 0, 0), new Vector3(0, 0, r), new Vector3(-r, 0, 0), new Vector3(0, 0, -r), new Vector3(0, -r * 1.2f, 0) };
        m.triangles = new[] { 0, 2, 1, 0, 3, 2, 0, 4, 3, 0, 1, 4, 5, 1, 2, 5, 2, 3, 5, 3, 4, 5, 4, 1 }; m.RecalculateNormals(); m.RecalculateBounds();
        if (create) AssetDatabase.CreateAsset(m, path); else EditorUtility.SetDirty(m); return m;
    }
    public static string Puddle()
    {
        var ring = ArtKit.Tex("T_RippleRing", 64, (x, y) => { float d = new Vector2(x - 31.5f, y - 31.5f).magnitude / 31.5f; float a = Mathf.Clamp01(1 - Mathf.Abs(d - .78f) / .13f); return new Color(1, 1, 1, a * a); });
        // Soft-edged water: radial alpha so the puddle melts into the asphalt.
        var water = ArtKit.Tex("T_PuddleAlpha", 64, (x, y) => { float d = new Vector2(x - 31.5f, y - 31.5f).magnitude / 31.5f; float a = Mathf.Clamp01((1 - d) / .25f); return new Color(1, 1, 1, Mathf.SmoothStep(0, 1, a)); });
        var mWater = ArtKit.Mat("M_PuddleWater", new Color(.21f, .42f, .64f, .90f), .97f, water, Hex("#163858"), .25f, null, true);
        var mRipple = Particle("M_RainRipple", ring, new Color(.8f, .88f, .95f, .55f), false);
        var root = new GameObject("PuddleArtV2");
        var g = new GameObject("Water"); g.transform.SetParent(root.transform, false); g.transform.localPosition = new Vector3(0, .004f, 0);
        g.AddComponent<MeshFilter>().sharedMesh = Blob("SM_PuddleBlob", 1.2f, 1.75f, 3); var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = mWater; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        var pgo = new GameObject("RainRipples"); pgo.transform.SetParent(root.transform, false); pgo.transform.localPosition = new Vector3(0, .02f, 0);
        var ps = pgo.AddComponent<ParticleSystem>(); ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = ps.main; main.duration = 1; main.loop = true; main.playOnAwake = false; main.startLifetime = .55f; main.startSpeed = 0; main.startSize = new ParticleSystem.MinMaxCurve(.2f, .42f); main.maxParticles = 30; main.simulationSpace = ParticleSystemSimulationSpace.Local; main.startColor = new Color(1, 1, 1, .8f);
        var em = ps.emission; em.rateOverTime = 26;
        var sh = ps.shape; sh.shapeType = ParticleSystemShapeType.Box; sh.scale = new Vector3(1.8f, .01f, 2.6f);
        var sz = ps.sizeOverLifetime; sz.enabled = true; sz.size = new ParticleSystem.MinMaxCurve(1, AnimationCurve.EaseInOut(0, .15f, 1, 1));
        var col = ps.colorOverLifetime; col.enabled = true; var grad = new Gradient(); grad.SetKeys(new[] { new GradientColorKey(Color.white, 0), new GradientColorKey(Color.white, 1) }, new[] { new GradientAlphaKey(.9f, 0), new GradientAlphaKey(0, 1) }); col.color = grad;
        var pr = pgo.GetComponent<ParticleSystemRenderer>(); pr.renderMode = ParticleSystemRenderMode.HorizontalBillboard; pr.sharedMaterial = mRipple; pr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        var rip = root.AddComponent<StayDry.Presentation.PuddleRipples>(); var so = new SerializedObject(rip); so.FindProperty("ripples").objectReferenceValue = ps; so.ApplyModifiedPropertiesWithoutUndo();
        var prefab = ArtKit.SavePrefab(root, "Assets/StayDry/Prefabs/Visuals/PuddleArtV2.prefab");
        ArtKit.SetSlot("Assets/StayDry/Prefabs/Puddle.prefab", prefab);
        // Splash water: soft translucent white-blue instead of saturated cyan.
        var curtain = AssetDatabase.LoadAssetAtPath<Material>("Assets/StayDry/Prefabs/Visuals/WaterCurtain.mat");
        curtain.shader = Shader.Find("Universal Render Pipeline/Unlit");
        curtain.SetColor("_BaseColor", new Color(.62f, .8f, 1f, .5f)); curtain.SetFloat("_Surface", 1); curtain.SetFloat("_Blend", 0);
        curtain.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha); curtain.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha); curtain.SetFloat("_ZWrite", 0); curtain.SetFloat("_Cull", 0);
        curtain.SetOverrideTag("RenderType", "Transparent"); curtain.renderQueue = 3000; curtain.EnableKeyword("_SURFACE_TYPE_TRANSPARENT"); EditorUtility.SetDirty(curtain);
        var drop = ArtKit.Mat("M_SplashDrop", new Color(.66f, .83f, 1f, .78f), .95f, null, null, 0, null, true);
        var sw = PrefabUtility.LoadPrefabContents("Assets/StayDry/Prefabs/SplashWave.prefab");
        try { foreach (var rr in sw.GetComponentsInChildren<MeshRenderer>(true)) if (rr.name.StartsWith("SplashDrop") || rr.name.StartsWith("Droplet")) { rr.sharedMaterial = drop; rr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; rr.receiveShadows = false; rr.GetComponent<MeshFilter>().sharedMesh = LowDrop(); } PrefabUtility.SaveAsPrefabAsset(sw, "Assets/StayDry/Prefabs/SplashWave.prefab"); }
        finally { PrefabUtility.UnloadPrefabContents(sw); }
        AssetDatabase.SaveAssets();
        return "puddle+splash ok";
    }

    public static string Mood()
    {
        RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Linear; RenderSettings.fogColor = Hex("#56667A"); RenderSettings.fogStartDistance = 48; RenderSettings.fogEndDistance = 185;
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight; RenderSettings.ambientSkyColor = Hex("#9AA9BE"); RenderSettings.ambientEquatorColor = Hex("#76839A"); RenderSettings.ambientGroundColor = Hex("#3C4048");
        var sun = GameObject.Find("StreetSun").GetComponent<Light>(); sun.color = Hex("#DCE4F2"); sun.intensity = 1.05f; sun.transform.rotation = Quaternion.Euler(52, 330, 0); sun.shadowStrength = .55f;
        var cam = GameObject.Find("MainCamera").GetComponent<Camera>(); cam.backgroundColor = Hex("#56667A"); cam.farClipPlane = 210;
        // Rain: visible slanted streaks, still driven by the feedback controller's manual clock.
        var streak = ArtKit.Tex("T_RainStreak", 32, (x, y) => { float u = Mathf.Abs(x - 15.5f) / 15.5f; float v = y / 31f; float a = Mathf.Clamp01(1 - u * 1.6f) * Mathf.Sin(v * Mathf.PI); return new Color(1, 1, 1, a); });
        var mRain = Particle("M_RainStreak", streak, new Color(.82f, .88f, .96f, .5f), false);
        var rainGo = GameObject.Find("RunFeedbackRoot").transform.Find("Rain"); var ps = rainGo.GetComponent<ParticleSystem>();
        var main = ps.main; main.startLifetime = .85f; main.startSpeed = new ParticleSystem.MinMaxCurve(15, 18); main.startSize = new ParticleSystem.MinMaxCurve(.035f, .05f); main.maxParticles = 480; main.startColor = new Color(1, 1, 1, .75f); main.gravityModifier = 0; main.simulationSpace = ParticleSystemSimulationSpace.World;
        var em = ps.emission; em.rateOverTime = 430;
        var sh = ps.shape; sh.enabled = true; sh.shapeType = ParticleSystemShapeType.Box; sh.scale = new Vector3(14, 26, .5f); sh.position = Vector3.zero;
        var r = rainGo.GetComponent<ParticleSystemRenderer>(); r.renderMode = ParticleSystemRenderMode.Stretch; r.lengthScale = 2f; r.velocityScale = .045f; r.sharedMaterial = mRain; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        rainGo.localRotation = Quaternion.Euler(80, 0, 0);
        EditorUtility.SetDirty(ps); EditorUtility.SetDirty(sun); EditorUtility.SetDirty(cam);
        var scene = EditorSceneManager.GetActiveScene(); EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
        return "mood ok";
    }
}
