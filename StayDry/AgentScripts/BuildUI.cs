using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;

public static class BuildUI
{
    static Color Hex(string h) { ColorUtility.TryParseHtmlString(h, out var c); return c; }
    static readonly Color Panel = new Color(.063f, .11f, .165f, .93f), Primary = Hex("#FFC93C"), PrimaryText = Hex("#1D2733"), Secondary = Hex("#2A4158"), Accent = Hex("#3FD0C9");
    static Font lilita; static Sprite round, pill, circle, vgrad;

    static Sprite MakeSprite(string name, int size, int border, Func<int, int, Color> f)
    {
        ArtKit.Tex(name, size, f);
        string path = ArtKit.Gen + "/Textures/" + name + ".png";
        var imp = (TextureImporter)AssetImporter.GetAtPath(path);
        imp.textureType = TextureImporterType.Sprite; imp.spriteImportMode = SpriteImportMode.Single; imp.mipmapEnabled = false; imp.wrapMode = TextureWrapMode.Clamp;
        imp.spriteBorder = new Vector4(border, border, border, border); imp.alphaIsTransparency = true; imp.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
    static float RoundAlpha(int x, int y, int size, float r)
    {
        float cx = Mathf.Clamp(x + .5f, r, size - r), cy = Mathf.Clamp(y + .5f, r, size - r);
        float d = new Vector2(x + .5f - cx, y + .5f - cy).magnitude; return Mathf.Clamp01(r - d + .5f);
    }
    static void Assets()
    {
        lilita = AssetDatabase.LoadAssetAtPath<Font>("Assets/StayDry/Art/Fonts/LilitaOne-Regular.ttf");
        round = MakeSprite("UI_Round", 96, 40, (x, y) => new Color(1, 1, 1, RoundAlpha(x, y, 96, 38)));
        pill = MakeSprite("UI_Pill", 96, 47, (x, y) => new Color(1, 1, 1, RoundAlpha(x, y, 96, 48)));
        circle = MakeSprite("UI_Circle", 128, 0, (x, y) => new Color(1, 1, 1, Mathf.Clamp01(63.5f - new Vector2(x - 63.5f, y - 63.5f).magnitude + .5f)));
        vgrad = MakeSprite("UI_VGradient", 64, 0, (x, y) => { float v = y / 63f; float a = Mathf.Pow(Mathf.Abs(v - .5f) * 2, 2.2f) * .85f; return new Color(0, 0, 0, a); });
    }

    static void Rounded(Image img, Sprite s, Color c, float ppu = 1.6f) { img.sprite = s; img.type = Image.Type.Sliced; img.pixelsPerUnitMultiplier = ppu; img.color = c; }
    static void Font(Text t, int size = 0, Color? col = null, TextAnchor? align = null)
    {
        if (t == null) return; t.font = lilita; if (size > 0) t.fontSize = size; if (col.HasValue) t.color = col.Value; if (align.HasValue) t.alignment = align.Value;
        var sh = t.GetComponent<Shadow>(); if (sh == null) sh = t.gameObject.AddComponent<Shadow>(); sh.effectColor = new Color(0, 0, 0, .35f); sh.effectDistance = new Vector2(0, -2);
    }
    static RectTransform R(Transform t) => (RectTransform)t;
    static void Place(Transform t, Vector2 aMin, Vector2 aMax, Vector2 pivot, Vector2 pos, Vector2 size) { var r = R(t); r.anchorMin = aMin; r.anchorMax = aMax; r.pivot = pivot; r.anchoredPosition = pos; r.sizeDelta = size; }
    static Text Label(Transform button) { var t = button.GetComponentInChildren<Text>(true); return t; }

    static bool IsPrimaryName(string n) => n == "Play" || n == "StartRun" || n == "Resume" || n == "LossRestart" || n == "Back" || n.Contains("Continue") || n == "Buy" || n == "Confirm";

    /// <summary>Generic look for every canvas: rounded cards and buttons, Lilita font on titles and buttons.</summary>
    static void Generic(GameObject canvasRoot)
    {
        foreach (var img in canvasRoot.GetComponentsInChildren<Image>(true))
        {
            if (img.sprite != null && img.sprite.name != "UI_Round" && img.sprite.name != "UI_Pill" && img.sprite.name != "UI_Circle") continue; // keep authored icons/tracks
            var btn = img.GetComponent<Button>();
            var rt = img.rectTransform; bool fullScreen = rt.anchorMin == Vector2.zero && rt.anchorMax == Vector2.one && rt.sizeDelta == Vector2.zero;
            if (btn != null)
            {
                bool primary = IsPrimaryName(img.name) || ColorUtility.ToHtmlStringRGB(img.color) == "14878F";
                Rounded(img, pill, primary ? Primary : Secondary);
                var cb = btn.colors; cb.normalColor = Color.white; cb.highlightedColor = new Color(1, 1, 1, .95f); cb.pressedColor = new Color(.85f, .85f, .85f, 1); cb.disabledColor = new Color(.6f, .6f, .6f, .55f); cb.fadeDuration = .06f; btn.colors = cb;
                var l = Label(img.transform); if (l != null) { Font(l, Mathf.Max(l.fontSize, 20), primary ? PrimaryText : Color.white); if (primary) { var s = l.GetComponent<Shadow>(); if (s) s.effectColor = new Color(1, 1, 1, .25f); } }
            }
            else if (fullScreen && img.color.a > .9f) { img.sprite = null; img.color = new Color(.02f, .05f, .09f, .62f); }
            else if (img.color.a > .5f && (img.name.Contains("Card") || img.name.Contains("Counter") || img.name.Contains("Warning") || img.name.Contains("Hint") || img.name.Contains("Background")))
            {
                var c = img.color; Rounded(img, round, new Color(Panel.r, Panel.g, Panel.b, Mathf.Min(c.a, .92f)), 2.2f);
            }
        }
        foreach (var t in canvasRoot.GetComponentsInChildren<Text>(true))
        {
            if (t.font == lilita) continue;
            if (t.fontSize >= 26 || t.name == "Title") Font(t, Mathf.Max(t.fontSize, 30));
            else if (t.name == "Label" || t.name.EndsWith("Caption") || t.name == "Value") Font(t);
        }
    }

    static void Home(GameObject flow)
    {
        var home = flow.transform.Find("SafeArea/Home");
        var bg = home.GetComponent<Image>(); bg.sprite = vgrad; bg.type = Image.Type.Simple; bg.color = Color.white;
        var card = home.Find("HomeCard"); Place(card, Vector2.zero, Vector2.one, new Vector2(.5f, .5f), Vector2.zero, Vector2.zero);
        var eyebrow = card.Find("Eyebrow").GetComponent<Text>(); Place(eyebrow.transform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(.5f, 1), new Vector2(0, -54), new Vector2(-40, 26));
        eyebrow.alignment = TextAnchor.MiddleCenter; Font(eyebrow, 17, Hex("#9FE6E2")); eyebrow.text = "YAĞMURLU ŞEHİR · SONSUZ KOŞU";
        var title = card.Find("Title").GetComponent<Text>(); Place(title.transform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(.5f, 1), new Vector2(0, -78), new Vector2(-40, 96));
        title.alignment = TextAnchor.MiddleCenter; Font(title, 78, Primary); var ol = title.GetComponent<Outline>(); if (ol == null) ol = title.gameObject.AddComponent<Outline>(); ol.effectColor = new Color(.11f, .16f, .22f, .9f); ol.effectDistance = new Vector2(3, -3);
        var sub = card.Find("Subtitle").GetComponent<Text>(); Place(sub.transform, new Vector2(0, 1), new Vector2(1, 1), new Vector2(.5f, 1), new Vector2(0, -176), new Vector2(-40, 56));
        sub.alignment = TextAnchor.MiddleCenter; Font(sub, 20, Color.white);
        var wallet = card.Find("Wallet").GetComponent<Text>(); Place(wallet.transform, new Vector2(.5f, 1), new Vector2(.5f, 1), new Vector2(.5f, 1), new Vector2(0, -240), new Vector2(330, 44));
        wallet.alignment = TextAnchor.MiddleCenter; Font(wallet, 22, Primary);
        var wb = card.Find("WalletChip"); if (wb == null) { wb = new GameObject("WalletChip", typeof(RectTransform), typeof(Image)).transform; wb.SetParent(card, false); }
        Place(wb, new Vector2(.5f, 1), new Vector2(.5f, 1), new Vector2(.5f, 1), new Vector2(0, -240), new Vector2(330, 44)); Rounded(wb.GetComponent<Image>(), pill, new Color(.05f, .09f, .14f, .78f)); wb.GetComponent<Image>().raycastTarget = false; wb.SetSiblingIndex(wallet.transform.GetSiblingIndex());
        var play = card.Find("Play"); Place(play, new Vector2(.5f, 0), new Vector2(.5f, 0), new Vector2(.5f, 0), new Vector2(0, 150), new Vector2(380, 92));
        Font(Label(play), 40, PrimaryText);
        var settings = card.Find("Settings"); Place(settings, new Vector2(.5f, 0), new Vector2(.5f, 0), new Vector2(.5f, 0), new Vector2(0, 74), new Vector2(240, 58));
        Font(Label(settings), 22, Color.white);
        var rules = card.Find("Rules"); if (rules != null) rules.gameObject.SetActive(false);
    }

    static void Settings(GameObject flow)
    {
        foreach (var name in new[] { "Settings", "Pause" })
        {
            var p = flow.transform.Find("SafeArea/" + name); var c = p.GetChild(0);
            var img = c.GetComponent<Image>(); if (img == null) img = c.gameObject.AddComponent<Image>();
            Rounded(img, round, Panel, 2.2f); img.raycastTarget = true;
        }
    }

    static void Preparation(GameObject canvas)
    {
        var overlay = canvas.transform.Find("PreparationOverlay"); var oi = overlay.GetComponent<Image>(); oi.sprite = vgrad; oi.type = Image.Type.Simple; oi.color = new Color(1, 1, 1, .9f);
        var card = canvas.transform.Find("PreparationOverlay/SafeArea/PreparationCard");
        Place(card, new Vector2(.5f, 0), new Vector2(.5f, 0), new Vector2(.5f, 0), new Vector2(0, 10), new Vector2(500, 478));
        Rounded(card.GetComponent<Image>(), round, Panel, 2.2f);
        Place(card.Find("Title"), new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(22, -16), new Vector2(330, 40)); Font(card.Find("Title").GetComponent<Text>(), 30, Color.white);
        card.Find("Subtitle").gameObject.SetActive(false);
        Place(card.Find("Summary"), new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(22, -58), new Vector2(456, 50)); var sm = card.Find("Summary").GetComponent<Text>(); sm.fontSize = 18; sm.color = Hex("#9FE6E2");
        for (int i = 0; i < 3; i++)
        {
            var b = card.Find("Boost" + i); Place(b, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(18, -114 - i * 62), new Vector2(464, 56));
            var l = Label(b); if (l != null) { l.font = lilita; l.fontSize = 19; l.alignment = TextAnchor.MiddleLeft; l.supportRichText = true; var lr = R(l.transform); lr.offsetMin = new Vector2(20, 0); lr.offsetMax = new Vector2(-12, 0); }
        }
        Place(card.Find("Status"), new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(22, -300), new Vector2(456, 40)); var st = card.Find("Status").GetComponent<Text>(); st.fontSize = 15; st.color = Hex("#B9CBD8");
        Place(card.Find("ClearSelection"), new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(18, -346), new Vector2(222, 46));
        Place(card.Find("OpenShop"), new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(260, -346), new Vector2(222, 46));
        Place(card.Find("StartRun"), new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(18, -402), new Vector2(464, 64));
        Rounded(card.Find("StartRun").GetComponent<Image>(), pill, Primary); Font(Label(card.Find("StartRun")), 32, PrimaryText);
        Place(card.Find("Cancel"), new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(382, -18), new Vector2(100, 38));
    }

    static void Hud(GameObject hud)
    {
        var card = hud.transform.Find("SafeArea/HealthCard");
        Place(card, new Vector2(0, 1), new Vector2(1, 1), new Vector2(.5f, 1), new Vector2(0, -10), new Vector2(-24, 92));
        Rounded(card.GetComponent<Image>(), round, new Color(Panel.r, Panel.g, Panel.b, .82f), 2.2f);
        var hv = card.Find("HealthValue"); Place(hv, new Vector2(0, 1), new Vector2(.5f, 1), new Vector2(0, 1), new Vector2(46, -10), new Vector2(-46, 32)); Font(hv.GetComponent<Text>(), 24, Color.white, TextAnchor.MiddleLeft);
        var icon = card.Find("DropIcon"); if (icon == null) { icon = new GameObject("DropIcon", typeof(RectTransform), typeof(Image)).transform; icon.SetParent(card, false); }
        Place(icon, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(14, -12), new Vector2(26, 26)); var ii = icon.GetComponent<Image>(); ii.sprite = circle; ii.color = Accent; ii.raycastTarget = false;
        var dist = card.Find("Distance"); Place(dist, new Vector2(.5f, 1), new Vector2(1, 1), new Vector2(1, 1), new Vector2(-70, -8), new Vector2(-70, 36)); Font(dist.GetComponent<Text>(), 30, Color.white, TextAnchor.MiddleRight);
        var track = card.Find("HealthTrack"); Place(track, new Vector2(0, 1), new Vector2(1, 1), new Vector2(.5f, 1), new Vector2(-30, -48), new Vector2(-88, 16));
        Rounded(track.GetComponent<Image>(), pill, new Color(1, 1, 1, .12f), 6f);
        var fill = track.Find("HealthFill"); var fi = fill.GetComponent<Image>(); Rounded(fi, pill, Accent, 6f);
        var wet = card.Find("Wetness"); Place(wet, new Vector2(0, 1), new Vector2(.5f, 1), new Vector2(0, 1), new Vector2(16, -66), new Vector2(-16, 22)); var wt = wet.GetComponent<Text>(); wt.fontSize = 15; wt.color = Hex("#9FE6E2");
        var state = card.Find("State"); Place(state, new Vector2(.5f, 1), new Vector2(1, 1), new Vector2(1, 1), new Vector2(-74, -66), new Vector2(-74, 22)); var stt = state.GetComponent<Text>(); stt.fontSize = 14; stt.color = new Color(1, 1, 1, .6f);
        var pause = card.Find("Pause"); Place(pause, new Vector2(1, 1), new Vector2(1, 1), new Vector2(1, 1), new Vector2(-10, -10), new Vector2(54, 54));
        Rounded(pause.GetComponent<Image>(), circle, Secondary); pause.GetComponent<Image>().type = Image.Type.Simple; Font(Label(pause), 26, Color.white, TextAnchor.MiddleCenter);
        card.Find("Restart").gameObject.SetActive(false);
        var coin = hud.transform.Find("SafeArea/CoinCounter"); Place(coin, new Vector2(0, 1), new Vector2(0, 1), new Vector2(0, 1), new Vector2(12, -112), new Vector2(132, 42));
        Rounded(coin.GetComponent<Image>(), pill, new Color(Panel.r, Panel.g, Panel.b, .82f));
        var cv = coin.Find("Value"); var cvr = R(cv); cvr.offsetMin = new Vector2(46, 0); cvr.offsetMax = new Vector2(-12, 0); Font(cv.GetComponent<Text>(), 26, Primary, TextAnchor.MiddleLeft);
        var ci = coin.Find("CoinIcon"); if (ci == null) { ci = new GameObject("CoinIcon", typeof(RectTransform), typeof(Image)).transform; ci.SetParent(coin, false); }
        Place(ci, new Vector2(0, .5f), new Vector2(0, .5f), new Vector2(0, .5f), new Vector2(8, 0), new Vector2(30, 30)); var cii = ci.GetComponent<Image>(); cii.sprite = circle; cii.color = Primary; cii.raycastTarget = false;
        var warn = hud.transform.Find("SafeArea/EncounterWarning"); Place(warn, new Vector2(.36f, 1), new Vector2(.98f, 1), new Vector2(.5f, 1), new Vector2(0, -110), new Vector2(0, 62));
        Rounded(warn.GetComponent<Image>(), round, new Color(.42f, .22f, .03f, .94f), 2.2f); Font(warn.Find("WarningText").GetComponent<Text>(), 19, Hex("#FFE9A8"));
        var loss = hud.transform.Find("LossOverlay/LossCard"); if (loss != null) { Rounded(loss.GetComponent<Image>(), round, Panel, 2.2f); Font(loss.Find("Title").GetComponent<Text>(), 32, Primary); }
    }

    static void Controls(GameObject controls)
    {
        var bg = controls.transform.Find("SafeArea/RightUmbrellaControls/UmbrellaCaptionBackground");
        if (bg != null) Rounded(bg.GetComponent<Image>(), pill, new Color(Panel.r, Panel.g, Panel.b, .85f));
        var cap = controls.transform.Find("SafeArea/RightUmbrellaControls/UmbrellaCaption"); if (cap != null) Font(cap.GetComponent<Text>(), 18, Color.white);
    }

    static void Hint(GameObject flow)
    {
        var h = flow.transform.Find("SafeArea/ContextHint"); Place(h, new Vector2(.5f, .5f), new Vector2(.5f, .5f), new Vector2(.5f, .5f), new Vector2(0, -60), new Vector2(380, 84));
        Rounded(h.GetComponent<Image>(), round, new Color(Panel.r, Panel.g, Panel.b, .78f), 2.2f);
        Font(h.Find("Hint").GetComponent<Text>(), 22, Color.white, TextAnchor.MiddleCenter);
    }

    public static string PrepOnly()
    {
        Assets(); var c = GameObject.Find("BoostPreparationCanvas"); Preparation(c);
        var card = c.transform.Find("PreparationOverlay/SafeArea/PreparationCard");
        foreach (var n in new[] { "Boost3", "Boost4" }) { var b = card.Find(n); var btn = b.GetComponent<Button>(); for (int i = btn.onClick.GetPersistentEventCount() - 1; i >= 0; i--) UnityEditor.Events.UnityEventTools.RemovePersistentListener(btn.onClick, i); b.gameObject.SetActive(false); }
        foreach (var comp in c.GetComponentsInChildren<Component>(true)) if (comp != null && PrefabUtility.IsPartOfPrefabInstance(comp)) PrefabUtility.RecordPrefabInstancePropertyModifications(comp);
        var sc = EditorSceneManager.GetActiveScene(); EditorSceneManager.MarkSceneDirty(sc); EditorSceneManager.SaveScene(sc); return "prep ok";
    }
    public static string Style()
    {
        Assets();
        string log = "";
        foreach (var canvas in UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (canvas.transform.parent != null) continue;
            if (canvas.name.StartsWith("S0")) continue; // archived dev panels
            Generic(canvas.gameObject); log += canvas.name + " ";
        }
        var flow = GameObject.Find("RunFlowCanvas"); Home(flow); Settings(flow); Hint(flow);
        Preparation(GameObject.Find("BoostPreparationCanvas"));
        Hud(GameObject.Find("HealthHudCanvas"));
        Controls(GameObject.Find("RunControlsCanvas"));
        var scene = EditorSceneManager.GetActiveScene(); EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
        foreach (var canvas in UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None)) foreach (var c in canvas.GetComponentsInChildren<Component>(true)) if (c != null && PrefabUtility.IsPartOfPrefabInstance(c)) PrefabUtility.RecordPrefabInstancePropertyModifications(c);
        var sc = EditorSceneManager.GetActiveScene(); EditorSceneManager.MarkSceneDirty(sc); EditorSceneManager.SaveScene(sc);
        return "styled: " + log;
    }
}
