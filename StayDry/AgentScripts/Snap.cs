using UnityEngine;
using UnityEditor;
public static class Snap
{
    // Renders assets laid out in a row at x spacing, viewed from camPos toward look.
    public static string Row(string[] paths, float spacing, float scale, float yaw, float[] cam, string outPath)
    {
        var root = new GameObject("__snaproot");
        for (int i = 0; i < paths.Length; i++)
        {
            var a = AssetDatabase.LoadAssetAtPath<GameObject>(paths[i]);
            var g = (GameObject)Object.Instantiate(a, root.transform);
            g.transform.position = new Vector3(i * spacing, 0, 0); g.transform.localScale = Vector3.one * scale; g.transform.rotation = Quaternion.Euler(0, yaw, 0);
        }
        var cgo = new GameObject("__snapcam"); var c = cgo.AddComponent<Camera>();
        cgo.transform.position = new Vector3(cam[0], cam[1], cam[2]); cgo.transform.LookAt(new Vector3(cam[3], cam[4], cam[5]));
        c.fieldOfView = 50; c.clearFlags = CameraClearFlags.SolidColor; c.backgroundColor = new Color(.5f, .6f, .7f);
        var lgo = new GameObject("__snaplight"); var l = lgo.AddComponent<Light>(); l.type = LightType.Directional; lgo.transform.rotation = Quaternion.Euler(40, -30, 0);
        var rt = new RenderTexture(1024, 576, 24); c.targetTexture = rt; c.Render();
        RenderTexture.active = rt; var t = new Texture2D(1024, 576, TextureFormat.RGB24, false); t.ReadPixels(new Rect(0, 0, 1024, 576), 0, 0); t.Apply(); RenderTexture.active = null;
        System.IO.File.WriteAllBytes(outPath, t.EncodeToPNG());
        Object.DestroyImmediate(root); Object.DestroyImmediate(cgo); Object.DestroyImmediate(lgo); Object.DestroyImmediate(rt); Object.DestroyImmediate(t);
        return outPath;
    }
}
