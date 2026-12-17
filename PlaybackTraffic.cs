using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace YouTubeClient {
 public static class PlaybackTraffic {
  static readonly SemaphoreSlim background=new SemaphoreSlim(1,1),total=new SemaphoreSlim(2,2);
  static readonly object stateGate=new object();
  static readonly SemaphoreSlim starts=new SemaphoreSlim(1,1);static DateTime nextStart;
  static DateTime blockedUntil;
  static int failures;
  static string blockReason="";
  sealed class State {public DateTime Until{get;set;}public int Failures{get;set;}public string Reason{get;set;}}
  static string StateFile{get{return Path.Combine(Storage.Folder,"playback-traffic.json");}}
  static PlaybackTraffic(){try{var saved=new JavaScriptSerializer().Deserialize<State>(File.ReadAllText(StateFile));if(saved!=null&&saved.Until<DateTime.UtcNow.AddHours(4)){blockedUntil=saved.Until;failures=Math.Max(0,saved.Failures);blockReason=saved.Reason??"challenge";if(blockReason=="challenge"&&blockedUntil>DateTime.UtcNow.AddSeconds(10))blockedUntil=DateTime.UtcNow.AddSeconds(10);}}catch{}}
  public static bool PrefetchAllowed{get{lock(stateGate)return DateTime.UtcNow>=blockedUntil;}}
  public static void Challenge(){lock(stateGate){if(DateTime.UtcNow<blockedUntil)return;failures=1;blockReason="challenge";blockedUntil=DateTime.UtcNow.AddSeconds(10);Persist();}}
  public static void RateLimited(TimeSpan? retryAfter){lock(stateGate){failures=blockReason=="rate"?Math.Min(8,failures+1):1;blockReason="rate";double seconds=Math.Min(900,30*Math.Pow(2,failures-1));if(retryAfter.HasValue)seconds=Math.Max(seconds,Math.Min(1800,retryAfter.Value.TotalSeconds));blockedUntil=DateTime.UtcNow.AddSeconds(seconds);Persist();}}
  public static void NetworkFailure(){lock(stateGate){failures=blockReason=="network"?Math.Min(6,failures+1):1;blockReason="network";blockedUntil=DateTime.UtcNow.AddSeconds(Math.Min(120,2*Math.Pow(2,failures-1)));Persist();}}
  public static void SessionChanged(){lock(stateGate){blockedUntil=DateTime.MinValue;failures=0;blockReason="";Persist();}}
  static void Persist(){try{Directory.CreateDirectory(Storage.Folder);File.WriteAllText(StateFile,new JavaScriptSerializer().Serialize(new State{Until=blockedUntil,Failures=failures,Reason=blockReason}));}catch{}}
  static void EnsureAllowed(bool watchRequest){lock(stateGate){if(DateTime.UtcNow>=blockedUntil)return;double seconds=Math.Max(1,Math.Ceiling((blockedUntil-DateTime.UtcNow).TotalSeconds));if(blockReason=="rate")throw new ContentAccessException("Acesso temporariamente limitado","O InfinityTube limitou temporariamente as solicitações. O app está aguardando "+seconds.ToString("0")+" segundos antes de tentar novamente.");if(blockReason=="network")throw new ContentAccessException("Conexão temporariamente instável","A última solicitação falhou. O app está aguardando "+seconds.ToString("0")+" segundos antes de tentar novamente.");throw ChallengeError();}}
  public static ContentAccessException ChallengeError(){return new ContentAccessException("Acesso temporariamente limitado","O YouTube recusou a solicitação de reprodução e pediu uma verificação de acesso. Sua sessão foi preservada. Aguarde alguns segundos antes de tentar novamente.");}
  static async Task PaceStartAsync(CancellationToken cancel){await starts.WaitAsync(cancel);try{EnsureAllowed(false);TimeSpan delay=nextStart-DateTime.UtcNow;if(delay>TimeSpan.Zero)await Task.Delay(delay,cancel);cancel.ThrowIfCancellationRequested();EnsureAllowed(false);nextStart=DateTime.UtcNow.AddSeconds(2);}finally{starts.Release();}}
  public static async Task<IDisposable> EnterAsync(bool playback,bool watchRequest,CancellationToken cancel){EnsureAllowed(watchRequest);bool gotBackground=false,gotTotal=false;try{if(!playback){await background.WaitAsync(cancel);gotBackground=true;}await total.WaitAsync(cancel);gotTotal=true;cancel.ThrowIfCancellationRequested();EnsureAllowed(watchRequest);await PaceStartAsync(cancel);return new Lease(gotBackground);}catch{if(gotTotal)total.Release();if(gotBackground)background.Release();throw;}}
  sealed class Lease:IDisposable {bool disposed;readonly bool ownsBackground;public Lease(bool value){ownsBackground=value;}public void Dispose(){if(disposed)return;disposed=true;total.Release();if(ownsBackground)background.Release();}}
  public static DateTime StreamExpiry(NativeStream stream){DateTime expiry=DateTime.UtcNow.AddHours(4);bool found=false;foreach(string value in new[]{stream.Url,stream.AudioUrl}){Uri url;if(!Uri.TryCreate(value,UriKind.Absolute,out url))continue;foreach(string part in url.Query.TrimStart('?').Split('&')){long seconds;if(!part.StartsWith("expire=",StringComparison.Ordinal)||!Int64.TryParse(part.Substring(7),out seconds))continue;try{var time=new DateTime(1970,1,1,0,0,0,DateTimeKind.Utc).AddSeconds(seconds).AddMinutes(-2);if(time<expiry)expiry=time;found=true;}catch{}}}return found?expiry:DateTime.UtcNow.AddMinutes(5);}
 }
}
