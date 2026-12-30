using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.Win32;

static class GameLibrary {
    public static string Executable(string folder){
        if(String.IsNullOrWhiteSpace(folder))return null;
        foreach(var file in new[]{"hl.exe","cstrike.exe"})
            if(Install.Binary(Path.Combine(folder,file)))return Path.Combine(folder,file);
        return null;
    }
    public static string Preferred(string folder,string path){
        if(!String.IsNullOrEmpty(folder)&&!String.IsNullOrEmpty(path)){
            foreach(string name in new[]{"hl.exe","cstrike.exe"}){
                string candidate=Path.Combine(folder,name);
                if(String.Equals(candidate,path,StringComparison.OrdinalIgnoreCase)&&Install.Binary(candidate))return candidate;
            }
        }
        return Executable(folder);
    }
    public static bool Valid(string folder){
        return !String.IsNullOrWhiteSpace(folder)&&Steam.Complete(folder,"cstrike/liblist.gam")&&
            Install.Binary(Path.Combine(folder,"cstrike/cl_dlls/client.dll"))&&Executable(folder)!=null;
    }
    public static string Resolve(string input){
        if(String.IsNullOrWhiteSpace(input))return null;
        try{
            string folder=Path.GetFullPath(input.Trim().Trim('"')).TrimEnd(Path.DirectorySeparatorChar,Path.AltDirectorySeparatorChar);
            if(File.Exists(folder))folder=Path.GetDirectoryName(folder);
            if(Valid(folder))return folder;
            if(String.Equals(Path.GetFileName(folder),"cstrike",StringComparison.OrdinalIgnoreCase)){
                var parent=Path.GetDirectoryName(folder);
                if(Valid(parent))return parent;
            }
            foreach(string sub in new[]{"Half-Life","Counter-Strike 1.6","steamapps/common/Half-Life"}){
                string candidate=Path.Combine(folder,sub);
                if(Valid(candidate))return candidate;
            }
        }catch(IOException){}catch(UnauthorizedAccessException){}catch(ArgumentException){}catch(NotSupportedException){}
        return null;
    }
    static IEnumerable<string> RegistryFolders(){
        var results=new List<string>();
        foreach(var hive in new[]{RegistryHive.CurrentUser,RegistryHive.LocalMachine})
        foreach(var view in new[]{RegistryView.Registry32,RegistryView.Registry64}){
            try{
                using(var root=RegistryKey.OpenBaseKey(hive,view))
                using(var all=root.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Uninstall")){
                    if(all==null)continue;
                    foreach(string id in all.GetSubKeyNames()){
                        using(var key=all.OpenSubKey(id)){
                            if(key==null)continue;
                            if(Regex.IsMatch(Convert.ToString(key.GetValue("DisplayName","")),@"(?i)counter[ -]?strike|cs ?1[.]6|half[ -]?life"))
                                results.Add(key.GetValue("InstallLocation") as string);
                        }
                    }
                }
            }catch(UnauthorizedAccessException){}catch(IOException){}catch(System.Security.SecurityException){}
        }
        return results;
    }
    public static string Search(string saved,IEnumerable<string> roots){
        var known=Resolve(saved);if(known!=null)return known;
        foreach(var root in roots.Where(x=>!String.IsNullOrWhiteSpace(x)).Distinct(StringComparer.OrdinalIgnoreCase)){
            var folder=Resolve(root);if(folder!=null)return folder;
            try{
                if(!Directory.Exists(root))continue;
                foreach(string child in Directory.EnumerateDirectories(root).Take(350)){
                    if(!Regex.IsMatch(Path.GetFileName(child),@"(?i)counter[ _-]?strike|^cs( |[-_.]|1|$)|half[ -]?life|^steam"))continue;
                    folder=Resolve(child);if(folder!=null)return folder;
                }
            }catch(IOException){}catch(UnauthorizedAccessException){}
        }
        return null;
    }
    public static string Find(string saved){
        var known=Resolve(saved);if(known!=null)return known;
        var roots=new List<string>();
        try{roots.AddRange(Steam.Games(Steam.Find()));}catch(IOException){}catch(UnauthorizedAccessException){}
        if(Dependencies.Windows){
            roots.AddRange(RegistryFolders());
            foreach(var d in DriveInfo.GetDrives().Where(x=>x.DriveType==DriveType.Fixed&&x.IsReady))
                foreach(string sub in new[]{"","Games","Gry","Program Files","Program Files (x86)","SteamLibrary","Steam"})
                    roots.Add(Path.Combine(d.RootDirectory.FullName,sub));
            roots.Add(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory));
        }
        return Search(null,roots);
    }
    public static bool Managed(string game){
        if(!Valid(game))return false;
        try{return Steam.Games(Steam.Find()).Any(x=>String.Equals(Path.GetFullPath(x),Path.GetFullPath(game),StringComparison.OrdinalIgnoreCase));}
        catch(IOException){return false;}catch(UnauthorizedAccessException){return false;}
    }
    public static ProcessStartInfo Command(string folder,string target,string secret,bool managed,string steam,string chosen=null){
        if(!Valid(folder))throw new Exception("Wybierz folder z grą w Ustawieniach.");
        string exe=Preferred(folder,chosen);
        if(!managed&&chosen!=null&&chosen!=exe)throw new Exception("Wybrany plik gry jest niedostępny. Wskaż go ponownie.");
        string args=Path.GetFileName(exe).Equals("hl.exe",StringComparison.OrdinalIgnoreCase)?"-game cstrike":"";
        if(managed){
            if(String.IsNullOrEmpty(steam)||!Install.Binary(Path.Combine(steam,"steam.exe")))throw new Exception("Sprawdź instalację Steam.");
            exe=Path.Combine(steam,"steam.exe");args="-applaunch 10";
        }
        if(!String.IsNullOrEmpty(target)){
            if(!Regex.IsMatch(secret??"", @"\A[A-Za-z0-9_-]{0,30}\z"))throw new Exception("Nieprawidłowe hasło.");
            args+=" +password \""+secret+"\" +connect "+Network.Address(target);
        }
        return new ProcessStartInfo(exe,args){UseShellExecute=false,WorkingDirectory=Path.GetDirectoryName(exe)};
    }
}
