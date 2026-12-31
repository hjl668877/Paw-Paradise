using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Parade {
// Draw only on the cached interaction poses. No overlay or extra timer is needed.
internal sealed class Flourish:Ink {
    public Flourish(Graphics g):base(g){}
    public void Mark(int kind,float x,float y,float size,bool dim=false){
        var old=g.Save();g.TranslateTransform(x,y);g.ScaleTransform(size/24,size/24);
        Color pink=dim?C(0xb2b9b4):C(0xf47883),gold=dim?C(0xb3bcb5):C(0xf8ae31);
        if(kind==0){Star(-3,1,11,gold);Star(7,-6,5,dim?gold:C(0xffce56));}
        if(kind==1){
            Shape(pink,Color.Empty,0,0,10,-21,-4,-6,-15,0,-6,6,-15,21,-4,0,10);
            Curve(Fade(210,Color.White),1.6f,-7,-3,-7,-5,-5,-6,-4,-6);
        }
        if(kind==2){
            for(int j=0;j<6;j++){
                g.RotateTransform(60);Oval(dim?C(0xd5dcd6):C(0xfffbeb),0,-6.5f,3.85f,5.1f,dim?C(0xb7bdb6):C(0xd7b56c),.8f);
            }Oval(gold,0,0,4.8f,4.8f);
        }
        if(kind==3){
            using(var shape=new GraphicsPath()){
                shape.AddPolygon(new[]{new PointF(-10,-5),new PointF(-5,0),new PointF(0,-8),new PointF(5,0),new PointF(10,-5),new PointF(8,7),new PointF(-8,7)});
                Fill(shape,gold,dim?gold:C(0xe68d1b),1);
            }
            for(int j=-1;j<=1;j++)Oval(gold,j*10,j==0?-8:-5,2,2);
            Line(dim?C(0xb3bcb5):C(0xffdc76),2.4f,-7,7,7,7);Oval(pink,0,2,1.8f,1.8f);
        }
        if(kind==4){
            int[] hues={0xed7885,0xfeb642,0x7ec881,0x76abd9};
            for(int j=0;j<hues.Length;j++){
                float r=11-j*2.55f;using(var p=PenOf(dim?C(0xb2bdb5):C(hues[j]),2.8f))g.DrawArc(p,-r,4-r,r*2,r*2,180,180);
            }
            for(int j=-1;j<=1;j++)Oval(C(0xfffefa),7.5f*j,5,4.7f,2.9f);
        }
        g.Restore(old);
    }
    public static void Add(Bitmap image,int id,int frame,int yaw,float scale,int kind,bool flat){
        float q=frame/15f,k=(float)Math.Sin(q*Math.PI);if(k<.025f)return;
        using(var g=Graphics.FromImage(image)){
            var art=new Flourish(g);g.TranslateTransform(image.Width*.5f,Sprites.Y*scale);g.ScaleTransform(scale,scale);
            float center=id==Animal.Dog?(flat?50*Math.Sign(yaw):50*(float)Math.Sin(yaw*Math.PI/16)):0;
            float top=id==Animal.Dog?-65:id<4&&id!=3?-81:-70;
            float x=center+(id<4&&id!=3?27:19)*(yaw<0?-1:1);
            art.Mark(kind,x,top-12*q,20*(float)Math.Sqrt(k));
            art.Star(x-11,top+4-6*q,k*4,C(0xffce63));
        }
    }
}
internal sealed partial class Dashboard {
    internal void BookHeader(int pet){
        var p=o.bonds;bool issue=p.SaveError;
        Round(issue?C(0xffe7d4):hover==37?C(0xffddcf):C(0xffede3),424,245,198,30,11);
        new Flourish(g).Mark(1,443,260,15);
        Text(issue?"存档失败，请检查磁盘":"陪伴手册   ·   队长 Lv."+p.Level(pet),525,260,12,C(0x984d39),true,true);
        Line(C(0x984d39),1.5f,607,256,611,260);Line(C(0x984d39),1.5f,611,260,607,264);
    }
    void Garden(int pet,float time,bool paused,float cheer,int kind){
        var cut=g.Save();using(var box=Box(24,125,240,214,19))g.SetClip(box,CombineMode.Intersect);
        using(var grad=new LinearGradientBrush(new Rectangle(24,125,241,215),C(0xfbf0ce),C(0xfff5df),88f))g.FillRectangle(grad,24,125,240,214);
        Oval(C(0xffdc83),211,167,21,21);Oval(C(0xffedab),211,167,15,15);
        var cloud=C(0xfffbef);Oval(cloud,68,176,19,14);Oval(cloud,88,181,10,9);Round(cloud,42,177,63,14,7);
        Oval(C(0xc9e2b4),201,342,133,77);Oval(C(0xb3d8ad),51,350,117,78);Oval(C(0xe0edbc),132,349,177,57);
        var art=new Flourish(g);
        for(int a=0;a<5;a++){float x=a<2?46+19*a:171+16*a;float y=316-(a%2)*9;Line(C(0x87b981),1.45f,x,y,x,y+8);art.Mark(2,x,y,11+a%3);}
        float scale=pet==Animal.Dog?1.21f:pet==5?2.06f:pet==4?1.98f:pet==3?1.88f:1.68f;
        int yaw=pet==Animal.Dog?7:3+(int)Math.Round(Math.Sin(time*1.7f));
        bool playing=cheer>=0&&cheer<.75f;
        Act act=playing?Act.Cheer:paused&&o.ids.Contains(pet)?Act.Sleep:Act.Idle;
        int frame=playing?Math.Min(15,(int)(cheer/.75f*16)):(int)(time*5)%16;
        DrawModel(display.Get(pet,act,frame,yaw,0,kind),144,299,scale);
        g.Restore(cut);
    }
    public void Album(int pet,bool paused,int over,int focus,float time,float cheer,int effectPreview){
        hover=over;display.Set(2.78f,o.flat);var b=o.bonds;long lv=b.Level(pet);var art=new Flourish(g);
        bool on=o.ids.Contains(pet);bool solo=on&&o.ids.Count==1;
        g.Clear(paper);Round(hover==38?mint:soft,24,20,99,35,12);
        Line(green,1.9f,45,32,39,37);Line(green,1.9f,39,37,45,42);Text("返回设置",80,37,13,green,true,true);
        Text("陪伴手册",372,36,21,ink,true,true);
        Text(b.SaveError?"未能保存进度":paused?"计时已暂停":b.Away?"离开中": "陪伴中  ·  "+o.ids.Count+" 只",599,37,12,b.SaveError?C(0xbe512c):green,true,true);
        if(hover==1)Round(soft,686,19,34,34,10);Line(muted,2,697,30,709,42);Line(muted,2,709,30,697,42);
        Line(line,1,24,71,720,71);
        Text("我的伙伴",24,99,16,ink,true);Text("点击伙伴预览特效",111,100,12,muted);
        long badges=b.Badges(pet);
        Round(C(0xfff2d7),293,82,417,34,12);
        int[] hues={0xe39835,0x55a477,0x59a4da,0xe1776b,0x765eb0,0x869bc3,0xbf7327,0xd870a1,0x809f39,0x278f9d};
        Color medal=badges==0?C(0xcdbaa3):C(hues[(int)((badges-1)%hues.Length)]);
        Line(medal,5,311,103,308,109);Line(medal,5,315,103,318,109);
        Oval(medal,313,97,9,9,C(0xffd576),1.3f);Star(313,97,6,paper);
        Text(badges==0?"陪伴纪念章":Bonds.MedalName(badges)+"纪念章  #"+badges,334,99,13,C(0x88522b),true);
        Text("Lv."+((badges+1)*5)+" 解锁「"+Bonds.MedalName(badges+1)+"」  ·  等级无上限",589,99,12,C(0x956539),false,true);
        Garden(pet,time,paused,cheer,effectPreview<0?b.Effect(pet):effectPreview);
        Text(Animal.Names[pet],293,150,23,ink,true);
        Round(C(0xffedda),412,135,134,29,11);
        Text("Lv."+lv+"   "+b.Title(pet),479,149,13,C(0x99502b),true,true);
        Text(on?(paused?"已暂停":b.Away?"暂离中":"正在跟随"):"休息中",662,150,13,on&&!paused?green:muted,true,true);
        art.Mark(1,302,190,18);Text("本级陪伴值  "+b.Points(pet)+" / "+Bonds.Cost(lv),318,190,14,ink,true);
        Text("累计  "+Bonds.Duration(b.Milliseconds(pet)),618,190,12.5f,muted,false,true);
        Round(C(0xf0e9df),293,209,416,11,5.5f);float fill=416*b.Progress(pet);
        if(fill>0)Round(C(0xed9175),293,209,Math.Max(2,fill),11,Math.Min(5.5f,Math.Max(2,fill)*.5f));
        Text("还差 "+b.Needed(pet)+" 点升到 Lv."+(lv+1),293,245,13,muted);
        bool full=b.Today(pet)==Bonds.DailyLimit;
        Text(full?"今日已满，明天继续":"今日 +"+b.Today(pet)+" / "+Bonds.DailyLimit+" 点",632,245,12,full?green:C(0xac6045),true,true);
        Round(solo?soft:hover==48?C(0x095c47):green,293,282,195,44,13);
        Text(solo?"正在单独跟随":"只让它跟随",390,304,14,solo?muted:Color.White,true,true);
        Round(hover==49?mint:soft,502,282,207,44,13);
        Text(solo?"返回设置组队":on?"移出小队":"加入小队",605,304,14,green,true,true);
        Text("伙伴图鉴",24,372,16,ink,true);Text("在队每分钟 +1 点，每只每天最多 120 点。每升 5 级，下一级多需 120 点。",109,372,12,muted);
        for(int i=0;i<Animal.Names.Length;i++){
            var r=Panel.Rect(39+i);bool selected=pet==i;float x=r.X+r.Width*.5f;
            Round(selected?mint:hover==39+i?soft:paper,r.X,r.Y,r.Width,r.Height,13,selected?green:line,selected?1.8f:1);
            if(o.ids.Contains(i)){Oval(green,r.Right-11,r.Y+11,4.1f,4.1f);}
            Tiny(i,x,456,i==Animal.Dog?.69f:i==5?.81f:.66f,1);
            Text(Animal.Names[i],x,474,12.5f,selected?green:ink,true,true);
            Text("Lv."+b.Level(i),x,494,12,selected?green:muted,true,true);
        }
        Text("点击特效",24,540,16,ink,true);Text("升级解锁，每只伙伴可单独选择",110,540,12,muted);
        Round(hover==55?mint:soft,551,525,169,32,11);Slider(671,530,b.Auto(pet));Text("自动用最新特效",562,541,12,green,true);
        for(int i=0;i<Bonds.Unlock.Length;i++){
            var r=Panel.Rect(50+i);bool locked=lv<Bonds.Unlock[i],active=i==b.Effect(pet);float x=r.X;
            Round(active?mint:hover==50+i?C(0xfff0e1):locked?soft:paper,r.X,r.Y,r.Width,r.Height,12,active?green:line,active?1.5f:1);
            art.Mark(i,x+24,605,26);
            Text(Bonds.Effects[i],x+48,594,13,active?green:ink,true);
            Text(active?"使用中":locked?"Lv."+Bonds.Unlock[i]+" 解锁":"已解锁",x+48,616,12,active?green:muted);
        }
        Line(line,1,24,659,720,659);
        if(effectPreview>=0&&lv<Bonds.Unlock[effectPreview]){
            Text("正在预览「"+Bonds.Effects[effectPreview]+"」  ·  到达 Lv."+Bonds.Unlock[effectPreview]+" 即可解锁",24,688,13,C(0xad613a),true);
        }else{
            Text("每日满额后仍累计陪伴时长。暂停、锁屏或无操作 5 分钟后停止计时。",24,688,12,muted);
        }
        Round(hover==36?C(0x095c47):green,596,669,124,40,13);Text("收起到托盘",658,689,14,Color.White,true,true);
        Credits();
        if(focus>=0){var r=Panel.Rect(focus);Round(Color.Transparent,r.X,r.Y,r.Width,r.Height,10,C(0xe89b3f),1.9f);}
    }
}
}
