namespace StayDry.Equipment
{
    public sealed class RunLoadout
    {
        public int Mask {get;}
        public double InitialCapacity {get;}
        public double SideProtection {get;}
        public double CooldownReduction {get;}
        internal RunLoadout(int mask)
        {
            Mask=mask;InitialCapacity=100+((mask&1)!=0?50:0)+((mask&2)!=0?30:0)+((mask&4)!=0?20:0);
            SideProtection=(mask&8)!=0?.8:.7;CooldownReduction=(mask&16)!=0?.2:0;
        }
    }
}
