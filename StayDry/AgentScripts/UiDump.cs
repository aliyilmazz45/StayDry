using UnityEngine;
using UnityEngine.UI;
using System.Text;
public static class UiDump
{
    static void D(Transform t, int d, StringBuilder sb, int max)
    {
        var rt = t as RectTransform; string info = "";
        if (rt != null) info = $" a=({rt.anchorMin.x:0.##},{rt.anchorMin.y:0.##})-({rt.anchorMax.x:0.##},{rt.anchorMax.y:0.##}) pos={rt.anchoredPosition} size={rt.sizeDelta}";
        var img = t.GetComponent<Image>(); if (img) info += $" IMG col={ColorUtility.ToHtmlStringRGBA(img.color)} spr={(img.sprite ? img.sprite.name : "-")} rc={img.raycastTarget}";
        var tx = t.GetComponent<Text>(); if (tx) info += $" TXT \"{tx.text.Replace("\n", "\n")}\" fs={tx.fontSize} col={ColorUtility.ToHtmlStringRGBA(tx.color)} font={(tx.font ? tx.font.name : "-")}";
        if (t.GetComponent<Button>()) info += " BTN"; if (t.GetComponent<LayoutGroup>()) info += " " + t.GetComponent<LayoutGroup>().GetType().Name;
        sb.AppendLine(new string(' ', d) + t.name + (t.gameObject.activeSelf ? "" : "[off]") + info);
        if (d < max) foreach (Transform c in t) D(c, d + 1, sb, max);
    }
    public static string Go(string name, int max) { var g = GameObject.Find(name); var sb = new StringBuilder(); D(g.transform, 0, sb, max); return sb.ToString(); }
}
