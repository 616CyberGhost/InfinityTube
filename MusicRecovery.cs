using System;using System.Collections.Generic;using System.Linq;using System.Net.Http;using System.Text;using System.Threading;using System.Threading.Tasks;using System.Web.Script.Serialization;
namespace YouTubeClient {
 public sealed partial class NativeBackend {
  static readonly HttpClient musicHttp=new HttpClient(new HttpClientHandler{AllowAutoRedirect=false}){Timeout=TimeSpan.FromSeconds(12)};
  async Task<Dictionary<string,object>> MusicRequestAsync(string route,Dictionary<string,object> fields,CancellationToken cancel){
   fields["context"]=new {client=new {clientName="WEB_REMIX",clientVersion="1.20261028.01.00",hl="en",gl="BR"}};
   using(var traffic=await PlaybackTraffic.EnterAsync(true,true,cancel))using(var request=new HttpRequestMessage(HttpMethod.Post,"https://music.youtube.com/youtubei/v1/"+route+"?prettyPrint=false")){
    request.Content=new StringContent(new JavaScriptSerializer().Serialize(fields),Encoding.UTF8,"application/json");
    using(var response=await musicHttp.SendAsync(request,cancel)){
     if((int)response.StatusCode==429){PlaybackTraffic.RateLimited(TimeSpan.FromSeconds(30));return null;}
     if(!response.IsSuccessStatusCode)return null;string json=await response.Content.ReadAsStringAsync();if(json.Length>8000000)return null;
     return new JavaScriptSerializer{MaxJsonLength=8000000,RecursionLimit=150}.DeserializeObject(json) as Dictionary<string,object>;
    }
   }
  }
  async Task<NativeStream> RecoverMusicStreamAsync(string requestedId){
   CancellationToken cancel;lock(processGate){if(disposed)throw new ObjectDisposedException("NativeBackend");cancel=requests.Token;}
   try{
    var original=await MusicRequestAsync("player",new Dictionary<string,object>{{"videoId",requestedId}},cancel);if(original==null)return null;
    var details=MusicMap(original,"videoDetails");string title=Text(details,"title"),channel=Text(details,"channelId"),artist=Text(details,"author");double duration=Number(details,"lengthSeconds");
    if(Text(MusicMap(original,"playabilityStatus"),"status")!="UNPLAYABLE"||Text(details,"videoId")!=requestedId||Text(details,"musicVideoType")!="MUSIC_VIDEO_TYPE_ATV"||!IsChannelId(channel)||String.IsNullOrWhiteSpace(title)||String.IsNullOrWhiteSpace(artist)||title.Length>200||artist.Length>200||duration<=0)return null;
    var search=await MusicRequestAsync("search",new Dictionary<string,object>{{"query",artist+" "+title}},cancel);if(search==null)return null;
    string candidate=FindMusicCandidate(search,requestedId,title,channel);if(candidate==null)return null;
    cancel.ThrowIfCancellationRequested();var stream=await ResolveFreshAsync(candidate,false);cancel.ThrowIfCancellationRequested();
    if(stream.Video.ChannelId!=channel||!SameMusicTitle(stream.Video.Title,title)||Math.Abs(stream.Video.DurationSeconds-duration)>2)return null;
    return stream;
   }catch(OperationCanceledException){throw;}catch{return null;}
  }
  static Dictionary<string,object> MusicMap(Dictionary<string,object> value,string key){object raw;return value!=null&&value.TryGetValue(key,out raw)&&raw is Dictionary<string,object>?(Dictionary<string,object>)raw:new Dictionary<string,object>();}
  static IEnumerable<Dictionary<string,object>> MusicObjects(object value){var map=value as Dictionary<string,object>;if(map!=null){yield return map;foreach(var child in map.Values)foreach(var item in MusicObjects(child))yield return item;}else{var array=value as object[];if(array!=null)foreach(var child in array)foreach(var item in MusicObjects(child))yield return item;}}
  static bool SameMusicTitle(string a,string b){return String.Equals((a??"").Normalize(NormalizationForm.FormKC).Trim(),(b??"").Normalize(NormalizationForm.FormKC).Trim(),StringComparison.OrdinalIgnoreCase);}
  internal static string FindMusicCandidate(object search,string originalId,string title,string channel){
   foreach(var map in MusicObjects(search)){
    var row=MusicMap(map,"musicResponsiveListItemRenderer");string id=Text(MusicMap(row,"playlistItemData"),"videoId");if(!IsVideoId(id)||id==originalId)continue;
    object raw;if(!row.TryGetValue("flexColumns",out raw)||!(raw is object[])||((object[])raw).Length==0)continue;
    var first=MusicMap(((object[])raw)[0] as Dictionary<string,object>,"musicResponsiveListItemFlexColumnRenderer");var text=MusicMap(first,"text");object runs;string label="";if(text.TryGetValue("runs",out runs)&&runs is object[])label=String.Concat(((object[])runs).OfType<Dictionary<string,object>>().Select(v=>Text(v,"text")));
    if(!SameMusicTitle(label,title))continue;
    bool sameArtist=MusicObjects(raw).Any(v=>Text(MusicMap(v,"browseEndpoint"),"browseId")==channel);
    bool officialTrack=MusicObjects(first).Any(v=>Text(v,"musicVideoType")=="MUSIC_VIDEO_TYPE_ATV");
    if(sameArtist&&officialTrack)return id;
   }return null;
  }
 }
}
