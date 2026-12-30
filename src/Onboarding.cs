using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;
using System.Net.NetworkInformation;
using System.ServiceProcess;

public partial class App {
    ComboBox role=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList};
    CheckBox useVpn=new CheckBox{Text="Internet • Radmin VPN"};
    bool connecting;
    const string Pending="setup.pending";
    static readonly string[] Roles={"Pełna • zalecana","Gracz","Host + gracz","Sam serwer"};
    void InitSetup(){
        role.Items.AddRange(Roles);
        var step=(File.Exists(Store.FileAt(Pending))?Read(Pending):Read("role.txt")).Split(new char[]{'|'});int at;
        role.SelectedIndex=Int32.TryParse(step[0],out at)&&at>=0&&at<Roles.Length?at:0;
        useVpn.Checked=step.Length==2&&step[1]=="vpn";
        var args=Environment.GetCommandLineArgs();
        if(args.Contains("--player"))role.SelectedIndex=1;
        else if(args.Contains("--host"))role.SelectedIndex=2;
        else if(args.Contains("--full"))role.SelectedIndex=0;
        if(args.Contains("--vpn"))useVpn.Checked=true;
    }
    void Busy(bool on){
        busy=on;body.Enabled=!on;nav.Enabled=!on;AllowDrop=!on;UseWaitCursor=on;DashboardStatus();
    }
    IProgress<string> Output(){
        return new Progress<string>(message=>{if(!IsDisposed&&busy)status.Text=message;});
    }
    async void SystemCheck(){
        if(busy||host.Running){status.Text="Zatrzymaj serwer przed testem.";return;}
        Busy(true);
        try{
            var output=Output();
            status.Text="Testuję komputer i kopię HLDS…";
            string report=await Task.Run(()=>SystemTest.Run(output.Report));
            status.Text="Raport HTML i JSON w katalogu Friends16.";Steam.Open(report);
        }catch(Exception e){Error(e);}finally{Busy(false);}
    }
    void Intro(){
        Line("Wybierz zakres. Pełna instalacja obejmuje klienta i HLDS. Dodatki są pobierane dopiero po włączeniu efektów lub trybu.");
        Row(role,useVpn);
        Line("LAN działa bez VPN. Przy grze przez Internet wszyscy wybierzcie tę samą prywatną sieć. Sterownik Radmin może wymagać zgody administratora.");
        Row(Btn(File.Exists(Store.FileAt(Pending))?"WZNÓW INSTALACJĘ":"ZAINSTALUJ",()=>Provision(false),true),
            Btn("Sprawdź komputer",Components));
    }
    static bool IsStandard(string map){return "de_dust2 de_inferno de_nuke de_train de_aztec de_dust cs_office cs_assault cs_italy".Split(new char[]{' '}).Contains(map);}
    static bool HostRole(int index){return index!=1;}
    async void Provision(bool repair){
        if(busy||host.Running){status.Text="Zatrzymaj serwer przed instalacją.";return;}
        int selected=role.SelectedIndex;
        bool hosting=HostRole(selected),vpn=useVpn.Checked,client=selected!=3;
        Busy(true);
        try{
            if(!Dependencies.Supported())throw new Exception("Ta instalacja wymaga Windows 10 lub 11 x64.");
            Store.Write(Store.FileAt(Pending),selected+"|"+(vpn?"vpn":"lan"));
            var output=Output();
            var p=Current();
            Install.Storage(hosting);
            if(client&&Steam.Find()!=null&&!Install.Binary(Path.Combine(Steam.Find(),"steam.exe")))throw new Exception("Plik Steam jest zajęty lub uszkodzony. Zakończ aktualizację Steam i ponów próbę.");
            if(client&&Steam.Find()==null&&await Task.Run(()=>Dependencies.SetupVendor("Steam",output.Report))){Reboot();return;}
            if(vpn&&!Dependencies.HasVpn()){
                if(MessageBox.Show("Zainstalować Radmin VPN firmy Famatech? Instalator poprosi o akceptację licencji i może wymagać zgody administratora na sterownik sieciowy.","Prywatna sieć znajomych",MessageBoxButtons.YesNo)!=DialogResult.Yes){
                    status.Text="Pominięto VPN. Odznacz opcję Internet, aby kontynuować przez LAN.";return;
                }
                if(await Task.Run(()=>Dependencies.SetupVendor("Radmin",output.Report))){Reboot();return;}
            }
            if(hosting){
                await Task.Run(()=>{
                    if(!Install.Binary(Install.Cmd)||!Install.Ready()||(repair&&IsStandard(p.Map)&&!File.Exists(Path.Combine(Store.Mod,"maps",p.Map+".bsp"))))
                        Install.Run(output.Report);
                    if(Extensions.Needed(p)&&!Extensions.Ready())Extensions.Install(output.Report);
                    MapsIO.Check(p.Map);
                    if(p.Audio&&Clips.Lines().Any(x=>!File.Exists(Clips.FileFor(x))))throw new Exception("Brakuje klipu. W Muzyce usuń przypisanie lub ponownie dodaj plik.");
                });
                RefreshMaps();
                if(!Install.Ready()||!Install.Binary(Install.Cmd)||Extensions.Needed(p)&&!Extensions.Ready())throw new Exception("Weryfikacja HLDS nie powiodła się.");
                if(repair){
                    if(!File.Exists(profile))p.Save(profile);
                    int candidate=Network.Available(p.Port);
                    if(candidate!=p.Port){
                        port.Value=candidate;Current().Save(profile);
                        MessageBox.Show("Poprzedni port zajęty. Nowy port UDP "+candidate+". Wyślij nowe zaproszenie.");
                    }
                }
            }
            if(client){
                Detect();
                if(!Steam.ValidClient(game)){
                    Steam.Open(game==null?"steam://install/10":"steam://validate/10");
                    Wizard();status.Text="Zaloguj się do Steam i dokończ instalację lub weryfikację gry. Potem kliknij WZNÓW.";return;
                }
            }
            File.Delete(Store.FileAt(Pending));
            Store.Write(Store.FileAt("role.txt"),selected.ToString());
            Done();
            if(vpn){NetworkPage();status.Text="W Radmin VPN wybierz prywatną sieć swojej grupy.";}
            else status.Text="Sprawdzenie plików zakończone. Wybierz serwer lub wklej zaproszenie.";
        }catch(Exception e){Error(e);}finally{Busy(false);}
    }
    void Reboot(){status.Text="Zrestartuj Windows. Po otwarciu launchera kliknij Wznów instalację.";}
    async void VpnInstall(){
        if(busy)return;
        if(Dependencies.HasVpn()){VpnOpen();return;}
        if(MessageBox.Show("Uruchomić instalator Radmin VPN? Wymagana akceptacja licencji i zgoda na sterownik.","Sieć",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;
        Busy(true);
        try{
            var output=Output();
            if(await Task.Run(()=>Dependencies.SetupVendor("Radmin",output.Report)))Reboot();
            else NetworkPage();
        }catch(Exception e){Error(e);}finally{Busy(false);}
    }
    void VpnOpen(){
        string path=Dependencies.VpnGui();
        if(path!=null)Steam.Open(path);
        else if(!Dependencies.HasVpn())VpnInstall();
        else status.Text="Otwórz Radmin VPN z menu Start. Nie znaleziono standardowego skrótu.";
    }
    void VpnGuide(bool create){
        Line(create?"W oknie Radmin VPN wybierz Utwórz sieć. Podaj unikalną nazwę i osobne silne hasło. Podaj je prywatnie znajomym.":"W Radmin VPN wybierz Dołącz do sieci → Sieć prywatna. Wprowadź nazwę i hasło od hosta. Po połączeniu wklej zaproszenie do gry.");
        VpnOpen();
    }
    async void VpnRepair(){
        if(busy)return;
        if(!Dependencies.HasVpn()){VpnInstall();return;}
        Busy(true);
        try{
            string service=Dependencies.VpnService();
            if(service!=null&&!Dependencies.VpnRunning()){
                await Task.Run(()=>{
                    using(var s=new ServiceController(service)){
                        if(s.Status==ServiceControllerStatus.Stopped)s.Start();
                        s.WaitForStatus(ServiceControllerStatus.Running,TimeSpan.FromSeconds(15));
                    }
                });
            }
            NetworkPage();if(Dependencies.VpnAddress()==null)VpnOpen();
        }catch(Exception){status.Text="Uruchom ponownie Radmin VPN. Start usługi może wymagać administratora.";}
        finally{Busy(false);}
    }
    void NetworkPage(){
        Page("Status sieci");
        string ipVpn=Dependencies.VpnAddress();
        Line("Radmin VPN   /   "+(Dependencies.HasVpn()?"wykryty":"brak")+"    •    Usługa   /   "+(Dependencies.VpnRunning()?"działa":"niepotwierdzona"));
        Line("Adres VPN   /   "+(ipVpn??"brak")+"\nSieć znajomych   /   sprawdź nazwę w Radmin VPN");
        Line("Wklej zaproszenie na ekranie Graj. Test UDP mierzy dostępność z tego komputera. Lokalny test hosta nie potwierdza dostępu znajomych.");
        Row(Btn("Zainstaluj VPN",VpnInstall),Btn("Uruchom VPN",VpnOpen));
        Row(Btn("Utwórz sieć",()=>VpnGuide(true)),Btn("Dołącz do sieci",()=>VpnGuide(false)));
        Row(Btn("Napraw połączenie",VpnRepair),Btn("Testuj połączenie",()=>{if(address.Text=="")Join();else Probe(address.Text);},true));
        Row(Btn("Odśwież",NetworkPage),Btn("Diagnostyka",Diagnostics));
    }
    void Components(){
        Page("Stan składników");
        Line(Dependencies.Inventory());
        Line(NetworkInterface.GetIsNetworkAvailable()?"Interfejs aktywny. Internet sprawdzany podczas pobierania.":"Brak aktywnego połączenia.");
        Line("Steam   /   "+(Steam.Find()==null?"brak":"obecny")+"   •   CS 1.6   /   "+(Steam.ValidClient(game)?"pliki obecne":"do sprawdzenia"));
        Line("SteamCMD   /   "+(Install.Binary(Install.Cmd)?"wykryty":"brak")+"   •   HLDS   /   "+(Install.Ready()?"wykryty":"brak lub uszkodzony"));
        Line("Metamod, AMXX, plugin   /   "+(Extensions.Ready()?"zgodne pliki":"brak lub niezgodne • opcjonalne"));
        Line("VPN   /   "+(Dependencies.HasVpn()?"wykryty":"opcjonalny")+"   •   Profil   /   "+mode.Text);
        Row(role,useVpn);
        Row(Btn("NAPRAW WSZYSTKO",()=>Provision(true),true),Btn("Steam i CS",Wizard));
        Row(Btn("SteamCMD i HLDS",()=>Health(true)),Btn("Dodatki",Plugins));
        Row(Btn("Mapy",Maps),Btn("Muzyka",Music));
        Row(Btn("Sieć VPN",NetworkPage),Btn("Sprawdź ponownie",Components));
        TestButton();
    }
    void TestButton(){
        var b=Btn("URUCHOM PEŁNY TEST SYSTEMU",SystemCheck,true);
        b.Width=U(445);Row(b);
    }
}
