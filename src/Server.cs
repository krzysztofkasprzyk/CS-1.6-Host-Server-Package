using System;
using System.IO;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Linq;

class Server {
    Process child;
    public Profile Active;
    public string Secret;
    public bool Running {get{return child!=null&&!child.HasExited;}}
    public void Start(Profile profile,string password){
        if(Running)throw new Exception("Serwer już działa.");
        string config=profile.Config(password);
        if(!Install.Ready()||!File.Exists(Path.Combine(Store.Mod,"maps",profile.Map+".bsp")))
            throw new Exception("Brakuje serwera lub mapy. Użyj instalacji HLDS.");
        Network.Free(profile.Port);
        Store.Write(Path.Combine(Store.Mod,"friends.cfg"),config);
        string args="-console -game cstrike -strictportbind -nomaster -port "+profile.Port+
            " -maxplayers "+profile.Slots+" +servercfgfile friends.cfg +exec friends.cfg +map "+profile.Map;
        child=Process.Start(new ProcessStartInfo(Path.Combine(Store.Server,"hlds.exe"),args){
            WorkingDirectory=Store.Server,UseShellExecute=false});
        Active=profile;Secret=password;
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
        if(!Running)return;
        try{Command("quit");}catch(Exception){if(!Running)return;}
        if(!child.WaitForExit(3000)){child.Kill();child.WaitForExit();}
        child.Dispose();child=null;
    }
}
