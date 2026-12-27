// Star Lab standalone updater for Windows. No administrator rights or background service.
// Build in a VS Developer Prompt or with the .NET Framework 4.8 csc.exe:
// csc /target:winexe /optimize+ /utf8output /codepage:65001 /r:System.IO.Compression.dll /r:System.Net.Http.dll /r:System.Web.Extensions.dll /out:星轨覆盖更新.exe StarLabUpdater.cs
using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Windows.Forms;
[assembly: AssemblyTitle("星轨覆盖更新")]
[assembly: AssemblyProduct("星轨演算室")]
[assembly: AssemblyVersion("1.1.0.0")]

namespace StarLabUpdate {
    sealed class Release {
        internal Version Version;
        internal string Hash;
        internal string[] Mirrors;
    }
    static class Engine {
        internal static readonly string[] Legacy={"background.js","boss.js","host.html","host.js","panel.js","under.js","安装说明.txt","manifest.json"};
        internal static readonly string[] Files=Legacy.Take(Legacy.Length-1).Concat(new[]{"friend.js","manifest.json"}).ToArray();
        internal static string[] Required(Version version) {return version>=new Version(4,61,4)?Files:Legacy;}
        internal static readonly string[] Bases={"https://lib.daliulian.top/","https://raw.githubusercontent.com/lamiasen3-cell/-/main/"};
        const int MaxFile=12*1024*1024, MaxAll=32*1024*1024;
        static readonly UTF8Encoding Utf8=new UTF8Encoding(false,true);
        internal static void Require(bool ok,string message) {
            if(!ok) throw new InvalidDataException(message);
        }
        static Dictionary<string,object> Decode(byte[] bytes) {
            Require(bytes.Length<65536,"版本文件过大。");
            var j=new JavaScriptSerializer { RecursionLimit=15, MaxJsonLength=65536 };
            return j.Deserialize<Dictionary<string,object>>(Utf8.GetString(bytes).TrimStart('\uFEFF'));
        }
        static string Get(Dictionary<string,object> d,string key) {
            object item;
            return d!=null && d.TryGetValue(key,out item)?item as string:null;
        }
        static Version ParseVersion(string s) {
            Version v;
            if(!Regex.IsMatch(s??"", @"\A[1-9][0-9]{0,4}(\.(0|[1-9][0-9]{0,4})){2}\z") || !Version.TryParse(s,out v) || v.Major>65535 || v.Minor>65535 || v.Build>65535)
                throw new InvalidDataException("只支持星轨独立版的三段式版本号，如 4.61.3。");
            return v;
        }
        internal static Version Manifest(byte[] data,bool package) {
            var d=Decode(data);
            const string err="请选择星轨独立版的原文件夹，里面应直接包含 manifest.json。";
            Require(Get(d,"name")=="星轨演算室 · 独立后台版" && d.ContainsKey("manifest_version") && Object.Equals(d["manifest_version"],3),err);
            var version=ParseVersion(Get(d,"version"));
            Require(Get(d,"version_name")==version.ToString(),err);
            var js=new JavaScriptSerializer();
            Require(d.ContainsKey("background") && js.Serialize(d["background"])=="{\"service_worker\":\"background.js\"}",err);
            if(package) {
                const string changed="新版扩展的权限或结构有变化，请核对后手动安装。";
                var keys=new[]{"manifest_version","name","version","version_name","minimum_chrome_version","permissions","background","content_scripts","description","action","host_permissions"};
                Require(!d.Keys.Except(keys).Any() && !keys.Except(d.Keys).Any(),changed);
                Require(js.Serialize(d["permissions"])=="[\"offscreen\"]",changed);
                Require(js.Serialize(d["host_permissions"])==js.Serialize(Bases.Select(x=>new Uri(x).GetLeftPart(UriPartial.Authority)+"/*").ToArray()),changed);
                var scripts=d["content_scripts"] as ArrayList;
                Require(scripts!=null && scripts.Count==(Required(version)==Files?2:1),changed);
                var c=scripts[0] as Dictionary<string,object>;
                string[] matches={"https://pokecatch-online.app/*","https://*.pokecatch-online.app/*","https://pokecatch-online.netlify.app/*","https://pokecatch-online.pages.dev/*","https://*.pokecatch-online.pages.dev/*"};
                Require(c!=null && c.Count==3 && Get(c,"run_at")=="document_idle" && c.ContainsKey("js") && js.Serialize(c["js"])=="[\"panel.js\"]" && c.ContainsKey("matches") && js.Serialize(c["matches"])==js.Serialize(matches),changed);
                if(scripts.Count==2) {
                    var page=scripts[1] as Dictionary<string,object>;
                    Require(page!=null && page.Count==4 && Get(page,"run_at")=="document_start" && Get(page,"world")=="MAIN" && page.ContainsKey("js") && js.Serialize(page["js"])=="[\"friend.js\"]" && page.ContainsKey("matches") && js.Serialize(page["matches"])==js.Serialize(matches),changed);
                }
            }
            return version;
        }
        static void CheckDir(string folder) {
            var d=new DirectoryInfo(folder);
            Require(d.Exists && d.Parent!=null && !d.FullName.StartsWith(@"\\",StringComparison.Ordinal),"请选择本机上的星轨文件夹。");
            for(;d!=null;d=d.Parent) Require((d.Attributes&FileAttributes.ReparsePoint)==0,"请直接选择本地目录，不要使用符号链接或联接。");
        }
        static byte[] ReadFile(string path) {
            var f=new FileInfo(path);
            Require(f.Exists && f.Length>0 && f.Length<=MaxFile && (f.Attributes&(FileAttributes.ReparsePoint | FileAttributes.Directory))==0,
                "文件缺失或不符合要求："+f.Name+"。请核对插件目录。");
            return File.ReadAllBytes(path);
        }
        internal static Version Installed(string folder) {
            CheckDir(folder);
            return Manifest(ReadFile(Path.Combine(folder,"manifest.json")),false);
        }
        internal static string Hash(byte[] data) {
            using(var h=SHA256.Create()) return BitConverter.ToString(h.ComputeHash(data)).Replace("-","").ToLowerInvariant();
        }
        static readonly HttpClient Client=CreateClient();
        static HttpClient CreateClient() {
            var h=new HttpClientHandler { AllowAutoRedirect=false, UseCookies=false, UseDefaultCredentials=false,
                AutomaticDecompression=DecompressionMethods.GZip|DecompressionMethods.Deflate };
            var client=new HttpClient(h) { Timeout=TimeSpan.FromSeconds(100) };
            client.DefaultRequestHeaders.UserAgent.ParseAdd("StarLabUpdater/1.1");
            client.DefaultRequestHeaders.CacheControl=new System.Net.Http.Headers.CacheControlHeaderValue {NoCache=true,NoStore=true};
            return client;
        }
        static async Task<byte[]> ReadNet(string url,int max,int seconds) {
            using(var timeout=new CancellationTokenSource(TimeSpan.FromSeconds(seconds)))
            using(var response=await Client.GetAsync(url,HttpCompletionOption.ResponseHeadersRead,timeout.Token).ConfigureAwait(false)) {
                Require(response.StatusCode==HttpStatusCode.OK,"更新站未返回正常文件。");
                Require(!(response.Content.Headers.ContentLength>max),"下载文件超出大小限制。");
                using(var stream=await response.Content.ReadAsStreamAsync().ConfigureAwait(false))
                using(var dest=new MemoryStream()) {
                    byte[] buffer=new byte[32768];
                    for(;;) {
                        int n=await stream.ReadAsync(buffer,0,buffer.Length,timeout.Token).ConfigureAwait(false);
                        if(n==0)break;
                        Require(dest.Length+n<=max,"下载文件超出大小限制。"); dest.Write(buffer,0,n);
                    }
                    return dest.ToArray();
                }
            }
        }
        internal static Release Metadata(byte[] data,string source) {
            var d=Decode(data);
            string hash=Get(d,"sha256");
            Require(Get(d,"product")=="starlab-chrome"&&Regex.IsMatch(hash??"",@"\A[0-9a-f]{64}\z"),"更新信息格式不正确。");
            return new Release {Version=ParseVersion(Get(d,"version")),Hash=hash,Mirrors=new[]{source}};
        }
        static async Task<Release> ReadOne(string source) {
            try { return Metadata(await ReadNet(source+"starlab-chrome.json",4096,12).ConfigureAwait(false),source); }
            catch(Exception) {return null;}
        }
        internal static Release SelectRelease(IEnumerable<Release> all) {
            var valid=all.Where(x=>x!=null).OrderByDescending(x=>x.Version).ToList();
            Require(valid.Count!=0,"两个更新源都未返回有效版本，请检查网络后重试。");
            var best=valid[0]; var same=valid.Where(x=>x.Version==best.Version).ToArray();
            Require(same.All(x=>x.Hash==best.Hash),"两个来源的校验值不一致。已停止，请稍后重试。");
            return new Release{Version=best.Version,Hash=best.Hash,Mirrors=same.Select(x=>x.Mirrors[0]).ToArray()};
        }
        internal static async Task<Release> Latest() {
            return SelectRelease(await Task.WhenAll(Bases.Select(ReadOne)).ConfigureAwait(false));
        }
        internal static async Task<byte[]> Download(Release release) {
            bool mismatch=false;
            foreach(string b in release.Mirrors) {
                Require(Bases.Contains(b),"未知来源。");
                try {
                    var zip=await ReadNet(b+"StarLab-Chrome-"+release.Version+".zip",MaxFile,90).ConfigureAwait(false);
                    if(Hash(zip)==release.Hash)return zip;
                    mismatch=true;
                } catch(Exception) {}
            }
            throw new IOException(mismatch?"下载的 ZIP 校验失败，未替换文件。":"下载未完成，请检查网络后重试。");
        }
        internal static Dictionary<string,byte[]> ReadZip(byte[] bytes,Release release) {
            Require(Hash(bytes)==release.Hash,"ZIP 校验失败。");
            var result=new Dictionary<string,byte[]>(StringComparer.Ordinal);
            using(var mem=new MemoryStream(bytes))
            using(var z=new ZipArchive(mem,ZipArchiveMode.Read)) {
                var expected=Required(release.Version);
                Require(z.Entries.Count==expected.Length,"包内文件数量变化，请手动核对。");
                long total=0;
                foreach(var e in z.Entries) {
                    var name=e.FullName;
                    Require(expected.Contains(name) && !result.ContainsKey(name),"压缩包文件名异常或重复。");
                    Require(e.Length>0 && e.Length<=MaxFile && (total+=e.Length)<=MaxAll,"解压大小不符合要求。");
                    var data=new byte[(int)e.Length];
                    using(var stream=e.Open()) {
                        int pos=0;
                        while(pos<data.Length) {
                            int n=stream.Read(data,pos,data.Length-pos);
                            Require(n>0,"压缩包数据不完整。");pos+=n;
                        }
                        Require(stream.ReadByte()==-1,"压缩包数据长度异常。");
                    }
                    result.Add(name,data);
                }
            }
            Require(Manifest(result["manifest.json"],true)==release.Version,"插件版本与更新信息不一致。");
            return result;
        }
        static string Backup(string folder,Version old,Dictionary<string,byte[]> original) {
            var sub=Path.Combine(folder,"星轨备份"); Directory.CreateDirectory(sub);CheckDir(sub);
            var dest=Path.Combine(sub,old+"-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+"-"+Guid.NewGuid().ToString("N").Substring(0,6)+".zip");
            using(var file=new FileStream(dest,FileMode.CreateNew,FileAccess.Write,FileShare.None))
            using(var z=new ZipArchive(file,ZipArchiveMode.Create)) {
                foreach(var item in original) {
                    var entry=z.CreateEntry(item.Key,CompressionLevel.Fastest);
                    using(var output=entry.Open()) output.Write(item.Value,0,item.Value.Length);
                }
            }
            using(var file=File.OpenRead(dest))
            using(var z=new ZipArchive(file,ZipArchiveMode.Read)) {
                foreach(var item in original)
                    using(var stream=z.GetEntry(item.Key).Open())
                    using(var buf=new MemoryStream()) {
                        stream.CopyTo(buf);Require(buf.ToArray().SequenceEqual(item.Value),"备份校验失败，未覆盖。");
                    }
            }
            return dest;
        }
        static void Replace(string destination,byte[] bytes,bool create=false) {
            string temp=Path.Combine(Path.GetDirectoryName(destination), "StarLab-"+Guid.NewGuid().ToString("N")+".tmp");
            bool created=false;
            try {
                using(var s=new FileStream(temp,FileMode.CreateNew,FileAccess.Write,FileShare.None)) {
                    created=true;s.Write(bytes,0,bytes.Length);s.Flush(true);
                }
                if(create)File.Move(temp,destination);else File.Replace(temp,destination,null);
                created=false;
            } finally {
                if(created)try{File.Delete(temp);}catch(IOException){}
            }
        }
        internal static string Apply(string folder,Version expected,Release release,byte[] bytes,Action<string> status) {
            var updates=ReadZip(bytes,release);
            folder=new DirectoryInfo(folder).FullName;
            using(var guard=new Mutex(false,@"Local\StarLabUpdate-"+Hash(Encoding.UTF8.GetBytes(folder.ToUpperInvariant())).Substring(0,28))) {
                bool held=false;
                try {
                    try {held=guard.WaitOne(0);}catch(AbandonedMutexException){held=true;}
                    Require(held,"另一个更新任务正在运行，请稍后检查。");
                    var old=Installed(folder);Require(expected==old,"原目录中的版本已变化，请重新检查。");
                    Require(release.Version>old,"当前版本无需覆盖。");
                    var original=new Dictionary<string,byte[]>();
                    var current=Required(old);var target=Required(release.Version);
                    foreach(var name in target.Except(current)) {
                        var file=Path.Combine(folder,name);
                        Require(!Directory.Exists(file) && (!File.Exists(file) || ReadFile(file).SequenceEqual(updates[name])),name+" 已存在且与新版不同，请先备份并移出该文件。");
                    }
                    foreach(var name in current) {
                        string f=Path.Combine(folder,name);
                        original[name]=ReadFile(f);
                        Require((File.GetAttributes(f)&FileAttributes.ReadOnly)==0,"文件为只读："+name);
                    }
                    status("正在备份并核对旧版文件");
                    var backup=Backup(folder,old,original);
                    var done=new Stack<string>();
                    try {
                        foreach(var name in target) {
                            if(original.ContainsKey(name) && original[name].SequenceEqual(updates[name])) continue;
                            status("正在替换 "+name);
                            CheckDir(folder);
                            var path=Path.Combine(folder,name);
                            if(!original.ContainsKey(name)) {
                                if(File.Exists(path) && ReadFile(path).SequenceEqual(updates[name]))continue;
                                Replace(path,updates[name],true);done.Push(name);continue;
                            }
                            Require(original[name].SequenceEqual(ReadFile(path)),name+" 在更新中被修改。");
                            Replace(path,updates[name]);done.Push(name);
                        }
                        foreach(var name in target)
                            Require(updates[name].SequenceEqual(ReadFile(Path.Combine(folder,name))),"写入后核对失败。");
                        return backup;
                    } catch(Exception error) {
                        bool restored=true;
                        foreach(var name in done)try {
                            CheckDir(folder);var f=Path.Combine(folder,name);
                            Require(ReadFile(f).SequenceEqual(updates[name]),"文件已被其他程序修改");
                            if(!original.ContainsKey(name)){File.Delete(f);continue;}
                            Replace(f,original[name]);
                            Require(ReadFile(f).SequenceEqual(original[name]),"还原失败");
                        }catch(Exception){restored=false;}
                        throw new IOException((restored?"更新未完成，已保留旧版。":"未能完全还原，请用备份恢复后再加载扩展。")+"\r\n"+error.Message+"\r\n备份："+backup,error);
                    }
                } finally {if(held)guard.ReleaseMutex();}
            }
        }
    }

