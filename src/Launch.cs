using System;
using System.IO;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows.Forms;

public partial class App {
    internal static string InspectClient(Process p,bool deadline){
        p.Refresh();
        if(p.HasExited){

            return "Proces zakończył się przed wykryciem okna gry. Kod wyjścia 0x"+p.ExitCode.ToString("X8")+".";
        }
        return ClientState(p.MainWindowHandle!=IntPtr.Zero,deadline);
    }
    internal static string ClientState(bool visible,bool deadline){
        if(visible)return "";
        return deadline?"Przez 20 sekund nie wykryto okna gry. Proces nadal działa.":null;
    }
    async Task LaunchClient(ProcessStartInfo cmd,bool managed){
        string name=Path.GetFileName(cmd.FileName),folder=game;
        clientIndicator.Text="Otwieram grę…";
        status.Text="Uruchamiam "+name+"…";
        using(var process=await Task.Run(()=>Process.Start(cmd))){
            if(IsDisposed)return;
            if(process==null)throw new Exception("Windows nie zwrócił informacji o procesie gry.");

            var clock=Stopwatch.StartNew();
            while(!IsDisposed){
                int elapsed=(int)clock.Elapsed.TotalSeconds;
                var window=await Task.Run(()=>ClientWatch.Window(folder));
                if(IsDisposed||game!=folder)return;
                if(window!=null){DisplayClient(window);status.Text="Wykryto okno gry.";return;}
                if(managed&&elapsed>=20){status.Text="Sprawdź okno Steam. Nadal szukam gry.";return;}
                string result=!managed&&elapsed>=20?InspectClient(process,true):null;
                if(result!=null){
                    if(result==""){status.Text="Wykryto okno "+name+".";return;}
                    Store.Log(name+" • "+result);
                    status.Text=name+" • "+result;
                    if(MessageBox.Show(this,status.Text+"\n\nJeśli gra się nie otworzyła, sprawdź, który plik uruchamia ją poza launcherem. Jeśli proces nadal działa, zamknij go przed ponowną próbą.\n\nPrzejść do wyboru pliku gry?","Start gry",MessageBoxButtons.YesNo,MessageBoxIcon.Warning)==DialogResult.Yes)Wizard();
                    return;
                }
                status.Text="Czekam na okno "+name+"   •   "+elapsed+" / 20 s";
                await Task.Delay(650);
            }
        }
    }
}
