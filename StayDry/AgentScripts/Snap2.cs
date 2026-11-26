using UnityEngine;
using UnityEditor;
public static class Snap2
{
    public static string Pose(string path, string clip, float t, float scale, string texPath, float[] cam, string outPath)
    {
        var a = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        var g = (GameObject)Object.Instantiate(a); g.transform.localScale = Vector3.one * scale;
        foreach (var an in g.GetComponentsInChildren<Animator>()) Object.DestroyImmediate(an);
        foreach (var x in AssetDatabase.LoadAllAssetsAtPath(path)) if (x is AnimationClip c && c.name.EndsWith(clip) && !c.name.StartsWith("__")) c.SampleAnimation(g, t);
        if (!string.IsNullOrEmpty(texPath)) { var m = new Material(Shader.Find("Universal Render Pipeline/Lit")); m.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>(texPath)); foreach (var r in g.GetComponentsInChildren<Renderer>()) r.sharedMaterial = m; }
        var cgo = new GameObject("__cam"); var cm = cgo.AddComponent<Camera>(); cgo.transform.position = new Vector3(cam[0], cam[1], cam[2]); cgo.transform.LookAt(new Vector3(cam[3], cam[4], cam[5])); cm.fieldOfView = 40; cm.clearFlags = CameraClearFlags.SolidColor; cm.backgroundColor = new Color(.55f, .62f, .7f);
        var l = new GameObject("__l").AddComponent<Light>(); l.type = LightType.Directional; l.transform.rotation = Quaternion.Euler(35, 150, 0);
        var rt = new RenderTexture(512, 512, 24); cm.targetTexture = rt; cm.Render(); RenderTexture.active = rt; var t2 = new Texture2D(512, 512, TextureFormat.RGB24, false); t2.ReadPixels(new Rect(0, 0, 512, 512), 0, 0); RenderTexture.active = null;
        System.IO.File.WriteAllBytes(outPath, t2.EncodeToPNG());
        var b = g.GetComponentInChildren<Renderer>().bounds;
        Object.DestroyImmediate(g); Object.DestroyImmediate(cgo); Object.DestroyImmediate(l.gameObject); Object.DestroyImmediate(rt);
        return "bounds " + b.size;
    }
}
