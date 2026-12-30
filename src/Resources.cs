using System;
using System.IO;
using System.IO.Compression;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

static class MapsIO {
    public static string SafePath(string path){
        path=path.Replace('\\','/').Trim();
        if(path.StartsWith("cstrike/",StringComparison.OrdinalIgnoreCase))path=path.Substring(8);
        if(!path.Contains("/")&&(path.EndsWith(".bsp")||path.EndsWith(".res")))path="maps/"+path;
        if(!Regex.IsMatch(path,@"\A(?:maps/[\w-]+\.(?:bsp|res)|[\w-]+\.wad|models/(?:[\w-]+/)*[\w-]+\.mdl|sprites/(?:[\w-]+/)*[\w-]+\.spr|sound/(?:[\w-]+/)*[\w-]+\.wav|gfx/env/[\w-]+\.tga)\z",RegexOptions.IgnoreCase)||
           Regex.IsMatch(path,@"(?:^|/)(con|aux|nul|prn|com\d|lpt\d)(?:\.|/)",RegexOptions.IgnoreCase)||path.Length>150)
            throw new InvalidDataException("Niedozwolony zasób: "+path);
        return path;
    }
    public static void Check(string name,string stage=null){
        if(!Profile.ValidMap(name))throw new InvalidDataException("Nieprawidłowa nazwa mapy.");
        string rel="maps/"+name;
        Func<string,string> find=x=>stage!=null&&File.Exists(Path.Combine(stage,x))?Path.Combine(stage,x):Path.Combine(Store.Mod,x);
        string file=find(rel+".bsp");
        if(!File.Exists(file))throw new InvalidDataException("Brak mapy "+name+". Zainstaluj ją w Mapach.");
        using(var reader=new BinaryReader(File.OpenRead(file))){
            if(reader.BaseStream.Length<124||reader.ReadInt32()!=30)throw new InvalidDataException("Wymagana mapa GoldSrc BSP 30.");
            for(int i=0;i<15;i++){
                long start=reader.ReadInt32(),len=reader.ReadInt32();
                if(start<0||len<0||start+len>reader.BaseStream.Length||(i==0&&len==0))throw new InvalidDataException("Uszkodzony nagłówek BSP.");
            }
        }
        string res=find(rel+".res");
        if(!File.Exists(res))return;
        if(new FileInfo(res).Length>65536)throw new InvalidDataException("Za duży RES.");
        foreach(var line in File.ReadLines(res)){
            string path=line.Split(new[]{"//"},StringSplitOptions.None)[0].Trim().Trim('"');
            if(path=="")continue;
            path=SafePath(path);
            if(!File.Exists(find(path))&&!File.Exists(Path.Combine(Store.Server,"valve",path)))
                throw new InvalidDataException("Brakuje "+path+". Poproś o pełną paczkę.");
        }
    }
    public static string Import(string source){
        string stage=Directory.CreateDirectory(Store.FileAt("map-"+Guid.NewGuid().ToString("N"))).FullName;
        var added=new List<string>();
        var paths=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        try{
            if(new FileInfo(source).Length>134217728)throw new InvalidDataException("Limit mapy 128 MB.");
            if(Path.GetExtension(source).ToLowerInvariant()==".zip"){
                long total=0;
                using(var z=ZipFile.OpenRead(source)){
                    if(z.Entries.Count>512)throw new InvalidDataException("Limit 512 plików.");
                    foreach(var e in z.Entries){
                        if(e.Name=="")continue;
                        string path=SafePath(e.FullName);
                        if(!paths.Add(path)||e.Length>134217728||(total+=e.Length)>268435456)throw new InvalidDataException("Duplikat lub zbyt duże archiwum.");
                        string dest=Path.Combine(stage,path);
                        Directory.CreateDirectory(Path.GetDirectoryName(dest));
                        using(var input=e.Open())using(var output=File.Create(dest)){
                            byte[] buf=new byte[65536];int n;
                            while((n=input.Read(buf,0,buf.Length))>0){
                                if(output.Length+n>e.Length)throw new InvalidDataException();
                                output.Write(buf,0,n);
                            }
                            if(output.Length!=e.Length)throw new InvalidDataException();
                        }
                    }
                }
            }else{
                string path=SafePath(Path.GetFileName(source));
                Directory.CreateDirectory(Path.Combine(stage,"maps"));paths.Add(path);File.Copy(source,Path.Combine(stage,path));
            }
            var maps=paths.Where(x=>x.EndsWith(".bsp",StringComparison.OrdinalIgnoreCase)).Select(x=>Path.GetFileNameWithoutExtension(x)).ToArray();
            if(maps.Length!=1)throw new Exception("Wybierz jedną mapę BSP z zasobami.");
            foreach(var x in paths.Where(x=>x.EndsWith(".res",StringComparison.OrdinalIgnoreCase)))
                if(Path.GetFileNameWithoutExtension(x)!=maps[0])throw new Exception("Obcy plik RES.");
            Check(maps[0],stage);
            foreach(string x in paths){
                string dest=Path.Combine(Store.Mod,x);
                Directory.CreateDirectory(Path.GetDirectoryName(dest));
                for(var d=new DirectoryInfo(Path.GetDirectoryName(dest));d!=null;d=d.Parent)
                    if((d.Attributes&FileAttributes.ReparsePoint)!=0)throw new InvalidDataException("Folder połączony dowiązaniem.");
                File.Move(Path.Combine(stage,x),dest);added.Add(dest);
            }
            return maps[0];
        }catch{foreach(string file in added)File.Delete(file);throw;}
        finally{Directory.Delete(stage,true);}
    }
}

