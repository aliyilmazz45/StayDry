using System;
using System.IO;
using UnityEngine;
using StayDry.Run;
using StayDry.Runner;
using StayDry.Health;
using StayDry.Splash;
using StayDry.Traffic;
using StayDry.Economy;
using StayDry.Persistence;
using StayDry.Umbrella;

namespace StayDry.Telemetry
{
    /// <summary>
    /// S22 sole runtime telemetry observer. Subscribes to domain events (never per-frame) and
    /// flushes local JSONL only on non-active phase boundaries so active gameplay incurs zero disk I/O.
    /// </summary>
    [DefaultExecutionOrder(550), DisallowMultipleComponent]
    public sealed class RunTelemetryController : MonoBehaviour
    {
        [SerializeField] private RunSessionController session;
        [SerializeField] private RunnerController runner;
        [SerializeField] private RunHealthController health;
        [SerializeField] private SplashWorldController splash;
        [SerializeField] private EncounterDirectorController director;
        [SerializeField] private RunCoinController coins;
        [SerializeField] private PlayerProfileController profile;
        [SerializeField] private UmbrellaController umbrella;
        [SerializeField] private string directoryOverride = "";

        private RunTelemetryLog log;
        private Guid activeRunId;
        private bool startLogged, endLogged;
        private int runHits, lastUmbrellaSide;
        private double runDistanceSnapshot, runSecondsSnapshot;
        private long runGoldSnapshot;
        private int runLoadoutMask;
        private bool runContinueUsed;
        private string lastHitSource = "";

        public RunTelemetryLog Log => log;
        public string DirectoryPath => string.IsNullOrEmpty(directoryOverride) ? Path.Combine(Application.persistentDataPath, "StayDry") : directoryOverride;

        private void OnEnable()
        {
            if (!Application.isPlaying || session == null) return;
            if (log == null) log = new RunTelemetryLog(DirectoryPath);
            session.Session.RunStarted += OnRunStarted;
            session.Session.StateChanged += OnStateChanged;
            if (splash != null) splash.ContactResolved += OnContact;
            if (umbrella != null && !umbrella.FixedOverhead) session.CompletedStep += OnStepUmbrella;
        }

        private void OnDisable()
        {
            if (session != null)
            {
                session.Session.RunStarted -= OnRunStarted;
                session.Session.StateChanged -= OnStateChanged;
                session.CompletedStep -= OnStepUmbrella;
            }
            if (splash != null) splash.ContactResolved -= OnContact;
            log?.Flush();
        }

        private void OnRunStarted(Guid id)
        {
            if (startLogged && !endLogged && activeRunId != Guid.Empty && activeRunId != id)
                EmitRunEnd("restart");
            activeRunId = id;
            startLogged = false;
            endLogged = false;
            runHits = 0;
            lastUmbrellaSide = 0;
            lastHitSource = "";
            runDistanceSnapshot = 0;
            runSecondsSnapshot = 0;
            runGoldSnapshot = 0;
            runLoadoutMask = session.Loadout == null ? 0 : session.Loadout.Mask;
            runContinueUsed = false;
        }

        private void Snapshot()
        {
            if (runner != null && runner.Motion != null) runDistanceSnapshot = Math.Max(runDistanceSnapshot, runner.Motion.FurthestDistance);
            if (session != null) { runSecondsSnapshot = Math.Max(runSecondsSnapshot, session.Session.ActiveSeconds); runContinueUsed |= session.Session.ContinueUsed; }
            if (coins != null && coins.Wallet.RunId == activeRunId) runGoldSnapshot = Math.Max(runGoldSnapshot, coins.Wallet.Balance);
        }

        private void OnStateChanged(RunState state)
        {
            if (log == null || session == null) return;
            if (state == RunState.Running && !startLogged && session.Session.RunId != Guid.Empty)
            {
                activeRunId = session.Session.RunId;
                runLoadoutMask = session.Loadout == null ? 0 : session.Loadout.Mask;
                int seed = director != null && director.Director != null ? director.Director.Seed : 0;
                double cap = health != null ? health.State.Capacity : 100;
                log.RecordRunStart(activeRunId, seed, EncounterDirector.ConfigVersion, Application.version, runLoadoutMask, cap);
                startLogged = true;
                endLogged = false;
                return;
            }
            if (state == RunState.Fan && startLogged && !runContinueUsed)
            {
                Snapshot();
                int gems = profile != null && profile.Store != null ? profile.Store.Gems : 0;
                log.RecordContinue(activeRunId, runSecondsSnapshot, runDistanceSnapshot, gems);
                log.Flush();
                return;
            }
            if (state == RunState.Paused)
            {
                Snapshot();
                log.Flush();
                return;
            }
            if (state == RunState.Lost)
            {
                Snapshot();
                if (session.Session.ContinueUsed && startLogged && !endLogged) EmitRunEnd("lost");
                log.Flush();
                return;
            }
            if (state == RunState.Results)
            {
                Snapshot();
                if (startLogged && !endLogged) EmitRunEnd("lost");
                log.Flush();
                return;
            }
            if (state == RunState.Ready)
            {
                if (startLogged && !endLogged) EmitRunEnd("home");
                log.Flush();
            }
        }

        private void OnContact(SplashWave wave, WaveHit hit, double applied, double multiplier)
        {
            if (log == null || !startLogged || session == null) return;
            if (applied <= 0) return;
            runHits++;
            lastHitSource = ReturnLoopSummary.FormatHitCause(wave.Kind, wave.SourceSide);
            int uSide = umbrella != null ? umbrella.State.EffectiveSide : 0;
            double hp = health != null ? health.State.Current : 0;
            log.RecordDamage(activeRunId, hit.Time, wave.Id, lastHitSource, hit.RawDamage, applied, uSide, hp);
        }

        private void OnStepUmbrella(RunStep step)
        {
            if (log == null || !startLogged || umbrella == null || umbrella.FixedOverhead || step.State != RunState.Running) return;
            int side = umbrella.State.EffectiveSide;
            if (side == lastUmbrellaSide) return;
            lastUmbrellaSide = side;
            log.RecordUmbrella(activeRunId, step.ActiveSeconds, umbrella.State.Phase.ToString(), side, umbrella.State.CooldownRemaining);
        }

        private void EmitRunEnd(string reason)
        {
            endLogged = true;
            int seed = director != null && director.Director != null ? director.Director.Seed : 0;
            double best = profile != null ? Math.Max(profile.BestDistance, runDistanceSnapshot) : runDistanceSnapshot;
            bool isNew = profile != null && profile.LastRunWasNewRecord;
            long totalGold = profile != null && profile.Store != null ? profile.Store.Gold : runGoldSnapshot;
            log.RecordRunEnd(activeRunId, seed, EncounterDirector.ConfigVersion, reason, runSecondsSnapshot, runDistanceSnapshot, best, isNew, runGoldSnapshot, totalGold, runLoadoutMask, runContinueUsed, runHits, lastHitSource);
        }

        private void OnApplicationPause(bool paused) { if (paused) log?.Flush(); }
        private void OnApplicationFocus(bool focused) { if (!focused) log?.Flush(); }
        private void OnApplicationQuit() => log?.Flush();
    }
}
