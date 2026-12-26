using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace YouTubeClient {
 // Home only. Local activity teaches affinity, but never supplies a result card.
 internal sealed class HomeDiscovery {
  const int MaxQueries=24;
  readonly HashSet<string> blocked=new HashSet<string>(StringComparer.Ordinal);
  readonly Dictionary<string,double> terms=new Dictionary<string,double>();
  readonly Dictionary<string,double> creators=new Dictionary<string,double>();
  readonly Dictionary<string,double> topics=new Dictionary<string,double>();
  readonly Dictionary<string,double> seeds=new Dictionary<string,double>();
  readonly HashSet<string> generic=new HashSet<string>("video music musica official audio lyrics lyric clip canal full completo remastered topic oficial youtube shorts".Split(' '));
  readonly HashSet<string> rejected;
  readonly DateTime now;
  readonly Preferences prefs;
  readonly List<NativeVideo> known=new List<NativeVideo>();
  readonly List<List<string>> lanes=new List<List<string>>();
  readonly List<string> searches=new List<string>();
  internal readonly List<string> Queries=new List<string>();
  internal readonly string Key;

  static string Clean(string s){
   return Regex.Replace(LocalText.Normalize(s??""),@"[^\p{L}\p{Nd}]+"," ").Trim();
  }
  static string Owner(NativeVideo v){
   string owner=String.IsNullOrWhiteSpace(v.Channel)?v.Artist:v.Channel;
   return Regex.Replace(Clean(owner),@" (topic|vevo|tema|topico)$","");
  }
  static string CreatorId(NativeVideo v){
   return String.IsNullOrWhiteSpace(v.ChannelId)?Owner(v):v.ChannelId;
  }
  static string Signature(NativeVideo v){
   var title=Regex.Replace(Clean(v.Title),@"\b(?:official (?:music )?(?:video|audio)|video oficial|audio oficial|videoclipe oficial|lyrics? video|official lyrics?|4k|1080p|hd)\b"," ");
   title=Regex.Replace(title,@"\s+"," ").Trim();
   return title.Length>=5?title:"";
  }
  // Preserve numbers and part names. Two different episodes must remain distinguishable.
  sealed class Seen {
   readonly HashSet<string> ids=new HashSet<string>(StringComparer.Ordinal);
   readonly Dictionary<string,List<NativeVideo>> titles=new Dictionary<string,List<NativeVideo>>();
   internal bool Add(NativeVideo v){
    if(v==null||!ids.Add(v.Id))return false;
    string name=Signature(v);
    if(name.Length==0)return true;
    List<NativeVideo> other;
    if(!titles.TryGetValue(name,out other))titles[name]=other=new List<NativeVideo>();
    string channel=Owner(v);
    foreach(var old in other){
     bool same=(!String.IsNullOrEmpty(v.ChannelId)&&v.ChannelId==old.ChannelId)||(channel.Length>0&&channel==Owner(old));
     bool duration=v.DurationSeconds>0&&old.DurationSeconds>0;
     if(same&&(!duration||Math.Abs(v.DurationSeconds-old.DurationSeconds)<=Math.Max(4,v.DurationSeconds*.03)))return false;
     if(name.Length>=22&&duration&&Math.Abs(v.DurationSeconds-old.DurationSeconds)<=2)return false;
    }
    other.Add(v);
    return true;
   }
  }
  static void AddWeight(Dictionary<string,double> values,string key,double amount){
   if(String.IsNullOrWhiteSpace(key)||amount<=0)return;
   double old;values.TryGetValue(key,out old);
   values[key]=old+amount;
  }
  static double Weight(Dictionary<string,double> values,string key){
   double n;return key!=null&&values.TryGetValue(key,out n)?Math.Log(1+n):0;
  }
  HashSet<string> Words(NativeVideo v){
   var result=LocalText.Words(v.Title+" "+v.Artist+" "+v.Track+" "+v.Channel);
   result.ExceptWith(generic);return result;
  }
  string Seed(NativeVideo v){
   var words=Words(v);
   var owner=Owner(v);
   var title=Regex.Matches(Clean(v.Title),@"[\p{L}\p{Nd}]+").Cast<Match>().Select(m=>m.Value)
    .Where(w=>words.Contains(w)&&!owner.Split(' ').Contains(w)).Distinct().Take(3);
   var topic=String.Join(" ",title);
   if(!String.IsNullOrWhiteSpace(v.Artist))return Clean(v.Artist);
   if(owner.Length>0&&(!String.IsNullOrEmpty(v.Track)||RecommendationTopics.Classify(v)=="music"))return owner;
   if(topic.Length==0)return owner.Length>0?owner:Clean(v.Topic);
   return topic;
  }
  void Source(IEnumerable<NativeVideo> videos,double baseWeight,Func<NativeVideo,double> boost=null){
   var lane=new List<string>();lanes.Add(lane);
   var unique=new HashSet<string>();int i=0;
   foreach(var v in videos??Enumerable.Empty<NativeVideo>()){
    if(v==null||!NativeBackend.IsVideoId(v.Id)||!unique.Add(v.Id))continue;
    blocked.Add(v.Id);known.Add(v);
    if(rejected.Contains(v.Id))continue;
    double w=baseWeight*(.18+.82/(1.0+i++/12.0))*(boost==null?1:boost(v));
    double previous;seeds.TryGetValue(v.Id,out previous);
    string q=Seed(v);
    if(q.Length>0&&!lane.Contains(q))lane.Add(q);
    // Overlapping download formats and history records should not multiply the same vote.
    if(w<=previous)continue;
    seeds[v.Id]=w;w-=previous;
    foreach(var word in Words(v))AddWeight(terms,word,w);
    AddWeight(creators,Owner(v),w);
    AddWeight(topics,RecommendationTopics.Classify(v),w);
   }
  }
  internal HomeDiscovery(Preferences preferences,DateTime utc){
   prefs=preferences;now=utc;
   rejected=new HashSet<string>(prefs.DismissedRecommendations??new List<string>());
   blocked.UnionWith(rejected);
   blocked.UnionWith(prefs.DeletedOwnVideos??new List<string>());
   if(prefs.ResumePositions!=null)blocked.UnionWith(prefs.ResumePositions.Keys);
   var watched=(prefs.RecommendationConsumption??new Dictionary<string,RecommendationConsumption>())
    .Where(e=>e.Value!=null&&(e.Value.Seconds>0||e.Value.Sessions>0)).OrderByDescending(e=>e.Value.LastUtc).ThenBy(e=>e.Key,StringComparer.Ordinal).ToList();
   blocked.UnionWith(watched.Select(e=>e.Key));
   var attention=new Dictionary<string,double>();
   foreach(var item in watched){
    var a=item.Value;
    if(a.Video==null||!NativeBackend.IsVideoId(a.Video.Id))continue;
    double seconds=Math.Max(0,a.Seconds),duration=a.Video.DurationSeconds;
    double fraction=duration>0?Math.Min(1,seconds/duration):0;
    attention[a.Video.Id]=Math.Min(8,.4+3*fraction+Math.Log(1+seconds/60)+Math.Log(1+Math.Max(0,a.Sessions)))*
     Math.Pow(.5,Math.Max(0,(now-a.LastUtc).TotalDays)/75);
   }
   Source(prefs.History,2.8);
   Source(prefs.Favorites,4.5);
   Source((prefs.DownloadEntries??new List<DownloadRecord>()).Where(d=>d!=null).OrderByDescending(d=>d.AddedUtc).Select(d=>d.Video)
    .Concat(prefs.DownloadHistory??new List<NativeVideo>()).Concat(prefs.Later??new List<NativeVideo>()),3.5);
   foreach(var q in prefs.SearchHistory??new List<string>()){
    if(String.IsNullOrWhiteSpace(q)||q.Contains("://")||NativeBackend.IsVideoId(q.Trim()))continue;
    string clean=Clean(q);
    if(clean.Length==0||searches.Contains(clean))continue;
    searches.Add(clean);
    foreach(var word in LocalText.Words(clean))AddWeight(terms,word,2.5/(1+searches.Count/8.0));
   }
   lanes.Add(searches);
   Source(watched.Select(e=>e.Value.Video),1,v=>attention[v.Id]);
   lanes.Add(creators.OrderByDescending(e=>e.Value).Select(e=>e.Key).ToList());
   lanes.Add(topics.OrderByDescending(e=>e.Value).Select(e=>RecommendationTopics.Label(e.Key,prefs.InterfaceLanguage)).ToList());
   var distinct=new HashSet<string>();
   for(int pos=0;Queries.Count<MaxQueries&&lanes.Any(l=>pos<l.Count);pos++){
    foreach(var lane in lanes){
     if(pos>=lane.Count||Queries.Count>=MaxQueries)continue;
     var q=lane[pos];
     if(q.Length>0&&q.Length<=160&&distinct.Add(Clean(q)))Queries.Add(q);
    }
   }
   // Local-only cache signature. Never serialize a second copy of the user's search history as the key.
   var input=new {ui=prefs.InterfaceLanguage,region=prefs.ResultsLocale,queries=Queries,
    excluded=blocked.OrderBy(x=>x,StringComparer.Ordinal).ToArray(),history=known.Select(v=>v.Id).ToArray(),
    searches=searches,attention=watched.Select(e=>new{e.Key,minutes=(int)(e.Value.Seconds/60),e.Value.Sessions}).ToArray(),
    dismissed=rejected.OrderBy(x=>x,StringComparer.Ordinal).ToArray()};
   var json=new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(input);
   using(var hash=System.Security.Cryptography.SHA256.Create())Key="home-discovery-v2:"+Convert.ToBase64String(hash.ComputeHash(Encoding.UTF8.GetBytes(json)));
  }

  sealed class Card {
   internal NativeVideo Video;internal double Score;internal string Channel,Topic;
  }
  internal List<NativeVideo> Rank(IEnumerable<NativeVideo> candidates,IEnumerable<NativeVideo> visible,
    Func<NativeVideo,double> penalty,int limit){
   var seen=new Seen();
   foreach(var v in known)seen.Add(v);
   var channelCounts=new Dictionary<string,double>();
   var topicCounts=new Dictionary<string,double>();
   foreach(var v in visible??Enumerable.Empty<NativeVideo>()){
    if(v==null)continue;
    seen.Add(v);AddWeight(channelCounts,CreatorId(v),1);AddWeight(topicCounts,RecommendationTopics.Classify(v),1);
   }
   var pool=new List<Card>();
   foreach(var v in candidates??Enumerable.Empty<NativeVideo>()){
    if(v==null||!NativeBackend.IsVideoId(v.Id)||blocked.Contains(v.Id)||v.Kind=="playlist"||v.Kind=="channel"||v.IsUpcoming||!seen.Add(v))continue;
    string category=RecommendationTopics.Classify(v);
    var words=Words(v);
    double relevance=words.Select(w=>Weight(terms,w)).OrderByDescending(w=>w).Take(5).Sum()/Math.Sqrt(1+.16*words.Count);
    double affinity=2*Weight(creators,Owner(v))+Weight(topics,category);
    pool.Add(new Card{Video=v,Channel=CreatorId(v),Topic=category,Score=2*relevance+affinity-penalty(v)});
   }
   var result=new List<NativeVideo>();
   string previous=null;
   while(pool.Count>0&&result.Count<limit){
    Card best=null;double top=double.NegativeInfinity;
    foreach(var item in pool){
     double score=item.Score-9*Weight(channelCounts,item.Channel)-3*Weight(topicCounts,item.Topic);
     if(item.Channel.Length>0&&item.Channel==previous)score-=7;
     if(best==null||score>top){top=score;best=item;}
    }
    pool.Remove(best);result.Add(best.Video);
    AddWeight(channelCounts,best.Channel,1);AddWeight(topicCounts,best.Topic,1);previous=best.Channel;
   }
   return result;
  }
 }
}
