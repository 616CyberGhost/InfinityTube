using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace YouTubeClient {
 public sealed class BrowsePage {public List<NativeVideo> Videos {get;set;}public string Next {get;set;}public string Message {get;set;}public bool? HistoryPaused {get;set;}}
 public sealed partial class AccountService {
  public async Task<BrowsePage> BrowseInternalAsync(string browseId,string continuation=null,System.Threading.CancellationToken cancellation=default(System.Threading.CancellationToken)){
   if(!new[]{"FEhistory","VLWL","VLLL","FEsubscriptions","default","FEmy_youtube"}.Contains(browseId))throw new ArgumentException("Seção inválida.");
   var body=new Dictionary<string,object>{{"context",new Dictionary<string,object>{{"client",new Dictionary<string,object>{{"clientName","TVHTML5"},{"clientVersion","7.20261020.18.00"},{"hl","pt"},{"gl","BR"}}}}}};
   if(String.IsNullOrEmpty(continuation))body["browseId"]=browseId;else body["continuation"]=continuation;
   string payload=new JavaScriptSerializer().Serialize(body);
   using(var response=await SendSessionRequestAsync(http,()=>new HttpRequestMessage(HttpMethod.Post,"https://www.youtube.com/youtubei/v1/browse?prettyPrint=false"){Content=new StringContent(payload,Encoding.UTF8,"application/json")},cancellation)){string json=await response.Content.ReadAsStringAsync();if(!response.IsSuccessStatusCode)throw new InvalidOperationException(response.StatusCode==System.Net.HttpStatusCode.Forbidden?"O Google não autorizou o acesso a esta seção com a sessão atual.":"Esta seção do InfinityTube está indisponível (HTTP "+(int)response.StatusCode+").");return ParseBrowse(json);}
  }

  public static BrowsePage ParseBrowse(string json){var serializer=new JavaScriptSerializer{MaxJsonLength=16000000,RecursionLimit=200};var result=new BrowsePage{Videos=new List<NativeVideo>(),Message="",Next="",HistoryPaused=null};var decoded=serializer.DeserializeObject(json);var envelope=decoded as Dictionary<string,object>;if(envelope==null)throw new InvalidOperationException("A resposta desta seção está incompleta. Tente novamente mais tarde.");if(envelope.ContainsKey("error"))throw new InvalidOperationException("O YouTube retornou uma falha ao consultar esta seção. Sua sessão foi mantida.");WalkBrowse(decoded,result);result.Videos=result.Videos.GroupBy(v=>v.Id).Select(g=>g.First()).ToList();return result;}
  static void WalkBrowse(object value,BrowsePage result){var map=value as Dictionary<string,object>;if(map!=null){
   object toggleRaw;if(map.TryGetValue("toggleButtonRenderer",out toggleRaw)){var toggle=toggleRaw as Dictionary<string,object>;if(toggle!=null){object state;var off=Object(Object(toggle,"defaultServiceEndpoint"),"pauseWatchHistoryEndpoint");var on=Object(Object(toggle,"toggledServiceEndpoint"),"resumeWatchHistoryEndpoint");if(off.Count>0&&on.Count>0&&toggle.TryGetValue("isToggled",out state)&&state is bool)result.HistoryPaused=(bool)state;}}
   foreach(var entry in map)if(entry.Value is string&&!result.HistoryPaused.HasValue)ReadHistoryState((string)entry.Value,result);
   foreach(var entry in map){if(entry.Key=="tileRenderer"||entry.Key=="videoRenderer"||entry.Key=="gridVideoRenderer"||entry.Key=="playlistVideoRenderer"||entry.Key=="compactVideoRenderer"||entry.Key=="videoWithContextRenderer"||entry.Key=="lockupViewModel"){
     var tile=entry.Value as Dictionary<string,object>;if(tile!=null){string id=Text(tile,"videoId");if(!NativeBackend.IsVideoId(id))id=Text(tile,"contentId");if(!NativeBackend.IsVideoId(id))id=FindString(tile,"videoId");
      if(NativeBackend.IsVideoId(id))result.Videos.Add(ParseBrowseVideo(tile,id));
     }continue;
    }
    if(entry.Key=="genericPromoRenderer"){var promo=entry.Value as Dictionary<string,object>;if(promo!=null)result.Message=BrowseText(Object(promo,"bodyText"));}
    if(entry.Key=="alertWithActionsRenderer"){var promo=entry.Value as Dictionary<string,object>;if(promo!=null)result.Message=BrowseText(Object(promo,"title"))+". "+BrowseText(Object(promo,"alertMessage"));}
    if(entry.Key=="continuationItemRenderer"&&String.IsNullOrEmpty(result.Next)){result.Next=FindString(entry.Value,"token");}
    if(entry.Key=="continuationCommand"&&String.IsNullOrEmpty(result.Next)){result.Next=FindString(entry.Value,"token");}
    if(entry.Key=="nextContinuationData"&&String.IsNullOrEmpty(result.Next)){var next=entry.Value as Dictionary<string,object>;if(next!=null)result.Next=Text(next,"continuation");}
    if(entry.Key=="defaultServiceEndpoint"||entry.Key=="toggledServiceEndpoint"||entry.Key=="pauseWatchHistoryEndpoint"||entry.Key=="resumeWatchHistoryEndpoint"||entry.Key=="openPopupAction")continue;
    WalkBrowse(entry.Value,result);
   }
  }else{var array=value as object[];if(array!=null)foreach(var item in array)WalkBrowse(item,result);}}
  static NativeVideo ParseBrowseVideo(Dictionary<string,object> tile,string id){
   var menu=Object(Object(tile,"onLongPressCommand"),"showMenuCommand");var metadata=Object(Object(tile,"metadata"),"lockupMetadataViewModel");
   string title=BrowseText(Object(tile,"title"));if(title.Length==0)title=BrowseText(Object(metadata,"title"));if(title.Length==0)title=BrowseText(Object(tile,"headline"));if(title.Length==0)title=BrowseText(Object(Object(Object(tile,"metadata"),"tileMetadataRenderer"),"title"));if(title.Length==0)title=BrowseText(Object(menu,"title"));
   string channel=BrowseText(Object(tile,"ownerText"));if(channel.Length==0)channel=BrowseText(Object(tile,"shortBylineText"));if(channel.Length==0)channel=BrowseText(Object(tile,"longBylineText"));if(channel.Length==0)channel=BrowseText(Object(menu,"subtitle"));
   if(channel.Length==0)foreach(var part in CommentObjects(Object(metadata,"metadata"))){object text;if(part.TryGetValue("text",out text)&&text is Dictionary<string,object>){channel=BrowseText((Dictionary<string,object>)text);if(channel.Length>0)break;}}
   string channelId=CommentObjects(tile).Select(x=>Text(Object(x,"browseEndpoint"),"browseId")).FirstOrDefault(NativeBackend.IsChannelId);
   string setId=FindString(tile,"setVideoId");if(String.IsNullOrEmpty(setId))setId=FindString(tile,"playlistSetVideoId");
   return new NativeVideo{Id=id,Kind="video",Title=title.Length==0?"Vídeo":title,Channel=channel,ChannelId=channelId,Published=BrowseText(Object(tile,"publishedTimeText")),HistoryRemovalToken=HistoryFeedbackToken(tile),WatchLaterRemovalToken=WatchLaterFeedbackToken(tile),WatchLaterSetVideoId=setId,Thumbnail="https://i.ytimg.com/vi/"+id+"/mqdefault.jpg"};
  }
  static void ReadHistoryState(string value,BrowsePage result){if(String.IsNullOrWhiteSpace(value))return;string text=value.ToLowerInvariant();if(text.Contains("histórico de exibição está pausado")||text.Contains("histórico de exibição pausado")||text.Contains("histórico está pausado")||text.Contains("histórico pausado")||text.Contains("watch history is paused")||text.Contains("watch history paused")||text.Contains("history is paused")||text.Contains("history paused"))result.HistoryPaused=true;else if(text.Contains("histórico de exibição está ativado")||text.Contains("histórico está ativado")||text.Contains("histórico de exibição ativado")||text.Contains("histórico ativado")||text.Contains("watch history is on")||text.Contains("watch history is enabled")||text.Contains("watch history turned on")||text.Contains("history is on")||text.Contains("history is enabled"))result.HistoryPaused=false;}
  static string FindString(object value,string key){var map=value as Dictionary<string,object>;if(map!=null){string text=Text(map,key);if(text.Length>0)return text;foreach(var child in map.Values){text=FindString(child,key);if(text.Length>0)return text;}}else{var array=value as object[];if(array!=null)foreach(var item in array){string text=FindString(item,key);if(text.Length>0)return text;}}return "";}
  static string BrowseText(Dictionary<string,object> value){string text=Text(value,"simpleText");if(text.Length==0)text=Text(value,"content");object raw;if(text.Length==0&&value.TryGetValue("runs",out raw)&&raw is object[])foreach(var item in (object[])raw){var run=item as Dictionary<string,object>;if(run!=null)text+=Text(run,"text");}return text;}
 }
}
