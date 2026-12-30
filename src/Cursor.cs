using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
namespace Parade {
// The bone uses the notch between its lobes. Other icons use the pointed tip.
internal sealed class CursorArt:Ink {
    public static readonly string[] Names={"默认","胡萝卜","橘子","树叶","瓜子","骨头"};
    public static int Tip(int pixels,int style){return (int)Math.Round((style==5?11:4)*pixels/48f);}
    CursorArt(Graphics gr):base(gr){}
    static GraphicsPath Petal(params float[] pts){
        var p=new GraphicsPath();for(int i=2;i<pts.Length;i+=6)p.AddBezier(pts[i-2],pts[i-1],pts[i],pts[i+1],pts[i+2],pts[i+3],pts[i+4],pts[i+5]);p.CloseFigure();return p;
    }
    void Glow(GraphicsPath p,float x,float y,int hi,int mid,int outer){
        using(var brush=new PathGradientBrush(p)){
            brush.CenterPoint=new PointF(x,y);brush.InterpolationColors=new ColorBlend(3){Positions=new[]{0f,.48f,1f},Colors=new[]{C(outer),C(mid),C(hi)}};
            g.FillPath(brush,p);
        }
    }
    void Blade(float x,float y,float degrees,float width,float length,int dark,int light){
        var ss=g.Save();g.TranslateTransform(x,y);g.RotateTransform(degrees);g.ScaleTransform(width,length);
        using(var p=Petal(0,0,-.78f,.24f,-.53f,.91f,0,1,.46f,.89f,.81f,.29f,0,0)){
            using(var b=new LinearGradientBrush(new PointF(-.4f,.5f),new PointF(.4f,.5f),C(dark),C(light)))g.FillPath(b,p);
        }g.Restore(ss);
    }
    void Carrot(){
        var save=g.Save();g.TranslateTransform(4,4);g.RotateTransform(-40);
        Blade(0,29,39,10,19,0x197346,0x8dd642);Blade(0,29,-42,10,19,0x1d8142,0xb2e650);
        Blade(0,29,0,11.7f,22,0x197348,0x96d943);
        Curve(C(0xc0ed65),1.12f,1,36,1,40,1,43,0,47);
        using(var p=Petal(0,0,-1,.33f,-10,17,-10,25,-10,35,10.7f,35,10.7f,25,10.7f,18,2.4f,.8f,0,0)){
            Glow(p,4,20,0xffde72,0xff9021,0xdb510e);
        }
        Curve(C(0xc94a13),1.42f,-8.6f,21,-6.5f,22,-5,22,-2.8f,22);
        Curve(C(0xd55b11),1.12f,5.7f,14,4.1f,14.6f,3,14.7f,1.3f,14.7f);
        Curve(C(0xe76d18),1.38f,9,25,7.3f,26,6,26.5f,4,26.5f);
        Curve(Fade(189,Color.White),2,5.6f,17,6.2f,19,7.1f,20,7.1f,22.6f);
        Line(C(0xffbf4d),1.2f,-1,5,-2.4f,10);g.Restore(save);
    }
    void Mandarin(){
        using(var p=new GraphicsPath()){
            p.AddEllipse(7,10,36,33);Glow(p,19,20,0xffdf5a,0xffab16,0xe9610c);
        }
        Oval(Fade(145,C(0xca4a02)),20,14,4.1f,1.8f);
        Curve(C(0x82512e),2.3f,20,14,17.4f,9,17,8,15,6);
        using(var p=Petal(4,4,13,4,19,2,20,14,12,16,7,10,4,4))Glow(p,13,8,0xbdee49,0x72b734,0x25783b);
        Curve(C(0x438b31),1.3f,5,5,10,9,16,9,19,14);
        using(var p=Petal(19,13,24,4,31,4,35,6,32,11,26,15,19,13))Glow(p,26,9,0xd7f666,0x89c43b,0x378639);
        Curve(Fade(221,Color.White),2.68f,13.5f,23,14,21.3f,15,20,17,19);
        Oval(C(0xffeb9a),20.4f,18,1.25f,1.12f);
        for(int i=0;i<4;i++)Oval(Fade(157,C(0xdd6712)),27+i*2.4f,35-i*1.4f+(i%2)*1.4f,1,.94f);
    }
    void Leaf(){
        Curve(C(0x34743f),3.3f,30,31,35,34,36.6f,38,41,42);
        using(var p=Petal(4,4,16,8,42,5,35,34,9,43,8,24,4,4)){
            Glow(p,19,16,0xd1f37c,0x81ce4d,0x228452);
            var clip=g.Save();g.SetClip(p,CombineMode.Intersect);
            using(var sh=Petal(4,4,14,14,25,20,35,34,13,55,-7,26,4,4)){
                using(var brush=new LinearGradientBrush(new PointF(8,9),new PointF(24,39),C(0x88d649),C(0x118461)))g.FillPath(brush,sh);
            }g.Restore(clip);
        }
        var vein=C(0xd0ef82);
        Curve(vein,1.82f,8,8,18,17,30,26,37,36);
        Curve(vein,1.4f,25,24,26,21,30,19,31,17);
        Curve(vein,1.44f,21,20,19,20,14,20,12,18);
        Curve(vein,1.3f,29,29,24,29,20,29,18,27);
        Curve(Fade(183,Color.White),1.8f,16.6f,10,20,11,24,11,26,13);
    }
    void Seed(){
        var save=g.Save();g.TranslateTransform(4,4);g.RotateTransform(-37);
        using(var p=Petal(0,0,-4,4,-12.6f,22,-12.6f,33,-12.6f,50,12.6f,50,12.6f,33,12.6f,22,4,4,0,0)){
            Glow(p,4,25,0x97949b,0x4f4850,0x241e2d);
            var clip=g.Save();g.SetClip(p,CombineMode.Intersect);
            using(var stripe=Petal(0,0,6,12,7,32,2,46,13,38,10,17,0,0))Fill(stripe,C(0xffeeca));
            using(var stripe=Petal(0,0,-8,13,-13,37,-3,45,-9,31,-4,9,0,0))Fill(stripe,C(0xdbc7a9));
            Curve(Fade(175,Color.White),1.35f,2.5f,18,3.6f,23,3.4f,26,3.2f,29);
            Curve(C(0x372f3f),1.35f,0,6,-2,19,-4,29,-1,43);g.Restore(clip);
        }g.Restore(save);
    }
    void Bone(){
        var ss=g.Save();g.TranslateTransform(23.5f,23.5f);g.RotateTransform(-45);g.ScaleTransform(.83f,.83f);
        using(var shape=Petal(0,-21.2f,
            -3,-27,-13,-24.8f,-12.4f,-18.5f,
            -12.3f,-14,-9,-12.2f,-5.6f,-12.7f,
            -4.6f,-4,-4.6f,4,-5.6f,12.7f,
            -9,12.2f,-12.3f,14,-12.4f,18.5f,
            -13,24.8f,-3,27,0,21.2f,
            3,27,13,24.8f,12.4f,18.5f,
            12.3f,14,9,12.2f,5.6f,12.7f,
            4.6f,4,4.6f,-4,5.6f,-12.7f,
            9,-12.2f,12.3f,-14,12.4f,-18.5f,
            13,-24.8f,3,-27,0,-21.2f)){
            using(var grad=new LinearGradientBrush(new PointF(-9,2),new PointF(8,-1),C(0xe5b67e),Color.White)){
                grad.InterpolationColors=new ColorBlend(4){Positions=new[]{0f,.42f,.72f,1},Colors=new[]{C(0xd59c67),C(0xffe0ac),C(0xfff9e6),C(0xffe3b6)}};
                g.FillPath(grad,shape);
            }
            Fill(shape,Color.Empty,C(0x925835),1.65f);
        }
        Curve(Color.White,2,3,-20,5,-22.5f,9,-21,9,-18);
        Curve(Color.White,1.65f,-9,18,-8,15.5f,-6,15.5f,-4.5f,16);
        Line(Color.White,1.55f,2,-10,2,-4);
        var stamp=C(0xb87040);
        Oval(stamp,0,1.1f,2.56f,1.94f);Oval(stamp,-2.73f,-1.55f,.88f,1.18f);
        Oval(stamp,0,-2.65f,1,1.27f);Oval(stamp,2.73f,-1.55f,.88f,1.18f);
        g.Restore(ss);
    }
    void Arrow(){using(var p=new GraphicsPath()){
        p.AddPolygon(new[]{new PointF(5,4),new PointF(35,24),new PointF(22,25),new PointF(29,39),new PointF(22,42),new PointF(15,28),new PointF(6,37)});Fill(p,Color.White,C(0x303c40),2.7f);
    }}
    // A single fine rim follows the complete silhouette, so the tiny pointer
    // remains legible on light and dark backgrounds without internal outlines.
    public static Bitmap Make(int style,int pixels){
        int size=192;
        using(var hi=new Bitmap(size,size,PixelFormat.Format32bppPArgb))using(var edged=new Bitmap(size,size,PixelFormat.Format32bppPArgb)){
            using(var g=Graphics.FromImage(hi)){
                var art=new CursorArt(g);g.ScaleTransform(4,4);
                switch(style){case 1:art.Carrot();break;case 2:art.Mandarin();break;case 3:art.Leaf();break;case 4:art.Seed();break;case 5:art.Bone();break;default:art.Arrow();break;}
            }
            using(var g=Graphics.FromImage(edged)){
                using(var attrs=new ImageAttributes()){
                    for(int t=0;t<2;t++){
                        var m=new ColorMatrix();m.Matrix00=m.Matrix11=m.Matrix22=0;m.Matrix33=t==0?.16f:1;
                        m.Matrix40=m.Matrix41=m.Matrix42=t==0?.11f:1;attrs.SetColorMatrix(m);
                        for(int i=0;i<16;i++){
                            float angle=i*.3926991f;int r=t==0?8:5;
                            int x=(int)Math.Round(Math.Cos(angle)*r),y=(int)Math.Round(Math.Sin(angle)*r)+(t==0?3:0);
                            g.DrawImage(hi,new Rectangle(x,y,size,size),0,0,size,size,GraphicsUnit.Pixel,attrs);
                        }
                    }
                }g.DrawImageUnscaled(hi,0,0);
            }
            var result=new Bitmap(pixels,pixels,PixelFormat.Format32bppPArgb);
            using(var g=Graphics.FromImage(result)){
                g.InterpolationMode=InterpolationMode.HighQualityBicubic;g.PixelOffsetMode=PixelOffsetMode.Half;
                g.DrawImage(edged,new Rectangle(0,0,pixels,pixels),0,0,size,size,GraphicsUnit.Pixel);
            }return result;
        }
    }
}
internal static class NativePointer {
    const uint Arrow=32512;
    [StructLayout(LayoutKind.Sequential)]
    struct CursorData { public int isIcon,x,y; public IntPtr mask,color; }
    [DllImport("user32.dll",CharSet=CharSet.Unicode)]static extern IntPtr LoadCursor(IntPtr instance,IntPtr name);
    [DllImport("user32.dll")]static extern IntPtr CopyImage(IntPtr h,uint type,int width,int height,uint flags);
    [DllImport("user32.dll")]static extern bool GetIconInfo(IntPtr h,out CursorData info);
    [DllImport("user32.dll")]static extern bool DestroyCursor(IntPtr h);
    [DllImport("user32.dll",SetLastError=true)]static extern bool SetSystemCursor(IntPtr h,uint id);
    [DllImport("user32.dll",SetLastError=true)]static extern IntPtr CreateIconFromResourceEx(byte[] image,uint length,bool icon,uint version,int width,int height,uint flags);
    [DllImport("user32.dll",CharSet=CharSet.Unicode)]static extern bool SystemParametersInfo(uint action,uint param,IntPtr data,uint flags);
    public static IntPtr Original(){
        var h=LoadCursor(IntPtr.Zero,new IntPtr(Arrow));
        return h==IntPtr.Zero?IntPtr.Zero:CopyImage(h,2,0,0,0);
    }
    public static void Free(IntPtr h){if(h!=IntPtr.Zero)DestroyCursor(h);}
    public static bool Apply(IntPtr image){
        // Windows takes ownership of the copy. The retained original is never passed directly.
        IntPtr copy=CopyImage(image,2,0,0,0);
        if(copy==IntPtr.Zero)return false;
        return SetSystemCursor(copy,Arrow);
    }
    public static bool Reset(){return SystemParametersInfo(0x0057,0,IntPtr.Zero,0);}
    public static bool Check(IntPtr h,int size,int style){
        CursorData data;if(!GetIconInfo(h,out data))return false;
        if(data.color!=IntPtr.Zero)Win.DeleteObject(data.color);if(data.mask!=IntPtr.Zero)Win.DeleteObject(data.mask);
        return data.isIcon==0&&data.x==CursorArt.Tip(size,style)&&data.y==CursorArt.Tip(size,style);
    }
    // Standard 32-bit .cur DIB. A hotspot pair prefixes the resource version.
    public static byte[] Resource(int style,int size){
        using(var image=CursorArt.Make(style,size))using(var ms=new MemoryStream())using(var w=new BinaryWriter(ms)){
            int tip=CursorArt.Tip(size,style),stride=(size+31)/32*4;
            w.Write((short)tip);w.Write((short)tip);
            w.Write(40);w.Write(size);w.Write(size*2);w.Write((short)1);w.Write((short)32);
            w.Write(0);w.Write(size*size*4);w.Write(0);w.Write(0);w.Write(0);w.Write(0);
            var mask=new byte[stride*size];
            for(int y=size-1;y>=0;y--)for(int x=0;x<size;x++){
                var c=image.GetPixel(x,y);w.Write(c.ToArgb());
                if(c.A==0)mask[(size-1-y)*stride+x/8]|=(byte)(128>>(x%8));
            }
            w.Write(mask);return ms.ToArray();
        }
    }
    public static IntPtr Create(int style,int size){
        byte[] data=Resource(style,size);
        return CreateIconFromResourceEx(data,(uint)data.Length,false,0x30000,size,size,0);
    }
}
// Only the normal-selection pointer is replaced; the saved Windows scheme is never written.
internal sealed class PointerTheme:IDisposable {
    IntPtr saved;int current;readonly bool preview;
    public int Active{get{return current;}}
    public PointerTheme(bool test){preview=test;AppDomain.CurrentDomain.ProcessExit+=OnExit;}
    void OnExit(object sender,EventArgs e){Restore();}
    public bool Choose(int style){
        if(style==current)return true;
        if(style==0)return Restore();
        int n=Math.Max(24,Math.Min(192,SystemInformation.CursorSize.Width));
        IntPtr created=NativePointer.Create(style,n);
        try{
            if(created==IntPtr.Zero||!NativePointer.Check(created,n,style))return false;
            if(saved==IntPtr.Zero)saved=NativePointer.Original();
            if(saved==IntPtr.Zero)return false;
            if(!preview&&!NativePointer.Apply(created))return false;
            current=style;return true;
        }finally{NativePointer.Free(created);}
    }
    bool Restore(){
        if(saved!=IntPtr.Zero){
            if(current!=0&&!preview&&!NativePointer.Apply(saved)&&!NativePointer.Reset())return false;
            NativePointer.Free(saved);saved=IntPtr.Zero;
        }
        current=0;return true;
    }
    public void Dispose(){if(Restore())AppDomain.CurrentDomain.ProcessExit-=OnExit;}
}
}
