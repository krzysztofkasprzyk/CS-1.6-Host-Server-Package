using System;
using System.Drawing;
using System.Linq;
using System.Net.Sockets;
using System.Threading.Tasks;
using System.Windows.Forms;

public partial class App {
    readonly Label summary=new Label(),resultLine=new Label();
    readonly Label serverDetail=new Label();
    string testedTarget;
    bool lastFailed;
    string LocalAddress(int port){
        string selected=ip.Text;
        if(!Network.Local().Contains(selected))selected=Network.Local().FirstOrDefault();
        return selected==null?null:selected.Split(new char[]{' '})[0]+":"+port;
    }
    static Network.Reply QueryHost(string target,string alternate){
        try{return Network.Query(target);}
        catch(SocketException){
            if(String.IsNullOrEmpty(alternate)||alternate==target)throw;
            return Network.Query(alternate);
        }
    }
    DateTime testedAt;
    Network.Reply testedReply;
    bool testingLink;
    void Summary(){
        Line("",false,summary);Line("",false,serverDetail);UpdateSummary();
    }
    void UpdateSummary(){
        if(summary.Parent!=body)return;
        bool installed=GameLibrary.Valid(game);
        bool recent=!lastFailed&&testedReply!=null&&DateTime.UtcNow-testedAt<TimeSpan.FromSeconds(25);
        bool local=host.Running;
        bool ready=installed&&(local?responding:recent&&testedReply.Protocol==48&&testedReply.Players<testedReply.Capacity);
        string state=!installed?"WYMAGANA NAPRAWA":ready?"GOTOWY DO GRY":lastFailed||local&&(DateTime.UtcNow-host.Started).TotalSeconds>20?"BRAK POŁĄCZENIA":"TRWA KONFIGURACJA";
        string info=local?"Twój serwer  •  "+(responding?live.Text:"oczekiwanie na odpowiedź"):recent?testedTarget+"  •  "+testedReply:"Serwer wyłączony   •   "+Plan();
        summary.Text=state+"     /     "+(installed?"Gra wykryta":"Wskaż grę")+"     /     "+(Dependencies.VpnAddress()!=null?"Radmin ma adres":"VPN opcjonalny");
        summary.ForeColor=ready?Color.LightGreen:!installed?orange:state=="BRAK POŁĄCZENIA"?Color.Salmon:Color.Khaki;
        serverDetail.Text=info;
    }
    void LinkPanel(){
        Page("Test połączenia");
        Line("Host sprawdza własny serwer. Drugi gracz na swoim komputerze wkleja zaproszenie do tego samego meczu.");
        Row(Btn("Testuj mój serwer",()=>{
            if(!host.Running){status.Text="Najpierw uruchom swój serwer.";return;}
            TestLink("127.0.0.1:"+host.Active.Port,LocalAddress(host.Active.Port));
        }),Btn("Testuj zaproszenie",()=>TestLink(ParseInvite(Clipboard.GetText())[0]),true));
        Line("Czekam na wybór testu.",false,resultLine);
        Row(Btn("Ustawienia sieci",NetworkPage),Btn("Wróć",Diagnostics));
    }
    async void TestLink(string target,string alternate=null){
        if(testingLink)return;
        testingLink=true;testedReply=null;
        try{
            resultLine.Text="Sprawdzam serwer…";status.Text="Test połączenia…";
            var response=await Task.Run(()=>alternate==null?Network.Retry(target):QueryHost(target,alternate));
            if(IsDisposed)return;
            lastFailed=false;target=response.Endpoint;testedTarget=target;testedReply=response;testedAt=DateTime.UtcNow;
            resultLine.Text="Odpowiedź serwera   /   "+target+"\n"+response+"\nProtokół "+response.Protocol+". Test nie potwierdza logowania ani hasła.";
            response.Joinable();
            status.Text="Serwer odpowiada   •   "+response;
        }catch(Exception e){
            if(!IsDisposed){
                lastFailed=true;string note=e is SocketException?"Brak odpowiedzi. Sprawdź adres hosta, VPN i zaporę.":e is System.IO.InvalidDataException?"Nieprawidłowa odpowiedź lub niezgodny serwer.":e.Message;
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
