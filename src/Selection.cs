using System;
using System.IO;
using System.Linq;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows.Forms;

public partial class App {
    bool searching;
    int selection;
    string trusted,chosen;
    void ChooseGame(string path){
        var selected=GameLibrary.Resolve(path);
        if(selected==null)throw new Exception("Nie znaleziono gry. Wybierz folder z hl.exe lub cstrike.exe i katalogiem cstrike zawierającym liblist.gam oraz cl_dlls/client.dll.");
        if(File.Exists(path)&&!String.Equals(path,GameLibrary.Preferred(selected,path),StringComparison.OrdinalIgnoreCase))
            throw new Exception("Wybierz hl.exe lub cstrike.exe z folderu zainstalowanej gry.");
        selection++;trusted=null;game=selected;chosen=GameLibrary.Preferred(game,path);Store.Write(Store.FileAt("game.txt"),chosen);
        status.Text="Zapisano lokalizację gry.";RefreshClient();Wizard();
    }
    void BrowseExe(){
        using(var d=new OpenFileDialog{Title="Wybierz plik uruchamiający grę",Filter="Counter-Strike|hl.exe;cstrike.exe",InitialDirectory=game??"",RestoreDirectory=true})
            if(d.ShowDialog(this)==DialogResult.OK)ChooseGame(d.FileName);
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
                game=found;chosen=GameLibrary.Executable(game);Store.Write(Store.FileAt("game.txt"),chosen);
                status.Text="Znaleziono Counter-Strike 1.6";
            }else status.Text="Nie znaleziono gry. Wskaż jej folder lub wybierz instalację.";
            if(gameStatus.Parent==body)Wizard();
        }catch(Exception e){if(!IsDisposed)Error(e);}finally{searching=false;}
    }
    async void OfferSteam(){
        if(busy||searching){status.Text="Poczekaj na zakończenie wyszukiwania.";return;}
        Busy(true);
        try{
            var found=await Task.Run(()=>Steam.Games(Steam.Find()).FirstOrDefault(GameLibrary.Valid));
            if(found!=null){ChooseGame(found);return;}
            var output=Output();
            if(Steam.Find()==null){
                if(await Task.Run(()=>GameLibrary.Find(game))!=null){status.Text="Gra jest już na dysku. Steam nie został zainstalowany.";return;}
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
        Line(valid?(GameLibrary.Managed(game)?"Steam • "+game:chosen):"Wskaż folder gry, także spoza biblioteki Steam. Możesz też przeciągnąć tutaj folder lub plik hl.exe.",false,gameStatus);
        Row(Btn("Wskaż plik EXE",BrowseExe,!valid),Btn("Wskaż folder",BrowseGame));
        if(!valid)Row(Btn("Instalacja przez Steam",OfferSteam),Btn("Pomiń i otwórz start",Done));
        else{
            Row(Btn("Przejdź do gry",Done,true),Btn("Uruchom grę",()=>Play("","")));
            if(GameLibrary.Managed(game))Row(Btn("Sprawdź pliki w Steam",()=>Steam.Open("steam://validate/10")));
            else Line("Kopia lokalna. Gra może wymagać własnego logowania. Zgodność z serwerem zależy od wersji i licencji.");
        }
        Row(Btn("Szukaj ponownie",()=>ScanGame(true)),Btn("Własny instalator",()=>LocalInstaller(null)));
        if(valid){
            Line((GameLibrary.Managed(game)?"Steam":"Lokalna")+"   •   wersja EXE "+(FileVersionInfo.GetVersionInfo(chosen).FileVersion??"nieznana"));
            Row(Btn("Wybierz kopię Steam",OfferSteam));
        }
        Row(Btn("Tylko serwer",ServerOnly),Btn("Sprawdź i napraw",Diagnostics));
        if(!Advanced&&!useVpn.Checked&&!File.Exists(Store.FileAt(Pending)))return;
        Section("Składniki dodatkowe");
        Row(role,useVpn);
        Row(Btn("Zastosuj wybór",()=>Provision(false)),Btn("Sprawdź składniki",Components));
        Line("Serwer i sieć są opcjonalne. Wybór składników nie instaluje klienta Steam.");
    }
}
