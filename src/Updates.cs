using System;
using System.Drawing;
using System.IO;
using System.Net;
using System.Net.Cache;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Parade {
internal sealed class ReleaseInfo {
    public readonly Version Version;
    public readonly string Page;
    public ReleaseInfo(Version version,string page){Version=version;Page=page;}
    public string Tag {get{return "v"+Version.ToString(Version.Revision==0?3:4);}}
    public bool IsNewerThan(Version installed){return Version.CompareTo(installed)>0;}
}

internal static class ReleaseCheck {
    public const string Latest=AppInfo.GitHub+"/releases/latest";
    const string TagPrefix="/"+AppInfo.Repository+"/releases/tag/";

    // GitHub redirects this public endpoint to the release marked latest.
    // Inspect that redirect without following a server-supplied URL.
    public static ReleaseInfo Read(){
        // The legacy Framework compiler can select TLS 1.0 defaults even
        // when the app runs on .NET Framework 4.8. Enable HTTPS with TLS 1.2.
        ServicePointManager.SecurityProtocol|=(SecurityProtocolType)3072;
        var request=(HttpWebRequest)WebRequest.Create(Latest);
        request.Method="HEAD";
        request.AllowAutoRedirect=false;
        request.Timeout=10000;
        request.UserAgent="PawParadise/"+AppInfo.VersionName;
        request.CachePolicy=new RequestCachePolicy(RequestCacheLevel.NoCacheNoStore);
        using(var response=(HttpWebResponse)request.GetResponse()){
            return ReadRedirect((int)response.StatusCode,response.Headers[HttpResponseHeader.Location]);
        }
    }

    internal static ReleaseInfo ReadRedirect(int status, string location){
        Uri page;
        if((status!=301&&status!=302&&status!=303&&status!=307&&status!=308)
            ||!Uri.TryCreate(new Uri(Latest),location,out page)
            ||page.Scheme!="https"||!page.Host.Equals("github.com",StringComparison.OrdinalIgnoreCase)
            ||!page.IsDefaultPort||page.UserInfo.Length!=0||page.Query.Length!=0||page.Fragment.Length!=0
            ||!page.AbsolutePath.StartsWith(TagPrefix,StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("Expected the official Paw Paradise release page.");

        string tag=page.AbsolutePath.Substring(TagPrefix.Length);
        string number=tag.StartsWith("v",StringComparison.OrdinalIgnoreCase)?tag.Substring(1):tag;
        foreach(char c in number)if((c<'0'||c>'9')&&c!='.')throw new InvalidDataException("Expected a numeric release tag.");
        Version version;
        if(!Version.TryParse(number,out version)||version.Build<0)
            throw new InvalidDataException("Expected a major.minor.patch version.");
        if(version.Revision<0)version=new Version(version.Major,version.Minor,version.Build,0);
        return new ReleaseInfo(version,page.AbsoluteUri);
    }
}

internal sealed class UpdateWindow:Form {
    readonly Label heading,description;
    readonly Button retry,download;
    readonly Font bodyFont=new Font("Microsoft YaHei UI",9.75f);
    readonly Font titleFont=new Font("Microsoft YaHei UI",15f,FontStyle.Bold);
    readonly Func<ReleaseInfo> fetch;
    string page=ReleaseCheck.Latest;

    public UpdateWindow(Icon icon):this(icon,ReleaseCheck.Read){}
    internal UpdateWindow(Icon icon,Func<ReleaseInfo> check){
        fetch=check;Icon=icon;Text="爪子乐园 · 检查更新";
        AutoScaleMode=AutoScaleMode.Dpi;AutoScaleDimensions=new SizeF(96,96);
        ClientSize=new Size(420,242);BackColor=Dashboard.paper;Font=bodyFont;
        FormBorderStyle=FormBorderStyle.FixedDialog;MaximizeBox=false;MinimizeBox=false;StartPosition=FormStartPosition.CenterScreen;
        heading=LabelAt("",24,26,372,30,titleFont,Dashboard.ink);
        LabelAt("当前版本  v"+AppInfo.VersionName,25,72,372,22,bodyFont,Dashboard.green);
        description=LabelAt("",25,103,372,60,bodyFont,Dashboard.muted);
        retry=MakeButton("重新检查",24,186,94,false);
        download=MakeButton("打开 GitHub 发行页",131,186,162,true);
        var close=MakeButton("关闭",307,186,88,false);CancelButton=close;
        close.Click+=delegate{Close();};retry.Click+=async delegate{await Check();};
        download.Click+=delegate{AppInfo.OpenLink(page,"GitHub 下载地址");};
        Shown+=async delegate{await Check();};
    }

    Label LabelAt(string text,int x,int y,int w,int h,Font font,Color color){
        var control=new Label{Text=text,Location=new Point(x,y),Size=new Size(w,h),Font=font,ForeColor=color};
        Controls.Add(control);return control;
    }
    Button MakeButton(string text,int x,int y,int w,bool primary){
        var b=new Button{Text=text,Location=new Point(x,y),Size=new Size(w,34),FlatStyle=FlatStyle.Flat,
            ForeColor=primary?Color.White:Dashboard.ink,BackColor=primary?Dashboard.green:Dashboard.soft};
        b.FlatAppearance.BorderColor=primary?Dashboard.green:Dashboard.line;
        Controls.Add(b);return b;
    }
    async Task Check(){
        retry.Enabled=false;download.Enabled=false;download.Text="打开 GitHub 发行页";
        heading.Text="正在检查更新…";
        description.Text="正在读取 GitHub 上的正式发行版。";
        page=ReleaseCheck.Latest;
        ReleaseInfo result=null;
        try{result=await Task.Run(fetch);}
        catch(WebException){}
        catch(InvalidDataException){}
        catch(IOException){}
        catch(System.Security.SecurityException){}
        if(IsDisposed||Disposing)return;
        if(result==null){
            heading.Text="暂时无法检查更新";
            description.Text="可以重试，或打开项目的 GitHub 发行页手动查看。";
        }else if(result.IsNewerThan(typeof(AppInfo).Assembly.GetName().Version)){
            heading.Text="发现新版 "+result.Tag;
            description.Text="前往 GitHub 下载 PawParadise.exe。退出旧版后，再启动新版；设置和养成存档会保留。";
            download.Text="前往下载";
            page=result.Page;
        }else{
            heading.Text="当前无需更新";
            description.Text="GitHub 正式发行版："+result.Tag+"。";
            page=result.Page;
        }
        retry.Enabled=true;download.Enabled=true;
    }
    protected override void Dispose(bool disposing){
        base.Dispose(disposing);
        if(disposing){titleFont.Dispose();bodyFont.Dispose();}
    }
}
}
