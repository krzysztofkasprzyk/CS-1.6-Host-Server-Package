using System;
using System.IO;
using System.Text;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.Windows.Forms;

class Tests {
    static void Shot(App app,string name){
        if(Environment.GetEnvironmentVariable("FRIENDS_SHOTS")!="yes")return;
        Application.DoEvents();
        using(var image=new System.Drawing.Bitmap(app.ClientSize.Width,app.ClientSize.Height)){
            using(var g=System.Drawing.Graphics.FromImage(image))g.CopyFromScreen(app.PointToScreen(System.Drawing.Point.Empty),System.Drawing.Point.Empty,app.ClientSize);
            image.Save(name+".png",System.Drawing.Imaging.ImageFormat.Png);
        }
    }
    static int count;
    static void Check(bool ok,string test){if(!ok)throw new Exception(test);Console.WriteLine("OK "+test);count++;}
    static void Reject(Action f,string test){
        try{f();}catch(Exception){Check(true,test);return;}
        throw new Exception(test);
    }
    static void Fixture(string path,string content="x"){
        Directory.CreateDirectory(Path.GetDirectoryName(path));File.WriteAllText(path,content);
    }
    [STAThread] static void Main(){
        if(Environment.GetCommandLineArgs().Contains("--test-window")){
            using(var window=new Form{Text="Friends test window"}){
                var timer=new System.Windows.Forms.Timer{Interval=15000};
                timer.Tick+=(o,e)=>window.Close();timer.Start();Application.Run(window);timer.Dispose();
            }
            return;
        }
        string root=Directory.CreateDirectory(Path.Combine(Path.GetTempPath(),"Łódź ą "+Guid.NewGuid())).FullName;
        Store.Root=root;
        try{
            Check(!Install.Ready()&&Steam.Detect(null)==null,"no Steam or HLDS");
            Directory.CreateDirectory(Store.Server);
            foreach(string name in Install.RuntimeFiles)File.Copy(typeof(Tests).Assembly.Location,Path.Combine(Store.Server,name));
            Check(Install.MissingRuntime()==null,"server runtime PE checks");
            string steamDll=Path.Combine(Store.Server,"steamclient.dll");
            File.Delete(steamDll);
            Check(Install.MissingRuntime()=="steamclient.dll","detect missing server Steam DLL");
            Fixture(steamDll,"broken");
            Check(Install.MissingRuntime()=="steamclient.dll","detect truncated server Steam DLL");
            Directory.Delete(Store.Server,true);
            string lib=Store.FileAt("Dysk dwa");
            Fixture(Store.FileAt("steamapps/libraryfolders.vdf"),"\"path\" \""+lib.Replace("\\","\\\\")+"\"");
            Fixture(Path.Combine(lib,"steamapps/appmanifest_10.acf"),"\"installdir\" \"CS coś\"");
            string game=Path.Combine(lib,"steamapps/common/CS coś");
            Fixture(Path.Combine(game,"hl.exe"));Fixture(Path.Combine(game,"cstrike/liblist.gam"));
            Check(Steam.Detect(root)==null,"incomplete client");
            Fixture(Path.Combine(game,"cstrike/cl_dlls/client.dll"));
            Check(Path.GetFullPath(Steam.Detect(root))==Path.GetFullPath(game),"external Steam library + Unicode");
            string local=Path.Combine(Store.FileAt("Gry"),"Counter Strike 1.6"),exe=Path.Combine(local,"hl.exe");
            Fixture(Path.Combine(local,"cstrike/liblist.gam"));
            Directory.CreateDirectory(Path.Combine(local,"cstrike/cl_dlls"));
            File.Copy(typeof(Tests).Assembly.Location,exe);
            Check(GameLibrary.Resolve(local)==null,"reject missing client DLL");
            File.Copy(exe,Path.Combine(local,"cstrike/cl_dlls/client.dll"));
            Check(GameLibrary.Search(null,new[]{Store.FileAt("Gry")})==local,"find local installation");
            Check(GameLibrary.Resolve(exe)==local&&GameLibrary.Resolve(Path.Combine(local,"cstrike"))==local,"drop executable or mod folder");
            Check(GameLibrary.Find(local)==local,"retain manual selection");
            var launch=GameLibrary.Command(local,"127.0.0.1:27015","",false,null);
            Check(launch.FileName==exe&&!launch.UseShellExecute&&launch.WorkingDirectory==local&&launch.Arguments.StartsWith("-game cstrike")&&launch.Arguments.Contains("+connect 127.0.0.1:27015"),"local launch without Steam");
            File.Copy(exe,Path.Combine(root,"steam.exe"));
            var viaSteam=GameLibrary.Command(local,"127.0.0.1:27015","",true,root);
            Check(viaSteam.FileName==Path.Combine(root,"steam.exe")&&viaSteam.Arguments.StartsWith("-applaunch 10 ")&&viaSteam.Arguments.Contains("+connect 127.0.0.1:27015"),"Steam client launch and join command");
            File.Delete(Path.Combine(root,"steam.exe"));
            Reject(()=>GameLibrary.Command(local,"127.0.0.1","bad;quit",false,null),"reject injected command");
            File.Move(exe,Path.Combine(local,"cstrike.exe"));
            Check(GameLibrary.Command(local,"","",false,null).Arguments=="","standalone cstrike executable");
            File.Copy(typeof(Tests).Assembly.Location,exe);
            string alt=Path.Combine(local,"cstrike.exe");
            Check(GameLibrary.Command(local,"","",false,null,alt).FileName==alt,"respect explicit cstrike.exe when both exist");
            Reject(()=>GameLibrary.Command(local,"","",false,null,Path.Combine(local,"other.exe")),"reject unknown executable");
            Check(ClientWatch.Matches(local,exe,false)&&ClientWatch.Matches(local,alt,false),"detect both game executable names");
            Check(!ClientWatch.Matches(lib,exe,true)&&!ClientWatch.Matches(local,Path.Combine(local,"hlds.exe"),true),"reject other copy and server");
            Check(ClientWatch.Matches(local,Path.Combine(local,"engine.exe"),true),"recognize alternate engine window");
            if(Dependencies.Windows){
                using(var engine=System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(exe,"--test-window"){UseShellExecute=false,CreateNoWindow=true})){
                    try{
                        for(int attempt=0;attempt<50&&ClientWatch.Window(local)==null;attempt++)System.Threading.Thread.Sleep(100);
                        Check(ClientWatch.Window(local)=="hl.exe"&&ClientWatch.Window(lib)==null,"native Windows separate game window fixture");
                    }finally{if(!engine.HasExited){engine.Kill();engine.WaitForExit(5000);}}
                }
                Check(ClientWatch.Window(local)==null,"native Windows window closure");
            }
            File.Delete(alt);
            Reject(()=>GameLibrary.Command(local,"","",false,null,alt),"do not silently switch missing client");
            Directory.Delete(local,true);
            var childInfo=Dependencies.Windows?new System.Diagnostics.ProcessStartInfo(Path.Combine(Environment.SystemDirectory,"cmd.exe"),"/d /c exit 7"):new System.Diagnostics.ProcessStartInfo("/bin/sh","-c \"exit 7\"");
            childInfo.UseShellExecute=false;childInfo.CreateNoWindow=true;
            using(var child=System.Diagnostics.Process.Start(childInfo)){
                Check(child.WaitForExit(5000)&&App.InspectClient(child,false).Contains("00000007"),"report early process exit");
            }
            Check(App.ClientState(false,false)==null&&App.ClientState(false,true).Contains("20")&&App.ClientState(true,true)=="","bounded window observation");
            string file=Store.FileAt("profile.json");
            var p=new Profile();string key=Store.Password();
            Check(new Profile{LAN=true}.Config(key).Contains("sv_lan 1")&&p.Config(key).Contains("sv_lan 0"),"LAN opt in");
            Check(p.Config(key).Contains("log off")&&!p.Config(key).Contains("log on"),"avoid password logging");
            Check(p.Slots==10&&p.Config(key).Contains("sv_password \""+key+"\""),"private defaults");
            p.Save(file);p.Mode=Profile.Modes[1];p.Save(file);
            Check(Profile.Read(file).Mode==p.Mode&&Profile.Read(file+".bak").Mode=="Classic","backup + roundtrip");
            Check(!File.ReadAllText(file).Contains(key),"secret excluded");
            Fixture(file,"{");Reject(()=>Profile.Read(file),"damaged JSON");
            Reject(()=>Install.Verify(file),"truncated download");
            Reject(()=>p.Config("12345678;quit"),"password injection");
            p.Map="../bad";Reject(p.Check,"unsafe map");
            p.Map="de_dust2";p.Version=2;Reject(p.Check,"new schema");
            Check(Network.Address("127.0.0.1").Port==27015,"default port");
            foreach(string a in new[]{"127.0.0.1 +exec","127.1","1.2.3.4:65536","1.2.3.4:0"})Reject(()=>Network.Address(a),a);
            using(var udp=new UdpClient(new IPEndPoint(IPAddress.Loopback,0))){
                var endpoint=(IPEndPoint)udp.Client.LocalEndPoint;
                udp.Client.ReceiveTimeout=3000;
                Reject(()=>Network.Free(endpoint.Port),"occupied port");
                var task=Task.Run(()=>{
                    IPEndPoint peer=null;
                    var q=udp.Receive(ref peer);
                    byte[] challenge={255,255,255,255,65,1,2,3,4};
                    udp.Send(challenge,9,peer);
                    byte[] follow=udp.Receive(ref peer);
                    if(q.Length!=25||follow.Length!=29||follow[28]!=4)throw new Exception("challenge");
                    byte[] b=new byte[]{255,255,255,255,73,48}.Concat(Encoding.ASCII.GetBytes("Test\0de_train\0cstrike\0CS\0")).Concat(new byte[]{10,0,3,10}).ToArray();
                    udp.Send(b,b.Length,peer);
                });
                string result=Network.Info(endpoint.ToString());task.Wait();
                Check(result.Contains("de_train")&&result.Contains("3 / 10"),"UDP A2S challenge and reply");
            }
            Reject(()=>Network.Decode(new byte[]{1,2}),"truncated packet");
            var legacy=Store.FileAt("legacy.json");
            Fixture(legacy,"{\"Version\":1,\"Mode\":\"Competitive 5v5\",\"Slots\":10}");
            Check(Profile.Read(legacy).Friendly&&Profile.Read(legacy).Rounds==30,"legacy 5v5 upgrade");
            p=new Profile{Name="ok;quit"};Reject(p.Check,"hostname injection");
            p=new Profile{Money=-1};Reject(p.Check,"negative money");
            p=new Profile{Round=1.75m};Check(p.Config(key).Contains("mp_roundtime 1.75"),"dot decimal");
            p.Audio=true;Check(Extensions.Needed(p),"audio dependencies");
            var reply=new Network.Reply{Protocol=47,Capacity=10};Reject(reply.Joinable,"legacy protocol");
            reply.Protocol=48;reply.Players=10;Reject(reply.Joinable,"eleventh player");
            Reject(()=>MapsIO.SafePath("../server.cfg"),"path traversal");
            Reject(()=>MapsIO.SafePath("maps/con.bsp"),"reserved device");
            Reject(()=>MapsIO.SafePath("addons/plugin.dll"),"dll in map");
            string bad=Store.FileAt("broken.zip");Fixture(bad);Reject(()=>MapsIO.Import(bad),"damaged zip");
            string bsp=Store.FileAt("test.bsp");Fixture(bsp);Reject(()=>MapsIO.Import(bsp),"bad BSP");
            using(var w=new BinaryWriter(File.Create(bsp))){
                w.Write(30);w.Write(124);w.Write(2);w.Write(new byte[114]);
            }
            Check(MapsIO.Import(bsp)=="test","BSP header import");
            Reject(()=>MapsIO.Import(bsp),"no overwrite");
            Fixture(Path.Combine(Store.Mod,"maps/test.res"),"extra.wad");Reject(()=>MapsIO.Check("test"),"missing WAD");
            Fixture(Path.Combine(Store.Mod,"extra.wad"));MapsIO.Check("test");
            string wav=Store.FileAt("sample.wav");
            Fixture(wav);Reject(()=>Clips.Add(wav,"join","*",0,1,true),"broken WAV");
            using(var f=File.Create(wav))f.SetLength(67108865);
            Reject(()=>Clips.Add(wav,"join","*",0,1,true),"WAV size");
            using(var w=new BinaryWriter(File.Create(wav))){
                w.Write(0x46464952);w.Write(36+128000);w.Write(0x45564157);w.Write(0x20746d66);w.Write(16);w.Write((short)1);
                w.Write((short)2);w.Write(16000);w.Write(64000);w.Write((short)4);w.Write((short)16);
                w.Write(0x61746164);w.Write(128000);w.Write(new byte[128000]);
            }
            for(int i=0;i<2;i++)Clips.Add(wav,"join","*",1,1,true);
            Check(Clips.Lines().Length==1&&new FileInfo(Clips.FileFor(Clips.Lines()[0])).Length==44144,"WAV downmix trim dedup");
            Reject(()=>Clips.Add(wav,"join","invalid",0,2,true),"SteamID restriction");
            Reject(()=>Clips.Add(wav,"join","*",3,1,true),"WAV start outside track");
            Check(!Install.Binary(wav),"damaged EXE");
            string cache=Environment.GetEnvironmentVariable("FRIENDS_CACHE");
            if(!String.IsNullOrEmpty(cache)){
                foreach(string z in Directory.GetFiles(cache,"*.zip"))File.Copy(z,Store.FileAt(Extensions.Hash(z)+".zip"));
                Extensions.Install(Console.WriteLine);
                Check(Extensions.Ready(),"pinned AMXX + Metamod packages");
                File.Delete(Path.Combine(Extensions.Addons,"amxmodx/plugins/friends.amxx"));
                Check(!Extensions.Ready(),"missing plugin");
                Extensions.Install(Console.WriteLine);
                Check(Extensions.Ready(),"repair plugin");
            }
            Check(Dependencies.Items.Count==12&&Dependencies.Items.Values.All(x=>x.Length==12),"dependency schema");
            Check(Extensions.MaxDownload>=55000000,"Radmin allowed download size");
            Check(Install.Space(false)<Install.Space(true),"player vs host space");
            Reject(()=>Extensions.Download("http://localhost/test","",Store.FileAt("test"),x=>{}),"reject insecure origin");
            Check(Dependencies.Items["Radmin"][5].StartsWith("https://download.radmin-vpn.com/"),"VPN vendor");
            string vendor=Environment.GetEnvironmentVariable("FRIENDS_VENDOR");
            if(!String.IsNullOrEmpty(vendor)){
                foreach(string id in new[]{"Radmin","Steam","SteamCMD"}){
                    var dep=Dependencies.Items[id];
                    string path=Path.Combine(vendor,Path.GetFileName(dep[5]));
                    Check(Extensions.Hash(path)==dep[6],id+" bootstrap SHA");
                    if(id!="SteamCMD")Check(Install.Binary(path),id+" actual PE");
                    Extensions.Download(dep[5],dep[6],path,x=>{throw new Exception("unexpected download");});
                    Check(true,id+" verified cache reuse");
                }
            }
            File.WriteAllBytes(file,new byte[]{0xff,0x81,0x7b});
            Reject(()=>Profile.Read(file),"invalid encoding");
            new Profile{Port=27030}.Save(file+".bak");
            Check(Profile.LoadOrRecover(file).Port==27030&&Profile.Read(file).Port==27030,"restore config");
            Check(Directory.GetFiles(root,"profile.json.damaged-*").Length==1,"preserve corrupt original");
            Fixture(file,"");Reject(()=>Profile.Read(file),"empty profile");
            Check(Profile.LoadOrRecover(file).Port==27030,"recover empty config");
            using(var owner=new UdpClient(new IPEndPoint(IPAddress.Any,0))){
                int occupied=((IPEndPoint)owner.Client.LocalEndPoint).Port;
                Check(Network.Available(occupied)!=occupied,"UDP fallback");
                if(occupied<65504)Check(Server.SelectSteamPort(27015,occupied)!=occupied,"skip occupied Steam UDP port");
            }
            Check(Server.SelectSteamPort(26900)!=26900,"game and Steam ports never coincide");
            Reject(()=>Server.SelectSteamPort(65535,65535),"stop when auxiliary ports exhausted");
            int free=Network.Available(27099);Check(Network.Available(free)==free,"free port preserved");
            var valid=new Network.Reply{Name="FRIENDS CLASSIC",Protocol=48,Capacity=10,Password=1,Map="de_dust2"};
            Check(SystemTest.Matches(valid,new Profile()),"runner accepts matching response");
            valid.Password=0;Check(!SystemTest.Matches(valid,new Profile()),"reject unprotected instance");
            valid.Password=1;valid.Map="de_train";Check(!SystemTest.Matches(valid,new Profile()),"reject wrong map");
            var wire=new byte[]{255,255,255,255,73,48}.Concat(Encoding.ASCII.GetBytes("FRIENDS CLASSIC\0de_dust2\0cstrike\0CS\0")).Concat(new byte[]{10,0,0,10,0,100,119,1,1}).ToArray();
            Check(SystemTest.Matches(Network.Parse(wire),new Profile()),"A2S password field");
            if(!String.IsNullOrEmpty(cache)){
                Directory.Move(Extensions.Addons,Store.FileAt("addons-pending"));
                Extensions.Recover();
                Check(Extensions.Ready(),"recover interrupted addons move");
                string dll=Path.Combine(Extensions.Addons,"amxmodx/modules/fun_amxx.dll");
                File.AppendAllText(dll,"changed");Check(!Extensions.Ready(),"modified plugin dependency");
                Extensions.Install(x=>{});
                Check(Extensions.Ready(),"repair changed dependency");
            }
            using(var locked=File.Open(wav,FileMode.Open,FileAccess.ReadWrite,FileShare.None))
                Check(!Install.Binary(wav),"locked file does not crash discovery");
            string original=Store.Server;
            Store.TestServer=Path.Combine(root,"testserver");
            Check(Task.Run(()=>Store.Server).Result==original&&Store.Server!=original,"test path isolation");
            Store.TestServer=null;
            string origin8=Store.FileAt("source8"),copy8=Store.FileAt("copy8");
            string resource=Path.Combine("cstrike","maps","test.bsp");
            Fixture(Path.Combine(origin8,resource),"map");
            Fixture(Path.Combine(origin8,"logs","locked.log"));
            Fixture(Path.Combine(origin8,"crash.mdmp"));
            Fixture(Path.Combine(origin8,"steamapps","manifest"));
            Fixture(Path.Combine(origin8,"cstrike","friends.cfg"),"private");
            SystemTest.Copy(origin8,copy8);
            Check(File.ReadAllText(Path.Combine(copy8,resource))=="map"&&Directory.GetFiles(copy8,"*",SearchOption.AllDirectories).Length==1,"isolate game assets without logs, dumps, metadata or private profile");
            bool explained=false;
            try{SystemTest.Copy(origin8,copy8);}catch(SystemTest.CopyFailure e){explained=e.Message.Contains(resource)&&e.Message.Contains("0x")&&!e.Message.Contains(root);}
            Check(explained,"copy failure identifies relative file and code without profile path");
            SystemTest.Cleanup(copy8);
            Check(SystemTest.Explain(112).Contains("miejsca")&&SystemTest.Explain(32).Contains("zajęty"),"distinguish disk full from file lock");
            if(Dependencies.Windows){
                using(File.Open(Path.Combine(origin8,resource),FileMode.Open,FileAccess.Read,FileShare.None)){
                    bool locked=false;
                    try{SystemTest.Copy(origin8,copy8);}catch(SystemTest.CopyFailure e){locked=e.Message.Contains("zajęty")&&e.Message.Contains(resource);}
                    Check(locked,"Windows exclusive file lock reported");
                }
                SystemTest.Cleanup(copy8);
                SystemTest.Copy(origin8,copy8);
                Check(File.Exists(Path.Combine(copy8,resource)),"Windows retry after file unlock");
                SystemTest.Cleanup(copy8);
            }
            string report=SystemTest.Run(x=>{});
            string json=File.ReadAllText(Path.ChangeExtension(report,"json"));
            Check(File.Exists(report)&&json.Contains("BLOCKED")&&json.Contains("FAIL"),"HTML JSON missing server");
            Check(!json.Contains(root)&&!json.Contains(key),"diagnostic privacy");
            Check(Profile.Read(file).Port==27030,"runner preserves configuration");
            foreach(string m in Profile.Modes){
                var settings=new Profile();settings.Defaults(m);
                Check(Extensions.Needed(settings)==(Array.IndexOf(Profile.Modes,m)>=4)&&settings.Config(key).Contains("sv_lan 0"),"mode "+m);
            }
            File.Delete(file);
            Check(App.ParseInvite("127.0.0.1|test_pw1")[0]=="127.0.0.1:27015","invitation default port");
            Reject(()=>App.ParseInvite("127.0.0.1|test|more"),"reject malformed invite");
            Reject(()=>App.ParseInvite("127.0.0.1|a;quit"),"reject invalid invite password");
            Fixture(Path.Combine(local,"cstrike/liblist.gam"));
            Directory.CreateDirectory(Path.Combine(local,"cstrike/cl_dlls"));
            File.Copy(typeof(Tests).Assembly.Location,exe);
            File.Copy(exe,Path.Combine(local,"cstrike/cl_dlls/client.dll"));
            Store.Write(Store.FileAt("game.txt"),exe);
            App.VerifyLocal(exe,Extensions.Hash(exe));
            Reject(()=>App.VerifyLocal(exe,new string('0',64)),"reject altered local installer");
            Reject(()=>App.VerifyLocal(exe,""),"require independent checksum");
            if(Dependencies.Windows)Reject(()=>Dependencies.Publisher(exe),"reject unsigned local installer");
            using(var app=new App()){
                app.Show();Application.DoEvents();
                var buttons=app.Controls.OfType<FlowLayoutPanel>().First(x=>x.Dock==DockStyle.Left).Controls.OfType<Button>().ToList();
                var simple=app.Controls.OfType<FlowLayoutPanel>().First(x=>x.Dock==DockStyle.Fill);
                Check(buttons.Count(x=>x.Visible)==6,"simple navigation by default");
                foreach(var b in buttons.Where(x=>x.Visible)){
                    b.PerformClick();Application.DoEvents();
                    if(b.Text=="Start")Check(new[]{"Graj ze znajomymi","Utwórz serwer","Sprawdź i napraw","Jak zagrać?"}.All(t=>simple.Controls.OfType<Button>().Any(x=>x.Text==t)),"home actions and offline guide");
                    if(b.Text=="Dołącz")Shot(app,"docs/Join");
                    if(b.Text=="Moja gra"){simple.Controls.OfType<Button>().First(x=>x.Text=="Własny instalator").PerformClick();Shot(app,"docs/Game");}
                    if(b.Text=="Instrukcja"){Check(simple.Controls.OfType<ComboBox>().Single().Items.Count==8,"eight offline guide topics");Shot(app,"docs/Guide");}
                    if(b.Text=="Start"||b.Text=="Mój serwer"||b.Text=="Diagnostyka")
                        Check(simple.Controls.OfType<Button>().Any(x=>x.Text=="Graj u siebie"&&x.Enabled),"play locally from "+b.Text);
                    if(Environment.GetEnvironmentVariable("FRIENDS_SHOTS")=="yes"&&new[]{"Start","Mój serwer","Diagnostyka"}.Contains(b.Text)){
                        using(var image=new System.Drawing.Bitmap(app.ClientSize.Width,app.ClientSize.Height)){
                            using(var g=System.Drawing.Graphics.FromImage(image))g.CopyFromScreen(app.PointToScreen(System.Drawing.Point.Empty),System.Drawing.Point.Empty,app.ClientSize);
                            image.Save("docs/"+(b.Text=="Mój serwer"?"Host":b.Text)+".png",System.Drawing.Imaging.ImageFormat.Png);
                        }
                    }
                }
                buttons.First(x=>x.Text=="Diagnostyka").PerformClick();
                simple.Controls.OfType<Button>().First(x=>x.Text=="Test dwóch komputerów").PerformClick();
                Check(simple.Controls.OfType<Button>().Any(x=>x.Text=="Testuj zaproszenie"),"remote invite test");
                buttons.First(x=>x.Text=="Diagnostyka").PerformClick();
                simple.Controls.OfType<Button>().First(x=>x.Text=="Ustawienia sieci").PerformClick();
                Shot(app,"docs/Vpn");
                buttons.First(x=>x.Text=="Diagnostyka").PerformClick();
                var toggle=simple.Controls.OfType<CheckBox>().Single();
                toggle.Checked=true;Application.DoEvents();
                Check(buttons.Count(x=>x.Visible)==12&&File.ReadAllText(Store.FileAt("advanced.txt"))=="1","advanced navigation persists");
                foreach(var b in buttons){
                    b.PerformClick();Application.DoEvents();
                    Shot(app,Path.Combine(Path.GetTempPath(),"review-"+buttons.IndexOf(b)));
                    if(Environment.GetEnvironmentVariable("FRIENDS_SHOTS")=="yes"&&new[]{"Muzyka i efekty","Tryby gry"}.Contains(b.Text)){
                        using(var image=new System.Drawing.Bitmap(app.ClientSize.Width,app.ClientSize.Height)){
                            using(var g=System.Drawing.Graphics.FromImage(image))g.CopyFromScreen(app.PointToScreen(System.Drawing.Point.Empty),System.Drawing.Point.Empty,app.ClientSize);
                            image.Save("docs/"+b.Text.Replace(" ","-")+".png",System.Drawing.Imaging.ImageFormat.Png);
                        }
                    }
                }
                Check(buttons.Count==12,"navigation smoke");
                var page=app.Controls.OfType<FlowLayoutPanel>().First(x=>x.Dock==DockStyle.Fill);
                buttons.First(x=>x.Text=="Hostuj serwer").PerformClick();
                var options=page.Controls.OfType<CheckBox>().ToList();
                Check(options.Count>=2&&options.All(x=>x.Height>=x.Font.Height+6),"host checkbox height at current DPI");
                buttons.First(x=>x.Text=="Start").PerformClick();
                Check(page.Controls.OfType<Button>().Count(x=>x.Text=="Wybierz folder gry"||x.Text=="Hostuj serwer"||x.Text=="Sprawdź i napraw"||x.Text=="Graj ze znajomymi")==3,"three main actions");
                page.Controls.OfType<Button>().First(x=>x.Text=="Sprawdź i napraw").PerformClick();
                Check(page.Controls.OfType<Button>().Any(x=>x.Text=="URUCHOM PEŁNY TEST SYSTEMU"),"runner available");
                page.Controls.OfType<Button>().First(x=>x.Text=="Sieć VPN").PerformClick();
                Check(page.Controls.OfType<Button>().Any(x=>x.Text=="Zainstaluj VPN"),"VPN panel");
                buttons.First(x=>x.Text=="Ustawienia").PerformClick();
                Check(page.Controls.OfType<ComboBox>().Any(x=>x.SelectedIndex==0&&x.Items.Count==4),"default full setup");
                app.Close();
            }
            using(var again=new App()){
                again.Show();Application.DoEvents();
                var menu=again.Controls.OfType<FlowLayoutPanel>().First(x=>x.Dock==DockStyle.Left);
                Check(menu.Controls.OfType<Button>().Count(x=>x.Visible)==12,"restore advanced mode");
                menu.Controls.OfType<Button>().First(x=>x.Text=="Diagnostyka").PerformClick();
                again.Controls.OfType<FlowLayoutPanel>().First(x=>x.Dock==DockStyle.Fill).Controls.OfType<CheckBox>().Single().Checked=false;
                Check(menu.Controls.OfType<Button>().Count(x=>x.Visible)==6&&File.ReadAllText(Store.FileAt("advanced.txt"))=="0","restore simple mode");
                again.Close();
            }
            Console.WriteLine(count+" passed");
        }finally{Directory.Delete(root,true);}
    }
}
