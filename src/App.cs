using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;
using System.Net.Sockets;
using System.Reflection;
[assembly:AssemblyVersion("0.2.0.9")]

public partial class App:Form {
    FlowLayoutPanel nav=new FlowLayoutPanel(),body=new FlowLayoutPanel();
    Label status=new Label(),gameStatus=new Label(),live=new Label();
    ComboBox address=new ComboBox(),mode=new ComboBox(),map=new ComboBox(),ip=new ComboBox();
    NumericUpDown port=new NumericUpDown(),slots=new NumericUpDown(),userid=new NumericUpDown();
    TextBox password=new TextBox(),joinKey=new TextBox();
    CheckBox restart=new CheckBox();
    Server host=new Server();
    bool busy,probing,wasRunning;
    int retries;
    string game;
    string profile=Store.FileAt("profile.json");
    float scale;
    int U(int n){return (int)(n*scale);}
    void Safe(Action action){
        try{action();}catch(Exception e){Error(e);}
    }
    void Error(Exception e){
        Store.Log(e.GetType().Name+" "+e.Message);
        var socket=e as SocketException;
        string msg=socket==null?e.Message:socket.SocketErrorCode==SocketError.AddressAlreadyInUse?"Port UDP zajęty. W Trybach gry wybierz inny port.":"Brak odpowiedzi UDP. Sprawdź, czy host widzi ping. Dołącz do tej samej sieci VPN i pobierz nowe zaproszenie.";
        status.Text="Uwaga • "+msg;
        MessageBox.Show(this,msg,"Friends  /  Sprawdź ustawienia",MessageBoxButtons.OK,MessageBoxIcon.Warning);
    }
    public App(){
        using(var g=CreateGraphics())scale=g.DpiX/96f;
        AutoScaleMode=AutoScaleMode.None;Font=new Font("Segoe UI",10);BackColor=ink;ForeColor=paper;
        Text="CS 1.6 Friends Launcher   /   0.2.0-rc.9";StartPosition=FormStartPosition.CenterScreen;
        Chrome();InitView();
        foreach(var c in new[]{ip,map,mode})c.DropDownStyle=ComboBoxStyle.DropDownList;
        mode.Items.AddRange(Profile.Modes);
        port.Maximum=65535;port.Minimum=1024;slots.Maximum=32;slots.Minimum=2;userid.Maximum=65535;userid.Minimum=1;
        password.UseSystemPasswordChar=true;password.Text=Store.Password();joinKey.UseSystemPasswordChar=true;
        restart.Text="Wznów po awarii (1×)";
        InitManager();InitSetup();RefreshMaps();Apply(new Profile());
        status.Text="Launcher   /   v0.2.0-rc.9   •   Aktualizacje ręczne";
        if(File.Exists(profile)){
            try{Apply(Profile.LoadOrRecover(profile));}catch(Exception){status.Text="Uszkodzony profil. Wczytano domyślne wartości. Sprawdź kopię .bak.";}
        }
        game=Read("game.txt");
        var savedGame=game;game=GameLibrary.Resolve(game);chosen=GameLibrary.Preferred(game,savedGame);
        if(game==null||File.Exists(Store.FileAt(Pending))||Environment.GetCommandLineArgs().Any(a=>a=="--vpn"||Advanced&&(a=="--full"||a=="--host"||a=="--player")))Wizard();
        else Home();
        Store.Write(Store.FileAt("version.txt"),"0.2.0-rc.9");
        Shown+=(s,e)=>{LayoutRows();RefreshClient();Safe(FirstSteps);};
        var timer=new System.Windows.Forms.Timer{Interval=4000};
        timer.Tick+=(s,e)=>{Safe(TickServer);Safe(UpdateSummary);RefreshClient();};timer.Start();
        FormClosed+=(s,e)=>{timer.Stop();timer.Dispose();preview.Dispose();};
        FormClosing+=(s,e)=>{
            if(busy){e.Cancel=true;status.Text="Poczekaj na zakończenie instalacji.";return;}
            if(host.Running){
                if(MessageBox.Show("Zatrzymać serwer i zamknąć launcher?","Friends",MessageBoxButtons.YesNo)!=DialogResult.Yes){e.Cancel=true;return;}
                Safe(host.Stop);
            }
        };
    }
    string Read(string name){string path=Store.FileAt(name);return File.Exists(path)?File.ReadAllText(path):"";}
    string GameText(){return GameLibrary.Valid(game)?"Gra   /   "+game:"Nie wybrano folderu gry";}
    void Done(){Store.Write(Store.FileAt("first.txt"),"1");Home();}
    void Home(){
        Page("Start");
        Banner("Counter-Strike 1.6",host.Running?"MÓJ SERWER":"FRIENDS",true);
        if(!Advanced){SimpleHome();return;}
        if(host.Running)Row(Btn("Graj u siebie",PlayLocal,true));
        bool has=GameLibrary.Valid(game);
        Row(Btn(has?"Graj ze znajomymi":"Wybierz folder gry",has?(Action)Join:Wizard,true),Btn("Hostuj serwer",Host));
        Section("Twoja rozgrywka");
        if(host.Running){
            Line(host.Active.Name+"   /   "+host.Active.Mode+"   •   UDP "+host.Active.Port);
            Line("",false,signal);Line("Oczekiwanie na odpowiedź…",false,live);
            Line("",false,players);Line("",false,stats);DashboardStatus();
        }else Line(mode.Text+"     /     "+map.Text+"     /     "+slots.Value+" miejsc");
        Row(Btn("Zmień zasady",Settings),Btn("Wybierz mapę",Maps));
        Section("Narzędzia");
        Row(Btn("Status sieci",NetworkPage),Btn("Sprawdź i napraw",Components));
    }
    async void Play(string target,string key,int localRun=-1){
        if(connecting||busy)return;connecting=true;
        try{
            if(!GameLibrary.Valid(game)){Wizard();status.Text="Wskaż lokalizację gry.";return;}
            string selected=game;int revision=selection;
            if(target!=""){
                if(Network.Address(target).Address.GetAddressBytes()[0]==26&&Dependencies.HasVpn()&&Dependencies.VpnAddress()==null)throw new IOException("Radmin VPN nie ma adresu. Uruchom VPN i dołącz do sieci.");
                status.Text="Sprawdzam połączenie z serwerem…";
                string alternate=localRun>=0?LocalAddress(host.Active.Port):null;
                Network.Reply reply=null;
                try{
                    for(int attempt=0;;attempt++){
                        if(IsDisposed||localRun>=0&&(localRun!=generation||!host.Running))return;
                        try{reply=await Task.Run(()=>QueryHost(target,alternate));target=reply.Endpoint;break;}
                        catch(SocketException){
                            if(localRun<0&&attempt>=1||localRun>=0&&(attempt>=7||(DateTime.UtcNow-host.Started).TotalSeconds>15))throw;
                            status.Text="Czekam na serwer. Gra otworzy się po uzyskaniu odpowiedzi…";
                        }
                        await Task.Delay(750);
                    }
                }
                catch(Exception e){
                    if(!(e is SocketException||e is IOException||e is InvalidDataException))throw;
                    lastFailed=true;
                    if(!Advanced)throw new IOException("Nie potwierdzono serwera. Sprawdź adres i użyj Diagnostyka → Test dwóch komputerów. Próba ręczna jest dostępna w opcjach zaawansowanych.");
                    if(IsDisposed||localRun>=0&&(localRun!=generation||!host.Running)||MessageBox.Show(this,"Serwer nie odpowiedział na zapytanie o stan. Spróbować połączyć się bezpośrednio z gry?","Brak potwierdzenia",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
                }
                if(reply!=null){
                    reply.Joinable();
                    if(reply.Password==1&&String.IsNullOrEmpty(key))throw new Exception("Serwer ma hasło. Wklej całe zaproszenie.");
                    lastFailed=false;testedReply=reply;testedTarget=target;testedAt=DateTime.UtcNow;
                }
            }
            if(IsDisposed||selected!=game||revision!=selection||localRun>=0&&(localRun!=generation||!host.Running))return;
            bool managed=GameLibrary.Managed(selected);
            if(await Task.Run(()=>ClientWatch.Window(selected))!=null){
                if(IsDisposed)return;
                MessageBox.Show(this,"Gra jest już otwarta. Przełącz się do niej przez Alt+Tab. Aby wejść z zaproszenia przez launcher, najpierw zamknij grę.","Counter-Strike 1.6");
                return;
            }
            if(IsDisposed||revision!=selection||localRun>=0&&(localRun!=generation||!host.Running))return;
            var cmd=GameLibrary.Command(selected,target,key,managed,Steam.Find(),chosen);
            if(!managed&&trusted!=cmd.FileName){
                if(MessageBox.Show(this,"Czy ufasz temu plikowi i chcesz uruchomić grę?\n\n"+cmd.FileName+"\n\nGra może wymagać logowania. Nie uruchamiaj plików z nieznanego źródła.","Lokalna instalacja",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes)return;
                trusted=cmd.FileName;
            }
            await LaunchClient(cmd,managed);
        }catch(Exception e){if(!IsDisposed)Error(e);}finally{connecting=false;RefreshClient();}
    }
    void Remember(string file,string target){
        var items=new[]{target}.Concat(Read(file).Split(new char[]{'\n'})).Where(x=>x!="").Distinct().Take(25);
        Store.Write(Store.FileAt(file),String.Join("\n",items));
    }
    void Join(){
        Page("Dołącz do gry");
        Banner("Dołącz do gry","MULTIPLAYER",false);
        if(!Advanced){SimpleJoin();return;}
        Section("Adres serwera lub zaproszenie");
        string saved=address.Text,savedKey=joinKey.Text;
        address.Items.Clear();
        foreach(string a in (Read("stars")+"\n"+Read("recent")).Split(new char[]{'\n'}).Distinct())if(a!="")address.Items.Add(a);
        address.Text=saved!=""?saved:address.Items.Count>0?address.Items[0].ToString():"";
        if(saved==address.Text)joinKey.Text=savedKey;
        Row(address,Btn("Wklej zaproszenie",()=>{
            string[] parts=ParseInvite(Clipboard.GetText());
            address.Text=Network.Address(parts[0]).ToString();joinKey.Text=parts.Length==2?parts[1]:"";}));
        Section("Hasło serwera");Row(joinKey,Btn("Dodaj do ulubionych",()=>{Remember("stars",Network.Address(address.Text).ToString());Join();}));
        Row(Btn("Połącz",()=>{string a=Network.Address(address.Text).ToString();Remember("recent",a);Play(a,joinKey.Text);},true),
            Btn("Test połączenia",()=>Probe(address.Text)));
        Row(Btn("Szukaj w LAN",Discover),Btn("Uruchom samą grę",()=>Play("","")));
        Line("Najpierw ulubione, dalej historia. Wyszukiwanie używa UDP "+port.Value+". W VPN użyj adresu od hosta.");
    }
    void Discover(){DiscoverOn(false);}
    async void DiscoverOn(bool vpn){
        try{
            int p=(int)port.Value;
            string source=vpn?Dependencies.VpnAddress():null;
            if(vpn&&source==null)throw new Exception("Brak adresu Radmin VPN. Dołącz do sieci lub użyj zaproszenia.");
            var results=await Task.Run(()=>Network.Discover(p,source));
            if(IsDisposed)return;
            if(results.Length>0&&!Advanced)ManualJoin();
            foreach(string a in results)address.Items.Add(a);
            if(results.Length>0)address.Text=results[0];
            status.Text=results.Length==0?"Brak odpowiedzi na rozgłoszenie. Wklej zaproszenie.":"Znaleziono serwerów: "+results.Length;
        }catch(Exception e){Error(e);}
    }
    async void Probe(string a){
        try{status.Text=await Task.Run(()=>Network.Info(a));}catch(Exception e){Error(e);}
    }
    void Settings(){
        Page("Profil serwera");Row(Btn("Gotowe profile",Presets),Btn("Utwórz kopię",()=>{var d=new SaveFileDialog{Filter="Profil|*.json"};using(d)if(d.ShowDialog()==DialogResult.OK)Current().Save(d.FileName);}));
        Line("Tryb i mapa początkowa");Row(mode,map);
        Line("Port UDP i liczba miejsc");Row(port,slots);
        Row(Btn("Zapisz profil",()=>{Current().Save(profile);status.Text="Zapisano. Uruchom serwer ponownie.";},true),Btn("Domyślne",()=>Apply(new Profile())));
        Row(Btn("Importuj",()=>{using(var d=new OpenFileDialog{Filter="Profil|*.json;*.bak"})if(d.ShowDialog()==DialogResult.OK)Apply(Profile.Read(d.FileName));}),
            Btn("Eksportuj",()=>{using(var d=new SaveFileDialog{Filter="Profil|*.json"})if(d.ShowDialog()==DialogResult.OK)Current().Save(d.FileName);}));
        Line("5v5 wymaga 10 miejsc. Zmiany wejdą w życie po starcie lub restarcie. Eksport pomija hasło.");
        Line(mode.SelectedIndex>=4?"Eksperymentalne • 2–10 osób. Wymaga automatycznej instalacji AMXX.":"Wbudowane zasady HLDS. Zmiana trybu resetuje wartości poniżej.");
        Row(Btn("Hostuj →",Host),Btn("Classic",()=>{Apply(new Profile());Settings();}));
        Rules();
    }
    void RefreshMaps(){
        string old=map.Text;map.Items.Clear();
        map.Items.AddRange("de_dust2 de_inferno de_nuke de_train de_aztec de_dust cs_office cs_assault cs_italy".Split(new char[]{' '}));
        string dir=Path.Combine(Store.Mod,"maps");
        if(Directory.Exists(dir))foreach(string f in Directory.GetFiles(dir,"*.bsp")){
            string name=Path.GetFileNameWithoutExtension(f);
            if(Profile.ValidMap(name)&&!map.Items.Contains(name))map.Items.Add(name);
        }
        map.SelectedItem=map.Items.Contains(old)?old:"de_dust2";
    }
    void Maps(){
        Page("Mapy");
        RefreshMaps();Line("Klasyczne i wykryte w katalogu HLDS");Row(map,Btn("Losuj",()=>map.SelectedIndex=new Random().Next(map.Items.Count)));
        Row(Btn("Zmień teraz",()=>{
            if(!Profile.ValidMap(map.Text)||!File.Exists(Path.Combine(Store.Mod,"maps",map.Text+".bsp")))throw new Exception("Brak pliku BSP.");
            MapsIO.Check(map.Text);host.Command("changelevel "+map.Text);
        }),Btn("Importuj BSP / ZIP",()=>{
            using(var d=new OpenFileDialog{Filter="Mapy|*.bsp;*.zip"})if(d.ShowDialog()==DialogResult.OK)ImportMap(d.FileName);
        }));
        Line("Przeciągnij zaufaną mapę BSP lub ZIP z jedną mapą i zasobami. RES służy do sprawdzania zależności.");
        Row(Btn("Sprawdź zasoby",()=>{MapsIO.Check(map.Text);status.Text="Nagłówek i wpisy RES poprawne.";}),
            Btn("Dodaj do ulubionych",()=>Remember("maps.txt",map.Text)));
        Line("Ulubione: "+Read("maps.txt").Replace("\n","   "));
        Row(Btn("Zapisz jako startową",()=>Current().Save(profile)));
    }
    async void StopHost(){
        if(busy)return;
        generation++;responding=wasRunning=false;Busy(true);
        try{await Task.Run(()=>host.Stop());Host();status.Text="Zatrzymano.";}
        catch(Exception e){Error(e);}finally{Busy(false);}
    }
    void Setup(){Repair(true,false,false);}
    void Host(){
        Page("Serwer znajomych");
        Banner(host.Running?"Twój serwer":"Własny serwer",host.Running?host.Active.Map.ToUpperInvariant():map.Text.ToUpperInvariant(),false);
        if(!Advanced){SimpleHost();return;}
        if(!host.Running){
            Line(mode.Text+"   •   "+slots.Value+" miejsc   •   UDP "+port.Value);
            Row(Btn(Install.Ready()?"Uruchom serwer":"Pobierz HLDS i uruchom",()=>Repair(true,true,false),true),Btn("Zmień ustawienia",Settings));
        }else{
            Line("",false,signal);Line("Sprawdzam stan serwera…",false,live);DashboardStatus();
            Row(Btn("Graj u siebie",PlayLocal,true),Btn("Kopiuj zaproszenie",CopyInvite));
        }
        Section("Hasło i adres zaproszenia");
        RefreshAddresses();
        password.ReadOnly=host.Running;
        if(host.Running)password.Text=host.Secret;
        Row(password,ip);
        if(host.Running){
            Row(Btn("Restart rundy",()=>host.Command("sv_restartround 1")),Btn("Zmień mapę",Maps));
            Row(Btn("Uruchom ponownie",()=>Repair(true,true,false)),Btn("Zatrzymaj",StopHost));
        }else{
            Row(switches["LAN"]);Line("LAN ogranicza grę do sieci lokalnej. Przy grze przez VPN zostaw wyłączone.");
            Row(Btn("Nowe hasło",()=>{password.Text=Store.Password();status.Text="Wygenerowano nowe hasło."; }),restart);
            Row(Btn("Sprawdź HLDS",Setup),Btn("Ustawienia sieci",NetworkPage));
            Row(Btn("Napraw pliki HLDS",()=>Repair(true,false,false,true)));
        }
    }
    void CopyInvite(){
        if(!host.Running||ip.Text==""||!Network.Local().Contains(ip.Text))throw new Exception("Wybierz aktywną kartę sieciową.");
        if(!responding&&MessageBox.Show("Nie potwierdzono odpowiedzi UDP. Skopiować zaproszenie do próby połączenia?","Adres niepotwierdzony",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;
        Clipboard.SetText(ip.Text.Split(new char[]{' '})[0]+":"+host.Active.Port+"|"+host.Secret);
        status.Text="Zaproszenie z hasłem skopiowane. Wyślij je prywatnie.";
    }
    async void TickServer(){
        if(busy||IsDisposed)return;
        try{
            if(!host.Running){
                if(wasRunning){
                    bool hadResponse=responding;responding=false;generation++;
                    wasRunning=false;
                    if((DateTime.UtcNow-host.Started).TotalSeconds<30&&!hadResponse){
                        Host();status.Text="HLDS zakończył pracę podczas startu.";
                        if(MessageBox.Show(this,"Serwer zamknął się podczas startu. Jeśli widzisz „Unable to initialize Steam”, zamknij poprzednie okna HLDS i grę. Sprawdź pliki serwera przez SteamCMD. Klient Steam nie zostanie zainstalowany.\n\nSprawdzić teraz pliki HLDS przez Valve?","Przerwany start HLDS",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)==DialogResult.Yes)Repair(true,false,false,true);
                    }
                    else if(restart.Checked&&retries++==0&&!busy){host.Start(host.Active,host.Secret);wasRunning=true;}
                    else{status.Text="HLDS zakończył pracę. Sprawdź dziennik serwera.";Home();}
                }
                return;
            }
            if(probing)return;
            probing=true;
            int run=generation;string target="127.0.0.1:"+host.Active.Port,alternate=LocalAddress(host.Active.Port);
            try{
                var reply=await Task.Run(()=>QueryHost(target,alternate));target=reply.Endpoint;
                if(run!=generation||IsDisposed||!host.Running)return;
                responding=reply.Protocol==48&&reply.Password==1&&reply.Name==host.Active.Name;
                live.Text=reply.ToString();try{metrics=host.Metrics();}catch(InvalidOperationException){metrics="";}catch(System.ComponentModel.Win32Exception){metrics="";}DashboardStatus();
                if(!busy&&!connecting)status.Text="HLDS   /   "+reply;
                string result="Brak graczy";
                if(reply.Players>0)try{result=await Task.Run(()=>Network.Players(target));}catch(Exception){result="Lista graczy niedostępna";}
                if(run==generation&&host.Running){roster=result;DashboardStatus();}
            }catch(Exception){
                if(run==generation){responding=false;roster="";DashboardStatus();live.Text="Brak potwierdzenia. Wybierz Diagnostyka → Test dwóch komputerów.";if(!busy&&!connecting)status.Text=live.Text;}
            }
            finally{probing=false;}
        }catch(Exception e){Error(e);}
    }
    void Diagnostics(){
        Page("Diagnostyka");
        Row(advanced);
        Row(Btn("Test dwóch komputerów",LinkPanel),Btn("Jak zagrać?",()=>Guide(0)));
        if(!Advanced){
            Section("Stan instalacji");
            Line(GameLibrary.Valid(game)?"Gra wybrana":"Wybierz plik gry w zakładce Moja gra.");
            Line(host.Running?(responding?"Serwer odpowiada lokalnie.":"Serwer uruchomiony. Brak potwierdzenia połączenia."):Install.Ready()?"Serwer zainstalowany i zatrzymany.":"Serwer do pobrania przy pierwszym meczu.");
            Row(Btn("Graj u siebie",PlayHere,true),Btn("Mój serwer",Host));
            if(!host.Running){
                Row(Btn("Napraw pliki HLDS",()=>Repair(true,false,false,true)),Btn("Pełny test systemu",SystemCheck));
            }else Line("Zatrzymaj serwer przed naprawą lub pełnym testem.");
            Row(Btn("Ustawienia sieci",NetworkPage),Btn("Napraw składniki",()=>Provision(true)));
            return;
        }
        TestButton();Row(Btn("Status sieci",NetworkPage),Btn("Stan składników",Components));
        Line(GameText());Line(Store.Root);Line(String.Join("\n",Network.Local()));
        Row(Btn("Sprawdź port",()=>{Network.Free((int)port.Value);status.Text="Port UDP "+port.Value+" wolny.";}),
            Btn("Otwórz dane i logi",()=>Steam.Open(Store.Root)));
        Row(Btn("Test serwera",Join),Btn("Radmin VPN",NetworkPage));
        Row(Btn("Sprawdź i napraw UDP",()=>Health(host.Running||Install.Ready())));
        Line("W sieci VPN użyj jej adresu IP. Przy zmianie sieci odśwież ekran hostowania. Nie wyłączaj zapory.");
    }
    void HelpPage(){
        Page("Pierwsza rozgrywka");
        Line("01   Wybierz folder gry. Jeśli używasz Steam, zaloguj się. Zamknij grę przed dołączeniem.");
        Line("02   Poza LAN dołączcie w Radmin VPN do tej samej prywatnej sieci. Hasło VPN ustalcie osobno.");
        Line("03   Host wybiera Instaluj / napraw HLDS, potem URUCHOM SERWER. Po odpowiedzi UDP kopiuje zaproszenie z adresem LAN lub VPN.");
        Line("04   Pozostali wybierają Graj → Wklej zaproszenie → POŁĄCZ. Host wybiera Graj u siebie.");
        Line("05   Zostaw launcher otwarty. Aktualizację lub naprawę wykonasz przez ponowne uruchomienie instalatora.");
    }
    [System.Runtime.InteropServices.DllImport("user32.dll")]static extern bool SetProcessDPIAware();
    [STAThread] public static void Main(){
        if(Environment.OSVersion.Platform==PlatformID.Win32NT)SetProcessDPIAware();
        Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
        using(var mutex=new Mutex(false,"Local\\FriendsLauncher16")){
            bool acquired;try{acquired=mutex.WaitOne(0);}catch(AbandonedMutexException){acquired=true;}
            if(!acquired){MessageBox.Show("Launcher jest już otwarty.");return;}
            try{
                Directory.CreateDirectory(Store.Root);
                Extensions.Recover();
                if(Environment.GetCommandLineArgs().Contains("--system-test"))SystemTest.Run(Console.WriteLine);
                else Application.Run(new App());
            }
            catch(Exception e){MessageBox.Show(e.Message,"Friends");}
            finally{mutex.ReleaseMutex();}
        }
    }
}
