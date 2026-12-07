using System.Collections;
using StayDry.Run;
using StayDry.Input;
using UnityEngine;
using UnityEngine.InputSystem;
using StayDry.Equipment;

namespace StayDry.Runner
{
    /// <summary>Temporary PC test bridge. S04's touch controls use the same SetMoveInput API.</summary>
    [DefaultExecutionOrder(-200)]
    public sealed class RunnerKeyboardInput : MonoBehaviour
    {
        [SerializeField] private RunSessionController session;
        [SerializeField] private RunnerController runner;
        [SerializeField] private RunInputRouter inputRouter;
        [SerializeField] private RunBoostController boosts;
        [SerializeField] private RunFlowController flow;
        [SerializeField] private bool startOnPlay=true;
        [SerializeField] private float previewDistanceLimit=0;

        private IEnumerator Start(){yield return null;if(startOnPlay)StartRun();}
        private void Update()
        {
            if(session==null||runner==null)return;
            var keyboard=Keyboard.current;
            if(keyboard!=null)
            {
                if(keyboard.enterKey.wasPressedThisFrame&&(boosts==null||!boosts.IsOpen))StartRun();
                if(keyboard.spaceKey.wasPressedThisFrame)TogglePause();
                if(keyboard.rKey.wasPressedThisFrame)RestartRun();
                float x=(keyboard.dKey.isPressed||keyboard.rightArrowKey.isPressed?1:0)-(keyboard.aKey.isPressed||keyboard.leftArrowKey.isPressed?1:0);
                float y=(keyboard.wKey.isPressed||keyboard.upArrowKey.isPressed?1:0)-(keyboard.sKey.isPressed||keyboard.downArrowKey.isPressed?1:0);
                float umbrella=(keyboard.eKey.isPressed?1:0)-(keyboard.qKey.isPressed?1:0);
                if(inputRouter!=null)
                {
                    if(inputRouter.SwipeMode)
                    {
                        if(keyboard.aKey.wasPressedThisFrame||keyboard.leftArrowKey.wasPressedThisFrame)inputRouter.RequestLaneStep(-1);
                        if(keyboard.dKey.wasPressedThisFrame||keyboard.rightArrowKey.wasPressedThisFrame)inputRouter.RequestLaneStep(1);
                        inputRouter.SetKeyboardInput(Vector2.zero,umbrella);
                    }
                    else inputRouter.SetKeyboardInput(new Vector2(x,y),umbrella);
                }
            }
            // Optional development guard; disabled (0) with S09's verified endless street.
            if(previewDistanceLimit>0&&runner.Motion!=null&&runner.Motion.Distance>=previewDistanceLimit)session.Pause();
        }
        private void OnDisable(){if(inputRouter!=null)inputRouter.ClearKeyboard();}
        public void StartRun()
        {
            if(session==null)return;
            if(boosts!=null)
            {
                if(boosts.IsOpen)boosts.StartSelected();
                else if(session.Session.State==RunState.Paused){if(flow!=null)flow.Resume();else session.Resume();}
                else if(session.Session.State==RunState.Ready||session.Session.State==RunState.Results||session.Session.State==RunState.Lost)boosts.OpenPreparation();
                return;
            }
            if(session.Session.State==RunState.Paused){if(flow!=null)flow.Resume();else session.Resume();return;}
            session.BeginRun();session.CompleteEntry();
        }
        public void TogglePause()
        {
            if(boosts!=null&&boosts.IsOpen)return;
            if(session.Session.State==RunState.Paused)
            {
                if(flow!=null){if(flow.ResumeCountdownActive)flow.CancelResumeCountdown();else flow.Resume();}
                else session.Resume();
            }
            else session.Pause();
        }
        public void RestartRun(){if(boosts!=null){boosts.OpenPreparation();return;}session.RestartRun();session.CompleteEntry();}
    }
}
