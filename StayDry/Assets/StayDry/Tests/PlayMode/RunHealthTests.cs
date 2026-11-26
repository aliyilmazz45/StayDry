using System.Collections;
using System.Reflection;
using NUnit.Framework;
using StayDry.Health;
using StayDry.Input;
using StayDry.Presentation;
using StayDry.Run;
using StayDry.Runner;
using UnityEngine;
using UnityEngine.TestTools;

namespace StayDry.Tests
{
    public sealed class RunHealthTests
    {
        private GameObject root;
        private Material material;
        private RunSessionController session;
        private RunHealthController health;
        private RunnerController runner;
        private RunInputRouter input;
        private static void Wire(object target,string field,object value)=>target.GetType().GetField(field,BindingFlags.NonPublic|BindingFlags.Instance).SetValue(target,value);
        private void Setup(bool running=true)
        {
            root=new GameObject("S05TestRoot");var s=new GameObject("Session");s.transform.SetParent(root.transform);session=s.AddComponent<RunSessionController>();
            var h=new GameObject("Health");h.transform.SetParent(root.transform);h.SetActive(false);health=h.AddComponent<RunHealthController>();Wire(health,"session",session);h.SetActive(true);
            var ground=GameObject.CreatePrimitive(PrimitiveType.Cube);ground.transform.SetParent(root.transform);ground.transform.position=new Vector3(0,-.2f,50);ground.transform.localScale=new Vector3(10,.4f,200);
            var p=new GameObject("Player");p.transform.SetParent(root.transform);p.transform.position=new Vector3(0,.03f,0);var body=p.AddComponent<CharacterController>();body.height=1.9f;body.radius=.22f;body.center=new Vector3(0,.95f,0);body.skinWidth=.02f;
            runner=p.AddComponent<RunnerController>();runner.SetSession(session);
            var i=new GameObject("Input");i.transform.SetParent(root.transform);i.SetActive(false);input=i.AddComponent<RunInputRouter>();Wire(input,"session",session);Wire(input,"runner",runner);i.SetActive(true);
            Physics.SyncTransforms();session.BeginRun();if(running)session.CompleteEntry();input.SetKeyboardInput(Vector2.zero,0);
        }
        [TearDown] public void Cleanup(){if(root!=null)Object.DestroyImmediate(root);if(material!=null)Object.DestroyImmediate(material);}

        [UnityTest] public IEnumerator DepletionStopsRunAndInputsOnceAndRestartResetsEverything()
        {
            Setup();input.State.Capture(InputChannel.Movement,8);input.State.MovePointer(8,1,0);
            for(int i=0;i<4;i++)yield return null;
            Assert.That(runner.Motion.Distance,Is.GreaterThan(0));int losses=0;session.Session.StateChanged+=s=>{if(s==RunState.Lost)losses++;};
            Assert.That(health.ApplyDamage(25),Is.EqualTo(25));Assert.That(health.State.Current,Is.EqualTo(75));
            health.ApplyDamage(1000);Assert.That(health.State.Current,Is.Zero);Assert.That(health.State.Wetness01,Is.EqualTo(1));Assert.That(session.Session.State,Is.EqualTo(RunState.Lost));
            Assert.That(input.State.HasPointer(InputChannel.Movement),Is.False);Assert.That(health.ApplyDamage(25),Is.Zero);Assert.That(losses,Is.EqualTo(1));
            double time=session.Session.ActiveSeconds;var position=runner.transform.position;
            for(int i=0;i<4;i++)yield return null;
            Assert.That(session.Session.ActiveSeconds,Is.EqualTo(time));Assert.That(runner.transform.position,Is.EqualTo(position));
            Assert.That(session.Session.ShowResults(),Is.True);Assert.That(health.ApplyDamage(25),Is.Zero);var id=session.Session.RunId;
            session.RestartRun();Assert.That(health.State.Current,Is.EqualTo(100));Assert.That(health.State.Wetness01,Is.Zero);Assert.That(health.RunId,Is.Not.EqualTo(id));
            Assert.That(runner.Motion.Distance,Is.Zero);Assert.That(runner.Motion.FurthestDistance,Is.Zero);Assert.That(session.Session.ActiveSeconds,Is.Zero);
        }
        [UnityTest] public IEnumerator NonActivePhasesCannotConsumeHealth()
        {
            Setup(false);Assert.That(health.ApplyDamage(25),Is.Zero);session.CompleteEntry();session.Pause();Assert.That(health.ApplyDamage(25),Is.Zero);
            session.Resume();session.Lose();Assert.That(health.ApplyDamage(25),Is.Zero);session.BeginFan();Assert.That(health.ApplyDamage(25),Is.Zero);
            session.Pause();Assert.That(health.ApplyDamage(25),Is.Zero);session.Resume();session.CompleteFan();health.ApplyDamage(25);Assert.That(health.State.Current,Is.EqualTo(75));yield return null;
        }
        [UnityTest] public IEnumerator ReenablePreservesCurrentRunButCatchesMissedNewRun()
        {
            Setup();health.ApplyDamage(25);health.enabled=false;Assert.That(health.ApplyDamage(25),Is.Zero);health.enabled=true;Assert.That(health.State.Current,Is.EqualTo(75));
            health.enabled=false;session.RestartRun();session.CompleteEntry();health.enabled=true;
            Assert.That(health.State.Current,Is.EqualTo(100));Assert.That(health.RunId,Is.EqualTo(session.Session.RunId));yield return null;
        }
        [UnityTest] public IEnumerator WetnessSurvivesVisualSwapWithoutChangingSharedMaterial()
        {
            Setup();var shader=Shader.Find("Universal Render Pipeline/Lit");Assert.That(shader,Is.Not.Null);
            material=new Material(shader);material.SetColor("_BaseColor",new Color(.8f,.6f,.4f,1));var original=material.GetColor("_BaseColor");
            var template=GameObject.CreatePrimitive(PrimitiveType.Cube);template.transform.SetParent(root.transform);template.transform.position=new Vector3(100,1,0);template.GetComponent<Renderer>().sharedMaterial=material;
            var viewRoot=new GameObject("View");viewRoot.transform.SetParent(root.transform);viewRoot.transform.position=new Vector3(5,1,0);viewRoot.SetActive(false);
            var visualRoot=new GameObject("VisualRoot").transform;visualRoot.SetParent(viewRoot.transform,false);var slot=viewRoot.AddComponent<VisualSlot>();Wire(slot,"visualRoot",visualRoot);slot.Replace(template);
            var view=viewRoot.AddComponent<CharacterWetnessView>();Wire(view,"health",health);Wire(view,"visual",slot);viewRoot.SetActive(true);yield return null;
            health.ApplyDamage(50);var block=new MaterialPropertyBlock();slot.CurrentVisual.GetComponent<Renderer>().GetPropertyBlock(block,0);float wetRed=block.GetColor("_BaseColor").r;
            Assert.That(wetRed,Is.LessThan(original.r));Assert.That(material.GetColor("_BaseColor"),Is.EqualTo(original));
            slot.Replace(template);yield return null;slot.CurrentVisual.GetComponent<Renderer>().GetPropertyBlock(block,0);
            Assert.That(block.GetColor("_BaseColor").r,Is.EqualTo(wetRed).Within(.001));Assert.That(health.State.Current,Is.EqualTo(50));
            session.RestartRun();slot.CurrentVisual.GetComponent<Renderer>().GetPropertyBlock(block,0);Assert.That(block.GetColor("_BaseColor").r,Is.EqualTo(original.r).Within(.001));
        }
    }
}
