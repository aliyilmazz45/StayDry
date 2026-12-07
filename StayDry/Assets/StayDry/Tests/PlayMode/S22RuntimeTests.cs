using System;
using System.Collections;
using System.IO;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using StayDry.Run;
using StayDry.Runner;
using StayDry.Health;
using StayDry.Splash;
using StayDry.Equipment;
using StayDry.Economy;
using StayDry.Persistence;
using StayDry.Telemetry;
using StayDry.Umbrella;

namespace StayDry.Tests
{
    public sealed class S22RuntimeTests
    {
        private GameObject root;
        private string dir;
        private static void Wire(object target, string field, object value) =>
            target.GetType().GetField(field, BindingFlags.NonPublic | BindingFlags.Instance).SetValue(target, value);

        [SetUp] public void SetupDir() { dir = Path.Combine(Path.GetTempPath(), "StayDryS22Play", Guid.NewGuid().ToString("N")); Directory.CreateDirectory(dir); }
        [TearDown] public void Cleanup()
        {
            if (root != null) UnityEngine.Object.DestroyImmediate(root);
            if (dir != null && Directory.Exists(dir) && Path.GetFullPath(dir).StartsWith(Path.Combine(Path.GetTempPath(), "StayDryS22Play") + Path.DirectorySeparatorChar))
                Directory.Delete(dir, true);
        }

        [UnityTest]
        public IEnumerator TelemetryEmitsEventDrivenLifecycleWithZeroDiskWritesDuringActiveRun()
        {
            root = new GameObject("S22TelemetryTest");
            root.SetActive(false);
            var session = root.AddComponent<RunSessionController>(); session.enabled = false;
            var runner = root.AddComponent<RunnerController>();
            var umbrella = root.AddComponent<UmbrellaController>();
            var health = root.AddComponent<RunHealthController>();
            var splash = root.AddComponent<SplashWorldController>();
            var boosts = root.AddComponent<RunBoostController>();
            var coins = root.AddComponent<RunCoinController>();
            var profile = root.AddComponent<PlayerProfileController>();
            var telemetry = root.AddComponent<RunTelemetryController>();

            Wire(runner, "session", session);
            Wire(umbrella, "session", session); Wire(umbrella, "fixedOverhead", true);
            Wire(health, "session", session); Wire(health, "umbrella", umbrella);
            Wire(splash, "session", session); Wire(splash, "runner", runner); Wire(splash, "health", health); Wire(splash, "umbrella", umbrella);
            Wire(boosts, "session", session); Wire(boosts, "profile", profile);
            Wire(profile, "session", session); Wire(profile, "boosts", boosts); Wire(profile, "coins", coins); Wire(profile, "runner", runner); Wire(profile, "directoryOverride", dir);
            Wire(telemetry, "session", session); Wire(telemetry, "runner", runner); Wire(telemetry, "health", health); Wire(telemetry, "splash", splash); Wire(telemetry, "coins", coins); Wire(telemetry, "profile", profile); Wire(telemetry, "umbrella", umbrella); Wire(telemetry, "directoryOverride", dir);
            root.SetActive(true);

            boosts.StartSelected();
            session.CompleteEntry();

            var adv = typeof(RunSessionController).GetMethod("AdvanceFrame", BindingFlags.Instance | BindingFlags.NonPublic);
            for (int i = 0; i < 60; i++) adv.Invoke(session, new object[] { 0.05 });

            // Zero per-frame events and zero disk flushes during active Running!
            Assert.That(telemetry.Log.FlushCount, Is.Zero, "no disk flushes while actively running");
            Assert.That(telemetry.Log.TotalRecorded, Is.EqualTo(1), "only run_start recorded across 60 running frames (never per-frame)");
            Assert.That(runner.Motion.FurthestDistance, Is.GreaterThan(5.0));

            session.Lose();
            session.ShowResults();

            Assert.That(telemetry.Log.FlushCount, Is.GreaterThanOrEqualTo(1));
            Assert.That(File.Exists(telemetry.Log.FilePath), Is.True);
            var lines = File.ReadAllLines(telemetry.Log.FilePath);
            Assert.That(lines.Length, Is.EqualTo(2));
            Assert.That(lines[0], Does.Contain("\"event\":\"run_start\""));
            Assert.That(lines[1], Does.Contain("\"event\":\"run_end\"").And.Contain("\"isNewRecord\":true"));

            // Personal best persisted to profile.json and survives reload
            Assert.That(profile.BestDistance, Is.GreaterThan(5.0));
            Assert.That(profile.LastRunWasNewRecord, Is.True);
            var reloaded = new ProfileStore(new ProfileFileRepository(dir));
            Assert.That(reloaded.BestDistance, Is.EqualTo(profile.BestDistance).Within(1e-4));
            yield return null;
        }

        [UnityTest]
        public IEnumerator PausingAndResumingFanDoesNotRecordAnotherContinue()
        {
            root = new GameObject("FanTelemetryTest");
            root.SetActive(false);
            var session = root.AddComponent<RunSessionController>(); session.enabled = false;
            var telemetry = root.AddComponent<RunTelemetryController>();
            Wire(telemetry, "session", session);
            Wire(telemetry, "directoryOverride", dir);
            root.SetActive(true);

            session.BeginRun();
            session.CompleteEntry();
            session.Lose();
            session.BeginFan();
            session.Pause();
            session.Resume();
            session.CompleteFan();
            session.Pause();
            session.ReturnHome();

            var lines = File.ReadAllLines(telemetry.Log.FilePath);
            Assert.That(lines.Length, Is.EqualTo(3));
            Assert.That(lines[1], Does.Contain("\"event\":\"continue\""));
            Assert.That(lines[2], Does.Contain("\"continueUsed\":true"));
            yield return null;
        }

        [UnityTest]
        public IEnumerator CenterHintPanelStaysHiddenOnHomeAndRunStart()
        {
            root = new GameObject("HintHiddenTest");
            root.SetActive(false);
            var session = root.AddComponent<RunSessionController>(); session.enabled = false;
            var boosts = root.AddComponent<RunBoostController>();
            var flow = root.AddComponent<RunFlowController>();
            var hint = new GameObject("Hint"); hint.transform.SetParent(root.transform); hint.SetActive(true);
            Wire(boosts, "session", session);
            Wire(flow, "session", session); Wire(flow, "boosts", boosts); Wire(flow, "hintPanel", hint);
            root.SetActive(true);

            Assert.That(hint.activeSelf, Is.False, "hint box must stay hidden on Home");
            flow.Play();
            boosts.StartSelected();
            session.CompleteEntry();
            typeof(RunSessionController).GetMethod("AdvanceFrame", BindingFlags.Instance | BindingFlags.NonPublic).Invoke(session, new object[] { 1.0 });
            Assert.That(hint.activeSelf, Is.False, "hint box must stay hidden at run start");
            yield return null;
        }
    }
}
