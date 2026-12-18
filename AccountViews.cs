using System.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace YouTubeClient {
 public sealed class PlaylistCountConverter:System.Windows.Data.IValueConverter {
  public object Convert(object value,Type targetType,object parameter,System.Globalization.CultureInfo culture){
   int count=value is int?(int)value:0;
   return Localization.Number(count)+" "+(InAppPanels.Language==1?(count==1?"video":"videos"):(count==1?"vídeo":"vídeos"));
  }
  public object ConvertBack(object value,Type targetType,object parameter,System.Globalization.CultureInfo culture){throw new NotSupportedException();}
 }
 public sealed class DeletablePlaylistConverter:System.Windows.Data.IValueConverter {
  public object Convert(object value,Type targetType,object parameter,System.Globalization.CultureInfo culture){
   return AccountService.CanDeletePlaylist(value as string);
  }
  public object ConvertBack(object value,Type targetType,object parameter,System.Globalization.CultureInfo culture){
   throw new NotSupportedException();
  }
 }
 public partial class Shell {
  Action accountReload;
  void ShowHistory(){if(account.HasSession||advancedAccount!=null&&advancedAccount.HasSession)InternalLibrary("FEhistory","Histórico");else LocalList(false);}
  void AlignLocalHistoryClear(bool local){
   var clear=E<Button>("ClearButton");
   var tabs=E<WrapPanel>("HistorySwitcher");
   var cards=E<ItemsControl>("Cards");
   Panel target=local?tabs:cards.Parent as Panel;
   if(target==null||clear.Parent==target)return;
   var previous=clear.Parent as Panel;
   if(previous!=null)previous.Children.Remove(clear);
   if(local)target.Children.Insert(target.Children.IndexOf(E<Button>("LocalHistoryTab"))+1,clear);
   else target.Children.Insert(target.Children.IndexOf(cards),clear);
   clear.Margin=local?new Thickness(12,0,0,0):new Thickness(0,0,0,14);
  }
  void UpdateHistorySwitcher(){AlignLocalHistoryClear(section=="history");bool remote=section=="internal"&&internalId=="FEhistory",local=section=="history";E<FrameworkElement>("HistorySwitcher").Visibility=remote||local?Visibility.Visible:Visibility.Collapsed;PaintAccountHistoryActions();E<Button>("RemoteHistoryTab").SetResourceReference(Control.BackgroundProperty,remote?"Hover":"Surface");E<Button>("LocalHistoryTab").SetResourceReference(Control.BackgroundProperty,local?"Hover":"Surface");if(!remote)E<Button>("ResumeHistoryButton").Visibility=Visibility.Collapsed;}

  void WireAccountNavigation(){Click("ClearAccountPlaylistsButton",ClearAccountPlaylists);E<ItemsControl>("AccountPlaylists").Resources["PlaylistAccount"]=account;Click("RemoteHistoryTab",()=>InternalLibrary("FEhistory","Histórico"));Click("LocalHistoryTab",()=>LocalList(false));Click("ResumeHistoryButton",HistoryPageControl);Click("HomeHistoryButton",OpenHistoryControls);advancedAccount=account;backend.PlaybackTokenProvider=()=>advancedAccount.GetPlaybackAccessTokenAsync();if(downloadBackend!=null)downloadBackend.PlaybackTokenProvider=()=>advancedAccount.GetPlaybackAccessTokenAsync();
   Click("AccountRefreshButton",()=>{if(accountReload!=null)accountReload();});
   Click("AccountHistoryButton",ShowHistory);
   Click("AccountLaterButton",()=>InternalLibrary("VLWL","Assistir mais tarde"));
   Click("LocalHistoryButton",()=>LocalList(false));Click("LocalLaterButton",ShowDownloads);
   E<ItemsControl>("AccountChannels").AddHandler(Button.ClickEvent,new RoutedEventHandler((s,e)=>{var b=FindButton(e.OriginalSource as DependencyObject);if(b!=null&&b.Tag is AccountSubscription)Channel((AccountSubscription)b.Tag);}));
  }
  int BeginAccount(string title,string selection,Action reload){
   E<Button>("ClearAccountPlaylistsButton").Visibility=Visibility.Collapsed;++ownerViewRevision;SetOwnVideoClearControls(false,false);LeaveChannelLayout();ResetSubscriptionsView();backend.CancelPending();int stamp=++generation;section="account";prefs.LastAccountTitle=title;RememberLastSection();accountReload=reload;Selected(selection);Switch("Account");
   E<TextBlock>("AccountHeading").Text=title;E<TextBlock>("AccountStatus").Text="Carregando…";
   E<ItemsControl>("AccountItems").ItemsSource=null;E<ItemsControl>("AccountChannels").ItemsSource=null;E<ItemsControl>("AccountPlaylists").ItemsSource=null;E<ItemsControl>("AccountPlaylists").Tag=null;
   E<FrameworkElement>("ChannelHero").Visibility=Visibility.Collapsed;E<TextBlock>("SubscriptionFeedHeading").Visibility=Visibility.Collapsed;Status("");ResizeCards();return stamp;
  }
  void AccountError(int stamp,Exception error){if(stamp==generation){E<TextBlock>("AccountStatus").Text="Não foi possível carregar esta seção. Tente novamente.";Status("");}}
  async void ShowAccount(){
   if(!account.HasSession){OfferStartupLogin();return;}int stamp=BeginAccount("Você","YouButton",ShowAccount);E<FrameworkElement>("AccountTabs").Visibility=Visibility.Visible;
   try{var lists=await account.GetPlaylistsAsync();if(stamp!=generation)return;E<ItemsControl>("AccountPlaylists").ItemsSource=lists;
    var liked=await account.GetLikedVideosAsync();if(stamp!=generation)return;E<ItemsControl>("AccountItems").ItemsSource=liked.Take(24).ToList();
    E<TextBlock>("AccountStatus").Text=account.DisplayName+" • "+lists.Count+" playlists • "+liked.Count+" vídeos com Gostei";
   }catch(Exception ex){AccountError(stamp,ex);}
  }
  async void Subscriptions(){
   if(!account.HasSession){OfferStartupLogin();return;}int stamp=BeginAccount("Inscrições","SubscriptionsButton",Subscriptions);
   try{var channels=await SubscribedChannels();if(stamp!=generation)return;subscriptionsHeading.Visibility=Visibility.Visible;
    E<TextBlock>("AccountStatus").Text=channels.Count+" canais • carregando vídeos recentes…";
    var videos=await account.GetSubscriptionVideosAsync(channels);try{await account.EnrichFeedAsync(videos,channels);}catch{ /* Optional metadata must not hide the feed. */ }if(stamp!=generation)return;
    subscriptionsFeed=videos;E<ItemsControl>("AccountItems").ItemsSource=videos;E<TextBlock>("SubscriptionFeedHeading").Visibility=Visibility.Collapsed;
    E<TextBlock>("AccountStatus").Text=channels.Count+" canais • "+account.LastNotice;
   }catch(Exception ex){AccountError(stamp,ex);}
  }
  async void Playlist(AccountPlaylist playlist){
   if(!account.HasSession){OfferStartupLogin();return;}int stamp=BeginAccount(playlist.Title,"MyPlaylistsButton",()=>Playlist(playlist));
   try{var videos=await account.GetPlaylistVideosAsync(playlist.Id);if(stamp!=generation)return;foreach(var entry in videos)entry.RemovalKind="playlist";E<ItemsControl>("AccountItems").ItemsSource=videos;
    E<TextBlock>("AccountStatus").Text=videos.Count+" vídeos • "+playlist.Channel+" "+account.LastNotice;
   }catch(Exception ex){AccountError(stamp,ex);}
  }
  async void LikedVideos(){if(advancedAccount!=null&&advancedAccount.HasSession){InternalLibrary("VLLL","Vídeos com Gostei");return;}
   if(!account.HasSession){OfferStartupLogin();return;}int stamp=BeginAccount("Vídeos com Gostei","LikesButton",LikedVideos);
   try{var videos=await account.GetLikedVideosAsync();if(stamp!=generation)return;foreach(var entry in videos)entry.RemovalKind="liked";E<ItemsControl>("AccountItems").ItemsSource=videos;E<TextBlock>("AccountStatus").Text=videos.Count+" vídeos da sua conta "+account.LastNotice;
   }catch(Exception ex){AccountError(stamp,ex);}
  }
  async void Playlists(){
   if(!account.HasSession){OfferStartupLogin();return;}
   int stamp=BeginAccount("Playlists","MyPlaylistsButton",Playlists);
   try{
    var lists=await account.GetPlaylistsAsync();
    if(stamp!=generation)return;
    var control=E<ItemsControl>("AccountPlaylists");
    control.Tag="delete-own-playlists";
    control.ItemsSource=lists;
    PaintPlaylistCount(lists.Count);
   }catch(Exception ex){AccountError(stamp,ex);}
  }
  bool deletingPlaylist;
  void PaintPlaylistCount(int count){
   RefreshPlaylistClear();
   E<TextBlock>("AccountStatus").Text=count+" "+(count==1?OwnVideoText("playlist da sua conta","playlist in your account","playlist de tu cuenta"):OwnVideoText("playlists da sua conta","playlists in your account","playlists de tu cuenta"))+" "+account.LastNotice;
  }
  string PlaylistClearLabel(){return OwnVideoText("Limpar playlists","Clear playlists","Eliminar playlists");}
  List<AccountPlaylist> ClearablePlaylists(){
   var control=E<ItemsControl>("AccountPlaylists");
   if(!Equals(control.Tag,"delete-own-playlists")||!account.HasSession||section!="account")return new List<AccountPlaylist>();
   return control.Items.OfType<AccountPlaylist>().Where(p=>AccountService.CanDeletePlaylist(p.Id)).GroupBy(p=>p.Id).Select(g=>g.First()).ToList();
  }
  void RefreshPlaylistClear(){
   var button=E<Button>("ClearAccountPlaylistsButton");
   button.Content=PlaylistClearLabel();
   button.Visibility=ClearablePlaylists().Count>0?Visibility.Visible:Visibility.Collapsed;
   button.IsEnabled=!deletingPlaylist;
  }
  void ClearAccountPlaylists(){DeletePlaylistSelection(ClearablePlaylists(),true);}
  void DeletePlaylistCard(AccountPlaylist playlist){DeletePlaylistSelection(new List<AccountPlaylist>{playlist},false);}
  async void DeletePlaylistSelection(List<AccountPlaylist> selected,bool bulk){
   if(deletingPlaylist||selected.Count==0)return;
   var available=new HashSet<AccountPlaylist>(ClearablePlaylists());
   if(!selected.All(available.Contains))return;
   var control=E<ItemsControl>("AccountPlaylists");
   int stamp=generation,profile=profileStamp;
   var source=control.ItemsSource;
   var service=account;
   Func<bool> samePage=()=>stamp==generation&&profile==profileStamp&&account==service&&service.HasSession&&
     section=="account"&&Equals(control.Tag,"delete-own-playlists")&&control.ItemsSource==source;
   deletingPlaylist=true;
   RefreshPlaylistClear();
   var removed=new HashSet<string>();
   try{
    string title=selected.Count==1?selected[0].Title:selected.Count+" "+OwnVideoText("playlists desta página","playlists on this page","playlists de esta página");
    if(!await ConfirmDeletePlaylist(title,bulk,selected.Count)||!samePage())return;
    var owner=await service.OwnChannelIdAsync();
    if(!samePage()||String.IsNullOrEmpty(owner)||!await AuthorizeActions()||!samePage())return;
    foreach(var list in selected){
     if(!samePage()||!control.Items.Contains(list))break;
     await actions.DeleteOwnedPlaylistAsync(list.Id,owner);
     removed.Add(list.Id);
     if(profile!=profileStamp||account!=service)break;
     service.InvalidatePlaylist(list.Id);
    }
   }catch(Exception ex){
    if(profile==profileStamp)Toast((bulk?removed.Count+" / "+selected.Count+" — ":"")+CleanError(ex));
   }finally{
    deletingPlaylist=false;
    if(removed.Count>0&&profile==profileStamp&&account==service){
     if(samePage()){
      var remaining=control.Items.OfType<AccountPlaylist>().Where(item=>!removed.Contains(item.Id)).ToList();
      control.ItemsSource=remaining;
      PaintPlaylistCount(remaining.Count);
     }
     ResetPlayerLists();PaintPlayerFavorite();ReadPlayerLists();
    }
    RefreshPlaylistClear();
   }
  }
  Task<bool> ConfirmDeletePlaylist(string title,bool bulk,int count){
   var done=new TaskCompletionSource<bool>();
   string heading=bulk?PlaylistClearLabel():OwnVideoText("Excluir playlist","Delete playlist","Eliminar playlist");
   var dialog=new Window{Title=heading,Width=500};
   var panel=new StackPanel{Margin=new Thickness(24,0,24,24)};
   panel.Children.Add(new TextBlock{Text=heading,FontSize=22,FontWeight=FontWeights.SemiBold});
   var name=new TextBlock{Text=title,TextWrapping=TextWrapping.Wrap,FontWeight=FontWeights.SemiBold,Margin=new Thickness(0,18,0,12)};
   Localization.PreserveUserContent(name);
   panel.Children.Add(name);
   panel.Children.Add(new TextBlock{TextWrapping=TextWrapping.Wrap,Text=bulk&&count>1?OwnVideoText(
    "Estas playlists serão excluídas permanentemente da sua conta. Os vídeos continuarão nos canais de origem.",
    "These playlists will be permanently deleted from your account. The videos will remain on their original channels.",
    "Estas playlists se eliminarán permanentemente de tu cuenta. Los videos seguirán en sus canales originales."):OwnVideoText(
    "A playlist será excluída permanentemente da sua conta. Os vídeos continuarão nos canais de origem.",
    "The playlist will be permanently removed from your account. The videos will remain on their original channels.",
    "La playlist se eliminará permanentemente de tu cuenta. Los videos seguirán en sus canales originales.")});
   var row=new StackPanel{Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Right,Margin=new Thickness(0,20,0,0)};
   var cancel=new Button{Content=Localization.Translate("Cancelar",prefs.InterfaceLanguage),Margin=new Thickness(0,0,8,0)};
   var remove=new Button{Content=heading};
   remove.MouseEnter+=(s,e)=>remove.Foreground=System.Windows.Media.Brushes.Crimson;
   remove.MouseLeave+=(s,e)=>remove.SetResourceReference(Control.ForegroundProperty,"Fg");
   row.Children.Add(cancel);row.Children.Add(remove);panel.Children.Add(row);dialog.Content=panel;
   cancel.Click+=(s,e)=>dialog.Close();
   remove.Click+=(s,e)=>{done.TrySetResult(true);dialog.Close();};
   dialog.Closed+=(s,e)=>done.TrySetResult(false);
   InAppPanels.Show(window,dialog);
   return done.Task;
  }
  async void OwnVideos(){
   if(!account.HasSession){OfferStartupLogin();return;}int stamp=BeginAccount("Seus vídeos","MyVideosButton",OwnVideos);
   try{var videos=await account.GetOwnVideosAsync();if(stamp!=generation)return;videos=videos.Where(v=>prefs.DeletedOwnVideos==null||!prefs.DeletedOwnVideos.Contains(v.Id)).ToList();foreach(var entry in videos)entry.RemovalKind="ownvideo";E<ItemsControl>("AccountItems").ItemsSource=videos;SetOwnVideoClearControls(true,false);E<TextBlock>("AccountStatus").Text=videos.Count==0?"Seu canal não possui vídeos disponíveis.":videos.Count+" vídeos enviados pela sua conta "+account.LastNotice;
   }catch(Exception ex){AccountError(stamp,ex);}
  }
 }
}
