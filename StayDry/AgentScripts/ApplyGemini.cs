using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using StayDry.Runner;
using StayDry.Splash;
using StayDry.Traffic;
using StayDry.Umbrella;
using StayDry.World;
using StayDry.Presentation;
using StayDry.Run;

public static class ApplyGemini
{
    static void EditPrefab(string path, Action<GameObject> action)
    {
        var root = PrefabUtility.LoadPrefabContents(path);
        try
        {
            action(root);
            PrefabUtility.SaveAsPrefabAsset(root, path);
        }
        finally { PrefabUtility.UnloadPrefabContents(root); }
    }

    static void Record(Component c)
    {
        if (c != null && PrefabUtility.IsPartOfPrefabInstance(c))
            PrefabUtility.RecordPrefabInstancePropertyModifications(c);
    }

    static GameObject EnsureCountdownPanel(Transform safeArea, out Text digitText, out Text captionText)
    {
        var lilita = AssetDatabase.LoadAssetAtPath<Font>("Assets/StayDry/Art/Fonts/LilitaOne-Regular.ttf");
        var circle = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/StayDry/Art/Generated/Textures/UI_Circle.png");
        var existing = safeArea.Find("ResumeCountdown");
        GameObject panel;
        if (existing != null)
        {
            panel = existing.gameObject;
        }
        else
        {
            panel = new GameObject("ResumeCountdown", typeof(RectTransform), typeof(Image));
            panel.transform.SetParent(safeArea, false);
        }
        var prt = (RectTransform)panel.transform;
        prt.anchorMin = Vector2.zero; prt.anchorMax = Vector2.one; prt.pivot = new Vector2(.5f, .5f);
        prt.anchoredPosition = Vector2.zero; prt.sizeDelta = Vector2.zero;
        var dim = panel.GetComponent<Image>();
        dim.sprite = null; dim.color = new Color(.03f, .07f, .12f, .28f); dim.raycastTarget = true;

        var badgeTr = panel.transform.Find("Badge");
        GameObject badge;
        if (badgeTr != null) badge = badgeTr.gameObject;
        else { badge = new GameObject("Badge", typeof(RectTransform), typeof(Image)); badge.transform.SetParent(panel.transform, false); }
        var brt = (RectTransform)badge.transform;
        brt.anchorMin = new Vector2(.5f, .55f); brt.anchorMax = new Vector2(.5f, .55f); brt.pivot = new Vector2(.5f, .5f);
        brt.anchoredPosition = Vector2.zero; brt.sizeDelta = new Vector2(228f, 228f);
        var bimg = badge.GetComponent<Image>();
        bimg.sprite = circle; bimg.type = Image.Type.Simple; bimg.color = new Color(.063f, .11f, .165f, .88f); bimg.raycastTarget = false;

        var digitTr = badge.transform.Find("Digit");
        GameObject digitGo;
        if (digitTr != null) digitGo = digitTr.gameObject;
        else { digitGo = new GameObject("Digit", typeof(RectTransform), typeof(Text)); digitGo.transform.SetParent(badge.transform, false); }
        var drt = (RectTransform)digitGo.transform;
        drt.anchorMin = new Vector2(0f, .16f); drt.anchorMax = new Vector2(1f, 1f); drt.pivot = new Vector2(.5f, .5f);
        drt.anchoredPosition = Vector2.zero; drt.sizeDelta = Vector2.zero;
        digitText = digitGo.GetComponent<Text>();
        digitText.font = lilita; digitText.fontSize = 114; digitText.alignment = TextAnchor.MiddleCenter;
        digitText.color = new Color(1f, .788f, .235f, 1f); digitText.text = "3"; digitText.raycastTarget = false;
        var ol = digitGo.GetComponent<Outline>(); if (ol == null) ol = digitGo.AddComponent<Outline>();
        ol.effectColor = new Color(.11f, .16f, .22f, .95f); ol.effectDistance = new Vector2(3, -3);

        var capTr = badge.transform.Find("Caption");
        GameObject capGo;
        if (capTr != null) capGo = capTr.gameObject;
        else { capGo = new GameObject("Caption", typeof(RectTransform), typeof(Text)); capGo.transform.SetParent(badge.transform, false); }
        var crt = (RectTransform)capGo.transform;
        crt.anchorMin = new Vector2(0f, .07f); crt.anchorMax = new Vector2(1f, .28f); crt.pivot = new Vector2(.5f, .5f);
        crt.anchoredPosition = Vector2.zero; crt.sizeDelta = Vector2.zero;
        captionText = capGo.GetComponent<Text>();
        captionText.font = lilita; captionText.fontSize = 22; captionText.alignment = TextAnchor.MiddleCenter;
        captionText.color = new Color(.624f, .902f, .886f, 1f); captionText.text = "HAZIR OL"; captionText.raycastTarget = false;

        panel.SetActive(false);
        return panel;
    }

