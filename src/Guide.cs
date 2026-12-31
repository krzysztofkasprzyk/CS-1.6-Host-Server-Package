using System;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;

public partial class App {
    static readonly string[] Topics={
        "Pierwsza instalacja","Dołącz do znajomych","Utwórz serwer","Radmin VPN",
        "Mapy i zasady","Muzyka","Zmiana hosta","Gdy coś nie działa"};
    static readonly string[] Steps={
        "1. Rozpakuj cały ZIP, potem uruchom START.exe.\n2. Wskaż hl.exe lub cstrike.exe. Jeśli masz własny instalator, przygotuj także sumę SHA-256 od wydawcy. Możesz wybrać Steam.\n3. W Mojej grze sprawdź ścieżkę i uruchom klienta. Zamknij grę przed dołączeniem.",
        "1. Zamknij grę. Skopiuj całe prywatne zaproszenie.\n2. Wybierz Wklej zaproszenie. Zaczekaj na mapę i liczbę miejsc.\n3. Kliknij Połącz. Wejście na mapę potwierdź w grze.",
        "1. Wybierz Friends Classic albo ustaw własną mapę i liczbę miejsc.\n2. Uruchom serwer. Przy pierwszym starcie pobierze się HLDS.\n3. Gdy serwer odpowie, wybierz adres wspólnej sieci i skopiuj zaproszenie. Wyślij je prywatnie. Kliknij Graj u siebie.",
        "1. W jednej sieci domowej pomiń VPN. Przez Internet obie osoby instalują Radmin VPN i akceptują sterownik.\n2. Host w Radmin wybiera Sieć → Utwórz sieć i ustawia osobne hasło. Pozostali wybierają Dołącz do sieci.\n3. Sprawdź obecność znajomych. Host wybiera adres Radmin, wyłącza Tylko LAN i wysyła zaproszenie.",
        "1. Wybierz tryb, potem mapę i limit graczy. Tryby z dodatkami są eksperymentalne.\n2. Zapisz profil. Zatrzymaj poprzedni serwer i uruchom nowy.\n3. W Mapach możesz też zaimportować własny BSP lub ZIP i zmienić mapę podczas gry.",
        "1. Wybierz zdarzenie i przeciągnij własny WAV PCM 16 bit do okna muzyki.\n2. Włącz efekty, zapisz profil i uruchom ponownie serwer. Dodatki pobiorą się przy starcie.\n3. Sprawdź pobranie dźwięku u znajomego. W grze wpisz /mute na czacie, aby przełączyć dźwięk.",
        "1. W Trybach gry wybierz Eksportuj i wyślij profil JSON znajomemu.\n2. Nowy host pobiera HLDS, importuje własne zasoby i profil. Profil nie zawiera haseł, map ani nagrań.\n3. Zatrzymaj stary serwer. Nowy host uruchamia mecz i przesyła nowe zaproszenie.",
        "1. Jeśli gra się nie otwiera, wskaż jej właściwy EXE.\n2. Gdy brak odpowiedzi, sprawdź sieć i adres. Uruchom test na obu komputerach.\n3. W razie awarii zamknij HLDS, wybierz Napraw pliki HLDS, potem Pełny test systemu. Nie wyłączaj zapory."};
    void Guide(int index){
        Page("Instrukcja");
        var sections=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList};
        for(int i=0;i<Topics.Length;i++)sections.Items.Add((i+1)+"   /   "+Topics[i]);
        sections.SelectedIndex=index;
        sections.SelectionChangeCommitted+=(s,e)=>Safe(()=>Guide(sections.SelectedIndex));
        Row(sections);
        Line(Steps[index]);
        Action[] open={Wizard,Join,Host,NetworkPage,Settings,Music,Settings,Diagnostics};
        string[] names={"Moja gra","Dołącz","Mój serwer","Status sieci","Tryby gry","Muzyka i efekty","Eksport i import","Diagnostyka"};
        Row(Btn(names[index],open[index],true),Btn(index==7?"Wróć na start":"Następny krok",()=>{if(index==7)Home();else Guide(index+1);}));
        if(index==4)Row(Btn("Mapy",Maps));
        string key=new[]{"Game","Join","Host","Vpn","Modes","Music","Modes","Diagnostics"}[index];
        using(var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream(key+".png")){
            if(stream==null)return;
            using(var src=Image.FromStream(stream)){
                var bitmap=new Bitmap(src); var pic=new PictureBox{Image=bitmap,SizeMode=PictureBoxSizeMode.Zoom,Cursor=Cursors.Hand};
                pic.Disposed+=(s,e)=>bitmap.Dispose();
                pic.Click+=(s,e)=>{using(var previewWindow=new Form{Text=Topics[index],BackColor=ink,Width=Width,Height=Height,StartPosition=FormStartPosition.CenterParent}){
                    previewWindow.Controls.Add(new PictureBox{Dock=DockStyle.Fill,Image=pic.Image,SizeMode=PictureBoxSizeMode.Zoom});
                    previewWindow.ShowDialog(this);
                }};
                Row(pic);Line("Kliknij podgląd, aby go powiększyć.");
            }
        }
    }
}
