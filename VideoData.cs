using System.Linq;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace YouTubeClient {
 public sealed class ChannelDetails {public string Title {get;set;}public string Description {get;set;}public string Avatar {get;set;}public string Banner {get;set;}public string Statistics {get;set;}public long? SubscriberCount {get;set;}public long? VideoCount {get;set;}}
 public sealed class VideoDetails {
  public string Description {get;set;}public string ChannelId {get;set;}public string Published {get;set;}
  public string Views {get;set;}public string Likes {get;set;}public string Comments {get;set;}
 }
 public sealed class CommentEntry {
  public string DetailToken {get;set;}public string LikeAction {get;set;}public string UnlikeAction {get;set;}public string DislikeAction {get;set;}public string UndislikeAction {get;set;}
  public DateTime PublishedUtc {get;set;}public string ParentId {get;set;}public string AuthorChannelId {get;set;}public string Id {get;set;}public string Author {get;set;}public string Text {get;set;}public string Avatar {get;set;}
  public long Likes {get;set;}public long Replies {get;set;}public string Published {get;set;}
 }
 public sealed class CommentPage {public List<CommentEntry> Items {get;set;}public string Next {get;set;}}
 public sealed class PublicComments {public List<CommentEntry> Items {get;set;}public Dictionary<string,List<CommentEntry>> Replies {get;set;}public bool More {get;set;}}
 public sealed partial class AccountService {
  readonly Dictionary<string,string> channelUploads=new Dictionary<string,string>();
  public async Task<NativeChannelPage> GetPopularChannelPageAsync(string channelId,string next){
   if(!NativeBackend.IsChannelId(channelId))throw new ArgumentException("Canal inválido.");
   string key="channel-popular-v1:"+channelId+":"+(next??"");var cached=CacheStore.Read<NativeChannelPage>(key,TimeSpan.FromMinutes(10));if(cached!=null)return cached;
   Dictionary<string,object> data=null;try{if((next??"").StartsWith("fallback:"))return await PopularUploadsFallback(channelId,next);string owner=await OwnChannelIdAsync();data=await GetJsonAsync("search?part=snippet&type=video&"+(owner==channelId?"forMine=true":"channelId="+Uri.EscapeDataString(channelId))+"&order=viewCount&maxResults=24"+Page(next));}catch{}if(data==null)return await PopularUploadsFallback(channelId,null);var videos=new List<NativeVideo>();
   foreach(var raw in Items(data)){var row=(Dictionary<string,object>)raw;string id=Text(Object(row,"id"),"videoId");if(!NativeBackend.IsVideoId(id))continue;var snippet=Object(row,"snippet");videos.Add(new NativeVideo{Id=id,Kind="video",Title=System.Net.WebUtility.HtmlDecode(Text(snippet,"title")),Channel=Text(snippet,"channelTitle"),ChannelId=channelId,Published=Text(snippet,"publishedAt"),Thumbnail=Thumbnail(snippet)});}
   if(videos.Count==0)return await PopularUploadsFallback(channelId,null);await FillCardsAsync(videos);string token=Text(data,"nextPageToken");var result=new NativeChannelPage{Videos=videos,Next=token,HasMore=!String.IsNullOrEmpty(token)};CacheStore.Write(key,result);return result;
  }
  async Task<NativeChannelPage> PopularUploadsFallback(string channelId,string next){
   string key="channel-popular-uploads-v1:"+channelId;var all=CacheStore.Read<List<NativeVideo>>(key,TimeSpan.FromMinutes(10));
   if(all==null){all=new List<NativeVideo>();string cursor=null;var seen=new HashSet<string>();for(int i=0;i<12;i++){var page=await GetChannelUploadPageAsync(channelId,cursor);all.AddRange(page.Videos.Where(v=>seen.Add(v.Id)));cursor=page.Next;if(String.IsNullOrEmpty(cursor))break;}await FillCardsAsync(all);all=all.OrderByDescending(v=>v.ViewCount).ThenByDescending(v=>v.LikeCount.GetValueOrDefault()).ToList();CacheStore.Write(key,all);}
   int offset=0;if((next??"").StartsWith("fallback:"))Int32.TryParse(next.Substring(9),out offset);offset=Math.Max(0,offset);var videos=all.Skip(offset).Take(24).ToList();bool more=offset+videos.Count<all.Count;return new NativeChannelPage{Videos=videos,HasMore=more,Next=more?"fallback:"+(offset+videos.Count):null};
  }
  public async Task<NativeChannelPage> GetChannelUploadPageAsync(string channelId,string next){
   string uploads;if(!channelUploads.TryGetValue(channelId,out uploads)){var root=await GetJsonAsync("channels?part=contentDetails&id="+Uri.EscapeDataString(channelId));var channels=Items(root);if(channels.Length==0)throw new InvalidOperationException("Canal indisponível.");uploads=Text(Object(Object((Dictionary<string,object>)channels[0],"contentDetails"),"relatedPlaylists"),"uploads");if(String.IsNullOrEmpty(uploads))return new NativeChannelPage{Videos=new List<NativeVideo>()};channelUploads[channelId]=uploads;}
   var page=await GetJsonAsync("playlistItems?part=snippet,contentDetails&playlistId="+Uri.EscapeDataString(uploads)+"&maxResults=24"+Page(next));var videos=new List<NativeVideo>();foreach(var raw in Items(page)){var item=(Dictionary<string,object>)raw;var snippet=Object(item,"snippet");string id=Text(Object(snippet,"resourceId"),"videoId");if(!NativeBackend.IsVideoId(id))continue;string date=Text(Object(item,"contentDetails"),"videoPublishedAt");if(String.IsNullOrEmpty(date))date=Text(snippet,"publishedAt");videos.Add(new NativeVideo{Id=id,Kind="video",Title=Text(snippet,"title"),Channel=Text(snippet,"videoOwnerChannelTitle"),ChannelId=Text(snippet,"videoOwnerChannelId"),Published=date,Thumbnail=Thumbnail(snippet)});}string token=Text(page,"nextPageToken");return new NativeChannelPage{Videos=videos,Next=token,HasMore=!String.IsNullOrEmpty(token)};
  }
  public async Task<ChannelDetails> GetChannelDetailsAsync(string id){var root=await GetJsonAsync("channels?part=snippet,statistics,brandingSettings&id="+Uri.EscapeDataString(id));var items=Items(root);if(items.Length==0)throw new InvalidOperationException("Canal indisponível.");var item=(Dictionary<string,object>)items[0];var snippet=Object(item,"snippet");var stats=Object(item,"statistics");return new ChannelDetails{Title=Text(snippet,"title"),Description=Text(snippet,"description"),Avatar=Thumbnail(snippet),Banner=Text(Object(Object(item,"brandingSettings"),"image"),"bannerExternalUrl"),Statistics=Metric(stats,"subscriberCount","inscritos")+" • "+Metric(stats,"videoCount","vídeos"),SubscriberCount=Count(stats,"subscriberCount"),VideoCount=Count(stats,"videoCount")};}
  public async Task<long?> GetOwnedUploadCountAsync(string channelId){var root=await GetJsonAsync("channels?part=id,contentDetails&mine=true&maxResults=50");foreach(var raw in Items(root)){var item=(Dictionary<string,object>)raw;if(Text(item,"id")!=channelId)continue;string uploads=Text(Object(Object(item,"contentDetails"),"relatedPlaylists"),"uploads");if(String.IsNullOrEmpty(uploads))return null;var page=await GetJsonAsync("playlistItems?part=id&maxResults=1&playlistId="+Uri.EscapeDataString(uploads));return Count(Object(page,"pageInfo"),"totalResults");}return null;}
  public async Task<VideoDetails> GetVideoDetailsAsync(string id){
   var root=await GetJsonAsync("videos?part=snippet,statistics&id="+Uri.EscapeDataString(id));var items=Items(root);
   if(items.Length==0)throw new InvalidOperationException("Detalhes do vídeo indisponíveis.");var item=(Dictionary<string,object>)items[0];var s=Object(item,"snippet");var stats=Object(item,"statistics");DateTime published;DateTime.TryParse(Text(s,"publishedAt"),out published);
   return new VideoDetails{Description=Text(s,"description"),ChannelId=Text(s,"channelId"),Published=published==DateTime.MinValue?"":published.ToString("dd/MM/yyyy"),Views=Metric(stats,"viewCount","visualizações"),Likes=Metric(stats,"likeCount","Gostei"),Comments=Metric(stats,"commentCount","comentários")};
  }
  static string Metric(Dictionary<string,object> stats,string field,string label){long count;return Int64.TryParse(Text(stats,field),out count)?Localization.Number(count)+" "+Localization.Unit(label):label+" não informados";}
  static long? Count(Dictionary<string,object> stats,string field){long count;return Int64.TryParse(Text(stats,field),System.Globalization.NumberStyles.Integer,System.Globalization.CultureInfo.InvariantCulture,out count)?(long?)count:null;}
  public async Task<CommentPage> GetCommentPageAsync(string videoId,string next=null,bool recent=false){
   var root=await GetJsonAsync("commentThreads?part=snippet&maxResults=20&videoId="+Uri.EscapeDataString(videoId)+"&order="+(recent?"time":"relevance")+"&textFormat=plainText"+Page(next));
   var result=new List<CommentEntry>();foreach(var raw in Items(root)){var thread=Object((Dictionary<string,object>)raw,"snippet");var comment=Object(thread,"topLevelComment");result.Add(Comment(comment,Number(thread,"totalReplyCount",0)));}
   return new CommentPage{Items=result,Next=Text(root,"nextPageToken")};
  }
  public async Task<CommentPage> GetCommentRepliesAsync(string parent,string next=null){
   var root=await GetJsonAsync("comments?part=snippet&maxResults=20&parentId="+Uri.EscapeDataString(parent)+"&textFormat=plainText"+Page(next));var result=new List<CommentEntry>();foreach(var raw in Items(root))result.Add(Comment((Dictionary<string,object>)raw,0));return new CommentPage{Items=result,Next=Text(root,"nextPageToken")};
  }
  static CommentEntry Comment(Dictionary<string,object> comment,long replies){var s=Object(comment,"snippet");DateTime date;DateTime.TryParse(Text(s,"publishedAt"),out date);return new CommentEntry{Id=Text(comment,"id"),Author=Text(s,"authorDisplayName"),AuthorChannelId=Text(Object(s,"authorChannelId"),"value"),Text=Text(s,"textDisplay"),Avatar=Text(s,"authorProfileImageUrl"),Likes=Number(s,"likeCount",0),Replies=replies,PublishedUtc=date==DateTime.MinValue?DateTime.MinValue:date.ToUniversalTime(),Published=date==DateTime.MinValue?"":date.ToString("dd/MM/yyyy")};}
 }
}
