using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace YouTubeClient {
 public sealed class RecommendationSampleClock {
  string priorId,sessionId;double priorPosition;DateTime priorTime;int priorProfile,sessionProfile;bool pendingSession;public bool SessionStarted{get;private set;}
  public double Sample(string id,double position,bool paused,int profile,DateTime now){SessionStarted=false;if(!String.IsNullOrWhiteSpace(id)&&(sessionId!=id||sessionProfile!=profile)){sessionId=id;sessionProfile=profile;pendingSession=true;}if(!paused&&priorId==id&&priorPosition>30&&position>=0&&position<5)pendingSession=true;double elapsed=(now-priorTime).TotalSeconds;double delta=position-priorPosition;bool same=priorId==id&&priorProfile==profile;priorTime=now;priorProfile=profile;priorPosition=position;priorId=paused||String.IsNullOrWhiteSpace(id)||Double.IsNaN(position)||Double.IsInfinity(position)||position<0?null:id;if(priorId==null||!same||elapsed<=0||elapsed>6||delta<=0||delta>elapsed*4.5)return 0;SessionStarted=pendingSession;pendingSession=false;return Math.Min(elapsed,delta);}
 } public sealed class RecommendationConsumption {public NativeVideo Video {get;set;}public double Seconds {get;set;}public int Sessions {get;set;}public DateTime LastUtc {get;set;}}
 public static class RecommendationTopics {
  static readonly string[][] Vocabulary={
   new[]{"history","historia","history","historical","roma","medieval","civilizacao"},
   new[]{"technology","tecnologia","technology","software","computador","iphone","android","inteligencia artificial"},
   new[]{"games","games","game","jogos","juego","gaming","gameplay","elden","gta"},
   new[]{"science","ciencia","science","astronomia","planetas","universo","physics","fisica"},
   new[]{"music","musica","music","concert","concerto","album","metal","rock","cancion"},
   new[]{"nostalgia","nostalgia","retro","antigamente"}
  };
  public static string Classify(NativeVideo video){if(video==null)return "";string text=" "+System.Text.RegularExpressions.Regex.Replace(LocalText.Normalize((video.Topic??"")+" "+(video.Title??"")+" "+(video.Artist??"")),@"[^\p{L}\p{Nd}]+"," ").Trim()+" ";string best="";int high=0;foreach(var group in Vocabulary){int count=group.Skip(1).Distinct().Count(term=>text.Contains(" "+LocalText.Normalize(term)+" "));if(count>high){high=count;best=group[0];}}return best;}
  public static string Label(string topic,int language){string[] labels;switch(topic){case "history":labels=new[]{"História","History","Historia"};break;case "technology":labels=new[]{"Tecnologia","Technology","Tecnología"};break;case "games":labels=new[]{"Games","Games","Juegos"};break;case "science":labels=new[]{"Ciência","Science","Ciencia"};break;case "music":labels=new[]{"Música","Music","Música"};break;case "nostalgia":labels=new[]{"Nostalgia","Nostalgia","Nostalgia"};break;default:return "";}return labels[Math.Max(0,Math.Min(2,language))];}
 }
 public sealed class ThumbnailHoverGrid:Grid {
  public static readonly DependencyProperty ThumbnailHeightProperty=DependencyProperty.Register("ThumbnailHeight",typeof(double),typeof(ThumbnailHoverGrid),new PropertyMetadata(100d));
  public static readonly DependencyProperty IsThumbnailHoveredProperty=DependencyProperty.Register("IsThumbnailHovered",typeof(bool),typeof(ThumbnailHoverGrid),new PropertyMetadata(false));
  public double ThumbnailHeight{get{return (double)GetValue(ThumbnailHeightProperty);}set{SetValue(ThumbnailHeightProperty,value);}}
  public bool IsThumbnailHovered{get{return (bool)GetValue(IsThumbnailHoveredProperty);}}
  void UpdateHover(MouseEventArgs e){Point at=e.GetPosition(this);SetValue(IsThumbnailHoveredProperty,at.Y>=0&&at.Y<=ThumbnailHeight+2);}
  protected override void OnMouseEnter(MouseEventArgs e){base.OnMouseEnter(e);UpdateHover(e);}
  protected override void OnMouseMove(MouseEventArgs e){base.OnMouseMove(e);UpdateHover(e);}
  protected override void OnMouseLeave(MouseEventArgs e){base.OnMouseLeave(e);SetValue(IsThumbnailHoveredProperty,false);}
 }
 public sealed partial class AccountService {
  public async Task<List<string>> GetAllOwnVideoIdsAsync(){
   var root=await GetJsonAsync("channels?part=id,contentDetails&mine=true&maxResults=1");var channels=Items(root);
   if(channels.Length!=1)throw new InvalidOperationException("Não foi possível confirmar seu canal.");
   var channel=(Dictionary<string,object>)channels[0];string owner=Text(channel,"id"),uploads=Text(Object(Object(channel,"contentDetails"),"relatedPlaylists"),"uploads");
   if(String.IsNullOrEmpty(owner)||owner!=await OwnChannelIdAsync())throw new InvalidOperationException("A conta selecionada mudou. Abra seu canal novamente.");
   var ids=new HashSet<string>();var tokens=new HashSet<string>();string next="";if(String.IsNullOrEmpty(uploads))return ids.ToList();
   do{var page=await GetJsonAsync("playlistItems?part=snippet&playlistId="+Uri.EscapeDataString(uploads)+"&maxResults=50"+Page(next));
    foreach(var raw in Items(page)){string id=Text(Object(Object((Dictionary<string,object>)raw,"snippet"),"resourceId"),"videoId");if(NativeBackend.IsVideoId(id))ids.Add(id);}
    next=Text(page,"nextPageToken");if(!String.IsNullOrEmpty(next)){if(!tokens.Add(next))throw new InvalidOperationException("A lista de vídeos não foi concluída. Nenhum vídeo foi excluído.");await Task.Delay(250);}
   }while(!String.IsNullOrEmpty(next));return ids.ToList();
  }
  public Task RemovePlaylistEntryAsync(string itemId){if(String.IsNullOrWhiteSpace(itemId)||itemId.Length>4096)throw new ArgumentException("Item da playlist inválido.");return WriteAsync(HttpMethod.Delete,"playlistItems?id="+Uri.EscapeDataString(itemId),null);}
  public async Task DeleteOwnVideoAsync(string videoId){
   if(!NativeBackend.IsVideoId(videoId))throw new ArgumentException("Vídeo inválido.");
   string owner=await OwnChannelIdAsync();var data=await GetJsonAsync("videos?part=snippet&id="+Uri.EscapeDataString(videoId));var items=Items(data);
   if(items.Length!=1||String.IsNullOrEmpty(owner)||Text(Object((Dictionary<string,object>)items[0],"snippet"),"channelId")!=owner)throw new InvalidOperationException("Só é possível excluir vídeos do seu próprio canal.");
   await WriteAsync(HttpMethod.Delete,"videos?id="+Uri.EscapeDataString(videoId),null);
  }
  static string HistoryFeedbackToken(Dictionary<string,object> tile){
   foreach(var map in CommentObjects(tile)){
    var item=Object(map,"menuServiceItemRenderer");if(item.Count==0)item=Object(map,"menuNavigationItemRenderer");if(item.Count==0)item=Object(map,"listItemViewModel");if(item.Count==0)item=Object(map,"menuItemRenderer");
    string label=LocalText.Normalize(BrowseText(Object(item,"text"))+" "+BrowseText(Object(item,"title")));
    bool history=label.Contains("history")||label.Contains("historico")||label.Contains("historial");
    bool remove=label.Contains("remove")||label.Contains("remov")||label.Contains("exclu")||label.Contains("elimin")||label.Contains("quitar");
    bool deleteIcon=FindString(item,"iconType")=="DELETE"||FindString(item,"imageName")=="DELETE";
    if(history&&remove||deleteIcon){string token=FindString(Object(item,"serviceEndpoint"),"feedbackToken");if(String.IsNullOrEmpty(token))token=FindString(item,"feedbackToken");if(!String.IsNullOrEmpty(token))return token;}
   }
   return "";
  }
  static string WatchLaterFeedbackToken(Dictionary<string,object> tile){
   foreach(var map in CommentObjects(tile)){
    var item=Object(map,"menuServiceItemRenderer");if(item.Count==0)item=Object(map,"menuNavigationItemRenderer");
    string label=LocalText.Normalize(StateText(Object(item,"text")));
    bool later=label.Contains("watch later")||label.Contains("assistir mais tarde")||label.Contains("ver mais tarde")||label.Contains("para ver mais tarde");
    bool remove=label.Contains("remove")||label.Contains("remov")||label.Contains("exclu")||label.Contains("elimin")||label.Contains("quitar");
    if(later&&remove){string token=FindString(item,"feedbackToken");if(!String.IsNullOrEmpty(token))return token;}
   }
   return "";
  }
  public async Task AddWatchLaterEntryAsync(string videoId){if(!NativeBackend.IsVideoId(videoId))throw new ArgumentException("Vídeo inválido.");var result=await StateRequest("browse/edit_playlist",new Dictionary<string,object>{{"playlistId","WL"},{"actions",new[]{new Dictionary<string,object>{{"action","ACTION_ADD_VIDEO"},{"addedVideoId",videoId}}}}});if(result.ContainsKey("error")||Text(result,"status")!="STATUS_SUCCEEDED")throw new InvalidOperationException("O Google não confirmou a inclusão em Assistir mais tarde.");}
  public async Task RemoveWatchLaterEntryAsync(NativeVideo video){
   if(video==null||!NativeBackend.IsVideoId(video.Id))throw new ArgumentException("Vídeo inválido.");
   var action=new Dictionary<string,object>();
   if(!String.IsNullOrWhiteSpace(video.WatchLaterSetVideoId)){action["action"]="ACTION_REMOVE_VIDEO";action["setVideoId"]=video.WatchLaterSetVideoId;}
   else{action["action"]="ACTION_REMOVE_VIDEO_BY_VIDEO_ID";action["removedVideoId"]=video.Id;}
   var result=await StateRequest("browse/edit_playlist",new Dictionary<string,object>{{"playlistId","WL"},{"actions",new[]{action}}});
   if(result.ContainsKey("error")||Text(result,"status")!="STATUS_SUCCEEDED")throw new InvalidOperationException("O Google não confirmou a remoção de Assistir mais tarde. O vídeo foi mantido na lista.");
  }
  public async Task RemoveWatchHistoryEntryAsync(NativeVideo video){
   if(video==null||!NativeBackend.IsVideoId(video.Id))throw new ArgumentException("Vídeo inválido.");
   string token=video.HistoryRemovalToken;
   if(String.IsNullOrEmpty(token)){var fresh=await BrowseInternalAsync("FEhistory");var entry=fresh.Videos.FirstOrDefault(v=>v.Id==video.Id);if(entry!=null)token=entry.HistoryRemovalToken;}
   if(String.IsNullOrEmpty(token)||token.Length>32768)throw new InvalidOperationException("O Google não forneceu uma ação para remover este vídeo do histórico da conta.");
   var result=await StateRequest("feedback",new Dictionary<string,object>{{"feedbackTokens",new[]{token}}});
   object feedback;bool processed=result.TryGetValue("feedbackResponses",out feedback)&&feedback is object[]&&((object[])feedback).OfType<Dictionary<string,object>>().Any(r=>r.ContainsKey("isProcessed")&&r["isProcessed"] is bool&&(bool)r["isProcessed"]);
   if(result.ContainsKey("error")||!processed)throw new InvalidOperationException("O Google não confirmou a remoção do histórico. O vídeo foi mantido na lista.");
  }
 }

 public partial class Shell {
  Button clearOwnListButton,clearOwnChannelButton;bool clearingOwnVideos;
  string OwnVideoText(string pt,string en,string es){return prefs.InterfaceLanguage==1?en:prefs.InterfaceLanguage==2?es:pt;}
  void WireOwnVideoControls(){
   clearOwnListButton=OwnVideoClearButton();E<StackPanel>("AccountHeader").Children.Add(clearOwnListButton);
   clearOwnChannelButton=OwnVideoClearButton();var hero=E<StackPanel>("ChannelHero");var tabs=E<Button>("ChannelVideosTab").Parent as UIElement;int tabIndex=tabs==null?-1:hero.Children.IndexOf(tabs);clearOwnChannelButton.Margin=new Thickness(0,12,0,12);if(tabIndex>=0)hero.Children.Insert(tabIndex,clearOwnChannelButton);else hero.Children.Add(clearOwnChannelButton);
   ((System.Collections.Specialized.INotifyCollectionChanged)E<ItemsControl>("AccountItems").Items).CollectionChanged+=(sender,args)=>RefreshOwnVideoClearControls();
  }
  Button OwnVideoClearButton(){var button=new Button{Content=OwnVideoText("Limpar vídeos","Clear videos","Eliminar videos"),HorizontalAlignment=HorizontalAlignment.Left,Margin=new Thickness(0,12,0,0),Padding=new Thickness(16,8,16,8),Visibility=Visibility.Collapsed};button.Click+=(s,e)=>ClearOwnVideos();return button;}
  int ownerViewRevision;
  bool ownListPage,ownChannelPage;
  void SetOwnVideoClearControls(bool list,bool channel){
   ownListPage=list;ownChannelPage=channel;RefreshOwnVideoClearControls();
  }
  void RefreshOwnVideoClearControls(){
   bool active=(ownListPage||ownChannelPage)&&section=="account"&&account!=null&&account.HasSession;
   var items=E<ItemsControl>("AccountItems");
   bool list=active&&ownListPage&&items.Items.OfType<AccountVideo>().Any(v=>v.RemovalKind=="ownvideo"&&NativeBackend.IsVideoId(v.Id));
   bool channel=active&&ownChannelPage&&channelPage!=null&&channelVideos!=null&&items.ItemsSource==channelVideos
    &&channelTabName!="about"&&channelTabName!="playlists"&&channelVideos.Any(v=>v!=null&&NativeBackend.IsVideoId(v.Id));
   if(clearOwnListButton!=null)clearOwnListButton.Visibility=list?Visibility.Visible:Visibility.Collapsed;
   if(clearOwnChannelButton!=null)clearOwnChannelButton.Visibility=channel?Visibility.Visible:Visibility.Collapsed;
  }
  async void ClearOwnVideos(){
   if(clearingOwnVideos||actionBusy)return;clearingOwnVideos=true;actionBusy=true;int stamp=generation,removed=0;
   clearOwnListButton.IsEnabled=clearOwnChannelButton.IsEnabled=false;
   try{
    if(!await ConfirmDeleteOwnVideo(OwnVideoText("Todos os vídeos do seu canal","All videos on your channel","Todos los videos de tu canal"),true)||stamp!=generation)return;if(!await AuthorizeActions()||stamp!=generation)return;string owner=await actions.OwnChannelIdAsync();
    if(String.IsNullOrEmpty(owner))throw new InvalidOperationException("Não foi possível confirmar seu canal.");
    var ids=await actions.GetAllOwnVideoIdsAsync();if(stamp!=generation)return;
    if(ids.Count==0){SetOwnVideoClearControls(false,false);Toast(OwnVideoText("Seu canal não possui vídeos disponíveis.","Your channel has no videos.","Tu canal no tiene videos."));return;}
    if(stamp!=generation)return;
    foreach(string id in ids){
     if(stamp!=generation||!window.IsVisible)break;
     if(await actions.OwnChannelIdAsync()!=owner)throw new InvalidOperationException("A conta selecionada mudou. A exclusão foi interrompida.");
     await actions.DeleteOwnVideoAsync(id);removed++;
     if(prefs.DeletedOwnVideos==null)prefs.DeletedOwnVideos=new List<string>();if(!prefs.DeletedOwnVideos.Contains(id))prefs.DeletedOwnVideos.Add(id);Persist();
     if(current!=null&&current.Id==id&&player!=null){if(pipActive)RestoreMiniPlayer();ReleasePlayer();}
     if(stamp==generation){var control=E<ItemsControl>("AccountItems");SetCardObjects(control,CardObjects(control).Where(v=>v is NativeVideo?((NativeVideo)v).Id!=id:v is AccountVideo?((AccountVideo)v).Id!=id:true).ToList());E<TextBlock>("AccountStatus").Text=removed+" / "+ids.Count;}
     await Task.Delay(350);
    }
    Toast(OwnVideoText("Vídeos excluídos: ","Videos deleted: ","Videos eliminados: ")+removed+" / "+ids.Count);
   }catch(Exception ex){Toast(OwnVideoText("Vídeos excluídos: ","Videos deleted: ","Videos eliminados: ")+removed+". "+CleanError(ex));}
   finally{clearingOwnVideos=false;actionBusy=false;clearOwnListButton.IsEnabled=clearOwnChannelButton.IsEnabled=true;if(removed>0&&stamp==generation&&accountReload!=null)accountReload();}
  }
  readonly HashSet<string> removingCards=new HashSet<string>();
  readonly Dictionary<string,HashSet<string>> dismissedNext=new Dictionary<string,HashSet<string>>();
  readonly Dictionary<string,int> nextRefillOffsets=new Dictionary<string,int>();
  readonly Dictionary<string,int> homeRefillOffsets=new Dictionary<string,int>(StringComparer.OrdinalIgnoreCase);
  readonly Dictionary<string,int> recommendationQueryIndexes=new Dictionary<string,int>(StringComparer.OrdinalIgnoreCase);
  List<string> homeInterestQueries=new List<string>();List<NativeVideo> homeRecommendationPool=new List<NativeVideo>();
  sealed class RecommendationBuffer {
   public ItemsControl Control;public int Stamp,Target;public bool Suggested,Busy;public int EmptyPages;public string Playing;public DateTime RetryAfter;
   public readonly List<NativeVideo> Ready=new List<NativeVideo>();
  }
  RecommendationBuffer homeBuffer,nextBuffer;
  static List<NativeVideo> RelatedSuggestionSeed(IEnumerable<NativeVideo> source,NativeVideo playing){
   if(playing==null)return new List<NativeVideo>();
   var generic=new HashSet<string>(new[]{"official","video","music","full","short","film","lyric","lyrics","audio","oficial","completo","completa","clip","hd","uhd","1080p","4k","60fps"});
   var terms=LocalText.Words(playing.Title+" "+playing.Artist+" "+playing.Track+" "+playing.Topic);terms.ExceptWith(generic);int required=Math.Min(2,terms.Count);
   return (source??new List<NativeVideo>()).Where(v=>v!=null&&NativeBackend.IsVideoId(v.Id)&&v.Id!=playing.Id&&(!String.IsNullOrEmpty(playing.ChannelId)&&v.ChannelId==playing.ChannelId||required>0&&LocalText.Words(v.Title+" "+v.Artist+" "+v.Track+" "+v.Topic).Count(terms.Contains)>=required)).GroupBy(v=>v.Id).Select(g=>g.First()).Take(20).ToList();
  }
  DateTime recommendationBufferTickAfter;
  void RecommendationBufferTick(){
   if(DateTime.UtcNow<recommendationBufferTickAfter)return;recommendationBufferTickAfter=DateTime.UtcNow.AddSeconds(2);
   foreach(var state in new[]{homeBuffer,nextBuffer}){if(!BufferCurrent(state)||state.Suggested&&section!="watch")continue;if(state.Ready.Count>0)FillRecommendationSlots(state);WarmRecommendationBuffer(state);}
  }
  bool BufferCurrent(RecommendationBuffer state){return state!=null&&state.Stamp==generation&&(state.Suggested?!playlistQueue&&nextBuffer==state&&current!=null&&current.Id==state.Playing:homeBuffer==state&&section=="internal"&&internalId=="default");}
  void StartRecommendationBuffer(ItemsControl control,bool suggested,IEnumerable<NativeVideo> seed=null){if(suggested&&playlistQueue)return;
   var visible=CardObjects(control).OfType<NativeVideo>().ToList();
   if(!(control.ItemsSource is System.Collections.ObjectModel.ObservableCollection<NativeVideo>))control.ItemsSource=new System.Collections.ObjectModel.ObservableCollection<NativeVideo>(visible);
   var state=new RecommendationBuffer{Control=control,Stamp=generation,Target=Math.Max(24,visible.Count),Suggested=suggested,Playing=current==null?"":current.Id};
   if(suggested)nextBuffer=state;else homeBuffer=state;
   var ids=new HashSet<string>(visible.Select(v=>v.Id));var extras=seed??(suggested?new List<NativeVideo>():homeRecommendationPool);
   foreach(var candidate in suggested?FilterNextRecommendations(extras,state.Playing):RankFreshHome(extras,visible))if(ids.Add(candidate.Id))state.Ready.Add(candidate);
   FillRecommendationSlots(state);WarmRecommendationBuffer(state);
  }
  void FillRecommendationSlots(RecommendationBuffer state){
   if(!BufferCurrent(state))return;var control=state.Control;var existing=CardObjects(control).OfType<NativeVideo>().ToList();if(existing.Count>=state.Target)return;var before=CardPositions(control);var ids=new HashSet<string>(existing.Select(v=>v.Id));var added=new List<NativeVideo>();
   var candidates=state.Suggested?FilterNextRecommendations(state.Ready,state.Playing):RankFreshHome(state.Ready,existing);state.Ready.Clear();state.Ready.AddRange(candidates);
   while(existing.Count<state.Target&&state.Ready.Count>0){var candidate=state.Ready[0];state.Ready.RemoveAt(0);if(!ids.Add(candidate.Id))continue;if(!state.Suggested)candidate.RemovalKind="recommendation";existing.Add(candidate);added.Add(candidate);}
   if(added.Count==0)return;SetCardObjects(control,existing.Cast<object>().ToList());AnimateCardReflow(control,before);UpdateCardMetadata(control,added.Cast<object>());if(state.Suggested)SyncRecommendationQueue(existing);else SaveLocalHomeCards(control);
  }
  void SyncRecommendationQueue(List<NativeVideo> items){int index=current==null?-1:queue.FindIndex(v=>v.Id==current.Id);var prior=index>=0?queue.Take(index+1).ToList():current==null?new List<NativeVideo>():new List<NativeVideo>{current};queue=prior.Concat(items).GroupBy(v=>v.Id).Select(g=>g.First()).ToList();PrefetchNext();}
  async void WarmRecommendationBuffer(RecommendationBuffer state){
   if(!BufferCurrent(state)||state.Busy||state.Ready.Count>=16||DateTime.UtcNow<state.RetryAfter)return;
   if(!state.Suggested&&(searchLoading||state.EmptyPages>=6))return;
   state.Busy=true;try{
    var queries=state.Suggested?NextRefillQueries(state.Playing):HomeRefillQueries();if(queries.Count==0)return;
    string cursorKey=(state.Suggested?"next:"+state.Playing+":" :"home:")+"query-index";int cursor;recommendationQueryIndexes.TryGetValue(cursorKey,out cursor);
    for(int request=0;request<3&&BufferCurrent(state)&&state.Ready.Count<16;request++){
     string query=queries[(cursor+request)%queries.Count],key=(state.Suggested?"next:"+state.Playing+":" :"home:")+LocalText.Normalize(query);var offsets=state.Suggested?nextRefillOffsets:homeRefillOffsets;int offset;if(!offsets.TryGetValue(key,out offset))offset=state.Suggested&&query==queries[0]?49:1;
     List<NativeVideo> page;try{page=await recommendationsBackend.SearchAsync(query,new SearchFilters{Type=1},24,offset);}catch{state.RetryAfter=DateTime.UtcNow.AddSeconds(20);break;}
     if(!BufferCurrent(state))return;offsets[key]=offset+Math.Max(24,page.Count);recommendationQueryIndexes[cursorKey]=(cursor+request+1)%queries.Count;
     var ids=new HashSet<string>(CardObjects(state.Control).OfType<NativeVideo>().Concat(state.Ready).Select(v=>v.Id));var filtered=state.Suggested?FilterNextRecommendations(page,state.Playing):RankFreshHome(page,CardObjects(state.Control).OfType<NativeVideo>().Concat(state.Ready));
     int before=state.Ready.Count;
     foreach(var candidate in filtered)if(NativeBackend.IsVideoId(candidate.Id)&&ids.Add(candidate.Id))state.Ready.Add(candidate);
     if(!state.Suggested)state.EmptyPages=state.Ready.Count==before?state.EmptyPages+1:0;
     FillRecommendationSlots(state);
    }
    if(state.Ready.Count<16&&state.RetryAfter<=DateTime.UtcNow)state.RetryAfter=DateTime.UtcNow.AddSeconds(state.Ready.Count==0?20:3);
   }finally{state.Busy=false;}
  }
  void WireRecommendationConsumption(){var timer=new System.Windows.Threading.DispatcherTimer{Interval=TimeSpan.FromSeconds(2)};var clock=new RecommendationSampleClock();int dirty=0;timer.Tick+=(sender,args)=>{try{DateTime now=DateTime.UtcNow;string id=current==null?null:current.Id;double consumed=clock.Sample(id,player==null?0:player.PositionSeconds,player==null||current==null||player.IsPaused,profileStamp,now);if(consumed<=0)return;if(prefs.RecommendationConsumption==null)prefs.RecommendationConsumption=new Dictionary<string,RecommendationConsumption>();RecommendationConsumption state;if(!prefs.RecommendationConsumption.TryGetValue(id,out state)){state=new RecommendationConsumption{Video=current,Sessions=1};prefs.RecommendationConsumption[id]=state;}else if(clock.SessionStarted||(now-state.LastUtc).TotalMinutes>30)state.Sessions=Math.Min(1000,state.Sessions+1);state.Seconds=Math.Min(1000000,state.Seconds+consumed);state.LastUtc=now;if(++dirty>=15){dirty=0;if(prefs.RecommendationConsumption.Count>500)prefs.RecommendationConsumption=prefs.RecommendationConsumption.OrderByDescending(pair=>pair.Value.LastUtc).Take(500).ToDictionary(pair=>pair.Key,pair=>pair.Value);Persist();}}catch{}};window.Closed+=(sender,args)=>{timer.Stop();if(dirty>0)try{Persist();}catch{}};timer.Start();}  void WireCardRemoval(){WireOwnVideoControls();WireRecommendationConsumption();
   if(prefs.DismissedRecommendations==null)prefs.DismissedRecommendations=new List<string>();
   if(prefs.RecommendationFeedback==null)prefs.RecommendationFeedback=new Dictionary<string,int>();
   var clear=E<Button>("ClearButton");var parent=clear.Parent as Panel;
   if(parent!=null){parent.Children.Remove(clear);int index=parent.Children.IndexOf(E<ItemsControl>("Cards"));parent.Children.Insert(Math.Max(0,index),clear);}
   clear.HorizontalAlignment=HorizontalAlignment.Left;clear.Margin=new Thickness(0,0,0,14);
  }
  double RecommendationTopicPenalty(NativeVideo video){string topic=RecommendationTopics.Classify(video);List<string> ids;if(prefs.RejectedRecommendationTopicVideos==null||!prefs.RejectedRecommendationTopicVideos.TryGetValue(topic,out ids)||ids==null)return 0;int count=ids.Distinct().Count();if(count<3)return 0;DateTime changed;double age=prefs.RecommendationTopicRejectedUtc!=null&&prefs.RecommendationTopicRejectedUtc.TryGetValue(topic,out changed)?Math.Max(0,(DateTime.UtcNow-changed).TotalDays):0;return Math.Min(40,(count-2)*8)*Math.Pow(0.5,age/30);}  int RecommendationPenalty(NativeVideo video){if(video==null||prefs.RecommendationFeedback==null)return 0;return LocalText.Words(video.Title+" "+video.Channel+" "+video.Topic).Sum(word=>prefs.RecommendationFeedback.ContainsKey(word)?prefs.RecommendationFeedback[word]:0);}
  List<NativeVideo> RankNextByInterest(IEnumerable<NativeVideo> videos){
   var rejected=new HashSet<string>(prefs.DismissedRecommendations??new List<string>());
   var signals=new Dictionary<string,Tuple<NativeVideo,double>>();
   Action<NativeVideo,double> add=(video,weight)=>{if(video==null||String.IsNullOrWhiteSpace(video.Id))return;Tuple<NativeVideo,double> prior;if(!signals.TryGetValue(video.Id,out prior)||weight>prior.Item2)signals[video.Id]=Tuple.Create(video,weight);};
   int index=0;foreach(var video in prefs.History??new List<NativeVideo>())add(video,3.0/(1.0+index++/12.0));
   foreach(var video in prefs.Favorites??new List<NativeVideo>())add(video,4.0);
   foreach(var download in prefs.DownloadEntries??new List<DownloadRecord>())if(download!=null)add(download.Video,3.5*Math.Pow(0.5,Math.Max(0,(DateTime.UtcNow-download.AddedUtc).TotalDays)/90));
   foreach(var video in prefs.DownloadHistory??new List<NativeVideo>())add(video,2.0);
   foreach(var state in (prefs.RecommendationConsumption??new Dictionary<string,RecommendationConsumption>()).Values)if(state!=null)add(state.Video,Math.Min(8,Math.Log(1+Math.Max(0,state.Seconds)/60)+Math.Log(1+Math.Max(0,state.Sessions)))*Math.Pow(0.5,Math.Max(0,(DateTime.UtcNow-state.LastUtc).TotalDays)/60));

   var terms=new Dictionary<string,double>();foreach(var signal in signals.Values)foreach(var word in LocalText.Words(signal.Item1.Title+" "+signal.Item1.Topic+" "+signal.Item1.Artist).Distinct()){double weight;terms.TryGetValue(word,out weight);terms[word]=Math.Min(12,weight+signal.Item2);}
   foreach(var query in (prefs.SearchHistory??new List<string>()).Take(10))foreach(var word in LocalText.Words(query)){double weight;terms.TryGetValue(word,out weight);terms[word]=Math.Min(12,weight+1.5);}
   Func<NativeVideo,double> score=video=>LocalText.Words(video.Title+" "+video.Topic+" "+video.Artist).Distinct().Sum(word=>terms.ContainsKey(word)?terms[word]:0)-12.0*RecommendationPenalty(video)-RecommendationTopicPenalty(video);
   var remaining=(videos??Enumerable.Empty<NativeVideo>()).Where(v=>v!=null&&!String.IsNullOrWhiteSpace(v.Id)&&!rejected.Contains(v.Id)).GroupBy(v=>v.Id).Select(g=>g.First()).ToList();
   var scores=remaining.ToDictionary(v=>v.Id,score);var categories=remaining.ToDictionary(v=>v.Id,v=>RecommendationTopics.Classify(v));var channels=new Dictionary<string,int>();var topics=new Dictionary<string,int>();var result=new List<NativeVideo>();
   while(remaining.Count>0){var best=remaining.OrderByDescending(v=>{int count;channels.TryGetValue(v.Channel??"",out count);int topicCount;topics.TryGetValue(categories[v.Id],out topicCount);return scores[v.Id]-count*8.0-topicCount*3.0;}).First();remaining.Remove(best);result.Add(best);string topic=categories[best.Id];if(topic.Length>0){int topicCount;topics.TryGetValue(topic,out topicCount);topics[topic]=topicCount+1;}string channel=best.Channel??"";if(channel.Length>0){int count;channels.TryGetValue(channel,out count);channels[channel]=count+1;}}
   return result;
  }
  List<NativeVideo> FilterNextRecommendations(IEnumerable<NativeVideo> videos,string videoId){HashSet<string> rejected;dismissedNext.TryGetValue(videoId??"",out rejected);var candidates=videos.Where(v=>v!=null&&v.Id!=videoId&&(rejected==null||!rejected.Contains(v.Id))).GroupBy(v=>v.Id).Select(g=>g.First()).ToList();return playlistQueue?candidates:RankNextByInterest(candidates);}
  void LearnDismissal(NativeVideo video){
   if(prefs.DismissedRecommendations.Contains(video.Id))return;string rejectedTopic=RecommendationTopics.Classify(video);if(rejectedTopic.Length>0){if(prefs.RejectedRecommendationTopicVideos==null)prefs.RejectedRecommendationTopicVideos=new Dictionary<string,List<string>>();if(prefs.RecommendationTopicRejectedUtc==null)prefs.RecommendationTopicRejectedUtc=new Dictionary<string,DateTime>();List<string> topicIds;if(!prefs.RejectedRecommendationTopicVideos.TryGetValue(rejectedTopic,out topicIds))prefs.RejectedRecommendationTopicVideos[rejectedTopic]=topicIds=new List<string>();if(!topicIds.Contains(video.Id)){topicIds.Add(video.Id);if(topicIds.Count>100)topicIds.RemoveAt(0);prefs.RecommendationTopicRejectedUtc[rejectedTopic]=DateTime.UtcNow;}}prefs.DismissedRecommendations.Add(video.Id);
   if(prefs.DismissedRecommendations.Count>1000)prefs.DismissedRecommendations.RemoveAt(0);
   foreach(string word in LocalText.Words(video.Title+" "+video.Channel+" "+video.Topic).Take(12)){int weight;prefs.RecommendationFeedback.TryGetValue(word,out weight);prefs.RecommendationFeedback[word]=Math.Min(30,weight+1);}
   if(prefs.RecommendationFeedback.Count>600)prefs.RecommendationFeedback=prefs.RecommendationFeedback.OrderByDescending(p=>p.Value).Take(500).ToDictionary(p=>p.Key,p=>p.Value);
   Persist();
  }
  static List<object> CardObjects(ItemsControl control){var values=control.ItemsSource as IEnumerable;return values==null?new List<object>():values.Cast<object>().ToList();}
  void SetCardObjects(ItemsControl control,List<object> values){
   var live=control.ItemsSource as System.Collections.ObjectModel.ObservableCollection<NativeVideo>;
   if(live!=null){var wanted=values.OfType<NativeVideo>().ToList();foreach(var old in live.ToList())if(!wanted.Contains(old))live.Remove(old);foreach(var entry in wanted)if(!live.Contains(entry))live.Add(entry);}
   else if(values.Count>0&&values[0] is AccountVideo)control.ItemsSource=values.Cast<AccountVideo>().ToList();
   else if(values.Count==0&&control.ItemsSource is IEnumerable<AccountVideo>)control.ItemsSource=new List<AccountVideo>();
   else{var list=values.OfType<NativeVideo>().ToList();if(control==E<ItemsControl>("Cards"))displayed=list;control.ItemsSource=list;}
   if(control==E<ItemsControl>("Cards")){displayed=values.OfType<NativeVideo>().ToList();E<Button>("ClearButton").Visibility=(section=="history"||section=="favorites")?Visibility.Visible:Visibility.Collapsed;E<Button>("ClearButton").IsEnabled=values.Count>0;if(section=="favorites")E<TextBlock>("PageSubtitle").Text=VideoItemCount(values.Count);E<TextBlock>("Empty").Text=EmptyListMessage();E<TextBlock>("Empty").Visibility=values.Count==0?Visibility.Visible:Visibility.Collapsed;}
  }
  async Task FadeCard(FrameworkElement element){
   if(element==null||!element.IsVisible)return;
   var done=new TaskCompletionSource<bool>();var fade=new DoubleAnimation(1,0,TimeSpan.FromMilliseconds(170));fade.Completed+=(s,e)=>done.TrySetResult(true);element.BeginAnimation(UIElement.OpacityProperty,fade);await Task.WhenAny(done.Task,Task.Delay(230));
  }
  Dictionary<object,Point> CardPositions(ItemsControl control){var points=new Dictionary<object,Point>();foreach(var item in CardObjects(control)){var container=control.ItemContainerGenerator.ContainerFromItem(item) as FrameworkElement;if(container!=null&&container.IsVisible)try{points[item]=container.TranslatePoint(new Point(),control);}catch(InvalidOperationException){}}return points;}
  Point CardLayoutPosition(FrameworkElement element,ItemsControl control){var parent=VisualTreeHelper.GetParent(element) as UIElement;var offset=VisualTreeHelper.GetOffset(element);return parent==null?element.TranslatePoint(new Point(),control):parent.TranslatePoint(new Point(offset.X,offset.Y),control);}
  void AnimateCardReflow(ItemsControl control,Dictionary<object,Point> before){
   control.UpdateLayout();
   foreach(var item in CardObjects(control)){
    var element=control.ItemContainerGenerator.ContainerFromItem(item) as FrameworkElement;if(element==null)continue;Point old;
    if(before.TryGetValue(item,out old)){Point at=CardLayoutPosition(element,control);var move=new TranslateTransform(old.X-at.X,old.Y-at.Y);element.RenderTransform=move;var ease=new CubicEase{EasingMode=EasingMode.EaseOut};move.BeginAnimation(TranslateTransform.XProperty,new DoubleAnimation(move.X,0,TimeSpan.FromMilliseconds(260)){EasingFunction=ease});move.BeginAnimation(TranslateTransform.YProperty,new DoubleAnimation(move.Y,0,TimeSpan.FromMilliseconds(260)){EasingFunction=ease});}
    else element.BeginAnimation(UIElement.OpacityProperty,new DoubleAnimation(0,1,TimeSpan.FromMilliseconds(230)));
   }
  }
  async void RemoveListCard(ItemsControl control,object item,Button button,bool suggested=false){
   var video=item as NativeVideo;var accountVideo=item as AccountVideo;if(video==null&&accountVideo==null)return;
   string id=video!=null?video.Id:accountVideo.Id,kind=suggested?"next":video!=null?video.RemovalKind:accountVideo.RemovalKind;
   if(String.IsNullOrEmpty(kind))return;string key=kind+":"+(accountVideo==null?id:accountVideo.PlaylistItemId??id);if(!removingCards.Add(key))return;
   int stamp=generation;string playing=current==null?"":current.Id;button.IsEnabled=false;
   try{
    if(kind=="ownvideo"){if(!await ConfirmDeleteOwnVideo(video!=null?video.Title:accountVideo.Title))return;if(!await AuthorizeActions())return;await actions.DeleteOwnVideoAsync(id);if(prefs.DeletedOwnVideos==null)prefs.DeletedOwnVideos=new List<string>();if(!prefs.DeletedOwnVideos.Contains(id))prefs.DeletedOwnVideos.Add(id);Persist();if(current!=null&&current.Id==id&&player!=null){if(pipActive)RestoreMiniPlayer();ReleasePlayer();}}
    else if(kind=="playlist"){if(!await AuthorizeActions())return;await actions.RemovePlaylistEntryAsync(accountVideo.PlaylistItemId);account.InvalidatePlaylist(accountVideo.ParentPlaylistId);ResetPlayerLists();PaintPlayerFavorite();ReadPlayerLists();}
    else if(kind=="accounthistory"){if(HistoryAccount==null||!HistoryAccount.HasSession)throw new InvalidOperationException("Entre na conta para remover vídeos do histórico.");await HistoryAccount.RemoveWatchHistoryEntryAsync(video);}
    else if(kind=="watchlater"){if(HistoryAccount==null||!HistoryAccount.HasSession)throw new InvalidOperationException("Entre na conta para alterar Assistir mais tarde.");if(!await AuthorizeActions())return;await HistoryAccount.RemoveWatchLaterEntryAsync(video);watchLaterRevision++;watchLaterKnown.Remove(id);UpdateFavoriteButton();}
    else if(kind=="liked"){if(!await AuthorizeActions())return;await actions.RateAsync(id,"none");}
    else if(kind=="favorites"){prefs.Favorites.RemoveAll(v=>v.Id==id);Persist();}
    else if(kind=="localhistory"){prefs.History.RemoveAll(v=>v.Id==id);prefs.ResumePositions.Remove(id);Persist();}
    else if(kind=="recommendation"){LearnDismissal(video);RefreshHomeProfile();}
    else if(kind=="next"){HashSet<string> rejected;if(!dismissedNext.TryGetValue(playing,out rejected))dismissedNext[playing]=rejected=new HashSet<string>();rejected.Add(id);queue=queue.Where(v=>v.Id!=id||v.Id==playing).ToList();}
    if(stamp!=generation||!CardObjects(control).Contains(item))return;
    if(!(control.ItemsSource is System.Collections.Specialized.INotifyCollectionChanged)){var native=CardObjects(control).OfType<NativeVideo>().ToList();if(native.Count==control.Items.Count)control.ItemsSource=new System.Collections.ObjectModel.ObservableCollection<NativeVideo>(native);control.UpdateLayout();}
    ScrollViewer viewport=null;for(DependencyObject node=control;node!=null;node=VisualTreeHelper.GetParent(node)){viewport=node as ScrollViewer;if(viewport!=null)break;}double viewportOffset=viewport==null?0:viewport.VerticalOffset;var positions=CardPositions(control);var container=control.ItemContainerGenerator.ContainerFromItem(item) as FrameworkElement;await FadeCard(container);
    if(stamp!=generation||!CardObjects(control).Contains(item))return;
    var remaining=CardObjects(control).Where(v=>!Object.ReferenceEquals(v,item)).ToList();var state=kind=="recommendation"?homeBuffer:kind=="next"?nextBuffer:null;var added=new List<object>();
    if(BufferCurrent(state)){var ids=new HashSet<string>(remaining.OfType<NativeVideo>().Select(v=>v.Id));var ready=state.Suggested?FilterNextRecommendations(state.Ready,state.Playing):RankFreshHome(state.Ready,remaining.OfType<NativeVideo>());state.Ready.Clear();state.Ready.AddRange(ready);while(remaining.Count<state.Target&&state.Ready.Count>0){var candidate=state.Ready[0];state.Ready.RemoveAt(0);if(!ids.Add(candidate.Id))continue;if(!state.Suggested)candidate.RemovalKind="recommendation";remaining.Add(candidate);added.Add(candidate);}}
    SetCardObjects(control,remaining);AnimateCardReflow(control,positions);if(viewport!=null){viewport.ScrollToVerticalOffset(viewportOffset);control.Dispatcher.BeginInvoke(new Action(()=>{if(stamp==generation)viewport.ScrollToVerticalOffset(viewportOffset);}),System.Windows.Threading.DispatcherPriority.Loaded);}if(added.Count>0)UpdateCardMetadata(control,added);if(kind=="next")SyncRecommendationQueue(remaining.OfType<NativeVideo>().ToList());
    if(kind=="recommendation"){SaveLocalHomeCards(control);await RefillRecommendations(control,stamp,false,playing);}
    else if(kind=="next")await RefillRecommendations(control,stamp,true,playing);
   }catch(Exception ex){Toast(Localization.Translate(CleanError(ex),prefs.InterfaceLanguage));}
   finally{removingCards.Remove(key);button.IsEnabled=true;}
  }
  List<string> HomeRefillQueries(){
   var values=homeInterestQueries??new List<string>();
   return values.Where(q=>!String.IsNullOrWhiteSpace(q)).Select(q=>q.Trim()).GroupBy(LocalText.Normalize,StringComparer.OrdinalIgnoreCase).Select(g=>g.First()).Take(24).ToList();
  }
  List<string> NextRefillQueries(string playing){
   var video=current!=null&&current.Id==playing?current:null;if(video==null)return new List<string>();
   return new[]{!String.IsNullOrWhiteSpace(video.Track)?video.Artist+" "+video.Track:null,LocalText.Keywords(video.Title+" "+video.Topic,7),LocalText.Keywords(video.Description,7),!String.IsNullOrWhiteSpace(video.Channel)?video.Channel+" "+LocalText.Keywords(video.Title,3):null,video.Channel}
    .Where(q=>!String.IsNullOrWhiteSpace(q)).Select(q=>q.Trim()).GroupBy(LocalText.Normalize,StringComparer.OrdinalIgnoreCase).Select(g=>g.First()).Take(5).ToList();
  }
  Task RefillRecommendations(ItemsControl control,int stamp,bool suggested,string playing){
   if(stamp!=generation||suggested&&(current==null||current.Id!=playing))return Task.FromResult(false);
   var state=suggested?nextBuffer:homeBuffer;
   if(!BufferCurrent(state)||state.Control!=control){StartRecommendationBuffer(control,suggested);state=suggested?nextBuffer:homeBuffer;}
   if(!suggested)state.EmptyPages=0;
   FillRecommendationSlots(state);WarmRecommendationBuffer(state);return Task.FromResult(true);
  }
  void ClearLocalCollection(){
   if(section=="favorites"){prefs.Favorites.Clear();Persist();ShowFavorites();}
   else if(section=="history"){prefs.History.Clear();Persist();LocalList(false);}
  }
  Task<bool> ConfirmDeleteOwnVideo(string title,bool all=false){
   var done=new TaskCompletionSource<bool>();var dialog=new Window{Title=all?OwnVideoText("Excluir todos os vídeos","Delete all videos","Eliminar todos los videos"):Localization.Translate("Excluir vídeo da conta",prefs.InterfaceLanguage),Width=520};var panel=new StackPanel{Margin=new Thickness(24,0,24,24)};
   panel.Children.Add(new TextBlock{Text=dialog.Title,FontSize=22,FontWeight=FontWeights.SemiBold});
   var name=new TextBlock{Text=title,TextWrapping=TextWrapping.Wrap,FontWeight=FontWeights.SemiBold,Margin=new Thickness(0,18,0,12)};Localization.PreserveUserContent(name);panel.Children.Add(name);
   panel.Children.Add(new TextBlock{Text=all?OwnVideoText("Todos os vídeos listados serão excluídos permanentemente do seu canal. Essa ação não pode ser desfeita.","All listed videos will be permanently deleted from your channel. This cannot be undone.","Todos los videos enumerados se eliminarán permanentemente de tu canal. Esta acción no se puede deshacer."):Localization.Translate("O vídeo será excluído permanentemente do seu canal do YouTube. Essa ação não pode ser desfeita.",prefs.InterfaceLanguage),TextWrapping=TextWrapping.Wrap});
   var row=new StackPanel{Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Right,Margin=new Thickness(0,20,0,0)};var cancel=new Button{Content=Localization.Translate("Cancelar",prefs.InterfaceLanguage),Margin=new Thickness(0,0,8,0)};var remove=new Button{Content=all?OwnVideoText("Excluir todos","Delete all","Eliminar todos"):Localization.Translate("Excluir vídeo",prefs.InterfaceLanguage)};remove.SetResourceReference(Control.BackgroundProperty,"Surface");remove.SetResourceReference(Control.ForegroundProperty,"Fg");remove.MouseEnter+=(s,e)=>remove.Foreground=new SolidColorBrush(Color.FromRgb(210,25,45));remove.MouseLeave+=(s,e)=>remove.SetResourceReference(Control.ForegroundProperty,"Fg");row.Children.Add(cancel);row.Children.Add(remove);panel.Children.Add(row);dialog.Content=panel;
   cancel.Click+=(s,e)=>{done.TrySetResult(false);dialog.Close();};remove.Click+=(s,e)=>{done.TrySetResult(true);dialog.Close();};dialog.Closed+=(s,e)=>done.TrySetResult(false);InAppPanels.Show(window,dialog);return done.Task;
  }
 }
}
