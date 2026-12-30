using System;
using System.Runtime.InteropServices;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace Parade {
internal static class Win {
    [StructLayout(LayoutKind.Sequential)] internal struct CursorInfo{public int cb,flags;public IntPtr cursor;public Point pt;}
    [StructLayout(LayoutKind.Sequential)] internal struct Blend{public byte op,flags,alpha,format;}
    [StructLayout(LayoutKind.Sequential)] internal struct Info{public int cb,w,h;public short planes,bpp;public int comp,size,x,y,used,important;}
    [StructLayout(LayoutKind.Sequential)] internal struct Device{public ushort page,usage;public uint flags;public IntPtr target;}
    [DllImport("user32.dll")] internal static extern bool GetCursorInfo(ref CursorInfo ci);
    [DllImport("user32.dll")] internal static extern bool SetProcessDPIAware();
    [DllImport("user32.dll")] internal static extern bool SetProcessDpiAwarenessContext(IntPtr value);
    [DllImport("user32.dll")] internal static extern bool RegisterHotKey(IntPtr h,int id,uint mods,uint key);
    [DllImport("user32.dll")] internal static extern bool UnregisterHotKey(IntPtr h,int id);
    [DllImport("user32.dll")] internal static extern bool RegisterRawInputDevices([In] Device[] list,uint count,int size);
    [DllImport("user32.dll")] internal static extern uint GetRawInputData(IntPtr h,uint cmd,IntPtr buffer,ref uint size,uint header);
    [DllImport("user32.dll")] internal static extern short GetAsyncKeyState(int key);
    [DllImport("user32.dll")] internal static extern bool ShowWindow(IntPtr h,int mode);
    [DllImport("user32.dll")] internal static extern bool SetWindowPos(IntPtr h,IntPtr after,int x,int y,int w,int height,uint flags);
    [DllImport("user32.dll")] internal static extern bool UpdateLayeredWindow(IntPtr h,IntPtr dest,ref Point pt,ref Size size,IntPtr src,ref Point origin,int key,ref Blend blend,uint flags);
    [DllImport("user32.dll")] internal static extern IntPtr MonitorFromPoint(Point pt,uint flags);
    [DllImport("shcore.dll")] internal static extern int GetDpiForMonitor(IntPtr h,int type,out uint dx,out uint dy);
    [DllImport("user32.dll")] internal static extern bool DestroyIcon(IntPtr h);
    [DllImport("gdi32.dll")] internal static extern IntPtr CreateCompatibleDC(IntPtr h);
    [DllImport("gdi32.dll")] internal static extern bool DeleteDC(IntPtr h);
    [DllImport("gdi32.dll")] internal static extern IntPtr CreateDIBSection(IntPtr h,ref Info info,uint usage,out IntPtr pixels,IntPtr section,uint offset);
    [DllImport("gdi32.dll")] internal static extern IntPtr SelectObject(IntPtr h,IntPtr o);
    [DllImport("gdi32.dll")] internal static extern bool DeleteObject(IntPtr h);
    internal static float Dpi(IntPtr h){uint x,y;try{if(GetDpiForMonitor(h,0,out x,out y)==0)return x/96f;}catch(EntryPointNotFoundException){}catch(DllNotFoundException){}return 1;}
}

}
