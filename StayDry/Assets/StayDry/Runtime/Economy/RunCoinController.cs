using System;
using StayDry.Run;
using StayDry.Runner;
using StayDry.Traffic;
using StayDry.World;
using UnityEngine;
namespace StayDry.Economy
{
    [DefaultExecutionOrder(200),DisallowMultipleComponent]
    public sealed class RunCoinController : MonoBehaviour
    {
        [SerializeField] private RunSessionController session;
        [SerializeField] private RunnerController runner;
        [SerializeField] private EncounterDirectorController director;
        [SerializeField] private GameObject coinPrefab;
        [SerializeField] private int rewardSeed=73191;
        public RunCoinWallet Wallet {get;}=new RunCoinWallet();
        public CoinSequence CurrentSequence {get;private set;}
        private readonly GameObject[] views=new GameObject[7];
        private PrefabPool pool;
        private double visibleFrom,enabledAt;
        private bool initialized;
        public int ActiveCoins {get{int n=0;foreach(var v in views)if(v!=null)n++;return n;}}
        public int CreatedCoins=>pool==null?0:pool.CreatedCount;
        public event Action Changed;
        private bool Active=>isActiveAndEnabled&&session!=null&&runner!=null&&session.Session.State==RunState.Running;
        private void OnEnable()
        {
            if(!Application.isPlaying||session==null||runner==null||coinPrefab==null)return;
            if(pool==null)pool=new PrefabPool(transform,14);
            session.PreparingStep+=Prepare;session.CompletedStep+=Complete;session.Session.RunStarted+=ResetRun;
            enabledAt=session.Session.ActiveSeconds;
            if(!initialized||Wallet.RunId!=session.Session.RunId)ResetRun(session.Session.RunId);
        }
        private void OnDisable(){if(session!=null){session.PreparingStep-=Prepare;session.CompletedStep-=Complete;session.Session.RunStarted-=ResetRun;}ClearViews();}
        private void OnDestroy(){ClearViews();pool?.Dispose();}
        private void ClearViews(){for(int i=0;i<7;i++)if(views[i]!=null){pool?.Return(views[i]);views[i]=null;}}
        private void ResetRun(Guid id){initialized=true;ClearViews();Wallet.Reset(id);CurrentSequence=null;enabledAt=0;Changed?.Invoke();}
        [Tooltip("Regular coin lines between quiet windows (2026-11-26). Off keeps the S13 start/quiet-only rewards.")]
        [SerializeField] private bool roadLines;
        [SerializeField,Min(1)] private float roadGapMin=3.5f,roadGapMax=6f;
        /// <summary>Stateless reward hash in [0,1): never touches the hazard random stream.</summary>
        private double RewardFraction(long id){uint h=unchecked((uint)id*2654435761u^(uint)rewardSeed);h^=h<<13;h^=h>>17;h^=h<<5;return (h&0xFFFFFF)/16777216.0;}
        /// <summary>Lane that dodges an announced splash overlapping the line (null = no hazard, use hashed lane).</summary>
        private int SafeLane(double start,double end)
        {
            var plan=director==null?null:director.LastPlan;if(plan==null||plan.WaveAt<start-.6||plan.WaveAt>end+.6)return -1;
            int side=TrafficRules.Side(plan.Pattern);return side<0?2:side>0?0:1;
        }
        private void Open(long id,double start,double now,int lane=-1)
        {
            if(id<=Wallet.Sequence)return;
            // Predict from the same baseline and analytic speed profile as the runner.
            double baseline=runner.Motion.BaselineDistance;
            var sequence=CoinSequence.Create(id,rewardSeed,start,t=>baseline+(runner.Motion.UsesSpeedRamp?(t>=now?RunSpeedProfiles.Player.Distance(now,t):-RunSpeedProfiles.Player.Distance(t,now)):runner.Motion.ForwardSpeed*(t-now)),lane);
            ClearViews();Wallet.BeginSequence(id);CurrentSequence=sequence;visibleFrom=now;
        }
        private void Prepare(RunStep step)
        {
            if(!Active||step.RunId!=Wallet.RunId||step.State!=RunState.Running)return;
            double now=step.ActiveSeconds;
            // PreparingStep runs before movement: baseline is at the beginning of the step.
            double from=now-step.ActiveDeltaSeconds;
            if(Wallet.Sequence==0&&now<=4.7)Open(1,2,from);
            var schedule=director==null?null:director.Director;
            if(schedule!=null&&now>=schedule.QuietStart-2.5&&now<=schedule.QuietStart+2.85)
                Open(checked((long)Math.Round(schedule.QuietStart*1000)+2),schedule.QuietStart+.42,from);
            if(roadLines&&now>4.7)
            {
                double start=now+1.3,end=start+6*.45;
                bool nearQuiet=schedule!=null&&start<schedule.QuietEnd+.5&&end>schedule.QuietStart-3.2;
                bool free=CurrentSequence==null||now>CurrentSequence.End+roadGapMin+(roadGapMax-roadGapMin)*RewardFraction(CurrentSequence.Id);
                // Ids grow with start time and stay below the following quiet id (QuietStart*1000+2).
                if(free&&!nearQuiet)Open(checked((long)Math.Round(start*1000)+3),start,from,SafeLane(start,end));
            }
            if(CurrentSequence==null)return;
            if(now>CurrentSequence.End+.5){ClearViews();return;}
            for(int i=0;i<7;i++)
            {
                if((Wallet.ClaimedMask&(1<<i))!=0)continue;
                // Missed placements stay missed, including reenable after an unobserved interval.
                if(CurrentSequence.Time(i)<now)continue;
                if(views[i]==null&&pool!=null&&pool.TryRent(coinPrefab,out var view))
                {
                    views[i]=view;visibleFrom=now;
                    view.transform.position=new Vector3((float)((CurrentSequence.Lane-1)*runner.Motion.LaneSpacing),.9f,(float)(CurrentSequence.Position(i)-runner.OriginDistance));
                    view.SetActive(true);
                }
            }
            PositionViews(now);
        }
        private void PositionViews(double time)
        {
            if(CurrentSequence==null)return;
            for(int i=0;i<7;i++)if(views[i]!=null)
            {
                views[i].transform.position=new Vector3((float)((CurrentSequence.Lane-1)*runner.Motion.LaneSpacing),.9f,(float)(CurrentSequence.Position(i)-runner.OriginDistance));
                var visual=views[i].GetComponent<CoinPickupView>()?.Visual;
                if(visual!=null&&visual.Root!=null)visual.Root.localRotation=Quaternion.Euler(0,(float)((time*90)%360),0);
            }
        }
        private void Complete(RunStep step)
        {
            if(!Active||step.State!=RunState.Running||step.RunId!=Wallet.RunId||CurrentSequence==null||step.ActiveDeltaSeconds<=0)return;
            PositionViews(step.ActiveSeconds);
            if(step.ActiveSeconds>CurrentSequence.End+.5){ClearViews();return;}
            double from=step.ActiveSeconds-step.ActiveDeltaSeconds;
            if(from<enabledAt-1e-9||from<visibleFrom-1e-9)return;
            var body=runner.GetComponent<CharacterController>();double radius=.35+body.radius*Math.Max(Math.Abs(runner.transform.lossyScale.x),Math.Abs(runner.transform.lossyScale.z));
            bool credited=false;
            for(int i=0;i<7;i++)if(views[i]!=null&&CurrentSequence.Touches(i,runner.PreviousX,runner.PreviousDistance,runner.transform.position.x,runner.OriginDistance+runner.transform.position.z,radius,runner.Motion.LaneSpacing)&&Wallet.TryCollect(step.RunId,CurrentSequence.Id,i))
            {
                pool.Return(views[i]);views[i]=null;credited=true;
            }
            if(credited)Changed?.Invoke();
        }
    }
}

