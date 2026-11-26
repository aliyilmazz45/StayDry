using System;
namespace StayDry.Equipment
{
    public sealed class BoostSelection
    {
        public int Mask {get;private set;}
        private readonly BoostInventory inventory;
        public BoostSelection(BoostInventory inventory){this.inventory=inventory??throw new ArgumentNullException(nameof(inventory));}
        public bool Selected(BoostKind kind)=>(Mask&(1<<BoostInventory.Index(kind)))!=0;
        /// <summary>2026-11-26 user decision: only raincoat/boots/hat are offered; umbrella stock kinds stay in saves but cannot be selected.</summary>
        public static bool IsOffered(BoostKind kind)=>BoostInventory.Index(kind)<=(int)BoostKind.Hat;
        public bool Toggle(BoostKind kind){int bit=1<<BoostInventory.Index(kind);if(!IsOffered(kind))return false;if((Mask&bit)==0&&inventory.Count(kind)==0)return false;Mask^=bit;return true;}
        public void Clear(){Mask=0;}
        public bool TryBuild(out RunLoadout run)
        {
            run=null;for(int i=0;i<5;i++)if(Selected((BoostKind)i)&&inventory.Count((BoostKind)i)==0)return false;
            run=new RunLoadout(Mask);return true;
        }
    }
}
