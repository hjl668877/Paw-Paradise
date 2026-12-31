using System;
using System.Drawing;
using System.IO;
using System.Diagnostics;
using System.Threading;
using System.Collections.Generic;
using Microsoft.Win32;
using System.Windows.Forms;
using Timer=System.Windows.Forms.Timer;

namespace Parade {
internal static class AppInfo {
    public const string Name="爪子乐园 Paw Paradise";
    public const string VersionName="1.4.0";
    public const string Repository="hjl668877/Paw-Paradise-Cursor";
    public const string GitHub="https://github.com/"+Repository;
    public const string Author="小红书 @Big Lee";
    public const string RedId="233606072";
    public static void OpenSource(){OpenLink(GitHub,"GitHub 项目地址");}
    public static void OpenLink(string url,string label){
        try{Process.Start(new ProcessStartInfo(url){UseShellExecute=true});}
        catch(System.ComponentModel.Win32Exception){MessageBox.Show(url,label);}
        catch(InvalidOperationException){MessageBox.Show(url,label);}
    }
}
internal sealed class App:ApplicationContext {
    readonly Options o;readonly Desktop desk;readonly Panel panel;
    readonly CompanionClock companion;
    readonly NotifyIcon tray;readonly ContextMenuStrip menu;readonly ToolStripMenuItem pause;readonly Icon icon;
    readonly Timer timer;readonly Stopwatch clock=Stopwatch.StartNew();readonly EventWaitHandle signal;
    readonly PointerTheme pointer;
    UpdateWindow updateWindow;
    readonly ToolStripMenuItem[] styles=new ToolStripMenuItem[CursorArt.Names.Length];
    readonly ToolStripMenuItem flatItem=new ToolStripMenuItem("平面"),volumeItem=new ToolStripMenuItem("3D");
    double last,paint;int frames;readonly bool smoke;
    long nextSample;
    public App(EventWaitHandle wake,bool test){
        signal=wake;smoke=test;o=new Options(smoke?null:Bonds.DefaultFile);if(!smoke)o.Read();
        companion=new CompanionClock(o);
        desk=new Desktop(o);desk.Toggle=Toggle;
        icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        pointer=new PointerTheme(smoke);
        panel=new Panel(o,desk,icon){Quit=ExitThread,Pause=Toggle,Testing=smoke,ChoosePointer=ChoosePointer,ChooseStyle=ChooseStyle};
        menu=new ContextMenuStrip{ShowImageMargin=false};
        panel.BeforeTeamChange=Sample;
        panel.CheckUpdates=CheckUpdates;
        menu.Items.Add("打开设置",null,delegate{if(panel.InAlbum)panel.Pick(38);panel.Open();});
        menu.Items.Add("陪伴手册",null,delegate{panel.OpenAlbum();});pause=new ToolStripMenuItem();
        pause.Click+=delegate{Toggle();};menu.Items.Add(pause);
        var view=new ToolStripMenuItem("动物画风");
        flatItem.Click+=delegate{ChooseStyle(true);};volumeItem.Click+=delegate{ChooseStyle(false);};
        view.DropDownItems.Add(flatItem);view.DropDownItems.Add(volumeItem);menu.Items.Add(view);
        var sub=new ToolStripMenuItem("鼠标光标");
        for(int i=0;i<styles.Length;i++){
            int id=i;styles[i]=new ToolStripMenuItem(CursorArt.Names[i]);
            styles[i].Click+=delegate{ChoosePointer(id);};sub.DropDownItems.Add(styles[i]);
        }
        menu.Items.Add(sub);menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("检查更新…",null,delegate{CheckUpdates();});
        menu.Items.Add("GitHub 项目主页",null,delegate{AppInfo.OpenSource();});
        menu.Items.Add("退出爪子乐园",null,delegate{ExitThread();});
        tray=new NotifyIcon{Icon=icon,Visible=true,ContextMenuStrip=menu};
        tray.MouseClick+=delegate(object s,MouseEventArgs e){if(e.Button==MouseButtons.Left)panel.Open();};
        o.bonds.LevelUp=LevelUp;
        tray.BalloonTipClicked+=delegate{panel.OpenAlbum();};
        Sync();if(!smoke){panel.Open();if(o.cursor>0&&!ChoosePointer(o.cursor)){o.cursor=0;Sync();}}else panel.Pick(4);
        if(!smoke){
            SystemEvents.SessionSwitch+=SessionChanged;
            SystemEvents.PowerModeChanged+=PowerChanged;
            Application.ApplicationExit+=OnExit;
        }
        Sample();
        timer=new Timer{Interval=15};timer.Tick+=Tick;timer.Start();
    }
    void CheckUpdates(){
        if(smoke)return;
        if(updateWindow!=null){updateWindow.Activate();return;}
        using(var dialog=new UpdateWindow(icon)){
            updateWindow=dialog;
            try{
                if(panel.Visible){dialog.StartPosition=FormStartPosition.CenterParent;dialog.ShowDialog(panel);}
                else dialog.ShowDialog();
            }finally{updateWindow=null;}
        }
    }
    void Sample(){
        long now=clock.ElapsedMilliseconds;
        companion.Pulse(now,desk.Paused);nextSample=now+250;
    }
    void SessionChanged(object sender,SessionSwitchEventArgs e){
        if(e.Reason==SessionSwitchReason.SessionLock||e.Reason==SessionSwitchReason.RemoteDisconnect||e.Reason==SessionSwitchReason.ConsoleDisconnect){
            companion.Locked=true;companion.Break();
        }else if(e.Reason==SessionSwitchReason.SessionUnlock||e.Reason==SessionSwitchReason.RemoteConnect||e.Reason==SessionSwitchReason.ConsoleConnect){
            companion.Locked=false;
        }
    }
    void PowerChanged(object sender,PowerModeChangedEventArgs e){
        if(e.Mode==PowerModes.Suspend){companion.Suspended=true;companion.Break();}
        if(e.Mode==PowerModes.Resume)companion.Suspended=false;
    }
    void OnExit(object sender,EventArgs e){o.bonds.Save();}
    void LevelUp(List<int> pets){
        foreach(int pet in pets)panel.Celebration(pet);
        if(smoke)return;
        int id=pets[0];long lv=o.bonds.Level(id);
        string message=Animal.Names[id]+" 升到了 Lv."+lv+" · "+o.bonds.Title(id);
        int reward=Array.FindIndex(Bonds.Unlock,n=>n==lv);
        if(reward>0)message+="，解锁「"+Bonds.Effects[reward]+"」！";
        if(lv%5==0)message+="\n收获第 "+o.bonds.Badges(id)+" 枚纪念章「"+Bonds.MedalName(o.bonds.Badges(id))+"」。";
        if(pets.Count>1)message+="\n本次共有 "+pets.Count+" 只伙伴升级。";
        tray.ShowBalloonTip(3500,"爪子乐园 · 伙伴升级",message,ToolTipIcon.Info);
    }
    void Sync(){
        flatItem.Checked=o.flat;volumeItem.Checked=!o.flat;
        for(int i=0;i<styles.Length;i++)styles[i].Checked=o.cursor==i;
        pause.Text=(desk.Paused?"继续跟随":"暂停跟随")+(desk.Hotkey?"    Ctrl+Alt+F9":"");
        tray.Text=AppInfo.Name+" · "+(o.flat?"平面":"3D")+" · "+(desk.Paused?"已暂停":"跟随中");panel.Invalidate();
    }
    void ChooseStyle(bool flat){
        if(flat==o.flat)return;
        o.flat=flat;if(!smoke)o.Save();Sync();
    }
    bool ChoosePointer(int id){
        if(!pointer.Choose(desk.Paused?0:id)){
            if(smoke)throw new Exception("Cursor resource or hotspot failure");
            tray.ShowBalloonTip(3500,AppInfo.Name,"光标没有切换成功，请重试。",ToolTipIcon.Info);
            return false;
        }
        if(o.cursor!=id){o.cursor=id;if(!smoke)o.SavePointer();}
        Sync();return true;
    }
    void Toggle(){
        Sample();companion.Break();
        desk.Paused=!desk.Paused;if(desk.Paused)desk.Hide();
        if(!ChoosePointer(o.cursor)){desk.Paused=!desk.Paused;Sync();}
        Sample();
    }
    void Tick(object s,EventArgs e){
        double now=clock.Elapsed.TotalSeconds;float dt=(float)(now-last);last=now;
        if(clock.ElapsedMilliseconds>=nextSample)Sample();
        if(signal.WaitOne(0))panel.Open();int ms;
        if(panel.Visible&&panel.Bounds.Contains(Cursor.Position)){desk.Hide();ms=29;}
        else ms=desk.Frame(dt);
        if(panel.Visible){ms=Math.Min(ms,30);if(now-paint>.027f){panel.Animate(Math.Min(.07f,(float)(now-paint)));paint=now;}}
        if(timer.Interval!=ms)timer.Interval=ms;
        if(smoke)Check();
    }
    void Check(){
        frames++;
        if(frames==4){
            for(int i=0;i<styles.Length;i++){panel.Pick(21+i);if(pointer.Active!=i||o.cursor!=i)throw new Exception("Cursor selection failed");}
            if(o.ids.Count!=8)throw new Exception("Full team");
            panel.Pick(2);
        }
        if(frames==7){if(!o.flat||pointer.Active!=5)throw new Exception("Flat mode");panel.Open();}
        if(frames==11){panel.Pick(4);if(o.ids.Count!=1)throw new Exception("Solo mode");panel.Pick(9);panel.Pick(12);panel.Reorder(2,0);panel.Pick(3);}
        if(frames==14){if(o.flat||string.Join("",o.ids)!="704"||o.cursor!=5)throw new Exception("Reorder or 3D switch");panel.Pick(9);if(o.ids.Count!=2)throw new Exception("Remove");panel.Pick(4);}
        if(frames==18){Toggle();if(pointer.Active!=0)throw new Exception("Pause should restore pointer");}
        if(frames==21){panel.Hide();Toggle();if(pointer.Active!=5)throw new Exception("Resume should restore selection");}
        if(frames==25)flatItem.PerformClick();
        if(frames==30){if(!o.flat)throw new Exception("Tray style");panel.Pick(21);panel.Pick(37);panel.Pick(42);panel.Pick(48);}
        if(frames==32){
            if(!panel.InAlbum||panel.CurrentPet!=3||string.Join("",o.ids)!="3")throw new Exception("Companion selection");
            for(int i=0;i<61;i++)o.bonds.Advance(1000,o.ids,true,0);
            if(o.bonds.Level(3)!=1||o.bonds.Points(3)!=1||o.bonds.Effect(3)!=0||o.bonds.Level(0)!=1)throw new Exception("Progress");
            panel.Pick(54);if(o.bonds.Effect(3)!=0)throw new Exception("Locked effect");
        }
        if(frames==40){panel.Pick(38);panel.Hide();}
        if(frames==46){File.WriteAllText("LongTermCheck.txt","Frames="+frames+", hotkey="+desk.Hotkey+", overlay="+desk.Presented+", mouse="+desk.InputReady+", solo="+string.Join("",o.ids)+", pointer="+pointer.Active+", level="+o.bonds.Level(3)+", points="+o.bonds.Points(3)+", effect="+o.bonds.Effect(3));ExitThread();}
    }
    protected override void Dispose(bool d){
        if(d){
            if(!smoke){SystemEvents.SessionSwitch-=SessionChanged;SystemEvents.PowerModeChanged-=PowerChanged;Application.ApplicationExit-=OnExit;}
            timer.Stop();Sample();o.bonds.Save();
            pointer.Dispose();timer.Dispose();tray.Visible=false;tray.Dispose();menu.Dispose();panel.Dispose();desk.Dispose();icon.Dispose();
        }
        base.Dispose(d);
    }
}
internal static class Program{
    [STAThread]static void Main(string[] a){
        try{Win.SetProcessDpiAwarenessContext(new IntPtr(-4));}catch(EntryPointNotFoundException){Win.SetProcessDPIAware();}
        bool smoke=a.Length==1&&a[0]=="--smoke";
        Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
        try{
            bool first;using(var ev=new EventWaitHandle(false,EventResetMode.AutoReset,@"Local\PawParade.UI.Duo"+(smoke?".Check":""),out first)){
                if(!first){ev.Set();return;}using(var app=new App(ev,smoke))Application.Run(app);
            }
        }catch(Exception ex){if(smoke){File.WriteAllText("LongTermCheck.txt",ex.ToString());Environment.ExitCode=1;}else MessageBox.Show(ex.Message,AppInfo.Name,MessageBoxButtons.OK,MessageBoxIcon.Error);}
    }
}
}
