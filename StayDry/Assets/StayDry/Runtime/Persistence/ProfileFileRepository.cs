using System;
using System.IO;
using System.Collections.Generic;
using System.Text;
using UnityEngine;
namespace StayDry.Persistence
{
    public interface IProfileRepository {PlayerProfile Load();void Save(PlayerProfile profile);}
    public sealed class ProfileFileRepository : IProfileRepository
    {
        public string MainPath {get;}
        public string Status {get;private set;}="New";
        public bool ReadOnly {get;private set;}
        public ProfileFileRepository(string directory){MainPath=Path.Combine(Path.GetFullPath(directory),"profile.json");}
        [Serializable] private sealed class Header {public int schema=-1;}
        private PlayerProfile Read(string path)
        {
            string json=File.ReadAllText(path,Encoding.UTF8);
            // Populate an explicit missing-field sentinel; a truncated object is not a new profile.
            var header=new Header();JsonUtility.FromJsonOverwrite(json,header);
            if(header.schema>1){ReadOnly=true;throw new NotSupportedException("Kayıt daha yeni bir sürüme ait.");}
            if(header.schema<0)throw new InvalidDataException("Kayıt sürümü eksik.");
            RequireFields(json,header.schema);
            var p=new PlayerProfile {stocks=null,unlocked=null,appearance=null,run=null,volume=float.NaN};
            JsonUtility.FromJsonOverwrite(json,p);
            if(header.schema==0){p.schema=1;p.run="";p.runMask=0;p.runGold=0;p.startCommitted=false;p.continueUsed=false;p.lastPurchase=0;}
            if(!p.Valid())throw new InvalidDataException("Kayıt alanları geçersiz.");return p;
        }
        private static void RequireFields(string json,int schema)
        {
            // Inspect only root property tokens; values and nested objects cannot supply missing keys.
            var keys=new HashSet<string>(StringComparer.Ordinal);int depth=0;
            for(int i=0;i<json.Length;i++)
            {
                char c=json[i];
                if(c=='"')
                {
                    int start=++i;for(;i<json.Length;i++){if(json[i]=='\\'){i++;continue;}if(json[i]=='"')break;}
                    int next=i+1;while(next<json.Length&&char.IsWhiteSpace(json[next]))next++;
                    if(depth==1&&next<json.Length&&json[next]==':')
                    {
                        string key=json.Substring(start,i-start);if(!keys.Add(key))throw new InvalidDataException("Tekrarlanan kayıt alanı.");
                    }
                }
                else if(c=='{'||c=='[')depth++;else if(c=='}'||c==']')depth--;
            }
            string required="schema,gold,gems,stocks,appearance,unlocked,sound,haptics,volume";
            if(schema==1)required+=",run,runMask,startCommitted,continueUsed,runGold,lastPurchase";
            foreach(string key in required.Split(','))if(!keys.Contains(key))throw new InvalidDataException("Eksik kayıt alanı: "+key);
        }
        private static bool Corrupt(Exception ex)=>ex is ArgumentException||ex is InvalidDataException;
        private void Quarantine(string path){if(File.Exists(path))File.Move(path,path+".corrupt-"+DateTime.UtcNow.ToString("yyyyMMddHHmmssfff")+"-"+Guid.NewGuid().ToString("N"));}
        public PlayerProfile Load()
        {
            if(File.Exists(MainPath))
            {
                try{var p=Read(MainPath);Status="Loaded";return p;}
                catch(NotSupportedException){Status="NewerVersion";return new PlayerProfile();}
                catch(Exception ex) when(Corrupt(ex)){Quarantine(MainPath);}
            }
            if(File.Exists(MainPath+".bak"))
            {
                try{var p=Read(MainPath+".bak");Save(p);Status="RecoveredBackup";return p;}
                catch(NotSupportedException){Status="NewerVersion";return new PlayerProfile();}
                catch(Exception ex) when(Corrupt(ex)){Quarantine(MainPath+".bak");}
            }
            Status="New";return new PlayerProfile();
        }
        public void Save(PlayerProfile profile)
        {
            if(ReadOnly)throw new IOException("Yeni sürüm kaydının üzerine yazılamaz.");
            if(profile==null||!profile.Valid())throw new InvalidDataException("Kayıt doğrulanamadı.");
            Directory.CreateDirectory(Path.GetDirectoryName(MainPath));string temp=MainPath+".tmp";
            byte[] data=Encoding.UTF8.GetBytes(JsonUtility.ToJson(profile,true));
            using(var stream=new FileStream(temp,FileMode.Create,FileAccess.Write,FileShare.None)){stream.Write(data,0,data.Length);stream.Flush(true);}
            if(File.Exists(MainPath))File.Replace(temp,MainPath,MainPath+".bak");else File.Move(temp,MainPath);
        }
    }
}
