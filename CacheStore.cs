using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web.Script.Serialization;

namespace YouTubeClient {
 public static class CacheStore {
  public static readonly string Folder=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"YouTubePersonal","Cache");
  static readonly object gate=new object();
  static DateTime nextAutomaticTrimUtc=DateTime.MinValue;
  static string FileName(string key){using(var hash=SHA256.Create())return Path.Combine(Folder,BitConverter.ToString(hash.ComputeHash(Encoding.UTF8.GetBytes(key))).Replace("-","")+".json");}
  public static T Read<T>(string key,TimeSpan lifetime) where T:class {lock(gate)try{string path=FileName(key);if(!File.Exists(path)||DateTime.UtcNow-File.GetLastWriteTimeUtc(path)>lifetime)return null;var serializer=new JavaScriptSerializer{MaxJsonLength=16000000};string json=File.ReadAllText(path);if(typeof(T)==typeof(System.Collections.Generic.Dictionary<string,object>))return serializer.DeserializeObject(json) as T;return serializer.Deserialize<T>(json);}catch{return null;}}
  public static void Write(string key,object data){lock(gate)try{Directory.CreateDirectory(Folder);File.WriteAllText(FileName(key),new JavaScriptSerializer{MaxJsonLength=16000000}.Serialize(data));if(DateTime.UtcNow>=nextAutomaticTrimUtc){nextAutomaticTrimUtc=DateTime.UtcNow.AddMinutes(5);Trim();}}catch{}}
  public static long Size(){lock(gate)try{return Directory.Exists(Folder)?Directory.GetFiles(Folder,"*.json").Sum(p=>new FileInfo(p).Length):0;}catch{return 0;}}
  public static void Trim(){lock(gate)try{if(!Directory.Exists(Folder))return;var files=new DirectoryInfo(Folder).GetFiles("*.json").Where(f=>(f.Attributes&FileAttributes.ReparsePoint)==0).OrderByDescending(f=>f.LastWriteTimeUtc).ToList();foreach(var file in files){if(DateTime.UtcNow-file.LastWriteTimeUtc>TimeSpan.FromDays(7))file.Delete();}}catch{}}
  public static void Clear(){lock(gate){if(Directory.Exists(Folder))foreach(var file in new DirectoryInfo(Folder).GetFiles("*.json"))if((file.Attributes&FileAttributes.ReparsePoint)==0)file.Delete();NativeBackend.ClearStreamCache();}}
 }
}
