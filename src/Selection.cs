using System;
using System.IO;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows.Forms;

public partial class App {
    bool searching;
    int selection;
    string trusted;
    void ChooseGame(string path){
        var selected=GameLibrary.Resolve(path);
        if(selected==null)throw new Exception("Nie znaleziono gry. Wybierz folder z hl.exe lub cstrike.exe i katalogiem cstrike zawierającym liblist.gam oraz cl_dlls/client.dll.");
        selection++;trusted=null;game=selected;Store.Write(Store.FileAt("game.txt"),game);
        status.Text="Zapisano lokalizację gry.";Wizard();
    }
    void BrowseGame(){
        using(var d=new FolderBrowserDialog{Description="Wybierz folder Counter-Strike 1.6 lub katalog cstrike",ShowNewFolderButton=false})
            if(d.ShowDialog(this)==DialogResult.OK)ChooseGame(d.SelectedPath);
    }
    async void ScanGame(bool refresh){
        if(searching||busy)return;
        searching=true;int version=selection;
        try{
            status.Text="Szukam gry w bibliotekach i typowych folderach…";
            string saved=refresh?null:game;
            var found=await Task.Run(()=>GameLibrary.Find(saved));
            if(IsDisposed||version!=selection)return;
            if(found!=null){
                game=found;Store.Write(Store.FileAt("game.txt"),game);
                status.Text="Znaleziono Counter-Strike 1.6";
            }else status.Text="Nie znaleziono gry. Wskaż jej folder lub wybierz instalację.";
            if(gameStatus.Parent==body)Wizard();
        }catch(Exception e){if(!IsDisposed)Error(e);}finally{searching=false;}
    }
    async void OfferSteam(){
        if(busy||searching){status.Text="Poczekaj na zakończenie wyszukiwania.";return;}
        Busy(true);
        try{
            var found=await Task.Run(()=>GameLibrary.Find(game));
            if(found!=null){ChooseGame(found);return;}
            var output=Output();
            if(Steam.Find()==null){
                if(MessageBox.Show(this,"Nie znaleziono gry. Czy pobrać i uruchomić instalator Steam firmy Valve?\n\nJeżeli masz już grę, wybierz Nie i wskaż jej folder.","Zainstalować Steam?",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes){
                    status.Text="Pominięto Steam. Możesz wskazać folder lub korzystać z serwera.";return;
                }
                if(await Task.Run(()=>Dependencies.SetupVendor("Steam",output.Report))){Reboot();return;}
            }
            if(MessageBox.Show(this,"Otworzyć instalację Counter-Strike 1.6 w Steam? Potrzebujesz konta z licencją na grę.","Instalacja gry",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)==DialogResult.Yes){
                Steam.Open("steam://install/10");status.Text="Dokończ instalację w Steam, potem kliknij Szukaj ponownie.";
            }
        }catch(Exception e){Error(e);}finally{Busy(false);}
    }
    void Wizard(){
        Page("Twoja gra");
        bool valid=GameLibrary.Valid(game);
        Banner(valid?"Counter-Strike 1.6":"Wybierz grę",valid?"GRA ZNALEZIONA":"KONFIGURACJA",false);
        Line(valid?game:"Wskaż folder gry, także spoza biblioteki Steam. Możesz też przeciągnąć tutaj folder lub plik hl.exe.",false,gameStatus);
        Row(Btn("Wskaż folder",BrowseGame,!valid),Btn("Szukaj ponownie",()=>ScanGame(true)));
        if(!valid)Row(Btn("Instalacja przez Steam",OfferSteam),Btn("Pomiń i otwórz start",Done));
        else{
            Row(Btn("Przejdź do gry",Done,true),Btn("Uruchom grę",()=>Play("","")));
            if(GameLibrary.Managed(game))Row(Btn("Sprawdź pliki w Steam",()=>Steam.Open("steam://validate/10")));
            else Line("Kopia lokalna. Gra może wymagać własnego logowania. Zgodność z serwerem zależy od wersji i licencji.");
        }
        Section("Składniki dodatkowe");
        Row(role,useVpn);
        Row(Btn("Zastosuj wybór",()=>Provision(false)),Btn("Sprawdź składniki",Components));
        Line("Serwer i sieć są opcjonalne. Wybór składników nie instaluje klienta Steam.");
    }
}
