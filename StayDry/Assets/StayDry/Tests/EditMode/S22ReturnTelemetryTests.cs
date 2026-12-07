using System;
using System.IO;
using NUnit.Framework;
using StayDry.Persistence;
using StayDry.Run;
using StayDry.Splash;
using StayDry.Telemetry;
using UnityEngine;

namespace StayDry.Tests
{
    public sealed class S22ReturnTelemetryTests
    {
        private string dir;
        [SetUp] public void Setup() { dir = Path.Combine(Path.GetTempPath(), "StayDryS22Tests", Guid.NewGuid().ToString("N")); Directory.CreateDirectory(dir); }
        [TearDown] public void Cleanup() { if (dir != null && Directory.Exists(dir) && Path.GetFullPath(dir).StartsWith(Path.Combine(Path.GetTempPath(), "StayDryS22Tests") + Path.DirectorySeparatorChar)) Directory.Delete(dir, true); }

        [Test]
        public void PersonalBestPersistsMonotonicallyAndLegacySchemaOneWithoutBestDistanceStillLoads()
        {
            var repo = new ProfileFileRepository(dir);
            // Simulate an older schema-1 profile.json that did not have bestDistance yet
            string legacyJson = "{\"schema\":1,\"gold\":42,\"gems\":100,\"stocks\":[3,3,3,3,3],\"appearance\":\"default\",\"unlocked\":[\"default\"],\"sound\":true,\"haptics\":true,\"volume\":1.0,\"run\":\"\",\"runMask\":0,\"startCommitted\":false,\"continueUsed\":false,\"runGold\":0,\"lastPurchase\":0}";
            File.WriteAllText(repo.MainPath, legacyJson);
            var store = new ProfileStore(repo);
            Assert.That(repo.Status, Is.EqualTo("Loaded"));
            Assert.That(store.BestDistance, Is.Zero);

            Assert.That(store.RecordBestDistance(185.4, out bool isNew1), Is.True);
            Assert.That(isNew1, Is.True);
            Assert.That(store.BestDistance, Is.EqualTo(185.4).Within(1e-6));

            // Lower run never overwrites personal best
            Assert.That(store.RecordBestDistance(120.0, out bool isNew2), Is.True);
            Assert.That(isNew2, Is.False);
            Assert.That(store.BestDistance, Is.EqualTo(185.4).Within(1e-6));

            // Reload preserves exact personal best
            var reloaded = new ProfileStore(new ProfileFileRepository(dir));
            Assert.That(reloaded.BestDistance, Is.EqualTo(185.4).Within(1e-6));

            // Invalid values rejected cleanly
            Assert.That(reloaded.RecordBestDistance(-5, out _), Is.False);
            Assert.That(reloaded.RecordBestDistance(double.NaN, out _), Is.False);
        }

        [Test]
        public void ReturnLoopSummaryFormatsRecordGoalAndHitCauseWithoutFakeNearMisses()
        {
            Assert.That(ReturnLoopSummary.FormatDistanceRecord(485, 485, true), Does.Contain("YENİ REKOR"));
            Assert.That(ReturnLoopSummary.FormatDistanceRecord(420, 450, false), Does.Contain("450 m").And.Contain("30 m kaldı"));
            Assert.That(ReturnLoopSummary.FormatCosmeticGoal(48, new[] { "default" }), Does.Contain("Sarı-beyaz şemsiye").And.Contain("12 altın kaldı"));
            Assert.That(ReturnLoopSummary.FormatCosmeticGoal(60, new[] { "default" }), Does.Contain("mağazada alınabilir"));
            Assert.That(ReturnLoopSummary.FormatCosmeticGoal(10, new[] { "default", "mint_umbrella" }), Does.Contain("Tüm şemsiye görünümleri açık"));
            Assert.That(ReturnLoopSummary.FormatHitCause(VehicleKind.Minibus, 1), Is.EqualTo("Sağ minibüs dalgası"));
            Assert.That(ReturnLoopSummary.FormatHitCause(VehicleKind.Car, -1), Is.EqualTo("Sol otomobil dalgası"));
            Assert.That(ReturnLoopSummary.FormatHitCause(VehicleKind.Motorcycle, -1), Is.EqualTo("Sol motor dalgası"));
        }

        [Test]
        public void TelemetryLogBuffersInMemoryFlushesAtBoundaryAndCapsFileSize()
        {
            var log = new RunTelemetryLog(dir);
            var id = Guid.NewGuid();
            log.RecordRunStart(id, 20261122, "gemini-arcade-v3", "0.1.0", 3, 180);
            log.RecordDamage(id, 12.5, "w1", "Sağ minibüs dalgası", 30, 30, 0, 150);
            log.RecordContinue(id, 42.0, 220.5, 99);
            log.RecordRunEnd(id, 20261122, "gemini-arcade-v3", "lost", 60.0, 340.2, 340.2, true, 24, 124, 3, true, 4, "Sağ minibüs dalgası");

            Assert.That(log.PendingCount, Is.EqualTo(4));
            Assert.That(File.Exists(log.FilePath), Is.False, "must not write to disk before explicit boundary Flush");
            Assert.That(log.Flush(), Is.True);
            Assert.That(log.PendingCount, Is.Zero);
            Assert.That(log.FlushCount, Is.EqualTo(1));

            var lines = File.ReadAllLines(log.FilePath);
            Assert.That(lines.Length, Is.EqualTo(4));
            Assert.That(lines[0], Does.Contain("\"event\":\"run_start\"").And.Contain("\"loadoutMask\":3"));
            Assert.That(lines[1], Does.Contain("\"event\":\"damage\"").And.Contain("Sağ minibüs dalgası"));
            Assert.That(lines[2], Does.Contain("\"event\":\"continue\"").And.Contain("\"gemsAfter\":99"));
            Assert.That(lines[3], Does.Contain("\"event\":\"run_end\"").And.Contain("\"isNewRecord\":true").And.Contain("\"runGold\":24"));

            // Verify bounded file rotation when exceeding MaxFileBytes
            for (int batch = 0; batch < 10; batch++)
            {
                for (int i = 0; i < 200; i++)
                    log.RecordDamage(id, i, "w" + i, "Sol otomobil dalgası", 20, 20, 0, 80);
                Assert.That(log.Flush(), Is.True);
            }
            Assert.That(new FileInfo(log.FilePath).Length, Is.LessThanOrEqualTo(RunTelemetryLog.MaxFileBytes));
            Assert.That(File.ReadAllLines(log.FilePath)[^1], Does.Contain("\"waveId\":\"w199\""));
        }
    }
}
