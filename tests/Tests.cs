using System;
using System.IO;
using System.Text;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.Windows.Forms;

class Tests {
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
        string root=Directory.CreateDirectory(Path.Combine(Path.GetTempPath(),"Łódź ą "+Guid.NewGuid())).FullName;
        Store.Root=root;
        try{
            Check(!Install.Ready()&&Steam.Detect(null)==null,"no Steam or HLDS");
            string lib=Store.FileAt("Dysk dwa");
            Fixture(Store.FileAt("steamapps/libraryfolders.vdf"),"\"path\" \""+lib.Replace("\\","\\\\")+"\"");
            Fixture(Path.Combine(lib,"steamapps/appmanifest_10.acf"),"\"installdir\" \"CS coś\"");
            string game=Path.Combine(lib,"steamapps/common/CS coś");
            Fixture(Path.Combine(game,"hl.exe"));Fixture(Path.Combine(game,"cstrike/liblist.gam"));
            Check(Steam.Detect(root)==null,"incomplete client");
            Fixture(Path.Combine(game,"cstrike/cl_dlls/client.dll"));
            Check(Path.GetFullPath(Steam.Detect(root))==Path.GetFullPath(game),"external Steam library + Unicode");
            string file=Store.FileAt("profile.json");
            var p=new Profile();string key=Store.Password();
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
            using(var app=new App()){
                app.Show();Application.DoEvents();
                var buttons=app.Controls.OfType<FlowLayoutPanel>().First(x=>x.Dock==DockStyle.Left).Controls.OfType<Button>().ToList();
                foreach(var b in buttons){b.PerformClick();Application.DoEvents();}
                Check(buttons.Count==8,"navigation smoke");app.Close();
            }
            Console.WriteLine(count+" passed");
        }finally{Directory.Delete(root,true);}
    }
}
