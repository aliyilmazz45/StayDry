using System;
using System.Linq;
namespace StayDry.Persistence
{
    [Serializable] public sealed class PlayerProfile
    {
        public const int DefaultGems=100;
        public int schema=1;
        public long gold;
        public int gems=DefaultGems;
        public int[] stocks={3,3,3,3,3};
        public string appearance="default";
        public string[] unlocked={"default"};
        public bool sound=true,haptics=true;
        public float volume=1;
        public string run="";
        public int runMask;
        public bool startCommitted,continueUsed;
        public long runGold,lastPurchase;
        public double bestDistance;
        public PlayerProfile Clone(){var p=(PlayerProfile)MemberwiseClone();p.stocks=stocks==null?null:(int[])stocks.Clone();p.unlocked=unlocked==null?null:(string[])unlocked.Clone();return p;}
        public static bool ValidId(string id)=>!string.IsNullOrEmpty(id)&&id.Length<=64&&id.All(c=>char.IsLetterOrDigit(c)||c=='_'||c=='-');
        public bool Valid()=>schema==1&&gold>=0&&gold<=1000000000000L&&gems>=0&&gems<=1000000&&stocks!=null&&stocks.Length==5&&stocks.All(x=>x>=0&&x<=1000000)&&unlocked!=null&&unlocked.Length>0&&unlocked.Length<=1000&&unlocked.All(ValidId)&&unlocked.Distinct().Count()==unlocked.Length&&ValidId(appearance)&&unlocked.Contains(appearance)&&!float.IsNaN(volume)&&volume>=0&&volume<=1&&run!=null&&(run.Length==0||Guid.TryParse(run,out var id)&&id!=Guid.Empty)&&runMask>=0&&runMask<32&&runGold>=0&&runGold<=1000000000000L&&lastPurchase>=0&&!double.IsNaN(bestDistance)&&!double.IsInfinity(bestDistance)&&bestDistance>=0&&bestDistance<=1000000000d&&(!continueUsed||startCommitted)&&(!startCommitted||run.Length>0);
    }
}
