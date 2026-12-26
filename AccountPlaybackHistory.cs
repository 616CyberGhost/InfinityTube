using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace YouTubeClient {
 public enum AccountWatchRecordStatus { Recorded, Accepted, Paused, StateUnknown, NotConnected, PlaybackStopped, Unavailable, RetryLater }
 public sealed partial class AccountService {
  readonly SemaphoreSlim historyRecordingGate=new SemaphoreSlim(1,1);
  readonly HttpClient historyHttp;
  sealed class HistoryReportSession{public string PlaybackUrl,WatchtimeUrl,Cpn,VisitorData,SourcePlaybackUrl,SourceWatchtimeUrl,SourceVisitorData,TrackingSource;public bool Started,TvLookupDone;}
  sealed class TvHistoryTracking{public string PlaybackUrl,WatchtimeUrl,VisitorData;}
  sealed class TvPlayerContext{public int SignatureTimestamp;}
  const string HistoryTvClientVersion="7.20261020.18.00";
  const string HistoryTvUserAgent="Mozilla/5.0 (Linux armeabi-v7a; Android 7.1.2; Fire OS 6.0) Cobalt/22.lts.3.306369-gold (unlike Gecko) v8/8.8.278.8-jit gles Starboard/13, Amazon_ATV_mediatek8695_2019/NS6294 (Amazon, AFTMM, Wireless) com.amazon.firetv.youtube/22.3.r2.v66.0";
  int historyPlayerSignatureTimestamp;DateTime historyPlayerContextExpiresUtc;
  readonly Dictionary<string,HistoryReportSession> historyReports=new Dictionary<string,HistoryReportSession>();
  public string LastHistoryRecordDetail{get;private set;}
  public string LastHistoryRecordSource{get;private set;}
  void HistoryDetail(string value){LastHistoryRecordDetail=value;}

  public async Task<AccountWatchRecordStatus> RecordPlayedVideoAsync(string videoId,CancellationToken cancel,Func<bool> stillPlaying=null,string playbackSessionId=null,double watchedFrom=0,double watchedTo=0,string playbackTrackingUrl=null,string playbackWatchtimeUrl=null,double durationSeconds=0,string visitorData=null,bool trackingAuthenticated=false){
   if(!NativeBackend.IsVideoId(videoId))throw new ArgumentException("Vídeo inválido.");
   if(!HasSession){HistoryDetail("session_missing");return AccountWatchRecordStatus.NotConnected;}
   LastHistoryRecordSource="unknown";
   if(!trackingAuthenticated){playbackTrackingUrl=null;playbackWatchtimeUrl=null;visitorData=null;}
   await historyRecordingGate.WaitAsync(cancel);
   try{
    var active=session;int operation=revision;
    Func<bool> valid=()=>!cancel.IsCancellationRequested&&!disposed&&System.Object.ReferenceEquals(session,active)&&operation==revision&&(stillPlaying==null||stillPlaying());
    if(!valid()){HistoryDetail("playback_stopped_before_state_check");return AccountWatchRecordStatus.PlaybackStopped;}
    var history=await BrowseInternalAsync("FEhistory",null,cancel);
    if(!valid()){HistoryDetail("playback_stopped_after_state_check");return AccountWatchRecordStatus.PlaybackStopped;}
    if(history.HistoryPaused==true){HistoryDetail("history_paused");return AccountWatchRecordStatus.Paused;}
    if(!history.HistoryPaused.HasValue){HistoryDetail("history_state_unknown");return AccountWatchRecordStatus.StateUnknown;}

    string key=revision+":"+videoId+":"+(playbackSessionId??Guid.NewGuid().ToString("N"));
    HistoryReportSession report;
    if(!historyReports.TryGetValue(key,out report)||report.SourcePlaybackUrl!=playbackTrackingUrl||report.SourceWatchtimeUrl!=playbackWatchtimeUrl||report.SourceVisitorData!=(visitorData??"")){
     if(historyReports.Count>=32)historyReports.Clear();
      report=new HistoryReportSession{PlaybackUrl=playbackTrackingUrl,WatchtimeUrl=playbackWatchtimeUrl,VisitorData=visitorData??"",SourcePlaybackUrl=playbackTrackingUrl,SourceWatchtimeUrl=playbackWatchtimeUrl,SourceVisitorData=visitorData??"",TrackingSource=trackingAuthenticated?"authenticated-extractor":"unverified",Cpn=RandomValue(12)};
     historyReports[key]=report;
    }
     if(!report.TvLookupDone){try{var tv=await FetchTvHistoryTrackingAsync(videoId,report.Cpn,cancel);if(tv!=null){report.PlaybackUrl=tv.PlaybackUrl;report.WatchtimeUrl=tv.WatchtimeUrl;if(!String.IsNullOrWhiteSpace(tv.VisitorData))report.VisitorData=tv.VisitorData;report.TvLookupDone=true;report.TrackingSource="tv-player";HistoryDetail("tv_player_tracking_selected");}else HistoryDetail("tv_player_tracking_unavailable");}catch(OperationCanceledException){throw;}catch{HistoryDetail("tv_player_tracking_unavailable");}}
     LastHistoryRecordSource=report.TrackingSource;
    if(String.IsNullOrWhiteSpace(report.PlaybackUrl)){HistoryDetail("tv_tracking_url_missing");return AccountWatchRecordStatus.Unavailable;}
    if(!HasRequiredTrackingContext(report.PlaybackUrl)){HistoryDetail("tv_tracking_context_incomplete");return AccountWatchRecordStatus.Unavailable;}
    Uri target=HistoryTrackingUri(report.PlaybackUrl,videoId,false,watchedFrom,watchedTo,durationSeconds,report.Cpn);
    if(target==null){HistoryDetail("tv_playback_url_rejected");return AccountWatchRecordStatus.Unavailable;}
    if(!valid()){HistoryDetail("playback_stopped_before_event");return AccountWatchRecordStatus.PlaybackStopped;}
    if(!report.Started){
    using(var response=await SendSessionRequestAsync(historyHttp,()=>CreateHistoryTrackingRequest(target,videoId,report.VisitorData,true),cancel)){
      int status=(int)response.StatusCode;
      if(status==429||status>=500){HistoryDetail("tv_playback_http_"+status);return AccountWatchRecordStatus.RetryLater;}
      if(response.StatusCode!=HttpStatusCode.NoContent){HistoryDetail("tv_playback_http_"+status);return AccountWatchRecordStatus.Unavailable;}
      report.Started=true;
     }
    }
    if(watchedTo>watchedFrom&&watchedFrom>=0&&!Double.IsInfinity(watchedTo)&&!Double.IsNaN(watchedTo)){
     Uri watchTarget=HistoryTrackingUri(report.WatchtimeUrl,videoId,true,watchedFrom,watchedTo,durationSeconds,report.Cpn);
     if(watchTarget!=null){
      if(!valid()){HistoryDetail("playback_stopped_before_watchtime");return AccountWatchRecordStatus.PlaybackStopped;}
      using(var response=await SendSessionRequestAsync(historyHttp,()=>CreateHistoryTrackingRequest(watchTarget,videoId,report.VisitorData,false),cancel)){
       int status=(int)response.StatusCode;
       if(status==429||status>=500){HistoryDetail("tv_watchtime_http_"+status);return AccountWatchRecordStatus.RetryLater;}
       if(response.StatusCode!=HttpStatusCode.NoContent){HistoryDetail("tv_watchtime_http_"+status);return AccountWatchRecordStatus.Unavailable;}
      }
     }else if(!String.IsNullOrWhiteSpace(report.WatchtimeUrl)){HistoryDetail("tv_watchtime_url_rejected");return AccountWatchRecordStatus.Unavailable;}
    }

    // A 204 means the TV stats event was accepted. Verify asynchronously in the
    // account feed; it can take a few seconds before FEhistory reflects it.
    for(int attempt=0;attempt<2;attempt++){
     await Task.Delay(attempt==0?1500:3500,cancel);
     if(!valid()){HistoryDetail("event_accepted_feed_check_cancelled");return AccountWatchRecordStatus.Accepted;}
     try{
      var refreshed=await BrowseInternalAsync("FEhistory",null,cancel);
      if(refreshed.Videos.Any(v=>v!=null&&v.Id==videoId)){HistoryDetail("confirmed_in_FEhistory");return AccountWatchRecordStatus.Recorded;}
     }catch(OperationCanceledException){throw;}catch{HistoryDetail("event_accepted_feed_check_failed");return AccountWatchRecordStatus.Accepted;}
    }
    HistoryDetail("event_accepted_not_yet_listed");return AccountWatchRecordStatus.Accepted;
   }finally{historyRecordingGate.Release();}
  }

  HttpRequestMessage CreateHistoryTrackingRequest(Uri target,string videoId,string visitorData,bool playback){
   var request=new HttpRequestMessage(HttpMethod.Get,target);
   request.Headers.Referrer=new Uri("https://www.youtube.com/watch?v="+videoId);
   request.Headers.TryAddWithoutValidation("Origin","https://www.youtube.com");
   request.Headers.TryAddWithoutValidation("User-Agent",HistoryTvUserAgent);
   if(playback){
    request.Headers.TryAddWithoutValidation("X-Youtube-Client-Name","7");
    request.Headers.TryAddWithoutValidation("X-Youtube-Client-Version","7.20261020.18.00");
    request.Headers.TryAddWithoutValidation("X-Goog-Request-Time",UnixTimeSeconds());
    if(!String.IsNullOrWhiteSpace(visitorData))request.Headers.TryAddWithoutValidation("X-Goog-Visitor-Id",visitorData);
   }
   return request;
  }

  async Task<TvPlayerContext> FetchTvPlayerContextAsync(CancellationToken cancel){
   if(historyPlayerSignatureTimestamp>0&&historyPlayerContextExpiresUtc>DateTime.UtcNow)return new TvPlayerContext{SignatureTimestamp=historyPlayerSignatureTimestamp};
   string config;using(var response=await http.GetAsync("https://www.youtube.com/tv_config?action_get_config=true&client=lb4&theme=cl",cancel)){if(!response.IsSuccessStatusCode||response.Content.Headers.ContentLength>4194304)return null;config=await response.Content.ReadAsStringAsync();}
   Match playerPath=Regex.Match(config,"\\\"WEB_PLAYER_CONTEXT_CONFIG_ID_LIVING_ROOM_WATCH\\\":\\{.*?\\\"jsUrl\\\":\\\"(.*?)\\\"",RegexOptions.Singleline);if(!playerPath.Success)return null;
   string path=playerPath.Groups[1].Value.Replace("\\/","/");Uri playerUri;if(!path.StartsWith("/s/player/",StringComparison.Ordinal)||!Uri.TryCreate("https://www.youtube.com"+path,UriKind.Absolute,out playerUri)||playerUri.Host!="www.youtube.com")return null;
   string playerJs;using(var response=await http.GetAsync(playerUri,cancel)){if(!response.IsSuccessStatusCode||response.Content.Headers.ContentLength>16777216)return null;playerJs=await response.Content.ReadAsStringAsync();}
   Match timestampMatch=Regex.Match(playerJs,"signatureTimestamp:(\\d+)");int timestamp;if(!timestampMatch.Success||!Int32.TryParse(timestampMatch.Groups[1].Value,NumberStyles.None,CultureInfo.InvariantCulture,out timestamp)||timestamp<=0)return null;
   historyPlayerSignatureTimestamp=timestamp;historyPlayerContextExpiresUtc=DateTime.UtcNow.AddHours(4);return new TvPlayerContext{SignatureTimestamp=timestamp};
  }

  async Task<TvHistoryTracking> FetchTvHistoryTrackingAsync(string videoId,string cpn,CancellationToken cancel){
   var playerContext=await FetchTvPlayerContextAsync(cancel);if(playerContext==null){HistoryDetail("tv_player_context_unavailable");return null;}
   var client=new Dictionary<string,object>{{"clientName","TVHTML5"},{"clientVersion",HistoryTvClientVersion},{"clientScreen","WATCH"},{"userAgent",HistoryTvUserAgent},{"acceptLanguage","pt"},{"acceptRegion","BR"},{"utcOffsetMinutes",-180}};
   var context=new Dictionary<string,object>{{"client",client},{"user",new Dictionary<string,object>{{"enableSafetyMode",false},{"lockedSafetyMode",false}}}};
   var contentPlayback=new Dictionary<string,object>{{"html5Preference","HTML5_PREF_WANTS"},{"lactMilliseconds",60000},{"isInlinePlaybackNoAd",true},{"signatureTimestamp",playerContext.SignatureTimestamp}};
   var capabilities=new Dictionary<string,object>{{"supportsVp9Encoding",true},{"supportXhr",false}};
   var playbackContext=new Dictionary<string,object>{{"contentPlaybackContext",contentPlayback},{"devicePlaybackCapabilities",capabilities}};
   var body=new Dictionary<string,object>{{"context",context},{"videoId",videoId},{"cpn",cpn},{"racyCheckOk",true},{"contentCheckOk",true},{"playbackContext",playbackContext}};
   using(var response=await SendSessionRequestAsync(historyHttp,()=>{var request=new HttpRequestMessage(HttpMethod.Post,"https://www.youtube.com/youtubei/v1/player?prettyPrint=false");request.Headers.TryAddWithoutValidation("User-Agent",HistoryTvUserAgent);request.Headers.TryAddWithoutValidation("X-Youtube-Client-Name","7");request.Headers.TryAddWithoutValidation("X-Youtube-Client-Version",HistoryTvClientVersion);request.Headers.Referrer=new Uri("https://www.youtube.com/tv/watch#/watch?v="+videoId);request.Content=new StringContent(new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(body),System.Text.Encoding.UTF8,"application/json");return request;},cancel)){
    if(response.StatusCode!=HttpStatusCode.OK){HistoryDetail("tv_player_http_"+(int)response.StatusCode);return null;}
    var root=Decode(await response.Content.ReadAsStringAsync());if(Text(Object(root,"videoDetails"),"videoId")!=videoId||Text(Object(root,"playabilityStatus"),"status")!="OK"){HistoryDetail("tv_player_not_playable");return null;}
    var tracking=Object(root,"playbackTracking");string playback=Text(Object(tracking,"videostatsPlaybackUrl"),"baseUrl"),watchtime=Text(Object(tracking,"videostatsWatchtimeUrl"),"baseUrl");if(String.IsNullOrWhiteSpace(playback)||!HasRequiredTrackingContext(playback))return null;
    return new TvHistoryTracking{PlaybackUrl=playback,WatchtimeUrl=watchtime,VisitorData=Text(Object(root,"responseContext"),"visitorData")};
   }
  }

  static bool HasRequiredTrackingContext(string value){
   Uri uri;if(!Uri.TryCreate(value,UriKind.Absolute,out uri))return false;var query=ParseQuery(uri.Query.TrimStart('?'));string item;
   return query.TryGetValue("ei",out item)&&!String.IsNullOrWhiteSpace(item)&&query.TryGetValue("vm",out item)&&!String.IsNullOrWhiteSpace(item)&&query.TryGetValue("of",out item)&&!String.IsNullOrWhiteSpace(item);
  }

  static string UnixTimeSeconds(){return ((long)(DateTime.UtcNow-new DateTime(1970,1,1,0,0,0,DateTimeKind.Utc)).TotalSeconds).ToString(CultureInfo.InvariantCulture);}

  internal static Uri HistoryTrackingUri(string value,string videoId,bool watch,double watchedFrom,double watchedTo,double durationSeconds,string cpn){
   Uri uri;if(!Uri.TryCreate(value,UriKind.Absolute,out uri)||uri.Scheme!="https"||!uri.IsDefaultPort||!String.IsNullOrEmpty(uri.UserInfo)||!(uri.Host=="www.youtube.com"||uri.Host=="s.youtube.com"||uri.Host=="youtube.com")||uri.AbsolutePath!=(watch?"/api/stats/watchtime":"/api/stats/playback"))return null;
   var query=ParseQuery(uri.Query.TrimStart('?'));string id;
   if(query.TryGetValue("v",out id)&&id!=videoId||query.TryGetValue("docid",out id)&&id!=videoId)return null;
   // Keep the exact TV player tracking context (format/client/version and
   // experiment parameters). Only add fields needed to associate this event
   // with the video and playback session; replacing server-provided values
   // can make an otherwise valid watch event look inconsistent to YouTube.
   if(!query.ContainsKey("ns"))query["ns"]="yt";
   query["cpn"]=cpn;
   if(!query.ContainsKey("ver"))query["ver"]="2";
   if(!query.ContainsKey("el"))query["el"]="detailpage";
   query["docid"]=videoId;
   if(durationSeconds>0&&!Double.IsNaN(durationSeconds)&&!Double.IsInfinity(durationSeconds)&&!query.ContainsKey("len"))query["len"]=durationSeconds.ToString("0.###",CultureInfo.InvariantCulture);
   if(watch){query["st"]=Math.Max(0,watchedFrom).ToString("0.###",CultureInfo.InvariantCulture);query["et"]=Math.Max(0,watchedTo).ToString("0.###",CultureInfo.InvariantCulture);query["cmt"]=query["et"];}
   else if(watchedTo>0)query["cmt"]=Math.Max(0,watchedTo).ToString("0.###",CultureInfo.InvariantCulture);
   // Preserve the stats host supplied by the TV player response; it is part of
   // the response's tracking context and must not be rewritten to another host.
   var builder=new UriBuilder(uri){Fragment="",Query=String.Join("&",query.Select(p=>Uri.EscapeDataString(p.Key)+"="+Uri.EscapeDataString(p.Value)))};return builder.Uri;
  }
  internal static Uri HistoryTrackingUri(string value,string videoId,string nonce,bool watch=false){return HistoryTrackingUri(value,videoId,watch,0,0,0,nonce);}
 }
 public partial class Shell {
  NativePlayer historyRecordPlayer;string historyRecordVideo;CancellationTokenSource historyRecordCancel;
  string historyPlaybackSessionId;double historyRangeStart;bool historyRecordBusy,historyRecordFinished;int historyRecordAttempts;double historyPreviousPosition,historyPlayedSeconds;DateTime historyRecordRetry;
  AccountWatchRecordStatus lastAccountHistoryRecord=AccountWatchRecordStatus.NotConnected;void HistorySyncDiagnostic(string state){try{string path=System.IO.Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory,"history-sync-diagnostics.log");if(System.IO.File.Exists(path)&&new System.IO.FileInfo(path).Length>32768)System.IO.File.WriteAllText(path,"");System.IO.File.AppendAllText(path,DateTime.UtcNow.ToString("u")+" "+state+Environment.NewLine);}catch{}}
  void CancelAccountPlaybackHistory(){if(historyRecordCancel!=null){historyRecordCancel.Cancel();historyRecordCancel.Dispose();historyRecordCancel=null;}historyRecordPlayer=null;historyRecordBusy=false;historyRecordFinished=false;}
  void AccountPlaybackHistoryTick(){
   if(player==null||current==null||!NativeBackend.IsVideoId(current.Id)||lastStream==null||lastStream.Video==null||!String.Equals(lastStream.Video.Id,current.Id,StringComparison.Ordinal)||HistoryAccount==null||!HistoryAccount.HasSession)return;
   if(historyRecordPlayer!=player||historyRecordVideo!=current.Id){CancelAccountPlaybackHistory();historyRecordPlayer=player;historyRecordVideo=current.Id;historyRecordCancel=new CancellationTokenSource();historyRecordAttempts=0;historyPlayedSeconds=0;historyPreviousPosition=player.PositionSeconds;historyRangeStart=historyPreviousPosition;historyPlaybackSessionId=Guid.NewGuid().ToString("N");historyRecordRetry=DateTime.MinValue;HistorySyncDiagnostic("PlaybackStarted connected="+HistoryAccount.HasSession+" fullScope="+HistoryAccount.HasScope("https://www.googleapis.com/auth/youtube"));}
   double position=player.PositionSeconds,delta=position-historyPreviousPosition;historyPreviousPosition=position;
   if(player.IsPaused||player.EndReached){historyRangeStart=position;return;}if(delta>0&&delta<2)historyPlayedSeconds+=delta;else historyRangeStart=position;
    if(historyPlayedSeconds<(historyRecordAttempts==0 ? 0.5 : 5.0)||historyRecordBusy||historyRecordFinished||DateTime.UtcNow<historyRecordRetry)return;
   SendAccountPlaybackHistory(player,current.Id,historyRecordCancel.Token);
  }
  async void SendAccountPlaybackHistory(NativePlayer active,string videoId,CancellationToken cancel){
   historyRecordBusy=true;int attempt=++historyRecordAttempts;
   try{
    var stream=lastStream;var source=HistoryAccount;if(stream==null||stream.Video==null||!String.Equals(stream.Video.Id,videoId,StringComparison.Ordinal)){historyRecordBusy=false;return;}var result=await source.RecordPlayedVideoAsync(videoId,cancel,()=>player==active&&current!=null&&current.Id==videoId&&!active.IsPaused,historyPlaybackSessionId,historyRangeStart,historyPreviousPosition,stream.PlaybackTrackingUrl,stream.PlaybackWatchtimeUrl,current==null?0:current.DurationSeconds,stream.PlaybackVisitorData,stream.PlaybackTrackingAuthenticated);
    if(cancel.IsCancellationRequested||historyRecordPlayer!=active)return;lastAccountHistoryRecord=result;HistorySyncDiagnostic("Result video="+videoId+" source="+source.LastHistoryRecordSource+" authenticatedTracking="+stream.PlaybackTrackingAuthenticated+" status="+result+" detail="+source.LastHistoryRecordDetail+" attempt="+attempt);historyRangeStart=historyPreviousPosition;
    historyRecordFinished=result==AccountWatchRecordStatus.Recorded;
    historyRecordRetry=DateTime.UtcNow.AddSeconds(result==AccountWatchRecordStatus.Paused?60:result==AccountWatchRecordStatus.Accepted&&attempt==1?0:result==AccountWatchRecordStatus.Accepted?15:attempt==1?15:60);
    if(result==AccountWatchRecordStatus.Paused||result==AccountWatchRecordStatus.StateUnknown||result==AccountWatchRecordStatus.NotConnected){historyRecordAttempts=0;historyRecordRetry=DateTime.UtcNow.AddSeconds(60);}else if(attempt>=3){historyRecordAttempts=0;historyRecordRetry=DateTime.UtcNow.AddMinutes(5);}
   }catch(OperationCanceledException){}catch(Exception failure){HistorySyncDiagnostic("FailureType="+failure.GetType().Name+" reauthorization="+HistoryAccount.RequiresReauthorization);if(!cancel.IsCancellationRequested&&historyRecordPlayer==active){PaintAccountHistoryActions();lastAccountHistoryRecord=AccountWatchRecordStatus.RetryLater;historyRecordRetry=DateTime.UtcNow.AddSeconds(attempt==1?15:60);if(attempt>=3){historyRecordAttempts=0;historyRecordRetry=DateTime.UtcNow.AddMinutes(5);}}}
   finally{if(historyRecordPlayer==active)historyRecordBusy=false;}
  }
 }
}
