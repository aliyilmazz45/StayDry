using System;
namespace StayDry.Equipment
{
    public enum BoostKind {Raincoat,Boots,Hat,UmbrellaProtection,UmbrellaCooldown}
    public sealed class BoostInventory
    {
        public event Action Changed;
        private readonly int[] counts=new int[5];
        public Guid AuthorizedRun {get;private set;}
        public bool StartCommitted {get;private set;}
        private int authorizedMask;
        private bool cancelled;
        private bool notificationPending;
        public bool AuthorizeRun(Guid run,RunLoadout snapshot)
        {
            if(run==Guid.Empty||snapshot==null)return false;
            if(run==AuthorizedRun)return !cancelled&&snapshot.Mask==authorizedMask;
            AuthorizedRun=run;authorizedMask=snapshot.Mask;StartCommitted=false;cancelled=false;notificationPending=false;return true;
        }
        public bool TryCommitStart(Guid run,bool notify=true)
        {
            if(run==Guid.Empty||run!=AuthorizedRun||cancelled)return false;if(StartCommitted)return true;
            for(int i=0;i<5;i++)if((authorizedMask&(1<<i))!=0&&counts[i]==0)return false;
            for(int i=0;i<5;i++)if((authorizedMask&(1<<i))!=0)counts[i]--;
            StartCommitted=true;notificationPending=authorizedMask!=0;if(notify)PublishStart(run);return true;
        }
        internal void PublishStart(Guid run){if(run!=AuthorizedRun||!notificationPending||!StartCommitted)return;notificationPending=false;Changed?.Invoke();}
        public bool CancelStart(Guid run){if(run!=AuthorizedRun||StartCommitted||cancelled)return false;cancelled=true;return true;}
        internal static int Index(BoostKind kind){int i=(int)kind;if(i<0||i>=5)throw new ArgumentOutOfRangeException(nameof(kind));return i;}
        public BoostInventory(int initial){if(initial<0)throw new ArgumentOutOfRangeException(nameof(initial));for(int i=0;i<5;i++)counts[i]=initial;}
        public int Count(BoostKind kind)=>counts[Index(kind)];
        public void SetCount(BoostKind kind,int count){int i=Index(kind);if(count<0)throw new ArgumentOutOfRangeException(nameof(count));if(counts[i]==count)return;counts[i]=count;Changed?.Invoke();}
    }
}
