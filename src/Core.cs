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
    public static readonly string[] Modes={"Classic","Competitive 5v5","Casual"};
    public void Check(){
        if(Version!=1 || Port<1024 || Port>65535 || Slots<2 || Slots>32 ||
           !Modes.Contains(Mode) || !ValidMap(Map) || (Mode==Modes[1] && Slots!=10))
            throw new Exception("Sprawdź profil, mapę i port. 5v5 wymaga 10 miejsc.");
    }
    public static bool ValidMap(string name){return Regex.IsMatch(name??"", @"\A[a-zA-Z0-9_-]{1,48}\z");}
    public string Config(string secret){
        Check();
        if(!Regex.IsMatch(secret??"", @"\A[A-Za-z0-9_-]{8,30}\z"))
            throw new Exception("Hasło wymaga 8–30 znaków ASCII (litery, cyfry, _ lub -).");
        string rules=Mode==Modes[1]?"mp_freezetime 10\nmp_roundtime 1.75\nmp_friendlyfire 1\nmp_startmoney 800\nmp_maxrounds 30\nmp_timelimit 0":
            Mode==Modes[2]?"mp_freezetime 2\nmp_roundtime 3\nmp_friendlyfire 0\nmp_startmoney 16000\nmp_maxrounds 0\nmp_timelimit 25":
            "mp_freezetime 5\nmp_roundtime 2.5\nmp_friendlyfire 0\nmp_startmoney 800\nmp_maxrounds 0\nmp_timelimit 30";
        return "hostname \"Friends | "+Mode+"\"\nsv_lan 0\nrcon_password \"\"\nsv_password \""+secret+"\"\nlog on\n"+rules+"\n";
    }
    public static Profile Read(string file){
        var json=File.ReadAllText(file);
        if(!Regex.IsMatch(json,"\"Version\"\\s*:")) throw new Exception("Brakuje wersji profilu.");
        var p=new JavaScriptSerializer().Deserialize<Profile>(json);
        p.Check();return p;
    }
    public void Save(string file){Check();Store.Write(file,new JavaScriptSerializer().Serialize(this));}
}
static class Store {
    public static string Root=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Friends16");
    public static string Server { get{return Path.Combine(Root,"HLDS");} }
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
    public static bool Game(string dir){return Complete(dir,"hl.exe","cstrike/liblist.gam","cstrike/cl_dlls/client.dll");}
    public static string Detect(string steam){
        if(steam==null)return null;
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
            if(Game(game))return game;
        }
        return null;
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
