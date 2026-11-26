using UnityEngine;
using UnityEditor;
public static class Snap3
{
    public static string Outfits(int[] ids, float t, float yaw, string outPath)
    {
        var origin = new Vector3(0, 500, 0); var root = new GameObject("__o"); root.transform.position = origin;
        for (int k = 0; k < ids.Length; k++)
        {
            var p = AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/StayDry/Prefabs/Visuals/RunnerOutfitV2_{ids[k]}.prefab");
            var g = (GameObject)Object.Instantiate(p, root.transform); g.transform.localPosition = new Vector3((k - (ids.Length - 1) * .5f) * 1.1f, 0, 0); g.transform.localRotation = Quaternion.Euler(0, yaw, 0);
            g.GetComponent<StayDry.Presentation.CharacterVisualBindings>().Sample(StayDry.Presentation.CharacterPose.Run, t + k * .1f);
        }
        var cgo = new GameObject("__c"); var cam = cgo.AddComponent<Camera>(); cam.transform.position = origin + new Vector3(0, 1.1f, 4.2f); cam.transform.LookAt(origin + new Vector3(0, .85f, 0)); cam.fieldOfView = 34; cam.clearFlags = CameraClearFlags.SolidColor; cam.backgroundColor = new Color(.42f, .5f, .6f);
        var l = new GameObject("__l").AddComponent<Light>(); l.type = LightType.Directional; l.transform.rotation = Quaternion.Euler(35, 160, 0); l.intensity = 1.2f;
        var rt = new RenderTexture(1024, 640, 24); rt.antiAliasing = 4; cam.targetTexture = rt; cam.Render(); RenderTexture.active = rt; var tx = new Texture2D(1024, 640, TextureFormat.RGB24, false); tx.ReadPixels(new Rect(0, 0, 1024, 640), 0, 0); RenderTexture.active = null;
        System.IO.File.WriteAllBytes(outPath, tx.EncodeToPNG()); Object.DestroyImmediate(root); Object.DestroyImmediate(cgo); Object.DestroyImmediate(l.gameObject); Object.DestroyImmediate(rt);
        return outPath;
    }
}
