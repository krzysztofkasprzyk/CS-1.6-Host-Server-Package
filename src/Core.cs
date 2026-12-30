using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Diagnostics;
using System.Security.Cryptography;
using System.Web.Script.Serialization;
using Microsoft.Win32;

public class Profile {
    public int Version=1, Port=27015, Slots=10;
    public string Map="de_dust2", Mode="Classic";
    public static readonly string[] Modes={"Classic","Competitive 5v5","Casual","Low Gravity","Only AWP","Only Deagle","Only Pistols","Knife Only","Random Weapons","Only Headshots","One Shot One Kill","Team Deathmatch","GunGame"};
    public int ModeIndex {get{return Array.IndexOf(Modes,Mode);}}
    public string Name="Friends";
    public int Minutes=30,Rounds=0,Freeze=5,Money=800,Gravity=800,Speed=320,Limit=2;
    public decimal Round=2.5m,Buy=1.5m;
    public bool Friendly, Balance=true, Voice=true, Spectators=true, Audio;
    public void Defaults(string mode){
        Mode=mode;
        if(mode==Modes[1]){Slots=10;Freeze=10;Round=1.75m;Friendly=true;Rounds=30;Minutes=0;}
        if(mode==Modes[2]){Freeze=2;Round=3;Money=16000;Minutes=25;}
        if(mode=="Low Gravity")Gravity=350;
    }
    public void Check(){
        if(Version!=1 || Port<1024 || Port>65535 || Slots<2 || Slots>32 ||
           ModeIndex<0 || !ValidMap(Map) || (Mode==Modes[1] && Slots!=10))
            throw new Exception("Sprawdź profil, mapę i port. 5v5 wymaga 10 miejsc.");
        if(String.IsNullOrWhiteSpace(Name)||!Regex.IsMatch(Name,@"\A[a-zA-Z0-9 _.-]{1,32}\z"))
            throw new Exception("Nazwa serwera wymaga 1–32 znaków ASCII, bez poleceń.");
        if(Minutes<0||Minutes>180||Rounds<0||Rounds>100||Freeze<0||Freeze>60||Money<800||Money>16000||
           Gravity<100||Gravity>1600||Speed<100||Speed>1000||Limit<0||Limit>16||Round<1||Round>9||Buy<0.25m||Buy>9)
            throw new Exception("Parametry rundy poza zakresem. Przywróć ustawienia trybu.");
    }
    public static bool ValidMap(string name){return Regex.IsMatch(name??"", @"\A[a-zA-Z0-9_-]{1,48}\z");}
    public string Config(string secret){
        Check();
        if(!Regex.IsMatch(secret??"", @"\A[A-Za-z0-9_-]{8,30}\z"))
            throw new Exception("Hasło wymaga 8–30 znaków ASCII (litery, cyfry, _ lub -).");
        return String.Format(System.Globalization.CultureInfo.InvariantCulture,
            "hostname \"{0}\"\nsv_lan 0\nrcon_password \"\"\nsv_password \"{1}\"\nlog on\nsv_allowdownload 1\n"+
            "mp_freezetime {2}\nmp_roundtime {3}\nmp_friendlyfire {4}\nmp_startmoney {5}\nmp_maxrounds {6}\nmp_timelimit {7}\n"+
            "mp_buytime {8}\nmp_autoteambalance {9}\nmp_limitteams {10}\nallow_spectators {11}\nsv_voiceenable {12}\nsv_gravity {13}\nsv_maxspeed {14}\n",
            Name,secret,Freeze,Round,Friendly?1:0,Money,Rounds,Minutes,Buy,Balance?1:0,Limit,Spectators?1:0,Voice?1:0,Gravity,Speed);
    }
    public static Profile Read(string file){
        if(new FileInfo(file).Length>32768)throw new InvalidDataException("Profil przekracza 32 KB.");
        var json=File.ReadAllText(file,new System.Text.UTF8Encoding(false,true));
        if(!Regex.IsMatch(json,"\"Version\"\\s*:")) throw new Exception("Brakuje wersji profilu.");
        var p=new JavaScriptSerializer().Deserialize<Profile>(json);
        if(json.IndexOf("\"Freeze\"",StringComparison.Ordinal)<0)p.Defaults(p.Mode);
        p.Check();return p;
    }
    public static Profile LoadOrRecover(string file){
        try{return Read(file);}
        catch(Exception){
            var good=Read(file+".bak");
            string damaged=file+".damaged-"+Guid.NewGuid().ToString("N");
            File.Copy(file,damaged);
            var temp=file+".restore";File.Copy(file+".bak",temp,true);File.Replace(temp,file,null);
            return good;
        }
    }
    public void Save(string file){Check();Store.Write(file,new JavaScriptSerializer().Serialize(this));}
}
static class Store {
    public static string Root=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Friends16");
    [ThreadStatic] public static string TestServer;
    public static string Server { get{return TestServer??Path.Combine(Root,"HLDS");} }
    public static string Mod { get{return Path.Combine(Server,"cstrike");} }
    public static string FileAt(string name){return Path.Combine(Root,name);}
    public static void Write(string file,string content){
        string temp=file+"."+Guid.NewGuid().ToString("N");
        File.WriteAllText(temp,content);
        if(File.Exists(file)) File.Replace(temp,file,file+".bak");
        else File.Move(temp,file);
    }
    public static void Log(string message){
        try{
            string f=FileAt("launcher.log");
            if(File.Exists(f)&&new FileInfo(f).Length>262144){File.Delete(f+".old");File.Move(f,f+".old");}
            File.AppendAllText(f,DateTime.Now+" "+message+Environment.NewLine);
        }catch(IOException){}catch(UnauthorizedAccessException){}
    }
    public static string Password(){
        byte[] bytes=new byte[9];
        using(var rng=RandomNumberGenerator.Create())rng.GetBytes(bytes);
        return BitConverter.ToString(bytes).Replace("-","");
    }
}
static class Steam {
    public static string Find(){
        foreach(string dir in new[]{Registry.GetValue(@"HKEY_CURRENT_USER\Software\Valve\Steam","SteamPath",null) as string,
            Registry.GetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\WOW6432Node\Valve\Steam","InstallPath",null) as string,
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),"Steam")}){
            if(dir!=null && File.Exists(Path.Combine(dir,"steam.exe")))return dir;
        }
        return null;
    }
    public static bool Complete(string dir,params string[] files){
        return !String.IsNullOrEmpty(dir)&&files.All(f=>File.Exists(Path.Combine(dir,f))&&new FileInfo(Path.Combine(dir,f)).Length>0);
    }
    public static bool ValidClient(string dir){return Game(dir)&&Install.Binary(Path.Combine(dir,"hl.exe"))&&Install.Binary(Path.Combine(dir,"cstrike/cl_dlls/client.dll"));}
    public static bool Game(string dir){return Complete(dir,"hl.exe","cstrike/liblist.gam","cstrike/cl_dlls/client.dll");}
    public static string Detect(string steam){return Games(steam).FirstOrDefault();}
    public static IEnumerable<string> Games(string steam){
        if(steam==null)yield break;
        var dirs=new List<string>{steam};
        string vdf=Path.Combine(steam,"steamapps","libraryfolders.vdf");
        if(File.Exists(vdf))foreach(Match m in Regex.Matches(File.ReadAllText(vdf),@"""(?:path|\d+)""\s+""([^""]+)""")){
            string d=m.Groups[1].Value.Replace(@"\\",@"\");
            if(Path.IsPathRooted(d))dirs.Add(d);
        }
        foreach(string d in dirs){
            string apps=Path.Combine(d,"steamapps"),manifest=Path.Combine(apps,"appmanifest_10.acf");
            string folder="Half-Life";
            if(File.Exists(manifest)){
                Match m=Regex.Match(File.ReadAllText(manifest),@"""installdir""\s+""([^""]+)""");
                if(m.Success)folder=m.Groups[1].Value;
            }
            string game=Path.Combine(apps,"common",folder);
            if(File.Exists(manifest)&&Game(game))yield return game;
        }
    }
    public static void Open(string uri){Process.Start(new ProcessStartInfo(uri){UseShellExecute=true});}
    public static void Play(string target,string password){
        string root=Find();
        if(root==null)throw new Exception("Zainstaluj Steam i zaloguj się.");
        string args="-applaunch 10";
        if(target!=""){
            if(!Regex.IsMatch(password,@"\A[A-Za-z0-9_-]{0,30}\z"))throw new Exception("Nieprawidłowe hasło.");
            args+=" +password \""+password+"\" +connect "+Network.Address(target);
        }
        Process.Start(Path.Combine(root,"steam.exe"),args);
    }
}
