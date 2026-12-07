using System;
using StayDry.Input;
using StayDry.Run;
using UnityEngine;

namespace StayDry.Umbrella
{
    [DisallowMultipleComponent]
    public sealed class UmbrellaController : MonoBehaviour
    {
        [SerializeField] private RunSessionController session;
        [SerializeField] private RunInputRouter input;
        [SerializeField,Range(0,1)] private float sideProtection=.7f;
        [SerializeField,Range(0,1)] private float cooldownReduction;
        [Tooltip("When enabled, the umbrella stays fixed overhead (no left/right tilt or side-shield mechanic; dodge purely by lane changes).")]
        [SerializeField] private bool fixedOverhead;
        private readonly UmbrellaState state=new UmbrellaState();
        private bool initialized;
        private bool sampled;
        private int sampledSide;
        private double sampledStart,sampledEnd,sampledSideUntil,sampledProtection;
        public bool FixedOverhead=>fixedOverhead;
        public IReadOnlyUmbrella State=>state;
        public float VisualAxis { get; private set; }
        public Guid RunId { get; private set; }
        /// <summary>Exact side-exposed slice of the current shared step, including forced return.</summary>
        public bool TryGetSideExposure(double from,double to,out double start,out double end)
        {
            start=end=from;
            if(fixedOverhead)return true;
            if(!sampled||from<sampledStart-1e-9||to>sampledEnd+1e-9)return false;
            if(sampledSide!=0){start=Math.Max(from,sampledStart);end=Math.Max(start,Math.Min(to,sampledSideUntil));}
            return true;
        }
        public double SplashMultiplierAt(double activeSeconds,int sourceSide)
        {
            if(double.IsNaN(activeSeconds)||double.IsInfinity(activeSeconds)||activeSeconds<0)throw new ArgumentOutOfRangeException(nameof(activeSeconds));
            if(sourceSide!=-1&&sourceSide!=1)throw new ArgumentOutOfRangeException(nameof(sourceSide));
            if(fixedOverhead)return 1;
            if(sampled&&activeSeconds>=sampledStart-1e-9&&activeSeconds<=sampledEnd+1e-9)
                return sampledSide==sourceSide&&activeSeconds<sampledSideUntil?1-sampledProtection:1;
            return state.SplashMultiplier(sourceSide);
        }

        private void OnEnable()
        {
            if(session==null||input==null)return;
            session.Stepped+=OnStep;session.Session.RunStarted+=ResetRun;session.Session.StateChanged+=OnPhase;
            input.InputsReset+=OnInputsReset;
            if(!initialized||RunId!=session.Session.RunId)ResetRun(session.Session.RunId);
        }
        private void OnDisable()
        {
            if(session!=null){session.Stepped-=OnStep;session.Session.RunStarted-=ResetRun;session.Session.StateChanged-=OnPhase;}
            if(input!=null)input.InputsReset-=OnInputsReset;
            OnInputsReset();
        }
        public void ResetForContinue(){state.Reset(state.SideProtection,session.Loadout?.CooldownReduction??cooldownReduction);VisualAxis=0;sampled=false;}
        private void ResetRun(Guid id){RunId=id;initialized=true;state.Reset(session.Loadout?.SideProtection??sideProtection,session.Loadout?.CooldownReduction??cooldownReduction);VisualAxis=0;sampled=false;}
        private void OnPhase(RunState phase){if(phase!=RunState.Running)OnInputsReset();}
        private void OnInputsReset(){state.Interrupt();VisualAxis=0;sampled=false;}
        private void OnStep(RunStep step)
        {
            if(!isActiveAndEnabled||session==null||input==null||
                step.RunId!=RunId||step.State!=RunState.Running||session.Session.State!=RunState.Running)return;
            if(fixedOverhead)
            {
                state.SetInput(0,false);
                sampled=true;sampledStart=step.ActiveSeconds-step.ActiveDeltaSeconds;sampledEnd=step.ActiveSeconds;
                sampledSide=0;sampledSideUntil=sampledStart;sampledProtection=0;
                state.Advance(step.ActiveDeltaSeconds);
                VisualAxis=0;
                return;
            }
            state.SetInput(input.isActiveAndEnabled?input.State.UmbrellaSide:0,input.isActiveAndEnabled&&input.State.HasPointer(InputChannel.Umbrella));
            sampled=true;sampledStart=step.ActiveSeconds-step.ActiveDeltaSeconds;sampledEnd=step.ActiveSeconds;
            sampledSide=state.EffectiveSide;sampledSideUntil=sampledStart+state.RemainingHoldSeconds;sampledProtection=state.SideProtection;
            state.Advance(step.ActiveDeltaSeconds);
            // Continuous presentation is allowed only by the mechanical state.
            // Protection remains discrete; partial tilt adds no new damage percentage.
            VisualAxis=state.Phase==UmbrellaPhase.Cooldown||state.RequiresNeutral||!input.isActiveAndEnabled?0:(float)input.State.UmbrellaAxis;
        }
    }
}