    sealed class Window : Form {
        static readonly Color ink=Color.FromArgb(20,35,63),soft=Color.FromArgb(81,100,128),blue=Color.FromArgb(30,83,191);
        Label installed,online,heading,info,source;
        TextBox directory;
        Button choose,go;
        ProgressBar bar;
        bool busy;
        Version local;
        Release release;
        readonly string startFolder=AppDomain.CurrentDomain.BaseDirectory;
        readonly ToolTip tips=new ToolTip();
        Label TextAt(Control p,string text,int x,int y,int w,int h,int size,Color color,bool bold=false) {
            var l=new Label{Text=text,UseMnemonic=false,ForeColor=color,BackColor=Color.Transparent,
               Font=new Font("Microsoft YaHei UI",size,bold?FontStyle.Bold:FontStyle.Regular,GraphicsUnit.Pixel),
               AutoSize=false,TextAlign=ContentAlignment.MiddleLeft};
            l.SetBounds(x,y,w,h);p.Controls.Add(l);return l;
        }
        Button Btn(string text,int x,int y,int w,int h,bool primary) {
            var b=new Button {Text=text,BackColor=primary?blue:Color.FromArgb(228,237,255),
               ForeColor=primary?Color.White:blue,FlatStyle=FlatStyle.Flat,Cursor=Cursors.Hand,
               Font=new Font("Microsoft YaHei UI",14,FontStyle.Bold,GraphicsUnit.Pixel)};
            b.FlatAppearance.BorderSize=0;b.SetBounds(x,y,w,h);Controls.Add(b);return b;
        }
        internal Window() {
            Text="星轨演算室  ·  Windows 更新器";StartPosition=FormStartPosition.CenterScreen;
            FormBorderStyle=FormBorderStyle.FixedSingle;MaximizeBox=false;ShowIcon=false;
            Font=new Font("Microsoft YaHei UI",14,FontStyle.Regular,GraphicsUnit.Pixel);
            AutoScaleMode=AutoScaleMode.None;ClientSize=new Size(546,448);BackColor=Color.White;
            var top=new Panel {BackColor=ink};top.SetBounds(0,0,546,88);Controls.Add(top);
            TextAt(top,"星轨演算室",24,10,310,36,23,Color.White,true);
            TextAt(top,"独立版覆盖更新   /   Chrome 与 Edge",25,47,420,26,14,Color.FromArgb(197,219,255));
            top.Paint+=(o,e)=>{
                var g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;
                g.TranslateTransform(480,43);g.RotateTransform(-23);
                using(var pen=new Pen(Color.FromArgb(128,194,255),2))
                using(var gold=new SolidBrush(Color.FromArgb(255,199,79))){
                    g.DrawEllipse(pen,-44,-14,88,28);g.FillEllipse(gold,-13,-13,26,26);
                    g.FillEllipse(Brushes.White,29,-14,7,7);g.FillEllipse(Brushes.White,-36,-29,4,4);
                }
            };
            TextAt(this,"插件目录",24,100,128,24,14,ink,true);
            TextAt(this,"已有旧版时，请选浏览器正在使用的文件夹。",116,100,420,24,13,soft);
            directory=new TextBox {ReadOnly=true,BackColor=Color.FromArgb(246,249,255),Multiline=true,BorderStyle=BorderStyle.FixedSingle,ForeColor=ink,ScrollBars=ScrollBars.Vertical,AccessibleName="当前选择的插件目录"};
            directory.SetBounds(24,130,390,48);Controls.Add(directory);
            choose=Btn("选择目录",424,130,98,48,false);choose.Click+=Choose;
            var strip=new Panel{BackColor=Color.FromArgb(242,246,253)};strip.SetBounds(24,192,498,64);Controls.Add(strip);
            TextAt(strip,"本地版本",16,7,150,20,13,soft);TextAt(strip,"可用版本",266,7,152,20,13,soft);
            installed=TextAt(strip,"—",16,25,222,32,19,ink,true);online=TextAt(strip,"—",266,25,210,32,19,blue,true);
            heading=TextAt(this,"正在读取版本",24,264,500,30,17,ink,true);
            info=TextAt(this,"",24,296,498,55,14,soft);
            bar=new ProgressBar{Style=ProgressBarStyle.Marquee,Visible=false};bar.SetBounds(24,356,498,5);Controls.Add(bar);
            go=Btn("检查更新",351,379,171,44,true);go.Click+=Run;
            source=TextAt(this,"国内站  /  GitHub",24,380,316,42,13,soft);
            Shown+=async (o,e)=>{directory.Text=startFolder;await Check();};
            FormClosing+=(o,e)=>{if(busy&&e.CloseReason==CloseReason.UserClosing)e.Cancel=true;};
            AcceptButton=go;
        }
        void Work(bool on) {
            busy=on;choose.Enabled=go.Enabled=!on;bar.Visible=on;UseWaitCursor=on;
            if(on)heading.ForeColor=ink;
        }
        void Failure(Exception e) {
            heading.ForeColor=Color.FromArgb(167,48,40);heading.Text="操作未完成";
            info.Text=e.Message;tips.SetToolTip(info,e.Message);go.Text="重新检查";release=null;
        }
        async void Choose(object sender,EventArgs e) {
            if(busy)return;
            using(var dialog=new OpenFileDialog{Title="打开原星轨文件夹内的 manifest.json",Filter="星轨扩展清单 (manifest.json)|manifest.json",FileName="manifest.json",CheckFileExists=true,RestoreDirectory=true}) {
                if(dialog.ShowDialog(this)!=DialogResult.OK)return;
                directory.Text=Path.GetDirectoryName(dialog.FileName);
            }
            await Check();
        }
        async Task Check() {
            Work(true);local=null;release=null;installed.Text=online.Text="—";go.Text="检查更新";source.Text="国内站  /  GitHub";
            tips.SetToolTip(info,"");tips.SetToolTip(source,"");tips.SetToolTip(directory,directory.Text);
            directory.SelectionStart=directory.TextLength;directory.ScrollToCaret();
            try {
                local=Engine.Installed(directory.Text);installed.Text="v"+local;
                heading.Text="正在检查更新";info.Text="只读取公开版本信息，游戏存档不会上传。";
                var latest=await Engine.Latest();online.Text="v"+latest.Version;
                source.Text=latest.Mirrors.Length==2?"国内站和 GitHub 校验值一致":(latest.Mirrors[0]==Engine.Bases[0]?"已核对国内站":"已核对 GitHub");
                if(latest.Version>local) {
                    release=latest;heading.Text="发现新版，更新前请保存游戏并停止模拟";
                    info.Text="点击后下载并校验 ZIP，自动备份和替换插件文件。请确认上方是原插件目录。";go.Text="备份并更新";
                } else {
                    heading.Text=local==latest.Version?"当前目录已是最新版":"本地版本较新，已保留";
                    info.Text="若刚解压到新目录，点「选择目录」切换到旧版。已覆盖时，请重新加载扩展，再刷新游戏。";go.Text="重新检查";
                }
            } catch(Exception e) {Failure(e);if(local==null){heading.Text="请选择原插件文件夹";info.Text="点「选择目录」，打开原星轨文件夹内的 manifest.json。请先完整解压下载的 Windows 包。";go.Text="选择插件目录";}}
            finally {Work(false);}
        }
        async void Run(object sender,EventArgs e) {
            if(busy)return;
            if(local==null){Choose(sender,e);return;}
            if(release==null){await Check();return;}
            Work(true);
            try {
                var v=release;string folder=directory.Text;
                heading.Text="正在下载并校验 v"+v.Version;info.Text="请保持窗口打开。原文件将在校验通过后备份。";
                var bytes=await Engine.Download(v);
                var backup=await Task.Run(()=>Engine.Apply(folder,local,v,bytes,s=>Invoke(new Action(()=>heading.Text=s))));
                local=v.Version;installed.Text="v"+local;release=null;go.Text="重新检查";
                heading.Text="覆盖完成，请重新加载星轨";heading.ForeColor=Color.FromArgb(15,118,80);
                info.Text="在 Chrome 或 Edge 的扩展管理页，点击星轨的「重新加载」，然后刷新游戏页面。";
                source.Text="旧版已存入插件目录下的「星轨备份」";tips.SetToolTip(source,backup);
            } catch(Exception ex) {Failure(ex);MessageBox.Show(this,ex.Message,"星轨更新未完成",MessageBoxButtons.OK,MessageBoxIcon.Warning);}
            finally {Work(false);}
        }
    }
    static class Program {
        [STAThread] static void Main() {
            ServicePointManager.SecurityProtocol=SecurityProtocolType.Tls12;
            Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Window());
        }
    }
}
