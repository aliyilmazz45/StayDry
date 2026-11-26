using UnityEngine;
public static class Compose
{
    // Places PNGs side by side at half scale.
    public static string Strip(string[] paths, string outPath)
    {
        var texs = new Texture2D[paths.Length]; int w = 0, h = 0;
        for (int i = 0; i < paths.Length; i++) { texs[i] = new Texture2D(2, 2); ImageConversion.LoadImage(texs[i], System.IO.File.ReadAllBytes(paths[i])); w += texs[i].width / 2; h = Mathf.Max(h, texs[i].height / 2); }
        var o = new Texture2D(w, h, TextureFormat.RGB24, false); int x0 = 0;
        foreach (var t in texs) { for (int y = 0; y < t.height / 2; y++) for (int x = 0; x < t.width / 2; x++) o.SetPixel(x0 + x, y, t.GetPixelBilinear((x + .5f) / (t.width / 2f), (y + .5f) / (t.height / 2f))); x0 += t.width / 2; Object.DestroyImmediate(t); }
        System.IO.File.WriteAllBytes(outPath, o.EncodeToPNG()); Object.DestroyImmediate(o); return outPath;
    }
}
