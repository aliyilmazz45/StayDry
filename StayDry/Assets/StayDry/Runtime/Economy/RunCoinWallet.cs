using System;
namespace StayDry.Economy
{
    public sealed class RunCoinWallet
    {
        public Guid RunId {get;private set;}
        public long Balance {get;private set;}
        public long Sequence {get;private set;}
        public byte ClaimedMask {get;private set;}
        public void Reset(Guid run){RunId=run;Balance=Sequence=0;ClaimedMask=0;}
        public bool BeginSequence(long sequence){if(sequence<=Sequence)return false;Sequence=sequence;ClaimedMask=0;return true;}
        public bool TryCollect(Guid run,long sequence,int slot)
        {
            if(run==Guid.Empty||run!=RunId||sequence!=Sequence||Sequence<=0||slot<0||slot>=7)return false;
            byte bit=(byte)(1<<slot);if((ClaimedMask&bit)!=0)return false;
            Balance=checked(Balance+1);ClaimedMask|=bit;return true;
        }
    }
}
