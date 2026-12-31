using System;
using System.Drawing;
using System.IO;
using System.Diagnostics;
using System.Threading;
using System.Windows.Forms;
using Timer=System.Windows.Forms.Timer;

namespace Parade {
internal static class AppInfo {
    public const string Name="爪子乐园 Paw Paradise";
}
internal sealed class App:ApplicationContext {
    readonly Options o=new Options();readonly Desktop desk;readonly Panel panel;
    readonly NotifyIcon tray;readonly ContextMenuStrip menu;readonly ToolStripMenuItem pause;readonly Icon icon;
    readonly Timer timer;readonly Stopwatch clock=Stopwatch.StartNew();readonly EventWaitHandle signal;
    readonly PointerTheme pointer;
    readonly ToolStripMenuItem[] styles=new ToolStripMenuItem[CursorArt.Names.Length];
    readonly ToolStripMenuItem flatItem=new ToolStripMenuItem("平面"),volumeItem=new ToolStripMenuItem("3D");
    float last,paint;int frames;readonly bool smoke;
    public App(EventWaitHandle wake,bool test){
        signal=wake;smoke=test;if(!smoke)o.Read();
        desk=new Desktop(o);desk.Toggle=Toggle;
        icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        pointer=new PointerTheme(smoke);
        panel=new Panel(o,desk,icon){Quit=ExitThread,Pause=Toggle,Testing=smoke,ChoosePointer=ChoosePointer,ChooseStyle=ChooseStyle};
        menu=new ContextMenuStrip{ShowImageMargin=false};
        menu.Items.Add("打开设置",null,delegate{panel.Open();});pause=new ToolStripMenuItem();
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
        menu.Items.Add("退出爪子乐园",null,delegate{ExitThread();});
        tray=new NotifyIcon{Icon=icon,Visible=true,ContextMenuStrip=menu};
        tray.MouseClick+=delegate(object s,MouseEventArgs e){if(e.Button==MouseButtons.Left)panel.Open();};
        Sync();if(!smoke){panel.Open();if(o.cursor>0&&!ChoosePointer(o.cursor)){o.cursor=0;Sync();}}else panel.Pick(4);
        timer=new Timer{Interval=15};timer.Tick+=Tick;timer.Start();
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
        desk.Paused=!desk.Paused;if(desk.Paused)desk.Hide();
        if(!ChoosePointer(o.cursor)){desk.Paused=!desk.Paused;Sync();}
    }
    void Tick(object s,EventArgs e){
        float now=(float)clock.Elapsed.TotalSeconds;float dt=now-last;last=now;
        if(signal.WaitOne(0))panel.Open();int ms;
        if(panel.Visible&&panel.Bounds.Contains(Cursor.Position)){desk.Hide();ms=29;}
        else ms=desk.Frame(dt);
        if(panel.Visible){ms=Math.Min(ms,30);if(now-paint>.027f){panel.Animate(Math.Min(.07f,now-paint));paint=now;}}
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
        if(frames==30){if(!o.flat)throw new Exception("Tray style");panel.Pick(21);File.WriteAllText("DuoCheck.txt","Frames="+frames+", hotkey="+desk.Hotkey+", overlay="+desk.Presented+", mouse="+desk.InputReady+", order="+string.Join("",o.ids)+", pointer="+pointer.Active);ExitThread();}
    }
    protected override void Dispose(bool d){
        if(d){pointer.Dispose();timer.Stop();timer.Dispose();tray.Visible=false;tray.Dispose();menu.Dispose();panel.Dispose();desk.Dispose();icon.Dispose();}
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
        }catch(Exception ex){if(smoke){File.WriteAllText("DuoCheck.txt",ex.ToString());Environment.ExitCode=1;}else MessageBox.Show(ex.Message,AppInfo.Name,MessageBoxButtons.OK,MessageBoxIcon.Error);}
    }
}
}
