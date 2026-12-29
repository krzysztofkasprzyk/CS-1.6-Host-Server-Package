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
[assembly:AssemblyVersion("0.2.0.0")]

public class App:Form {
    static Color ink=Color.FromArgb(22,26,27),panel=Color.FromArgb(34,40,41),
        olive=Color.FromArgb(76,92,62),orange=Color.FromArgb(255,156,62),paper=Color.WhiteSmoke;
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
        string msg=e is SocketException?"Sprawdź adres, zajęty port UDP, VPN i zaporę. "+e.Message:e.Message;
        status.Text="Uwaga • "+msg;
        MessageBox.Show(this,msg,"Friends  /  Sprawdź ustawienia",MessageBoxButtons.OK,MessageBoxIcon.Warning);
    }
    Button Btn(string title,Action click,bool primary=false){
        var b=new Button{Text=title,FlatStyle=FlatStyle.Flat,Width=U(229),Height=U(44),
            BackColor=primary?orange:olive,ForeColor=primary?ink:paper,Cursor=Cursors.Hand,
            Font=new Font(Font,FontStyle.Bold),Margin=new Padding(U(4))};
        b.FlatAppearance.BorderSize=0;
        b.Click+=(s,e)=>Safe(click);
        return b;
    }
    void Row(params Control[] controls){
        foreach(var c in controls){
            if(!(c is Button)){
                c.Width=U(229);c.Margin=new Padding(U(4),U(8),U(4),U(8));
                c.BackColor=panel;c.ForeColor=paper;
            }
            body.Controls.Add(c);
        }
        body.SetFlowBreak(controls.Last(),true);
    }
    void Line(string text,bool heading=false,Label label=null){
        var l=label??new Label();
        l.Text=text;l.AutoSize=true;l.MaximumSize=new Size(U(475),0);l.MinimumSize=new Size(U(450),U(22));
        l.ForeColor=heading?orange:paper;l.Margin=new Padding(U(5),U(10),0,U(5));
        l.Font=new Font(Font.FontFamily,heading?19:10,heading?FontStyle.Bold:FontStyle.Regular);
        body.Controls.Add(l);body.SetFlowBreak(l,true);
    }
    void Page(string title){
        body.Controls.Clear();body.AutoScrollPosition=Point.Empty;Line(title,true);
    }
    void MenuItemButton(string text,Action open){
        var b=Btn(text,open);b.Width=U(164);b.BackColor=panel;b.TextAlign=ContentAlignment.MiddleLeft;
        nav.Controls.Add(b);
    }
    public App(){
        using(var g=CreateGraphics())scale=g.DpiX/96f;
        AutoScaleMode=AutoScaleMode.None;Font=new Font("Segoe UI",10);BackColor=ink;ForeColor=paper;
        Text="CS 1.6 Friends Launcher   /   0.2.0-rc.1";StartPosition=FormStartPosition.CenterScreen;
        var area=Screen.PrimaryScreen.WorkingArea;
        Size=new Size(Math.Min(U(824),area.Width),Math.Min(U(735),area.Height));
        nav.Dock=DockStyle.Left;nav.Width=U(200);nav.BackColor=panel;nav.Padding=new Padding(U(6));
        nav.FlowDirection=FlowDirection.TopDown;nav.WrapContents=false;nav.AutoScroll=true;
        nav.Controls.Add(new Label{Text="◈  FRIENDS   /   16",ForeColor=orange,Width=U(168),Height=U(56),
            TextAlign=ContentAlignment.MiddleCenter,Font=new Font(Font,FontStyle.Bold)});
        body.Dock=DockStyle.Fill;body.Padding=new Padding(U(14));body.AutoScroll=true;
        status.Dock=DockStyle.Bottom;status.Height=U(56);status.BackColor=olive;status.Padding=new Padding(U(10));
        Controls.Add(body);Controls.Add(nav);Controls.Add(status);
        MenuItemButton("Start",Home);MenuItemButton("Graj",Join);MenuItemButton("Hostuj serwer",Host);MenuItemButton("Tryby gry",Settings);
        MenuItemButton("Mapy",Maps);MenuItemButton("Ustawienia",Wizard);MenuItemButton("Diagnostyka",Diagnostics);MenuItemButton("Pomoc",HelpPage);
        foreach(var c in new[]{ip,map,mode})c.DropDownStyle=ComboBoxStyle.DropDownList;
        mode.Items.AddRange(Profile.Modes);
        port.Maximum=65535;port.Minimum=1024;slots.Maximum=32;slots.Minimum=2;userid.Maximum=65535;userid.Minimum=1;
        password.Text=Store.Password();joinKey.UseSystemPasswordChar=true;
        restart.Text="Wznów po awarii (1×)";
        RefreshMaps();Apply(new Profile());
        status.Text="Gotowy   /   v0.2.0-rc.1   •   Aktualizacje ręczne";
        if(File.Exists(profile)){
            try{Apply(Profile.Read(profile));}catch(Exception){status.Text="Uszkodzony profil. Wczytano domyślne wartości. Sprawdź kopię .bak.";}
        }
        game=Read("game.txt");
        if(!Steam.Game(game))Safe(Detect);
        if(Read("first.txt")=="")Wizard();else Home();
        var timer=new System.Windows.Forms.Timer{Interval=4000};
        timer.Tick+=(s,e)=>Safe(TickServer);timer.Start();
        FormClosing+=(s,e)=>{
            if(busy){e.Cancel=true;status.Text="Poczekaj na zakończenie instalacji.";return;}
            if(host.Running){
                if(MessageBox.Show("Zatrzymać serwer i zamknąć launcher?","Friends",MessageBoxButtons.YesNo)!=DialogResult.Yes){e.Cancel=true;return;}
                Safe(host.Stop);
            }
        };
    }
    string Read(string name){string path=Store.FileAt(name);return File.Exists(path)?File.ReadAllText(path):"";}
    void Detect(){game=Steam.Detect(Steam.Find());if(game!=null)Store.Write(Store.FileAt("game.txt"),game);}
    string GameText(){return Steam.Game(game)?"CS 1.6   /   "+game:"Nie znaleziono pełnej instalacji CS 1.6";}
    void Wizard(){
        Page("Konfiguracja gry");
        Line(GameText(),false,gameStatus);
        Row(Btn("Mam grę • sprawdź",()=>{Detect();if(Steam.Game(game))Done();else Wizard();},true),
            Btn("Znajdź automatycznie",()=>{Detect();Wizard();}));
        Row(Btn("Wskaż folder Half-Life",()=>{
            using(var d=new FolderBrowserDialog()){
                if(d.ShowDialog()!=DialogResult.OK)return;
                if(!Steam.Game(d.SelectedPath))throw new Exception("Wskaż folder zawierający hl.exe i pełny katalog cstrike.");
                game=d.SelectedPath;Store.Write(Store.FileAt("game.txt"),game);Wizard();
            }}),Btn("Zainstaluj przez Steam",()=>Steam.Open(Steam.Find()==null?"https://store.steampowered.com/about/":"steam://install/10")));
        Row(Btn("Napraw grę • Steam",()=>Steam.Open("steam://validate/10")),Btn("Tylko serwer",Setup));
        Line("Steam wymaga logowania i licencji. Weryfikacja może przywrócić zmienione pliki gry. Zachowaj kopię własnych modyfikacji.");
        Row(Btn("Dalej  →",Done,true),Btn("Sklep Steam",()=>Steam.Open("https://store.steampowered.com/app/10/")));
    }
    void Done(){Store.Write(Store.FileAt("first.txt"),"1");Home();}
    void Home(){
        Page("Wieczór ze znajomymi");
        Line(GameText());
        Line(host.Running?"HLDS   /   "+host.Active.Mode+"   •   "+host.Active.Map+"   •   UDP "+host.Active.Port:
            Install.Ready()?"HLDS   /   zatrzymany":"HLDS   /   do zainstalowania");
        Line(host.Running?"Oczekiwanie na odpowiedź…":"Profil   /   "+mode.Text+"   •   "+map.Text+"   •   "+slots.Value+" miejsc",false,live);
        Row(Btn("GRAJ",()=>Play("", ""),true),Btn("DOŁĄCZ DO ZNAJOMYCH",Join));
        Row(Btn("UTWÓRZ SERWER",Host,true),Btn("KONFIGURUJ",Settings));
        Row(Btn("NAPRAW",Wizard),Btn("Test sieci",Diagnostics));
        Line("Pierwszy raz? Wybierz hosta. Pozostali potrzebują tylko gry, adresu i hasła.");
    }
    void Play(string target,string key){
        if(!Steam.Game(game)){Detect();if(!Steam.Game(game)){Wizard();return;}}
        Steam.Play(target,key);status.Text="Przekazano uruchomienie do Steam.";
    }
    void Remember(string file,string target){
        var items=new[]{target}.Concat(Read(file).Split('\n')).Where(x=>x!="").Distinct().Take(25);
        Store.Write(Store.FileAt(file),String.Join("\n",items));
    }
    void Join(){
        Page("Dołącz do gry");
        Line("Adres IPv4:port lub zaproszenie od hosta");
        string saved=address.Text;
        address.Items.Clear();
        foreach(string a in (Read("stars")+"\n"+Read("recent")).Split('\n').Distinct())if(a!="")address.Items.Add(a);
        address.Text=saved!=""?saved:address.Items.Count>0?address.Items[0].ToString():"";
        Row(address,Btn("Wklej zaproszenie",()=>{
            string[] parts=Clipboard.GetText().Trim().Split('|');
            address.Text=Network.Address(parts[0]).ToString();joinKey.Text=parts.Length==2?parts[1]:"";}));
        Line("Hasło serwera");Row(joinKey,Btn("Dodaj do ulubionych",()=>{Remember("stars",Network.Address(address.Text).ToString());Join();}));
        Row(Btn("POŁĄCZ",()=>{string a=Network.Address(address.Text).ToString();Remember("recent",a);Play(a,joinKey.Text);},true),
            Btn("Test połączenia",()=>Probe(address.Text)));
        Row(Btn("Szukaj w LAN",Discover));
        Line("Najpierw ulubione, dalej historia. Wyszukiwanie używa UDP "+port.Value+". W VPN użyj adresu od hosta.");
    }
    async void Discover(){
        try{
            int p=(int)port.Value;
            var results=await Task.Run(()=>Network.Discover(p));
            foreach(string a in results)address.Items.Add(a);
            if(results.Length>0)address.Text=results[0];
            status.Text="Wykryte serwery LAN: "+results.Length;
        }catch(Exception e){Error(e);}
    }
    async void Probe(string a){
        try{status.Text=await Task.Run(()=>Network.Info(a));}catch(Exception e){Error(e);}
    }
    void Settings(){
        Page("Profil serwera");
        Line("Tryb i mapa początkowa");Row(mode,map);
        Line("Port UDP i liczba miejsc");Row(port,slots);
        Row(Btn("Zapisz profil",()=>{Current().Save(profile);status.Text="Zapisano. Uruchom serwer ponownie.";},true),Btn("Domyślne",()=>Apply(new Profile())));
        Row(Btn("Importuj",()=>{using(var d=new OpenFileDialog{Filter="Profil|*.json;*.bak"})if(d.ShowDialog()==DialogResult.OK)Apply(Profile.Read(d.FileName));}),
            Btn("Eksportuj",()=>{using(var d=new SaveFileDialog{Filter="Profil|*.json"})if(d.ShowDialog()==DialogResult.OK)Current().Save(d.FileName);}));
        Line("5v5 wymaga 10 miejsc. Zmiany wejdą w życie po starcie lub restarcie. Eksport pomija hasło.");
        Row(Btn("Hostuj →",Host));
    }
    Profile Current(){var p=new Profile{Map=map.Text,Mode=mode.Text,Port=(int)port.Value,Slots=(int)slots.Value};p.Check();return p;}
    void Apply(Profile p){
        p.Check();if(!map.Items.Contains(p.Map))throw new Exception("Brakuje mapy "+p.Map);
        map.SelectedItem=p.Map;mode.SelectedItem=p.Mode;port.Value=p.Port;slots.Value=p.Slots;
    }
    void RefreshMaps(){
        string old=map.Text;map.Items.Clear();
        map.Items.AddRange("de_dust2 de_inferno de_nuke de_train de_aztec de_dust cs_office cs_assault cs_italy".Split(' '));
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
            host.Command("changelevel "+map.Text);
        }),Btn("Importuj BSP",()=>{
            if(!Install.Ready()||host.Running)throw new Exception("Zainstaluj i zatrzymaj HLDS.");
            using(var d=new OpenFileDialog{Filter="Mapa|*.bsp"}){
                if(d.ShowDialog()!=DialogResult.OK)return;
                string name=Path.GetFileNameWithoutExtension(d.FileName);
                if(!Profile.ValidMap(name))throw new Exception("Nieprawidłowa nazwa.");
                File.Copy(d.FileName,Path.Combine(Store.Mod,"maps",name+".bsp"));RefreshMaps();map.SelectedItem=name;
            }}));
        Line("Importuj tylko zaufane, samodzielne mapy z prawem do dystrybucji. Dodatkowe zasoby nie są sprawdzane.");
        Row(Btn("Zapisz jako startową",()=>Current().Save(profile)));
    }
    async void Setup(){
        if(busy||host.Running){status.Text="Poczekaj na instalację lub zatrzymaj serwer.";return;}
        busy=true;
        try{
            var output=new Progress<string>(s=>status.Text=s);
            await Task.Run(()=>Install.Run(((IProgress<string>)output).Report));
            RefreshMaps();Host();status.Text="Pliki HLDS są gotowe. Wybierz START.";
        }catch(Exception e){Error(e);}finally{busy=false;}
    }
    void Host(){
        Page("Serwer znajomych");
        Line(host.Running?"Proces HLDS   /   "+host.Active.Mode+"   •   port "+host.Active.Port:
            Install.Ready()?"Gotowy   /   "+mode.Text+"   •   "+map.Text:"Najpierw pobierz HLDS z serwerów Valve.");
        Row(Btn("Instaluj / napraw HLDS",Setup),Btn("Profil i port",Settings));
        Line("Hasło i adres do zaproszenia");
        string previous=ip.Text;ip.Items.Clear();ip.Items.AddRange(Network.Local().ToArray());
        if(ip.Items.Count>0)ip.SelectedIndex=Math.Max(0,ip.Items.IndexOf(previous));
        password.ReadOnly=host.Running;
        if(host.Running)password.Text=host.Secret;
        Row(password,ip);
        Row(Btn(host.Running?"RESTART":"START",()=>{
            if(busy)throw new Exception("Trwa instalacja.");
            var p=Current();p.Config(password.Text);p.Save(profile);
            wasRunning=false;host.Stop();host.Start(p,password.Text);
            retries=0;wasRunning=true;Host();status.Text="Uruchamianie HLDS…";
        },true),Btn("Zatrzymaj",()=>{wasRunning=false;host.Stop();Host();status.Text="Zatrzymano."; }));
        Row(Btn("Kopiuj z hasłem",()=>{
            if(!host.Running||ip.Text=="")throw new Exception("Uruchom serwer i wybierz kartę.");
            Clipboard.SetText(ip.Text.Split(' ')[0]+":"+host.Active.Port+"|"+host.Secret);
            status.Text="Zaproszenie zawiera hasło. Wyślij je tylko zaufanym graczom.";
        }),Btn("Graj u siebie",()=>{
            if(!host.Running)throw new Exception("Uruchom serwer.");
            Play("127.0.0.1:"+host.Active.Port,host.Secret);}));
        Row(restart,Btn("Restart rundy",()=>host.Command("sv_restartround 1")));
        Line("Administracja w oknie konsoli HLDS. Wpisz tutaj numer userid z listy status.");
        Row(userid,Btn("Lista w konsoli",()=>host.Command("status")));
        Row(Btn("Wyrzuć",()=>host.Command("kick #"+userid.Value)),Btn("Ban 30 minut",()=>host.Command("banid 30 #"+userid.Value+" kick")));
    }
    async void TickServer(){
        try{
            if(!host.Running){
                if(wasRunning){
                    wasRunning=false;
                    if(restart.Checked&&retries++==0&&!busy){host.Start(host.Active,host.Secret);wasRunning=true;}
                    else{status.Text="HLDS zakończył pracę. Sprawdź dziennik serwera.";Home();}
                }
                return;
            }
            if(probing)return;
            probing=true;
            string target="127.0.0.1:"+host.Active.Port;
            try{
                string info=await Task.Run(()=>Network.Info(target));live.Text=info;
                if(!busy)status.Text="HLDS   /   "+info;
            }catch(Exception){live.Text="Brak odpowiedzi UDP. Sprawdź konsolę HLDS.";if(!busy)status.Text=live.Text;}
            finally{probing=false;}
        }catch(Exception e){Error(e);}
    }
    void Diagnostics(){
        Page("Diagnostyka");
        Line(GameText());Line(Store.Root);Line(String.Join("\n",Network.Local()));
        Row(Btn("Sprawdź port",()=>{Network.Free((int)port.Value);status.Text="Port UDP "+port.Value+" wolny.";}),
            Btn("Otwórz dane i logi",()=>Steam.Open(Store.Root)));
        Row(Btn("Test serwera",Join),Btn("Radmin VPN ↗",()=>Steam.Open("https://www.radmin-vpn.com/")));
        Line("W sieci VPN użyj jej adresu IP. Przy zmianie sieci odśwież ekran hostowania. Nie wyłączaj zapory.");
    }
    void HelpPage(){
        Page("Pierwsza rozgrywka");
        Line("01   Zaloguj się do Steam i zamknij grę przed dołączaniem.");
        Line("02   Poza LAN dołączcie w Radmin VPN do tej samej prywatnej sieci. Hasło VPN ustalcie osobno.");
        Line("03   Host wybiera Instaluj / napraw HLDS, potem START. Po odpowiedzi UDP kopiuje zaproszenie z adresem LAN lub VPN.");
        Line("04   Pozostali wybierają Graj → Wklej zaproszenie → POŁĄCZ. Host wybiera Graj u siebie.");
        Line("05   Zostaw launcher otwarty. Aktualizację lub naprawę wykonasz przez ponowne uruchomienie instalatora.");
    }
    [System.Runtime.InteropServices.DllImport("user32.dll")]static extern bool SetProcessDPIAware();
    [STAThread] public static void Main(){
        if(Environment.OSVersion.Platform==PlatformID.Win32NT)SetProcessDPIAware();
        Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
        using(var mutex=new Mutex(false,"Local\\FriendsLauncher16")){
            if(!mutex.WaitOne(0)){MessageBox.Show("Launcher jest już otwarty.");return;}
            try{Directory.CreateDirectory(Store.Root);Application.Run(new App());}
            catch(Exception e){MessageBox.Show(e.Message,"Friends");}
            finally{mutex.ReleaseMutex();}
        }
    }
}
