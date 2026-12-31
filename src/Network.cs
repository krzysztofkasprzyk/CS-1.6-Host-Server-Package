using System;
using System.IO;
using System.Net;
using System.Text;
using System.Net.Sockets;
using System.Net.NetworkInformation;
using System.Linq;
using System.Diagnostics;
using System.Collections.Generic;

static class Network {
    public static IPEndPoint Address(string value){
        string[] fields=value.Trim().Split(new char[]{':'});
        IPAddress ip; int port=27015;
        if(fields.Length>2||!IPAddress.TryParse(fields[0],out ip)||ip.AddressFamily!=AddressFamily.InterNetwork||
            ip.ToString()!=fields[0]||ip.GetAddressBytes()[0]>=224||ip.GetAddressBytes()[0]==0||
            (fields.Length==2&&!Int32.TryParse(fields[1],out port))||port<1||port>65535)
            throw new Exception("Podaj IPv4 lub IPv4:port, np. 192.168.1.5:27015.");
        return new IPEndPoint(ip,port);
    }
    public static IEnumerable<string> Local(){
        foreach(var n in NetworkInterface.GetAllNetworkInterfaces().Where(x=>x.OperationalStatus==OperationalStatus.Up)
            .OrderByDescending(x=>(x.Name+x.Description).ToLowerInvariant().Contains("radmin"))){
            foreach(var u in n.GetIPProperties().UnicastAddresses)
                if(u.Address.AddressFamily==AddressFamily.InterNetwork&&!IPAddress.IsLoopback(u.Address))
                    yield return u.Address+"   /   "+n.Name;
        }
    }
    public static int Available(int port){
        for(int i=0;i<16;i++){
            int candidate=1024+(port-1024+i)%64512;
            try{Free(candidate);return candidate;}catch(SocketException){}
        }
        throw new Exception("Nie znaleziono wolnego portu UDP. Wybierz inny w Trybach gry.");
    }
    public static void Free(int port){
        using(var s=new UdpClient(AddressFamily.InterNetwork)){
            s.ExclusiveAddressUse=true;
            s.Client.Bind(new IPEndPoint(IPAddress.Any,port));
        }
    }
    static byte[] query={255,255,255,255,84};
    static byte[] Request(){return query.Concat(Encoding.ASCII.GetBytes("Source Engine Query\0")).ToArray();}
    static string Field(BinaryReader r){
        var b=new List<byte>();byte v;
        while((v=r.ReadByte())!=0)b.Add(v);
        return Encoding.UTF8.GetString(b.ToArray());
    }
    public class Reply{
        public int Players,Capacity,Protocol,Password=-1;
        public string Name,Map,Endpoint;
        public long Ping;
        public override string ToString(){return Map+"   •   "+Players+" / "+Capacity+" graczy   •   "+Ping+" ms";}
        public void Joinable(){
            if(Protocol!=48)throw new InvalidDataException("Protokół "+Protocol+". Wymagany serwer Steam CS 1.6 (48). Zaktualizuj HLDS.");
            if(Players>=Capacity)throw new Exception("Serwer pełny. Zaczekaj na wolne miejsce.");
        }
    }
    public static string Decode(byte[] b){return Parse(b).ToString();}
    public static Reply Parse(byte[] b){
        using(var r=new BinaryReader(new MemoryStream(b))){
            if(r.ReadInt32()!=-1)throw new InvalidDataException();
            byte type=r.ReadByte();
            var reply=new Reply();if(type==73)reply.Protocol=r.ReadByte();else if(type==109)Field(r);else throw new InvalidDataException();
            reply.Name=Field(r);string map=Field(r);
            if(Field(r)!="cstrike"||!Profile.ValidMap(map))throw new InvalidDataException();
            Field(r);if(type==73)r.ReadUInt16();
            reply.Map=map;reply.Players=r.ReadByte();reply.Capacity=r.ReadByte();
            if(type==109)reply.Protocol=r.ReadByte();
            int skip=type==73?3:2;
            if(r.BaseStream.Length-r.BaseStream.Position>=skip+1){r.ReadBytes(skip);reply.Password=r.ReadByte();}
            if(reply.Capacity<1||reply.Capacity>32||reply.Players>reply.Capacity)throw new InvalidDataException();
            return reply;
        }
    }
    public static bool PingGoldSrc(string target){
        using(var s=new UdpClient()){
            s.Client.ReceiveTimeout=1000;s.Connect(Address(target));
            byte[] request={255,255,255,255,105,0};
            s.Send(request,request.Length);IPEndPoint peer=null;
            try{
                byte[] b=s.Receive(ref peer);
                return b.Length>=5&&BitConverter.ToInt32(b,0)==-1&&b[4]==106;
            }catch(SocketException){return false;}
        }
    }
    public static Reply Retry(string target){
        try{return Query(target);}
        catch(SocketException){System.Threading.Thread.Sleep(300);return Query(target);}
    }
    public static string Info(string target){return Query(target).ToString();}
    public static Reply Query(string target){
        using(var s=new UdpClient()){
            s.Client.ReceiveTimeout=1600;
            s.Connect(Address(target));
            var watch=Stopwatch.StartNew();
            byte[] q=Request();IPEndPoint peer=null;
            for(int i=0;i<2;i++){
                s.Send(q,q.Length);var b=s.Receive(ref peer);
                if(b.Length==9&&b[4]==65&&BitConverter.ToInt32(b,0)==-1){q=Request().Concat(b.Skip(5)).ToArray();continue;}
                var result=Parse(b);result.Endpoint=target;result.Ping=watch.ElapsedMilliseconds;return result;
            }
            throw new InvalidDataException();
        }
    }
    public static string Players(string target){
        using(var s=new UdpClient()){
            s.Client.ReceiveTimeout=1200;s.Connect(Address(target));
            byte[] q={255,255,255,255,85,255,255,255,255};
            IPEndPoint peer=null;
            for(int i=0;i<2;i++){
                s.Send(q,q.Length);var b=s.Receive(ref peer);
                if(b.Length==9&&b[4]==65&&BitConverter.ToInt32(b,0)==-1){Array.Copy(b,5,q,5,4);continue;}
                using(var r=new BinaryReader(new MemoryStream(b))){
                    if(r.ReadInt32()!=-1||r.ReadByte()!=68)throw new InvalidDataException();
                    int count=r.ReadByte();var rows=new List<string>();
                    if(count>32)throw new InvalidDataException();
                    while(count-->0){
                        r.ReadByte();string name=Field(r);int score=r.ReadInt32();r.ReadSingle();
                        rows.Add(name.Replace("\n"," ")+" ("+score+")");
                    }
                    return String.Join("  •  ",rows);
                }
            }
            throw new InvalidDataException();
        }
    }
    public static string[] Discover(int port,string source=null){
        using(var s=new UdpClient(new IPEndPoint(source==null?IPAddress.Any:IPAddress.Parse(source),0))){
            s.EnableBroadcast=true;s.Client.ReceiveTimeout=250;
            var found=new HashSet<string>();var q=Request();
            s.Send(q,q.Length,new IPEndPoint(IPAddress.Broadcast,port));
            var watch=Stopwatch.StartNew();
            while(watch.ElapsedMilliseconds<1400){
                IPEndPoint peer=null;
                try{
                    var b=s.Receive(ref peer);
                    if(b.Length==9&&b[4]==65&&BitConverter.ToInt32(b,0)==-1){
                        var follow=q.Concat(b.Skip(5)).ToArray();s.Send(follow,follow.Length,peer);
                    }else{Decode(b);found.Add(peer.ToString());}
                }catch(IOException){}catch(InvalidDataException){}catch(SocketException){}
            }
            return found.ToArray();
        }
    }
}
