using System;
using System.Diagnostics;
using System.IO;
using System.Globalization;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;

namespace YouTubeClient {
 public sealed class AppUpdateEnvelope {public string Payload{get;set;}public string Signature{get;set;}}
 public static class SignedAppUpdate {
  const string PublicKeyXml="<RSAKeyValue><Modulus>rfGQa37BtDWV+k68FSWjiCOHluMdphR18WC441c7zx/2GAotnxX6KyxrxeLYKazozO5uxEWBwOCN2nCHy+MElNia5UBXt3LLq7dFGCRiexVYVvjGV/0le6ivGZsWas2tVR6TvyiL7zII732Ams5Dl8jvRAqXcC+fU0Babcu98DRSJFM/XwFngA2EZbjA0GXr0savF9tgRFzRvVh64Ds6GED1DWZCt6Rz49hZ2s6l556dcSB1XQtpfBama6wd8B0StqKtSvxCxSQoj0tg9DscDfEoU+19/EIerqVnRSelKncxrfbKf4dYd0pzYodZaYYCxp1aIt2EV4tZPNwrYNO6dYnXsI84vLvzx2JLNGTepi6QIEyzOv6SYkF1VOketRcPT8P1mGN4XzHHOEL+V4Y0yGOA4+cf8icXXeb585UeY5ivzf+x+Dn5ALxVGIono0pw3N+mGhYuVfMiYB+rq3rsISdtFtrATdUB/9q3yORpIeQzChYQetFdTOTh1fqZvpzb</Modulus><Exponent>AQAB</Exponent></RSAKeyValue>";
  internal static void VerifyEdition(string grant){
   var app=typeof(SignedAppUpdate).Assembly;
   using(var stream=app.GetManifestResourceStream("InfinityTube.Channel")){
    if(stream==null)throw new InvalidDataException();
    using(var reader=new StreamReader(stream))if(reader.ReadToEnd().Trim()!=grant)throw new InvalidDataException();
   }
   var fields=grant.Split(':');
   using(var rsa=new RSACryptoServiceProvider()){
    rsa.FromXmlString(PublicKeyXml);
    if(fields.Length!=2||!rsa.VerifyData(System.Text.Encoding.UTF8.GetBytes("InfinityTube:v4:"+fields[0]),"SHA256",Convert.FromBase64String(fields[1])))throw new InvalidDataException();
#if SIGNED_PROJECT_PACKAGE
    using(var sha=SHA256.Create())using(var file=File.OpenRead(app.Location)){
     var hash=BitConverter.ToString(sha.ComputeHash(file)).Replace("-","").ToLowerInvariant();
     var sig=File.ReadAllBytes(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Tools","client.sig"));
     if(!rsa.VerifyData(System.Text.Encoding.UTF8.GetBytes("InfinityTube:exe:v1:"+hash),"SHA256",sig))throw new InvalidDataException();
    }
#endif
   }
  }
  public static bool MatchesDownloadRoute(string feed,string version,string download){Uri source,target;if(!Uri.TryCreate(feed,UriKind.Absolute,out source)||!Uri.TryCreate(download,UriKind.Absolute,out target)||source.Scheme!="https"||target.Scheme!="https"||!String.IsNullOrEmpty(target.UserInfo)||!String.IsNullOrEmpty(target.Query)||!String.IsNullOrEmpty(target.Fragment))return false;return source.Authority.Equals(target.Authority,StringComparison.OrdinalIgnoreCase)&&target.AbsolutePath=="/api/download/"+Uri.EscapeDataString(version??"")+"/InfinityTube-Setup.exe";}  public static AppUpdateManifest Parse(string json){return ParseWithKey(json,PublicKeyXml);}
  internal static AppUpdateManifest ParseWithKey(string json,string publicKey){var serializer=new JavaScriptSerializer{MaxJsonLength=65536};var envelope=serializer.Deserialize<AppUpdateEnvelope>(json);if(envelope==null||String.IsNullOrEmpty(envelope.Payload)||String.IsNullOrEmpty(envelope.Signature)||envelope.Payload.Length>32768)throw new InvalidDataException();using(var rsa=new RSACryptoServiceProvider()){rsa.FromXmlString(publicKey);if(!rsa.VerifyData(System.Text.Encoding.UTF8.GetBytes(envelope.Payload),"SHA256",Convert.FromBase64String(envelope.Signature)))throw new InvalidDataException();}return serializer.Deserialize<AppUpdateManifest>(envelope.Payload);}
 } public sealed class AppUpdateManifest {public string Version {get;set;}public string DownloadUrl {get;set;}public string Sha256 {get;set;}public string Notes {get;set;}
  public string ReleaseDate {get;set;}
  public string NotesPt {get;set;}
  public string NotesEn {get;set;}
  public string NotesEs {get;set;}
 }
 public partial class Shell {
  AppUpdateManifest availableUpdate;Button updateHeader,checkUpdateButton;Border updateDot,updateCard;TextBlock updateStatus;ProgressBar updateProgress;bool checkingUpdate,downloadingUpdate;string downloadedUpdate;readonly DispatcherTimer updateTimer=new DispatcherTimer{Interval=TimeSpan.FromHours(6)};
  string UpdateFeed(){try{string url=File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Tools","update-feed-url.txt")).Trim();Uri uri;return Uri.TryCreate(url,UriKind.Absolute,out uri)&&uri.Scheme=="https"&&String.IsNullOrEmpty(uri.UserInfo)?url:null;}catch{return null;}}
  void WireUpdates(){
   var settings=E<FrameworkElement>("LocalFilesSettings").Parent as StackPanel;if(settings==null)return;
   var panel=new StackPanel{Margin=new Thickness(0,30,0,0),Background=Brushes.Transparent};panel.Children.Add(new TextBlock{Text="Atualizações",FontSize=20,FontWeight=FontWeights.SemiBold});
   panel.Children.Add(new TextBlock{Text="InfinityTube "+Assembly.GetExecutingAssembly().GetName().Version.ToString(3),Margin=new Thickness(0,8,0,12)});
   checkUpdateButton=new Button{Content=UpdateLabel("Verificar agora"),HorizontalAlignment=HorizontalAlignment.Left,Margin=new Thickness(0,0,0,8)};
   panel.Children.Add(checkUpdateButton);
   updateProgress=new ProgressBar{Minimum=0,Maximum=100,Height=5,Visibility=Visibility.Collapsed,Margin=new Thickness(0,6,0,8)};panel.Children.Add(updateProgress);
   updateStatus=new TextBlock{Text="",TextWrapping=TextWrapping.Wrap,Margin=new Thickness(0,6,0,12)};updateStatus.SetResourceReference(TextBlock.ForegroundProperty,"Muted");panel.Children.Add(updateStatus);
   settings.Children.Add(panel);
   // Keep the local-file section last, as requested.
   var local=E<UIElement>("LocalFilesSettings");settings.Children.Remove(local);settings.Children.Add(local);
   var icon=new Grid{Width=32,Height=24,IsHitTestVisible=false};
   icon.Children.Add(new TextBlock{Text="\uE863",FontFamily=Navigation.Icons,FontSize=23,
    HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center});
   updateDot=new Border{Width=10,Height=10,CornerRadius=new CornerRadius(5),
    Background=new SolidColorBrush(Color.FromRgb(242,35,61)),BorderThickness=new Thickness(1),
    HorizontalAlignment=HorizontalAlignment.Right,VerticalAlignment=VerticalAlignment.Top,Visibility=Visibility.Collapsed};
   updateDot.SetResourceReference(Border.BorderBrushProperty,"Bg");
   icon.Children.Add(updateDot);
   updateHeader=new Button{Content=icon,Width=36,Height=26,Margin=new Thickness(2,0,0,0),
    ToolTip="Atualizações",Style=(Style)window.Resources["Round"]};
   var title=(StackPanel)E<Button>("ThemeButton").Parent;
   title.Children.Insert(title.Children.IndexOf(E<Button>("ThemeButton"))+1,updateHeader);
   checkUpdateButton.Click+=async(s,e)=>await CheckForUpdates(false);
   updateHeader.Click+=async(s,e)=>{
    if(checkingUpdate||installingUpdate)return;
    if(availableUpdate==null){await CheckForUpdates(false);if(availableUpdate==null)return;}
    ShowReleaseNotes();
   };
   if(UpdateFeed()!=null)WireAutomaticUpdateChecks(window, updateTimer, CheckForUpdates);
   else{
    updateHeader.Visibility=Visibility.Collapsed;
    checkUpdateButton.Visibility=Visibility.Collapsed;
    updateStatus.Text=UpdateText("Compilação sem canal de atualização. Para atualizar, recompile o código-fonte.",
     "This build has no update channel. Rebuild from source to update.",
     "Esta compilación no tiene canal de actualización. Para actualizar, vuelve a compilar el código fuente.");
    updateStatus.Visibility=Visibility.Visible;
   }
   window.Closed+=(s,e)=>updateHintTimer.Stop();
  }
  private static void WireAutomaticUpdateChecks(Window owner, DispatcherTimer timer, Func<bool, Task> check){
   timer.Tick+=async(s,e)=>await check(true);
   owner.Loaded+=async(s,e)=>{
    timer.Start();
    await check(true);
   };
   owner.Closed+=(s,e)=>timer.Stop();
  }
  void UpdateCheckButton(Button button,string label,bool busy){if(button==null)return;if(!busy){button.Content=label;return;}var row=new StackPanel{Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center};var icon=new TextBlock{Text="\uE863",FontFamily=Navigation.Icons,FontSize=17,Margin=new Thickness(0,0,8,0),RenderTransform=new RotateTransform(),RenderTransformOrigin=new Point(.5,.5)};icon.SetResourceReference(TextBlock.ForegroundProperty,"Accent");icon.RenderTransform.BeginAnimation(RotateTransform.AngleProperty,new DoubleAnimation(0,360,TimeSpan.FromMilliseconds(850)){RepeatBehavior=RepeatBehavior.Forever});row.Children.Add(icon);row.Children.Add(new TextBlock{Text=label,VerticalAlignment=VerticalAlignment.Center});button.Content=row;}
  readonly DispatcherTimer updateHintTimer=new DispatcherTimer{Interval=TimeSpan.FromSeconds(8)};
  bool updateIntroDone,updateHintPending,updateHintShown,installingUpdate;
  Button releaseAction;
  TextBlock releaseStatus;
  bool UpdateReady(){return availableUpdate!=null&&!String.IsNullOrEmpty(downloadedUpdate)&&File.Exists(downloadedUpdate);}
  string UpdateText(string pt,string en,string es){return OwnVideoText(pt,en,es);}
  string UpdateLabel(string pt){return Localization.Translate(pt,prefs.InterfaceLanguage);}
  void UpdateMessage(string text,bool notify){
   updateStatus.Text=text;
   if(availableUpdate!=null){
    string tip=UpdateText("Ver novidades","See what’s new","Ver novedades");
    if(downloadingUpdate||checkingUpdate)tip=text;
    updateHeader.ToolTip=tip+" · "+availableUpdate.Version;
   }else updateHeader.ToolTip=UpdateLabel("Atualizações");
   System.Windows.Automation.AutomationProperties.SetName(updateHeader,(string)updateHeader.ToolTip);
   RefreshReleaseAction();
   if(notify){
    if(availableUpdate==null||installingUpdate)Toast(text);
    else ShowUpdateHint();
   }
  }
  async Task CheckForUpdates(bool quiet){
   if(checkingUpdate||downloadingUpdate||releaseDialog!=null)return;
   string feed=UpdateFeed();
   if(feed==null){if(!quiet)UpdateMessage(UpdateText("Canal de atualização indisponível.","Update channel unavailable.","Canal de actualización no disponible."),true);return;}
   checkingUpdate=true;
   checkUpdateButton.IsEnabled=false;
   UpdateCheckButton(checkUpdateButton,UpdateLabel("Verificando…"),true);
   updateStatus.Text=UpdateLabel("Verificando atualizações…");
   try{using(var http=new HttpClient(new HttpClientHandler{AllowAutoRedirect=false}){Timeout=TimeSpan.FromSeconds(25),MaxResponseContentBufferSize=65536}){
    http.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent","InfinityTube/"+Assembly.GetExecutingAssembly().GetName().Version.ToString(3));
    string json;
    using(var req=new HttpRequestMessage(HttpMethod.Get,feed)){
     req.Headers.Add("X-InfinityTube-Update-Format","ticket-v1");SignUpdateRequest(req,feed);
     using(var response=await http.SendAsync(req)){
      if((int)response.StatusCode==403){UpdateMessage(UpdateText("Confira a edição do app e a hora do Windows.","Check your app edition and Windows clock.","Comprueba la edición y la hora de Windows."),!quiet);return;}
      response.EnsureSuccessStatusCode();json=await response.Content.ReadAsStringAsync();
     }
    }var manifest=SignedAppUpdate.Parse(json);Version latest;Uri uri;
    if(manifest==null||!SignedAppUpdate.MatchesDownloadRoute(feed,manifest.Version,manifest.DownloadUrl)||!Regex.IsMatch(manifest.Version??"","\\A\\d+\\.\\d+\\.\\d+\\z")||!Version.TryParse(manifest.Version,out latest)||!Uri.TryCreate(manifest.DownloadUrl,UriKind.Absolute,out uri)||uri.Scheme!="https"||!String.IsNullOrEmpty(uri.UserInfo)||!uri.AbsolutePath.EndsWith(".exe",StringComparison.OrdinalIgnoreCase)||!Regex.IsMatch(manifest.Sha256??"","\\A[0-9a-fA-F]{64}\\z"))throw new InvalidDataException();
    updateTimer.Interval=TimeSpan.FromHours(6);
    Version running=new Version(Assembly.GetExecutingAssembly().GetName().Version.ToString(3));
    if(latest<running)throw new InvalidDataException();
    if(latest==running){
     availableUpdate=null;downloadedUpdate=null;
     updateDot.Visibility=Visibility.Collapsed;
     HideUpdateHint();
     UpdateMessage(UpdateLabel("O InfinityTube está atualizado."),!quiet);return;
    }
    bool first=availableUpdate==null||availableUpdate.Version!=manifest.Version||
      !String.Equals(availableUpdate.Sha256,manifest.Sha256,StringComparison.OrdinalIgnoreCase);
    availableUpdate=manifest;
    updateDot.Visibility=Visibility.Visible;
    if(first)downloadedUpdate=null;
    string target=UpdatePath(manifest);
    if(File.Exists(target)){
     updateStatus.Text=UpdateText("Verificando o pacote…","Verifying the package…","Verificando el paquete…");
     downloadedUpdate=await ValidPackage(target,manifest)?target:null;
    }
    checkingUpdate=false;
    if(UpdateReady())ReadyMessage(first||!quiet);
    else if(prefs.AutoDownloadUpdates)await DownloadUpdate();
    else UpdateMessage(UpdateText("Baixe agora e instale quando quiser.","Download now and install when you like.","Descarga ahora e instala cuando quieras."),first||!quiet);
   }}catch{if(quiet)updateTimer.Interval=TimeSpan.FromMinutes(15);checkingUpdate=false;UpdateMessage(UpdateLabel("Não foi possível verificar atualizações. Confira sua conexão e tente novamente."),!quiet);}
   finally{checkingUpdate=false;checkUpdateButton.IsEnabled=true;UpdateCheckButton(checkUpdateButton,UpdateLabel("Verificar agora"),false);}
  }
  void ReadyMessage(bool notify){
   UpdateMessage(UpdateText("Download verificado. O app será reiniciado ao instalar.",
    "Download verified. The app will restart when you install.",
    "Descarga verificada. La aplicación se reiniciará al instalar."),notify);
  }
  Window releaseDialog;
  void ShowReleaseNotes(){
   if(availableUpdate==null||releaseDialog!=null||!window.IsVisible||installingUpdate)return;
   HideUpdateHint();updateHintShown=true;
   var dialog=BuildReleaseDialog(availableUpdate);
   releaseDialog=dialog;
   dialog.Closed+=(s,e)=>{releaseDialog=null;releaseAction=null;releaseStatus=null;};
   InAppPanels.Show(window,dialog);
  }
  Window BuildReleaseDialog(AppUpdateManifest release){
   var title=UpdateText("Novidades","What’s new","Novedades");
   var dialog=new Window{Title=title,Width=490};
   var panel=new StackPanel{Margin=new Thickness(26,0,26,24)};
   var top=new StackPanel{Orientation=Orientation.Horizontal};
   var mark=new Border{Width=42,Height=42,CornerRadius=new CornerRadius(21),
    Background=new LinearGradientBrush(Color.FromRgb(175,48,248),Color.FromRgb(104,54,224),55),
    Child=new TextBlock{Text="\uE863",FontFamily=Navigation.Icons,FontSize=25,Foreground=Brushes.White,
      HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center}};
   top.Children.Add(mark);
   var labels=new StackPanel{Margin=new Thickness(14,0,0,0)};
   labels.Children.Add(new TextBlock{Text=title,FontSize=22,FontWeight=FontWeights.SemiBold});
   var culture=CultureInfo.GetCultureInfo(UpdateText("pt-BR","en-US","es-ES"));
   DateTime date;
   string version="InfinityTube "+release.Version;
   if(DateTime.TryParseExact(release.ReleaseDate,"yyyy-MM-dd",CultureInfo.InvariantCulture,DateTimeStyles.None,out date))
    version+="   ·   "+date.ToString("d",culture);
   var meta=new TextBlock{Text=version,FontSize=13,Margin=new Thickness(0,3,0,0)};
   meta.SetResourceReference(TextBlock.ForegroundProperty,"Muted");labels.Children.Add(meta);
   top.Children.Add(labels);panel.Children.Add(top);
   var text=UpdateText(release.NotesPt,release.NotesEn,release.NotesEs);
   if(String.IsNullOrWhiteSpace(text))text=UpdateText("Pequenas correções de bugs.","Minor bug fixes.","Pequeñas correcciones de errores.");
   var notes=new TextBlock{Text=text.Trim(),TextWrapping=TextWrapping.Wrap,FontSize=15,LineHeight=23,Margin=new Thickness(15,12,15,12)};
   Localization.PreserveUserContent(notes);
   var box=new Border{CornerRadius=new CornerRadius(12),Margin=new Thickness(0,22,0,22),
    Child=new ScrollViewer{MaxHeight=215,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled,Content=notes}};
   box.SetResourceReference(Border.BackgroundProperty,"Bg");panel.Children.Add(box);
   var row=new StackPanel{Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Right};
   var dismiss=new Button{Content=UpdateText("Dispensar","Dismiss","Descartar"),Margin=new Thickness(0,0,10,0)};
   dismiss.SetResourceReference(Control.BackgroundProperty,"Bg");
   releaseStatus=new TextBlock{TextWrapping=TextWrapping.Wrap,Margin=new Thickness(0,-6,0,18),FontSize=13};
   releaseStatus.SetResourceReference(TextBlock.ForegroundProperty,"Muted");panel.Children.Add(releaseStatus);
   var action=new Button{
    MinWidth=102,HorizontalContentAlignment=HorizontalAlignment.Center,FontWeight=FontWeights.SemiBold,
    Background=new SolidColorBrush(Color.FromRgb(123,52,225)),Foreground=Brushes.White};
   action.Resources["Hover"]=new SolidColorBrush(Color.FromRgb(103,40,202));
   row.Children.Add(dismiss);row.Children.Add(action);panel.Children.Add(row);dialog.Content=panel;
   dismiss.Click+=(s,e)=>dialog.Close();
   releaseAction=action;RefreshReleaseAction();
   action.Click+=async(s,e)=>{
    if(availableUpdate!=release||checkingUpdate||downloadingUpdate)return;
    if(!UpdateReady()){await DownloadUpdate();return;}
    dialog.Close();
    await InstallDownloadedUpdate(release,downloadedUpdate);
   };
   return dialog;
  }
  string ReleaseActionText(){
   if(downloadingUpdate)return UpdateText("Baixando…","Downloading…","Descargando…");
   return UpdateReady()?UpdateText("Instalar","Install","Instalar"):UpdateText("Baixar","Download","Descargar");
  }
  void RefreshReleaseAction(){
   if(releaseAction==null)return;
   releaseAction.Content=ReleaseActionText();
   releaseAction.IsEnabled=!downloadingUpdate;
   releaseStatus.Text=updateStatus.Text;
  }
  void RevealStartupUpdate(){updateIntroDone=true;if(updateHintPending)ShowUpdateHint();}
  void HideUpdateHint(){
   updateHintPending=false;updateHintTimer.Stop();
   if(updateCard!=null){E<Grid>("Root").Children.Remove(updateCard);updateCard=null;
    hintAction=null;hintHeading=hintDescription=hintSymbol=null;
   }
  }
  void CloseUpdateHint(object sender,EventArgs args){HideUpdateHint();}
  TextBlock hintHeading,hintDescription,hintSymbol;
  Button hintAction;
  void RefreshUpdateHint(){
   hintHeading.Text=UpdateReady()?UpdateText("Atualização pronta","Update ready","Actualización lista"):
    UpdateText("Atualização disponível","Update available","Actualización disponible");
   hintDescription.Text="InfinityTube "+availableUpdate.Version;
   hintSymbol.Text=UpdateReady()?"\uE5CA":"\uE863";
   hintAction.Content=ReleaseActionText();hintAction.IsEnabled=!downloadingUpdate;
  }
  void ShowUpdateHint(){
   if(availableUpdate==null||releaseDialog!=null)return;
   if(!updateIntroDone){updateHintPending=true;return;}
   if(updateHintShown&&updateCard==null)return;
   bool initial=!updateHintShown;
   updateHintPending=false;updateHintShown=true;
   if(!initial){RefreshUpdateHint();return;}
   var root=E<Grid>("Root");
   var body=new Grid();
   body.ColumnDefinitions.Add(new ColumnDefinition{Width=GridLength.Auto});
   body.ColumnDefinitions.Add(new ColumnDefinition());
   body.ColumnDefinitions.Add(new ColumnDefinition{Width=GridLength.Auto});
   var symbol=new Border{Width=36,Height=36,CornerRadius=new CornerRadius(18),VerticalAlignment=VerticalAlignment.Top,
    Background=new LinearGradientBrush(Color.FromRgb(175,48,248),Color.FromRgb(104,54,224),55),
    Child=new TextBlock{Text=UpdateReady()?"\uE5CA":"\uE863",FontFamily=Navigation.Icons,FontSize=22,
     Foreground=Brushes.White,VerticalAlignment=VerticalAlignment.Center,HorizontalAlignment=HorizontalAlignment.Center}};
   body.Children.Add(symbol);
   var copy=new StackPanel{Margin=new Thickness(12,0,6,0)};
   hintSymbol=(TextBlock)symbol.Child;
   hintHeading=new TextBlock{FontSize=16,FontWeight=FontWeights.SemiBold,TextWrapping=TextWrapping.Wrap};
   hintHeading.SetResourceReference(TextBlock.ForegroundProperty,"Fg");
   copy.Children.Add(hintHeading);
   hintDescription=new TextBlock{FontSize=13,TextWrapping=TextWrapping.Wrap,Margin=new Thickness(0,2,0,12)};
   hintDescription.SetResourceReference(TextBlock.ForegroundProperty,"Muted");copy.Children.Add(hintDescription);
   var actions=new StackPanel{Orientation=Orientation.Horizontal};
   hintAction=new Button{Padding=new Thickness(16,6,16,6),FontSize=13,FontWeight=FontWeights.SemiBold,
    Background=new SolidColorBrush(Color.FromRgb(123,52,225)),Foreground=Brushes.White};
   hintAction.Resources["Hover"]=new SolidColorBrush(Color.FromRgb(103,40,202));
   hintAction.Click+=async(s,e)=>{
    if(downloadingUpdate||checkingUpdate||availableUpdate==null)return;
    if(!UpdateReady()){await DownloadUpdate();return;}
    HideUpdateHint();
    await InstallDownloadedUpdate(availableUpdate,downloadedUpdate);
   };
   var details=new Button{Content=UpdateText("Novidades","What’s new","Novedades"),FontSize=13,Padding=new Thickness(12,6,12,6),
    Margin=new Thickness(6,0,0,0),Background=Brushes.Transparent};
   details.Click+=(s,e)=>ShowReleaseNotes();
   actions.Children.Add(hintAction);actions.Children.Add(details);copy.Children.Add(actions);
   RefreshUpdateHint();
   Grid.SetColumn(copy,1);body.Children.Add(copy);
   var close=new Button{Style=(Style)window.Resources["Round"],FontFamily=Navigation.Icons,FontSize=17,Content="\uE5CD",
    Width=26,Height=26,VerticalAlignment=VerticalAlignment.Top,ToolTip=UpdateLabel("Fechar"),Focusable=false};
   close.Click+=(s,e)=>HideUpdateHint();Grid.SetColumn(close,2);body.Children.Add(close);
   var slide=new TranslateTransform();
   updateCard=new Border{Width=360,HorizontalAlignment=HorizontalAlignment.Right,VerticalAlignment=VerticalAlignment.Top,
    Margin=new Thickness(16,112,22,16),Padding=new Thickness(16,15,12,15),CornerRadius=new CornerRadius(16),BorderThickness=new Thickness(1),
    Child=body,RenderTransform=slide,Effect=new System.Windows.Media.Effects.DropShadowEffect{Opacity=.24,BlurRadius=18,ShadowDepth=4,Direction=270}};
   updateCard.SetResourceReference(Border.BackgroundProperty,"Surface");
   updateCard.SetResourceReference(Border.BorderBrushProperty,"Line");
   Grid.SetRowSpan(updateCard,Math.Max(1,root.RowDefinitions.Count));
   Grid.SetColumnSpan(updateCard,Math.Max(1,root.ColumnDefinitions.Count));
   Panel.SetZIndex(updateCard,510);root.Children.Add(updateCard);
   slide.BeginAnimation(TranslateTransform.YProperty,new DoubleAnimation(-9,0,TimeSpan.FromMilliseconds(200)){EasingFunction=new CubicEase{EasingMode=EasingMode.EaseOut}});
   updateCard.BeginAnimation(UIElement.OpacityProperty,new DoubleAnimation(0,1,TimeSpan.FromMilliseconds(180)));
   updateHintTimer.Tick-=CloseUpdateHint;updateHintTimer.Tick+=CloseUpdateHint;updateHintTimer.Start();
  }
  static string UpdatePath(AppUpdateManifest manifest){
   return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"InfinityTube","Updates","InfinityTube-"+new Version(manifest.Version)+"-Setup.exe");
  }
  static Task<bool> ValidPackage(string path,AppUpdateManifest manifest){
   return Task.Run(()=>{
    try{using(var input=File.OpenRead(path))using(var sha=SHA256.Create())
     return String.Equals(BitConverter.ToString(sha.ComputeHash(input)).Replace("-",""),manifest.Sha256,StringComparison.OrdinalIgnoreCase);}
    catch(IOException){return false;}catch(UnauthorizedAccessException){return false;}
   });
  }
  static string ChannelHash(string value){
   using(var sha=SHA256.Create())return BitConverter.ToString(sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(value))).Replace("-","").ToLowerInvariant();
  }
  static RSACryptoServiceProvider DeviceKey(string feed){
   var opts=new CspParameters(24){KeyContainerName="InfinityTube.Update."+ChannelHash(new Uri(feed).Authority),Flags=CspProviderFlags.UseNonExportableKey};
   return new RSACryptoServiceProvider(2048,opts);
  }
  static void SignUpdateRequest(HttpRequestMessage message,string feed){
   var grant=File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Tools","channel.txt")).Trim();
   if(!Regex.IsMatch(grant,@"^[0-9a-f]{64}:[A-Za-z0-9+/=]{300,800}$"))throw new InvalidDataException();
   SignedAppUpdate.VerifyEdition(grant);
   string time=DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture),nonce=Guid.NewGuid().ToString("N");
   var uri=message.RequestUri;
   if(uri.Scheme!="https"||uri.Authority!=new Uri(feed).Authority)throw new InvalidDataException();

