using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Media;
using System.Net.Sockets;

public partial class App {
    bool responding;
    string roster="",metrics="";
    int generation;
    Label signal=new Label(),players=new Label(),stats=new Label();
    TextBox serverName=new TextBox(),owner=new TextBox{Text="*"};
    CheckBox audio=new CheckBox{Text="Efekty AMXX • testowe"},normalize=new CheckBox{Text="Normalizacja",Checked=true};
    ComboBox events=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList},tracks=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList};
    NumericUpDown startAt=new NumericUpDown{Maximum=7200},length=new NumericUpDown{Minimum=1,Maximum=12,Value=6};
    SoundPlayer preview=new SoundPlayer();
    Dictionary<string,NumericUpDown> numbers=new Dictionary<string,NumericUpDown>();
    Dictionary<string,CheckBox> switches=new Dictionary<string,CheckBox>();
    string[] tags="join start end ct tt mvp first head double triple multi five knife grenade team plant defuse finish".Split(new char[]{' '});
    void InitManager(){
        foreach(string rule in new[]{"Round 1 9","Minutes 0 180","Rounds 0 100","Freeze 0 60","Money 800 16000","Buy 0.25 9","Limit 0 16","Gravity 100 1600","Speed 100 1000"}){
            var v=rule.Split(new char[]{' '});bool frac=v[0]=="Buy"||v[0]=="Round";
            numbers[v[0]]=new NumericUpDown{Maximum=int.Parse(v[2]),Minimum=decimal.Parse(v[1],System.Globalization.CultureInfo.InvariantCulture),DecimalPlaces=frac?2:0,Increment=frac?0.25m:1};
        }
        foreach(string item in new[]{"Friendly|Friendly fire","Balance|Wyrównuj drużyny","Voice|Rozmowy głosowe","Spectators|Obserwatorzy","LAN|Tylko sieć lokalna (LAN)"}){
            var v=item.Split(new char[]{'|'});switches[v[0]]=new CheckBox{Text=v[1]};
        }
        events.Items.AddRange("Wejście|Start rundy|Koniec rundy|Wygrana CT|Wygrana TT|MVP wg zabójstw|Pierwsza krew|Headshot|Double kill|Triple kill|Multi kill|5 zabójstw|Nóż|Granat|Team kill|Bomba|Rozbrojenie|Koniec mapy".Split(new char[]{'|'}));
        events.SelectedIndex=0;
        mode.SelectionChangeCommitted+=(s,e)=>Safe(()=>{
            var p=new Profile{Name=serverName.Text,Map=map.Text,Port=(int)port.Value,Slots=(int)slots.Value,LAN=switches["LAN"].Checked,Audio=audio.Checked};
            p.Defaults(mode.Text);Apply(p);if(!Advanced&&mode.Parent==body&&map.Parent==body&&serverName.Parent!=body)Host();else Settings();
        });
        address.TextChanged+=(s,e)=>joinKey.Clear();
        AllowDrop=true;
        DragEnter+=(s,e)=>{if(e.Data.GetDataPresent(DataFormats.FileDrop))e.Effect=DragDropEffects.Copy;};
        DragDrop+=(s,e)=>Safe(()=>{
            foreach(var path in (string[])e.Data.GetData(DataFormats.FileDrop)){
                if((Directory.Exists(path)&&GameLibrary.Resolve(path)!=null)||Path.GetExtension(path).ToLowerInvariant()==".exe")ChooseGame(path);
                else if(Directory.Exists(path)||Path.GetExtension(path).ToLowerInvariant()==".wav"){ImportAudio(path);Music();}
                else ImportMap(path);
            }
        });
    }
    Profile Current(){
        var p=new Profile{Name=serverName.Text,Map=map.Text,Mode=mode.Text,Port=(int)port.Value,Slots=(int)slots.Value,LAN=switches["LAN"].Checked,Audio=audio.Checked};
        foreach(var n in numbers){
            var field=typeof(Profile).GetField(n.Key);
            field.SetValue(p,Convert.ChangeType(n.Value.Value,field.FieldType));
        }
        foreach(var c in switches)typeof(Profile).GetField(c.Key).SetValue(p,c.Value.Checked);
        p.Check();return p;
    }
    void Apply(Profile p){
        p.Check();if(!map.Items.Contains(p.Map))throw new Exception("Brakuje mapy "+p.Map);
        map.SelectedItem=p.Map;mode.SelectedItem=p.Mode;port.Value=p.Port;slots.Value=p.Slots;
        serverName.Text=p.Name;audio.Checked=p.Audio;
        foreach(var n in numbers)n.Value.Value=Convert.ToDecimal(typeof(Profile).GetField(n.Key).GetValue(p));
        foreach(var c in switches)c.Value.Checked=(bool)typeof(Profile).GetField(c.Key).GetValue(p);
    }
    void Custom(){
        Page("Instalacja własna");
        Line("Wybierz potrzebne składniki. Dane serwera i launchera zapisują się w "+Store.Root);
        Row(Btn("Znajdź grę",()=>Repair(false,false,false)),Btn("Tylko HLDS",Setup));
        Row(Btn("HLDS + dodatki",()=>Repair(true,false,true)),Btn("Sprawdź instalację",()=>Health(true)));
        Line("Folder aplikacji wybierasz w instalatorze. Dodatki są potrzebne tylko do muzyki i trybów testowych.");
    }
    void Presets(){
        Page("Gotowe profile");
        Line("Wczytanie zastępuje wartości formularza. Zapisz kopię przez Eksportuj. Restart jest ręczny.");
        foreach(string name in new[]{"Wieczór ze znajomymi","Klasyczny 5v5","Szybka rozgrywka","Trening","Turniej","Impreza","Chaos"}){
            string selected=name;
            Row(Btn(name,()=>{
                var p=new Profile{Map=map.Text,Port=(int)port.Value};
                switch(selected){
                    case "Klasyczny 5v5":p.Defaults("Competitive 5v5");break;
                    case "Szybka rozgrywka":p.Defaults("Casual");p.Round=1.5m;p.Minutes=12;break;
                    case "Trening":p.Freeze=0;p.Money=16000;p.Buy=p.Round=9;p.Balance=false;p.Limit=0;break;
                    case "Turniej":p.Defaults("Competitive 5v5");p.Spectators=false;p.Freeze=15;break;
                    case "Impreza":p.Defaults("Casual");p.Gravity=500;break;
                    case "Chaos":p.Defaults("Low Gravity");p.Speed=450;p.Money=16000;break;
                }
                Apply(p);Settings();
            }));
        }
    }
    void Rules(){
        Line("Nazwa serwera    /    rozszerzenia");Row(serverName,audio);
        Line("Runda (min)    /    limit mapy (min, 0 wyłącza)");Row(numbers["Round"],numbers["Minutes"]);
        Line("Limit rund (0 wyłącza)    /    zamrożenie (s)");Row(numbers["Rounds"],numbers["Freeze"]);
        Line("Pieniądze    /    czas zakupów (min)");Row(numbers["Money"],numbers["Buy"]);
        Line("Grawitacja    /    prędkość");Row(numbers["Gravity"],numbers["Speed"]);
        Line("Różnica liczebności drużyn");Row(numbers["Limit"],switches["Balance"]);
        Row(switches["Friendly"],switches["Voice"]);Row(switches["Spectators"],Btn("Zapisz i wróć",()=>{Current().Save(profile);Host();},true));
    }
    void ImportAudio(string path){
        if(busy||host.Running)throw new Exception("Najpierw zatrzymaj HLDS i zakończ naprawę.");
        foreach(string file in Directory.Exists(path)?Directory.EnumerateFiles(path,"*.wav").Take(24):new[]{path})
            Clips.Add(file,tags[events.SelectedIndex],owner.Text.Trim(),(int)startAt.Value,(int)length.Value,normalize.Checked);
        audio.Checked=true;status.Text="Zapisano playlistę. Efekty włączone dla następnego startu.";
    }
    void Music(){
        Page("Muzyka i efekty");
        Line("Wybierz zdarzenie i gracza (* oznacza wszystkich lub wpisz SteamID). Przeciągnij WAV PCM 16 bit albo folder.");
        Row(events,owner);Line("Początek w sekundach    /    długość (1–12 s)");Row(startAt,length);
        Row(normalize,audio);
        Row(Btn("Dodaj WAV",()=>{using(var d=new OpenFileDialog{Filter="WAV|*.wav"})if(d.ShowDialog()==DialogResult.OK){ImportAudio(d.FileName);Music();}},true),
            Btn("Dodaj folder",()=>{using(var d=new FolderBrowserDialog())if(d.ShowDialog()==DialogResult.OK){ImportAudio(d.SelectedPath);Music();}}));
        var lines=Clips.Lines();tracks.Items.Clear();tracks.Items.AddRange(lines);tracks.DropDownWidth=U(470);
        if(lines.Length>0)tracks.SelectedIndex=0;
        Line("Playlista   •   "+lines.Length+" / 24   •   losowanie w obrębie zdarzenia");Row(tracks);
        Row(Btn("Odsłuch",()=>{if(tracks.SelectedIndex>=0){preview.SoundLocation=Clips.FileFor(tracks.Text);preview.Load();preview.Play();}}),
            Btn("Usuń przypisanie",()=>{if(tracks.SelectedIndex>=0){preview.Stop();Store.Write(Clips.ListFile,String.Join("\n",lines.Where(x=>x!=tracks.Text)));Music();}}));
        Line("Testowe AMXX. Używaj nagrań z prawem do udostępnienia. Wyciszenie na czacie gry przez /mute. Zmiany po restarcie.");
        Row(Btn("Zapisz profil",()=>{Current().Save(profile);Host();}));
    }
    void ImportMap(string file){
        if(busy||host.Running||!Install.Ready())throw new Exception("Zainstaluj i zatrzymaj HLDS.");
        string name=MapsIO.Import(file);RefreshMaps();map.SelectedItem=name;Maps();
    }
    void Plugins(){
        Page("Pluginy");
        Line(Extensions.Ready()?"Pliki dodatków zgodne z lokalną sumą.":"Brak kompletu dodatków. Classic nie wymaga pluginów.");
        Line("Metamod-R 1.3.0.149  /  AMX Mod X 1.10.5491  /  Friends. Pobieranie od autorów. Włączane po restarcie tylko dla trybów testowych lub efektów.");
        Row(Btn("Instaluj / napraw",()=>Repair(true,false,true),true),Btn("Classic bez dodatków",()=>{Apply(new Profile());Current().Save(profile);Host();}));
        Line("Uruchomienie pluginu wymaga testu na Windows. Nie łącz z własnym folderem addons.");
    }
    void DashboardStatus(){
        signal.Text=busy?"NAPRAWA W TOKU":!host.Running?"ZATRZYMANY":responding?"ODPOWIADA LOKALNIE   •   dostęp z zewnątrz niepotwierdzony":
            (DateTime.UtcNow-host.Started).TotalSeconds<20?"URUCHAMIANIE":"BRAK ODPOWIEDZI UDP";
        signal.ForeColor=busy?Color.SkyBlue:!host.Running?Color.Silver:responding?orange:signal.Text=="URUCHAMIANIE"?Color.Khaki:Color.Salmon;
        players.Text=host.Running?roster:"";stats.Text=host.Running?metrics:"";
        if(responding)live.ForeColor=Color.LightGreen;else live.ForeColor=paper;
    }
    void PlayersPage(){
        Page("Gracze");
        if(!host.Running){Line("Lista pojawi się po uruchomieniu własnego serwera.");Row(Btn("Hostuj serwer",Host,true));return;}
        Section("Połączeni gracze");
        Line(roster,false,players);
        Section("Administracja");Line("Otwórz listę w konsoli HLDS i wpisz numer gracza (userid).");Row(Btn("Lista w konsoli",()=>host.Command("status")),userid);
        Row(Btn("Wyrzuć",()=>host.Command("kick #"+userid.Value)),Btn("Ban 30 minut",()=>host.Command("banid 30 #"+userid.Value+" kick")));
    }
    void Health(bool hosting){
        Page(hosting?"Kontrola hosta":"Kontrola gracza");
        Row(Btn("Gracz",()=>Health(false)),Btn("Host",()=>Health(true)));
        Line("System   /   "+(Environment.OSVersion.Platform==PlatformID.Win32NT&&Environment.Is64BitOperatingSystem?"Windows x64":"Wymagany test Windows 10/11 x64"));
        try{Install.Storage(hosting);Line("Dysk   /   zapis i miejsce OK");}catch(Exception e){Line(e.Message);}
        if(!hosting){
            Line(GameText());
            Line("HLDS, SteamCMD i dodatki   /   niewymagane.");
        }else{
            Line("SteamCMD   /   "+(Install.Binary(Install.Cmd)?"wykryty":"brak lub uszkodzony"));
            string missing=Install.MissingRuntime();
            Line(missing==null?"Biblioteki HLDS   /   nagłówki PE obecne":"Brak lub uszkodzenie "+missing+" • wybierz Weryfikuj przez Valve");
            Line("HLDS   /   "+(Install.Ready()?"główne pliki obecne":"brak lub uszkodzony"));
            try{
                var p=Current();Line("Dodatki   /   "+(!Extensions.Needed(p)?"niewymagane":Extensions.Ready()?"obecne":"wymagają naprawy"));
                MapsIO.Check(p.Map);Line("Mapa i wpisy RES   /   OK");
            }catch(Exception e){Line(e.Message);}
            try{
                if(!host.Running)Server.CheckStopped();
                int sport=host.Running?host.SteamPort:Server.SelectSteamPort((int)port.Value);
                Line("Port pomocniczy Steam   /   UDP "+sport+(sport!=26900?"   •   port zastępczy":""));
            }catch(Exception e){Line(e.Message);}
            try{if(!host.Running)Network.Free((int)port.Value);Line(host.Running?(responding?"UDP odpowiada":"Brak odpowiedzi"):"Port UDP wolny");}
            catch(SocketException){Line("Port UDP zajęty. Zmień port w Trybach gry.");}
        }
        if(hosting)Row(Btn("Graj u siebie",PlayHere,true),Btn("Mój serwer",Host));
        if(hosting)Row(Btn("Weryfikuj przez Valve",()=>Repair(true,false,false,true)));
        Line("Zapora i dostęp zdalny   /   sprawdź z drugiego komputera. Internet wymagany do pobrania składników.");
        Row(Btn("NAPRAW WSZYSTKO",()=>Repair(hosting,false,false),true),Btn("Sprawdź ponownie",()=>Health(hosting)));
        Row(Btn("Diagnostyka",Diagnostics),Btn("Konfiguracja",Wizard));
    }
    async void Repair(bool hosting,bool launch,bool plugins,bool validate=false,bool joinAfter=false){
        if(busy)return;
        try{
            if(!hosting){Wizard();ScanGame(false);return;}
            var p=Current();string secret=password.Text;p.Config(secret);
            if(!launch&&host.Running)throw new Exception("Zatrzymaj HLDS przed naprawą.");
            Install.Storage(true);
            bool needs=validate||!Install.Ready()||!Install.Binary(Install.Cmd);
            bool extra=(plugins||Extensions.Needed(p))&&!Extensions.Ready();
            if(host.Running&&(needs||extra))throw new Exception("Zatrzymaj serwer przed instalacją składników.");
            if(needs||extra){
                Busy(true);status.Text="Sprawdzanie składników…";
                IProgress<string> progress=new Progress<string>(s=>status.Text=s);
                await Task.Run(()=>{if(needs)Install.Run(progress.Report);if(extra)Extensions.Install(progress.Report);});
                RefreshMaps();
            }
            if(!launch){if(Advanced)Health(true);else Host();status.Text="Kontrola zakończona. Możesz uruchomić serwer.";return;}
            MapsIO.Check(p.Map);
            if(p.Audio&&Clips.Lines().Any(x=>!File.Exists(Clips.FileFor(x))))throw new Exception("Brakuje nagrania.");
            if(host.Running){
                if(MessageBox.Show("Zakończyć bieżącą grę i uruchomić nową?","Restart",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;
                if(host.Active.Port!=p.Port)Network.Free(p.Port);
            }
            host.Minimize=!Advanced;
            Busy(true);generation++;responding=wasRunning=false;roster=metrics="";await Task.Run(()=>{host.Stop();host.Start(p,secret);});
            wasRunning=true;retries=0;p.Save(profile);Host();status.Text="Uruchamianie HLDS…";
            if(joinAfter){Busy(false);PlayLocal();}
        }catch(Exception e){Error(e);}finally{Busy(false);}
    }
}
