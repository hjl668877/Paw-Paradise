using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
namespace Parade {
internal sealed partial class Dashboard:Ink {
    public static readonly Color paper=C(0xfffdf9),ink=C(0x293e37),muted=C(0x65766d),green=C(0x14755b),mint=C(0xe5f4eb),line=C(0xe5e8e1),soft=C(0xf3f4ef);
    readonly Options o;int hover;
    readonly Sprites icons,display;
    readonly Bitmap[] pointers;
    public static Bitmap[] MakePointers(){
        var images=new Bitmap[CursorArt.Names.Length];for(int i=0;i<images.Length;i++)images[i]=CursorArt.Make(i,80);
        return images;
    }
    public Dashboard(Graphics g,Options opt,Sprites cards,Sprites world,Bitmap[] pointerImages):base(g){
        o=opt;icons=cards;display=world;pointers=pointerImages;icons.Set(1.44f,o.flat);
    }
    void Slider(float x,float y,bool on){Round(on?green:C(0xbac6bd),x,y,37,22,11);Oval(Color.White,x+(on?26:11),y+11,8,8);}
    void Segment(int id,int value,int x,string text,string[] choices){
        Text(text,x,509,14,ink,true);Round(soft,x+76,490,261,38,12);
        for(int i=0;i<3;i++){
            float px=x+79+85*i;
            if(i==value||hover==id+i)Round(i==value?Color.White:mint,px,493,85,32,9,i==value?line:mint,1);
            Text(choices[i],px+42.5f,509,13,i==value?green:muted,i==value,true);
        }
    }
    void DrawModel(Bitmap b,float x,float y,float z){
        var a=g.InterpolationMode;g.InterpolationMode=InterpolationMode.HighQualityBilinear;
        float w=b.Width>1.3f*b.Height?Sprites.WidthOf(Animal.Dog):Sprites.W;
        float h=w>Sprites.W?Sprites.HeightOf(Animal.Dog):Sprites.H;
        g.DrawImage(b,x-w*z/2,y-Sprites.Y*z,w*z,h*z);
        g.InterpolationMode=a;
    }
    void Tiny(int id,float x,float y,float scale,int face){
        DrawModel(icons.Get(id,Act.Idle,2,face*(id==Animal.Dog?7:3)),x,y,scale);
    }
    void Credits(){
        Line(line,1,24,723,720,723);
        Text("原作者："+AppInfo.Author,24,748,13,ink,true);
        Text("小红书号："+AppInfo.RedId,199,748,12.5f,muted);
        if(hover==56)Round(mint,391,731,329,34,10);
        Text("GitHub  ·  "+AppInfo.Repository,405,748,12.4f,green,true);
        Line(green,1.6f,695,752,704,743);Line(green,1.6f,697,743,704,743);Line(green,1.6f,704,743,704,750);
    }
    void Field(){
        using(var brush=new LinearGradientBrush(new Rectangle(24,72,696,160),C(0xd0ede9),C(0xfff8d7),91))g.FillRectangle(brush,24,72,696,160);
        Oval(C(0xfff5c0),640,113,22,22);Oval(C(0xffffdf),640,113,17,17);
        Color cloud=Fade(180,Color.White);
        for(int j=0;j<3;j++){
            float x=108+230*j,y=j==1?98:118;
            Oval(cloud,x,y-4,13,11);Oval(cloud,x+12,y-2,9,8);Round(cloud,x-23,y-3,57,9,4);
        }
        Oval(C(0xc9e4c1),70,238,199,88);Oval(C(0xb9ddbe),643,238,228,96);
        Oval(C(0xadd7b3),222,239,198,68);Oval(C(0xdcebbe),450,253,500,72);
        for(int j=0;j<17;j++){
            float x=44+j*40,y=219+(j%3)*3;
            if(j%3==1||j%5==0){Line(C(0x7fb58a),1.5f,x,y,x,y-8);for(int a=0;a<5;a++)Oval(paper,x+3*(float)Math.Cos(1.257*a),y-9+3*(float)Math.Sin(1.257*a),2.4f,2.4f);Oval(C(0xf8b936),x,y-9,2,2);}
            else{Line(C(0x98c68c),1.9f,x-2,y-4,x,y);Line(C(0x98c68c),1.9f,x,y,x+4,y-5);}
        }
    }
    public void Draw(bool paused,bool hotkey,int over,int focus,float time,Team demo,bool active,int drag,int insertion,int focusX,int focusY){
        hover=over;display.Set(1.38f,o.flat);g.Clear(paper);
        Round(C(0xffe6bd),24,18,38,38,13);Tiny(0,43,52,.415f,1);
        Text("爪子乐园",73,28,22,ink,true);
        Text("Paw Paradise",74,50,11,muted);
        Round(soft,282,17,180,38,13);
        for(int i=0;i<2;i++){
            bool selected=o.flat==(i==0);int x=285+i*87;
            if(selected||hover==2+i)Round(selected?green:mint,x,20,87,32,10);
            Text(i==0?"平面":"3D",x+43.5f,36,14,selected?Color.White:muted,true,true);
        }
        Text(paused?"已暂停":"跟随中",560,36,13,paused?muted:green,true);Slider(613,25,!paused);
        if(hover==1)Round(soft,686,19,34,34,10);Line(muted,2,697,30,709,42);Line(muted,2,709,30,697,42);
        var state=g.Save();using(var path=Box(24,72,696,160,19))g.SetClip(path,CombineMode.Intersect);Field();
        if(active&&!paused&&demo.Count>0){
            for(int i=demo.Count-1;i>=0;i--){var a=demo.members[i];DrawModel(display.Get(a.id,a.act,a.frame,a.yaw,a.lead,o.bonds.Effect(a.id)),a.x,a.y,Panel.GameScale(o));}
        }else{
            float total=Panel.TotalWidth(o);
            float z=Math.Min(o.size==0?.87f:o.size==1?1.14f:1.32f,655f/total),left=372-total*z*.5f;
            for(int i=0;i<o.ids.Count;i++){
                int id=o.ids[i];float step=(Animal.Width[id]+12)*z;
                float x=left+step*.5f,y=195;left+=step;
                int yaw=id==Animal.Dog?-7:paused?-3:(int)Math.Round(-3+1.4*Math.Sin(time*1.32+i*.6));
                DrawModel(display.Get(id,paused?Act.Sleep:Act.Idle,((int)(time*5)+i*3)%16,yaw),x,y,z);
            }
        }
        if(!active){Text(paused?"已暂停跟随":"在草地上绕圈试试",46,94,12,green,true);}
        g.Restore(state);
        Text("选择伙伴",24,260,16,ink,true);Text("可多选",104,260,12,muted);
        BookHeader(o.ids[0]);
        Round(hover==4?mint:soft,634,245,86,30,10);Text(o.ids.Count==Animal.Names.Length?"只留队长":"全部加入",677,260,13,green,true,true);
        for(int i=0;i<Animal.Names.Length;i++){
            var r=Panel.Rect(5+i);int x=r.X;bool on=o.ids.Contains(i);
            Round(on?mint:hover==5+i?soft:paper,x,286,r.Width,101,13,on?green:line,on?1.6f:1);
            Tiny(i,x+r.Width*.5f,354,i==Animal.Dog?.69f:i==5?.86f:.73f,1);
            Text(Animal.Names[i],x+r.Width*.5f,372,13,on?green:ink,on,true);
            if(on){float cx=r.Right-14;Oval(green,cx,300,8.7f,8.7f);Line(paper,1.65f,cx-4,300,cx-1,303);Line(paper,1.65f,cx-1,303,cx+4,297);}
        }
        Text("跟随顺序",24,422,14,ink,true);Text("拖动换位",24,444,12,muted);
        for(int i=0;i<Animal.Names.Length;i++){
            var r=Panel.Rect(13+i);int x=r.X;bool set=i<o.ids.Count;
            Round(i==insertion&&drag>=0?mint:soft,x,405,r.Width,56,12,i==insertion&&drag>=0?green:soft,1.3f);
            if(!set){Oval(C(0xd5ddd4),x+34,433,2,2);continue;}
            bool dog=o.ids[i]==Animal.Dog;
            if(drag!=i)Tiny(o.ids[i],x+(dog?34:38),dog?443:452,dog?.35f:.56f,1);
            Text((i+1).ToString(),x+11,417,11,i==0?green:muted,true,true);
        }
        Text("鼠标光标",24,502,14,ink,true);
        for(int i=0;i<CursorArt.Names.Length;i++){
            var r=Panel.Rect(21+i);int px=r.X;bool chosen=o.cursor==i;
            Round(chosen?mint:hover==21+i?soft:paper,px,478,r.Width,48,12,chosen?green:line,chosen?1.6f:1);
            var before=g.InterpolationMode;g.InterpolationMode=InterpolationMode.HighQualityBicubic;
            g.DrawImage(pointers[i],px+6,485,34,34);g.InterpolationMode=before;
            Text(CursorArt.Names[i],px+64,502,13,chosen?green:ink,chosen,true);
        }
        var lower=g.Save();g.TranslateTransform(0,58);
        Segment(27,o.size,24,"动物大小",new[]{"小巧","适中","大只"});Segment(30,o.speed,383,"跟随速度",new[]{"悠闲","轻快","敏捷"});
        Text("点击互动",24,562,14,ink,true);Slider(324,551,o.clicks);
        Text("闲时打盹",383,562,14,ink,true);Slider(683,551,o.nap);
        Line(line,1,24,598,720,598);Text(hotkey?"Ctrl + Alt + F9   暂停 / 继续":"右键托盘图标可暂停或继续",24,631,13,muted);
        Round(hover==57?mint:soft,331,611,147,40,13);
        Text("检查更新",379,631,13,green,true,true);
        Text("v"+AppInfo.VersionName,442,631,12,muted,false,true);
        Text("退出程序",534,631,13,hover==35?green:muted,false,true);
        Round(hover==36?C(0x0e5b46):green,596,611,124,40,13);Text("收起到托盘",658,631,14,Color.White,true,true);
        g.Restore(lower);
        Credits();
        if(drag>=0){Tiny(o.ids[drag],focusX,focusY+20,.7f,1);}
        if(focus>=0){var r=Panel.Rect(focus);Round(Color.Transparent,r.X,r.Y,r.Width,r.Height,9,C(0xe89b3f),1.7f);}
    }
}
internal sealed class Panel:Form {
    const int height=774;
    readonly Options o;readonly Desktop desk;readonly Team demo=new Team();
    readonly Sprites cards=new Sprites(),world=new Sprites();
    readonly Bitmap[] pointers=Dashboard.MakePointers();
    public Func<int,bool> ChoosePointer;
    public Action Quit,Pause;public Action<bool> ChooseStyle;public bool Testing;
    public Action BeforeTeamChange;
    public Action CheckUpdates;
    public bool InAlbum{get;private set;}
    public int CurrentPet{get{return o.bonds.PagePet<0?o.ids[0]:o.bonds.PagePet;}}
    float lastCheer=-6,refreshStats;
    int preview=-1;
    public void OpenAlbum(){
        Open();InAlbum=true;focus=hover=pressed=drag=insert=-1;
        active=held=moving=false;preview=-1;lastCheer=-6;
        if(!o.ids.Contains(CurrentPet)||o.bonds.PagePet<0)o.bonds.Select(o.ids[0]);Invalidate();
    }
    public void Celebration(int id){
        if(InAlbum&&CurrentPet==id){preview=-1;lastCheer=time;}
        Invalidate();
    }
    float ui=1,time;int hover=-1,pressed=-1,focus=-1,drag=-1,insert=-1;bool moving,active,held;Point point,offset;
    static readonly Rectangle field=new Rectangle(24,72,696,160);
    public Panel(Options opt,Desktop d,Icon icon){
        o=opt;desk=d;Icon=icon;Text=AppInfo.Name+" · 设置";FormBorderStyle=FormBorderStyle.None;StartPosition=FormStartPosition.Manual;
        AutoScaleMode=AutoScaleMode.None;DoubleBuffered=true;BackColor=Dashboard.paper;KeyPreview=true;
    }
    protected override CreateParams CreateParams{get{var p=base.CreateParams;p.ClassStyle|=0x20000;return p;}}
    public void Open(){
        if(!Visible){
            var b=Screen.FromPoint(Cursor.Position).WorkingArea;
            ui=Math.Min(Win.Dpi(Win.MonitorFromPoint(Cursor.Position,2)),Math.Min((b.Width-10)/744f,(b.Height-10)/(float)height));
            Size=new Size((int)Math.Round(744*ui),(int)Math.Round(height*ui));Location=new Point(b.Left+(b.Width-Width)/2,b.Top+(b.Height-Height)/2);
            var old=Region;using(var path=Ink.Box(0,0,Width,Height,21*ui))Region=new Region(path);if(old!=null)old.Dispose();Show();
        }
        WindowState=FormWindowState.Normal;Activate();BringToFront();
    }
    public static Rectangle Rect(int i){
        if(i==0)return new Rectangle(550,18,104,36);if(i==1)return new Rectangle(685,18,36,36);
        if(i<=3)return new Rectangle(285+87*(i-2),20,87,32);
        if(i==4)return new Rectangle(634,245,86,30);
        if(i<=12)return new Rectangle(24+(i-5)*80,286,i==12?136:74,101);
        if(i<=20)return new Rectangle(116+76*(i-13),405,69,56);
        if(i<=26)return new Rectangle(116+(i-21)*102,478,94,48);
        if(i<=32)return new Rectangle((i<30?103:462)+(i-27)%3*85,551,85,32);
        if(i<=34)return new Rectangle(i==33?24:383,602,337,36);
        if(i==35)return new Rectangle(486,669,95,40);
        if(i==37)return new Rectangle(424,245,198,30);
        if(i==38)return new Rectangle(24,20,99,35);
        if(i>=39&&i<=46)return new Rectangle(24+(i-39)*80,398,i==46?136:74,112);
        if(i==47)return new Rectangle(24,125,240,214);
        if(i==48)return new Rectangle(293,282,195,44);
        if(i==49)return new Rectangle(502,282,207,44);
        if(i>=50&&i<=54)return new Rectangle(24+(i-50)*141,568,132,74);
        if(i==55)return new Rectangle(551,525,169,32);
        if(i==56)return new Rectangle(391,731,329,34);
        if(i==57)return new Rectangle(331,669,147,40);
        return new Rectangle(596,669,124,40);
    }
    static readonly int[] bookOrder={38,47,48,49,39,40,41,42,43,44,45,46,55,50,51,52,53,54,36,56,1};
    int Hit(Point p){
        if(Rect(56).Contains(p))return 56;
        if(InAlbum){foreach(int i in bookOrder)if(Rect(i).Contains(p))return i;return -1;}
        if(Rect(57).Contains(p))return 57;
        for(int i=0;i<=37;i++)if(Rect(i).Contains(p)&&(i<13||i>=21||i-13<o.ids.Count))return i;return -1;
    }
    public static float TotalWidth(Options opt){float w=0;foreach(int id in opt.ids)w+=Animal.Width[id]+12;return w;}
    public static float GameScale(Options opt){return Math.Min(opt.size==0?.62f:opt.size==1?.82f:1.02f,608f/TotalWidth(opt));}
    public void Animate(float dt){
        if(InAlbum){
            time+=dt;
            if(preview>=0&&time-lastCheer>3){preview=-1;Invalidate();}
            if(time-refreshStats>.5f){refreshStats=time;Invalidate();}
            else Invalidate(new Rectangle((int)(22*ui),(int)(120*ui),(int)(245*ui),(int)(224*ui)));
            return;
        }
        time+=dt;if(active&&!desk.Paused)demo.Tick(dt,point.X,point.Y,field,GameScale(o),o,held);
        Invalidate(new Rectangle(0,(int)(68*ui),Width,(int)(170*ui)));
    }
    protected override void OnPaint(PaintEventArgs e){
        e.Graphics.ScaleTransform(ui,ui);var view=new Dashboard(e.Graphics,o,cards,world,pointers);
        if(InAlbum)view.Album(CurrentPet,desk.Paused,hover,focus,time,time-lastCheer,preview);
        else view.Draw(desk.Paused,desk.Hotkey,hover,focus,time,demo,active,drag,insert,point.X,point.Y);
    }
    protected override void OnVisibleChanged(EventArgs e){base.OnVisibleChanged(e);if(!Visible){world.Dispose();cards.Dispose();active=false;held=false;}}
    protected override void Dispose(bool d){if(d){world.Dispose();cards.Dispose();foreach(var b in pointers)b.Dispose();}base.Dispose(d);}
    void Save(){if(!Testing)o.Save();Invalidate();}
    public void Reorder(int from,int to){
        if(from<0||to<0||from>=o.ids.Count||to>=o.ids.Count||from==to)return;
        int id=o.ids[from];o.ids.RemoveAt(from);o.ids.Insert(to,id);Save();
    }
    public void Pick(int i){
        if(i<0)return;
        if(i==57){if(CheckUpdates!=null)CheckUpdates();return;}
        if(i==56){if(!Testing)AppInfo.OpenSource();return;}
        if(i==0){Pause();return;}
        if(i==1||i==36){Hide();return;}
        if(i==37){o.bonds.Select(o.ids[0]);OpenAlbum();return;}
        if(i==38){InAlbum=false;focus=hover=-1;active=held=false;Invalidate();return;}
        if(i>=39){
            int id=CurrentPet;preview=-1;
            if(i<=46){o.bonds.Select(i-39);lastCheer=-6;}
            else if(i==47){lastCheer=time;}
            else if(i==48||i==49){
                if(o.ids.Count==1&&o.ids[0]==id){
                    if(i==49)Pick(38);else lastCheer=time;
                    return;
                }
                if(BeforeTeamChange!=null)BeforeTeamChange();
                if(i==48){o.ids.Clear();o.ids.Add(id);}
                else if(!o.ids.Contains(id))o.ids.Add(id);
                else if(o.ids.Count>1)o.ids.Remove(id);
                Save();lastCheer=time;
            }else if(i<=54){
                if(!o.bonds.Equip(id,i-50))preview=i-50;lastCheer=time;
            }else if(i==55){o.bonds.Equip(id,o.bonds.Auto(id)?o.bonds.Effect(id):-1);lastCheer=time;}
            Invalidate();return;
        }
        if(i==2||i==3){ChooseStyle(i==2);return;}
        if(i>=21&&i<=26){ChoosePointer(i-21);return;}
        if(i>=4&&i<=12&&BeforeTeamChange!=null)BeforeTeamChange();
        if(i==4){if(o.ids.Count==Animal.Names.Length)o.ids.RemoveRange(1,o.ids.Count-1);else for(int j=0;j<Animal.Names.Length;j++)if(!o.ids.Contains(j))o.ids.Add(j);}
        else if(i<=12){int id=i-5;if(!o.ids.Contains(id))o.ids.Add(id);else if(o.ids.Count>1)o.ids.Remove(id);}
        else if(i<=20){Reorder(i-13,0);return;}
        else if(i<30)o.size=i-27;else if(i<33)o.speed=i-30;
        else if(i==33)o.clicks=!o.clicks;else if(i==34)o.nap=!o.nap;else if(i==35){Quit();return;}
        Save();
    }
    Point Local(MouseEventArgs e){return new Point((int)(e.X/ui),(int)(e.Y/ui));}
    protected override void OnMouseMove(MouseEventArgs e){
        if(moving){Location=new Point(Cursor.Position.X-offset.X,Cursor.Position.Y-offset.Y);return;}
        point=Local(e);hover=Hit(point);
        if(InAlbum){Cursor=hover>=0?Cursors.Hand:Cursors.Default;Invalidate();return;}
        if(drag>=0){insert=Math.Min(o.ids.Count-1,Math.Max(0,(point.X-113)/76));Invalidate();return;}
        bool inPlay=field.Contains(point);if(inPlay&&!active){demo.Reset();demo.Tick(0,point.X,point.Y,field,GameScale(o),o,false);}active=inPlay;
        Cursor=hover>=13&&hover<=20?Cursors.SizeWE:hover>=0&&(hover<21||hover>26)?Cursors.Hand:Cursors.Default;Invalidate();
    }
    protected override void OnMouseDown(MouseEventArgs e){
        point=Local(e);focus=-1;
        if(!InAlbum&&field.Contains(point)&&o.clicks){held=true;demo.Tap(e.Button==MouseButtons.Middle?Act.Cheer:e.Button==MouseButtons.Right?Act.Right:Act.Left);return;}
        if(e.Button!=MouseButtons.Left)return;pressed=Hit(point);
        if(pressed>=13&&pressed<=20){drag=insert=pressed-13;}
        if(pressed<0&&point.Y<70){moving=true;offset=e.Location;}
        Capture=true;
    }
    protected override void OnMouseWheel(MouseEventArgs e){if(active&&o.clicks)demo.Tap(Act.Roll);}
    protected override void OnMouseUp(MouseEventArgs e){
        held=false;if(e.Button!=MouseButtons.Left)return;
        int i=pressed;point=Local(e);bool click=!moving&&i==Hit(point);pressed=-1;moving=false;Capture=false;
        if(drag>=0){if(point.Y>=390&&point.Y<482)Reorder(drag,insert);drag=insert=-1;Invalidate();return;}
        if(click)Pick(i);
    }
    protected override void OnMouseLeave(EventArgs e){hover=-1;active=false;Invalidate();}
    protected override bool ProcessCmdKey(ref Message msg,Keys key){
        if(InAlbum&&key==Keys.Escape){Pick(38);return true;}
        if(key==Keys.Escape||key==(Keys.Alt|Keys.F4)){Hide();return true;}
        if(key==Keys.Tab||key==(Keys.Tab|Keys.Shift)||key==Keys.Right||key==Keys.Left){
            int step=key==Keys.Left||key==(Keys.Tab|Keys.Shift)?-1:1;
            if(InAlbum){
                int i=Array.IndexOf(bookOrder,focus);
                focus=bookOrder[(i<0?(step>0?0:bookOrder.Length-1):(i+step+bookOrder.Length)%bookOrder.Length)];
            }else do{
                int index=focus==56?38:focus==57?39:focus;
                index=index<0?(step>0?0:39):(index+step+40)%40;
                focus=index==38?56:index==39?57:index;
            }while(focus>=13+o.ids.Count&&focus<=20);
            Invalidate();return true;
        }
        if(key==Keys.Space||key==Keys.Enter){Pick(focus);return true;}return base.ProcessCmdKey(ref msg,key);
    }
    protected override void OnFormClosing(FormClosingEventArgs e){if(e.CloseReason==CloseReason.UserClosing){e.Cancel=true;Hide();}base.OnFormClosing(e);}
}
}