   using(var rsa=DeviceKey(feed)){
    var modulus=Convert.ToBase64String(rsa.ExportParameters(false).Modulus).TrimEnd('=').Replace('+','-').Replace('/','_');
    var id=ChannelHash(modulus);
    var data=String.Join("|",uri.GetLeftPart(UriPartial.Authority),"GET",uri.AbsolutePath,id,time,nonce,grant);
    message.Headers.Add("X-Channel",grant);
    message.Headers.Add("X-Device",id);
    message.Headers.Add("X-Time",time);
    message.Headers.Add("X-Nonce",nonce);
    message.Headers.Add("X-Key",modulus);
    message.Headers.Add("X-Proof",Convert.ToBase64String(rsa.SignData(System.Text.Encoding.UTF8.GetBytes(data),"SHA256")));
   }
  }
  public static async Task<HttpResponseMessage> OpenUpdatePackage(HttpClient http,string feed,AppUpdateManifest manifest){
   if(!SignedAppUpdate.MatchesDownloadRoute(feed,manifest.Version,manifest.DownloadUrl))throw new InvalidDataException();
   using(var check=new HttpRequestMessage(HttpMethod.Get,feed)){
    SignUpdateRequest(check,feed);
    check.Headers.Add("X-InfinityTube-Update-Format","ticket-v1");
    using(var res=await http.SendAsync(check)){
     res.EnsureSuccessStatusCode();
     var active=SignedAppUpdate.Parse(await res.Content.ReadAsStringAsync());
     if(active.Version!=manifest.Version||active.DownloadUrl!=manifest.DownloadUrl||!String.Equals(active.Sha256,manifest.Sha256,StringComparison.OrdinalIgnoreCase))throw new InvalidDataException();
     var ticket=res.Headers.GetValues("X-InfinityTube-Ticket").Single();
     if(!Regex.IsMatch(ticket,@"^[0-9]{10}[.][a-f0-9]{64}$"))throw new InvalidDataException();
     using(var get=new HttpRequestMessage(HttpMethod.Get,manifest.DownloadUrl)){
      SignUpdateRequest(get,feed);
      get.Headers.Add("X-InfinityTube-Ticket",ticket);
      return await http.SendAsync(get,HttpCompletionOption.ResponseHeadersRead);
     }
    }
   }
  }
  async Task DownloadUpdate(){
   if(availableUpdate==null||downloadingUpdate||checkingUpdate||UpdateReady())return;
   var manifest=availableUpdate;string target=UpdatePath(manifest),partial=target+".partial";
   downloadedUpdate=null;downloadingUpdate=true;checkUpdateButton.IsEnabled=false;
   updateProgress.Value=0;updateProgress.Visibility=Visibility.Visible;
   UpdateMessage(UpdateText("Baixando em segundo plano. Você escolhe quando instalar.","Downloading in the background. You choose when to install.","Descargando en segundo plano. Tú decides cuándo instalar."),updateCard!=null);
   bool verified=false;
   try{
    Directory.CreateDirectory(Path.GetDirectoryName(target));
    using(var http=new HttpClient(new HttpClientHandler{AllowAutoRedirect=false}){Timeout=TimeSpan.FromMinutes(30),MaxResponseContentBufferSize=65536})using(var response=await OpenUpdatePackage(http,UpdateFeed(),manifest)){
    response.EnsureSuccessStatusCode();if(response.RequestMessage.RequestUri.Scheme!="https")throw new InvalidDataException();long? expected=response.Content.Headers.ContentLength;if(expected>1500000000)throw new InvalidDataException();updateProgress.IsIndeterminate=!expected.HasValue;
    using(var source=await response.Content.ReadAsStreamAsync())using(var output=File.Create(partial)){var buffer=new byte[81920];long total=0;int count;while((count=await source.ReadAsync(buffer,0,buffer.Length))>0){total+=count;if(total>1500000000)throw new InvalidDataException();await output.WriteAsync(buffer,0,count);if(expected.HasValue)updateProgress.Value=100.0*total/Math.Max(1,expected.Value);}if(expected.HasValue&&total!=expected.Value)throw new InvalidDataException();}
   }
    if(!await ValidPackage(partial,manifest))throw new InvalidDataException();
    if(File.Exists(target))File.Replace(partial,target,null);else File.Move(partial,target);
    downloadedUpdate=target;verified=true;
   }catch{try{if(File.Exists(partial))File.Delete(partial);}catch{}}
   finally{
    downloadingUpdate=false;checkUpdateButton.IsEnabled=true;
    updateProgress.IsIndeterminate=false;updateProgress.Visibility=Visibility.Collapsed;
   }
   if(verified)ReadyMessage(true);
   else {if(prefs.AutoDownloadUpdates)updateTimer.Interval=TimeSpan.FromMinutes(15);UpdateMessage(UpdateText("Falha ao baixar ou verificar. Clique no ícone para tentar de novo.","Download or verification failed. Click the icon to retry.","Error de descarga o verificación. Pulsa el icono para reintentar."),true);}
  }
  async Task InstallDownloadedUpdate(AppUpdateManifest manifest,string path){
   if(downloadingUpdate||checkingUpdate||!UpdateReady())return;
   if(jobs.Values.Any(j=>j.Active)){Toast(UpdateText("Espere os downloads terminarem antes de instalar a atualização.","Wait for downloads to finish before installing.","Espera a que terminen las descargas antes de instalar."));return;}
   var current=Assembly.GetExecutingAssembly().Location;
   var destination=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Programs","InfinityTube","InfinityTube.exe");
   bool installed=String.Equals(Path.GetFullPath(current),Path.GetFullPath(destination),StringComparison.OrdinalIgnoreCase);
   installingUpdate=downloadingUpdate=true;checkUpdateButton.IsEnabled=false;
   try{
    using(var packageLock=File.Open(path,FileMode.Open,FileAccess.Read,FileShare.Read)){
    if(!await ValidPackage(path,manifest)){
     downloadedUpdate=null;
     throw new InvalidDataException();
    }
    if(availableUpdate!=manifest||!window.IsVisible)return;
    if(jobs.Values.Any(j=>j.Active)){Toast(UpdateText("Espere os downloads terminarem antes de instalar a atualização.","Wait for downloads to finish before installing.","Espera a que terminen las descargas antes de instalar."));return;}
    using(var currentProcess=Process.GetCurrentProcess()){
     var args=installed?"--update-confirmed "+currentProcess.Id+" "+manifest.Version:"";
     var started=Process.Start(new ProcessStartInfo(path,args){UseShellExecute=true});
     if(started==null)throw new IOException();
     started.Dispose();
    }
    }
    if(installed)window.Close();
   }catch{UpdateMessage(UpdateText("Não foi possível abrir ou verificar o instalador. Tente novamente.","Could not open or verify the installer. Try again.","No se pudo abrir o verificar el instalador. Inténtalo de nuevo."),true);}
   finally{installingUpdate=downloadingUpdate=false;checkUpdateButton.IsEnabled=true;}
  }
 }
}
