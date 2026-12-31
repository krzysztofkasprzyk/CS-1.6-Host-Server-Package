using System;
using System.IO;
using System.Linq;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows.Forms;

public partial class App {
    void FirstSteps(){
        var args=Environment.GetCommandLineArgs();
        if(args.Contains("--server-only")){ServerOnly();return;}
        if(args.Contains("--repair")){Provision(true);return;}
        if(args.Contains("--local")){LocalInstaller(args.SkipWhile(x=>x!="--local").Skip(1).FirstOrDefault());return;}
        if(args.Contains("--library")){Wizard();OfferSteam();return;}
        if(args.Contains("--existing")||game==null&&Read("first.txt")!="1")Wizard();
        if(game==null)ScanGame(false);
    }
    void ServerOnly(){role.SelectedIndex=3;Provision(false);}
    void LocalInstaller(string path){
        Page("Instalacja gry");
        Line("1. Wskaż oryginalny instalator z zaufanego źródła. Gra nie jest częścią paczki.");
        var file=new TextBox{ReadOnly=true,Text=File.Exists(path)?path:""};
        Row(file,Btn("Wybierz instalator",()=>{
            using(var d=new OpenFileDialog{Filter="Instalator gry|*.exe",RestoreDirectory=true})
                if(d.ShowDialog(this)==DialogResult.OK)file.Text=d.FileName;
        }));
        Line("2. Wklej sumę SHA-256 z niezależnego źródła wydawcy. Jeśli jej nie masz, wybierz istniejącą grę lub Steam.");
        var hash=new TextBox{MaxLength=64};Row(hash);
        Line("3. Potwierdź wydawcę. Folder gry wybierzesz w kreatorze producenta, jeśli daje taką możliwość.");
        Row(Btn("Sprawdź i zainstaluj",()=>InstallLocal(file.Text,hash.Text.Trim()),true),Btn("Wróć do gry",Wizard));
    }
    internal static void VerifyLocal(string path,string expected){
        if(!Path.IsPathRooted(path)||!path.EndsWith(".exe",StringComparison.OrdinalIgnoreCase)||!Install.Binary(path))
            throw new InvalidDataException("Wybierz poprawny plik EXE instalatora.");
        if(expected.Length!=64||!String.Equals(Extensions.Hash(path),expected,StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException("Suma SHA-256 nie zgadza się. Instalator nie zostanie uruchomiony.");
    }
    async void InstallLocal(string path,string expected){
        if(busy||searching){status.Text="Poczekaj na zakończenie wyszukiwania.";return;}
        if(!File.Exists(path)){status.Text="Wskaż plik instalatora.";return;}
        Busy(true);
        try{
            status.Text="Sprawdzam plik i podpis w Windows…";
            using(var locked=File.Open(path,FileMode.Open,FileAccess.Read,FileShare.Read)){
                string signer=await Task.Run(()=>{VerifyLocal(path,expected);return Dependencies.Publisher(path);});
                if(MessageBox.Show(this,"Wydawca: "+signer+"\n"+path+"\nUruchomić instalator? Potwierdź tylko, jeśli ufasz wydawcy i masz prawo używać gry.","Instalacja",MessageBoxButtons.YesNo,MessageBoxIcon.Question,MessageBoxDefaultButton.Button2)!=DialogResult.Yes){status.Text="Anulowano.";return;}
                status.Text="Dokończ instalację w oknie producenta.";
                using(var p=Process.Start(new ProcessStartInfo(path){WorkingDirectory=Path.GetDirectoryName(path),UseShellExecute=true})){
                    if(p==null||!await Task.Run(()=>p.WaitForExit(1800000))||p.ExitCode!=0)
                        throw new IOException("Nie potwierdzono zakończenia instalacji. Sprawdź okno instalatora i wskaż plik gry.");
                }
            }
            var found=await Task.Run(()=>GameLibrary.Find(null));
            if(found!=null)ChooseGame(found);else Wizard();
            status.Text=found==null?"Nie wykryto kompletnej gry. Wskaż zainstalowany EXE.":"Sprawdź wykrytą ścieżkę i uruchom grę.";
        }catch(Exception e){Error(e);}finally{Busy(false);}
    }
}
