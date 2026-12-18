using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace YouTubeClient {
 public sealed partial class AccountService {
  // Session-scoped, shared by cards and the player. Never persist private playlist contents.
  sealed class PlaylistPage {
   public Dictionary<string,string> Videos=new Dictionary<string,string>(StringComparer.Ordinal);
   public readonly Dictionary<string,string> EntryIds=new Dictionary<string,string>(StringComparer.Ordinal);
   public bool More;
  }
  sealed class PlaylistRead<T> {
   public Task<T> Value;
   public DateTime Until=DateTime.UtcNow.AddMinutes(2);
  }
  readonly SemaphoreSlim playlistGate=new SemaphoreSlim(3);
  readonly Dictionary<string,PlaylistRead<PlaylistPage>> playlistPages=new Dictionary<string,PlaylistRead<PlaylistPage>>();
  PlaylistRead<List<AccountPlaylist>> playlistDirectory;
  int playlistRevision=-1;
  void EnsurePlaylistSession(){
   if(playlistRevision!=revision||!HasSession){
    playlistPages.Clear();playlistDirectory=null;playlistRevision=revision;
   }
  }
  internal void InvalidatePlaylist(string id){
   playlistDirectory=null;
   foreach(var key in playlistPages.Keys.Where(k=>k.StartsWith(id+"|",StringComparison.Ordinal)).ToArray())playlistPages.Remove(key);
  }
  internal Task<List<AccountPlaylist>> PlayerPlaylists(){
   EnsurePlaylistSession();
   if(playlistDirectory==null||playlistDirectory.Until<=DateTime.UtcNow||playlistDirectory.Value.IsFaulted||playlistDirectory.Value.IsCanceled)
    playlistDirectory=new PlaylistRead<List<AccountPlaylist>>{Value=ReadPlayerDirectory(revision)};
   return playlistDirectory.Value;
  }
  // Search the account directory, including subsequent pages, without downloading artwork.
  async Task<List<AccountPlaylist>> ReadPlayerDirectory(int stamp){
   var lists=new List<AccountPlaylist>();
   var ids=new HashSet<string>(StringComparer.Ordinal);
   var pages=new HashSet<string>(StringComparer.Ordinal);
   string next=null;
   do{
    CheckRevision(stamp);
    var data=await GetJsonAsync("playlists?part=snippet,contentDetails&mine=true&maxResults=50"
     +"&fields=nextPageToken,items(id,snippet/title,contentDetails/itemCount)"+Page(next));
    CheckRevision(stamp);
    foreach(var item in Items(data).OfType<Dictionary<string,object>>()){
     var id=Text(item,"id");
     if(String.IsNullOrWhiteSpace(id)||!ids.Add(id))continue;
     lists.Add(new AccountPlaylist{Id=id,Title=Text(Object(item,"snippet"),"title"),
      ItemCount=(int)Number(Object(item,"contentDetails"),"itemCount",0)});
    }
    next=Text(data,"nextPageToken");
   }while(!String.IsNullOrEmpty(next)&&pages.Add(next));
   return lists;
  }
  async Task<PlaylistPage> LoadPlaylistPage(string playlist,string video,int stamp){
   await playlistGate.WaitAsync();
   try{
    CheckRevision(stamp);
    string query="playlistItems?part=id,snippet,contentDetails&playlistId="+Uri.EscapeDataString(playlist)
      +"&fields=nextPageToken,items(id,contentDetails/videoId,snippet(thumbnails,resourceId/videoId))"
      +(video==null?"&maxResults=50":"&maxResults=1&videoId="+Uri.EscapeDataString(video));
    var data=await GetJsonAsync(query);
    CheckRevision(stamp);
    var result=new PlaylistPage{More=!String.IsNullOrEmpty(Text(data,"nextPageToken"))};
    foreach(var item in Items(data).OfType<Dictionary<string,object>>()){
     var snippet=Object(item,"snippet");
     string id=Text(Object(item,"contentDetails"),"videoId");
     if(!NativeBackend.IsVideoId(id))id=Text(Object(snippet,"resourceId"),"videoId");
     if(!NativeBackend.IsVideoId(id))continue;
     result.Videos[id]=Thumbnail(snippet);
     result.EntryIds[id]=Text(item,"id");
    }
    return result;
   }finally{playlistGate.Release();}
  }
  Task<PlaylistPage> PlaylistPageFor(string id,string video=null){
   EnsurePlaylistSession();
   string key=id+"|"+video;
   PlaylistRead<PlaylistPage> read;
   if(!playlistPages.TryGetValue(key,out read)||read.Until<=DateTime.UtcNow||read.Value.IsFaulted||read.Value.IsCanceled){
    if(playlistPages.Count>600)foreach(var k in playlistPages.Where(p=>p.Value.Until<=DateTime.UtcNow).Select(p=>p.Key).ToArray())playlistPages.Remove(k);
    read=new PlaylistRead<PlaylistPage>{Value=LoadPlaylistPage(id,video,revision)};
    playlistPages[key]=read;
   }
   return read.Value;
  }
  internal async Task<string> PlayerPlaylistEntry(string playlist,string video){
   var page=await LoadPlaylistPage(playlist,video,revision);
   string entryId;
   if(!page.EntryIds.TryGetValue(video,out entryId))return null;
   if(String.IsNullOrWhiteSpace(entryId))throw new InvalidOperationException("Não foi possível identificar o item da playlist.");
   return entryId;
  }
  internal async Task<bool> PlaylistContains(string id,string video,bool fresh=false){
   if(fresh)return (await LoadPlaylistPage(id,video,revision)).Videos.ContainsKey(video);
   var page=await PlaylistPageFor(id);
   return page.Videos.ContainsKey(video)||(page.More&&(await PlaylistPageFor(id,video)).Videos.ContainsKey(video));
  }
  static async Task<BitmapSource> TryPlaylistFrame(string url){
   if(!NativeBackend.IsThumbnailUrl(url)||url.IndexOf("/no_thumbnail",StringComparison.OrdinalIgnoreCase)>=0)return null;
   var source=UploadPosterCache.Read(url)??await ImageAssets.Load(url);
   return source!=null&&source.PixelWidth>=100&&source.PixelHeight>=60?source:null;
  }
  internal async Task<BitmapSource> PlaylistFrame(AccountPlaylist list,Func<bool> active){
   // A valid hostname can still serve a placeholder, an expired link or an undecodable image.
   if(list.ItemCount==0)return await TryPlaylistFrame(list.Thumbnail);
   if(NativeBackend.IsThumbnailUrl(list.Thumbnail)&&new Uri(list.Thumbnail).AbsolutePath.Contains("/vi/")){
    var direct=await TryPlaylistFrame(list.Thumbnail);
    if(direct!=null)return direct;
   }
   if(!active())return null;
   PlaylistPage page=null;
   try{page=await PlaylistPageFor(list.Id);}catch{ /* still try the supplied cover */ }
   if(page!=null)foreach(var pair in page.Videos.OrderByDescending(p=>NativeBackend.IsThumbnailUrl(p.Value)).Take(5)){
    string root="https://i.ytimg.com/vi/"+pair.Key+"/";
    foreach(var url in new[]{pair.Value,root+"hqdefault.jpg",root+"mqdefault.jpg"}.Distinct()){
     if(!active())return null;
     var image=await TryPlaylistFrame(url);
     if(image!=null)return image;
    }
   }
   return active()?await TryPlaylistFrame(list.Thumbnail):null;
  }
 }
 public sealed class PlaylistImage:Image {
  int request;
  public PlaylistImage(){
   Loaded+=(s,e)=>RefreshFrame();
   Unloaded+=(s,e)=>++request;
   DataContextChanged+=(s,e)=>{Source=null;if(IsLoaded)RefreshFrame();};
  }
  async void RefreshFrame(){
   int stamp=++request;
   var list=DataContext as AccountPlaylist;
   var service=TryFindResource("PlaylistAccount") as AccountService;
   if(list==null||service==null||!service.HasSession)return;
   Func<bool> active=()=>stamp==request&&IsLoaded&&service.HasSession&&ReferenceEquals(DataContext,list);
   try{
    var frame=await service.PlaylistFrame(list,active);
    if(active())Source=frame;
   }catch{ /* Keep the neutral playlist glyph when the account or image is unavailable. */ }
  }
 }
 public partial class Shell {
  readonly HashSet<string> playerPlaylistIds=new HashSet<string>(StringComparer.Ordinal);
  int playerListProfile=-1,playerListRequest;
  string playerListVideo;
  DateTime playerListChecked;
  bool PlayerVideoMatches(string video,int profile){
   return current!=null&&current.Id==video&&account.HasSession&&profileStamp==profile;
  }
  void PaintPlayerFavorite(){
   var button=E<Button>("FavoriteButton");
   if(button==null||current==null)return;
   bool local=prefs.Favorites.Any(v=>String.Equals((v.Id??"").Trim(),(current.Id??"").Trim(),StringComparison.Ordinal));
   bool later=watchLaterAccount==HistoryAccount&&watchLaterKnown.Contains(current.Id);
   bool listed=playerListProfile==profileStamp&&current.Id==playerListVideo&&account.HasSession&&playerPlaylistIds.Count>0;
   bool inPlaylist=later||listed;
   string text=local?"Favoritado":inPlaylist?OwnVideoText("Em playlist","In playlist","En playlist"):"Favoritar";
   SetActionLabel(button,Localization.Translate(text,prefs.InterfaceLanguage),local||!inPlaylist?0xe838:0xe065);
   button.SetResourceReference(Control.BackgroundProperty,local||inPlaylist?"Hover":"Surface");
   if(local||inPlaylist)button.Foreground=ChapterPurple;
   else button.SetResourceReference(Control.ForegroundProperty,"Fg");
  }
  void ResetPlayerLists(){
   ++playerListRequest;
   playerPlaylistIds.Clear();
   playerListVideo=current==null?null:current.Id;playerListProfile=profileStamp;
   playerListChecked=DateTime.MinValue;
  }
  async void ReadPlayerLists(){
   if(!account.HasSession||current==null||!NativeBackend.IsVideoId(current.Id)||DateTime.UtcNow-playerListChecked<TimeSpan.FromMinutes(2))return;
   string video=current.Id;int profile=profileStamp,request=++playerListRequest;
   playerListChecked=DateTime.UtcNow;
   try{
    var lists=await account.PlayerPlaylists();
    // Stop on a positive match. The submenu checks individual rows on demand.
    bool complete=true;
    foreach(var list in lists.OrderByDescending(p=>playerPlaylistIds.Contains(p.Id))){
     if(request!=playerListRequest||!PlayerVideoMatches(video,profile))return;
     if(list.ItemCount==0||String.IsNullOrWhiteSpace(list.Id))continue;
     bool listed;
     try{listed=await account.PlaylistContains(list.Id,video);}
     catch(InvalidOperationException ex){
      if(ex.Message!="Este conteúdo não está disponível.")throw;
      complete=false;continue;
     }
     if(request!=playerListRequest||!PlayerVideoMatches(video,profile))return;
     if(listed){playerPlaylistIds.Add(list.Id);PaintPlayerFavorite();return;}
    }
    if(complete&&request==playerListRequest&&PlayerVideoMatches(video,profile)){playerPlaylistIds.Clear();PaintPlayerFavorite();}
   }catch{if(request==playerListRequest)playerListChecked=DateTime.UtcNow.AddSeconds(-100);}
  }
  void VerifyCreatedPrivacy(AccountPlaylist list,string requested){
   if(list.Privacy==requested)return;
   var value=Array.IndexOf(new[]{"private","unlisted","public"},list.Privacy);
   Toast(value<0?OwnVideoText("Playlist criada. O YouTube não confirmou a visibilidade.","Playlist created. YouTube did not confirm visibility.","Playlist creada. YouTube no confirmó la visibilidad."):
    OwnVideoText("Visibilidade aplicada pelo YouTube","Visibility set by YouTube","Visibilidad aplicada por YouTube")+" · "+
    Localization.Translate(new[]{"Privada","Não listada","Pública"}[value],prefs.InterfaceLanguage));
  }
  async void ChangePlayerPlaylist(AccountPlaylist list,string video,int profile,MenuItem row,Action highlight){
   if(actionBusy||!PlayerVideoMatches(video,profile))return;
   bool remove=row.IsChecked;
   actionBusy=true;
   try{
    if(!await AuthorizeActions()||!PlayerVideoMatches(video,profile))return;
    // A stale check must never invert the user's intent or delete the video itself.
    string entry=await account.PlayerPlaylistEntry(list.Id,video);
    if(!PlayerVideoMatches(video,profile))return;
    if(remove){
     if(entry!=null)await actions.RemovePlaylistEntryAsync(entry);
     account.InvalidatePlaylist(list.Id);
    }else if(entry==null)await actions.AddUploadedVideoToPlaylistAsync(list.Id,video);
    if(!PlayerVideoMatches(video,profile))return;
    if(profile!=playerListProfile||video!=playerListVideo)ResetPlayerLists();
    ++playerListRequest;
    if(remove)playerPlaylistIds.Remove(list.Id);
    else playerPlaylistIds.Add(list.Id);
    playerListChecked=DateTime.UtcNow;
    row.IsChecked=!remove;
    highlight();AnimateFavoriteSelection(row);
    PaintPlayerFavorite();
   }catch(Exception ex){
    if(profile==profileStamp)Toast(CleanError(ex));
   }finally{actionBusy=false;}
  }

  // Both the plus and the check use the same fixed column, with no font baseline offset.
  const string playlistRowXaml=@"<ControlTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'
    xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' TargetType='MenuItem'>
   <Border x:Name='Body' CornerRadius='8' Background='Transparent' Padding='12,0,14,0' MinHeight='40'>
    <Grid>
     <Grid.Resources>
      <Style TargetType='Button'>
       <Setter Property='Height' Value='26'/><Setter Property='FontSize' Value='12'/>
       <Setter Property='MinWidth' Value='26'/><Setter Property='Foreground' Value='{DynamicResource MenuFg}'/>
       <Setter Property='Cursor' Value='Hand'/><Setter Property='Background' Value='{DynamicResource MenuHover}'/>
       <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='Button'>
        <Border x:Name='Frame' Background='{TemplateBinding Background}' CornerRadius='13' Padding='6,0'>
         <ContentPresenter HorizontalAlignment='Center' VerticalAlignment='Center'/>
        </Border>
        <ControlTemplate.Triggers><Trigger Property='IsMouseOver' Value='True'><Setter TargetName='Frame' Property='Background' Value='#38D38BFF'/></Trigger></ControlTemplate.Triggers>
       </ControlTemplate></Setter.Value></Setter>
      </Style>
     </Grid.Resources>
    <Grid x:Name='Normal'>
     <Grid.ColumnDefinitions><ColumnDefinition Width='20'/><ColumnDefinition Width='*'/><ColumnDefinition Width='Auto'/></Grid.ColumnDefinitions>
     <ContentPresenter ContentSource='Icon' HorizontalAlignment='Center' VerticalAlignment='Center'/>
     <Path x:Name='Tick' Visibility='Collapsed' Stroke='{DynamicResource PlaylistPurple}' StrokeThickness='2.2'
       StrokeStartLineCap='Round' StrokeEndLineCap='Round' StrokeLineJoin='Round'
       Data='M1,6 L5.5,10.5 L15,1' HorizontalAlignment='Center' VerticalAlignment='Center'/>
     <ContentPresenter Grid.Column='1' ContentSource='Header' Margin='10,0,0,0' VerticalAlignment='Center'/>
     <Button x:Name='DeleteList' Grid.Column='2' Visibility='Collapsed' Background='Transparent'>
      <Path Data='M0,0 L10,10 M10,0 L0,10' Stroke='{DynamicResource MenuFg}' StrokeThickness='1.6' StrokeStartLineCap='Round' StrokeEndLineCap='Round'/>
     </Button>
    </Grid>
    <StackPanel x:Name='ConfirmPanel' Visibility='Collapsed' Margin='0,5'>
     <TextBlock x:Name='Prompt' FontSize='12' Foreground='{DynamicResource MenuFg}' TextTrimming='CharacterEllipsis'/>
     <StackPanel Orientation='Horizontal' HorizontalAlignment='Right' Margin='0,5,0,0'>
      <Button x:Name='KeepList' MinWidth='78'/>
      <Button x:Name='EraseList' Margin='5,0,0,0' Background='#AE2140' Foreground='White' MinWidth='74'/>
     </StackPanel>
    </StackPanel>
    </Grid>
   </Border>
   <ControlTemplate.Triggers>
    <Trigger Property='IsChecked' Value='True'>
     <Setter TargetName='Tick' Property='Visibility' Value='Visible'/>
     <Setter Property='Foreground' Value='{DynamicResource PlaylistPurple}'/>
    </Trigger>
    <Trigger Property='IsHighlighted' Value='True'><Setter TargetName='Body' Property='Background' Value='{DynamicResource MenuHover}'/></Trigger>
    <Trigger Property='IsEnabled' Value='False'><Setter TargetName='Body' Property='Opacity' Value='0.55'/></Trigger>
   </ControlTemplate.Triggers>
  </ControlTemplate>";
  const int VisiblePlaylistRows=5;
  const string playlistToolsXaml=@"<DockPanel Width='268' LastChildFill='True'>
   <StackPanel DockPanel.Dock='Top'>
    <StackPanel.Resources>
      <ControlTemplate x:Key='FixedAction' TargetType='Button'>
       <Border x:Name='Box' CornerRadius='8' Background='Transparent' Padding='12,0,14,0'>
        <Grid><Grid.ColumnDefinitions><ColumnDefinition Width='20'/><ColumnDefinition Width='*'/></Grid.ColumnDefinitions>
         <ContentPresenter Content='{TemplateBinding Tag}' HorizontalAlignment='Center' VerticalAlignment='Center'/>
         <ContentPresenter Grid.Column='1' Margin='10,0,0,0' VerticalAlignment='Center'/>
        </Grid>
       </Border>
       <ControlTemplate.Triggers>
        <Trigger Property='IsMouseOver' Value='True'><Setter TargetName='Box' Property='Background' Value='{DynamicResource MenuHover}'/></Trigger>
        <Trigger Property='IsKeyboardFocused' Value='True'><Setter TargetName='Box' Property='Background' Value='{DynamicResource MenuHover}'/></Trigger>
       </ControlTemplate.Triggers>
      </ControlTemplate>
      <ControlTemplate x:Key='MiniButton' TargetType='Button'>
       <Border x:Name='Frame' CornerRadius='15' Background='{TemplateBinding Background}'>
        <ContentPresenter HorizontalAlignment='Center' VerticalAlignment='Center'/>
       </Border>
       <ControlTemplate.Triggers>
        <Trigger Property='IsMouseOver' Value='True'><Setter TargetName='Frame' Property='Opacity' Value='0.78'/></Trigger>
        <Trigger Property='IsEnabled' Value='False'><Setter TargetName='Frame' Property='Opacity' Value='0.4'/></Trigger>
       </ControlTemplate.Triggers>
      </ControlTemplate>
      <Style x:Key='PrivacyChoice' TargetType='RadioButton'>
       <Setter Property='Foreground' Value='{DynamicResource MenuFg}'/>
       <Setter Property='FontSize' Value='12'/>
       <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='RadioButton'>
        <Border x:Name='Choice' CornerRadius='12' Padding='8,5' Background='Transparent'>
         <ContentPresenter HorizontalAlignment='Center' VerticalAlignment='Center'/>
        </Border>
        <ControlTemplate.Triggers>
         <Trigger Property='IsMouseOver' Value='True'><Setter TargetName='Choice' Property='Background' Value='{DynamicResource MenuHover}'/></Trigger>
         <Trigger Property='IsChecked' Value='True'><Setter TargetName='Choice' Property='Background' Value='{DynamicResource PlaylistPurple}'/><Setter Property='Foreground' Value='White'/></Trigger>
        </ControlTemplate.Triggers>
       </ControlTemplate></Setter.Value></Setter>
      </Style>
    </StackPanel.Resources>
    <Button x:Name='CreateList' Height='40' Template='{StaticResource FixedAction}' Foreground='{DynamicResource MenuFg}' FocusVisualStyle='{x:Null}'>
     <Button.Tag>
         <Path Stroke='{DynamicResource MenuFg}' Data='M1,8 H15 M8,1 V15' StrokeThickness='2' StrokeStartLineCap='Round' StrokeEndLineCap='Round' HorizontalAlignment='Center' VerticalAlignment='Center'/>
     </Button.Tag>
    </Button>
    <StackPanel x:Name='InlineCreate' Visibility='Collapsed' Margin='5,3,5,3'>
     <DockPanel>
      <Button DockPanel.Dock='Right' x:Name='ConfirmCreate' Width='30' Height='30' Margin='4,0,0,0' IsEnabled='False' Background='{DynamicResource PlaylistPurple}' Template='{StaticResource MiniButton}'>
       <Path Data='M1,6 L5,10 L14,1' Stroke='White' StrokeThickness='2' StrokeLineJoin='Round' StrokeStartLineCap='Round' StrokeEndLineCap='Round'/>
      </Button>
      <Button DockPanel.Dock='Right' x:Name='CancelCreate' Width='30' Height='30' Margin='4,0,0,0' Background='{DynamicResource MenuHover}' Template='{StaticResource MiniButton}'>
       <Path Data='M1,1 L11,11 M1,11 L11,1' Stroke='{DynamicResource MenuFg}' StrokeThickness='1.7' StrokeStartLineCap='Round' StrokeEndLineCap='Round'/>
      </Button>
      <Border CornerRadius='15' Height='32' BorderBrush='{DynamicResource PlaylistPurple}' BorderThickness='1' Background='{DynamicResource MenuHover}'>
       <Grid Margin='10,0'>
        <TextBlock x:Name='NewTitleHint' FontFamily='Segoe UI' FontWeight='Normal' Padding='0' FontSize='13' Foreground='{DynamicResource PlaylistMuted}' VerticalAlignment='Center' IsHitTestVisible='False'/>
        <TextBox x:Name='NewTitle' Style='{x:Null}' BorderThickness='0' MinHeight='0' Padding='0' VerticalContentAlignment='Center' FontFamily='Segoe UI' FocusVisualStyle='{x:Null}' MaxLength='150' FontSize='13' Foreground='{DynamicResource MenuFg}' Background='Transparent' CaretBrush='{DynamicResource MenuFg}' SelectionBrush='{DynamicResource PlaylistPurple}'>
         <TextBox.Template><ControlTemplate TargetType='TextBox'><Border Background='Transparent'><ScrollViewer x:Name='PART_ContentHost' Padding='0' Margin='0' VerticalAlignment='Center' HorizontalScrollBarVisibility='Hidden' Focusable='False'/></Border></ControlTemplate></TextBox.Template>
        </TextBox>
       </Grid>
      </Border>
     </DockPanel>
     <StackPanel Orientation='Horizontal' HorizontalAlignment='Center' Margin='0,5,0,0'>
      <RadioButton x:Name='PrivateList' Style='{StaticResource PrivacyChoice}' IsChecked='True'/>
      <RadioButton x:Name='UnlistedList' Style='{StaticResource PrivacyChoice}' Margin='3,0'/>
      <RadioButton x:Name='PublicList' Style='{StaticResource PrivacyChoice}'/>
     </StackPanel>
     <TextBlock x:Name='CreateError' Visibility='Collapsed' FontSize='12' TextWrapping='Wrap' Margin='5,4,5,0' Foreground='{DynamicResource MenuFg}'/>
    </StackPanel>
    <Button x:Name='WatchLaterList' Height='40' Template='{StaticResource FixedAction}' Foreground='{DynamicResource MenuFg}' FocusVisualStyle='{x:Null}'/>
    <Border x:Name='SearchFrame' CornerRadius='16' Height='32' Margin='4,3,4,6' Visibility='Collapsed'
      Background='{DynamicResource MenuHover}' BorderBrush='{DynamicResource MenuLine}' BorderThickness='1'>
     <Grid Margin='10,0,9,0'>
      <Grid.ColumnDefinitions><ColumnDefinition Width='18'/><ColumnDefinition Width='*'/></Grid.ColumnDefinitions>
      <Path Stroke='{DynamicResource PlaylistMuted}' StrokeThickness='1.6' StrokeEndLineCap='Round'
       Data='M12,7 A5,5 0 1 1 2,7 A5,5 0 1 1 12,7 M10.5,10.5 L15,15' VerticalAlignment='Center' HorizontalAlignment='Center'/>
      <TextBlock x:Name='SearchHint' FontFamily='Segoe UI' FontWeight='Normal' Padding='0' Grid.Column='1' Margin='8,0,0,0' FontSize='13' Foreground='{DynamicResource PlaylistMuted}' IsHitTestVisible='False' VerticalAlignment='Center'/>
      <TextBox x:Name='PlaylistSearch' Style='{x:Null}' BorderThickness='0' MinHeight='0' Padding='0' VerticalContentAlignment='Center' FontFamily='Segoe UI' FocusVisualStyle='{x:Null}' Grid.Column='1' Margin='8,0,0,0' FontSize='13' MaxLength='150'
        Foreground='{DynamicResource MenuFg}' Background='Transparent'
        CaretBrush='{DynamicResource MenuFg}' SelectionBrush='{DynamicResource PlaylistPurple}'>
       <TextBox.Template><ControlTemplate TargetType='TextBox'><Border Background='Transparent'><ScrollViewer x:Name='PART_ContentHost' Padding='0' Margin='0' VerticalAlignment='Center' Focusable='False'/></Border></ControlTemplate></TextBox.Template>
      </TextBox>
     </Grid>
    </Border>
    <Border Height='1' Background='{DynamicResource MenuLine}' Margin='10,3,10,4'/>
   </StackPanel>
   <ScrollViewer x:Name='PlaylistScroll' MaxHeight='{DynamicResource MenuMaxHeight}' CanContentScroll='False' VerticalScrollBarVisibility='Auto' HorizontalScrollBarVisibility='Disabled' Focusable='False'>
    <ItemsPresenter KeyboardNavigation.DirectionalNavigation='Cycle'/>
   </ScrollViewer>
  </DockPanel>";
  Action AddPlaylistMenu(ContextMenu menu,string video,out Button watchLater){
   int profile=profileStamp;
   if(profile!=playerListProfile||video!=playerListVideo){ResetPlayerLists();ReadPlayerLists();}
   var heading=new TextBlock{Text=OwnVideoText("Adicionar a playlist","Add to playlist","Añadir a playlist")};
   var icon=new TextBlock{Text="\uE03B",FontFamily=Navigation.Icons,FontSize=21};
   var parent=new MenuItem{Header=heading,Icon=icon};
   var status=new MenuItem{IsEnabled=false,Header=OwnVideoText("Carregando…","Loading…","Cargando…")};
   parent.Items.Add(status);
   menu.Items.Add(parent);
   StyleMenu(menu);
   menu.Resources["PlaylistPurple"]=ChapterPurple;
   menu.Resources["PlaylistMuted"]=window.FindResource("Muted");
   menu.Resources["Line"]=window.FindResource("Line");
   var scrollType=typeof(System.Windows.Controls.Primitives.ScrollBar);
   menu.Resources[scrollType]=window.FindResource(scrollType);
   var rowTemplate=(ControlTemplate)System.Windows.Markup.XamlReader.Parse(playlistRowXaml);
   status.Template=rowTemplate;
   menu.Resources["MenuMaxHeight"]=VisiblePlaylistRows*40d;
   var popupXaml=menuTemplate.Replace("HorizontalOffset='7'","HorizontalOffset='-1'").Replace(menuListHost,playlistToolsXaml);
   parent.Template=(ControlTemplate)System.Windows.Markup.XamlReader.Parse(popupXaml);
   parent.ApplyTemplate();
   var create=(Button)parent.Template.FindName("CreateList",parent);
   watchLater=(Button)parent.Template.FindName("WatchLaterList",parent);
   watchLater.Tag=new TextBlock{Text="\uE924",FontFamily=Navigation.Icons,FontSize=21};
   var search=(TextBox)parent.Template.FindName("PlaylistSearch",parent);
   var searchFrame=(Border)parent.Template.FindName("SearchFrame",parent);
   var hint=(TextBlock)parent.Template.FindName("SearchHint",parent);
   var scroll=(ScrollViewer)parent.Template.FindName("PlaylistScroll",parent);
   create.Content=Localization.Translate("Criar playlist",prefs.InterfaceLanguage);
   hint.Text=OwnVideoText("Pesquisar playlists","Search playlists","Buscar playlists");
   System.Windows.Automation.AutomationProperties.SetName(search,hint.Text);
   search.GotKeyboardFocus+=(s,e)=>searchFrame.BorderBrush=ChapterPurple;
   search.LostKeyboardFocus+=(s,e)=>searchFrame.BorderBrush=menu.BorderBrush;
   search.PreviewKeyDown+=(s,e)=>{
    if(e.Key==System.Windows.Input.Key.Escape&&search.Text.Length>0){search.Clear();e.Handled=true;}
    else if(e.Key==System.Windows.Input.Key.Down){
     var first=parent.Items.OfType<MenuItem>().FirstOrDefault(item=>item.IsEnabled&&item.Visibility==Visibility.Visible);
     if(first!=null){first.Focus();e.Handled=true;}
    }
   };
   Action highlight=()=>{
    bool later=watchLaterAccount==HistoryAccount&&watchLaterKnown.Contains(video);
    heading.Foreground=icon.Foreground=later||playerPlaylistIds.Count>0?ChapterPurple:menu.Foreground;
   };
   highlight();
   var titles=new Dictionary<MenuItem,string>();
   var rows=new Dictionary<string,MenuItem>();
   Action dismissDelete=()=>{};
   Action filter=null;MenuItem pendingDelete=null;
   parent.SubmenuClosed+=(s,e)=>dismissDelete();
   parent.PreviewKeyDown+=(s,e)=>{if(e.Key==System.Windows.Input.Key.Escape&&pendingDelete!=null){dismissDelete();e.Handled=true;}};
   Action<AccountPlaylist> append=list=>{
      if(rows.ContainsKey(list.Id))return;
      var label=new TextBlock{Text=list.Title,TextTrimming=TextTrimming.CharacterEllipsis,MaxWidth=240};
      var row=new MenuItem{Header=label,ToolTip=list.Title,MinWidth=218,Template=rowTemplate,FocusVisualStyle=null,
       StaysOpenOnClick=true,IsChecked=playerPlaylistIds.Contains(list.Id)};
      label.SetBinding(TextBlock.ForegroundProperty,new System.Windows.Data.Binding("Foreground"){Source=row});
      // WPF scrolls a partially visible row into view when it takes focus.
      // Preserve the pointer position while still allowing keyboard navigation.
      row.RequestBringIntoView+=(sender,args)=>{
       if(!row.IsVisible||System.Windows.Input.Keyboard.IsKeyDown(System.Windows.Input.Key.Down)
          ||System.Windows.Input.Keyboard.IsKeyDown(System.Windows.Input.Key.Up))return;
       double top=row.TranslatePoint(new Point(),scroll).Y;
       if(top<scroll.ViewportHeight&&top+row.ActualHeight>0)args.Handled=true;
      };
      row.Click+=(sender,args)=>{
       if(args.OriginalSource!=row||pendingDelete==row)return;
       dismissDelete();ChangePlayerPlaylist(list,video,profile,row,highlight);
      };
      titles[row]=LocalText.Normalize(list.Title);
      rows[list.Id]=row;
      parent.Items.Add(row);
      if(!AccountService.CanDeletePlaylist(list.Id))return;
      row.ApplyTemplate();
      Func<string,object> find=k=>row.Template.FindName(k,row);
      var remove=(Button)find("DeleteList");
      var confirm=(Button)find("EraseList");
      var keep=(Button)find("KeepList");
      var panel=(StackPanel)find("ConfirmPanel");
      var normal=(Grid)find("Normal");
      var prompt=(TextBlock)find("Prompt");
      prompt.Text=OwnVideoText("Excluir playlist","Delete playlist","¿Eliminar playlist")+" “"+list.Title+"”?";
      remove.ToolTip=prompt.Text;
      System.Windows.Automation.AutomationProperties.SetName(remove,prompt.Text);
      remove.Visibility=Visibility.Visible;
      confirm.Content=OwnVideoText("Excluir","Delete","Eliminar");
      keep.Content=OwnVideoText("Cancelar","Cancel","Cancelar");
      remove.Click+=(o,e)=>{
       e.Handled=true;
       if(actionBusy||!PlayerVideoMatches(video,profile))return;
       dismissDelete();pendingDelete=row;
       normal.Visibility=Visibility.Collapsed;panel.Visibility=Visibility.Visible;
       dismissDelete=()=>{panel.Visibility=Visibility.Collapsed;normal.Visibility=Visibility.Visible;pendingDelete=null;dismissDelete=()=>{};};
       keep.Focus();panel.BringIntoView();
      };
      keep.Click+=(o,e)=>{e.Handled=true;if(pendingDelete==row){dismissDelete();row.Focus();}};
      confirm.Click+=async(o,e)=>{
       e.Handled=true;
       if(pendingDelete!=row||actionBusy||deletingPlaylist||!PlayerVideoMatches(video,profile))return;
       actionBusy=deletingPlaylist=true;parent.Focus();row.IsEnabled=false;
       try{
        var owner=await account.OwnChannelIdAsync();
        if(String.IsNullOrEmpty(owner)||pendingDelete!=row||!PlayerVideoMatches(video,profile))return;
        if(!await AuthorizeActions()||pendingDelete!=row||!PlayerVideoMatches(video,profile))return;
        await actions.DeleteOwnedPlaylistAsync(list.Id,owner);
        if(profile!=profileStamp)return;
        account.InvalidatePlaylist(list.Id);
        ++playerListRequest;playerPlaylistIds.Remove(list.Id);playerListChecked=DateTime.MinValue;
        if(!PlayerVideoMatches(video,profile))return;
        parent.Focus();dismissDelete();titles.Remove(row);rows.Remove(list.Id);parent.Items.Remove(row);
        if(titles.Count==0)search.Clear();
        filter();highlight();PaintPlayerFavorite();
       }catch(Exception ex){if(profile==profileStamp)Toast(CleanError(ex));}
       finally{row.IsEnabled=true;actionBusy=deletingPlaylist=false;}
      };
     };
   filter=()=>{
    string query=LocalText.Normalize(search.Text.Trim());
    hint.Visibility=search.Text.Length==0?Visibility.Visible:Visibility.Collapsed;
    searchFrame.Visibility=titles.Count>0?Visibility.Visible:Visibility.Collapsed;
    int matches=0;
    foreach(var entry in titles){
     bool match=entry.Value.Contains(query);
     entry.Key.Visibility=match?Visibility.Visible:Visibility.Collapsed;
     if(match)matches++;
    }
    status.Header=titles.Count==0?OwnVideoText("Nenhuma playlist","No playlists","Sin playlists"):
     OwnVideoText("Nenhuma playlist encontrada","No matching playlists","No se encontraron playlists");
    status.Visibility=matches==0?Visibility.Visible:Visibility.Collapsed;
   };
   search.TextChanged+=(sender,args)=>{dismissDelete();filter();scroll.ScrollToTop();};
   Func<string,object> part=key=>parent.Template.FindName(key,parent);
   var editor=(StackPanel)part("InlineCreate");
   var title=(TextBox)part("NewTitle");
   var placeholder=(TextBlock)part("NewTitleHint");
   var accept=(Button)part("ConfirmCreate");
   var cancel=(Button)part("CancelCreate");
   var error=(TextBlock)part("CreateError");
   var options=new[]{(RadioButton)part("PrivateList"),(RadioButton)part("UnlistedList"),(RadioButton)part("PublicList")};
   var labels=new[]{"Privada","Não listada","Pública"};
   string privacyGroup="PickerPrivacy"+Guid.NewGuid().ToString("N");
   for(int n=0;n<3;n++){
    options[n].GroupName=privacyGroup;
    options[n].Content=Localization.Translate(labels[n],prefs.InterfaceLanguage);
   }
   placeholder.Text=OwnVideoText("Nome da playlist","Playlist name","Nombre de la playlist");
   System.Windows.Automation.AutomationProperties.SetName(title,placeholder.Text);
   accept.ToolTip=create.Content;cancel.ToolTip=OwnVideoText("Cancelar","Cancel","Cancelar");
   System.Windows.Automation.AutomationProperties.SetName(accept,accept.ToolTip.ToString());
   System.Windows.Automation.AutomationProperties.SetName(cancel,cancel.ToolTip.ToString());
   title.TextChanged+=(s,e)=>{
    placeholder.Visibility=title.Text.Length==0?Visibility.Visible:Visibility.Collapsed;
    accept.IsEnabled=!String.IsNullOrWhiteSpace(title.Text);
    error.Visibility=Visibility.Collapsed;
   };
   Action finish=()=>{
    editor.Visibility=Visibility.Collapsed;create.Visibility=Visibility.Visible;
    title.Clear();options[0].IsChecked=true;error.Visibility=Visibility.Collapsed;
    if(menu.IsOpen&&parent.IsSubmenuOpen)parent.Focus();
   };
   create.Click+=(s,e)=>{
    if(!account.HasSession){OfferStartupLogin();return;}
    if(actionBusy||!PlayerVideoMatches(video,profile))return;
    dismissDelete();create.Visibility=Visibility.Collapsed;editor.Visibility=Visibility.Visible;
    title.Focus();
   };
   cancel.Click+=(s,e)=>finish();
   accept.Click+=async(s,e)=>{
    if(!editor.IsVisible||!editor.IsEnabled||!accept.IsEnabled||actionBusy||!PlayerVideoMatches(video,profile))return;
    string name=title.Text.Trim();
    string privacy=options[2].IsChecked==true?"public":options[1].IsChecked==true?"unlisted":"private";
    actionBusy=true;editor.IsEnabled=false;error.Visibility=Visibility.Collapsed;
    AccountPlaylist created=null;
    try{
     if(!await AuthorizeActions()||!PlayerVideoMatches(video,profile))return;
     created=await account.CreatePlaylistAsync(name,privacy);
     if(profile!=profileStamp)return;
     VerifyCreatedPrivacy(created,privacy);
     account.InvalidatePlaylist(created.Id);
     if(!PlayerVideoMatches(video,profile))return;
     if(String.IsNullOrWhiteSpace(created.Title))created.Title=name;
     append(created);filter();finish();
     await actions.AddUploadedVideoToPlaylistAsync(created.Id,video);
     if(!PlayerVideoMatches(video,profile))return;
     account.InvalidatePlaylist(created.Id);
     ++playerListRequest;playerPlaylistIds.Add(created.Id);playerListChecked=DateTime.UtcNow;
     rows[created.Id].IsChecked=true;highlight();PaintPlayerFavorite();AnimateFavoriteSelection(rows[created.Id]);
    }catch(Exception ex){
     if(!PlayerVideoMatches(video,profile))return;
     if(created!=null)Toast(OwnVideoText("Playlist criada. Não foi possível confirmar a inclusão do vídeo.","Playlist created. Could not confirm the video was added.","Playlist creada. No se pudo confirmar que se añadió el vídeo."));
     else{error.Text=CleanError(ex);error.Visibility=Visibility.Visible;}
    }finally{actionBusy=false;editor.IsEnabled=true;}
   };
   parent.PreviewKeyDown+=(s,e)=>{
    if(editor.Visibility!=Visibility.Visible||!editor.IsEnabled)return;
    if(e.Key==System.Windows.Input.Key.Escape){e.Handled=true;finish();}
    else if(e.Key==System.Windows.Input.Key.Enter&&title.IsKeyboardFocused){
     e.Handled=true;if(accept.IsEnabled)accept.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
    }
   };
   bool loading=false,loaded=false;
   parent.SubmenuOpened+=async(s,e)=>{
    if(loading||loaded||e.OriginalSource!=parent)return;
    if(!account.HasSession){status.Header=OwnVideoText("Entre para ver as playlists","Sign in to view playlists","Inicia sesión para ver tus playlists");return;}
    loading=true;
    try{
     var lists=await account.PlayerPlaylists();
     if(!menu.IsOpen||!PlayerVideoMatches(video,profile))return;
     loaded=true;
     foreach(var list in lists)append(list);
     filter();
     foreach(var list in lists){
      if(!menu.IsOpen||!PlayerVideoMatches(video,profile))return;
      MenuItem row;if(!rows.TryGetValue(list.Id,out row))continue;
      bool initial=row.IsChecked;
      bool selected=initial;
      try{selected=selected||list.ItemCount>0&&await account.PlaylistContains(list.Id,video);}
      catch{continue;}
      if(!menu.IsOpen||!PlayerVideoMatches(video,profile))return;
      if(!rows.ContainsKey(list.Id)||row.IsChecked!=initial)continue;
      if(selected){
       playerPlaylistIds.Add(list.Id);
       row.IsChecked=true;
       highlight();PaintPlayerFavorite();
      }
     }
    }catch{status.Header=OwnVideoText("Não foi possível carregar as playlists","Could not load playlists","No se pudieron cargar las playlists");}
    finally{loading=false;}
   };
   return highlight;
  }
 }
}

