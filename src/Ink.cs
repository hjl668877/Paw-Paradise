using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace Parade {
internal class Ink {
    public Graphics g;
    public static Color C(int v){return Color.FromArgb(unchecked((int)0xff000000)|v);}
    public static Color Fade(int alpha,Color c){return Color.FromArgb(alpha,c);}
    public Ink(Graphics graphics){g=graphics; g.SmoothingMode=SmoothingMode.AntiAlias;g.PixelOffsetMode=PixelOffsetMode.HighQuality;g.TextRenderingHint=TextRenderingHint.AntiAliasGridFit;}
    public static Pen PenOf(Color c,float w){return new Pen(c,w){StartCap=LineCap.Round,EndCap=LineCap.Round,LineJoin=LineJoin.Round};}
    public void Line(Color c,float w,float x,float y,float u,float v){using(var p=PenOf(c,w))g.DrawLine(p,x,y,u,v);}
    public void Curve(Color c,float w,params float[] f){using(var p=PenOf(c,w))g.DrawBezier(p,f[0],f[1],f[2],f[3],f[4],f[5],f[6],f[7]);}
    public void Oval(Color c,float x,float y,float rx,float ry,Color border=default(Color),float w=0){
        var r=new RectangleF(x-rx,y-ry,rx*2,ry*2);
        if(c.A>0)using(var b=new SolidBrush(c))g.FillEllipse(b,r);
        if(w>0)using(var p=PenOf(border,w))g.DrawEllipse(p,r);
    }
    public void Fill(GraphicsPath path,Color c,Color border=default(Color),float w=0){
        if(c.A>0)using(var b=new SolidBrush(c))g.FillPath(b,path);
        if(w>0)using(var p=PenOf(border,w))g.DrawPath(p,path);
    }
    public void Shape(Color c,Color edge,float width,params float[] pts){
        using(var path=new GraphicsPath()){
            for(int i=2;i<pts.Length;i+=6)path.AddBezier(pts[i-2],pts[i-1],pts[i],pts[i+1],pts[i+2],pts[i+3],pts[i+4],pts[i+5]);
            path.CloseFigure();Fill(path,c,edge,width);
        }
    }
    public static GraphicsPath Box(float x,float y,float w,float h,float r){
        var p=new GraphicsPath();float d=2*r;
        p.AddArc(x,y,d,d,180,90);p.AddArc(x+w-d,y,d,d,270,90);p.AddArc(x+w-d,y+h-d,d,d,0,90);p.AddArc(x,y+h-d,d,d,90,90);p.CloseFigure();return p;
    }
    public void Round(Color c,float x,float y,float w,float h,float r,Color border=default(Color),float lw=0){using(var p=Box(x,y,w,h,r))Fill(p,c,border,lw);}
    public void Star(float x,float y,float size,Color c){
        var s=g.Save();g.TranslateTransform(x,y);g.ScaleTransform(size,size);
        Shape(c,Color.Empty,0, 0,-1, .13f,-.22f,.19f,-.16f,.82f,0, .19f,.12f,.14f,.26f,0,1, -.14f,.26f,-.19f,.12f,-.82f,0, -.19f,-.16f,-.13f,-.22f,0,-1);g.Restore(s);
    }
    public void Text(string t,float x,float y,float size,Color c,bool bold=false,bool center=false){
        using(var font=new Font("Microsoft YaHei UI",size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel))
        using(var b=new SolidBrush(c))using(var f=new StringFormat(StringFormat.GenericTypographic)){
            f.Alignment=center?StringAlignment.Center:StringAlignment.Near;f.LineAlignment=StringAlignment.Center;g.DrawString(t,font,b,x,y,f);
        }
    }
}

}
