using System.Windows.Media.Animation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace YouTubeClient {
 public partial class Shell {
  WindowStyle previousStyle;ResizeMode previousResize;DateTime controlsUntil;double watchSpeed=1,resumeAt;int? currentVideoQuality;bool wireWatch,repeatVideo;int repeatMode,commentRevision;bool singleReplayDone,syncingVolumeSlider,mutePreference;double volumeBeforeMute=70;DateTime previousPressedAt=DateTime.MinValue;
  PublicComments publicComments;int commentLimit=20;List<NativeVideo> queue=new List<NativeVideo>();bool playlistQueue;
  void WireWatch(){WireAutomaticPaging();StyleSendButton(E<Button>("PostCommentButton"),"Enviar comentário");E<TextBox>("CommentDraft").PreviewKeyDown+=(s,e)=>{if(e.Key==System.Windows.Input.Key.Enter&&(System.Windows.Input.Keyboard.Modifiers&System.Windows.Input.ModifierKeys.Shift)==0){e.Handled=true;PostComment();}};Click("GenerateDescriptionButton",GenerateDescription);E<Button>("CommentEmojiButton").FontFamily=Navigation.Icons;E<Button>("CommentEmojiButton").FontSize=23;Click("CommentEmojiButton",()=>ShowEmojiPicker(E<Button>("CommentEmojiButton"),E<TextBox>("CommentDraft")));
   var speed=E<ComboBox>("WatchSpeed");foreach(double value in new[]{0.25,0.5,0.75,1,1.25,1.5,1.75,2,2.25,2.5,2.75,3,3.25,3.5,3.75,4})speed.Items.Add(new ComboBoxItem{Content=value==1?"Normal":value.ToString("0.##",CultureInfo.InvariantCulture)+"×",Tag=value});speed.SelectedIndex=3;
   var quality=E<ComboBox>("WatchQuality");foreach(int height in new[]{144,240,360,480,720,1080,1440,2160,4320})quality.Items.Add(new ComboBoxItem{Content=height+"p",Tag=height});quality.SelectedIndex=-1;
    speed.SelectionChanged+=(s,e)=>{var item=speed.SelectedItem as ComboBoxItem;if(item!=null){watchSpeed=(double)item.Tag;if(player!=null&&wireWatch)player.Speed(watchSpeed);PaintSpeedButtons();}};
   quality.SelectionChanged+=(s,e)=>{if(!wireWatch)return;var item=quality.SelectedItem as ComboBoxItem;if(item!=null&&current!=null){resumeAt=player==null?0:player.PositionSeconds;currentVideoQuality=(int)item.Tag;backend.MaximumHeight=currentVideoQuality.Value;Open(current);}};
   E<ComboBox>("WatchCaptions").SelectionChanged+=(s,e)=>{if(!wireWatch||player==null)return;UpdateCaptionIndicator();var caption=E<ComboBox>("WatchCaptions").SelectedItem as NativeCaption;if(caption==null||caption.Url==null)player.SubtitlesOff();else LoadCaptionForPlayer(caption,player,current==null?"":current.Id);};
   E<ComboBox>("WatchChapters").SelectionChanged+=(s,e)=>{var chapter=E<ComboBox>("WatchChapters").SelectedItem as NativeChapter;if(wireWatch&&chapter!=null&&player!=null)SeekPlayer(chapter.Start);};
   Click("CaptionsToggleButton",ToggleCaptions);WireCaptionHover(E<Button>("CaptionsToggleButton"));Click("WatchSettingsButton",PlayerSettings);Click("MuteButton",ToggleMute);Click("RepeatModeButton",CycleRepeatMode);Click("NextVideoButton",()=>QueueStep(1));Click("PreviousVideoButton",PreviousVideoAction);
   Click("RepeatVideoButton",CycleRepeatMode);
   Click("MoreCommentsButton",()=>LoadComments(false));Click("RecentCommentsButton",()=>{recentComments=!recentComments;E<Button>("RecentCommentsButton").Content=Localization.Translate(recentComments?"Mais relevantes":"Mais recentes",prefs.InterfaceLanguage);LoadComments(true);});
   Click("VideoChannelButton",()=>{if(current!=null&&!String.IsNullOrEmpty(current.ChannelId))Channel(new AccountSubscription{Id=current.ChannelId,Title=current.Channel,Thumbnail=current.ChannelAvatar});});
   window.MouseMove+=(s,e)=>ShowPlayerControls();wireWatch=true;
  }
  System.Windows.Controls.Primitives.Popup captionHoverPopup;StackPanel captionHoverRows;System.Windows.Threading.DispatcherTimer captionHoverClose;
  void CloseCaptionHover(){if(captionHoverClose!=null)captionHoverClose.Stop();if(captionHoverPopup!=null)captionHoverPopup.IsOpen=false;}
  void PaintCaptionHoverSelection(){if(captionHoverRows==null)return;var selected=E<ComboBox>("WatchCaptions").SelectedItem;foreach(var row in captionHoverRows.Children.OfType<Button>())row.SetResourceReference(Control.BackgroundProperty,Object.ReferenceEquals(selected,row.Tag)?"Hover":"Surface");}
  bool BuildCaptionHoverRows(){var combo=E<ComboBox>("WatchCaptions");if(combo.Items.Count==0)return false;captionHoverRows.Children.Clear();int opening=generation;var video=current;foreach(var item in combo.Items.OfType<NativeCaption>()){var track=item;var row=new Button{Tag=track,Content=Localization.Translate(track.Label??"",prefs.InterfaceLanguage),FontFamily=new FontFamily("Segoe UI"),FontSize=13,HorizontalContentAlignment=HorizontalAlignment.Left,Padding=new Thickness(10,8,10,8),Margin=new Thickness(0,1,0,1)};row.Click+=(s,e)=>{if(generation==opening&&current==video&&combo.Items.Contains(track))combo.SelectedItem=track;CloseCaptionHover();};captionHoverRows.Children.Add(row);}PaintCaptionHoverSelection();return true;}
  void ShowCaptionHover(Button target){if(!BuildCaptionHoverRows())return;ShowPlayerControls();captionHoverClose.Stop();captionHoverPopup.PlacementTarget=target;captionHoverPopup.IsOpen=true;}
  void WireCaptionHover(Button target){if(target==null)return;if(captionHoverPopup==null){captionHoverRows=new StackPanel();var scroll=new ScrollViewer{Content=captionHoverRows,MaxHeight=250,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled};var card=new Border{Width=250,CornerRadius=new CornerRadius(10),Padding=new Thickness(6),BorderThickness=new Thickness(1),Child=scroll};card.Resources.MergedDictionaries.Add(window.Resources);card.SetResourceReference(Border.BackgroundProperty,"Surface");card.SetResourceReference(Border.BorderBrushProperty,"Line");captionHoverPopup=new System.Windows.Controls.Primitives.Popup{Child=card,Placement=System.Windows.Controls.Primitives.PlacementMode.Top,AllowsTransparency=true,StaysOpen=true};captionHoverClose=new System.Windows.Threading.DispatcherTimer{Interval=TimeSpan.FromMilliseconds(300)};captionHoverClose.Tick+=(s,e)=>{captionHoverClose.Stop();var anchor=captionHoverPopup.PlacementTarget as UIElement;if(!card.IsMouseOver&&(anchor==null||!anchor.IsMouseOver))CloseCaptionHover();};card.MouseEnter+=(s,e)=>captionHoverClose.Stop();card.MouseMove+=(s,e)=>ShowPlayerControls();card.MouseLeave+=(s,e)=>captionHoverClose.Start();window.Deactivated+=(s,e)=>{window.Dispatcher.BeginInvoke(new Action(()=>{if(!window.IsActive&&(playerOverlay==null||!playerOverlay.IsActive))CloseCaptionHover();}));};window.Closing+=(s,e)=>CloseCaptionHover();E<ComboBox>("WatchCaptions").SelectionChanged+=(s,e)=>PaintCaptionHoverSelection();}target.MouseEnter+=(s,e)=>ShowCaptionHover(target);target.MouseLeave+=(s,e)=>captionHoverClose.Start();target.Unloaded+=(s,e)=>{if(captionHoverPopup.PlacementTarget==target)CloseCaptionHover();};}
  void ToggleCaptions(){var combo=E<ComboBox>("WatchCaptions");if(combo.Items.Count==0){UpdateCaptionIndicator();Toast(Localization.Translate("Vídeo sem legendas",prefs.InterfaceLanguage)+".");return;}if(combo.SelectedIndex>0){combo.SelectedIndex=0;return;}var items=combo.Items.Cast<NativeCaption>().Where(c=>c!=null&&NativeBackend.IsCaptionUrl(c.Url)).ToList();var choice=PreferredCaption(items);if(choice!=null)combo.SelectedItem=choice;else Toast(Localization.Translate("Não há legenda disponível neste idioma.",prefs.InterfaceLanguage));}
  NativeCaption PreferredCaption(IEnumerable<NativeCaption> available){return SubtitlePolicy.Preferred(available,prefs.InterfaceLanguage);}
  List<NativeCaption> BuildCaptionTracks(IEnumerable<NativeCaption> source){return SubtitlePolicy.Build(source,prefs.InterfaceLanguage);}
  async void LoadCaptionForPlayer(NativeCaption caption,NativePlayer active,string videoId){try{string file=await SubtitleCache.GetLocalFileAsync(caption.Url);if(player==active&&current!=null&&current.Id==videoId&&E<ComboBox>("WatchCaptions").SelectedItem==caption)active.SubtitleFile(file);}catch{if(player==active&&current!=null&&current.Id==videoId&&E<ComboBox>("WatchCaptions").SelectedItem==caption){E<ComboBox>("WatchCaptions").SelectedIndex=0;Toast("Não foi possível carregar esta faixa de legenda.");}}}
  void CaptureQueue(){if(section!="watch")playlistQueue=section=="browse"&&returnPlaylist!=null&&returnPlaylist.Kind=="playlist";if(section=="account"){var list=E<ItemsControl>("AccountItems").ItemsSource as IEnumerable<AccountVideo>;var native=E<ItemsControl>("AccountItems").ItemsSource as IEnumerable<NativeVideo>;if(list!=null){var entries=list.ToList();playlistQueue=entries.Count>0&&entries.All(v=>!String.IsNullOrEmpty(v.ParentPlaylistId))&&entries.Select(v=>v.ParentPlaylistId).Distinct().Count()==1;queue=entries.Select(ToNative).ToList();}else queue=native!=null?native.ToList():new List<NativeVideo>();}else if(section!="watch")queue=displayed.Where(v=>NativeBackend.IsVideoId(v.Id)).ToList();section="watch";}
  bool advancingVideo;DateTime autoAdvanceAfter=DateTime.MinValue;
  void QueueStep(int change){if(current==null||advancingVideo)return;int currentIndex=queue.FindIndex(v=>v.Id==current.Id);int index=currentIndex+change;NativeVideo next=index>=0&&index<queue.Count?queue[index]:null;if(!playlistQueue&&change>0&&(next==null||next.Id==current.Id)){var suggestions=E<ItemsControl>("SuggestedItems").ItemsSource as System.Collections.Generic.IEnumerable<NativeVideo>;next=suggestions==null?null:suggestions.FirstOrDefault(v=>v.Id!=current.Id);if(next!=null)queue=(new[]{current}).Concat(suggestions.Where(v=>v.Id!=current.Id)).ToList();}if(next==null||next.Id==current.Id)return;advancingVideo=true;autoAdvanceAfter=DateTime.UtcNow.AddSeconds(3);Open(next);}
  void FinishVideo(NativePlayer active){
   if(player!=active||active==null||current==null||advancingVideo||repeatMode==2||DateTime.UtcNow<autoAdvanceAfter)return;
   if(repeatMode==1&&!singleReplayDone){singleReplayDone=true;autoAdvanceAfter=DateTime.UtcNow.AddSeconds(1);active.Seek(0);active.Pause(false);return;}
   if(repeatMode==1){repeatMode=0;singleReplayDone=false;UpdateRepeatMode();}
   if(E<CheckBox>("AutoplayVideo").IsChecked==true)QueueStep(1);
  }
  void AutoplayTick(){if(player==null||current==null)return;double duration=player.DurationSeconds;if(duration<=1||(!player.EndReached&&player.PositionSeconds<duration-0.15))return;FinishVideo(player);}  void PrepareWatch(NativeStream stream,NativePlayer active){lastStream=stream;advancingVideo=false;autoAdvanceAfter=DateTime.UtcNow.AddSeconds(2);AttachPlayerOverlay();
   CloseCaptionHover();wireWatch=false;var quality=E<ComboBox>("WatchQuality");quality.Items.Clear();foreach(int height in stream.Qualities??new List<int>{stream.Height})quality.Items.Add(new ComboBoxItem{Content=height+"p"+(height>=4320?" · 8K":height>=2160?" · 4K":""),Tag=height});foreach(ComboBoxItem item in quality.Items)if((int)item.Tag==stream.Height)quality.SelectedItem=item;var captions=E<ComboBox>("WatchCaptions");var captionTracks=BuildCaptionTracks(stream.Captions);captions.ItemsSource=captionTracks.Count==0?new List<NativeCaption>():(new[]{new NativeCaption{Label="Desativadas"}}).Concat(captionTracks).ToList();captions.SelectedIndex=captionTracks.Count==0?-1:0;captions.Visibility=captionTracks.Count==0?Visibility.Collapsed:Visibility.Visible;
   E<ComboBox>("WatchChapters").ItemsSource=stream.Chapters??new List<NativeChapter>();E<ComboBox>("WatchChapters").Visibility=stream.Chapters!=null&&stream.Chapters.Count>0?Visibility.Visible:Visibility.Collapsed;wireWatch=true;
   active.CaptionError+=()=>{if(player!=active)return;E<ComboBox>("WatchCaptions").SelectedIndex=0;UpdateCaptionIndicator();Toast(Localization.Translate("Não foi possível carregar esta faixa de legenda.",prefs.InterfaceLanguage));};var preferredCaption=PreferredCaption(captionTracks);if(preferredCaption!=null)captions.SelectedItem=preferredCaption;active.AudioEffects(prefs.StableVolume,prefs.VoiceEnhancer);active.Speed(watchSpeed);active.Loop(repeatVideo);active.PointerMoved+=ShowPlayerControls;active.FullscreenRequested+=()=>ToggleVideoFullscreen();active.EscapeRequested+=()=>{if(pipActive)RestoreMiniPlayer();else Expand(false);};active.WindowModeRequested+=ToggleWindowMode;active.ShortcutRequested+=key=>{if(key==67)ToggleCaptions();else VideoShortcut((System.Windows.Input.Key)System.Windows.Input.KeyInterop.KeyFromVirtualKey(key));};
   active.PlaybackEnded+=()=>FinishVideo(active);
   E<TextBlock>("GeneratedDescription").Text="";E<TextBlock>("GeneratedDescription").Visibility=Visibility.Collapsed;E<TextBlock>("VideoDescription").Text=String.IsNullOrWhiteSpace(stream.Video.Description)?"Este vídeo não tem descrição.":stream.Video.Description;bool online=System.Net.NetworkInformation.NetworkInterface.GetIsNetworkAvailable();LoadVideoData(stream.Video.Id,online);RenderDescription(stream);E<Button>("GenerateDescriptionButton").Content=GenerateDescriptionContent();UpdateFavoriteButton();UpdateRepeatMode();UpdateCaptionIndicator();if(online){UpdateWatchChannelAvatar(stream.Video);if(playingDownloads)RefreshLocalPlayerMetadata(stream.Video);WatchSuggestions();PrefetchNext();}else{E<TextBlock>("SuggestedPanelTitle").Text=Localization.Translate("Próximos vídeos",prefs.InterfaceLanguage);E<ItemsControl>("SuggestedItems").ItemsSource=SavedVideos().Where(v=>v.Id!=stream.Video.Id&&FindLocalStream(v)!=null).Take(24).ToList();}ShowPlayerControls();
  }
  int watchSubscriberRevision;
  void PaintWatchSubscribers(NativeVideo video,long count){
   video.ChannelSubscriberCount=count;
   E<TextBlock>("WatchChannelSubscribers").Text=Localization.Number(count)+" "+Localization.Unit("inscritos");
  }
  async void UpdateWatchSubscriberCount(string channel,bool subscribed){
   var video=current;
   if(section!="watch"||video==null||video.ChannelId!=channel)return;
   int stamp=generation, revision=++watchSubscriberRevision;
   if(video.ChannelSubscriberCount.HasValue){
    PaintWatchSubscribers(video,Math.Max(0,video.ChannelSubscriberCount.Value+(subscribed?1:-1)));
    return;
   }
   try{
    var details=await account.GetChannelDetailsAsync(channel);
    if(stamp==generation&&revision==watchSubscriberRevision&&Object.ReferenceEquals(video,current)&&details.SubscriberCount.HasValue)
     PaintWatchSubscribers(video,details.SubscriberCount.Value);
   }catch{ /* The subscription is already confirmed. */ }
  }
  async void UpdateWatchChannelAvatar(NativeVideo video){if(video==null)return;int stamp=generation, countRevision=watchSubscriberRevision;var host=E<Border>("WatchChannelAvatarHost");host.Child=Avatar(video.ChannelAvatar,video.Channel,36);E<TextBlock>("WatchChannelSubscribers").Text="";if(String.IsNullOrEmpty(video.ChannelId))return;string photo=video.ChannelAvatar;long? subscribers=null;if(account.HasSession)try{var details=await account.GetChannelDetailsAsync(video.ChannelId);if(NativeBackend.IsThumbnailUrl(details.Avatar))photo=details.Avatar;subscribers=details.SubscriberCount;}catch{}if(stamp!=generation||!Object.ReferenceEquals(current,video))return;if(!NativeBackend.IsThumbnailUrl(photo))try{photo=await ChannelPhotos.GetAsync(video.ChannelId);}catch{}if(stamp!=generation||!Object.ReferenceEquals(current,video))return;if(countRevision==watchSubscriberRevision){if(subscribers.HasValue)PaintWatchSubscribers(video,subscribers.Value);else if(video.ChannelSubscriberCount.HasValue)PaintWatchSubscribers(video,video.ChannelSubscriberCount.Value);}if(NativeBackend.IsThumbnailUrl(photo)){video.ChannelAvatar=photo;host.Child=Avatar(photo,video.Channel,36);if(descriptionChannelAvatarHost!=null)descriptionChannelAvatarHost.Child=Avatar(photo,video.Channel,44);}}


  void ShowPlayerControls(){if(pipActive){MiniPlayerTick();return;}controlsUntil=DateTime.UtcNow.AddSeconds(3);E<FrameworkElement>("PlayerControls").Visibility=Visibility.Visible;}
  void WatchTick(){UpdateCreatorCards();UpdateChapterLabel();AutoplayTick();SleepTick();if(player!=null&&resumeAt>0&&player.DurationSeconds>0){SeekPlayer(resumeAt);resumeAt=0;}if(pipActive){MiniPlayerTick();return;}if((playbackMenu==null||!playbackMenu.IsOpen)&&(mainVolumePopup==null||!mainVolumePopup.IsOpen)&&player!=null&&DateTime.UtcNow>controlsUntil&&!E<Grid>("PlayerControls").IsMouseOver&&(hoverTransport==null||!hoverTransport.IsMouseOver)&&E<FrameworkElement>("WatchExtraSettings").Visibility!=Visibility.Visible)E<FrameworkElement>("PlayerControls").Visibility=Visibility.Collapsed;SyncPlayerOverlay();}
  void ToggleMute(){if(player==null)return;var slider=E<Slider>("VolumeSlider");if(player.IsMuted||mutePreference){player.Mute();mutePreference=false;double restore=volumeBeforeMute>0?volumeBeforeMute:Math.Max(1,prefs.Volume);syncingVolumeSlider=true;slider.Value=restore;syncingVolumeSlider=false;player.Volume(restore);prefs.Volume=(int)restore;Persist();}else{volumeBeforeMute=slider.Value>0?slider.Value:Math.Max(1,prefs.Volume);player.Mute();mutePreference=true;syncingVolumeSlider=true;slider.Value=0;syncingVolumeSlider=false;}}
  void PreviousVideoAction(){if(player==null)return;DateTime now=DateTime.UtcNow;if(now-previousPressedAt<TimeSpan.FromMilliseconds(550)){previousPressedAt=DateTime.MinValue;int index=current==null?-1:queue.FindIndex(v=>v.Id==current.Id);if(index>0)QueueStep(-1);else SeekPlayer(0);return;}SeekPlayer(0);previousPressedAt=now;}
  void CycleRepeatMode(){repeatMode=(repeatMode+1)%3;repeatVideo=repeatMode==2;singleReplayDone=false;if(player!=null)player.Loop(repeatVideo);UpdateRepeatMode();}
  void UpdateRepeatMode(){PaintMiniPlayerRepeat();var button=E<Button>("RepeatModeButton");if(button!=null){button.Content=repeatMode==1?"\uE041":"\uE040";button.ToolTip=Localization.Translate(repeatMode==1?"Repetir uma vez e avançar":repeatMode==2?"Repetir vídeo continuamente":"Repetição desativada",prefs.InterfaceLanguage)+" (R)";button.SetResourceReference(Control.ForegroundProperty,repeatMode==0?"Fg":"Accent");if(repeatMode==0)button.Background=Brushes.Transparent;else button.SetResourceReference(Control.BackgroundProperty,"Hover");}var settings=E<Button>("RepeatVideoButton");if(settings!=null)settings.Content=repeatMode==1?"Repetir uma vez":repeatMode==2?"Repetir continuamente":"Repetir vídeo";}
  static void AnimateFavoriteSelection(Control item){
   if(!SystemParameters.ClientAreaAnimation||!item.IsVisible)return;
   item.BeginAnimation(UIElement.OpacityProperty,new DoubleAnimation(.62,1,TimeSpan.FromMilliseconds(155)){
    EasingFunction=new QuadraticEase{EasingMode=EasingMode.EaseOut},FillBehavior=FillBehavior.Stop});
  }
  Action refreshFavoriteOptions;
  void FavoriteOptions(){
   if(current==null)return;
   var menu=BuildFavoriteMenu(current,Persist);
   menu.IsOpen=true;
  }
  ContextMenu BuildFavoriteMenu(NativeVideo video,Action persist){
   int profile=profileStamp;
   var menu=new ContextMenu{PlacementTarget=E<Button>("FavoriteButton")};
   var local=new MenuItem{StaysOpenOnClick=true,Icon=new TextBlock{Text="\uE838",FontFamily=Navigation.Icons,FontSize=21}};
   menu.Items.Add(local);
   Button later;
   var highlight=AddPlaylistMenu(menu,video.Id,out later);
   var laterLabel=new TextBlock{VerticalAlignment=VerticalAlignment.Center,TextWrapping=TextWrapping.Wrap};
   later.Content=laterLabel;
   string addLocal=Localization.Translate("Favoritos locais",prefs.InterfaceLanguage);
   string removeLocal=Localization.Translate("Remover dos Favoritos",prefs.InterfaceLanguage);
   string addLater=Localization.Translate("Assistir mais tarde",prefs.InterfaceLanguage);
   string removeLater=OwnVideoText("Remover de Assistir mais tarde","Remove from Watch later","Quitar de Ver más tarde");
   // Reserve room for both labels so that toggling an item cannot shift the popup.
   var measure=new TextBlock{FontFamily=menu.FontFamily,FontSize=menu.FontSize};
   foreach(var title in new[]{addLocal,removeLocal}){
    measure.Text=title;measure.Measure(new Size(Double.PositiveInfinity,Double.PositiveInfinity));
    menu.MinWidth=Math.Max(menu.MinWidth,Math.Ceiling(measure.DesiredSize.Width)+108);
   }
   Action refresh=()=>{
    if(current==null||current.Id!=video.Id||profileStamp!=profile){menu.IsOpen=false;return;}
    bool saved=prefs.Favorites.Any(v=>v.Id==video.Id);
    bool inLater=watchLaterAccount==HistoryAccount&&watchLaterKnown.Contains(video.Id);
    local.Header=saved?removeLocal:addLocal;
    laterLabel.Text=inLater?removeLater:addLater;
    local.Foreground=((TextBlock)local.Icon).Foreground=saved?ChapterPurple:menu.Foreground;
    laterLabel.Foreground=((TextBlock)later.Tag).Foreground=inLater?ChapterPurple:menu.Foreground;
    highlight();
   };
   refresh();
   menu.Opened+=(s,e)=>{refreshFavoriteOptions=refresh;refresh();};
   menu.Closed+=(s,e)=>{if(refreshFavoriteOptions==refresh)refreshFavoriteOptions=null;};
   local.Click+=(s,e)=>{
    if(current==null||current.Id!=video.Id||profileStamp!=profile)return;
    if(prefs.Favorites.Any(v=>v.Id==video.Id))prefs.Favorites.RemoveAll(v=>v.Id==video.Id);
    else prefs.Favorites.Insert(0,video);
    persist();UpdateFavoriteButton();AnimateFavoriteSelection(local);
   };
   later.Click+=async(s,e)=>{
    if(actionBusy||current==null||current.Id!=video.Id||profileStamp!=profile)return;
    actionBusy=true;
    try{
     if(!await AuthorizeActions()||!PlayerVideoMatches(video.Id,profile))return;
     var source=HistoryAccount;
     bool remove=watchLaterAccount==source&&watchLaterKnown.Contains(video.Id);
     if(remove)await source.RemoveWatchLaterEntryAsync(video);else await source.AddWatchLaterEntryAsync(video.Id);
     if(profile!=profileStamp||source!=HistoryAccount)return;
     watchLaterRevision++;watchLaterAccount=source;
     if(remove)watchLaterKnown.Remove(video.Id);else watchLaterKnown.Add(video.Id);
     UpdateFavoriteButton();AnimateFavoriteSelection(later);
     Toast(remove?OwnVideoText("Removido de Assistir mais tarde.","Removed from Watch later.","Quitado de Ver más tarde."):Localization.Translate("Adicionado a Assistir mais tarde.",prefs.InterfaceLanguage));
    }catch(Exception ex){Toast(CleanError(ex));}finally{actionBusy=false;}
   };
   return menu;
  }
  void ResetPendingWatchData(NativeVideo video){
   ++commentRevision;commentCommands.Clear();commentReplyStates.Clear();publicComments=null;ResetCommentDislikeEstimates();E<StackPanel>("CommentsList").Children.Clear();
   E<TextBlock>("VideoStatistics").Text=video.ViewCount>0?video.ViewCount.ToString("N0")+" "+Localization.Translate("visualizações",prefs.InterfaceLanguage):"";
   PaintCurrentVoteLabels(video);
   E<TextBlock>("CommentsHeading").Text=Localization.Translate("Comentários",prefs.InterfaceLanguage);E<TextBlock>("WatchChannelSubscribers").Text="";E<TextBlock>("DescriptionPreview").Text="";E<TextBlock>("VideoDescription").Text="";
  }
  void ToggleFavorite(){if(current==null)return;var existing=prefs.Favorites.FirstOrDefault(v=>v.Id==current.Id);if(existing==null)prefs.Favorites.Insert(0,current);else prefs.Favorites.RemoveAll(v=>v.Id==current.Id);Persist();UpdateFavoriteButton();Toast(existing==null?"Adicionado aos Favoritos.":"Removido dos Favoritos.");}
  void UpdateFavoriteButton(){
   if(current==null)return;
   if(watchLaterAccount!=HistoryAccount)watchLaterKnown.Clear();
   if(playerListVideo!=current.Id||playerListProfile!=profileStamp||!account.HasSession)ResetPlayerLists();
   if(refreshFavoriteOptions!=null)refreshFavoriteOptions();
   PaintPlayerFavorite();RefreshWatchLaterMembership();ReadPlayerLists();
  }
  readonly System.Collections.Generic.HashSet<string> watchLaterKnown=new System.Collections.Generic.HashSet<string>();
  AccountService watchLaterAccount;bool watchLaterReading;DateTime watchLaterChecked;int watchLaterRevision;
  async void RefreshWatchLaterMembership(){
   var source=HistoryAccount;if(source==null||!source.HasSession){watchLaterKnown.Clear();watchLaterAccount=null;return;}
   if(watchLaterReading)return;
   if(watchLaterAccount==source&&DateTime.UtcNow-watchLaterChecked<TimeSpan.FromMinutes(2))return;
   watchLaterReading=true;watchLaterAccount=source;watchLaterChecked=DateTime.UtcNow;
   int revision=watchLaterRevision;try{var found=new System.Collections.Generic.HashSet<string>();var tokens=new System.Collections.Generic.HashSet<string>();string next=null;bool complete=false;
    using(var timeout=new System.Threading.CancellationTokenSource(TimeSpan.FromSeconds(25))){for(int pages=0;pages<100;pages++){var page=await source.BrowseInternalAsync("VLWL",next,timeout.Token);if(HistoryAccount!=source)return;foreach(var video in page.Videos)if(video!=null)found.Add(video.Id);next=page.Next;if(String.IsNullOrEmpty(next)){complete=true;break;}if(!tokens.Add(next))break;}}
    if(HistoryAccount!=source||revision!=watchLaterRevision){watchLaterChecked=DateTime.MinValue;return;}watchLaterKnown.Clear();foreach(string id in found)watchLaterKnown.Add(id);if(!complete)watchLaterChecked=DateTime.MinValue;UpdateFavoriteButton();
   }catch{watchLaterChecked=DateTime.MinValue;}finally{watchLaterReading=false;}
  }
  bool recentComments;
  Button speedToolbarButton,miniSpeedButton;double previousSpeedGlyph=1;
  Button CreateSpeedButton(bool mini){var button=new Button{Width=mini?55:61,MinWidth=mini?55:61,Height=mini?26:40,MinHeight=mini?26:40,Padding=new Thickness(1,0,1,0),Margin=new Thickness(0),Background=Brushes.Transparent,Foreground=Brushes.White,Focusable=false,VerticalAlignment=VerticalAlignment.Center,HorizontalContentAlignment=HorizontalAlignment.Center,VerticalContentAlignment=VerticalAlignment.Center,Style=(Style)window.Resources["Round"]};button.Click+=(s,e)=>{StepPlaybackSpeed(1,true);ShowPlayerControls();};return button;}
  void WireSpeedButton(){if(speedToolbarButton!=null)return;var toolbar=E<Button>("RepeatModeButton").Parent as DockPanel;if(toolbar==null)return;speedToolbarButton=CreateSpeedButton(false);speedToolbarButton.Name="PlaybackSpeedButton";window.RegisterName(speedToolbarButton.Name,speedToolbarButton);DockPanel.SetDock(speedToolbarButton,Dock.Right);toolbar.Children.Add(speedToolbarButton);OrderPlayerToolbar();PaintSpeedButtons();}
  void StepPlaybackSpeed(int direction,bool wrap){var selector=E<ComboBox>("WatchSpeed");if(selector==null||selector.Items.Count==0)return;int index=selector.SelectedIndex;if(index<0)index=3;int next=index+direction;if(wrap&&next>=selector.Items.Count)next=0;else if(wrap&&next<0)next=selector.Items.Count-1;else next=Math.Max(0,Math.Min(selector.Items.Count-1,next));selector.SelectedIndex=next;}
  void ResetPlaybackSpeed(){var selector=E<ComboBox>("WatchSpeed");if(selector==null)return;int normal=-1;for(int i=0;i<selector.Items.Count;i++){var item=selector.Items[i] as ComboBoxItem;if(item!=null&&item.Tag!=null&&Convert.ToDouble(item.Tag,CultureInfo.InvariantCulture)==1){normal=i;break;}}if(normal<0)return;bool wasWire=wireWatch;wireWatch=false;selector.SelectedIndex=normal;watchSpeed=1;PaintSpeedButtons(false);wireWatch=wasWire;}
  sealed class SpeedMeterState {public RotateTransform Needle;public TextBlock Value;public readonly List<System.Windows.Shapes.Polyline> Arrows=new List<System.Windows.Shapes.Polyline>();public double Speed=Double.NaN;}
  void PaintSpeedButtons(bool animate=true){foreach(var button in new[]{speedToolbarButton,miniSpeedButton}){if(button==null)continue;var row=button.Content as StackPanel;var state=row==null?null:row.Tag as SpeedMeterState;if(state==null){button.Content=SpeedMeterIcon(watchSpeed,button==miniSpeedButton);row=button.Content as StackPanel;state=row.Tag as SpeedMeterState;}UpdateSpeedMeter(state,watchSpeed,animate&&button.IsVisible);button.ToolTip=Localization.Translate("Velocidade",prefs.InterfaceLanguage)+" · "+watchSpeed.ToString("0.##",CultureInfo.InvariantCulture)+"× (V)";}previousSpeedGlyph=watchSpeed;}
  static double SpeedNeedleAngle(double speed){return -90+45*Math.Max(0,Math.Min(4,speed));}
  void UpdateSpeedMeter(SpeedMeterState state,double speed,bool animate){if(state==null||state.Speed==speed&&animate)return;bool first=Double.IsNaN(state.Speed);state.Speed=speed;state.Value.Text=speed.ToString("0.00",CultureInfo.InvariantCulture)+"×";double from=state.Needle.Angle,to=SpeedNeedleAngle(speed);state.Needle.BeginAnimation(RotateTransform.AngleProperty,null);state.Needle.Angle=to;var duration=TimeSpan.FromMilliseconds(280);if(animate&&!first)state.Needle.BeginAnimation(RotateTransform.AngleProperty,new DoubleAnimation(from,to,duration){EasingFunction=new SineEase{EasingMode=EasingMode.EaseInOut},FillBehavior=FillBehavior.Stop});int count=speed<=1?1:speed<=2?2:speed<=3?3:4;for(int i=0;i<state.Arrows.Count;i++){var arrow=state.Arrows[i];var stroke=(SolidColorBrush)arrow.Stroke;Color target=i<count?Colors.White:Color.FromRgb(120,120,120);stroke.BeginAnimation(SolidColorBrush.ColorProperty,null);stroke.Color=target;arrow.Opacity=1;}}
  UIElement SpeedMeterIcon(double speed,bool mini=false,double fromAngle=0){
   var state=new SpeedMeterState();var row=new StackPanel{Orientation=Orientation.Horizontal,VerticalAlignment=VerticalAlignment.Center,IsHitTestVisible=false,Tag=state};var canvas=new Canvas{Width=32,Height=32,IsHitTestVisible=false};
   canvas.Children.Add(new System.Windows.Shapes.Path{Data=Geometry.Parse("M3,26 A13,13 0 0 1 29,26 M3,26 L6,26 M26,26 L29,26"),Stroke=Brushes.White,StrokeThickness=2.1,StrokeStartLineCap=PenLineCap.Round,StrokeEndLineCap=PenLineCap.Round});
   for(int i=0;i<4;i++){double x=5+i*6;var arrow=new System.Windows.Shapes.Polyline{Tag="SpeedChevron",Points=new PointCollection{new Point(x,2),new Point(x+3,5),new Point(x,8)},Stroke=new SolidColorBrush(Color.FromRgb(120,120,120)),StrokeThickness=1.8,StrokeStartLineCap=PenLineCap.Round,StrokeEndLineCap=PenLineCap.Round,StrokeLineJoin=PenLineJoin.Round};state.Arrows.Add(arrow);canvas.Children.Add(arrow);}
   state.Needle=new RotateTransform(0,16,26);canvas.Children.Add(new System.Windows.Shapes.Line{Tag="SpeedNeedle",X1=16,Y1=26,X2=16,Y2=15,Stroke=Brushes.White,StrokeThickness=2.5,StrokeEndLineCap=PenLineCap.Round,RenderTransform=state.Needle});var hub=new System.Windows.Shapes.Ellipse{Width=5.5,Height=5.5,Fill=Brushes.White};Canvas.SetLeft(hub,13.25);Canvas.SetTop(hub,23.25);canvas.Children.Add(hub);
   row.Children.Add(new Viewbox{Width=mini?22:26,Height=mini?22:26,Child=canvas,Stretch=Stretch.Uniform});var info=new StackPanel{Width=mini?29:31,VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(2,6,0,0)};state.Value=new TextBlock{TextAlignment=TextAlignment.Left,FontFamily=new FontFamily("Segoe UI"),FontSize=mini?11:11.5,FontWeight=FontWeights.SemiBold,Foreground=Brushes.White};info.Children.Add(state.Value);row.Children.Add(info);UpdateSpeedMeter(state,speed,false);return row;
  }
  Button SpeedStepButton(string glyph,int direction,bool mini){var button=new Button{Content=glyph,Width=mini?13:15,Height=mini?13:14,Padding=new Thickness(0),Margin=new Thickness(0),Background=Brushes.Transparent,Foreground=Brushes.White,Focusable=false,FontFamily=Navigation.Icons,FontSize=mini?9:10,ToolTip=Localization.Translate(direction<0?"Diminuir velocidade":"Aumentar velocidade",prefs.InterfaceLanguage),Style=(Style)window.Resources["Round"]};button.Click+=(s,e)=>{e.Handled=true;StepPlaybackSpeed(direction,false);ShowPlayerControls();};return button;}
  void LoadVideoData(string id,bool online=true){commentOwnerId=null;publicComments=null;commentRevision++;commentCommands.Clear();commentReplyStates.Clear();recentComments=false;E<Button>("RecentCommentsButton").Content=Localization.Translate("Mais recentes",prefs.InterfaceLanguage);ResetCommentDislikeEstimates();E<StackPanel>("CommentsList").Children.Clear();E<TextBox>("CommentDraft").Clear();var video=current;PaintCurrentVoteLabels(video);E<TextBlock>("VideoStatistics").Text=video.ViewCount.ToString("N0")+" visualizações";E<TextBlock>("CommentsHeading").Text=video.CommentCount.HasValue?video.CommentCount.Value.ToString("N0")+" comentários":"Comentários";if(online){LoadComments(true);ReadActions(id,video.ChannelId);}}  
  void AddComment(StackPanel parent,CommentEntry comment){RenderComment(parent,comment);}
 }
}

