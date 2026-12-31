using System;
using System.IO;
using System.Linq;
using System.Windows.Forms;

public partial class App {
    readonly CheckBox advanced=new CheckBox{Text="Pokaż opcje zaawansowane"};
    bool Advanced {get{return advanced.Checked;}}
    const string Preference="advanced.txt";
    void InitView(){
        advanced.Checked=Read(Preference)=="1";
        ApplyView();
        advanced.CheckedChanged+=(s,e)=>Safe(()=>{
            Store.Write(Store.FileAt(Preference),Advanced?"1":"0");
            ApplyView();
            Diagnostics();
        });
    }
    void ApplyView(){
        nav.SuspendLayout();
        foreach(var b in nav.Controls.OfType<ActionButton>()){
            b.Visible=Advanced||b.Glyph<=2||b.Glyph==9||b.Glyph>=10;
            if(b.Glyph==1)b.Text=Advanced?"Graj":"Dołącz";
            if(b.Glyph==2)b.Text=Advanced?"Hostuj serwer":"Mój serwer";
            if(b.Glyph==9)b.Text=Advanced?"Ustawienia":"Moja gra";
        }
        foreach(var l in nav.Controls.OfType<Label>())if(l.Text=="SERWER")l.Visible=Advanced;
        nav.AutoScrollPosition=System.Drawing.Point.Empty;
        nav.ResumeLayout();
    }
    void SimpleHome(){
        if(host.Running){RunningPanel();return;}
        Summary();
        Row(Btn("Graj ze znajomymi",Join,true),Btn("Utwórz serwer",Host));
        Row(Btn("Sprawdź i napraw",Diagnostics),Btn("Jak zagrać?",()=>Guide(0)));
        Section("Szybki start");
        Row(Btn("Graj u siebie",PlayHere),Btn("Wklej zaproszenie",PastePreview));
        Line("RC9    •    Aktualizacje ręczne    •    F1 otwiera instrukcję");
    }
    string Plan(){return mode.Text+"   •   "+map.Text+"   •   "+slots.Value+" miejsc";}
    void PlayHere(){
        if(busy||connecting)return;
        if(!GameLibrary.Valid(game)){Wizard();status.Text="Najpierw wybierz plik gry.";return;}
        if(host.Running){PlayLocal();return;}
        if(!Install.Ready()&&MessageBox.Show(this,"Pobrać serwer przez SteamCMD i rozpocząć grę? Przygotuj co najmniej 2 GB miejsca.","Pierwszy mecz",MessageBoxButtons.YesNo)!=DialogResult.Yes)return;
        Repair(true,true,false,false,true);
    }
    void PlayLocal(){
        if(!host.Running){Host();return;}
        Play("127.0.0.1:"+host.Active.Port,host.Secret,generation);
    }
    void RunningPanel(){
        Row(Btn("Graj u siebie",PlayLocal,true),Btn("Kopiuj zaproszenie",CopyInvite));
        Line(host.Active.Name+"   •   "+host.Active.Mode);
        Line("",false,signal);Line(responding?live.Text:"Sprawdzam połączenie…",false,live);DashboardStatus();
        Section("Adres dla znajomych");
        RefreshAddresses();Row(ip);
        Line("Wybierz wspólną sieć. Zaproszenie zawiera hasło, więc wyślij je prywatnie.");
        Row(Btn("Zatrzymaj serwer",StopHost));
    }
    void RefreshAddresses(){
        string previous=ip.Text;ip.Items.Clear();ip.Items.AddRange(Network.Local().ToArray());
        if(ip.Items.Count>0)ip.SelectedIndex=Math.Max(0,ip.Items.IndexOf(previous));
    }
    void SimpleHost(){
        if(host.Running){RunningPanel();return;}
        Section("Mapa i liczba miejsc");Row(map,slots);
        Section("Tryb gry");Row(mode,Btn("Friends Classic",()=>{Apply(new Profile());Host();}));
        if(mode.SelectedIndex>=4)Line("Eksperymentalny tryb wymaga dodatków. Testuj najpierw Classic.");

        Row(Btn("Graj u siebie",PlayHere,true),Btn(Install.Ready()?"Tylko uruchom serwer":"Pobierz i uruchom serwer",()=>Repair(true,true,false)));
        Line("Graj u siebie uruchomi serwer i grę. Po starcie skopiuj zaproszenie dla znajomych.");
        Row(switches["LAN"]);Line("Przy grze przez Radmin VPN pozostaw wyłączone.");
        Row(Btn("Napraw pliki HLDS",()=>Repair(true,false,false,true)),Btn("Diagnostyka",Diagnostics));
    }
    internal static string[] ParseInvite(string input){
        var parts=input.Trim().Split(new char[]{'|'});
        if(parts.Length>2||parts.Length==2&&!System.Text.RegularExpressions.Regex.IsMatch(parts[1],@"\A[A-Za-z0-9_-]{1,30}\z"))
            throw new InvalidDataException("Nieprawidłowe zaproszenie. Poproś hosta o nową kopię.");
        return new[]{Network.Address(parts[0]).ToString(),parts.Length==2?parts[1]:""};
    }
    void PasteAndPlay(){
        if(!GameLibrary.Valid(game)){Wizard();return;}
        var invite=ParseInvite(Clipboard.GetText());
        address.Text=invite[0];joinKey.Text=invite[1];
        if(invite[1]==""){ManualJoin();return;}
        Remember("recent",invite[0]);Play(invite[0],invite[1]);
    }
    void SimpleJoin(){
        Row(Btn("Wklej zaproszenie",PastePreview,true),Btn("Wpisz adres",ManualJoin));
        Line("Skopiuj od znajomego całe zaproszenie, razem z hasłem.");
        Row(Btn("Szukaj w LAN",Discover),Btn("Szukaj w Radmin VPN",()=>DiscoverOn(true)));
        Row(Btn("Ostatnie i ulubione",ManualJoin),Btn("Uruchom samą grę",()=>Play("","")));
    }
    void ManualJoin(){
        Page("Dołącz do gry");Banner("Dołącz do gry","ADRES SERWERA",false);
        string old=address.Text,key=joinKey.Text;
        address.Items.Clear();
        foreach(var item in (Read("stars")+"\n"+Read("recent")).Split(new char[]{'\n'}).Where(x=>x!="").Distinct())address.Items.Add(item);
        address.Text=old;joinKey.Text=key;
        Section("Adres IP lub IP i port");Row(address,Btn("Dodaj do ulubionych",()=>{Remember("stars",Network.Address(address.Text).ToString());status.Text="Adres dodany."; }));
        Line("Wybierz serwer i sprawdź połączenie.",false,resultLine);
        Section("Hasło");Row(joinKey,Btn("Sprawdź",()=>TestLink(Network.Address(address.Text).ToString())));
        Row(Btn("Połącz",()=>{var target=Network.Address(address.Text).ToString();Remember("recent",target);Play(target,joinKey.Text);},true),Btn("Wróć",Join));
    }
}