static class Clips {
    public static string ListFile{get{return Store.FileAt("sounds.txt");}}
    public static string[] Lines(){
        if(!File.Exists(ListFile))return new string[0];
        var lines=File.ReadAllLines(ListFile);
        if(lines.Length>24||lines.Any(x=>!Regex.IsMatch(x,@"\A[a-z]+ (?:\*|STEAM_[0-5]:[01]:\d{1,12}) friends/[a-f0-9]{24}\.wav (?:[1-9]|1[0-2])\z")))
            throw new InvalidDataException("Niepoprawna playlista. Sprawdź kopię sounds.txt.bak.");
        return lines;
    }
    public static string FileFor(string line){return Path.Combine(Store.Mod,"sound",line.Split(new char[]{' '})[2]);}
    public static void Add(string file,string tag,string owner,int start,int seconds,bool normalize){
        if(!Regex.IsMatch(owner,@"\A(?:\*|STEAM_[0-5]:[01]:\d{1,12})\z")||!Regex.IsMatch(tag,@"\A[a-z]+\z")||start<0||seconds<1||seconds>12)
            throw new Exception("Podaj * lub SteamID, np. STEAM_0:1:12345.");
        if(new FileInfo(file).Length>67108864)throw new Exception("Limit pliku to 64 MB.");
        string folder=Directory.CreateDirectory(Path.Combine(Store.Mod,"sound/friends")).FullName;
        string temp=Path.Combine(folder,Guid.NewGuid()+".wav");
        try{
            int count=Convert(file,temp,start,seconds,normalize);
            string key=Extensions.Hash(temp).Substring(0,24);
            string line=tag+" "+owner+" friends/"+key+".wav "+((count+22049)/22050);
            var list=Lines().ToList();
            if(list.Contains(line))return;
            if(list.Count>=24)throw new Exception("Limit 24 przypisań.");
            if(!File.Exists(FileFor(line)))File.Move(temp,FileFor(line));
            list.Add(line);Store.Write(ListFile,String.Join("\n",list));
        }finally{File.Delete(temp);}
    }
    static int Convert(string file,string temp,int start,int seconds,bool normalize){
        string wav="Wymagany WAV PCM 16 bit, mono lub stereo.";
        using(var r=new BinaryReader(File.OpenRead(file))){
            if(r.ReadInt32()!=0x46464952)throw new InvalidDataException(wav);
            r.ReadInt32();if(r.ReadInt32()!=0x45564157)throw new InvalidDataException(wav);
            int channels=0,rate=0;
            while(r.BaseStream.Position+8<=r.BaseStream.Length){
                int type=r.ReadInt32(),size=r.ReadInt32();long pos=r.BaseStream.Position;
                if(size<0||pos+size>r.BaseStream.Length)throw new InvalidDataException(wav);
                if(type==0x20746d66&&size>=16){
                    if(r.ReadInt16()!=1)throw new InvalidDataException(wav);
                    channels=r.ReadInt16();rate=r.ReadInt32();r.ReadInt32();r.ReadInt16();
                    if(r.ReadInt16()!=16||channels<1||channels>2||rate<8000||rate>192000)throw new InvalidDataException(wav);
                }
                if(type==0x61746164&&rate>0){
                    long frames=size/(channels*2)-(long)start*rate;
                    int count=(int)Math.Min(seconds*22050,frames*22050/rate);
                    if(frames<=0||count<=0)throw new Exception("Początek poza nagraniem.");
                    r.BaseStream.Position=pos+(long)start*rate*channels*2;
                    var raw=r.ReadBytes((int)Math.Min(frames,seconds*rate)*channels*2);
                    var samples=new int[count];int max=1;
                    for(int i=0;i<count;i++){
                        int j=(int)((long)i*rate/22050)*channels*2;
                        int v=BitConverter.ToInt16(raw,j);
                        if(channels==2)v=(v+BitConverter.ToInt16(raw,j+2))/2;
                        samples[i]=v;max=Math.Max(max,Math.Abs(v));
                    }
                    using(var w=new BinaryWriter(File.Create(temp))){
                        w.Write(0x46464952);w.Write(36+count*2);w.Write(0x45564157);w.Write(0x20746d66);w.Write(16);
                        w.Write((short)1);w.Write((short)1);w.Write(22050);w.Write(44100);w.Write((short)2);w.Write((short)16);
                        w.Write(0x61746164);w.Write(count*2);
                        foreach(int v in samples)w.Write((short)(normalize?v*28000/max:v));
                    }
                    return count;
                }
                r.BaseStream.Position=pos+size+size%2;
            }
        }
        throw new InvalidDataException(wav);
    }
}
