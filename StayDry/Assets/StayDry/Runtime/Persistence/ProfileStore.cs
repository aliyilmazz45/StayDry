using System;
using System.Linq;
using StayDry.Equipment;
namespace StayDry.Persistence
{
    public sealed class ProfileStore
    {
        private readonly IProfileRepository repository;
        private PlayerProfile profile;
        public PlayerProfile Current=>profile.Clone();
        public string LastError {get;private set;}="";
        public ProfileStore(IProfileRepository repository){this.repository=repository??throw new ArgumentNullException(nameof(repository));profile=repository.Load();if(profile==null||!profile.Valid())throw new ArgumentException("Invalid profile");profile=profile.Clone();}
        private bool Write(PlayerProfile next)
        {
            if(next==null||!next.Valid()){LastError="Geçersiz kayıt alanı.";return false;}
            try{repository.Save(next);profile=next.Clone();LastError="";return true;}
            catch(Exception ex) when(ex is System.IO.IOException||ex is UnauthorizedAccessException||ex is NotSupportedException){LastError=ex.Message;return false;}
        }
        public bool Flush()=>Write(profile.Clone());
        public bool BeginRun(Guid id,int mask)
        {
            if(id==Guid.Empty||mask<0||mask>31)return false;
            if(profile.run==id.ToString())return profile.runMask==mask;
            var n=profile.Clone();n.run=id.ToString();n.runMask=mask;n.startCommitted=false;n.continueUsed=false;n.runGold=0;return Write(n);
        }
        public bool CommitStart(Guid id,int mask)
        {
            if(id==Guid.Empty||profile.run!=id.ToString()||mask!=profile.runMask)return false;
            if(profile.startCommitted)return true;var n=profile.Clone();
            for(int i=0;i<5;i++)if((mask&(1<<i))!=0){if(n.stocks[i]==0)return false;n.stocks[i]--;}
            n.startCommitted=true;return Write(n);
        }
        public bool BankGold(Guid id,long total)
        {
            if(id==Guid.Empty||profile.run!=id.ToString()||!profile.startCommitted||total<0||total>1000000000000L)return false;
            if(total<=profile.runGold)return true;var n=profile.Clone();n.gold+=total-n.runGold;n.runGold=total;return Write(n);
        }
        public bool Continue(Guid id)
        {
            if(id==Guid.Empty||profile.run!=id.ToString()||!profile.startCommitted||profile.continueUsed||profile.gems<1)return false;
            var n=profile.Clone();n.gems--;n.continueUsed=true;return Write(n);
        }
        public bool PurchaseBoost(long operation,BoostKind kind,int quantity,long cost)
        {
            if(operation<=profile.lastPurchase||quantity<=0||quantity>1000000||cost<=0||cost>profile.gold||(int)kind<0||(int)kind>=5)return false;
            var n=profile.Clone();n.gold-=cost;n.stocks[(int)kind]+=quantity;n.lastPurchase=operation;return Write(n);
        }
        public bool PurchaseAppearance(long operation,string id,long cost)
        {
            if(operation<=profile.lastPurchase||!PlayerProfile.ValidId(id)||cost<=0||cost>profile.gold||profile.unlocked.Contains(id))return false;
            var n=profile.Clone();n.gold-=cost;n.unlocked=n.unlocked.Concat(new[]{id}).ToArray();n.lastPurchase=operation;return Write(n);
        }
        public bool SetStocks(int[] counts){var n=profile.Clone();n.stocks=counts==null?null:(int[])counts.Clone();if(n.stocks!=null&&profile.stocks.SequenceEqual(n.stocks))return true;return Write(n);}
        public bool SetPreferences(bool sound,float volume,bool haptics){var n=profile.Clone();n.sound=sound;n.volume=volume;n.haptics=haptics;return Write(n);}
        public bool UnlockAppearance(string id){if(!PlayerProfile.ValidId(id))return false;if(profile.unlocked.Contains(id))return true;var n=profile.Clone();n.unlocked=n.unlocked.Concat(new[]{id}).ToArray();return Write(n);}
        public bool SelectAppearance(string id){if(!profile.unlocked.Contains(id))return false;var n=profile.Clone();n.appearance=id;return Write(n);}
    }
}
