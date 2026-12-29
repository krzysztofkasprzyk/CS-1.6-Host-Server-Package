using System;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Reflection;
using System.Security.Cryptography;
using System.Linq;
using System.Threading;

static class Extensions {
    const string AM="https://www.amxmodx.org/amxxdrop/1.10/amxmodx-1.10.0-git5491-";
    static readonly string[,] Packages={
        {"https://github.com/rehlds/Metamod-R/releases/download/1.3.0.149/metamod-bin-1.3.0.149.zip","ede7f59c4e0220afe8c02aa348a130cce527f87d36ffdb674e37a501ce57be94"},
        {AM+"base-windows.zip","31187b0cfd06ef8b6a39a68fd3bfb0212d4806003d378e315ec41b3ebfe43947"},
        {AM+"cstrike-windows.zip","9e0390536d87036c0031e99838c327d5dee8a709f01dc2981e0acb8c06a6d5bd"}
    };
    public static string Addons{get{return Path.Combine(Store.Mod,"addons");}}
    public static bool Needed(Profile p){return p.ModeIndex>=4||p.Audio;}
    public static string Hash(string path){
        using(var sha=SHA256.Create())using(var f=File.OpenRead(path))return BitConverter.ToString(sha.ComputeHash(f)).Replace("-","").ToLowerInvariant();
    }
    static string Archive(int i){return Store.FileAt(Packages[i,1]+".zip");}
    public static void Download(string url,string hash,string path,Action<string> progress){
        if(File.Exists(path)&&Hash(path)==hash)return;
        ServicePointManager.SecurityProtocol=SecurityProtocolType.Tls12;
        string tmp=path+".part";
        for(int i=1;i<=3;i++){
            try{
                long offset=File.Exists(tmp)?new FileInfo(tmp).Length:0;
                var r=(HttpWebRequest)WebRequest.Create(url);r.Timeout=20000;r.ReadWriteTimeout=30000;
                if(offset>0)r.AddRange(offset);
                using(var reply=(HttpWebResponse)r.GetResponse()){
                    if(reply.ResponseUri.Scheme!="https")throw new InvalidDataException("Wymagany HTTPS.");
                    if(reply.StatusCode!=HttpStatusCode.PartialContent)offset=0;
                    using(var f=new FileStream(tmp,offset==0?FileMode.Create:FileMode.Append))
                    using(var input=reply.GetResponseStream()){
                        byte[] b=new byte[65536];int n;
                        while((n=input.Read(b,0,b.Length))>0){
                            f.Write(b,0,n);
                            if(f.Length>32000000)throw new InvalidDataException("Zbyt duża paczka.");
                            progress("Pobieranie "+Path.GetFileName(url)+"  •  "+f.Length/1024+" KB");
                        }
                    }
                }
                if(Hash(tmp)!=hash){File.Delete(tmp);throw new InvalidDataException("Suma SHA-256 nie zgadza się. Zatrzymano instalację.");}
                if(File.Exists(path))File.Replace(tmp,path,null);else File.Move(tmp,path);
                return;
            }catch(WebException e){
                var reply=e.Response as HttpWebResponse;
                if(reply!=null){if((int)reply.StatusCode==416)File.Delete(tmp);reply.Close();}
                if(i==3)throw;
                Thread.Sleep(500*i);
            }
        }
    }
    static string[] Required={"metamod/metamod.dll","metamod/plugins.ini","amxmodx/dlls/amxmodx_mm.dll","amxmodx/modules/fun_amxx.dll",
        "amxmodx/modules/fakemeta_amxx.dll","amxmodx/modules/cstrike_amxx.dll","amxmodx/modules/hamsandwich_amxx.dll","amxmodx/plugins/friends.amxx","amxmodx/configs/plugins.ini","amxmodx/configs/core.ini"};
    public static bool Ready(){
        if(!Steam.Complete(Addons,Required))return false;
        string manifest=Path.Combine(Addons,"friends.sha256");
        return File.Exists(manifest)&&File.ReadAllText(manifest)==Manifest(Addons);
    }
    static string Manifest(string dir){return "0.2.0-rc.1\n"+String.Join("\n",Required.Select(x=>Hash(Path.Combine(dir,x))));}
    public static void Install(Action<string> progress){
        Directory.CreateDirectory(Store.Mod);
        if(Directory.Exists(Addons)&&!File.Exists(Path.Combine(Addons,"friends.sha256"))&&Directory.EnumerateFileSystemEntries(Addons).Any())
            throw new Exception("Wykryto obce dodatki. Zachowano je. Użyj czystej instalacji HLDS.");
        string stage=Store.FileAt("build-"+Guid.NewGuid().ToString("N"));
        string dir=Path.Combine(stage,"addons");
        Directory.CreateDirectory(dir);
        try{
            for(int i=0;i<3;i++){
                string zip=Archive(i);
                Download(Packages[i,0],Packages[i,1],zip,progress);
                using(var archive=ZipFile.OpenRead(zip))foreach(var e in archive.Entries){
                    string name=e.FullName.Replace('\\','/');
                    if(!name.StartsWith("addons/",StringComparison.Ordinal)||name.Contains("..")||name.Contains(":")||name.EndsWith("/")||
                       name.Contains("/scripting/")||name.Contains("/plugins/")||name.EndsWith(".so"))continue;
                    string dest=Path.Combine(stage,name);
                    Directory.CreateDirectory(Path.GetDirectoryName(dest));e.ExtractToFile(dest,true);
                }
            }
            string plugins=Directory.CreateDirectory(Path.Combine(dir,"amxmodx/plugins")).FullName;
            using(var src=Assembly.GetExecutingAssembly().GetManifestResourceStream("friends.amxx"))
            using(var f=File.Create(Path.Combine(plugins,"friends.amxx")))src.CopyTo(f);
            File.WriteAllText(Path.Combine(dir,"metamod/plugins.ini"),"win32 addons/amxmodx/dlls/amxmodx_mm.dll\n");
            File.WriteAllText(Path.Combine(dir,"amxmodx/configs/plugins.ini"),"friends.amxx\n");
            File.WriteAllText(Path.Combine(dir,"friends.sha256"),Manifest(dir));
            string backup=Store.FileAt("addons-"+Guid.NewGuid().ToString("N"));
            if(Directory.Exists(Addons))Directory.Move(Addons,backup);
            try{Directory.Move(dir,Addons);}
            catch{if(Directory.Exists(backup))Directory.Move(backup,Addons);throw;}
        }finally{Directory.Delete(stage,true);}
    }
}
