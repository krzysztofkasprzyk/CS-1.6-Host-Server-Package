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
    static void Copy(string from,string to){
        Directory.CreateDirectory(to);
        foreach(var f in new DirectoryInfo(from).EnumerateFileSystemInfos()){
            if((f.Attributes&FileAttributes.ReparsePoint)!=0)throw new IOException("Nie kopiujemy dowiązań.");
            if(f.Name.Equals("qconsole.log",StringComparison.OrdinalIgnoreCase)||f.Name.Equals("logs",StringComparison.OrdinalIgnoreCase)||f.Name.StartsWith("friends",StringComparison.OrdinalIgnoreCase)&&f.Name!="friends.amxx"&&f.Name!="friends.sha256"&&f.Name!="friends")continue;
            string dest=Path.Combine(to,f.Name);
            if(f is DirectoryInfo)Copy(f.FullName,dest);
            else{File.Copy(f.FullName,dest);File.SetAttributes(dest,FileAttributes.Normal);}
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
        var binds=System.Net.NetworkInformation.IPGlobalProperties.GetIPGlobalProperties().GetActiveUdpListeners();
        throw new TimeoutException(detail+" Port "+p.Port+" nasłuchuje: "+binds.Any(x=>x.Port==p.Port));
    }
    static void Require(bool ok){if(!ok)throw new InvalidDataException();}
    public static string Run(Action<string> progress){
        var rows=new List<Result>();
        Func<string,Action,bool> check=(name,action)=>{
            progress(name);
            var row=new Result{Name=name,Status="PASS",Note=""};rows.Add(row);
            try{action();return true;}catch(Exception e){row.Status="FAIL";row.Note=e is TimeoutException?e.Message:e.GetType().Name;
                if(Environment.GetEnvironmentVariable("GITHUB_ACTIONS")=="true")Console.WriteLine("Check failed: "+e.Message);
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
            string folder=Store.FileAt("Test-"+Guid.NewGuid().ToString("N"));
            var server=new Server();
            try{
                string origin=Store.Server;
                bool copy=check("Kopia izolowana",()=>Copy(origin,folder));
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
                check("Zamknięcie testowego HLDS",server.Stop);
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
