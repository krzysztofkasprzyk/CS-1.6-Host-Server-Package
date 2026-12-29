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
        string[] fields=value.Trim().Split(':');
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
    public static string Decode(byte[] b){
        using(var r=new BinaryReader(new MemoryStream(b))){
            if(r.ReadInt32()!=-1)throw new InvalidDataException();
            byte type=r.ReadByte();
            if(type==73)r.ReadByte();else if(type==109)Field(r);else throw new InvalidDataException();
            Field(r);string map=Field(r);
            if(Field(r)!="cstrike"||!Profile.ValidMap(map))throw new InvalidDataException();
            Field(r);if(type==73)r.ReadUInt16();
            return map+"   •   "+r.ReadByte()+" / "+r.ReadByte()+" graczy";
        }
    }
    public static string Info(string target){
        using(var s=new UdpClient()){
            s.Client.ReceiveTimeout=1600;
            s.Connect(Address(target));
            var watch=Stopwatch.StartNew();
            byte[] q=Request();IPEndPoint peer=null;
            for(int i=0;i<2;i++){
                s.Send(q,q.Length);var b=s.Receive(ref peer);
                if(b.Length==9&&b[4]==65){q=Request().Concat(b.Skip(5)).ToArray();continue;}
                return Decode(b)+"   •   "+watch.ElapsedMilliseconds+" ms";
            }
            throw new InvalidDataException();
        }
    }
    public static string[] Discover(int port){
        using(var s=new UdpClient(0)){
            s.EnableBroadcast=true;s.Client.ReceiveTimeout=250;
            var found=new HashSet<string>();var q=Request();
            s.Send(q,q.Length,new IPEndPoint(IPAddress.Broadcast,port));
            var watch=Stopwatch.StartNew();
            while(watch.ElapsedMilliseconds<1400){
                IPEndPoint peer=null;
                try{
                    var b=s.Receive(ref peer);
                    if(b.Length==9&&b[4]==65){
                        var follow=q.Concat(b.Skip(5)).ToArray();s.Send(follow,follow.Length,peer);
                    }else{Decode(b);found.Add(peer.ToString());}
                }catch(IOException){}catch(SocketException){}
            }
            return found.ToArray();
        }
    }
}
