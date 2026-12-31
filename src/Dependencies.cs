using System;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Security.Principal;
using System.Security.Cryptography.X509Certificates;
using System.ServiceProcess;
using Microsoft.Win32;

static class Dependencies {
    public static readonly Dictionary<string,string[]> Items=Read();
    static Dictionary<string,string[]> Read(){
        var rows=new Dictionary<string,string[]>();
        using(var reader=new StreamReader(Assembly.GetExecutingAssembly().GetManifestResourceStream("dependencies.tsv"))){
            reader.ReadLine();string s;
            while((s=reader.ReadLine())!=null){
                var parts=s.Split(new char[]{'|'});
                if(parts.Length!=12)throw new InvalidDataException("Manifest zależności.");
                rows.Add(parts[0],parts);
            }
        }
        return rows;
    }
    public static bool Windows{get{return Environment.OSVersion.Platform==PlatformID.Win32NT;}}
    public static string Architecture{get{return (Environment.GetEnvironmentVariable("PROCESSOR_ARCHITEW6432")??Environment.GetEnvironmentVariable("PROCESSOR_ARCHITECTURE")??"unknown").ToUpperInvariant();}}
    public static string Build{get{return Windows?(string)Registry.GetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\Windows NT\CurrentVersion","CurrentBuildNumber","0"):"0";}}
    public static string Platform(){
        int build;Int32.TryParse(Build,out build);
        return (build>=22000?"Windows 11":build>=10240?"Windows 10":"System poza zakresem")+" / "+build+" / "+Architecture+" / proces "+(Environment.Is64BitProcess?"x64":"x86");
    }
    public static bool Supported(){
        int build;return Windows&&Architecture=="AMD64"&&Int32.TryParse(Build,out build)&&build>=10240;
    }
    public static string Inventory(){
        if(!Windows)return Platform();
        string result=Platform();
        using(var identity=WindowsIdentity.GetCurrent())
            result+=new WindowsPrincipal(identity).IsInRole(WindowsBuiltInRole.Administrator)?" • administrator":" • zwykłe uprawnienia";
        result+="\n.NET Release "+Registry.GetValue(@"HKEY_LOCAL_MACHINE\SOFTWARE\Microsoft\NET Framework Setup\NDP\v4\Full","Release","?");
        foreach(string arch in new[]{"x86","x64"}){
            string version="nie wykryto";
            foreach(var view in new[]{RegistryView.Registry32,RegistryView.Registry64})
                using(var root=RegistryKey.OpenBaseKey(RegistryHive.LocalMachine,view))
                using(var k=root.OpenSubKey(@"SOFTWARE\Microsoft\VisualStudio\14.0\VC\Runtimes\"+arch))
                    if(k!=null&&Convert.ToInt32(k.GetValue("Installed",0))==1)version=Convert.ToString(k.GetValue("Version","obecny"));
            result+="\nVC++ 14 "+arch+" • "+version;
        }
        string sys=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows),"SysWOW64");
        result+="\nDirect3D 9 x86 • "+(File.Exists(Path.Combine(sys,"d3d9.dll"))?"obecny":"sprawdź system");
        foreach(var d in DriveInfo.GetDrives().Where(x=>x.DriveType==DriveType.Fixed&&x.IsReady))
            result+="\n"+d.Name+" wolne "+d.AvailableFreeSpace/1073741824+" GB";
        var steam=Steam.Find();
        if(steam!=null)result+="\nSteam "+FileVersionInfo.GetVersionInfo(Path.Combine(steam,"steam.exe")).FileVersion+" • "+Steam.Games(steam).Count()+" instalacji CS";
        return result;
    }
    public static string VpnGui(){
        if(!Windows)return null;
        foreach(var folder in new[]{Environment.SpecialFolder.ProgramFilesX86,Environment.SpecialFolder.ProgramFiles})
            foreach(string name in new[]{"RvRvpnGui.exe","RvGuiStarter.exe"}){
                string path=Path.Combine(Environment.GetFolderPath(folder),"Radmin VPN",name);
                if(File.Exists(path))return path;
            }
        return null;
    }
    public static string VpnService(){
        if(!Windows)return null;
        var list=ServiceController.GetServices();
        try{
            var match=list.FirstOrDefault(x=>x.ServiceName.Equals("RvControlSvc",StringComparison.OrdinalIgnoreCase)||x.DisplayName.IndexOf("Radmin VPN",StringComparison.OrdinalIgnoreCase)>=0);
            return match==null?null:match.ServiceName;
        }finally{foreach(var x in list)x.Dispose();}
    }
    public static bool VpnRunning(){
        var name=VpnService();if(name==null)return false;
        using(var svc=new ServiceController(name))return svc.Status==ServiceControllerStatus.Running;
    }
    public static bool HasVpn(){return VpnGui()!=null||VpnService()!=null||NetworkInterface.GetAllNetworkInterfaces().Any(IsVpn);}
    public static bool IsVpn(NetworkInterface n){return (n.Name+" "+n.Description).IndexOf("radmin",StringComparison.OrdinalIgnoreCase)>=0;}
    public static string VpnAddress(){
        foreach(var n in NetworkInterface.GetAllNetworkInterfaces().Where(x=>IsVpn(x)&&x.OperationalStatus==OperationalStatus.Up))
            foreach(var a in n.GetIPProperties().UnicastAddresses)
                if(a.Address.AddressFamily==System.Net.Sockets.AddressFamily.InterNetwork&&!a.Address.ToString().StartsWith("169.254."))return a.Address.ToString();
        return null;
    }

    [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)]
    struct FileTrust {public uint Size;public string Path;public IntPtr Handle,Known;}
    [StructLayout(LayoutKind.Sequential)]
    struct Trust {public uint Size;public IntPtr Policy,Sip;public uint UI,Revocation,Choice;public IntPtr File;public uint Action;public IntPtr State,Url;public uint Flags,Context;public IntPtr Settings;}
    [DllImport("wintrust.dll",ExactSpelling=true)]
    static extern int WinVerifyTrust(IntPtr window,ref Guid action,ref Trust data);
    public static void Verify(string id,string path){
        if(!Install.Binary(path)||Extensions.Hash(path)!=Items[id][6])throw new InvalidDataException("Niezgodny instalator "+id);
        var publisher=Publisher(path);
        if(publisher!=(id=="Steam"?"Valve Corp.":"Famatech Corp."))throw new InvalidDataException("Niewłaściwy wydawca.");
    }
    public static string Publisher(string path){
        if(!Windows)throw new PlatformNotSupportedException();
        var input=new FileTrust{Size=(uint)Marshal.SizeOf(typeof(FileTrust)),Path=path};
        var guid=new Guid("00AAC56B-CD44-11D0-8CC2-00C04FC295EE");
        var data=new Trust{Size=(uint)Marshal.SizeOf(typeof(Trust)),UI=2,Revocation=1,Choice=1,Flags=0x80,File=Marshal.AllocHGlobal((int)input.Size)};
        Marshal.StructureToPtr(input,data.File,false);
        try{
            if(WinVerifyTrust(new IntPtr(-1),ref guid,ref data)!=0)throw new InvalidDataException("Windows nie potwierdził podpisu instalatora. Sprawdź datę i dostęp do Internetu.");
            var signed=X509Certificate.CreateFromSignedFile(path);
            try{
                var cert=new X509Certificate2(signed);
                try{
                return cert.GetNameInfo(X509NameType.SimpleName,false);
                }finally{cert.Reset();}
            }finally{signed.Reset();}
        }finally{Marshal.DestroyStructure(data.File,typeof(FileTrust));Marshal.FreeHGlobal(data.File);}
    }
    public static bool SetupVendor(string id,Action<string> progress){
        if(!Supported())throw new Exception("Wymagany Windows 10 lub 11 x64.");
        bool vpn=id=="Radmin";
        if(vpn?HasVpn():Steam.Find()!=null)return false;
        var row=Items[id];string path=Store.FileAt(row[6]+".exe");
        Extensions.Download(row[5],row[6],path,progress);
        using(var locked=File.Open(path,FileMode.Open,FileAccess.Read,FileShare.Read)){
            Verify(id,path);progress("Dokończ instalację "+id+" w oknie producenta.");
            using(var p=Process.Start(new ProcessStartInfo(path){UseShellExecute=true,WorkingDirectory=Store.Root})){
                if(p==null||!p.WaitForExit(900000))throw new Exception("Dokończ instalację i wybierz Wznów.");
                if(p.ExitCode==3010||p.ExitCode==1641)return true;
                if(p.ExitCode!=0)throw new Exception("Instalator "+id+" zakończony kodem "+p.ExitCode+". Wznów po sprawdzeniu instalacji.");
            }
        }
        if(vpn?!HasVpn():Steam.Find()==null)throw new Exception("Nie wykryto "+id+" po instalacji. Dokończ kreator producenta i wznów.");
        return false;
    }
}
