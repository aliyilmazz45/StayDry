using UnityEngine;
public static class Crop
{
 public static string Run(string src,string dst,int x,int y,int w,int h)
 {
  var t=new Texture2D(2,2);t.LoadImage(System.IO.File.ReadAllBytes(src));var o=new Texture2D(w,h,TextureFormat.RGB24,false);o.SetPixels(t.GetPixels(x,t.height-y-h,w,h));o.Apply();System.IO.File.WriteAllBytes(dst,o.EncodeToPNG());return dst;
 }
}
