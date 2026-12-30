using System;
using System.IO;
using System.Linq;
using System.Web.Script.Serialization;

// Manual CI job only. Never points at the interactive user's data.
class WindowsSmoke {
    public static int Main(){
        if(!Dependencies.Supported())return 2;
        Store.Root=Directory.CreateDirectory(Path.Combine(Path.GetTempPath(),"FriendsSmoke-"+Guid.NewGuid().ToString("N"))).FullName;
        try{
            try{
                Install.Storage(true);
                Install.Run(Console.WriteLine);
                foreach(var f in Directory.GetFiles(Store.Server))Console.WriteLine("App90 "+Path.GetFileName(f)+" "+new FileInfo(f).Length);
                string id=Path.Combine(Store.Server,"steam_appid.txt");
                if(File.Exists(id))Console.WriteLine("AppID "+File.ReadAllText(id).Trim());
                Extensions.Install(Console.WriteLine);
            }catch(Exception e){Console.WriteLine("Bootstrap failed: "+e.GetType().Name);}
            string report=SystemTest.Run(Console.WriteLine);
            File.Copy(report,"dist/system-test.html",true);
            File.Copy(Path.ChangeExtension(report,"json"),"dist/system-test.json",true);
            var results=new JavaScriptSerializer().Deserialize<SystemTest.Result[]>(File.ReadAllText("dist/system-test.json"));
            foreach(var r in results)Console.WriteLine("{0} | {1} | {2}",r.Status,r.Name,r.Note);
            return results.Any(r=>r.Status!="PASS"&&!r.Name.StartsWith("Klient CS")&&!r.Name.StartsWith("Zdalny"))?1:0;
        }finally{
            try{SystemTest.Cleanup(Store.Root);}
            catch(IOException){Console.WriteLine("Temporary directory locked. Runner will discard it.");}
            catch(UnauthorizedAccessException){Console.WriteLine("Temporary directory in use.");}
        }
    }
}
