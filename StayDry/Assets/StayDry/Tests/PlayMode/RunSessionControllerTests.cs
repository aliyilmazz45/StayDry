using System.Collections;
using NUnit.Framework;
using StayDry.Run;
using UnityEngine;
using UnityEngine.TestTools;

namespace StayDry.Tests
{
    public sealed class RunSessionControllerTests
    {
        private GameObject root;

        [TearDown] public void Cleanup()
        {
            if (root != null) Object.DestroyImmediate(root);
        }

        [UnityTest] public IEnumerator RealFramesDriveOneClockAndPauseStopsItsConsumers()
        {
            root = new GameObject("S02_TestSession");
            var c = root.AddComponent<RunSessionController>();
            double simulatedDistance = 0; double simulatedDamage = 0; int ticks = 0;
            c.Stepped += step => { simulatedDistance += 4 * step.ActiveDeltaSeconds; simulatedDamage += 6 * step.ActiveDeltaSeconds; ticks++; };
            c.BeginRun();
            for (int i = 0; i < 4; i++) yield return null;
            Assert.That(c.Session.ActiveSeconds, Is.Zero); Assert.That(simulatedDistance, Is.Zero);
            c.CompleteEntry();
            for (int i = 0; i < 6; i++) yield return null;
            Assert.That(ticks, Is.GreaterThan(0)); Assert.That(c.Session.ActiveSeconds, Is.GreaterThan(0));
            Assert.That(simulatedDistance, Is.EqualTo(4 * c.Session.ActiveSeconds).Within(1e-8));
            c.Pause(); double time = c.Session.ActiveSeconds, distance = simulatedDistance, damage = simulatedDamage;
            int startFrame = Time.frameCount;
            for (int i = 0; i < 6; i++) yield return null;
            Assert.That(Time.frameCount, Is.GreaterThan(startFrame));
            Assert.That(c.Session.ActiveSeconds, Is.EqualTo(time)); Assert.That(simulatedDistance, Is.EqualTo(distance)); Assert.That(simulatedDamage, Is.EqualTo(damage));
            c.Resume();
            for (int i = 0; i < 3; i++) yield return null;
            Assert.That(c.Session.ActiveSeconds, Is.GreaterThan(time));
        }

        [UnityTest] public IEnumerator ReplacingAVisualDoesNotResetSessionOrItsConsumers()
        {
            root = new GameObject("S02_TestSession");
            var c = root.AddComponent<RunSessionController>();
            var actor = new GameObject("ActorRoot"); actor.transform.SetParent(root.transform);
            var visual = new GameObject("VisualRoot"); visual.transform.SetParent(actor.transform);
            var old = new GameObject("TemporaryCharacter"); old.transform.SetParent(visual.transform);
            c.BeginRun(); c.CompleteEntry();
            for (int i = 0; i < 3; i++) yield return null;
            var id = c.Session.RunId; double before = c.Session.ActiveSeconds;
            Object.Destroy(old); var replacement = new GameObject("ReplacementWithDifferentName"); replacement.transform.SetParent(visual.transform);
            for (int i = 0; i < 3; i++) yield return null;
            Assert.That(c.Session.RunId, Is.EqualTo(id)); Assert.That(c.Session.State, Is.EqualTo(RunState.Running));
            Assert.That(c.Session.ActiveSeconds, Is.GreaterThan(before)); Assert.That(visual.transform.childCount, Is.EqualTo(1));
        }

        [UnityTest] public IEnumerator RestartNotifiesConsumersToClearPerRunData()
        {
            root = new GameObject("S02_TestSession");
            var c = root.AddComponent<RunSessionController>();
            double distance = 0; int resets = 0;
            c.Session.RunStarted += id => { distance = 0; resets++; };
            c.Stepped += step => distance += 4 * step.ActiveDeltaSeconds;
            c.BeginRun(); c.CompleteEntry();
            for (int i = 0; i < 4; i++) yield return null;
            Assert.That(distance, Is.GreaterThan(0));
            var id = c.Session.RunId; c.RestartRun();
            Assert.That(distance, Is.Zero); Assert.That(c.Session.ActiveSeconds, Is.Zero); Assert.That(c.Session.RunId, Is.Not.EqualTo(id)); Assert.That(resets, Is.EqualTo(2));
            for (int i = 0; i < 3; i++) yield return null;
            Assert.That(distance, Is.Zero, "Entrance must not simulate a new run early.");
        }
    }
}
