using System;
using System.IO;
using System.IO.Compression;
using System.Collections.Generic;
using System.Text;
using System.Security.Cryptography;

namespace YouTubeClient {
 internal static class InstalledResources {
  internal const string Name="InfinityTube.itvx07d8d934ecf84342";
  const int MaxItem=64*1024*1024;
  static readonly byte[] Purpose=Encoding.UTF8.GetBytes("InfinityTube/Resources/1/"+typeof(InstalledResources).Assembly.GetName().Version);
  static readonly string Root=AppDomain.CurrentDomain.BaseDirectory;
  static readonly string Bundle=Path.Combine(Root,Name);
  static string Clean(string p){return p.Replace('\\','/');}
  internal static bool Packed(string p){
   p=Clean(p);
   return p=="Main.xaml"||p.StartsWith("Assets/",StringComparison.OrdinalIgnoreCase)||
    p=="Tools/assistant-proxy-url.txt"||
    (p.StartsWith("Tools/Speech/")&&p.EndsWith(".ready.zip"));
  }
  static byte[] Half(byte[] keys,int offset){var key=new byte[32];Buffer.BlockCopy(keys,offset,key,0,32);return key;}
  static byte[] Seal(byte[] data,byte[] keys,string path){
   using(var aes=Aes.Create())using(var mac=new HMACSHA256(Half(keys,32))){
    aes.Key=Half(keys,0);aes.GenerateIV();
    using(var enc=aes.CreateEncryptor()){
     byte[] cipher=enc.TransformFinalBlock(data,0,data.Length);
     var body=new byte[16+cipher.Length+32];
     Buffer.BlockCopy(aes.IV,0,body,0,16);Buffer.BlockCopy(cipher,0,body,16,cipher.Length);
     byte[] label=Encoding.UTF8.GetBytes(path);
     mac.TransformBlock(label,0,label.Length,null,0);mac.TransformFinalBlock(body,0,body.Length-32);
     Buffer.BlockCopy(mac.Hash,0,body,body.Length-32,32);return body;
    }
   }
  }
  static byte[] Bytes(ZipArchiveEntry e,int max){
   if(e==null||e.Length<1||e.Length>max)throw new InvalidDataException("Recurso inválido.");
   byte[] data=new byte[(int)e.Length];
   using(var s=e.Open()){int n;for(int i=0;i<data.Length;i+=n){n=s.Read(data,i,data.Length-i);if(n==0)throw new EndOfStreamException();}if(s.ReadByte()!=-1)throw new InvalidDataException();}
   return data;
  }
  internal static void Write(ZipArchive payload,string folder,List<string> names){
   var keys=new byte[64];using(var random=RandomNumberGenerator.Create())random.GetBytes(keys);
   var target=Path.Combine(folder,Name);
   try{
    using(var file=new FileStream(target,FileMode.Create,FileAccess.Write,FileShare.None))
    using(var output=new ZipArchive(file,ZipArchiveMode.Create)){
     var key=ProtectedData.Protect(keys,Purpose,DataProtectionScope.CurrentUser);
     using(var dest=output.CreateEntry("key").Open())dest.Write(key,0,key.Length);
     var entries=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
     foreach(var e in payload.Entries){
      string path=Clean(e.FullName);
      if(e.Name.Length==0||!Packed(path))continue;
      if(!entries.Add(path)||path.Contains(".."))throw new InvalidDataException();
      byte[] plain=BytesAllowEmpty(e);
      var data=Seal(plain,keys,path);
      using(var dest=output.CreateEntry(path,CompressionLevel.NoCompression).Open())dest.Write(data,0,data.Length);
     }
     if(!entries.Contains("Main.xaml"))throw new InvalidDataException();
    }
    names.Add(Name);
   }finally{Array.Clear(keys,0,keys.Length);}
  }
  static byte[] BytesAllowEmpty(ZipArchiveEntry e){return e.Length==0?new byte[0]:Bytes(e,MaxItem);}
  static readonly Lazy<Dictionary<string,ZipArchiveEntry>> Index=new Lazy<Dictionary<string,ZipArchiveEntry>>(()=>{
   var map=new Dictionary<string,ZipArchiveEntry>(StringComparer.Ordinal);
   var zip=new ZipArchive(new FileStream(Bundle,FileMode.Open,FileAccess.Read,FileShare.Read|FileShare.Delete),ZipArchiveMode.Read);
   foreach(var e in zip.Entries)map.Add(e.FullName,e);
   return map;
  });
  static readonly Lazy<byte[]> Keys=new Lazy<byte[]>(()=>{
   var keys=ProtectedData.Unprotect(Bytes(Index.Value["key"],4096),Purpose,DataProtectionScope.CurrentUser);
   if(keys.Length!=64)throw new InvalidDataException();return keys;
  });
  static string Relative(string full){
   var abs=Path.GetFullPath(full);
   if(!abs.StartsWith(Root,StringComparison.OrdinalIgnoreCase))throw new InvalidDataException();
   return Clean(abs.Substring(Root.Length));
  }
  internal static bool Exists(string full){return File.Exists(Bundle)?Index.Value.ContainsKey(Relative(full)):File.Exists(full);}
  internal static byte[] Read(string full){
   if(!File.Exists(Bundle))return File.ReadAllBytes(full);
   var path=Relative(full);
   var map=Index.Value;
   byte[] body,keys;
   lock(map){keys=Keys.Value;body=Bytes(map[path],MaxItem+64);}
   int count=body.Length-32;
   if(count<32||count%16!=0)throw new InvalidDataException();
   using(var mac=new HMACSHA256(Half(keys,32))){
    byte[] label=Encoding.UTF8.GetBytes(path);
    mac.TransformBlock(label,0,label.Length,null,0);mac.TransformFinalBlock(body,0,count);
    byte[] tag=mac.Hash;int diff=0;
    for(int i=0;i<32;i++)diff|=tag[i]^body[count+i];if(diff!=0)throw new InvalidDataException("Recurso alterado.");
   }
   using(var aes=Aes.Create()){
    aes.Key=Half(keys,0);var iv=new byte[16];Buffer.BlockCopy(body,0,iv,0,16);aes.IV=iv;
    using(var dec=aes.CreateDecryptor())return dec.TransformFinalBlock(body,16,count-16);
   }
  }
  internal static Stream Open(string full){return new MemoryStream(Read(full),false);}
  internal static string Text(string full){using(var s=new StreamReader(Open(full)))return s.ReadToEnd();}
#if !RESOURCE_INSTALLER
  internal static System.Windows.Media.Imaging.BitmapFrame Image(string path){
   using(var s=Open(path))return System.Windows.Media.Imaging.BitmapFrame.Create(s,System.Windows.Media.Imaging.BitmapCreateOptions.None,System.Windows.Media.Imaging.BitmapCacheOption.OnLoad);
  }
#endif
 }
}
