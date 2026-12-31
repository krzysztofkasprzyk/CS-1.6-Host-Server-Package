using System;
using System.Drawing;
using System.Linq;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.Windows.Forms;

public partial class App {
    readonly Label summary=new Label(),resultLine=new Label();
    string testedTarget;
    DateTime testedAt;
    Network.Reply testedReply;
    bool testingLink;
    void Summary(){
        bool installed=GameLibrary.Valid(game);
        bool recent=testedReply!=null&&DateTime.UtcNow-testedAt<TimeSpan.FromSeconds(25);
        bool local=host.Running;
        bool ready=installed&&(local?responding:recent&&testedReply.Protocol==48&&testedReply.Players<testedReply.Capacity);
        string state=!installed?"WYMAGANA NAPRAWA":ready?"GOTOWY DO GRY":local&&(DateTime.UtcNow-host.Started).TotalSeconds>20?"BRAK POŁĄCZENIA":"TRWA KONFIGURACJA";
        string info=local?"Twój serwer  •  "+(responding?live.Text:"oczekiwanie na odpowiedź"):recent?testedTarget+"  •  "+testedReply:"Serwer wyłączony   •   "+Plan();
        Line(state+"     /     "+(installed?"Gra wykryta":"Wskaż grę")+"     /     "+(Dependencies.VpnAddress()!=null?"Radmin ma adres":"VPN opcjonalny"),false,summary);
        summary.ForeColor=ready?Color.LightGreen:!installed?orange:state=="BRAK POŁĄCZENIA"?Color.Salmon:Color.Khaki;
        Line(info);
    }
    void LinkPanel(){
        Page("Test połączenia");
        Line("Host sprawdza własny serwer. Drugi gracz na swoim komputerze wkleja zaproszenie do tego samego meczu.");
        Row(Btn("Testuj mój serwer",()=>{
            if(!host.Running){status.Text="Najpierw uruchom swój serwer.";return;}
            TestLink("127.0.0.1:"+host.Active.Port);
        }),Btn("Testuj zaproszenie",()=>TestLink(ParseInvite(Clipboard.GetText())[0]),true));
        Line("Czekam na wybór testu.",false,resultLine);
        Row(Btn("Ustawienia sieci",NetworkPage),Btn("Wróć",Diagnostics));
    }
    async void TestLink(string target){
        if(testingLink)return;
        testingLink=true;testedReply=null;
        try{
            resultLine.Text="Sprawdzam serwer…";status.Text="Test połączenia…";
            var response=await Task.Run(()=>Network.Retry(target));
            if(IsDisposed)return;
            testedTarget=target;testedReply=response;testedAt=DateTime.UtcNow;
            resultLine.Text="Odpowiedź serwera   /   "+target+"\n"+response+"\nProtokół "+response.Protocol+". Test nie potwierdza logowania ani hasła.";
            response.Joinable();
            status.Text="Serwer odpowiada   •   "+response;
        }catch(Exception e){
            if(!IsDisposed){
                string note=e is SocketException?"Brak odpowiedzi. Sprawdź adres hosta, VPN i zaporę.":e is System.IO.InvalidDataException?"Nieprawidłowa odpowiedź lub niezgodny serwer.":e.Message;
                resultLine.Text=note;status.Text=note;
            }
        }finally{testingLink=false;}
    }
    void PastePreview(){
        var invite=ParseInvite(Clipboard.GetText());
        address.Text=invite[0];joinKey.Text=invite[1];
        ManualJoin();TestLink(invite[0]);
    }
}
