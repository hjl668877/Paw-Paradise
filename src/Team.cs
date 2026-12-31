using System;
using System.IO;
using System.Collections.Generic;
using System.Drawing;

namespace Parade {
internal sealed class Options {
    public readonly Bonds bonds;
    public Options():this(null){}
    public Options(string path):this(path,()=>DateTime.Now){}
    internal Options(string path,Func<DateTime> localNow){bonds=new Bonds(path,localNow);}
    public readonly List<int> ids=new List<int>{0,4,6};
    public int size=1,speed=1,cursor=0;public bool clicks=true,nap=true,flat;
    public float Scale{get{return size==0?.59f:size==1?.79f:1.06f;}}
    static readonly string file=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"PawParade","team.txt");
    static readonly string cursorFile=Path.Combine(Path.GetDirectoryName(file),"pointer.txt");
    public void Read(){
        try{
            int c;if(int.TryParse(File.ReadAllText(cursorFile),out c)&&c>=0&&c<CursorArt.Names.Length)cursor=c;
        }catch(IOException){}catch(UnauthorizedAccessException){}
        try{
            string[] a=File.ReadAllLines(file);if(a.Length<5)return;
            var order=new List<int>();foreach(char c in a[0]){int n=c-'0';if(n>=0&&n<Animal.Names.Length&&!order.Contains(n))order.Add(n);}
            if(order.Count==0)return;ids.Clear();ids.AddRange(order);
            size=a[1]=="0"?0:a[1]=="2"?2:1;speed=a[2]=="0"?0:a[2]=="2"?2:1;
            clicks=a[3]!="0";nap=a[4]!="0";flat=a.Length>5&&a[5]=="2D";
        }catch(IOException){}catch(UnauthorizedAccessException){}
    }
    public void Save(){try{Directory.CreateDirectory(Path.GetDirectoryName(file));File.WriteAllLines(file,new[]{string.Join("",ids),size.ToString(),speed.ToString(),clicks?"1":"0",nap?"1":"0",flat?"2D":"3D"});}catch(IOException){}catch(UnauthorizedAccessException){}}
    public void SavePointer(){try{Directory.CreateDirectory(Path.GetDirectoryName(file));File.WriteAllText(cursorFile,cursor.ToString());}catch(IOException){}catch(UnauthorizedAccessException){}}
}
internal sealed class Walker {
    public float x,y,phase,pace;
    public int id,yaw,lead,frame;public Act act;
    float heading,smoothX,smoothY;public int flatFace=1;
    public void Aim(bool reset,int direction,float dx,float dy,float vx,float vy,float dt){
        const float pi=(float)Math.PI;
        float k=1-(float)Math.Exp(-dt*15);
        if(reset){heading=direction*.85f;smoothX=smoothY=0;}
        smoothX+=(vx-smoothX)*k;smoothY+=(vy-smoothY)*k;
        float speed=(float)Math.Sqrt(smoothX*smoothX+smoothY*smoothY);
        float goal;
        if(speed>1.12f&&act==Act.Go){
            goal=(float)Math.Atan2(smoothX,smoothY);
            // Bias the side view just enough to keep the near eye in view.
            goal-=.185f*(float)Math.Sin(goal);
        }else{
            goal=Math.Max(-1.02f,Math.Min(1.02f,(float)Math.Atan2(dx,Math.Max(17,dy+26))));
            if(id==Animal.Dog)goal=dx<0?-1.32f:1.32f;
            if(act==Act.Sleep&&id!=Animal.Dog)goal=heading<0?-.64f:.64f;
            if(act==Act.Cheer||act==Act.Left||act==Act.Right)goal*=id==Animal.Dog?.88f:.55f;
        }
        float delta=goal-heading;
        if(delta>pi)delta-=2*pi;if(delta< -pi)delta+=2*pi;
        float limit=dt*(act==Act.Go?10.8f:6.8f);
        heading+=Math.Max(-limit,Math.Min(limit,delta*(1-(float)Math.Exp(-dt*15))));
        if(heading>pi)heading-=2*pi;if(heading< -pi)heading+=2*pi;
        yaw=(int)Math.Round(heading*16/pi);
        lead=(int)Math.Round(Math.Max(-3,Math.Min(3,delta*4.1f)));
    }
    public void Draw(Graphics g,Sprites sprites,float k){
        var b=sprites.Get(id,act,frame,yaw,lead);
        g.DrawImageUnscaled(b,(int)Math.Round(x-b.Width*.5f),(int)Math.Round(y-Sprites.Y*k));
    }
}
internal sealed class Team {
    public Walker[] members=new Walker[Animal.Names.Length];
    public int Count; public float still;
    public bool IsMoving,IsAsleep;
    float lastX,lastY,anchor,clock,elapsed=10,zoom,straighten;int direction;Act action;
    readonly float[] oldX=new float[Animal.Names.Length],oldY=new float[Animal.Names.Length];
    static readonly float[] cosine=new float[48],sine=new float[48];
    static Team(){for(int i=0;i<48;i++){cosine[i]=(float)Math.Cos(Math.PI*i/24);sine[i]=(float)Math.Sin(Math.PI*i/24);}}
    public Team(){for(int i=0;i<members.Length;i++)members[i]=new Walker();}
    public void Reset(){Count=0;still=0;elapsed=10;}
    public void Tap(Act which){action=which;elapsed=0;still=0;}
    static float Limit(float n,float lo,float hi){return Math.Max(lo,Math.Min(n,hi));}
    static float Len(float x,float y){return (float)Math.Sqrt(x*x+y*y);}
    float Gap(int a,int b){return zoom*(13+(Animal.Width[members[a].id]+Animal.Width[members[b].id])*.5f);}
    // Ease around the previous walker, never through it, during a tight U-turn.
    void Separate(RectangleF area){
        for(int i=1;i<Count;i++){
            var b=members[i];float nearest=1;
            for(int j=0;j<i;j++){
                var a=members[j];nearest=Math.Min(nearest,Len(a.x-b.x,a.y-b.y)/Gap(i,j));
            }
            if(nearest>=.925f)continue;
            Walker prev=members[i-1];float step=Gap(i,i-1);
            float best=float.MaxValue,x=b.x,y=b.y;
            for(int n=0;n<16&&n*step*.16f<best;n++)for(int j=0;j<48;j++){
                float u=prev.x+step*(1+.23f*n)*cosine[j],v=prev.y+step*(1+.23f*n)*sine[j];
                if(!area.Contains(u,v))continue;
                float cost=Len(u-b.x,v-b.y)+Len(u-oldX[i],v-oldY[i])*.33f+n*step*.16f;
                if(cost>=best)continue;
                for(int q=0;q<i-1;q++){
                    var a=members[q];float d=Len(a.x-u,a.y-v);
                    cost+=Math.Max(0,Gap(i,q)*.945f-d)*120;
                }
                if(cost<best){x=u;y=v;best=cost;}
            }
            b.x=x;b.y=y;
        }
    }
    // The links trail their neighbour on a constant-radius arc. Adjust the angle
    // near a wall or on a hairpin so later animals have room to pass the leader.
    void Place(int i,RectangleF r,float px,float py,bool start){
        Walker a=members[i-1],b=members[i];float gap=Gap(i,i-1);
        float dx=b.x-a.x,dy=b.y-a.y,d=Len(dx,dy);
        float ux=i==1?-direction:members[i-1].x-members[i-2].x,uy=i==1?0:members[i-1].y-members[i-2].y;
        float len=Math.Max(.01f,Len(ux,uy));ux/=len;uy/=len;
        if(start||d<.002f){dx=ux;dy=uy;}else{dx/=d;dy/=d;}
        float best=float.MaxValue,bx=a.x,by=a.y;
        float diff=(float)Math.Atan2(dx*uy-dy*ux,dx*ux+dy*uy);
        float angle=(float)Math.Atan2(dy,dx)+Limit(diff,-straighten,straighten);
        float vx=(float)Math.Cos(angle),vy=(float)Math.Sin(angle);
        for(int j=-2;j<48;j++){
            float u=j==-2?vx:j==-1?dx:cosine[j],v=j==-2?vy:j==-1?dy:sine[j];
            float x=a.x+u*gap,y=a.y+v*gap;
            if(x<r.Left||x>r.Right||y<r.Top||y>r.Bottom)continue;
            float turn=1-u*ux-v*uy;
            float cost=1-vx*u-vy*v+turn*(start?.9f:.013f);
            if(cost>=best)continue;
            float rx=(x-px)/zoom,ry=(y-py)/zoom;
            cost+=Math.Max(0,1-(rx*rx+ry*ry)/2750)*3;
            for(int q=0;q<i-1;q++){
                float min=Gap(i,q)*.96f,ax=x-members[q].x,ay=y-members[q].y;
                cost+=Math.Max(0,1-(ax*ax+ay*ay)/(min*min))*12;
            }
            if(cost<best){best=cost;bx=x;by=y;}
        }
        if(best>2){
            for(int j=0;j<48;j++)for(int n=1;n<7;n++){
                float x=a.x+cosine[j]*gap*(1+.2f*n),y=a.y+sine[j]*gap*(1+.2f*n);
                if(x<r.Left||x>r.Right||y<r.Top||y>r.Bottom)continue;
                float cost=.35f*n+1-dx*cosine[j]-dy*sine[j];
                if(cost>=best)continue;
                for(int q=0;q<i-1;q++){
                    float min=Gap(i,q)*.96f,ax=x-members[q].x,ay=y-members[q].y;
                    cost+=Math.Max(0,1-(ax*ax+ay*ay)/(min*min))*12;
                }
                if(cost<best){best=cost;bx=x;by=y;}
            }
        }
        b.x=bx;b.y=by;
    }
    public void Tick(float dt,float px,float py,RectangleF screen,float scale,Options o,bool held){
        dt=Limit(dt,0,.07f);clock+=dt;elapsed+=dt;still+=dt;
        if(Math.Abs(px-lastX)+Math.Abs(py-lastY)>.2f||held)still=0;
        lastX=px;lastY=py;
        bool start=Count!=o.ids.Count||scale!=zoom;
        Count=o.ids.Count;zoom=scale;
        for(int i=0;i<Count;i++){
            Walker b=members[i];if(b.id!=o.ids[i])start=true;b.id=o.ids[i];oldX[i]=b.x;oldY[i]=b.y;
        }
        bool longDog=o.ids.Contains(Animal.Dog);
        float margin=longDog?96:50,offset=members[0].id==Animal.Dog?102:59;
        RectangleF r=RectangleF.FromLTRB(screen.Left+margin*scale,screen.Top+96*scale,screen.Right-margin*scale,screen.Bottom-(longDog?30:14)*scale);
        if(start){direction=px>screen.Left+screen.Width/2?1:-1;anchor=px;}
        if(px<screen.Left+(margin+offset)*scale||px>screen.Right-(margin+offset)*scale){direction=px<screen.Left+(margin+offset)*scale?-1:1;anchor=px;}
        else if((px-anchor)*direction<-55*scale){direction=-direction;anchor=px;}
        else if((px-anchor)*direction>0)anchor=px;
        float tx=Limit(px-direction*offset*scale,r.Left,r.Right),ty=Limit(py+23*scale,r.Top,r.Bottom);
        Walker lead=members[0];float ease=(float)(1-Math.Exp(-dt*(o.speed==0?5.6:o.speed==1?10.5:18)));
        float vx=tx-lead.x,vy=ty-lead.y,dist=Len(vx,vy);if(dist<.5f*scale)ease=1;
        if(start){lead.x=tx;lead.y=ty;for(int i=1;i<Count;i++)Place(i,r,px,py,true);}
        else if(dist>.05f||still<2.6f){
            int steps=Math.Min(55,1+(int)(dist*ease/(scale*14)));
            straighten=dt*(still>.18f?3.1f:1.35f)/steps;
            for(int step=0;step<steps;step++){
                lead.x+=vx*ease/steps;lead.y+=vy*ease/steps;
                for(int i=1;i<Count;i++)Place(i,r,px,py,false);
            }
        }
        // When enough room opens behind the pointer, ease the whole file
        // back onto one line. Keep the bent trail while skirting an edge.
        float span=0;for(int i=1;i<Count;i++)span+=Gap(i,i-1);
        if(!start&&still>.2f&&lead.x-direction*span>=r.Left&&lead.x-direction*span<=r.Right){
            float x=lead.x;
            for(int i=1;i<Count;i++){
                x-=direction*Gap(i,i-1);var b=members[i];
                float amount=still>1.18f?1:Math.Min(1,dt*8);
                b.x+=(x-b.x)*amount;b.y+=(lead.y-b.y)*amount;
            }
        }
        Separate(r);
        IsMoving=false;IsAsleep=true;
        for(int i=0;i<Count;i++){
            Walker b=members[i];
            float walk=start?0:Len(b.x-oldX[i],b.y-oldY[i])/scale;
            float dx=i==0?px-b.x:members[i-1].x-b.x;
            float dy=i==0?py-b.y+22*scale:members[i-1].y-b.y;
            b.pace=start?0:Math.Max(b.pace-dt*5,Math.Min(1,walk/(120*Math.Max(.001f,dt))));
            b.phase=(b.phase+Math.Min(5.4f*dt,walk/100+dt*b.pace*1.2f))%1;
            float wave=elapsed-i*.072f;
            if(o.clicks&&wave>=0&&wave<.48f){b.act=action;b.frame=Math.Min(15,(int)(wave*16/.48f));}
            else if(o.clicks&&held&&still<.1f){b.act=Act.Pull;b.frame=(int)(clock*5)%16;}
            else if(b.pace>.11f){b.act=Act.Go;b.frame=(int)(b.phase*16);}
            else if(still>6+i*.25f&&o.nap){b.act=Act.Sleep;b.frame=(int)(clock*5+i*3)%16;}
            else{b.act=Act.Idle;b.frame=(int)(clock*5+i*2)%16;}
            b.Aim(start,direction,dx/scale,dy/scale,start?0:(b.x-oldX[i])/scale,start?0:(b.y-oldY[i])/scale,dt);
            if(o.flat){
                // Keep the side profile stable while walking vertically or resting.
                if(start)b.flatFace=direction;if(Math.Abs(dx)>9*scale)b.flatFace=dx>0?1:-1;
                b.yaw=b.flatFace;b.lead=0;
            }
            IsMoving|=b.act!=Act.Idle&&b.act!=Act.Sleep;IsAsleep&=b.act==Act.Sleep;
        }
    }
}
}
