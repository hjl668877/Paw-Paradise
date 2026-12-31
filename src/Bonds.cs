using System;
using System.Collections.Generic;
using System.IO;
using System.Globalization;
using System.Runtime.InteropServices;

namespace Parade {
// Elapsed time, progress in this level and today's allowance are independent.
// A new date can renew the allowance, but never awards time on its own.
internal sealed class Bonds {
    static readonly string[] titles={"初次见面","新朋友","好伙伴","小跟班","默契搭档","形影不离","知心好友","心有灵犀","朝夕相伴","最佳拍档"};
    public static readonly string[] Effects={"原版星光","爱心泡泡","小雏菊","小皇冠","彩虹"};
    public static readonly int[] Unlock={1,2,3,5,8};
    public static readonly string[] Tags={"lionhead","angora","dutch","lop","capybara","hamster","duck","dachshund"};
    public static readonly string DefaultFile=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"PawParade","companions-v2.txt");
    const long Minute=60000;
    public const int DailyLimit=120;
    public const long IdleAfterMs=300000;
    sealed class Pet {
        public long elapsed,progress,today,level=1;
        public int selected=-1;
    }
    Pet[] pets=new Pet[Tags.Length];
    readonly string file;
    readonly Func<DateTime> localNow;
    DateTime day;
    bool dirty,usingBackup;long pending;
    public bool SaveError{get;private set;}
    public bool Away{get;private set;}
    public int PagePet=-1;
    public Action<List<int>> LevelUp;
    public Bonds(string path):this(path,()=>DateTime.Now){}
    internal Bonds(string path,Func<DateTime> getTime){
        file=path;localNow=getTime;day=localNow().Date;
        for(int i=0;i<pets.Length;i++)pets[i]=new Pet();
        if(file==null)return;
        if(!Load(file,false)){
            if(Load(file+".bak",false)){usingBackup=true;dirty=true;}
            else if(!File.Exists(file)&&!File.Exists(file+".bak")){
                string old=Path.Combine(Path.GetDirectoryName(file),"companions-v1.txt");
                if(Load(old,true)||Load(old+".bak",true))dirty=true;
            }
        }
        Renew(localNow().Date);if(dirty)Save();
    }
    public long Milliseconds(int id){return pets[id].elapsed;}
    public long Points(int id){return pets[id].progress/Minute;}
    public long Today(int id){return pets[id].today/Minute;}
    public long Level(int id){return pets[id].level;}
    public long Badges(int id){return Level(id)/5;}
    static readonly string[] medals={"晨曦","新芽","晴空","晚霞","星夜","月光","琥珀","樱花","流萤","极光"};
    public static string MedalName(long number){return medals[(int)((number-1)%medals.Length)];}
    public static long Cost(long level){return DailyLimit*(3+(level-1)/5);}
    public long Needed(int id){return Cost(Level(id))-Points(id);}
    public string Title(int id){return titles[(int)Math.Min(Level(id),titles.Length)-1];}
    public float Progress(int id){return (float)((double)pets[id].progress/Minute/Cost(Level(id)));}
    public static string Duration(long ms){
        long secs=ms/1000;
        return secs<60?secs+" 秒":secs<3600?secs/60+" 分 "+(secs%60).ToString("00")+" 秒":secs/3600+" 小时 "+(secs/60%60)+" 分";
    }
    public bool Auto(int id){return pets[id].selected<0;}
    public int Effect(int id){
        long lv=Level(id);int selected=pets[id].selected;
        if(selected>=0&&Unlock[selected]<=lv)return selected;
        for(int k=Unlock.Length-1;k>=0;k--)if(Unlock[k]<=lv)return k;
        return 0;
    }
    public bool Equip(int id,int effect){
        if(effect< -1||effect>=Unlock.Length||(effect>=0&&Unlock[effect]>Level(id)))return false;
        pets[id].selected=effect;dirty=true;Save();return true;
    }
    public void Select(int id){if(PagePet!=id){PagePet=id;dirty=true;Save();}}
    void Renew(DateTime date){
        if(date<=day)return;
        foreach(Pet p in pets)p.today=0;
        day=date;dirty=true;
    }
    void Credit(long duration,IList<int> team,ref List<int> levelled){
        foreach(int id in team){
            Pet p=pets[id];
            p.elapsed+=Math.Min(duration,long.MaxValue-p.elapsed);
            long credit=Math.Min(duration,DailyLimit*Minute-p.today);
            p.today+=credit;p.progress+=credit;
            long threshold=Cost(p.level)*Minute;
            if(p.progress>=threshold){
                p.progress-=threshold;p.level++;
                if(levelled==null)levelled=new List<int>();levelled.Add(id);
            }
        }
    }
    public void Advance(long deltaMs,IList<int> team,bool enabled,long idleMs){
        DateTime end=localNow();Away=idleMs>=IdleAfterMs;
        if(!enabled||Away||deltaMs<=0||deltaMs>5000){Renew(end.Date);return;}
        List<int> levelled=null;
        // Split a running session at local midnight. Do not grant another
        // day's allowance when the clock is turned back or the app restarts.
        if(end.Date>day){
            long before=Math.Max(0,deltaMs-end.TimeOfDay.Ticks/TimeSpan.TicksPerMillisecond);
            if(before>0){Renew(end.Date.AddDays(-1));Credit(before,team,ref levelled);deltaMs-=before;}
            Renew(end.Date);pending=30000;
        }
        Credit(deltaMs,team,ref levelled);
        dirty=true;pending+=deltaMs;
        if(levelled!=null||pending>=30000)Save();
        if(levelled!=null&&LevelUp!=null)LevelUp(levelled);
    }
    static long LegacyLevel(long ms){
        long points=ms/Minute;int[] marks={0,1,5,15,30,60,120,240,480,720};
        for(int i=1;i<marks.Length;i++)if(points<marks[i])return i;
        return 10+(points-720)/240;
    }
    bool Load(string path,bool legacy){
        try{
            string[] lines=File.ReadAllLines(path);int pet,head=legacy?2:3;DateTime stamp=day;
            if(lines.Length!=Tags.Length+head||lines[0]!=(legacy?"PawParadise/1":"PawParadise/2")||!int.TryParse(lines[1],out pet)||pet< -1||pet>=Tags.Length)return false;
            if(!legacy&&!DateTime.TryParseExact(lines[2],"yyyyMMdd",CultureInfo.InvariantCulture,DateTimeStyles.None,out stamp))return false;
            var loaded=new Pet[Tags.Length];
            for(int n=head;n<lines.Length;n++){
                string[] pair=lines[n].Split('|');int id=Array.IndexOf(Tags,pair[0]);var p=new Pet();
                if(pair.Length!=(legacy?3:6)||id<0||loaded[id]!=null||!long.TryParse(pair[1],out p.elapsed)||p.elapsed<0||!int.TryParse(pair[2],out p.selected)||p.selected< -1||p.selected>=Unlock.Length)return false;
                if(legacy){
                    if(p.elapsed>3153600000000L)return false;
                    p.level=LegacyLevel(p.elapsed);
                }else{
                    if(!long.TryParse(pair[3],out p.level)||p.level<1||p.level>1+p.elapsed/Minute||p.level>long.MaxValue/Minute/DailyLimit)return false;
                    if(!long.TryParse(pair[4],out p.progress)||p.progress<0||p.progress>=Cost(p.level)*Minute||p.progress>p.elapsed)return false;
                    if(!long.TryParse(pair[5],out p.today)||p.today<0||p.today>DailyLimit*Minute||p.today>p.elapsed)return false;
                }
                loaded[id]=p;
            }
            pets=loaded;PagePet=pet;day=stamp;return true;
        }catch(IOException){return false;}catch(UnauthorizedAccessException){return false;}
    }
    public void Save(){
        pending=0;if(file==null||!dirty)return;
        try{
            Directory.CreateDirectory(Path.GetDirectoryName(file));
            var lines=new List<string>{"PawParadise/2",PagePet.ToString(CultureInfo.InvariantCulture),day.ToString("yyyyMMdd",CultureInfo.InvariantCulture)};
            for(int i=0;i<Tags.Length;i++){
                Pet p=pets[i];lines.Add(string.Format(CultureInfo.InvariantCulture,"{0}|{1}|{2}|{3}|{4}|{5}",Tags[i],p.elapsed,p.selected,p.level,p.progress,p.today));
            }
            string temp=file+".new";File.WriteAllLines(temp,lines.ToArray());
            if(File.Exists(file))File.Replace(temp,file,usingBackup?null:file+".bak");else File.Move(temp,file);
            usingBackup=false;dirty=false;SaveError=false;
        }catch(IOException){SaveError=true;}catch(UnauthorizedAccessException){SaveError=true;}
    }
}
internal sealed class CompanionClock {
    [StructLayout(LayoutKind.Sequential)]struct LastInput{public uint size,time;}
    [DllImport("user32.dll")]static extern bool GetLastInputInfo(ref LastInput data);
    readonly Bonds bonds;readonly Options opt;
    long last,previousIdle;bool eligible;
    public bool Locked,Suspended;
    public CompanionClock(Options o){opt=o;bonds=o.bonds;}
    public void Pulse(long now,bool paused){
        var info=new LastInput{size=8};
        bool ok=GetLastInputInfo(ref info);
        long idle=ok?unchecked((uint)Environment.TickCount-info.time):Bonds.IdleAfterMs;
        Sample(now,paused||!ok,idle);
    }
    public void Sample(long now,bool paused,long idle){
        long delta=now-last;last=now;
        bool active=!paused&&!Locked&&!Suspended;
        long duration=0;
        if(active&&eligible&&delta>0&&delta<=5000&&previousIdle<Bonds.IdleAfterMs){
            duration=Math.Min(delta,Bonds.IdleAfterMs-previousIdle);
        }
        if(duration>0)bonds.Advance(duration,opt.ids,true,previousIdle);
        if(duration==0||idle>=Bonds.IdleAfterMs)bonds.Advance(0,opt.ids,false,idle);
        eligible=active;previousIdle=idle;
    }
    public void Break(){eligible=false;bonds.Save();}
}
}
