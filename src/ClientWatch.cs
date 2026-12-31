using System;
using System.IO;
using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Text;
using System.Collections.Generic;

internal static class ClientWatch {
    delegate bool Visit(IntPtr window,IntPtr data);
    [DllImport("user32.dll")]static extern bool EnumWindows(Visit callback,IntPtr data);
    [DllImport("user32.dll")]static extern bool IsWindowVisible(IntPtr window);
    [DllImport("user32.dll")]static extern uint GetWindowThreadProcessId(IntPtr window,out int pid);
    [DllImport("user32.dll",CharSet=CharSet.Unicode)]static extern int GetClassName(IntPtr window,StringBuilder name,int length);
    internal static bool Matches(string folder,string image,bool engineWindow){
        if(String.IsNullOrEmpty(folder)||String.IsNullOrEmpty(image)||
           !String.Equals(Path.GetDirectoryName(image),folder,StringComparison.OrdinalIgnoreCase))return false;
        string file=Path.GetFileName(image).ToLowerInvariant();
        return file=="hl.exe"||file=="cstrike.exe"||(engineWindow&&file!="hlds.exe");
    }
    internal static string Window(string folder){
        if(!Dependencies.Windows||String.IsNullOrEmpty(folder))return null;
        string result=null;
        var windows=new Dictionary<int,bool>();
        EnumWindows((handle,data)=>{
            if(!IsWindowVisible(handle))return true;
            int id;GetWindowThreadProcessId(handle,out id);
            var name=new StringBuilder(128);GetClassName(handle,name,name.Capacity);
            bool engine=name.ToString()=="Valve001"||name.ToString()=="SDL_app";
            if(engine||!windows.ContainsKey(id))windows[id]=engine;
            return true;
        },IntPtr.Zero);
        foreach(var entry in windows){
            try{
                using(var p=Process.GetProcessById(entry.Key)){
                    string n=p.ProcessName.ToLowerInvariant();
                    if(!entry.Value&&n!="hl"&&n!="cstrike")continue;
                    string path=p.MainModule.FileName;
                    if(Matches(folder,path,entry.Value)){
                        result=Path.GetFileName(path);
                        if(entry.Value)break;
                    }
                }
            }catch(ArgumentException){}catch(InvalidOperationException){}catch(System.ComponentModel.Win32Exception){}catch(NotSupportedException){}
        }
        return result;
    }
}

public partial class App {
    Label clientIndicator=new Label();
    bool checkingClient;
    void DisplayClient(string window){
        clientIndicator.Text=window==null?"Nie wykryto okna gry":"Gra otwarta  •  "+window;
        clientIndicator.ForeColor=window==null?muted:System.Drawing.Color.LightGreen;
    }
    async void RefreshClient(){
        if(connecting||checkingClient||IsDisposed)return;
        checkingClient=true;
        string folder=game;
        try{
            var window=await Task.Run(()=>ClientWatch.Window(folder));
            if(!IsDisposed&&folder==game&&!connecting)DisplayClient(window);
        }catch(Exception e){Store.Log("Stan okna gry: "+e.GetType().Name);}
        finally{checkingClient=false;}
    }
}
