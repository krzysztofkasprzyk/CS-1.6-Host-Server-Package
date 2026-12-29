using System;
using System.IO;
using System.IO.Compression;
using System.Net;
using System.Diagnostics;
using System.Security.Cryptography;

static class Install {
    const string Url="https://steamcdn-a.akamaihd.net/client/installer/steamcmd.zip";
    const string Hash="7669b170dee42db8ee2273775ed7dfb2d173bdba1b849f70d2c7b379290bce13";
    public static bool Ready(){
        return Steam.Complete(Store.Server,"hlds.exe","swds.dll","valve/liblist.gam","cstrike/liblist.gam","cstrike/dlls/mp.dll","cstrike/maps/de_dust2.bsp");
    }
    public static void Verify(string zip){
        using(var sha=SHA256.Create())
        using(var f=File.OpenRead(zip))
            if(BitConverter.ToString(sha.ComputeHash(f)).Replace("-","").ToLowerInvariant()!=Hash)
                throw new Exception("Inna suma SteamCMD. Pobieranie zatrzymano. Sprawdź aktualizację launchera.");
    }
    public static void Run(Action<string> progress){
        Directory.CreateDirectory(Store.Server);
        string dir=Directory.CreateDirectory(Store.FileAt("SteamCMD")).FullName;
        string exe=Path.Combine(dir,"steamcmd.exe"),zip=exe+".zip";
        if(!File.Exists(exe)){
            progress("Pobieranie SteamCMD…");
            ServicePointManager.SecurityProtocol=SecurityProtocolType.Tls12;
            using(var client=new WebClient())client.DownloadFile(Url,zip);
            Verify(zip);
            using(var archive=ZipFile.OpenRead(zip))archive.GetEntry("steamcmd.exe").ExtractToFile(exe,true);
            File.Delete(zip);
        }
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
        throw new Exception("Niekompletny HLDS. Sprawdź Internet, wolne miejsce i logi SteamCMD. Ponów instalację.");
    }
}