    public static string ConfigureSceneAndPrefabs()
    {
        var log = new List<string>();

        // 1. TrafficRoot prefab
        EditPrefab("Assets/StayDry/Prefabs/TrafficRoot.prefab", root =>
        {
            var tc = root.GetComponent<TrafficController>();
            var so = new SerializedObject(tc);
            so.FindProperty("useSpeedRamp").boolValue = true;
            so.FindProperty("edgeAligned").boolValue = true;
            so.FindProperty("compensateWaterFlight").boolValue = true;
            so.FindProperty("allowPipelinedTraffic").boolValue = true;
            so.FindProperty("ambientOuterTraffic").boolValue = true;
            so.ApplyModifiedPropertiesWithoutUndo();
        });
        log.Add("TrafficRoot.prefab");

        // 2. SplashWorld prefab
        EditPrefab("Assets/StayDry/Prefabs/SplashWorld.prefab", root =>
        {
            var sw = root.GetComponent<SplashWorldController>();
            var so = new SerializedObject(sw);
            so.FindProperty("waveSpeed").doubleValue = 12.0;
            so.ApplyModifiedPropertiesWithoutUndo();
        });
        log.Add("SplashWorld.prefab");

        // 3. EndlessWorld prefab
        EditPrefab("Assets/StayDry/Prefabs/EndlessWorld.prefab", root =>
        {
            var ew = root.GetComponent<EndlessWorldController>();
            var so = new SerializedObject(ew);
            so.FindProperty("behind").doubleValue = 30.0;
            so.FindProperty("ahead").doubleValue = 210.0;
            so.ApplyModifiedPropertiesWithoutUndo();
        });
        log.Add("EndlessWorld.prefab");

        // 4. Player prefab & Umbrella prefab
        EditPrefab("Assets/StayDry/Prefabs/Player.prefab", root =>
        {
            var presentation = root.GetComponent<CharacterPresentation>();
            if (presentation != null)
            {
                var data = new SerializedObject(presentation);
                data.FindProperty("runningVisualScale").floatValue = 1.50f;
                data.FindProperty("porchVisualScale").floatValue = 1.10f;
                data.FindProperty("runningUmbrellaLift").floatValue = .58f;
                data.FindProperty("maximumLaneRoll").floatValue = 1f;
                data.FindProperty("maximumLaneYaw").floatValue = 4f;
                data.ApplyModifiedPropertiesWithoutUndo();
            }
            var rc = root.GetComponent<RunnerController>();
            if (rc != null)
            {
                var so = new SerializedObject(rc);
                so.FindProperty("normalizeRootScale").boolValue = true;
                so.FindProperty("tuning").FindPropertyRelative("LaneChangeSeconds").doubleValue = 0.18;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
            foreach (var uc in root.GetComponentsInChildren<UmbrellaController>(true))
            {
                var so = new SerializedObject(uc);
                so.FindProperty("fixedOverhead").boolValue = true;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
        });
        EditPrefab("Assets/StayDry/Prefabs/Umbrella.prefab", root =>
        {
            foreach (var uc in root.GetComponentsInChildren<UmbrellaController>(true))
            {
                var so = new SerializedObject(uc);
                so.FindProperty("fixedOverhead").boolValue = true;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
        });
        log.Add("Player+Umbrella.prefab");

        // 5. RunEntryRoot prefab (natural door exit matching 4.5 m/s start speed)
        EditPrefab("Assets/StayDry/Prefabs/RunEntryRoot.prefab", root =>
        {
            var re = root.GetComponent<RunEntryController>();
            if (re != null)
            {
                var so = new SerializedObject(re);
                so.FindProperty("exitSpeed").floatValue = 4.6f;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
        });
        log.Add("RunEntryRoot.prefab");

        // 6. RunControls prefab (hide right-side umbrella drag bar)
        EditPrefab("Assets/StayDry/Prefabs/UI/RunControls.prefab", root =>
        {
            var umb = root.transform.Find("SafeArea/RightUmbrellaControls");
            if (umb != null) umb.gameObject.SetActive(false);
        });
        log.Add("RunControls.prefab");

        // 6b. RunFlow prefab (add 3-2-1 ResumeCountdown overlay, disable Hint box, widen Wallet chip for personal best)
        EditPrefab("Assets/StayDry/Prefabs/UI/RunFlow.prefab", root =>
        {
            var sa = root.transform.Find("SafeArea");
            var rf = root.GetComponent<RunFlowController>();
            if (sa != null && rf != null)
            {
                var hintTr = sa.Find("Hint");
                if (hintTr != null) hintTr.gameObject.SetActive(false);
                var homeCard = sa.Find("Home/HomeCard");
                if (homeCard != null)
                {
                    var chip = homeCard.Find("WalletChip") as RectTransform;
                    if (chip != null) chip.sizeDelta = new Vector2(448f, 46f);
                    var wt = homeCard.Find("Wallet")?.GetComponent<Text>();
                    if (wt != null)
                    {
                        wt.rectTransform.sizeDelta = new Vector2(432f, 46f);
                        wt.resizeTextForBestFit = true; wt.resizeTextMinSize = 13; wt.resizeTextMaxSize = 21;
                    }
                }
                var panel = EnsureCountdownPanel(sa, out var digit, out var cap);
                var so = new SerializedObject(rf);
                so.FindProperty("resumeCountdownPanel").objectReferenceValue = panel;
                so.FindProperty("resumeCountdownText").objectReferenceValue = digit;
                so.FindProperty("resumeCountdownCaption").objectReferenceValue = cap;
                so.FindProperty("resumeCountdownDuration").floatValue = 3f;
                so.ApplyModifiedPropertiesWithoutUndo();
            }
        });
        log.Add("RunFlow.prefab");

        // 6c. S22 RunTelemetryRoot prefab (sole event-driven local telemetry owner)
        string telemetryPrefabPath = "Assets/StayDry/Prefabs/RunTelemetryRoot.prefab";
        var existingTelPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(telemetryPrefabPath);
        if (existingTelPrefab == null)
        {
            var tmp = new GameObject("RunTelemetryRoot", typeof(StayDry.Telemetry.RunTelemetryController));
            existingTelPrefab = PrefabUtility.SaveAsPrefabAsset(tmp, telemetryPrefabPath);
            UnityEngine.Object.DestroyImmediate(tmp);
        }
        log.Add("RunTelemetryRoot.prefab");

        // 7. Apply to active RunLoop scene and record prefab instance modifications
        var scene = EditorSceneManager.GetActiveScene();

        var traffic = UnityEngine.Object.FindFirstObjectByType<TrafficController>();
        if (traffic != null)
        {
            var so = new SerializedObject(traffic);
            so.FindProperty("useSpeedRamp").boolValue = true;
            so.FindProperty("edgeAligned").boolValue = true;
            so.FindProperty("compensateWaterFlight").boolValue = true;
            so.FindProperty("allowPipelinedTraffic").boolValue = true;
            so.FindProperty("ambientOuterTraffic").boolValue = true;
            so.ApplyModifiedPropertiesWithoutUndo();
            Record(traffic);
        }

        var splash = UnityEngine.Object.FindFirstObjectByType<SplashWorldController>();
        if (splash != null)
        {
            var so = new SerializedObject(splash);
            so.FindProperty("waveSpeed").doubleValue = 12.0;
            so.ApplyModifiedPropertiesWithoutUndo();
            Record(splash);
        }

        var world = UnityEngine.Object.FindFirstObjectByType<EndlessWorldController>();
        if (world != null)
        {
            var so = new SerializedObject(world);
            so.FindProperty("behind").doubleValue = 30.0;
            so.FindProperty("ahead").doubleValue = 210.0;
            so.ApplyModifiedPropertiesWithoutUndo();
            Record(world);
        }

        var runner = UnityEngine.Object.FindFirstObjectByType<RunnerController>();
        if (runner != null)
        {
            var so = new SerializedObject(runner);
            so.FindProperty("normalizeRootScale").boolValue = true;
            so.FindProperty("tuning").FindPropertyRelative("LaneChangeSeconds").doubleValue = 0.18;
            so.ApplyModifiedPropertiesWithoutUndo();
            Record(runner);
        }

        foreach (var uc in UnityEngine.Object.FindObjectsByType<UmbrellaController>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            var so = new SerializedObject(uc);
            so.FindProperty("fixedOverhead").boolValue = true;
            so.ApplyModifiedPropertiesWithoutUndo();
            Record(uc);
        }

        var entry = UnityEngine.Object.FindFirstObjectByType<RunEntryController>();
        if (entry != null)
        {
            var so = new SerializedObject(entry);
            so.FindProperty("exitSpeed").floatValue = 4.6f;
            so.FindProperty("splash").objectReferenceValue = splash;
            var owners = new Component[]
            {
                UnityEngine.Object.FindFirstObjectByType<TrafficController>(),
                UnityEngine.Object.FindFirstObjectByType<StayDry.Economy.RunCoinController>(),
                UnityEngine.Object.FindFirstObjectByType<RunFeedbackController>()
            };
            var visualOwners = so.FindProperty("runVisualOwners");
            visualOwners.arraySize = owners.Length;
            for (int i = 0; i < owners.Length; i++)
                visualOwners.GetArrayElementAtIndex(i).objectReferenceValue = owners[i];
            so.ApplyModifiedPropertiesWithoutUndo();
            Record(entry);
        }
        var character = UnityEngine.Object.FindFirstObjectByType<CharacterPresentation>();
        var umbrellaView = UnityEngine.Object.FindFirstObjectByType<UmbrellaAimView>();
        if (character != null && umbrellaView != null)
        {
            var data = new SerializedObject(character);
            data.FindProperty("umbrellaVisualPivot").objectReferenceValue = umbrellaView.TiltPivot;
            data.FindProperty("runningVisualScale").floatValue = 1.50f;
            data.FindProperty("porchVisualScale").floatValue = 1.10f;
            data.FindProperty("runningUmbrellaLift").floatValue = .58f;
            data.FindProperty("maximumLaneRoll").floatValue = 1f;
            data.FindProperty("maximumLaneYaw").floatValue = 4f;
            data.ApplyModifiedPropertiesWithoutUndo();
            Record(character);
        }

        // Hide umbrella bar in RunControlsCanvas & drop from RunFlow gameplayGroups + wire 3-2-1 ResumeCountdown
        var ctrl = GameObject.Find("RunControlsCanvas");
        CanvasGroup umbGroup = null;
        if (ctrl != null)
        {
            var umb = ctrl.transform.Find("SafeArea/RightUmbrellaControls");
            if (umb != null)
            {
                umbGroup = umb.GetComponent<CanvasGroup>();
                umb.gameObject.SetActive(false);
                EditorUtility.SetDirty(umb.gameObject);
            }
        }
        var flow = UnityEngine.Object.FindFirstObjectByType<RunFlowController>();
        if (flow != null)
        {
            var so = new SerializedObject(flow);
            if (umbGroup != null)
            {
                var gg = so.FindProperty("gameplayGroups");
                var kept = new List<UnityEngine.Object>();
                for (int i = 0; i < gg.arraySize; i++)
                {
                    var obj = gg.GetArrayElementAtIndex(i).objectReferenceValue;
                    if (obj != null && obj != umbGroup) kept.Add(obj);
                }
                gg.arraySize = kept.Count;
                for (int i = 0; i < kept.Count; i++) gg.GetArrayElementAtIndex(i).objectReferenceValue = kept[i];
            }
            var sa = flow.transform.Find("SafeArea");
            if (sa != null)
            {
                var hintTr = sa.Find("Hint");
                if (hintTr != null) { hintTr.gameObject.SetActive(false); EditorUtility.SetDirty(hintTr.gameObject); }
                var homeCard = sa.Find("Home/HomeCard");
                if (homeCard != null)
                {
                    var chip = homeCard.Find("WalletChip") as RectTransform;
                    if (chip != null) { chip.sizeDelta = new Vector2(448f, 46f); Record(chip); }
                    var wt = homeCard.Find("Wallet")?.GetComponent<Text>();
                    if (wt != null)
                    {
                        wt.rectTransform.sizeDelta = new Vector2(432f, 46f);
                        wt.resizeTextForBestFit = true; wt.resizeTextMinSize = 13; wt.resizeTextMaxSize = 21;
                        EditorUtility.SetDirty(wt); Record(wt);
                    }
                }
                var panelTr = sa.Find("ResumeCountdown");
                if (panelTr != null)
                {
                    so.FindProperty("resumeCountdownPanel").objectReferenceValue = panelTr.gameObject;
                    so.FindProperty("resumeCountdownText").objectReferenceValue = panelTr.Find("Badge/Digit")?.GetComponent<Text>();
                    so.FindProperty("resumeCountdownCaption").objectReferenceValue = panelTr.Find("Badge/Caption")?.GetComponent<Text>();
                }
            }
            so.FindProperty("resumeCountdownDuration").floatValue = 3f;
            so.ApplyModifiedPropertiesWithoutUndo();
            Record(flow);
        }

        // S22: Wire PlayerProfileController.runner, HealthHudView.profile/splash, and RunTelemetryRoot in scene
        var profileCtrl = UnityEngine.Object.FindFirstObjectByType<StayDry.Persistence.PlayerProfileController>();
        if (profileCtrl != null && runner != null)
        {
            var so = new SerializedObject(profileCtrl);
            so.FindProperty("runner").objectReferenceValue = runner;
            so.ApplyModifiedPropertiesWithoutUndo();
            Record(profileCtrl);
        }

        var healthHud = UnityEngine.Object.FindFirstObjectByType<StayDry.Health.HealthHudView>();
        if (healthHud != null)
        {
            var so = new SerializedObject(healthHud);
            so.FindProperty("profile").objectReferenceValue = profileCtrl;
            so.FindProperty("splash").objectReferenceValue = splash;
            so.ApplyModifiedPropertiesWithoutUndo();
            Record(healthHud);
            var lossBodyText = so.FindProperty("lossBody")?.objectReferenceValue as Text;
            if (lossBodyText != null)
            {
                lossBodyText.resizeTextForBestFit = true; lossBodyText.resizeTextMinSize = 13; lossBodyText.resizeTextMaxSize = 20;
                EditorUtility.SetDirty(lossBodyText); Record(lossBodyText);
            }
        }

        var telemetryCtrl = UnityEngine.Object.FindFirstObjectByType<StayDry.Telemetry.RunTelemetryController>();
        if (telemetryCtrl == null && existingTelPrefab != null)
        {
            var inst = (GameObject)PrefabUtility.InstantiatePrefab(existingTelPrefab);
            telemetryCtrl = inst.GetComponent<StayDry.Telemetry.RunTelemetryController>();
        }
        if (telemetryCtrl != null)
        {
            var sessionCtrl = UnityEngine.Object.FindFirstObjectByType<RunSessionController>();
            var healthCtrl = UnityEngine.Object.FindFirstObjectByType<StayDry.Health.RunHealthController>();
            var dirCtrl = UnityEngine.Object.FindFirstObjectByType<EncounterDirectorController>();
            var coinCtrl = UnityEngine.Object.FindFirstObjectByType<StayDry.Economy.RunCoinController>();
            var umbCtrl = UnityEngine.Object.FindFirstObjectByType<UmbrellaController>();
            var so = new SerializedObject(telemetryCtrl);
            so.FindProperty("session").objectReferenceValue = sessionCtrl;
            so.FindProperty("runner").objectReferenceValue = runner;
            so.FindProperty("health").objectReferenceValue = healthCtrl;
            so.FindProperty("splash").objectReferenceValue = splash;
            so.FindProperty("director").objectReferenceValue = dirCtrl;
            so.FindProperty("coins").objectReferenceValue = coinCtrl;
            so.FindProperty("profile").objectReferenceValue = profileCtrl;
            so.FindProperty("umbrella").objectReferenceValue = umbCtrl;
            so.ApplyModifiedPropertiesWithoutUndo();
            Record(telemetryCtrl);
        }

        var kb = UnityEngine.Object.FindFirstObjectByType<RunnerKeyboardInput>();
        if (kb != null && flow != null)
        {
            var so = new SerializedObject(kb);
            so.FindProperty("flow").objectReferenceValue = flow;
            so.ApplyModifiedPropertiesWithoutUndo();
            Record(kb);
        }

        // Camera framing: pulled back & elevated so BOTH outer lanes (+/-7.5 m) and outer minibuses stay 100% visible at the runner's Z line in 9:16 portrait
        var boosts = UnityEngine.Object.FindFirstObjectByType<StayDry.Equipment.RunBoostController>();
        var camGo = GameObject.Find("MainCamera");
        if (camGo != null)
        {
            var cam = camGo.GetComponent<Camera>();
            cam.fieldOfView = 97f;
            cam.farClipPlane = 220f;
            EditorUtility.SetDirty(cam);
            var rc = camGo.GetComponent<RunnerCamera>();
            var so = new SerializedObject(rc);
            so.FindProperty("offset").vector3Value = new Vector3(0f, 4.8f, -11.4f);
            so.FindProperty("lookAhead").floatValue = 18f;
            so.FindProperty("lateralFollow").floatValue = 0.03f;
            so.FindProperty("referencePortraitAspect").floatValue = 9f / 16f;
            so.FindProperty("introSideRadius").floatValue = 7f;
            so.FindProperty("introRoofLift").floatValue = 5.3f;
            so.FindProperty("introLookOffset").vector3Value = new Vector3(0f, .45f, 0f);
            so.FindProperty("introEndOffset").vector3Value = new Vector3(0f, 8.8f, -15.5f);
            so.FindProperty("introBoosts").objectReferenceValue = boosts;
            so.FindProperty("speedSource").objectReferenceValue = runner;
            so.FindProperty("maxSpeedFovBonus").floatValue = 2f;
            so.ApplyModifiedPropertiesWithoutUndo();
            Record(rc);
        }

        // Slightly widen & fine-tune EncounterWarning text so 2-line look-ahead ("SONRAKİ: ...") fits crisply
        var hud = GameObject.Find("HealthHudCanvas");
        if (hud != null)
        {
            var warn = hud.transform.Find("SafeArea/EncounterWarning");
            if (warn != null)
            {
                var wt = warn.Find("WarningText")?.GetComponent<Text>();
                if (wt != null)
                {
                    wt.fontSize = 17;
                    wt.lineSpacing = 1.05f;
                    wt.resizeTextForBestFit = true;
                    wt.resizeTextMinSize = 12;
                    wt.resizeTextMaxSize = 18;
                    EditorUtility.SetDirty(wt);
                    Record(wt);
                }
            }
        }

        // Keep long-range rainy evening fog clear enough for 2-3 puddles & approaching vehicles from the wider camera
        RenderSettings.fog = true;
        RenderSettings.fogMode = FogMode.Linear;
        RenderSettings.fogStartDistance = 55f;
        RenderSettings.fogEndDistance = 195f;

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        return "Applied: " + string.Join(", ", log);
    }
}
