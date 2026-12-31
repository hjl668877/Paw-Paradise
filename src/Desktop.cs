using System;
using System.Runtime.InteropServices;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
namespace Parade {
// Every animal owns a small click-through window. Empty space between team members is never painted.
internal sealed class Layer:NativeWindow,IDisposable {
    IntPtr dc,dib,prior; Bitmap bitmap,last;Graphics graphics;Size size;bool visible;Point location;
    public Layer(){CreateHandle(new CreateParams{Caption="PawParade.Walker",Style=unchecked((int)0x80000000),ExStyle=0x080800A8});}
    protected override void WndProc(ref Message m){if(m.Msg==0x84){m.Result=new IntPtr(-1);return;}base.WndProc(ref m);}
    void Allocate(int w,int h){
        Release();size=new Size(w,h);dc=Win.CreateCompatibleDC(IntPtr.Zero);var info=new Win.Info{cb=40,w=w,h=-h,planes=1,bpp=32};IntPtr pixels;
        dib=Win.CreateDIBSection(dc,ref info,0,out pixels,IntPtr.Zero,0);
        if(pixels==IntPtr.Zero)throw new InvalidOperationException("无法创建透明画布");
        prior=Win.SelectObject(dc,dib);bitmap=new Bitmap(w,h,w*4,PixelFormat.Format32bppPArgb,pixels);graphics=Graphics.FromImage(bitmap);
    }
    public void Paint(Walker w,Sprites atlas,float scale,int effect){
        Bitmap image=atlas.Get(w.id,w.act,w.frame,w.yaw,w.lead,effect);
        Point at=new Point((int)Math.Round(w.x-image.Width*.5f),(int)Math.Round(w.y-Sprites.Y*scale));
        if(visible&&location==at&&last==image)return;
        if(size!=image.Size)Allocate(image.Width,image.Height);
        if(image!=last){graphics.Clear(Color.Transparent);graphics.DrawImageUnscaled(image,0,0);graphics.Flush();last=image;}
        var zero=Point.Empty;var alpha=new Win.Blend{alpha=255,format=1};
        if(!Win.UpdateLayeredWindow(Handle,IntPtr.Zero,ref at,ref size,dc,ref zero,0,ref alpha,2))throw new InvalidOperationException("无法显示桌面小动物");
        if(!visible){Win.SetWindowPos(Handle,new IntPtr(-1),0,0,0,0,0x53);visible=true;}location=at;
    }
    public void Hide(){if(visible){Win.ShowWindow(Handle,0);visible=false;}}
    void Release(){if(graphics!=null){graphics.Dispose();bitmap.Dispose();graphics=null;}if(dc!=IntPtr.Zero){Win.SelectObject(dc,prior);Win.DeleteObject(dib);Win.DeleteDC(dc);dc=IntPtr.Zero;}}
    public void Dispose(){Hide();DestroyHandle();Release();}
}
internal sealed class Desktop:NativeWindow,IDisposable {
    public Action Toggle;public bool Hotkey,Paused;public int Presented;public bool InputReady{get{return rawMouse;}}
    readonly Options o; readonly Team team=new Team();readonly Sprites atlas=new Sprites();readonly Layer[] layers=new Layer[Animal.Names.Length];
    IntPtr monitor,raw; Rectangle screen;float dpi=1;bool rawMouse,left,right,middle;
    public Desktop(Options opt){
        o=opt;CreateHandle(new CreateParams{Caption="PawParade.Input",Parent=new IntPtr(-3)});
        Hotkey=Win.RegisterHotKey(Handle,124,0x4003,0x78);raw=Marshal.AllocHGlobal(128);
        rawMouse=Win.RegisterRawInputDevices(new[]{new Win.Device{page=1,usage=2,flags=0x100,target=Handle}},1,Marshal.SizeOf(typeof(Win.Device)));
        for(int i=0;i<layers.Length;i++)layers[i]=new Layer();
    }
    protected override void WndProc(ref Message m){
        if(m.Msg==0x312&&m.WParam.ToInt32()==124&&Toggle!=null)Toggle();
        if(m.Msg==0xff&&raw!=IntPtr.Zero&&!Paused&&o.clicks){
            uint size=128;int head=8+2*IntPtr.Size;uint n=Win.GetRawInputData(m.LParam,0x10000003,raw,ref size,(uint)head);
            if(n<=128&&n>=head+8&&Marshal.ReadInt32(raw)==0){
                int b=Marshal.ReadInt16(raw,head+4);
                if((b&0x400)!=0)team.Tap(Act.Roll);else if((b&16)!=0)team.Tap(Act.Cheer);
                else if((b&5)!=0)team.Tap((b&4)!=0?Act.Right:Act.Left);
            }
        }
        base.WndProc(ref m);
    }
    public void Hide(){if(team.Count>0){foreach(Layer l in layers)l.Hide();team.Reset();}}
    public int Frame(float dt){
        if(Paused){Hide();return 150;}
        var ci=new Win.CursorInfo{cb=Marshal.SizeOf(typeof(Win.CursorInfo))};
        if(!Win.GetCursorInfo(ref ci)||(ci.flags&1)==0){Hide();return 65;}
        Point p=ci.pt;IntPtr mon=Win.MonitorFromPoint(p,2);
        if(mon!=monitor||!screen.Contains(p)){monitor=mon;screen=Screen.FromPoint(p).Bounds;dpi=Win.Dpi(mon);team.Reset();}
        bool l=o.clicks&&Win.GetAsyncKeyState(1)<0,r=o.clicks&&Win.GetAsyncKeyState(2)<0,mid=o.clicks&&Win.GetAsyncKeyState(4)<0;
        if(!rawMouse){if(l&&!left||r&&!right)team.Tap(r?Act.Right:Act.Left);if(mid&&!middle)team.Tap(Act.Cheer);}
        left=l;right=r;middle=mid;
        float scale=o.Scale*dpi;atlas.Set(scale,o.flat);team.Tick(dt,p.X,p.Y,screen,scale,o,l||r);
        for(int i=layers.Length-1;i>=0;i--){if(i<team.Count)layers[i].Paint(team.members[i],atlas,scale,o.bonds.Effect(team.members[i].id));else layers[i].Hide();}
        Presented=Math.Max(Presented,team.Count);
        return team.IsAsleep?46:team.IsMoving?15:29;
    }
    public void Dispose(){
        Hide();if(Hotkey)Win.UnregisterHotKey(Handle,124);
        if(rawMouse)Win.RegisterRawInputDevices(new[]{new Win.Device{page=1,usage=2,flags=1}},1,Marshal.SizeOf(typeof(Win.Device)));
        DestroyHandle();Marshal.FreeHGlobal(raw);raw=IntPtr.Zero;foreach(var l in layers)l.Dispose();atlas.Dispose();
    }
}
}
