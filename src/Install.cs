using System;
using System.IO;
using System.IO.Compression;

using System.Diagnostics;
using System.Security.Cryptography;

static class Install {
    static string Url{get{return Dependencies.Items["SteamCMD"][5];}}
    static string Hash{get{return Dependencies.Items["SteamCMD"][6];}}
    public static long Space(bool fresh){return fresh?2147483648L:67108864L;}
    public static void Storage(bool hosting){
        string path=Store.FileAt(Guid.NewGuid().ToString("N"));using(File.Create(path)){}File.Delete(path);
        var drive=new DriveInfo(Path.GetPathRoot(Store.Root));
        long required=Space(hosting&&!Ready());
        if(drive.AvailableFreeSpace<required)throw new IOException("Potrzebne wolne miejsce: "+required/1048576+" MB.");
    }
    public static string Cmd{get{return Store.FileAt("SteamCMD/steamcmd.exe");}}
    public static bool Binary(string file){
        try{return PeHeader(file);}
        catch(IOException){return false;}
        catch(UnauthorizedAccessException){return false;}
    }
    static bool PeHeader(string file){
        if(!File.Exists(file))return false;
        using(var r=new BinaryReader(File.Open(file,FileMode.Open,FileAccess.Read,FileShare.ReadWrite))){
            if(r.BaseStream.Length<1024||r.ReadInt16()!=0x5a4d)return false;
            r.BaseStream.Position=60;int offset=r.ReadInt32();
            if(offset<64||offset>r.BaseStream.Length-4)return false;
            r.BaseStream.Position=offset;return r.ReadInt32()==0x4550;
        }
    }
    internal static readonly string[] RuntimeFiles={"FileSystem_Stdio.dll","Steam.dll","steamclient.dll","steam_api.dll","tier0_s.dll","vstdlib_s.dll","tier0.dll","vstdlib.dll"};
    public static string MissingRuntime(){
        foreach(string name in RuntimeFiles)
            if(!Binary(Path.Combine(Store.Server,name)))return name;
        return null;
    }
    public static bool Ready(){
        return Binary(Path.Combine(Store.Server,"hlds.exe"))&&Binary(Path.Combine(Store.Mod,"dlls/mp.dll"))&&Binary(Path.Combine(Store.Server,"swds.dll"))&&MissingRuntime()==null&&Steam.Complete(Store.Server,"hlds.exe","swds.dll","valve/liblist.gam","cstrike/liblist.gam","cstrike/dlls/mp.dll","cstrike/maps/de_dust2.bsp");
    }
    public static void Verify(string zip){
        using(var sha=SHA256.Create())
        using(var f=File.OpenRead(zip))
            if(BitConverter.ToString(sha.ComputeHash(f)).Replace("-","").ToLowerInvariant()!=Hash)
                throw new Exception("Inna suma SteamCMD. Pobieranie zatrzymano. Sprawdź aktualizację launchera.");
    }
    public static void Run(Action<string> progress){
        Server.CheckStopped();
        Directory.CreateDirectory(Store.Server);
        string dir=Directory.CreateDirectory(Store.FileAt("SteamCMD")).FullName;
        string exe=Path.Combine(dir,"steamcmd.exe"),zip=exe+".zip";
        if(!Binary(exe)){
            Extensions.Download(Url,Hash,zip,progress);
            Verify(zip);
            string tmp=exe+".new";
            using(var archive=ZipFile.OpenRead(zip))archive.GetEntry("steamcmd.exe").ExtractToFile(tmp,true);
            if(!Binary(tmp))throw new InvalidDataException("Nieprawidłowy SteamCMD.");
            if(File.Exists(exe))File.Replace(tmp,exe,exe+".bak");else File.Move(tmp,exe);
        }
        Validate(dir,exe,progress);
    }
    static void Validate(string dir,string exe,Action<string> progress){
        for(int i=1;i<=4;i++){
            progress("SteamCMD • próba "+i+"/4. Trwa instalacja i weryfikacja…");
            var psi=new ProcessStartInfo(exe,"+@ShutdownOnFailedCommand 1 +@NoPromptForPassword 1 +force_install_dir \""+Store.Server+"\" +login anonymous +app_set_config 90 mod cstrike +app_update 90 validate +quit"){
                WorkingDirectory=dir,UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true,RedirectStandardError=true};
            using(var p=new Process{StartInfo=psi}){
                DataReceivedEventHandler line=(o,e)=>{if(!String.IsNullOrWhiteSpace(e.Data))progress(e.Data.Trim());};
                p.OutputDataReceived+=line;p.ErrorDataReceived+=line;
                p.Start();p.BeginOutputReadLine();p.BeginErrorReadLine();
                if(!p.WaitForExit(1800000)){p.Kill();throw new TimeoutException("Przekroczono 30 minut. Ponów instalację.");}
                p.WaitForExit();
                if(p.ExitCode==0&&Ready())return;
            }
        }
        string missing=MissingRuntime();
        if(missing!=null)throw new IOException("SteamCMD nie przywrócił "+missing+". Sprawdź Historię ochrony Windows i logi SteamCMD. Nie pobieraj osobnych DLL.");
        throw new Exception("Niekompletny HLDS. Sprawdź Internet, wolne miejsce i logi SteamCMD. Ponów instalację.");
    }
}
