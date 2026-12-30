using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Collections.Generic;

namespace Parade {
internal sealed class FlatAnimal:Ink {
    Color dark=C(0x35262b),nose=C(0xcb7973),blush=C(0xffab9b),white=C(0xfffdf7),milk=C(0xfff3e3);
    int id;Act act;float up,kick,beat,reach,doze,lean,breathe;bool closed,joy;
    public FlatAnimal(Graphics graphics,int type):base(graphics){id=type;}
    void O(Color col,float x,float y,float rx,float ry){Oval(col,x,y,rx,ry);}
    void Patch(Color col,params float[] f){Shape(col,Color.Empty,0,f);}
    void Egg(Color c,float x,float y,float rx,float ry,float tilt){var s=g.Save();g.TranslateTransform(x,y);g.RotateTransform(tilt);O(c,0,0,rx,ry);g.Restore(s);}
    void Bean(Color a,Color b,float x,float y,float rx,float ry){
        var box=new RectangleF(x-rx,y-ry,rx*2,ry*2);
        using(var grad=new LinearGradientBrush(box,a,b,84f))g.FillEllipse(grad,box);
    }
    void Eye(float x,float y,float size,Color ink,bool shut){
        if(shut||joy){float z=joy?-2.3f:1.9f;Curve(ink,1.85f,x-size,y,x-.45f*size,y+z,x+.45f*size,y+z,x+size,y);}
        else{O(ink,x,y,size*.89f,size*1.12f);O(Color.White,x+size*.28f,y-size*.43f,size*.34f,size*.34f);}
    }
    void Smile(float x,float y,Color ink){
        Curve(ink,1.2f,x,y,x,y+2.3f,x-2.4f,y+3,x-3.2f,y+1.45f);Curve(ink,1.2f,x,y,x,y+2.3f,x+2.4f,y+3,x+3.2f,y+1.45f);
        Patch(nose,x-2.3f,y-1,x-2.3f,y-2.4f,x+2.3f,y-2.4f,x+2.3f,y-1,x+2.2f,y,x+.7f,y+.9f,x,y+1,x-.7f,y+.9f,x-2.3f,y,x-2.3f,y-1);
    }
    void Ear(float x,float y,float a,float len,float wide,Color c,Color inner){
        var s=g.Save();g.TranslateTransform(x,y);g.RotateTransform(a);g.ScaleTransform(wide,len);
        Patch(c,0,2,-7,-3,-10,-30,-1,-30,8,-30,7,-4,0,2);
        Patch(inner,0,-4,-3,-9,-6,-26,-1,-26,4,-26,3,-10,0,-4);g.Restore(s);
    }
    void Ruff(Color c,float x,float y,float rx,float ry,int n,float wave){
        using(var p=new GraphicsPath()){
            for(int i=0;i<n;i++){
                double a=(i+.22)*2*Math.PI/n,b=a+2*Math.PI/n;
                float d=1+wave*(float)(1+.17*Math.Sin(i*8.7));
                p.AddBezier(x+rx*(float)Math.Cos(a),y+ry*(float)Math.Sin(a),
                    x+rx*d*(float)Math.Cos(a+.07),y+ry*d*(float)Math.Sin(a+.07),
                    x+rx*d*(float)Math.Cos(b-.09),y+ry*d*(float)Math.Sin(b-.09),
                    x+rx*(float)Math.Cos(b),y+ry*(float)Math.Sin(b));
            }
            p.CloseFigure();Fill(p,c);
        }
    }
    void Foot(Color c,float x,float y,float len,float a){Egg(c,x,y,len,4.1f,a);}
    void Hand(Color c,float x,float y,float dir){
        float wind=act==Act.Cheer?dir:act==Act.Right?-1:1;
        float h=act==Act.Cheer?19:14;
        float ex=x+dir*2+kick*7+reach*wind*10,ey=y+6-reach*h+kick*2;
        Line(c,8.8f,x,y-2,ex,ey);O(c,ex,ey,4.5f,4.1f);
        if(reach>.66f)O(blush,ex,ey+.4f,1.9f,1.55f);
    }
    void Rabbit(){
        bool lion=id==0,wool=id==1,dutch=id==2,lop=id==3;
        Color coat=lion?C(0xe5964e):wool?C(0xfff9f0):dutch?C(0x454450):C(0xd49364);
        Color shade=lion?C(0xc87739):wool?C(0xe1d3c9):dutch?C(0x302f3e):C(0xae6946);
        Color fur=lion?C(0xffc36f):wool?white:dutch?C(0x494753):C(0xe7ab78);
        float hy=-37+breathe+doze*17+lean*4, hx=8+lean*5+doze*3;
        float by=-20+doze*4, extension=beat*3;
        O(wool?white:milk,-30-extension,by+2-kick*2,6.4f,6.2f);
        if(!lop){
            Ear(hx+8,hy-8,10+kick*7-28*beat-doze*50,wool?.91f:1,1.09f,shade,dutch?C(0xbe8588):C(0xf6b1a1));
            Ear(hx-8,hy-8,-15-19*beat-9*kick-doze*49,lion?.97f:wool?.88f:1.12f,1.13f,coat,dutch?C(0xde979e):C(0xffb8ac));
        }else Egg(shade,hx+14,hy+5,7.4f,16,-25+kick*15);
        Foot(shade,-9-kick*10,-4-up*.17f,8+beat*1.6f,-kick*17);
        Foot(wool?C(0xebdcd0):C(0xeee4da),13-kick*5,-4,6,-5+kick*6);
        if(wool){Ruff(C(0xeee3d7),-3,by,25,16,15,.145f);Ruff(coat,-3,by-2,25.4f,16,16,.115f);}
        else Bean(coat,shade,-6,by,21.5f+extension,17);
        Egg(lion?C(0xffdda2):white,8,by,13+beat*2,16.7f,-12);
        if(dutch)Egg(white,3,by-5,7,17,-13);
        Egg(coat,-12-kick*2,by+3,14+extension,12,-14);
        if(wool)Ruff(white,-13,by,14,12.7f,9,.16f);
        if(lop){O(milk,-20,by+2,4.1f,3.5f);O(milk,-14,by-3,2.6f,2.5f);}
        if(!wool&& !dutch)Egg(Fade(70,milk),-13,by+1,7,5,-24);
        var foot=dutch?white:coat;
        Line(coat,9,-9,by+7,-7-kick*9,-6-up*.15f);
        Foot(foot,-4-kick*10,-4-up*.14f,8.1f+beat*2,-kick*15);
        if(doze==0){
            Hand(white,10,-12,1);
            if(reach>.1f)Hand(wool?milk:fur,-2,-14,-1);
        }
        var s=g.Save();g.TranslateTransform(hx,hy);g.RotateTransform(kick*4+lean*9+doze*12-4*reach);
        if(lion){
            Ruff(C(0xd9813d),-1,2,21,19,14,.25f);Ruff(C(0xffbe62),0,1,20,18,16,.26f);
            Ruff(C(0xffe1a4),1,7,15,12,12,.2f);
        }else if(wool){Ruff(C(0xf5eade),-1,1,19,17,13,.2f);Ruff(white,-1,0,20,17,12,.18f);}
        Color forehead=lion?C(0xf3a34d):wool?C(0xfff5e7):fur;
        if(lop)O(forehead,0,0,18.8f,16.6f);else O(forehead,0,1,18.5f,16.3f);
        if(!wool){
            Patch(white,1,-15,5,-15,3,-3,11,2,20,6,16,14,7,16,-6,20,-16,9,-6,4,2,1,0,-13,1,-15);
            O(white,6,9,10,7.3f);
        }else{
            O(white,3,8,13,8);Ruff(white,-2,-10,14,6,9,.24f);
            Egg(white,-8,-8,4,9,45);Egg(white,6,-10,4,8,-41);
        }
        if(lop){
            var e=g.Save();g.TranslateTransform(-12,-10);g.RotateTransform(19+beat*30+kick*20+doze*36);
            Patch(shade,-3,1,-10,5,-9,28,-3,31,6,36,8,24,6,14,5,2,4,-6,-3,1);
            Patch(C(0xbc7954),-3,0,-10,8,-9,27,-4,29,4,33,8,23,4,11,3,0,2,-4,-3,0);
            Curve(C(0xd8926a),2,-3,6,-6,13,-5,21,-3,23);g.Restore(e);
        }
        if(lion){Egg(C(0xffc567),-6,-14,3,7,34);Egg(C(0xffc567),-2,-15,3,7,-26);}
        Color eye=dutch?C(0x191822):dark;
        Eye(-5,2,2.55f,eye,closed);Eye(12,1,2.17f,eye,closed);
        O(Fade(190,blush),-8,6,3,1.8f);O(Fade(185,blush),14,5,2.25f,1.6f);Smile(4,6,dark);
        g.Restore(s);
    }
    void Capy(){
        Color fur=C(0xd89756),belly=C(0xefba77),far=C(0x8c522f),paw=C(0x9d633c);
        float y=-23+doze*5;
        for(int i=-1;i<=1;i+=2){float x=i*14;Line(far,8,x,y+10,x-kick*7*i,-5);Foot(far,x-kick*7*i+1,-4,5.1f,0);}
        Patch(fur,-30,y+10,-36,y-8,-19,y-19,-3,y-17,7,y-16,16,y-12,21,y+1,26,y+16,10,y+20,-5,y+18,-20,y+18,-26,y+17,-30,y+10);
        Egg(belly,-1,y+9,17,7,-2);
        for(int i=-1;i<=1;i+=2){float x=i*16-5;float a=x+kick*8*i;
            Line(fur,10,x,y+7,a,-7);Foot(paw,a+1,-4,5.4f,7*kick*i);}
        for(int i=0;i<3;i++)Line(C(0xc28247),1.25f,-24+i*4,y-3-i,-25+i*4,y-1-i);
        var s=g.Save();g.TranslateTransform(9,-36+doze*13+lean*5+breathe);g.RotateTransform(4*kick+6*lean+doze*14-7*reach);
        O(far,9,-15,3.6f,5);
        Patch(fur,-14,11,-13,-2,-16,-15,-2,-17,13,-20,27,-10,27,2,29,13,15,17,4,17,-4,19,-15,15,-14,11);
        Egg(paw,-10,-14,4.5f,5.8f,-24);Egg(C(0x72412b),-10,-13,2,3,-24);
        Egg(C(0x995d3d),20,3,8.5f,10.9f,-24);Egg(C(0x653825),23,-1,1.3f,2.1f,-29);
        Curve(C(0x552f29),1.35f,16,5,17,7,21,8,22,6);Line(C(0x552f29),1.3f,20,4,21,7);
        Curve(dark,2,2,-3,3,-2,6,-2,7,-3);O(Fade(150,blush),3,2,3.5f,1.95f);
        if(!closed){Line(C(0xb66949),.9f,1,1,1,3);Line(C(0xb66949),.9f,3,1,3,3);}
        var fruit=g.Save();g.TranslateTransform(0,-22-Math.Max(0,up*.42f));g.RotateTransform(-8+9*kick);
        O(C(0xf98120),0,0,6.9f,6.4f);O(C(0xffab32),-1,-1,5.5f,5.3f);O(C(0xffdd88),-3,-3,1.6f,1.2f);
        Egg(C(0x527f45),3,-6,4,1.9f,-26);Line(C(0x6b5329),1.3f,0,-5,-1,-8);g.Restore(fruit);g.Restore(s);
        if(reach>.1f)Hand(paw,11,-16,1);
    }
    void Hamster(){
        Color fur=C(0xf5b254),sun=C(0xffc568),paw=C(0xefa68c),shade=C(0xd88744);
        for(int i=-1;i<=1;i+=2)Foot(paw,10*i+kick*6*i,-3,5,9*kick*i);
        O(milk,-20,-15,4,4);Bean(fur,shade,-2,-17,19+beat,15.6f);O(milk,2,-15,15,12);
        var s=g.Save();g.TranslateTransform(2,-29+doze*10+breathe+lean*6);g.RotateTransform(6*kick+lean*9-6*reach);
        for(int i=-1;i<=1;i+=2){O(shade,i*13,-13,7,7);O(C(0xffb6a4),i*13,-13,4.6f,4.6f);}
        O(sun,0,0,19,16);Egg(fur,-3,-12,4,7,33);
        Patch(milk,4,-8,8,-6,5,1,14,2,27,1,22,19,6,16,-6,18,-21,17,-20,9,-21,-1,-10,3,-6,2,2,2,1,-6,4,-8);
        O(milk,-11,8,10.3f,8);O(milk,14,7,8,7.5f);
        Eye(-6,2,3,dark,closed);Eye(12,1,2.7f,dark,closed);
        O(blush,-11,6,3.5f,2.3f);O(blush,16,5.6f,2.9f,2.1f);Smile(4,5,dark);g.Restore(s);
        if(doze==0){Egg(C(0x9d5835),6,-12+kick*2,4.6f,6,22);Egg(C(0xe8a768),5,-13+kick*2,2.4f,4,22);
            for(int i=-1;i<=1;i+=2)Egg(paw,6+i*(6+reach*7),-11+kick*2-reach*9,3.6f,3.2f,-22*i);}
    }
    void Duck(){
        Color shade=C(0xe3dcd0),wing=C(0xf0eee9),bill=C(0xffa32e),orange=C(0xe67823);
        for(int i=-1;i<=1;i+=2){var q=g.Save();g.TranslateTransform(-4+8*i,-11);g.RotateTransform(kick*38*i);
            Color c=i>0?orange:bill;Line(c,4,0,-5,0,8);Patch(c,-2,6,1,3,7,4,10,7,13,10,7,10,6,9,4,11,-4,11,-2,6);g.Restore(q);}
        var s=g.Save();g.TranslateTransform(0,-26+doze*10+kick*1.4f);g.RotateTransform(kick*4);
        Patch(white,-35,-13,-28,-11,-20,-18,-7,-15,2,-15,6,-17,6,-26,8,-27,19,-24,22,-19,23,-6,29,15,-1,17,-17,19,-30,8,-31,-3,-33,-5,-37,-11,-35,-13);
        Egg(shade,-7,10,17,6,3);O(white,-3,1,24,14.5f);
        var a=g.Save();g.TranslateTransform(-5,-1);g.RotateTransform(reach*52+beat*8);
        Patch(shade,-24,-9,-15,-11,5,-12,8,-4,14,7,-9,16,-17,6,-21,5,-20,3,-21,1,-25,0,-23,-3,-24,-9);
        Patch(wing,-24,-11,-15,-13,5,-14,8,-6,14,5,-9,14,-17,4,-21,3,-20,1,-21,-1,-25,-2,-23,-5,-24,-11);
        Curve(white,1.8f,-17,-5,-14,-7,-9,-7,-5,-6);g.Restore(a);
        g.TranslateTransform(11+lean*4,-21+doze*13+lean*7+breathe);g.RotateTransform(kick*5+lean*16+doze*22-reach*7);
        O(white,0,0,16.8f,16.6f);Egg(white,-6,-13,3.4f,8,-46);Egg(white,-2,-14,2.6f,7,-14);
        Eye(.5f,-1,2.65f,dark,closed);O(blush,-4,4,3.6f,2);
        Patch(orange,10,2,14,0,19,6,26,5,26,10,14,12,10,7,9,6,9,4,10,2);
        Patch(bill,10,1,15,-3,19,2,24,2,31,3,24,8,16,7,11,7,8,5,10,1);O(C(0xae5722),16,2,1.4f,1);
        g.Restore(s);
    }
    void Sausage(float t){
        Color coat=C(0xb76032),shade=C(0x824026),ear=C(0x623227),tan=C(0xf4b46b);
        float y=-21+doze*6,run=beat*(float)Math.Cos(t),tail=(float)Math.Sin(t*2)*6+kick*6;
        // A continuous back between the two pairs of short legs.
        Curve(coat,5,-53,y-4,-72,y-4,-76,y-12,-83,y-22+tail);
        Curve(shade,3.6f,-79,y-16+tail*.5f,-80,y-18+tail,-82,y-21+tail,-83,y-22+tail);
        for(int pass=0;pass<2;pass++){
            if(pass==1){
                Patch(coat,-51,y-14, -18,y-11,16,y-17,43,y-15, 65,y-14,62,y+14,43,y+14,
                    10,y+14,-19,y+11,-51,y+14, -71,y+14,-71,y-14,-51,y-14);
                Curve(C(0xe2904b),3.5f,-50,y+10,-22,y+8,14,y+11,43,y+9);
                Curve(C(0xce7740),2.6f,-41,y-9,-35,y-10,-27,y-9,-19,y-9);
            }
            for(int j=-1;j<=1;j+=2){
                float q=j*(pass==0?-1:1),baseX=j*46-4+(pass==0?3:-3);
                float wave=j>0&&pass==1?reach:0;
                float x=baseX+kick*q*8+wave*15,by=-4-Math.Max(0,q*run)*5-wave*16;
                Color c=pass==1?coat:shade;
                Line(c,10,baseX,y+3,x,by-1);Egg(pass==0?shade:tan,x+1.6f,by,6.2f,3.7f,kick*8*q);
            }
        }
        float head= -37+doze*19+lean*9+breathe+run*1.2f-reach*3;
        Line(coat,23,41,y,49,head+2);
        if(doze==0){Line(C(0x08887e),6.5f,36,head+11,52,head+17);O(C(0xffcd56),51,head+20,3,3);}
        var save=g.Save();g.TranslateTransform(51,head);g.RotateTransform(lean*16+doze*13+kick*4-reach*10);
        Egg(ear,10,0,8.5f,15,-19);
        O(coat,0,0,18.5f,16.4f);
        O(tan,15,5,14.6f,7.5f);
        if(doze==0){Egg(C(0xf27974),17,13,3.2f,4.3f,-10);Curve(dark,1.4f,10,8,14,11,20,10,24,8);}
        O(dark,28,1.3f,5.65f,4.7f);O(C(0xa7816f),29,-.45f,1.65f,1.05f);
        Eye(5,-1.6f,2.85f,dark,closed);Egg(tan,5,-8,3.5f,1.6f,-11);
        O(C(0xe5886a),2,4,3.3f,1.85f);
        var e=g.Save();g.TranslateTransform(-10,-10);g.RotateTransform(10+beat*38+kick*19+doze*47);
        Patch(ear,-6,0,-11,6,-11,23,-4,28,3,34,11,28,9,18,7,4,2,-6,-6,0);
        Curve(C(0x824631),2.4f,-4,4,-7,10,-6,17,-4,20);
        g.Restore(e);g.Restore(save);
    }
    public void Paint(Act action,int frame){
        act=action;float t=frame*(float)Math.PI/6;
        doze=action==Act.Sleep?1:0;closed=doze>0||action==Act.Idle&&frame==9;
        beat=act==Act.Go?1:0;kick=beat*(float)Math.Sin(t);
        float p=(float)Math.Sin(frame*Math.PI/11);
        reach=(act==Act.Left||act==Act.Right||act==Act.Cheer)?p:0;
        lean=act==Act.Pull?1:0;joy=reach>.56f;
        up=beat*(1-(float)Math.Cos(t))*(id<4?4.5f:id==5?2.6f:1.75f)+reach*(act==Act.Cheer?12:4.5f);
        breathe=(float)Math.Sin(t)*(act==Act.Idle||doze>0?1.25f:.45f);
        if(id==Animal.Dog&&doze>0){O(C(0xe5a455),0,0,88,8);O(C(0xffce6e),0,-2,87,7);}
        else if(doze>0){O(C(0xe5a455),0,0,40,7);O(C(0xffcc65),0,-2,39,7);O(C(0xffdf8e),0,-2,34,5);}
        else O(Fade(41,C(0x54423d)),0,0,(id==Animal.Dog?65:id==5?17:24)-up*.3f,3);
        var save=g.Save();g.TranslateTransform(0,-up-doze*3);
        if(id==Animal.Dog&&act==Act.Roll){g.TranslateTransform(0,-36);g.RotateTransform(30*frame);g.ScaleTransform(.53f,.53f);g.TranslateTransform(0,24);}
        else if(act==Act.Roll){g.TranslateTransform(0,-33);g.RotateTransform(30*frame);g.ScaleTransform(.78f,.78f);g.TranslateTransform(0,33);}
        if(doze>0)g.ScaleTransform(1.08f,.86f);
        if(id<4)Rabbit();else if(id==4)Capy();else if(id==5)Hamster();else if(id==6)Duck();else Sausage(t);
        g.Restore(save);
        if(reach>.05f){float d=id==Animal.Dog?1.99f:act==Act.Right?-1:1;
            Star(d*36,-40-up,7*reach,C(0xffaf27));Star(d*41,-29-up,3.5f*reach,C(0xffca48));}
        if(doze>0){for(int i=0;i<2;i++){float x=(id==Animal.Dog?55:19)+i*7,y=-38-i*10+breathe,w=4.1f+i*2;
            Line(dark,1.65f,x,y,x+w,y);Line(dark,1.65f,x+w,y,x,y+w);Line(dark,1.65f,x,y+w,x+w,y+w);}}
    }
}
internal static class FlatFrames {
    public static Bitmap Render(int id,Act act,int frame,int face,float size){
        int w=(int)Math.Ceiling(Sprites.WidthOf(id)*size),h=(int)Math.Ceiling(Sprites.HeightOf(id)*size);
        var b=new Bitmap(w,h,PixelFormat.Format32bppPArgb);
        using(var hi=new Bitmap(2*w,2*h,PixelFormat.Format32bppPArgb)){
            using(var g=Graphics.FromImage(hi)){
                g.TranslateTransform(w,2*Sprites.Y*size);g.ScaleTransform(face*2*size,2*size);new FlatAnimal(g,id).Paint(act,Math.Min(11,frame*12/16));
            }
            using(var g=Graphics.FromImage(b)){
                g.InterpolationMode=InterpolationMode.HighQualityBilinear;g.PixelOffsetMode=PixelOffsetMode.Half;
                g.DrawImage(hi,new Rectangle(0,0,w,h));
            }
        }
        Shadow(b,Math.Max(1,(int)Math.Round(size)));return b;
    }
    static void Shadow(Bitmap b,int radius){
        int w=b.Width,h=b.Height;
        var data=b.LockBits(new Rectangle(0,0,w,h),ImageLockMode.ReadWrite,PixelFormat.Format32bppPArgb);
        byte[] pix=new byte[w*h*4];System.Runtime.InteropServices.Marshal.Copy(data.Scan0,pix,0,pix.Length);
        int[] row=new int[w*h];int n=2*radius+1;
        for(int y=0;y<h;y++){
            int sum=0;for(int i=y*w+radius;i<(y+1)*w-radius;i++){
                sum+=pix[(i+radius)*4+3];row[i]=sum;sum-=pix[(i-radius)*4+3];
            }
        }
        for(int x=0;x<w;x++){
            int sum=0;for(int i=radius*w+x;i<(h-radius-1)*w;i+=w){
                sum+=row[i+radius*w];int j=(i+w)*4;
                int alpha=sum*(255-pix[j+3])/(n*n*595);
                pix[j]+=(byte)(alpha*.25f);pix[j+1]+=(byte)(alpha*.21f);pix[j+2]+=(byte)(alpha*.19f);pix[j+3]+=(byte)alpha;
                sum-=row[i-radius*w];
            }
        }
        System.Runtime.InteropServices.Marshal.Copy(pix,0,data.Scan0,pix.Length);b.UnlockBits(data);
    }
}
}
