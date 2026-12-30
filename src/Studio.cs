using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Collections.Generic;
namespace Parade {
// Orthographic view. Local X across the animal, Y up, Z nose-ward.
internal struct V {
    public float x,y,z;
    public V(float a,float b,float c){x=a;y=b;z=c;}
    public static V operator+(V a,V b){return new V(a.x+b.x,a.y+b.y,a.z+b.z);}
    public static V operator-(V a,V b){return new V(a.x-b.x,a.y-b.y,a.z-b.z);}
    public static V operator*(V a,float t){return new V(a.x*t,a.y*t,a.z*t);}
    public float Len(){return (float)Math.Sqrt(x*x+y*y+z*z);}
}
internal struct Pose {
    public V p,x,y,z;
    public static Pose View(){return new Pose{x=new V(1,0,0),y=new V(0,.966f,.25855f),z=new V(0,-.25855f,.966f)};}
    public V At(float a,float b,float c){return p+x*a+y*b+z*c;}
    public Pose Move(float a,float b,float c){Pose r=this;r.p=At(a,b,c);return r;}
    public Pose Yaw(float a){var r=this;float s=(float)Math.Sin(a),c=(float)Math.Cos(a);r.x=x*c-z*s;r.z=z*c+x*s;return r;}
    public Pose Tilt(float a){var r=this;float s=(float)Math.Sin(a),c=(float)Math.Cos(a);r.y=y*c+z*s;r.z=z*c-y*s;return r;}
    public Pose Roll(float a){var r=this;float s=(float)Math.Sin(a),c=(float)Math.Cos(a);r.x=x*c+y*s;r.y=y*c-x*s;return r;}
}
internal sealed class Studio {
    const float Empty=-200;
    int w,h,middle,bottom;float scale;float[] depth,lit;int[] paint,pixels;int[] offsets=new int[8];
    int outW,outH,samples;
    public void Begin(float k,int id){
        outW=(int)Math.Ceiling(k*Sprites.WidthOf(id));outH=(int)Math.Ceiling(k*Sprites.HeightOf(id));
        samples=k>3.2f?1:2;int width=outW*samples,height=outH*samples;
        scale=k*samples;middle=width/2;bottom=(int)Math.Round(Sprites.Y*scale);
        if(w!=width||h!=height){w=width;h=height;depth=new float[w*h];lit=new float[w*h];paint=new int[w*h];}
        if(pixels==null||pixels.Length!=outW*outH)pixels=new int[outW*outH];
        int r=Math.Max(1,(int)(scale*2.4f));offsets[0]=r;offsets[1]=-r;offsets[2]=w*r;offsets[3]=-w*r;int d=Math.Max(1,(int)(scale*1.56f));offsets[4]=d*(w+1);offsets[5]=-offsets[4];offsets[6]=d*(w-1);offsets[7]=-offsets[6];
        for(int i=0;i<depth.Length;i++)depth[i]=Empty;
    }
    public void Ball(Pose m,int color,float x,float y,float z,float a,float b,float c){Oval(m.Move(x,y,z),color,a,b,c,0);}
    public void Link(Pose m,int color,float x,float y,float z,float u,float v,float t,float rad){
        float dx=u-x,dy=v-y,dz=t-z;
        var f=m.Move((x+u)*.5f,(y+v)*.5f,(z+t)*.5f).Yaw((float)Math.Atan2(dx,dz)).Tilt((float)Math.Atan2(Math.Sqrt(dx*dx+dz*dz),dy));
        Oval(f,color,rad,(float)Math.Sqrt(dx*dx+dy*dy+dz*dz)*.5f+rad*.7f,rad);
    }
    // Sweep a round cross-section along one bone, including its end caps.
    // Lighting follows the continuous surface, even when a dog runs diagonally.
    public void Tube(Pose m,int col,V start,V end,float r){
        V a=m.At(start.x,start.y,start.z),b=m.At(end.x,end.y,end.z),d=b-a;
        float len=d.Len();if(len<.001f)return;
        d=d*(1/len);
        int left=Math.Max(0,(int)(middle+scale*(Math.Min(a.x,b.x)-r))-1);
        int right=Math.Min(w-1,(int)(middle+scale*(Math.Max(a.x,b.x)+r))+1);
        int top=Math.Max(0,(int)(bottom-scale*(Math.Max(a.y,b.y)+r))-1);
        int endY=Math.Min(h-1,(int)(bottom-scale*(Math.Min(a.y,b.y)-r))+1);
        float sq=d.x*d.x+d.y*d.y,inv=1/Math.Max(.000001f,sq);
        for(int y=top;y<=endY;y++)for(int x=left;x<=right;x++){
            int k=y*w+x;
            float px=(x+.5f-middle)/scale-a.x,py=(bottom-y-.5f)/scale-a.y;
            float proj=px*d.x+py*d.y,cross=px*d.y-py*d.x,delta=r*r*sq-cross*cross;
            if(delta<0)continue;
            float z=(proj*d.z+(float)Math.Sqrt(delta))*inv;
            float t=proj+z*d.z;
            if(t<0||t>len||sq<.000001f){
                t=t<0?0:len;
                float cx=px-t*d.x,cy=py-t*d.y,cap=r*r-cx*cx-cy*cy;
                if(cap<0)continue;z=t*d.z+(float)Math.Sqrt(cap);
            }
            if(z+a.z<=depth[k])continue;
            float nx=(px-t*d.x)/r,ny=(py-t*d.y)/r,nz=(z-t*d.z)/r;
            depth[k]=z+a.z;paint[k]=col;
            lit[k]=.823f+.238f*(-.45f*nx+.73f*ny+.513f*nz)+.049f*ny+.105f*(1-nz)*(1-nz);
        }
    }
    // Intersect a camera ray with an oriented ellipsoid. The implicit gradient
    // is also the surface normal; the closest surface decides colour and visibility.
    public void Oval(Pose m,int color,float a,float b,float c,int mask=0){
        float x0=middle+m.p.x*scale-.5f,y0=bottom-m.p.y*scale-.5f;
        V i=m.x*a,j=m.y*b,l=m.z*c;
        float rx=scale*(float)Math.Sqrt(i.x*i.x+j.x*j.x+l.x*l.x),ry=scale*(float)Math.Sqrt(i.y*i.y+j.y*j.y+l.y*l.y);
        int left=Math.Max(0,(int)(x0-rx)),right=Math.Min(w-1,(int)(x0+rx+1)),top=Math.Max(0,(int)(y0-ry)),end=Math.Min(h-1,(int)(y0+ry+1));
        i=m.x*(1/a);j=m.y*(1/b);l=m.z*(1/c);
        float aa=i.z*i.z+j.z*j.z+l.z*l.z,inv=1/aa,step=1/scale;
        bool eye=color==0x251c27;
        for(int y=top;y<=end;y++){
            float dy=(y0-y)*step,dx=(left-x0)*step;
            for(int x=left,idx=y*w+left;x<=right;x++,idx++,dx+=step){
                float u=dx*i.x+dy*i.y,v=dx*j.x+dy*j.y,q=dx*l.x+dy*l.y;
                float dot=u*i.z+v*j.z+q*l.z,disc=dot*dot-aa*(u*u+v*v+q*q-1);
                if(disc<=0)continue;
                float z=((float)Math.Sqrt(disc)-dot)*inv,front=z+m.p.z;
                float dz=front-depth[idx];
                bool soft=color==paint[idx]&&a>3.6f&&b>3.6f&&c>3.6f&&!eye;
                if(dz<=(soft?-4.7f:0))continue;
                u+=z*i.z;v+=z*j.z;q+=z*l.z;
                float nx=u*i.x+v*j.x+q*l.x,ny=u*i.y+v*j.y+q*l.y,nz=u*i.z+v*j.z+q*l.z;
                float norm=1/(float)Math.Sqrt(nx*nx+ny*ny+nz*nz);nx*=norm;ny*=norm;nz*=norm;
                float sun=-.45f*nx+.73f*ny+.513f*nz;
                float light=.823f+.238f*sun+.049f*ny+.105f*(1-nz)*(1-nz);
                int col=color;
                if(mask==1 && q>.02f && (Math.Abs(u)<.118f+.71f*Math.Max(0,.12f-v)||v<-.52f))col=0xfff7eb;
                if(mask==2 && q>-.45f && (Math.Abs(u)<.146f+.5f*Math.Max(0,-v)||v<-.27f))col=0xfff4da;
                if(mask==3 && (q>.23f||v<-.7f))col=0xfffaf1;
                if(mask==4 && q>-.05f && v<-.15f+.13f*(float)Math.Cos(u*4))col=0xfff3e6;
                if(eye){float glint=-nx*.34f+ny*.51f+nz*.79f;light=1.04f+.36f*ny;if(glint>.926f)col=0xffffff;else if(glint>.89f)col=0x72564e;}
                if(soft&&dz<4.7f&&col==color){
                    float mix=.5f+dz/9.4f;
                    light=lit[idx]+(light-lit[idx])*mix;
                    front=depth[idx]+4.7f*mix*mix;
                }else if(dz<=0)continue;
                depth[idx]=front;lit[idx]=light;paint[idx]=col;
            }
        }
    }
    static int Cap(float a){return a>255?255:a<0?0:(int)a;}
    public Bitmap Finish(int id,float hop,bool nap,float turn){
        float inv=1/scale,sw=(id==5?19:id==4?29:24)-hop*.29f;
        float length=id==Animal.Dog?(float)Math.Abs(Math.Sin(turn)):0;
        if(id==Animal.Dog)sw=20+length*43;
        float dogBed=30+length*56;
        int count=samples*samples;
        for(int y=0,k=0;y<outH;y++)for(int x=0;x<outW;x++,k++){
            float red=0,green=0,blue=0,alpha=0;
            for(int ry=0;ry<samples;ry++)for(int rx=0;rx<samples;rx++){
                int ix=x*samples+rx,iy=y*samples+ry,n=ix+iy*w;float d=depth[n];
                if(d==Empty){
                    float fx=(ix-middle)*inv,fy=(iy-bottom)*inv;
                    if(Math.Abs(fy)<13){
                        float disk=id==Animal.Dog?fx*fx/(dogBed*dogBed)+fy*fy/118:fx*fx/1521+fy*fy/99;
                        if(nap&&disk<1){alpha+=255;red+=255;green+=disk>.80f?177:208;blue+=disk>.80f?67:111;}
                        else {float t=1-fx*fx/(sw*sw*2)-fy*fy/115;
                            if(t>0){float a=t*t*t*(78-3.4f*hop);alpha+=a;red+=a*.22f;green+=a*.16f;blue+=a*.21f;}}
                    }
                    continue;
                }
                int color=paint[n];float ao=0;
                if(n>offsets[2]+w&&n<depth.Length-offsets[2]-w){
                    for(int o=0;o<8;o++){float delta=depth[n+offsets[o]]-d;
                        if(delta>1&&delta<22)ao+=Math.Min(1,(delta-1)*.27f);}
                }
                float lum=lit[n]-Math.Min(.17f,ao*.031f);
                float rim=Math.Max(0,lum-.89f)*38;
                red+=Cap((color>>16)*lum+rim+2);green+=Cap(((color>>8)&255)*lum+rim+1);
                blue+=Cap((color&255)*lum+rim+Math.Max(0,1-lum)*25);alpha+=255;
            }
            pixels[k]=((int)alpha/count<<24)|((int)red/count<<16)|((int)green/count<<8)|((int)blue/count);
        }
        Bitmap bitmap=new Bitmap(outW,outH,PixelFormat.Format32bppPArgb);
        var bits=bitmap.LockBits(new Rectangle(0,0,outW,outH),ImageLockMode.WriteOnly,PixelFormat.Format32bppPArgb);
        Marshal.Copy(pixels,0,bits.Scan0,pixels.Length);bitmap.UnlockBits(bits);return bitmap;
    }
}
}
