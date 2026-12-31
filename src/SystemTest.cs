using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Web.Script.Serialization;
using System.Collections.Generic;

static class SystemTest {
    public class Result {
        public string Name,Status,Note;
    }
    public static void Cleanup(string folder){
        for(int i=0;Directory.Exists(folder);i++){
            try{Directory.Delete(folder,true);return;}
            catch(IOException){if(i>=5)throw;Thread.Sleep(400*(1+i));}
            catch(UnauthorizedAccessException){if(i>=5)throw;Thread.Sleep(400*(1+i));}
        }
    }
    internal class CopyFailure:IOException {
        public CopyFailure(string note):base(note){}
    }
    internal static string Explain(int code){
        switch(code){
            case 32:case 33:return "Plik zajęty. Zamknij grę, poprzedni HLDS i SteamCMD.";
            case 39:case 112:return "Brak wolnego miejsca na dysku.";
            case 5:return "Brak dostępu. Sprawdź uprawnienia do folderu.";
            case 2:case 3:return "Plik lub folder zniknął. Poczekaj na zakończenie aktualizacji.";
            case 206:return "Za długa ścieżka w kopii testowej.";
            default:return "Błąd odczytu lub zapisu kopii.";
        }
    }
    static void CopyStep(string relative,Action action,bool retry=false){
        for(int i=0;;i++){
            try{action();return;}
            catch(Exception e){
                if(e is CopyFailure||!(e is IOException||e is UnauthorizedAccessException))throw;
                int code=e.HResult&65535;
                if(retry&&i<2&&(code==32||code==33)){Thread.Sleep(400*(i+1));continue;}
                throw new CopyFailure(Explain(code)+" • "+relative+" • 0x"+e.HResult.ToString("X8"));
            }
        }
    }
    static void Collect(string from,string relative,List<string> files,ref long size){
        var dir=new DirectoryInfo(Path.Combine(from,relative));
        if((dir.Attributes&FileAttributes.ReparsePoint)!=0)throw new CopyFailure("Pominięto test. Dowiązanie katalogu w HLDS • "+relative);
        foreach(var f in dir.GetFileSystemInfos()){
            string name=f.Name.ToLowerInvariant();
            if(name=="logs"||name=="steamapps"||name.EndsWith(".log")||name.EndsWith(".dmp")||name.EndsWith(".mdmp")||
               name.StartsWith("friends")&&name!="friends.amxx"&&name!="friends.sha256"&&name!="friends")continue;
            string child=Path.Combine(relative,f.Name);
            if((f.Attributes&FileAttributes.ReparsePoint)!=0)throw new CopyFailure("Pominięto test. Dowiązanie w HLDS • "+child);
            long bytes=0;
            CopyStep(child,()=>{
                if(f is DirectoryInfo)Collect(from,child,files,ref bytes);
                else{bytes=((FileInfo)f).Length;files.Add(child);}
            });
            size+=bytes;
        }
    }
    internal static void Copy(string from,string to){
        var files=new List<string>();long bytes=0;
        CopyStep("HLDS",()=>{
            Collect(from,"",files,ref bytes);
            long free=new DriveInfo(Path.GetPathRoot(to)).AvailableFreeSpace;
            long needed=bytes+64L*1024*1024;
            if(needed>free)throw new CopyFailure("Brak miejsca na kopię. Potrzeba "+((needed+1048575)/1048576)+" MB, wolne "+free/1048576+" MB.");
            Directory.CreateDirectory(to);
        });
        foreach(string relative in files){
            string dest=Path.Combine(to,relative);
            CopyStep(relative,()=>{
                Directory.CreateDirectory(Path.GetDirectoryName(dest));
                File.Copy(Path.Combine(from,relative),dest,false);
            },true);
            CopyStep(relative,()=>File.SetAttributes(dest,FileAttributes.Normal));
        }
    }
    public static bool Matches(Network.Reply r,Profile p){
        return r.Protocol==48&&r.Capacity==p.Slots&&r.Name==p.Name&&r.Map==p.Map&&r.Password==1;
    }
    static Network.Reply Wait(Server host,Profile p){
        string detail="Brak odpowiedzi UDP.";bool received=false;
        var watch=System.Diagnostics.Stopwatch.StartNew();
        while(watch.Elapsed.TotalSeconds<45){
            if(!host.Running&&!host.TryAdoptTestProcess()){
                if(watch.Elapsed.TotalSeconds>6)throw new InvalidOperationException("HLDS exited");
                Thread.Sleep(500);continue;
            }
            try{
                var reply=Network.Query("127.0.0.1:"+p.Port);
                if(Matches(reply,p))return reply;
                received=true;
                detail="Odpowiedź A2S: protokół "+reply.Protocol+", miejsca "+reply.Capacity+", mapa "+reply.Map+", nazwa zgodna "+(p.Name==reply.Name)+", ochrona "+reply.Password;
            }catch(SocketException e){if(!received)detail="UDP: "+e.SocketErrorCode;}
            catch(IOException){detail="Niepełna odpowiedź A2S.";}
            catch(InvalidDataException){detail="Niezgodna odpowiedź A2S.";}
            Thread.Sleep(500);
        }
        foreach(string dir in new[]{Store.Server,Store.Mod}){
            string file=Path.Combine(dir,"qconsole.log");
            if(!File.Exists(file))continue;
            try{
                using(var stream=new FileStream(file,FileMode.Open,FileAccess.Read,FileShare.ReadWrite)){
                    stream.Position=Math.Max(0,stream.Length-65536);
                    using(var reader=new StreamReader(stream)){
                        if(reader.ReadToEnd().IndexOf("Unable to initialize Steam",StringComparison.OrdinalIgnoreCase)>=0)
                            throw new TimeoutException("Błąd inicjalizacji Steam w HLDS. Zamknij poprzedni serwer i wybierz Napraw pliki HLDS.");
                    }
                }
            }catch(IOException){}catch(UnauthorizedAccessException){}
        }
        if(Network.PingGoldSrc("127.0.0.1:"+p.Port))detail+=" Silnik odpowiada na ping GoldSrc.";
        var binds=System.Net.NetworkInformation.IPGlobalProperties.GetIPGlobalProperties().GetActiveUdpListeners();
        throw new TimeoutException(detail+" Port "+p.Port+" nasłuchuje: "+binds.Any(x=>x.Port==p.Port));
    }
    static void Require(bool ok){if(!ok)throw new InvalidDataException();}
    public static string Run(Action<string> progress){
        var rows=new List<Result>();
        Func<string,Action,bool> check=(name,action)=>{
            progress(name);
            var row=new Result{Name=name,Status="PASS",Note=""};rows.Add(row);
            try{action();return true;}catch(Exception e){row.Status="FAIL";row.Note=e is TimeoutException||e is CopyFailure?e.Message:e.GetType().Name;
                if(Environment.GetEnvironmentVariable("GITHUB_ACTIONS")=="true")Console.WriteLine("Check failed: "+row.Note);
                return false;}
        };
        Action<string,string> skip=(name,reason)=>rows.Add(new Result{Name=name,Status="BLOCKED",Note=reason});
        bool platform=check("Windows 10/11 x64",()=>Require(Dependencies.Supported()));
        string remembered=Store.FileAt("game.txt");
        var client=GameLibrary.Find(File.Exists(remembered)?File.ReadAllText(remembered):null);
        if(client==null)skip("Klient CS 1.6","Wskaż folder gry w Ustawieniach. Serwer można testować osobno.");
        else check("Klient CS 1.6",()=>Require(GameLibrary.Valid(client)));
        check("SteamCMD • nagłówek PE",()=>Require(Install.Binary(Install.Cmd)));
        foreach(string dll in Install.RuntimeFiles){
            string path=Path.Combine(Store.Server,dll);
            check("HLDS • "+dll,()=>Require(Install.Binary(path)));
        }
        bool ready=check("HLDS • pliki",()=>Require(Install.Ready()));
        bool mods=Extensions.Ready();
        if(mods)check("Zestaw Metamod / AMXX / Friends",()=>Require(Extensions.Ready()));
        else if(Directory.Exists(Extensions.Addons)&&Directory.EnumerateFileSystemEntries(Extensions.Addons).Any())
            check("Zestaw Metamod / AMXX / Friends",()=>Require(false));
        else rows.Add(new Result{Name="Metamod / AMXX",Status="OPCJONALNE",Note="Classic działa bez dodatków."});
        check("Profil startowy",()=>{var path=Store.FileAt("profile.json");if(File.Exists(path))Profile.Read(path);else new Profile().Check();});
        if(ready&&platform){
            string folder=Store.FileAt("T-"+Guid.NewGuid().ToString("N").Substring(0,16));
            var server=new Server();
            try{
                string origin=Store.Server;
                bool copy=check("Kopia izolowana",()=>{
                    if(Server.SameServerRunning())throw new CopyFailure("Zamknij poprzedni HLDS z folderu launchera i ponów test.");
                    Copy(origin,folder);
                });
                Store.TestServer=folder;
                if(copy){
                    var p=new Profile{LAN=true,Name="Friends-"+Guid.NewGuid().ToString("N").Substring(0,8)};
                    p.Port=Network.Available(27025);
                    string key=Store.Password();
                    bool ok=check("Classic • de_dust2 • hasło • limit 10 • A2S_INFO",()=>{
                        MapsIO.Check(p.Map);server.Start(p,key,true);Wait(server,p);
                    });
                    if(ok){
                        check("A2S_PLAYER",()=>Network.Players("127.0.0.1:"+p.Port));
                        check("Zmiana na de_inferno",()=>{
                            MapsIO.Check("de_inferno");server.Command("changelevel de_inferno");
                            p.Map="de_inferno";Wait(server,p);
                        });
                    }else skip("Lista graczy i zmiana mapy","Nieudany start.");
                    check("Zatrzymanie",()=>{server.Stop();Require(!server.Running);});
                    p.Map="de_dust2";
                    if(mods&&ok){
                        p.Mode="Only AWP";
                        check("Only AWP • ładowanie pluginu",()=>{
                            server.Start(p,key,true);Wait(server,p);
                            string marker=Path.Combine(Store.Mod,"friends-ready.txt");
                            for(int i=0;i<20&&!File.Exists(marker);i++)Thread.Sleep(250);
                            Require(File.ReadAllText(marker).Trim()=="rc2 4");
                        });
                        check("Zatrzymanie AMXX",server.Stop);
                    }else skip("Start AMXX",mods?"Najpierw sprawdź Classic.":"Brak dodatków.");
                    p.Mode="Classic";
                    if(!ok)skip("Restart i powrót do Classic","Najpierw sprawdź Classic.");
                    else check("Restart i powrót do Classic",()=>{
                        server.Start(p,key,true);Wait(server,p);
                        Require(!File.Exists(Path.Combine(Store.Mod,"friends-ready.txt")));
                    });
                }else skip("Serwer","Nie udało się wykonać kopii.");
            }finally{
                if(server.Started!=default(DateTime))check("Sprzątanie procesów testowych",server.Stop);
                Store.TestServer=null;
                if(!server.Running&&Directory.Exists(folder))check("Usunięcie kopii testowej",()=>Cleanup(folder));
            }
        }else skip("Sesja HLDS i restart","Wymagany Windows i zainstalowany HLDS.");
        skip("Zdalny gracz i VPN","Wymaga drugiego komputera.");
        string file=Store.FileAt("test-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+"-"+Guid.NewGuid().ToString("N").Substring(0,4));
        File.WriteAllText(file+".json",new JavaScriptSerializer().Serialize(rows));
        string html="<!doctype html><meta charset=utf-8><title>Friends • test</title><style>body{background:#161a1b;color:white;font:18px system-ui;max-width:950px;margin:5% auto}td{padding:10px;border-bottom:1px solid #444}h1,.BLOCKED{color:#ffa54c}.PASS{color:#a7df99}.FAIL{color:#ff8989}</style><h1>Friends / Test systemu</h1><p>PASS = potwierdzono, FAIL = błąd lub brak składnika, BLOCKED = pominięto.</p><table>";
        File.WriteAllText(file+".html",html+String.Join("",rows.Select(x=>"<tr><td>"+WebUtility.HtmlEncode(x.Name)+"</td><td class="+x.Status+">"+x.Status+"</td><td>"+WebUtility.HtmlEncode(x.Note)+"</td></tr>"))+"</table>");
        return file+".html";
    }
}
