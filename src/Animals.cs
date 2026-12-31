using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Collections.Generic;
namespace Parade {
internal enum Act { Idle, Go, Left, Right, Cheer, Roll, Sleep, Pull }
internal sealed class Animal {
    public static readonly string[] Names={"狮子兔","安哥拉兔","道奇兔","垂耳兔","卡皮巴拉","小仓鼠","白鸭","腊肠狗"};
    public const int Dog=7;
    public static readonly float[] Width={72,74,70,72,82,56,78,180};
    const int black=0x251c27,white=0xfffaf2,milk=0xffeddb,rose=0xffa29b,mouth=0x522d32;
    const float pi=(float)Math.PI;
    readonly Studio s;
    int id;bool sleep,blink,cheer,close;float cycle,swing,hop,lean,wave,puff,reach,step,side,look,twist,turn;Act act;
    public Animal(Studio studio){s=studio;}
    public static Bitmap Preview(int type,float scale,int yaw=0){
        return new Animal(new Studio()).Render(type,Act.Idle,2,yaw,0,scale);
    }
    static float Sin(float a){return (float)Math.Sin(a);}
    static float Cos(float a){return (float)Math.Cos(a);}
    void B(Pose p,int col,float x,float y,float z,float a,float b,float c){s.Ball(p,col,x,y,z,a,b,c);}
    void E(Pose p,int col,float a,float b,float c,int mask=0){s.Oval(p,col,a,b,c,mask);}
    void Rod(Pose p,int col,float x,float y,float z,float u,float v,float f,float rad){s.Link(p,col,x,y,z,u,v,f,rad);}
    void Eyes(Pose h,float gap,float y,float z,float size,bool squint){
        for(int j=-1;j<=1;j+=2){
            var p=h.Move(j*gap,y,z).Yaw(j*.49f);
            if(blink||squint||close){
                float k=close?1.1f:-1;
                Rod(p,mouth,-size,k*.38f,0,0,-k*.45f,.29f,.8f);Rod(p,mouth,0,-k*.45f,.29f,size,k*.38f,0,.8f);
            }else B(p,black,0,0,0,size*.92f,size*1.12f,size*.56f);
        }
    }
    void Face(Pose h,float eyeZ,bool hamster){
        Eyes(h,9.1f,.1f,eyeZ,hamster?3.45f:3.15f,false);
        for(int j=-1;j<=1;j+=2){
            B(h,hamster?0xfff1db:white,3.65f*j,-5.2f,15,5.5f,4.4f,3.45f);
            var p=h.Move(j*12.2f,-4.6f,hamster?12.7f:12.3f).Yaw(j*.76f).Tilt(.29f);
            E(p,rose,3.3f,1.85f,1.05f);
            Rod(h,mouth,0,-5,18,1.6f*j,-6.8f,18.4f,.63f);
            Rod(h,mouth,1.6f*j,-6.8f,18.4f,3.1f*j,-6.3f,18.39f,.55f);
        }
        B(h,0xbb5d56,0,-4,18.25f,2.3f,1.65f,1.52f);B(h,0xffb6a2,-.6f,-3.5f,19.46f,.82f,.47f,.46f);
    }
    void Bunny(Pose body){
        bool lion=id==0,wool=id==1,dutch=id==2,lop=id==3;
        int fur=lion?0xf4a44e:wool?0xfff7e9:dutch?0x42404f:0xd8915e;
        int tip=dutch?0xfff9ed:wool?white:lion?0xffc574:0xefaf7a;
        float rest=sleep?1:0,high=cheer?reach:0;
        float lift=18-rest*3+puff*.3f;
        var rump=body.Move(0,lift,-5).Tilt(-.15f+lean*.4f);
        E(rump,fur,18+woolF(),17.2f-3*rest,22.1f+3.6f*wave,dutch?3:0);
        B(body,white,0,17-rest*2,8,14.3f,15.8f-rest*4,11);
        if(wool){for(int j=0;j<12;j++)B(rump,white,16*Cos(j*pi/6),-2+Sin(j*2),17*Sin(j*pi/6),6.7f,9,7);}
        B(body,white,0,20+2*swing,-27-2*wave,6.9f,6.8f,6.5f);
        for(int j=-1;j<=1;j+=2){
            float k=swing+j*step*.19f;
            var thigh=body.Move(j*12,12-2*rest,-9-2*k).Tilt(-.45f*k);
            E(thigh,fur,8.8f,10.7f,11.2f);
            float end=-7-11*k-4*wave;
            if(sleep)end=-9;
            Rod(body,fur,j*12,12,-12,j*12,6,end,5.4f);
            var foot=body.Move(j*12,4.2f+step*2.7f+1.4f*k,end+1).Tilt(.44f*k);
            E(foot,tip,5.5f,4.2f,9.1f);
            float h=(act==Act.Cheer||act==Act.Left&&j<0||act==Act.Right&&j>0)?reach:0;
            float ey=5.1f+h*23+2.6f*step-j*swing*1.7f,ez=12+8*k+7*wave+h*8+lean*6;
            if(sleep){ey=4.7f;ez=17;}
            Rod(body,white,j*8,17,9,j*(9+h*6),ey,ez,4.6f);
            var front=body.Move(j*(9+h*6),ey,ez+1).Tilt(-h*.5f);
            E(front,white,4.7f,4.6f,6.4f);
            if(h>.2f)B(front,rose,0,0,6.1f,2.15f,1.85f,.45f);
        }
        float headH=37+high*4-17*rest-lean*9+puff;
        var head=body.Move(0,headH,10+lean*7+rest*3+2*wave).Yaw(look).Tilt(-.105f+.09f*swing+lean*.24f+.25f*rest-.2f*reach).Roll(twist+.08f*swing+rest*.17f);
        if(lion||wool){
            int n=lion?13:12;
            E(head.Move(0,0,-2),wool?white:0xffb347,23.6f,21.3f,16.2f);
            for(int j=0;j<n;j++){
                float t=j*2*pi/n,rad=lion?17:16.7f;
                var tuft=head.Move(rad*Cos(t),rad*.92f*Sin(t),-1+2*Cos(t*4)).Roll(t+.32f);
                E(tuft,wool?white:0xffb347,lion?9.3f:8.2f,7,12);
            }
        }
        for(int j=-1;j<=1;j+=2){
            if(lop){
                var ear=head.Move(15*j,10,1).Roll(.22f*j+.07f*swing).Tilt(.12f+.5f*step+.44f*wave+.22f*swing);
                B(ear,0xbb7048,0,-12,0,6.3f,16.7f,8.5f);B(ear,0xbb7048,0,-19,0,7.4f,12.1f,8.7f);
            }else{
                float angle=-.11f-.42f*step-.32f*wave-.13f*swing-.95f*rest+.11f*reach;
                var ear=head.Move(j*8,10,-3).Roll(-j*(.19f+.04f*j*swing+rest*.38f)).Tilt(angle+j*.065f);
                float len=lion?13.4f:wool?12.4f:14.4f;
                B(ear,fur,0,len-1,0,6.5f,len+3.5f,4.7f);B(ear,dutch?0xe98c98:0xffafa4,0,len+.7f,2.6f,4.13f,len-.55f,2.6f);
            }
        }
        E(head,wool?0xfff6e9:fur,20.2f,17.4f,16.8f,wool?0:1);
        if(wool){for(int i=-2;i<=2;i++)B(head,white,i*6.2f,13-i*i*.6f,8.8f,6.9f,5.1f+Cos(i*2),5.5f);}
        if(lion){for(int i=-1;i<=1;i++){var curl=head.Move(i*5.7f,16,7).Roll(i*.44f-.19f);E(curl,0xffcf6b,4.4f,6.4f,6);}}
        Face(head,14.9f,false);
    }
    float woolF(){return id==1?3:0;}
    void Capy(Pose body){
        const int fur=0xd89150,feet=0x955536;float rest=sleep?1:0;
        E(body.Move(0,22-rest*5,-4).Tilt(.08f),fur,18.7f,17.8f-2*rest,26.5f);
        B(body,0xe4a96a,0,16-rest*3,1,15.5f,11,20);
        for(int j=-1;j<=1;j+=2)for(int i=-1;i<=1;i+=2){
            float k=swing*i*j,z=i*15-3,ex=z+7*k;
            float y=5+Math.Max(0,step*i*j*Sin(cycle+pi*.5f))*5;
            if(i==1&&(act==Act.Cheer||act==Act.Left&&j<0||act==Act.Right&&j>0)){ex+=reach*12;y+=reach*16;}
            Rod(body,fur,11*j,18,z,11*j,y,ex,5.7f);B(body,feet,11*j,y-1.5f,ex+1.4f,5.4f,4,6.4f);
        }
        var h=body.Move(0,35-rest*13-lean*8+puff,15+2*lean).Yaw(look*.85f).Tilt(.1f*step+lean*.25f-.16f*reach+rest*.21f).Roll(twist+.045f*swing);
        B(h,0xe5a35f,0,0,0,16.1f,16.8f,17.6f);
        B(h,0xe4a05d,0,-3,7.4f,15.3f,13,14.9f);
        B(h,0x9d5c3c,0,-4.3f,17.6f,12,9.2f,8.6f);
        for(int j=-1;j<=1;j+=2){
            B(h,0x895237,j*10.7f,12,-5,4.35f,5.8f,4.4f);B(h,0x683928,j*10.8f,13,-1.9f,2.3f,3.3f,1.5f);
            var p=h.Move(j*11.7f,3,11.6f).Yaw(j*.82f);
            Rod(p,0x4f2b22,-2.3f,.1f,1.44f,2.3f,.42f,1.44f,1.08f);B(p,0xef9279,1*j,-4,1.7f,3.2f,1.8f,1.22f);
            E(h.Move(j*4,-1.4f,25.2f).Roll(.46f*j),0x603327,1.05f,1.67f,.65f);
            Rod(h,0x592d22,0,-7,26,j*3.4f,-6.5f,25.68f,.65f);
        }
        var fruit=h.Move(-1,21.6f+hop*.21f,1).Roll(-.09f+swing*.15f);
        E(fruit,0xff8613,7.8f,6.7f,7.4f);B(fruit,0x906126,0,6.6f,0,.95f,2,.94f);
        E(fruit.Move(3.5f,7.6f,0).Roll(.37f),0x60973a,4.6f,1.67f,2.4f);
    }
    void Hamster(Pose body){
        float rest=sleep?1:0;
        B(body,white,0,14,-17,5,4.6f,4);
        E(body.Move(0,17-rest*2,-2),0xe9983f,17.6f,15,17,3);
        for(int j=-1;j<=1;j+=2)B(body,0xf9a183,j*9,3.35f+2.15f*step,2+8*swing*j,5.43f,3.3f,7.4f);
        var head=body.Move(0,31-14*rest-lean*6+puff,3+rest*3).Yaw(look).Tilt(-.1f+lean*.23f+rest*.3f).Roll(.11f*swing+twist+rest*.17f);
        for(int j=-1;j<=1;j+=2){B(head,0xce7133,j*14.7f,11.9f,-3,7,7,5);B(head,0xff9c93,j*15,12,0,4.5f,5,3);}
        E(head,0xffb544,21.2f,17,17.3f,2);
        for(int j=-1;j<=1;j+=2){B(head,0xffedd1,j*12,-6,6,10,9,8.1f);}
        Face(head,15.63f,true);
        if(!sleep){
            var nut=body.Move(0,11+step*1.6f,15).Roll(-.22f);E(nut,0xa6582b,5.4f,7,4.5f);
            B(nut,0xdeb275,0,0,3.8f,2,5.4f,1.3f);
            for(int j=-1;j<=1;j+=2){
                float a=j*(6.6f+reach*11),y=11+reach*12;
                Rod(body,0xffbc68,j*12,15,8,a,y,15,3.7f);B(body,0xffaa8b,a,y,16,4,3.8f,4.4f);
            }
        }
    }
    void Duck(Pose body){
        float rest=sleep?1:0;
        for(int j=-1;j<=1;j+=2){
            float z=j*8*swing-3,y=3+step*Math.Max(0,j*Cos(cycle))*6;
            Rod(body,0xee7516,8*j,15,-3,9*j,y,z,2.67f);
            if(!sleep){var foot=body.Move(9*j,y,z).Yaw(j*.17f).Tilt(j*swing*.3f);
                B(foot,0xff8a19,0,0,3,6.7f,2.16f,8.4f);for(int n=-1;n<=1;n++)B(foot,0xff9220,n*4.2f,.03f,9,3.4f,1.78f,4.45f);}
        }
        var torso=body.Move(0,23-5*rest,-4).Roll(.123f*swing);
        E(torso,white,17.7f,15.8f,23.4f);
        E(torso.Move(0,6,-18).Tilt(.95f),white,9.8f,5.6f,13.5f);
        for(int j=-1;j<=1;j+=2){
            float angle=.24f+step*.14f+reach*1.25f;
            var wing=torso.Move(14*j,3,3).Roll(-angle*j).Tilt(-.04f);
            E(wing.Move(2*j,-1,-6).Tilt(.22f),0xfaf4ea,5.7f,10.8f,15.6f);
            for(int n=0;n<3;n++)E(wing.Move(3*j,n*3-4,-16+n*.9f).Tilt(.18f),0xfffbf2,3.4f,3.9f,8.1f);
        }
        B(torso,white,0,11,14,12.7f,16,12);
        var h=torso.Move(0,23-13*rest+puff-lean*10,16+3*lean).Yaw(look).Roll(twist+.055f*swing).Tilt(-.14f+lean*.4f+rest*.45f-.19f*reach);
        E(h,white,16.4f,16.65f,16.57f);
        E(h.Move(-3,14,-3).Tilt(-.8f),white,3.5f,7.6f,3);E(h.Move(1,14,-3).Tilt(-.57f),white,3,6,2.7f);
        Eyes(h,10.3f,1.3f,12.56f,2.88f,false);
        for(int j=-1;j<=1;j+=2)E(h.Move(j*12.3f,-3.4f,10.1f).Yaw(.86f*j),0xffac99,3.5f,1.81f,1.29f);
        B(h,0xe17215,0,-5.8f-reach*2,18,9.2f,2.6f,9.4f);
        B(h,0xffa61a,0,-3.5f,18.8f,10.4f,3.4f,10.2f);
        for(int j=-1;j<=1;j+=2)B(h,0xc66716,3.8f*j,-.68f,21,.94f,.58f,1.28f);
    }
    void Dachshund(Pose body){
        const int coat=0xb95f30,leather=0x673326,tan=0xf2a95c;
        float rest=sleep?1:0,heel=step*Cos(cycle),height=21-6*rest;
        // Keep the legs planted under the two ends while the long torso flexes.
        float tilt=1.85f*heel;
        s.Tube(body,coat,new V(0,height-tilt+puff*.4f,-50),new V(0,height+tilt+puff*.4f,43),13.2f);
        for(int end=-1;end<=1;end+=2)for(int j=-1;j<=1;j+=2){
            float stride=swing*j*end,az=45*end-4;
            float lift=end>0&&(cheer||act==Act.Left&&j<0||act==Act.Right&&j>0)?reach:0;
            float y=4.6f+Math.Max(0,heel*j*end)*5.4f+lift*16,z=az+stride*8+lift*14;
            Rod(body,coat,8*j,height-2,az,8*j,y,z,5.2f);
            E(body.Move(8*j,y,z+1.6f).Tilt(.24f*stride),tan,5.15f,4.05f,6.35f);
        }
        float wag=Sin(cycle*2)*(.6f+.4f*step);
        V prev=new V(0,height+2,-57);
        for(int j=1;j<=8;j++){
            float f=j/8f;
            V v=new V(wag*16*f*f,height+2+20*f*f+4*wag*f,-57-26*f+5*f*f);
            s.Tube(body,j>6?leather:coat,prev,v,3.1f-1.25f*f);prev=v;
        }
        float headY=37-18*rest-lean*8+puff+heel+3*reach;
        float headZ=51+4*lean+2*rest;
        Rod(body,coat,0,height,41,0,headY,headZ,12.6f);
        if(!sleep){
            var collar=body.Move(0,headY-10,46).Tilt(.42f);
            E(collar,0x0a9e8a,14.2f,4.6f,14.1f);
            B(collar,0xffcc36,0,-3,14,3.3f,3.65f,1.7f);
        }
        var head=body.Move(0,headY,headZ).Yaw(look*1.2f-.22f*Sin(turn)).Tilt(-.09f+lean*.34f+rest*.2f+.05f*swing-.15f*reach).Roll(twist+.065f*heel);
        E(head,coat,17.7f,16.7f,16.2f);
        for(int j=-1;j<=1;j+=2){
            var ear=head.Move(j*13.3f,9,-3).Roll(.26f*j).Tilt(.16f+step*.54f+.34f*swing+.5f*rest);
            E(ear.Move(0,-9,0),leather,5.9f,14.45f,8.9f);
            E(ear.Move(0,-16,0),leather,6.35f,9.4f,9.5f);
            E(head.Move(9.8f*j,6.9f,11.4f).Yaw(.62f*j).Roll(.24f*j),tan,3.74f,1.91f,1.45f);
        }
        Eyes(head,9.2f,.7f,14.1f,3.04f,false);
        E(head.Move(0,-6,16.9f),tan,10.75f,7.3f,13.4f);
        B(head,black,0,-1.5f,28,6.2f,4.7f,4.4f);
        if(!sleep){
            B(head,mouth,0,-10,23,6.1f,2.4f,4.8f);
            E(head.Move(0,-13.7f,25.4f).Tilt(.25f+.15f*swing),0xf5797b,3.9f,4.8f+step*1.8f,1.98f);
        }
    }
    public Bitmap Render(int type,Act motion,int frame,int angle,int lead,float scale){
        id=type;act=motion;turn=angle*pi/16;cycle=frame*pi/8;
        step=act==Act.Go?1:0;swing=step*Sin(cycle);wave=step*(.5f-.5f*Cos(cycle));
        lean=act==Act.Pull?1:0;sleep=act==Act.Sleep;cheer=act==Act.Cheer;
        reach=act==Act.Left||act==Act.Right||cheer?Sin(frame*pi/15):0;
        hop=(id<4?8.1f*wave:(id==6?3.6f:2.8f)*swing*swing)+reach*(cheer?9:3.8f);
        puff=act==Act.Idle||sleep?1.05f*Sin(cycle):0;
        blink=sleep||act==Act.Idle&&frame==13;close=reach>.62f;
        side=act==Act.Right?1:-1;look=lead*.147f+side*reach*.23f+(act==Act.Idle?.1f*Sin(cycle):0)-.115f*Sin(turn);
        twist=-.04f*lead+.18f*reach*side;
        s.Begin(scale,id);
        var root=Pose.View().Move(0,hop+1.5f,0).Yaw(turn);
        if(act==Act.Roll&&id==Dog)root=root.Move(0,27,0).Roll(cycle).Move(0,-19,0);
        else if(act==Act.Roll)root=root.Move(0,32,0).Tilt(2*cycle*.5f).Move(0,-30,0);
        if(id<4)Bunny(root);else if(id==4)Capy(root);else if(id==5)Hamster(root);else if(id==6)Duck(root);else Dachshund(root);
        Bitmap b=s.Finish(id,hop,sleep,turn);
        if(sleep||reach>.1f){using(Graphics g=Graphics.FromImage(b)){
            g.TranslateTransform(.5f*b.Width,Sprites.Y*scale);g.ScaleTransform(scale,scale);var pen=new Ink(g);
            if(sleep){for(int i=0;i<2;i++){float x=(id==Dog?54*Sin(turn):23)+i*8,y=-42-i*11+puff,r=4+2*i;
                pen.Line(Ink.C(0x696181),2,x,y,x+r,y);pen.Line(Ink.C(0x696181),2,x+r,y,x,y+r);pen.Line(Ink.C(0x696181),2,x,y+r,x+r,y+r);}}
            else if(id==Dog){pen.Star(70*Sin(turn),-51-hop,7*reach,Ink.C(0xffad19));pen.Star(79*Sin(turn),-43-hop,4*reach,Ink.C(0xffcf48));}
            else {pen.Star(35*side,-43-hop,8*reach,Ink.C(0xffad19));pen.Star(42*side,-28-hop,4*reach,Ink.C(0xffce36));}
        }}
        return b;
    }
}
internal sealed class Sprites:IDisposable {
    public const int W=116,H=128,Y=107;
    public static int WidthOf(int id){return id==Animal.Dog?208:W;}
    public static int HeightOf(int id){return id==Animal.Dog?148:H;}
    bool flat;long used;
    readonly Animal dogModel=new Animal(new Studio());
    readonly Animal model=new Animal(new Studio());float size;
    readonly Dictionary<int,Bitmap> cache=new Dictionary<int,Bitmap>();
    readonly Queue<int> fifo=new Queue<int>();
    public void Set(float k,bool flatStyle=false){if(k==size&&flatStyle==flat)return;Dispose();size=k;flat=flatStyle;}
    public Bitmap Get(int id,Act act,int frame,int yaw,int lead=0,int effect=0){
        if(flat){yaw=yaw<0?-1:1;lead=0;}
        if(act!=Act.Left&&act!=Act.Right&&act!=Act.Cheer)effect=0;
        int key=((((id*8+(int)act)*16+frame)*32+(yaw&31))*7+lead+3)*Bonds.Effects.Length+effect;
        Bitmap b;if(cache.TryGetValue(key,out b))return b;
        b=flat?FlatFrames.Render(id,act,frame,yaw,size):(id==Animal.Dog?dogModel:model).Render(id,act,frame,yaw,lead,size);
        if(effect!=0)Flourish.Add(b,id,frame,yaw,size,effect,flat);
        used+=4L*b.Width*b.Height;
        while(cache.Count>0&&(cache.Count>=1150||used>33554432)){int old=fifo.Dequeue();var bmp=cache[old];used-=4L*bmp.Width*bmp.Height;bmp.Dispose();cache.Remove(old);}
        cache.Add(key,b);fifo.Enqueue(key);return b;
    }
    public void Dispose(){foreach(Bitmap image in cache.Values)image.Dispose();cache.Clear();fifo.Clear();used=0;}
}
}
