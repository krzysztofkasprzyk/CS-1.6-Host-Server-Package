using System;
using System.IO;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Linq;

class Server {
    Process child;
    public bool Minimize;
    public DateTime Started;
    public int SteamPort {get;private set;}
    public static int SelectSteamPort(int gamePort,int first=26900){
        for(int i=0;i<32&&first+i<=65535;i++){
            int candidate=first+i;
            if(candidate==gamePort)continue;
            try{Network.Free(candidate);return candidate;}
            catch(System.Net.Sockets.SocketException){}
        }
        throw new IOException("Brak wolnego portu pomocniczego Steam. Zamknij poprzedni serwer HLDS i spróbuj ponownie.");
    }
    public static bool SameServerRunning(){
        if(!Dependencies.Windows)return false;
        string expected=Path.GetFullPath(Path.Combine(Store.Server,"hlds.exe"));
        bool found=false;
        foreach(var p in Process.GetProcessesByName("hlds"))using(p){
            try{if(String.Equals(p.MainModule.FileName,expected,StringComparison.OrdinalIgnoreCase))found=true;}
            catch(System.ComponentModel.Win32Exception){}catch(InvalidOperationException){}
        }
        return found;
    }
    public static void CheckStopped(){
        if(SameServerRunning())throw new InvalidOperationException("HLDS z tego folderu nadal działa. Zamknij poprzednią konsolę serwera i ewentualne okno błędu, potem spróbuj ponownie.");
    }
    DateTime sample;
    TimeSpan previous;
    public string Metrics(){
        child.Refresh();
        var now=DateTime.UtcNow;var cpu=child.TotalProcessorTime;
        double use=(cpu-previous).TotalMilliseconds/Math.Max(1,(now-sample).TotalMilliseconds)/Environment.ProcessorCount;
        previous=cpu;sample=now;
        return "CPU "+use.ToString("P0")+"    RAM "+child.WorkingSet64/1048576+" MB    Uptime "+(now-Started).ToString(@"hh\:mm\:ss");
    }
    public Profile Active;
    public string Secret;
    public bool Running {get{return child!=null&&!child.HasExited;}}
    public bool TryAdoptTestProcess(){
        if(Store.TestServer==null||child==null||Running)return false;
        string expected=Path.GetFullPath(Path.Combine(Store.TestServer,"hlds.exe"));
        foreach(var candidate in Process.GetProcessesByName("hlds")){
            try{
                if(String.Equals(candidate.MainModule.FileName,expected,StringComparison.OrdinalIgnoreCase)){
                    child.Dispose();child=candidate;return true;
                }
            }catch(System.ComponentModel.Win32Exception){}catch(InvalidOperationException){}
            candidate.Dispose();
        }
        return false;
    }
    public void Start(Profile profile,string password,bool localOnly=false){
        if(Running)throw new Exception("Serwer już działa.");
        if(child!=null){child.Dispose();child=null;}
        CheckStopped();
        string config=profile.Config(password);
        if(!Install.Ready()||!File.Exists(Path.Combine(Store.Mod,"maps",profile.Map+".bsp")))
            throw new Exception("Brakuje serwera lub mapy. Użyj instalacji HLDS.");
        MapsIO.Check(profile.Map);
        Network.Free(profile.Port);
        SteamPort=SelectSteamPort(profile.Port);
        File.Delete(Path.Combine(Store.Mod,"friends-ready.txt"));
        if(Extensions.Needed(profile)){
            if(!Extensions.Ready())throw new Exception("Napraw dodatki przed startem.");
            var lines=profile.Audio?Clips.Lines():new string[0];
            if(lines.Any(x=>!File.Exists(Clips.FileFor(x))))throw new Exception("Brakuje nagrania z playlisty.");
            Store.Write(Path.Combine(Store.Mod,"friends-mode.txt"),profile.ModeIndex+"\n"+String.Join("\n",lines)+"\n");
        }
        Store.Write(Path.Combine(Store.Mod,"friends.cfg"),config);
        string args=(localOnly?"-condebug +ip 127.0.0.1 ":"")+(Extensions.Needed(profile)?"-dll addons/metamod/metamod.dll ":"")+"-console -game cstrike -strictportbind -nomaster -norestart -sport "+SteamPort+" -port "+profile.Port+
            " +sv_lan "+(profile.LAN?"1":"0")+" +maxplayers "+profile.Slots+" +servercfgfile friends.cfg +exec friends.cfg +map "+profile.Map;
        Store.Log("HLDS UDP "+profile.Port+" Steam UDP "+SteamPort+" LAN "+profile.LAN);
        child=Process.Start(new ProcessStartInfo(Path.Combine(Store.Server,"hlds.exe"),args){
            WorkingDirectory=Store.Server,UseShellExecute=localOnly||Minimize,WindowStyle=Minimize?ProcessWindowStyle.Minimized:ProcessWindowStyle.Normal});
        Started=sample=DateTime.UtcNow;previous=TimeSpan.Zero;Active=profile;Secret=password;
    }
    // Windows HLDS uses console input records rather than a redirected pipe.
    [StructLayout(LayoutKind.Explicit,Size=20)]
    struct Input {
        [FieldOffset(0)]public short Type;
        [FieldOffset(4)]public int Down;
        [FieldOffset(8)]public short Repeat;
        [FieldOffset(10)]public short Key;
        [FieldOffset(14)]public ushort Character;
    }
    [DllImport("kernel32.dll")]static extern bool AttachConsole(int pid);
    [DllImport("kernel32.dll")]static extern bool FreeConsole();
    [DllImport("kernel32.dll")]static extern IntPtr GetStdHandle(int id);
    [DllImport("kernel32.dll")]static extern bool WriteConsoleInputW(IntPtr handle,Input[] data,int size,out int count);
    public void Command(string command){
        if(!Running||!AttachConsole(child.Id))throw new Exception("Brak dostępu do konsoli HLDS. Użyj jej okna.");
        try{
            var input=(command+"\r").SelectMany(c=>new[]{1,0}.Select(d=>new Input{Type=1,Repeat=1,Down=d,Character=c,Key=(short)(c=='\r'?13:0)})).ToArray();
            int count;
            if(!WriteConsoleInputW(GetStdHandle(-10),input,input.Length,out count)||count!=input.Length)
                throw new Exception("Nie udało się wpisać komendy.");
        }finally{FreeConsole();}
    }
    public void Stop(){
        StopChild();
        // Only a private diagnostic copy may own a relaunched engine.
        if(Store.TestServer!=null){
            string expected=Path.GetFullPath(Path.Combine(Store.TestServer,"hlds.exe"));
            foreach(var candidate in Process.GetProcessesByName("hlds"))using(candidate){
                try{
                    if(String.Equals(candidate.MainModule.FileName,expected,StringComparison.OrdinalIgnoreCase)){
                        candidate.Kill();candidate.WaitForExit(5000);
                    }
                }catch(System.ComponentModel.Win32Exception){}catch(InvalidOperationException){}
            }
        }
    }
    void StopChild(){
        if(child==null)return;
        if(!Running){child.Dispose();child=null;return;}
        try{Command("quit");}catch(Exception){if(!Running){child.Dispose();child=null;return;}}
        if(!child.WaitForExit(3000)){child.Kill();child.WaitForExit();}
        child.Dispose();child=null;
    }
}
