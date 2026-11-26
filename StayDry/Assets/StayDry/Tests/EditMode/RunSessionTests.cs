using System;
using NUnit.Framework;
using StayDry.Run;

namespace StayDry.Tests
{
    public sealed class RunSessionTests
    {
        private static RunSession Running()
        {
            var session = new RunSession();
            Assert.That(session.BeginRun(), Is.True, "BeginRun should enter the entrance state.");
            Assert.That(session.CompleteEntry(), Is.True);
            return session;
        }

        [Test] public void ReadyDoesNotConsumeRunTime()
        {
            var s = new RunSession(); s.Advance(60);
            Assert.That(s.State, Is.EqualTo(RunState.Ready));
            Assert.That(s.RunId, Is.EqualTo(Guid.Empty));
            Assert.That(s.ActiveSeconds, Is.Zero);
        }

        [Test] public void EntranceHasItsOwnTimeWithoutStartingDifficultyClock()
        {
            var s = new RunSession(); Assert.That(s.BeginRun(), Is.True); s.Advance(2);
            Assert.That(s.State, Is.EqualTo(RunState.Entering));
            Assert.That(s.StateSeconds, Is.EqualTo(2)); Assert.That(s.ActiveSeconds, Is.Zero);
        }

        [Test] public void RunningAccumulatesFractionalActiveTime()
        {
            var s = Running(); s.Advance(.25); s.Advance(.75);
            Assert.That(s.ActiveSeconds, Is.EqualTo(1).Within(1e-9));
        }

        [TestCase(RunState.Entering)] [TestCase(RunState.Running)] [TestCase(RunState.Fan)]
        public void PauseFreezesTimeAndResumesTheSamePhase(RunState phase)
        {
            var s = new RunSession(); Assert.That(s.BeginRun(), Is.True);
            if (phase != RunState.Entering) Assert.That(s.CompleteEntry(), Is.True);
            if (phase == RunState.Fan) { Assert.That(s.Lose(), Is.True); Assert.That(s.BeginFan(), Is.True); }
            s.Advance(.75); var active = s.ActiveSeconds; var local = s.StateSeconds;
            Assert.That(s.Pause(), Is.True); Assert.That(s.Pause(), Is.False); s.Advance(120);
            Assert.That(s.State, Is.EqualTo(RunState.Paused));
            Assert.That(s.ActiveSeconds, Is.EqualTo(active)); Assert.That(s.StateSeconds, Is.EqualTo(local));
            Assert.That(s.Resume(), Is.True); Assert.That(s.State, Is.EqualTo(phase));
            Assert.That(s.StateSeconds, Is.EqualTo(local));
            s.Advance(.25); Assert.That(s.StateSeconds, Is.EqualTo(1));
        }

        [Test] public void FanRetainsRunIdentityAndDoesNotAdvanceDifficulty()
        {
            var s = Running(); s.Advance(5); var id = s.RunId;
            Assert.That(s.Lose(), Is.True); s.Advance(20); Assert.That(s.BeginFan(), Is.True); s.Advance(2.5);
            Assert.That(s.ActiveSeconds, Is.EqualTo(5)); Assert.That(s.StateSeconds, Is.EqualTo(2.5));
            Assert.That(s.RunId, Is.EqualTo(id)); Assert.That(s.ContinueUsed, Is.True);
            Assert.That(s.CompleteFan(), Is.True); s.Advance(1); Assert.That(s.ActiveSeconds, Is.EqualTo(6));
            Assert.That(s.Lose(), Is.True); Assert.That(s.BeginFan(), Is.False);
        }

        [Test] public void ResultsFreezeTheRunAndAllowFreshRun()
        {
            var s = Running(); s.Advance(3); Assert.That(s.Lose(), Is.True);
            Assert.That(s.ShowResults(), Is.True); s.Advance(30); Assert.That(s.ActiveSeconds, Is.EqualTo(3));
            var id = s.RunId; Assert.That(s.BeginRun(), Is.True);
            Assert.That(s.RunId, Is.Not.EqualTo(id)); Assert.That(s.RunNumber, Is.EqualTo(2));
            Assert.That(s.ActiveSeconds, Is.Zero); Assert.That(s.StateSeconds, Is.Zero);
        }

        [TestCase(RunState.Running)] [TestCase(RunState.Paused)] [TestCase(RunState.Fan)] [TestCase(RunState.Lost)]
        public void ExplicitRestartClearsAllSessionState(RunState state)
        {
            var s = Running(); s.Advance(8);
            if (state == RunState.Paused) Assert.That(s.Pause(), Is.True);
            if (state == RunState.Lost || state == RunState.Fan) Assert.That(s.Lose(), Is.True);
            if (state == RunState.Fan) { Assert.That(s.BeginFan(), Is.True); s.Advance(1); }
            var oldId = s.RunId; s.RestartRun();
            Assert.That(s.State, Is.EqualTo(RunState.Entering)); Assert.That(s.RunId, Is.Not.EqualTo(oldId));
            Assert.That(s.RunNumber, Is.EqualTo(2)); Assert.That(s.ActiveSeconds, Is.Zero);
            Assert.That(s.StateSeconds, Is.Zero); Assert.That(s.ContinueUsed, Is.False);
            Assert.That(s.Resume(), Is.False, "Restart must not retain a paused phase.");
        }

        [Test] public void InvalidTransitionsDoNotMutateSession()
        {
            var s = new RunSession();
            Assert.That(s.Resume() || s.Lose() || s.BeginFan() || s.CompleteFan() || s.CompleteEntry() || s.ShowResults() || s.Pause(), Is.False);
            Assert.That(s.RunId, Is.EqualTo(Guid.Empty));
            Assert.That(s.BeginRun(), Is.True); var id = s.RunId;
            Assert.That(s.BeginRun(), Is.False); Assert.That(s.RunId, Is.EqualTo(id));
            Assert.That(s.CompleteEntry(), Is.True); s.Advance(2);
            Assert.That(s.BeginFan() || s.CompleteFan() || s.CompleteEntry() || s.ShowResults(), Is.False);
            Assert.That(s.State, Is.EqualTo(RunState.Running)); Assert.That(s.ActiveSeconds, Is.EqualTo(2));
        }

        [TestCase(-1)] [TestCase(double.NaN)] [TestCase(double.PositiveInfinity)] [TestCase(double.NegativeInfinity)]
        public void InvalidTimeNeverCorruptsClock(double delta)
        {
            var s = Running(); s.Advance(1);
            Assert.Throws<ArgumentOutOfRangeException>(() => s.Advance(delta));
            Assert.That(s.ActiveSeconds, Is.EqualTo(1));
        }
    }
}
