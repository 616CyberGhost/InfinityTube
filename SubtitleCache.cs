using System;
using System.Collections.Concurrent;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace YouTubeClient {
 public static class SubtitleCache {
  static readonly HttpClient http=new HttpClient{Timeout=TimeSpan.FromSeconds(25),MaxResponseContentBufferSize=4*1024*1024};
  static readonly ConcurrentDictionary<string,Task<string>> pending=new ConcurrentDictionary<string,Task<string>>();
  static string Root{get{return Path.Combine(Path.GetTempPath(),"TubeDesk","Captions");}}
  static string Key(string url){using(var sha=SHA256.Create())return BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(url))).Replace("-","").ToLowerInvariant();}
  public static bool IsManagedFile(string path){try{string full=Path.GetFullPath(path),root=Path.GetFullPath(Root)+Path.DirectorySeparatorChar;return full.StartsWith(root,StringComparison.OrdinalIgnoreCase)&&File.Exists(full)&&String.Equals(Path.GetExtension(full),".vtt",StringComparison.OrdinalIgnoreCase);}catch{return false;}}
  public static async Task<string> GetLocalFileAsync(string url){if(!NativeBackend.IsCaptionUrl(url))throw new InvalidOperationException("A faixa de legenda não é válida.");string file=Path.Combine(Root,Key(url)+".vtt");if(File.Exists(file)&&new FileInfo(file).Length<=4*1024*1024)return file;Task<string> task=pending.GetOrAdd(url,DownloadAsync);try{return await task;}finally{Task<string> ignored;pending.TryRemove(url,out ignored);}}
  static async Task<string> DownloadAsync(string url){Directory.CreateDirectory(Root);string file=Path.Combine(Root,Key(url)+".vtt");for(int attempt=0;attempt<3;attempt++){using(var response=await http.GetAsync(url,HttpCompletionOption.ResponseHeadersRead)){if(response.IsSuccessStatusCode){byte[] bytes=await response.Content.ReadAsByteArrayAsync();if(bytes.Length>4*1024*1024)throw new InvalidOperationException("A legenda excedeu o tamanho permitido.");File.WriteAllBytes(file,bytes);return file;}int status=(int)response.StatusCode;bool retry=status==429||status>=500;if(!retry||attempt==2)throw new HttpRequestException("Não foi possível carregar a faixa de legenda (HTTP "+status+").");double delay=Math.Pow(2,attempt+1);if(response.Headers.RetryAfter!=null){if(response.Headers.RetryAfter.Delta.HasValue)delay=Math.Max(delay,response.Headers.RetryAfter.Delta.Value.TotalSeconds);else if(response.Headers.RetryAfter.Date.HasValue)delay=Math.Max(delay,(response.Headers.RetryAfter.Date.Value-DateTimeOffset.UtcNow).TotalSeconds);}await Task.Delay(TimeSpan.FromSeconds(Math.Max(1,Math.Min(30,delay))));}}throw new HttpRequestException("Não foi possível carregar a legenda.");}
  public static async Task<string> ReadLoadedTextAsync(string url){if(!NativeBackend.IsCaptionUrl(url))return "";string file=Path.Combine(Root,Key(url)+".vtt");if(!File.Exists(file)){Task<string> task;if(!pending.TryGetValue(url,out task))return "";try{file=await task;}catch{return "";}}try{return Parse(File.ReadAllText(file,Encoding.UTF8));}catch{return "";}}
  public static string Parse(string vtt){var output=new System.Collections.Generic.List<string>();string previous="";foreach(string block in Regex.Split(vtt??"",@"\r?\n\s*\r?\n")){var rows=block.Split('\n');int time=Array.FindIndex(rows,r=>r.Contains(" --> "));if(time<0)continue;string text=WebUtility.HtmlDecode(Regex.Replace(String.Join(" ",rows.Skip(time+1)),@"<[^>]+>"," "));text=Regex.Replace(text,@"\s+"," ").Trim();if(text.Length==0||text==previous)continue;string clean=text.StartsWith(previous+" ",StringComparison.Ordinal)?text.Substring(previous.Length).Trim():text;previous=text;if(clean.Length>0)output.Add(clean);}return String.Join(" ",output);}
 }
}
