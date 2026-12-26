using System;using System.IO;using System.Linq;using System.Threading;using System.Threading.Tasks;using System.Windows;using System.Windows.Controls;using System.Windows.Media;using Microsoft.Win32;
namespace YouTubeClient {public partial class Shell {
 static async Task ReleaseProcessingUiAsync(Task monitor, Action<string,UploadProcessingInfo> onChange){
  try { await monitor; }
  finally { UploadProcessingTracker.Changed-=onChange; }
 }
 // The transfer is complete only when UploadAsync has confirmed the video ID.
 static void PaintUploadTransfer(ProgressBar bar,TextBlock label,double fraction,bool confirmed){
  if(!confirmed&&(Double.IsNaN(fraction)||Double.IsInfinity(fraction)))return;
  bar.Value=confirmed?1:Math.Max(bar.Value,Math.Min(0.99,fraction));
  label.Text=Math.Round(bar.Value*100).ToString("0",System.Globalization.CultureInfo.InvariantCulture)+"%";
 }
 static ControlTemplate UploadProgressTemplate(){
  return (ControlTemplate)System.Windows.Markup.XamlReader.Parse(
   "<ControlTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' TargetType='ProgressBar'>"+
   "<Border CornerRadius='4' Background='#494949' ClipToBounds='True'><Grid x:Name='PART_Track'>"+
   "<Border x:Name='PART_Indicator' HorizontalAlignment='Left' CornerRadius='4' Background='{TemplateBinding Foreground}'/>"+
   "</Grid></Border></ControlTemplate>");
 }
 static System.Windows.Shapes.Path UploadFormIcon(string data,double size){var icon=new System.Windows.Shapes.Path{Data=Geometry.Parse(data),Width=size,Height=size,Stretch=Stretch.Uniform,StrokeThickness=1.7,StrokeStartLineCap=PenLineCap.Round,StrokeEndLineCap=PenLineCap.Round,StrokeLineJoin=PenLineJoin.Round,VerticalAlignment=VerticalAlignment.Center};icon.SetResourceReference(System.Windows.Shapes.Shape.StrokeProperty,"Accent");return icon;}
 // Poster only. The local preview remains locked until processing succeeds.
 static async Task<ImageSource> ReadUploadPosterAsync(string path,CancellationToken token){
  try{
   return await Task.Run<ImageSource>(()=> {
    token.ThrowIfCancellationRequested();
    var start=new System.Diagnostics.ProcessStartInfo{
     FileName=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Tools","ffmpeg.exe"),
     Arguments="-nostdin -hide_banner -loglevel quiet -protocol_whitelist file -threads 2 -i "+NativeBackend.Quote(path)+" -map 0:v:0 -an -sn -frames:v 1 -vf scale=640:360:force_original_aspect_ratio=decrease,thumbnail=12 -f image2pipe -vcodec mjpeg pipe:1",
     CreateNoWindow=true,UseShellExecute=false,RedirectStandardOutput=true
    };
    using(var process=System.Diagnostics.Process.Start(start))
    using(var bytes=new MemoryStream())
    using(var timeout=CancellationTokenSource.CreateLinkedTokenSource(token)){
     timeout.CancelAfter(10000);
     using(timeout.Token.Register(()=>{try{if(!process.HasExited)process.Kill();}catch{}})){
      process.StandardOutput.BaseStream.CopyTo(bytes);
      process.WaitForExit();
      if(process.ExitCode!=0||bytes.Length==0||timeout.IsCancellationRequested)return null;
      bytes.Position=0;
      var bitmap=new System.Windows.Media.Imaging.BitmapImage();
      bitmap.BeginInit();
      bitmap.CacheOption=System.Windows.Media.Imaging.BitmapCacheOption.OnLoad;
      bitmap.StreamSource=bytes;
      bitmap.EndInit();
      bitmap.Freeze();
      return bitmap;
     }
    }
   },token);
  }catch{return null;}
 }
 static string UploadTime(TimeSpan t){
  return t.TotalHours>=1?((int)t.TotalHours).ToString()+":"+t.ToString(@"mm\:ss"):t.ToString(@"m\:ss");
 }
 static UIElement UploadPreviewIcon(bool playing){var icon=new System.Windows.Shapes.Path{Data=Geometry.Parse(playing?"M7,5 L12,5 L12,25 L7,25 Z M18,5 L23,5 L23,25 L18,25 Z":"M8,4 L25,15 L8,26 Z"),Width=18,Height=20,Stretch=Stretch.Uniform};icon.SetResourceReference(System.Windows.Shapes.Shape.FillProperty,"Fg");return icon;}
 static void ConfigureUploadEditor(Grid editor,ScrollViewer form,ScrollViewer preview,Grid stage){editor.RowDefinitions.Add(new RowDefinition{Height=new GridLength(1,GridUnitType.Star)});editor.RowDefinitions.Add(new RowDefinition{Height=new GridLength(0)});ResponsiveLayout.ObserveViewport(editor,size=>{bool sideBySide=size.Width>=720;editor.ColumnDefinitions[0].Width=new GridLength(sideBySide?1.65:1,GridUnitType.Star);editor.ColumnDefinitions[1].Width=sideBySide?new GridLength(1,GridUnitType.Star):new GridLength(0);editor.RowDefinitions[0].Height=new GridLength(sideBySide?1:3,GridUnitType.Star);editor.RowDefinitions[1].Height=sideBySide?new GridLength(0):new GridLength(2,GridUnitType.Star);Grid.SetRow(form,0);Grid.SetColumn(form,0);Grid.SetRow(preview,sideBySide?0:1);Grid.SetColumn(preview,sideBySide?1:0);form.Margin=new Thickness(0,0,sideBySide?16:0,sideBySide?0:8);preview.Margin=new Thickness(sideBySide?8:0,sideBySide?0:8,0,0);});ResponsiveLayout.ObserveViewport(preview,size=>{double height=Math.Max(1,size.Width-36)*9/16;if(Math.Abs(stage.Height-height)>.5)stage.Height=height;});}
 static ControlTemplate UploadPrivacyTemplate(){
 var frame=new FrameworkElementFactory(typeof(Border));frame.Name="Frame";frame.SetValue(Border.CornerRadiusProperty,new CornerRadius(14));frame.SetValue(Border.BorderThicknessProperty,new Thickness(1));frame.SetResourceReference(Border.BorderBrushProperty,"Line");frame.SetResourceReference(Border.BackgroundProperty,"Surface");
 var row=new FrameworkElementFactory(typeof(DockPanel));row.SetValue(FrameworkElement.MarginProperty,new Thickness(18));
 var dot=new FrameworkElementFactory(typeof(System.Windows.Shapes.Ellipse));dot.Name="Dot";dot.SetValue(FrameworkElement.WidthProperty,18d);dot.SetValue(FrameworkElement.HeightProperty,18d);dot.SetValue(DockPanel.DockProperty,Dock.Right);dot.SetValue(FrameworkElement.MarginProperty,new Thickness(16,0,0,0));dot.SetValue(System.Windows.Shapes.Shape.StrokeThicknessProperty,1.5d);dot.SetResourceReference(System.Windows.Shapes.Shape.StrokeProperty,"Muted");row.AppendChild(dot);
 var content=new FrameworkElementFactory(typeof(ContentPresenter));content.SetValue(ContentPresenter.ContentSourceProperty,"Content");row.AppendChild(content);frame.AppendChild(row);
 var template=new ControlTemplate(typeof(RadioButton)){VisualTree=frame};var selected=new Trigger{Property=System.Windows.Controls.Primitives.ToggleButton.IsCheckedProperty,Value=true};selected.Setters.Add(new Setter(Border.BorderBrushProperty,new DynamicResourceExtension("Accent"),"Frame"));selected.Setters.Add(new Setter(Border.BackgroundProperty,new DynamicResourceExtension("Hover"),"Frame"));selected.Setters.Add(new Setter(System.Windows.Shapes.Shape.FillProperty,new DynamicResourceExtension("Accent"),"Dot"));selected.Setters.Add(new Setter(System.Windows.Shapes.Shape.StrokeProperty,new DynamicResourceExtension("Accent"),"Dot"));template.Triggers.Add(selected);return template;
 }
 async void LoadUploadPlaylists(ComboBox target,TextBlock status=null,Button retry=null){int profile=profileStamp;target.IsEnabled=false;if(retry!=null){retry.IsEnabled=false;retry.Visibility=Visibility.Collapsed;}string loading=prefs.InterfaceLanguage==1?"Loading account playlists…":prefs.InterfaceLanguage==2?"Cargando playlists de la cuenta…":"Carregando playlists da conta…";target.ToolTip=loading;if(status!=null){status.Text=loading;status.Visibility=Visibility.Visible;}try{var lists=await account.GetPlaylistsAsync();if(profile!=profileStamp)return;foreach(var list in lists){if(target.Items.OfType<ComboBoxItem>().Any(item=>Equals(item.Tag,list.Id)))continue;target.Items.Add(new ComboBoxItem{Content=list.Title,Tag=list.Id});}target.ToolTip=null;if(status!=null)status.Visibility=Visibility.Collapsed;}catch{if(profile!=profileStamp)return;string message=prefs.InterfaceLanguage==1?"Account playlists could not be loaded. You can upload without a playlist.":prefs.InterfaceLanguage==2?"No se pudieron cargar las playlists de la cuenta. Puedes subir sin playlist.":"Não foi possível carregar as playlists da conta. Você pode enviar sem playlist.";target.ToolTip=message;if(status!=null){status.Text=message;status.Visibility=Visibility.Visible;}if(retry!=null)retry.Visibility=Visibility.Visible;}finally{target.IsEnabled=profile==profileStamp;if(retry!=null)retry.IsEnabled=profile==profileStamp;}}
 void CreateUploadPlaylist(ComboBox target,Button createButton){
  ShowPlaylistCreator(target,createButton,created=>{
   if(!target.IsLoaded)return;
   var item=target.Items.OfType<ComboBoxItem>().FirstOrDefault(entry=>Equals(entry.Tag,created.Id));
   if(item==null){item=new ComboBoxItem{Content=created.Title,Tag=created.Id};target.Items.Add(item);}
   target.SelectedItem=item;
  });
 }
 void ShowPlaylistCreator(FrameworkElement target,Button createButton,Action<AccountPlaylist> onCreated){
  int profile=profileStamp, language=prefs.InterfaceLanguage;
  var layer=Window.GetWindow(target);
  if(layer==null||!layer.IsVisible)return;
  var prompt=new Window{Title=Localization.Translate("Criar playlist",language),Width=476};
  var form=new StackPanel{Margin=new Thickness(26,0,26,24)};
  form.Children.Add(new TextBlock{Text=prompt.Title,FontSize=23,FontWeight=FontWeights.SemiBold,Margin=new Thickness(0,0,0,20)});
  form.Children.Add(new TextBlock{Text=language==1?"Playlist name":language==2?"Nombre de la playlist":"Nome da playlist",Margin=new Thickness(0,0,0,8)});
  var name=new TextBox{MaxLength=150,MinHeight=42};
  form.Children.Add(name);
  form.Children.Add(new TextBlock{Text=Localization.Translate("Visibilidade",language),Margin=new Thickness(0,16,0,8)});
  var visibility=new ComboBox{MinHeight=40,ItemsSource=new[]{
   Localization.Translate("Privada",language),Localization.Translate("Não listada",language),Localization.Translate("Pública",language)
  },SelectedIndex=0};
  form.Children.Add(visibility);
  var error=new TextBlock{TextWrapping=TextWrapping.Wrap,Margin=new Thickness(0,10,0,0),Visibility=Visibility.Collapsed};
  error.SetResourceReference(TextBlock.ForegroundProperty,"Muted");
  form.Children.Add(error);
  var buttons=new StackPanel{Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Right,Margin=new Thickness(0,18,0,0)};
  var cancelButton=new Button{Content=Localization.Translate("Cancelar",language),MinWidth=90,Margin=new Thickness(0,0,8,0)};
  var saveButton=new Button{Content=Localization.Translate("Criar",language),MinWidth=100,IsDefault=true,IsEnabled=false};
  saveButton.SetResourceReference(Control.BackgroundProperty,"Accent");
  saveButton.SetResourceReference(Control.ForegroundProperty,"OnAccent");
  buttons.Children.Add(cancelButton);
  buttons.Children.Add(saveButton);
  form.Children.Add(buttons);
  prompt.Content=form;
  bool closed=false,busy=false;
  if(createButton!=null)createButton.IsEnabled=false;
  prompt.Closed+=(s,e)=>{closed=true;if(createButton!=null)createButton.IsEnabled=true;};
  form.Loaded+=(s,e)=>name.Focus();
  name.TextChanged+=(s,e)=>saveButton.IsEnabled=!busy&&!String.IsNullOrWhiteSpace(name.Text);
  cancelButton.Click+=(s,e)=>prompt.Close();
  saveButton.Click+=async(s,e)=>{
   if(closed||busy||String.IsNullOrWhiteSpace(name.Text)||visibility.SelectedIndex<0)return;
   busy=true;
   saveButton.IsEnabled=false;
   error.Visibility=Visibility.Collapsed;
   try{
    if(!await AuthorizeActions()||closed||profile!=profileStamp)return;
    string privacy=new[]{"private","unlisted","public"}[visibility.SelectedIndex];
    var created=await account.CreatePlaylistAsync(name.Text.Trim(),privacy);
    if(profile!=profileStamp)return;
    account.InvalidatePlaylist(created.Id);
    if(!closed){prompt.Close();onCreated(created);VerifyCreatedPrivacy(created,privacy);}
   }catch(Exception ex){
    if(!closed){error.Text=CleanError(ex);error.Visibility=Visibility.Visible;}
   }finally{
    busy=false;
    if(!closed)saveButton.IsEnabled=!String.IsNullOrWhiteSpace(name.Text);
   }
  };
  try{InAppPanels.Show(window,prompt,true);}
  catch(Exception ex){if(createButton!=null)createButton.IsEnabled=true;Toast(CleanError(ex));}
 }

 int pendingTransfers;
 StackPanel uploadNotices;
 sealed class TransferNotice {
  internal Border Card;
  internal TextBlock Label,Detail;
  internal ProgressBar Meter;
  internal bool Dismissed;
 }
 TransferNotice CreateTransferNotice(string name){
  var root=E<Grid>("Root");
  if(uploadNotices==null){
   uploadNotices=new StackPanel();
   var tray=new ScrollViewer{Content=uploadNotices,MaxHeight=300,Width=380,
    HorizontalAlignment=HorizontalAlignment.Right,VerticalAlignment=VerticalAlignment.Bottom,
    VerticalScrollBarVisibility=ScrollBarVisibility.Auto,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled,
    Margin=new Thickness(12,0,18,28),Background=Brushes.Transparent};
   Grid.SetRowSpan(tray,Math.Max(1,root.RowDefinitions.Count));
   Grid.SetColumnSpan(tray,Math.Max(1,root.ColumnDefinitions.Count));
   Panel.SetZIndex(tray,509);root.Children.Add(tray);
  }
  var body=new StackPanel();
  var item=new TransferNotice();
  item.Card=new Border{Child=body,Padding=new Thickness(16,12,14,16),CornerRadius=new CornerRadius(16),
   Margin=new Thickness(2,6,4,2),BorderThickness=new Thickness(1)};
  item.Card.SetResourceReference(Border.BackgroundProperty,"Surface");
  item.Card.SetResourceReference(Border.BorderBrushProperty,"Line");
  var top=new DockPanel();
  var close=new Button{Style=(Style)window.Resources["Round"],FontFamily=Navigation.Icons,Content="\uE5CD",
   Width=26,Height=26,FontSize=17,ToolTip=UpdateLabel("Fechar")};
  close.Click+=(s,e)=>{item.Dismissed=true;uploadNotices.Children.Remove(item.Card);};
  DockPanel.SetDock(close,Dock.Right);top.Children.Add(close);
  item.Label=new TextBlock{VerticalAlignment=VerticalAlignment.Center,FontSize=16,FontWeight=FontWeights.SemiBold,TextWrapping=TextWrapping.Wrap};
  item.Label.SetResourceReference(TextBlock.ForegroundProperty,"Fg");
  top.Children.Add(item.Label);body.Children.Add(top);
  var title=new TextBlock{Text=name,FontSize=13,TextTrimming=TextTrimming.CharacterEllipsis,Margin=new Thickness(0,3,0,8)};
  title.SetResourceReference(TextBlock.ForegroundProperty,"Muted");body.Children.Add(title);
  item.Meter=new ProgressBar{Minimum=0,Maximum=100,Height=6,Template=UploadProgressTemplate(),Foreground=new SolidColorBrush(Color.FromRgb(133,55,239))};
  body.Children.Add(item.Meter);
  item.Detail=new TextBlock{FontSize=13,TextWrapping=TextWrapping.Wrap};
  item.Detail.SetResourceReference(TextBlock.ForegroundProperty,"Muted");body.Children.Add(item.Detail);
  return item;
 }
 void ShowTransfer(TransferNotice item,string message,int? percent,bool final,string detail){
  if(item==null||item.Dismissed||window.Dispatcher.HasShutdownStarted)return;
  item.Label.Text=message+(percent.HasValue?" · "+percent.Value+"%":"");
  item.Detail.Text=detail;
  item.Meter.Visibility=percent.HasValue?Visibility.Visible:Visibility.Collapsed;
  item.Meter.Value=Math.Max(0,Math.Min(100,percent.GetValueOrDefault()));
  if(final)item.Dismissed=true;
  if(!uploadNotices.Children.Contains(item.Card)){
   uploadNotices.Children.Insert(0,item.Card);
   item.Card.BeginAnimation(UIElement.OpacityProperty,new System.Windows.Media.Animation.DoubleAnimation(0,1,TimeSpan.FromMilliseconds(180)));
  }
  if(final){
   var timer=new System.Windows.Threading.DispatcherTimer{Interval=TimeSpan.FromSeconds(8)};
   timer.Tick+=(s,e)=>{timer.Stop();uploadNotices.Children.Remove(item.Card);};timer.Start();
  }
 }
 bool uploadDialogOpen; void UploadVideo(){if(uploadDialogOpen)return;uploadDialogOpen=true;try{ShowUploadVideo();}catch(Exception ex){uploadDialogOpen=false;Toast(CleanError(ex));}} void ShowUploadVideo(){var dialog=BuildUploadVideo();InAppPanels.Show(window,dialog);}Window BuildUploadVideo(bool attachOwner=true){int transferRevision=0;bool sending=false,closed=false,uploaded=false;var dialog=new Window{Owner=attachOwner?window:null,Title="Enviar vídeos",Width=1050,Height=710};var panel=new Grid{Margin=new Thickness(28,0,28,24),Background=Brushes.Transparent};panel.Resources["Accent"]=new SolidColorBrush(Color.FromRgb(126,45,238));panel.Resources["OnAccent"]=Brushes.White;var inputStyle=new Style(typeof(TextBox),(Style)window.Resources[typeof(TextBox)]);var inputBorder=new FrameworkElementFactory(typeof(Border));inputBorder.Name="UploadInputFrame";inputBorder.SetValue(Border.CornerRadiusProperty,new CornerRadius(9));inputBorder.SetValue(Border.BorderThicknessProperty,new Thickness(1));inputBorder.SetResourceReference(Border.BorderBrushProperty,"InputLine");inputBorder.SetResourceReference(Border.BackgroundProperty,"Bg");inputBorder.SetBinding(Border.PaddingProperty,new System.Windows.Data.Binding("Padding"){RelativeSource=System.Windows.Data.RelativeSource.TemplatedParent});var inputHost=new FrameworkElementFactory(typeof(ScrollViewer));inputHost.Name="PART_ContentHost";inputBorder.AppendChild(inputHost);var inputTemplate=new ControlTemplate(typeof(TextBox)){VisualTree=inputBorder};var focused=new Trigger{Property=UIElement.IsKeyboardFocusWithinProperty,Value=true};focused.Setters.Add(new Setter(Border.BorderBrushProperty,new DynamicResourceExtension("Accent"),"UploadInputFrame"));inputTemplate.Triggers.Add(focused);inputStyle.Setters.Add(new Setter(Control.TemplateProperty,inputTemplate));panel.Resources[typeof(TextBox)]=inputStyle;for(int row=0;row<5;row++)panel.RowDefinitions.Add(new RowDefinition{Height=row==3?new GridLength(1,GridUnitType.Star):GridLength.Auto});dialog.Content=panel;panel.Children.Add(new TextBlock{Text="Enviar vídeos",FontSize=24,FontWeight=FontWeights.SemiBold});var landing=new Button{Margin=new Thickness(0,65,0,40),HorizontalAlignment=HorizontalAlignment.Stretch,HorizontalContentAlignment=HorizontalAlignment.Center,Background=Brushes.Transparent,BorderThickness=new Thickness(0),Padding=new Thickness(0),Cursor=System.Windows.Input.Cursors.Hand,ToolTip=Localization.Translate("Selecionar arquivo",prefs.InterfaceLanguage)};System.Windows.Automation.AutomationProperties.SetName(landing,Localization.Translate("Selecionar arquivo",prefs.InterfaceLanguage));var landingPresenter=new FrameworkElementFactory(typeof(ContentPresenter));landingPresenter.SetValue(ContentPresenter.HorizontalAlignmentProperty,HorizontalAlignment.Center);landingPresenter.SetValue(ContentPresenter.VerticalAlignmentProperty,VerticalAlignment.Center);landing.Template=new ControlTemplate(typeof(Button)){VisualTree=landingPresenter};var landingContent=new StackPanel{HorizontalAlignment=HorizontalAlignment.Center};landing.Content=landingContent;Grid.SetRow(landing,1);panel.Children.Add(landing);var icon=new Border{Background=(Brush)window.FindResource("Hover"),Width=128,Height=128,CornerRadius=new CornerRadius(64),Child=new TextBlock{Text="\uE2C6",FontFamily=Navigation.Icons,FontSize=62,HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center}};landingContent.Children.Add(icon);landingContent.Children.Add(new TextBlock{Text="Arraste e solte arquivos de vídeo para enviar",FontSize=17,Margin=new Thickness(0,26,0,24)});var select=landing;var form=new StackPanel{Visibility=Visibility.Collapsed};var steps=new Grid{Height=78,Margin=new Thickness(0,20,0,12),Visibility=Visibility.Collapsed};steps.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(1,GridUnitType.Star)});steps.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(2,GridUnitType.Star)});steps.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(2,GridUnitType.Star)});steps.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(1,GridUnitType.Star)});var stepTrack=new Border{Height=4,CornerRadius=new CornerRadius(2),VerticalAlignment=VerticalAlignment.Bottom,Margin=new Thickness(48,0,48,10)};stepTrack.SetResourceReference(Border.BackgroundProperty,"Line");Grid.SetColumnSpan(stepTrack,4);steps.Children.Add(stepTrack);bool uploadVisibilityStep=false;var stepProgress=new Border{Height=4,CornerRadius=new CornerRadius(2),VerticalAlignment=VerticalAlignment.Bottom,HorizontalAlignment=HorizontalAlignment.Left,Margin=new Thickness(0,0,0,8)};stepProgress.SetResourceReference(Border.BackgroundProperty,"Accent");Grid.SetColumnSpan(stepProgress,4);steps.Children.Add(stepProgress);Action updateSteps=()=>{double inset=steps.ActualWidth*.22;stepTrack.Margin=new Thickness(inset,0,inset,8);stepProgress.Margin=new Thickness(inset,0,0,8);stepProgress.Width=Math.Max(0,steps.ActualWidth-inset*2)*(uploadVisibilityStep?1:.28);};steps.SizeChanged+=(s,e)=>updateSteps();var detailsMark=new Border{Width=36,Height=36,CornerRadius=new CornerRadius(18),BorderThickness=new Thickness(2),HorizontalAlignment=HorizontalAlignment.Center};detailsMark.Child=new TextBlock{Text="1",Foreground=Brushes.White,FontSize=14,FontWeight=FontWeights.SemiBold,HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center};detailsMark.SetResourceReference(Border.BackgroundProperty,"Accent");detailsMark.SetResourceReference(Border.BorderBrushProperty,"Accent");var visibilityMark=new Border{Width=36,Height=36,CornerRadius=new CornerRadius(18),BorderThickness=new Thickness(2),HorizontalAlignment=HorizontalAlignment.Center};var visibilityNumber=new TextBlock{Text="2",FontSize=14,FontWeight=FontWeights.SemiBold,HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center};visibilityNumber.SetResourceReference(TextBlock.ForegroundProperty,"Muted");visibilityMark.Child=visibilityNumber;visibilityMark.SetResourceReference(Border.BackgroundProperty,"Surface");visibilityMark.SetResourceReference(Border.BorderBrushProperty,"Line");var detailsLabel=new TextBlock{Text="Detalhes",FontSize=15,FontWeight=FontWeights.SemiBold,HorizontalAlignment=HorizontalAlignment.Center,Margin=new Thickness(0,0,0,8)};detailsLabel.SetResourceReference(TextBlock.ForegroundProperty,"Accent");var visibilityLabel=new TextBlock{Text="Visibilidade",FontSize=15,FontWeight=FontWeights.Normal,HorizontalAlignment=HorizontalAlignment.Center,Margin=new Thickness(0,0,0,8)};visibilityLabel.SetResourceReference(TextBlock.ForegroundProperty,"Muted");detailsLabel.Margin=new Thickness(12,0,0,0);detailsLabel.VerticalAlignment=VerticalAlignment.Center;detailsLabel.FontSize=17;var detailsContent=new StackPanel{Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center};detailsContent.Children.Add(detailsMark);detailsContent.Children.Add(detailsLabel);visibilityLabel.Margin=new Thickness(12,0,0,0);visibilityLabel.VerticalAlignment=VerticalAlignment.Center;visibilityLabel.FontSize=17;var visibilityContent=new StackPanel{Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center};visibilityContent.Children.Add(visibilityMark);visibilityContent.Children.Add(visibilityLabel);var detailsStep=new Button{Content=detailsContent,Background=Brushes.Transparent,BorderThickness=new Thickness(0),Padding=new Thickness(8,0,8,0),Cursor=System.Windows.Input.Cursors.Hand,HorizontalContentAlignment=HorizontalAlignment.Center};var visibilityStep=new Button{Content=visibilityContent,Background=Brushes.Transparent,BorderThickness=new Thickness(0),Padding=new Thickness(8,0,8,0),Cursor=System.Windows.Input.Cursors.Hand,HorizontalContentAlignment=HorizontalAlignment.Center};foreach(var stepButton in new[]{detailsStep,visibilityStep}){stepButton.FocusVisualStyle=null;var stepPresenter=new FrameworkElementFactory(typeof(ContentPresenter));stepPresenter.SetValue(FrameworkElement.HorizontalAlignmentProperty,HorizontalAlignment.Center);stepPresenter.SetValue(FrameworkElement.VerticalAlignmentProperty,VerticalAlignment.Center);stepButton.Template=new ControlTemplate(typeof(Button)){VisualTree=stepPresenter};}Grid.SetColumn(detailsStep,1);Grid.SetColumn(visibilityStep,2);steps.Children.Add(detailsStep);steps.Children.Add(visibilityStep);Grid.SetRow(steps,2);panel.Children.Add(steps);var editorGrid=new Grid{Visibility=Visibility.Collapsed,Margin=new Thickness(0,18,0,0)};editorGrid.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(2,GridUnitType.Star)});editorGrid.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(1,GridUnitType.Star)});Grid.SetRow(editorGrid,3);panel.Children.Add(editorGrid);var editScroll=new ScrollViewer{Content=form,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled,Margin=new Thickness(0,0,12,0)};editorGrid.Children.Add(editScroll);var previewPanel=new StackPanel();var previewCard=new Border{CornerRadius=new CornerRadius(12),Padding=new Thickness(16),BorderThickness=new Thickness(1),Child=previewPanel};previewCard.SetResourceReference(Border.BorderBrushProperty,"Line");previewCard.SetResourceReference(Border.BackgroundProperty,"Surface");var previewScroll=new ScrollViewer{Content=previewCard,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled};Grid.SetColumn(previewScroll,1);editorGrid.Children.Add(previewScroll);var preview=new MediaElement{LoadedBehavior=MediaState.Manual,UnloadedBehavior=MediaState.Close,Stretch=Stretch.Uniform};var previewStage=new Grid{Height=175,Background=Brushes.Black,ClipToBounds=true};previewStage.Children.Add(preview);
var poster=new Image{Stretch=Stretch.Uniform,IsHitTestVisible=false};
previewStage.Children.Add(poster);
var posterCancel=new CancellationTokenSource();ImageSource generatedPoster=null;
ConfigureUploadEditor(editorGrid,editScroll,previewScroll,previewStage);var processingText=new TextBlock{Foreground=Brushes.White,FontSize=12,FontWeight=FontWeights.SemiBold,TextAlignment=TextAlignment.Center,TextWrapping=TextWrapping.Wrap,Margin=new Thickness(12)};var processingProgress=new ProgressBar{Minimum=0,Maximum=100,Height=6,Margin=new Thickness(0,10,0,0),IsIndeterminate=true};processingProgress.SetResourceReference(Control.ForegroundProperty,"Accent");var processingContent=new StackPanel{VerticalAlignment=VerticalAlignment.Center,HorizontalAlignment=HorizontalAlignment.Stretch,MaxWidth=250};processingContent.Children.Add(processingText);processingContent.Children.Add(processingProgress);var processingOverlay=new Border{Background=new SolidColorBrush(Color.FromArgb(209,16,16,16)),VerticalAlignment=VerticalAlignment.Bottom,CornerRadius=new CornerRadius(0,0,10,10),Visibility=Visibility.Collapsed,Child=processingContent};previewStage.Children.Add(processingOverlay);previewPanel.Children.Add(new TextBlock{Text=(prefs.InterfaceLanguage==1?"Video preview":prefs.InterfaceLanguage==2?"Vista previa del vídeo":"Prévia do vídeo"),FontSize=17,FontWeight=FontWeights.SemiBold,Margin=new Thickness(0,0,0,12)});previewPanel.Children.Add(new Border{Background=Brushes.Black,CornerRadius=new CornerRadius(10),ClipToBounds=true,Child=previewStage});var previewControls=new Grid{Margin=new Thickness(0,8,0,0)};previewControls.ColumnDefinitions.Add(new ColumnDefinition{Width=GridLength.Auto});previewControls.ColumnDefinitions.Add(new ColumnDefinition());previewControls.ColumnDefinitions.Add(new ColumnDefinition{Width=GridLength.Auto});previewPanel.Children.Add(previewControls);var previewPlay=new Button{Content=UploadPreviewIcon(false),ToolTip=Localization.Translate("Reproduzir prévia",prefs.InterfaceLanguage),Width=30,Height=32,Padding=new Thickness(0),Background=Brushes.Transparent,IsEnabled=false};previewControls.Children.Add(previewPlay);var previewSeek=new Slider{Minimum=0,Maximum=1,IsEnabled=false,Margin=new Thickness(8,0,8,0),Template=MiniVolumeTemplate()};Grid.SetColumn(previewSeek,1);previewControls.Children.Add(previewSeek);var previewTime=new TextBlock{Text="0:00 / 0:00",FontSize=12,HorizontalAlignment=HorizontalAlignment.Right};previewTime.SetResourceReference(TextBlock.ForegroundProperty,"Muted");previewTime.VerticalAlignment=VerticalAlignment.Center;Grid.SetColumn(previewTime,2);previewControls.Children.Add(previewTime);bool previewSync=false;var previewClock=new System.Windows.Threading.DispatcherTimer{Interval=TimeSpan.FromMilliseconds(250)};previewClock.Tick+=(s,e)=>{if(closed)return;double total=preview.NaturalDuration.HasTimeSpan?preview.NaturalDuration.TimeSpan.TotalSeconds:0;previewSync=true;previewSeek.Maximum=Math.Max(1,total);previewSeek.Value=Math.Min(previewSeek.Maximum,preview.Position.TotalSeconds);previewSync=false;previewTime.Text=UploadTime(preview.Position)+" / "+UploadTime(TimeSpan.FromSeconds(total));};previewSeek.ValueChanged+=(s,e)=>{if(!previewSync&&previewSeek.IsEnabled)preview.Position=TimeSpan.FromSeconds(previewSeek.Value);};preview.MediaOpened+=(s,e)=>{previewSeek.IsEnabled=preview.NaturalDuration.HasTimeSpan;previewClock.Start();};bool previewPlaying=false;Action resetPreview=()=>{previewPlaying=false;poster.Visibility=Visibility.Visible;previewPlay.Content=UploadPreviewIcon(false);previewPlay.ToolTip=Localization.Translate("Reproduzir prévia",prefs.InterfaceLanguage);};
preview.MediaEnded+=(s,e)=>{resetPreview();preview.Position=TimeSpan.Zero;preview.Pause();};preview.MediaFailed+=(s,e)=>{if(closed)return;resetPreview();processingOverlay.Visibility=Visibility.Visible;processingProgress.Visibility=Visibility.Collapsed;processingText.Text=prefs.InterfaceLanguage==1?"Local preview unavailable":prefs.InterfaceLanguage==2?"Vista previa local no disponible":"Prévia local indisponível";previewPlay.IsEnabled=false;previewSeek.IsEnabled=false;previewClock.Stop();};previewPlay.Click+=(s,e)=>{if(previewPlaying)preview.Pause();else{poster.Visibility=Visibility.Collapsed;preview.Play();}previewPlaying=!previewPlaying;previewPlay.Content=UploadPreviewIcon(previewPlaying);previewPlay.ToolTip=Localization.Translate(previewPlaying?"Pausar prévia":"Reproduzir prévia",prefs.InterfaceLanguage);};previewPanel.Children.Add(new TextBlock{Text=(prefs.InterfaceLanguage==1?"Video link":prefs.InterfaceLanguage==2?"Enlace del vídeo":"Link do vídeo"),FontSize=14,FontWeight=FontWeights.SemiBold,Margin=new Thickness(0,18,0,8)});var linkRow=new Grid();linkRow.ColumnDefinitions.Add(new ColumnDefinition());linkRow.ColumnDefinitions.Add(new ColumnDefinition{Width=GridLength.Auto});previewPanel.Children.Add(linkRow);var videoLink=new TextBox{IsReadOnly=true,Text="",TextWrapping=TextWrapping.Wrap,FontSize=12,MinHeight=42,Padding=new Thickness(10,8,10,8)};linkRow.Children.Add(videoLink);var copyLink=new Button{Content=prefs.InterfaceLanguage==1?"Copy":prefs.InterfaceLanguage==2?"Copiar":"Copiar",ToolTip=Localization.Translate("Copiar link",prefs.InterfaceLanguage),IsEnabled=false,Margin=new Thickness(6,0,0,0),VerticalAlignment=VerticalAlignment.Center,Height=38,Padding=new Thickness(12,6,12,6)};Grid.SetColumn(copyLink,1);linkRow.Children.Add(copyLink);copyLink.Click+=(s,e)=>{try{Clipboard.SetText(videoLink.Text);}catch{}};var filename=new TextBlock{TextWrapping=TextWrapping.Wrap,FontSize=12,Margin=new Thickness(0)};previewPanel.Children.Add(new TextBlock{Text=prefs.InterfaceLanguage==1?"Selected file":prefs.InterfaceLanguage==2?"Archivo seleccionado":"Arquivo selecionado",FontSize=12,Margin=new Thickness(0,18,0,0)});var fileCard=new Border{CornerRadius=new CornerRadius(8),Padding=new Thickness(12),BorderThickness=new Thickness(1),Margin=new Thickness(0,8,0,0),Child=filename};fileCard.SetResourceReference(Border.BackgroundProperty,"Hover");fileCard.SetResourceReference(Border.BorderBrushProperty,"Line");var fileRow=new Grid();fileRow.ColumnDefinitions.Add(new ColumnDefinition{Width=GridLength.Auto});fileRow.ColumnDefinitions.Add(new ColumnDefinition());var fileSymbol=UploadFormIcon("M3,1 L15,1 L22,8 L22,27 L3,27 Z M15,1 L15,8 L22,8",23);fileSymbol.VerticalAlignment=VerticalAlignment.Top;fileRow.Children.Add(fileSymbol);fileCard.Child=null;Grid.SetColumn(filename,1);filename.Margin=new Thickness(12,0,0,0);fileRow.Children.Add(filename);fileCard.Child=fileRow;previewPanel.Children.Add(fileCard);Func<string,TextBox> field=label=>{form.Children.Add(new TextBlock{Text=label,FontSize=14,FontWeight=FontWeights.SemiBold,Margin=new Thickness(0,18,0,8)});var box=new TextBox{MinHeight=48,Padding=new Thickness(14,10,14,10),FontSize=14};form.Children.Add(box);return box;};var title=field("Título (obrigatório)");title.MaxLength=100;var description=field("Descrição");description.AcceptsReturn=true;description.Height=128;description.TextWrapping=TextWrapping.Wrap;description.VerticalScrollBarVisibility=ScrollBarVisibility.Auto;description.MaxLength=5000;var tags=field("Tags (separadas por vírgula)");form.Children.Add(new TextBlock{Text="Playlist",Margin=new Thickness(0,14,0,6)});var uploadPlaylist=new ComboBox{SelectedValuePath="Tag",MinHeight=42};uploadPlaylist.Items.Add(new ComboBoxItem{Content=Localization.Translate("Nenhuma",prefs.InterfaceLanguage),Tag=""});uploadPlaylist.SelectedIndex=0;var playlistRow=new Grid{Margin=new Thickness(0,0,0,0)};playlistRow.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(1,GridUnitType.Star)});playlistRow.ColumnDefinitions.Add(new ColumnDefinition{Width=GridLength.Auto});playlistRow.Children.Add(uploadPlaylist);var createPlaylistButton=new Button{Content=Localization.Translate("Criar playlist",prefs.InterfaceLanguage),MinWidth=132,Height=42,Margin=new Thickness(10,0,0,0),Cursor=System.Windows.Input.Cursors.Hand};Grid.SetColumn(createPlaylistButton,1);playlistRow.Children.Add(createPlaylistButton);createPlaylistButton.Click+=(s,e)=>CreateUploadPlaylist(uploadPlaylist,createPlaylistButton);form.Children.Add(playlistRow);var playlistStatus=new TextBlock{FontSize=12,TextWrapping=TextWrapping.Wrap,Margin=new Thickness(0,6,0,0)};playlistStatus.SetResourceReference(TextBlock.ForegroundProperty,"Muted");form.Children.Add(playlistStatus);var playlistRetry=new Button{Content=prefs.InterfaceLanguage==1?"Reload playlists":prefs.InterfaceLanguage==2?"Recargar playlists":"Recarregar playlists",HorizontalAlignment=HorizontalAlignment.Left,Padding=new Thickness(10,5,10,5),Margin=new Thickness(0,5,0,0),Visibility=Visibility.Collapsed};form.Children.Add(playlistRetry);playlistRetry.Click+=(s,e)=>LoadUploadPlaylists(uploadPlaylist,playlistStatus,playlistRetry);LoadUploadPlaylists(uploadPlaylist,playlistStatus,playlistRetry);form.Children.Add(new TextBlock{Text="Miniatura",FontSize=17,FontWeight=FontWeights.SemiBold,Margin=new Thickness(0,22,0,4)});var thumbnailHint=new TextBlock{Text="Sem miniatura personalizada, o YouTube usa um quadro do vídeo.",TextWrapping=TextWrapping.Wrap,FontSize=12};thumbnailHint.SetResourceReference(TextBlock.ForegroundProperty,"Muted");form.Children.Add(thumbnailHint);string thumbnailFile=null;var thumbnailLabel=new TextBlock{Text=Localization.Translate("Anexar miniatura",prefs.InterfaceLanguage),VerticalAlignment=VerticalAlignment.Center};var thumbnailContent=new StackPanel{Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Center};var attachmentIcon=UploadFormIcon("M8,16 L16,8 A3,3 0 0 0 12,4 L4,12 A5,5 0 0 0 11,19 L20,10 M7,15 L15,7",20);attachmentIcon.Margin=new Thickness(0,0,9,0);thumbnailContent.Children.Add(attachmentIcon);thumbnailContent.Children.Add(thumbnailLabel);var thumbnail=new Button{Content=thumbnailContent,Style=(Style)window.Resources["Login"],MinWidth=190,Height=44,Padding=new Thickness(16,8,16,8),HorizontalAlignment=HorizontalAlignment.Left,Margin=new Thickness(0,14,0,0),Cursor=System.Windows.Input.Cursors.Hand};form.Children.Add(thumbnail);var thumbnailPreview=new Image{MaxHeight=140,MaxWidth=250,Stretch=Stretch.Uniform,HorizontalAlignment=HorizontalAlignment.Left,Margin=new Thickness(0,10,0,0)};form.Children.Add(thumbnailPreview);thumbnail.Click+=async(s,e)=>{if(closed||sending||uploaded)return;thumbnail.IsEnabled=false;try{var pickerWindow=Window.GetWindow(panel)??window;var selected=await UploadFilePicker.OpenAsync(pickerWindow,Localization.Translate("Selecionar miniatura",prefs.InterfaceLanguage),Localization.Translate("Imagens JPG ou PNG",prefs.InterfaceLanguage)+"|*.jpg;*.jpeg;*.png");if(!closed&&!sending&&!uploaded&&selected!=null){var info=new FileInfo(selected);if(info.Length>2*1024*1024)throw new InvalidOperationException("Escolha uma miniatura de até 2 MB.");var bitmap=new System.Windows.Media.Imaging.BitmapImage();bitmap.BeginInit();bitmap.CacheOption=System.Windows.Media.Imaging.BitmapCacheOption.OnLoad;bitmap.UriSource=new Uri(selected);bitmap.DecodePixelWidth=400;bitmap.EndInit();bitmap.Freeze();poster.Source=thumbnailPreview.Source=bitmap;thumbnailFile=selected;thumbnailLabel.Text=Path.GetFileName(selected);thumbnail.ToolTip=Path.GetFileName(selected);}}catch(Exception ex){Toast(CleanError(ex));}finally{if(!closed)thumbnail.IsEnabled=!sending&&!uploaded;}};form.Children.Add(new TextBlock{Text="Visibilidade",Margin=new Thickness(0,14,0,6)});var privacy=new ComboBox{ItemsSource=new[]{"Privado","Não listado","Público"},SelectedIndex=0};var privacyOptions=new StackPanel();string privacyGroup="UploadPrivacy"+Guid.NewGuid().ToString("N");string[] privacyNames={"Privado","Não listado","Público"};string[] privacyDescriptions={"Somente você e as pessoas escolhidas podem assistir.","Qualquer pessoa com o link pode assistir.","Qualquer pessoa pode assistir."};for(int option=0;option<3;option++){int choice=option;var label=new StackPanel();label.Children.Add(new TextBlock{Text=privacyNames[option],FontSize=16,FontWeight=FontWeights.SemiBold});var note=new TextBlock{Text=privacyDescriptions[option],TextWrapping=TextWrapping.Wrap,Margin=new Thickness(0,5,0,0),FontSize=12};note.SetResourceReference(TextBlock.ForegroundProperty,"Muted");label.Children.Add(note);var optionRow=new DockPanel();var optionIcon=UploadFormIcon(new[]{"M7,10 V7 A5,5 0 0 1 17,7 V10 M5,10 H19 V21 H5 Z M12,14 V17","M10,7 L12,5 A5,5 0 0 1 19,12 L17,14 M14,17 L12,19 A5,5 0 0 1 5,12 L7,10 M8,16 L16,8","M12,2 A10,10 0 1 1 12,22 A10,10 0 1 1 12,2 M12,2 C5,7 5,17 12,22 C19,17 19,7 12,2 M2,12 H22"}[option],27);optionIcon.Margin=new Thickness(0,0,18,0);optionRow.Children.Add(optionIcon);optionRow.Children.Add(label);var radio=new RadioButton{Content=optionRow,Template=UploadPrivacyTemplate(),GroupName=privacyGroup,IsChecked=option==0,Margin=new Thickness(0,0,0,14),HorizontalContentAlignment=HorizontalAlignment.Stretch,Cursor=System.Windows.Input.Cursors.Hand};radio.SetResourceReference(Control.ForegroundProperty,"Fg");radio.Checked+=(sender,args)=>privacy.SelectedIndex=choice;privacyOptions.Children.Add(radio);}var privacyCard=new Border{Child=privacyOptions,CornerRadius=new CornerRadius(16),BorderThickness=new Thickness(0)};privacyCard.SetResourceReference(Border.BorderBrushProperty,"Line");form.Children.Add(privacyCard);form.Children.Add(new TextBlock{Text="Este vídeo é conteúdo para crianças?",Margin=new Thickness(0,14,0,6)});var audience=new ComboBox{ItemsSource=new[]{"Selecione uma opção","Sim, é conteúdo para crianças","Não é conteúdo para crianças"},SelectedIndex=0};form.Children.Add(audience);form.Children.Add(new TextBlock{Text="Categoria",Margin=new Thickness(0,14,0,6)});var category=new ComboBox{ItemsSource=new[]{"Pessoas e blogs","Música","Jogos","Educação","Entretenimento","Ciência e tecnologia"},SelectedIndex=0};form.Children.Add(category);form.Children.Add(new TextBlock{Text="Idioma do vídeo",Margin=new Thickness(0,14,0,6)});var language=new ComboBox{ItemsSource=new[]{"Português","English","Español"},SelectedIndex=prefs.InterfaceLanguage};form.Children.Add(language);form.Children.Add(new TextBlock{Text="Data da gravação",Margin=new Thickness(0,12,0,6)});var recordingDate=new DatePicker{MinHeight=44,FontSize=14,Padding=new Thickness(12,6,12,6),Background=(Brush)window.FindResource("Surface"),Foreground=(Brush)window.FindResource("Fg"),BorderBrush=(Brush)window.FindResource("Line"),BorderThickness=new Thickness(1),HorizontalAlignment=HorizontalAlignment.Stretch};var dateTextStyle=new Style(typeof(System.Windows.Controls.Primitives.DatePickerTextBox));dateTextStyle.Setters.Add(new Setter(Control.ForegroundProperty,new DynamicResourceExtension("Fg")));var dateFrame=new FrameworkElementFactory(typeof(Border));dateFrame.SetResourceReference(Border.BackgroundProperty,"Surface");dateFrame.SetValue(Border.PaddingProperty,new Thickness(8,4,8,4));var dateText=new FrameworkElementFactory(typeof(ScrollViewer));dateText.Name="PART_ContentHost";dateFrame.AppendChild(dateText);dateTextStyle.Setters.Add(new Setter(Control.TemplateProperty,new ControlTemplate(typeof(System.Windows.Controls.Primitives.DatePickerTextBox)){VisualTree=dateFrame}));recordingDate.Resources[typeof(System.Windows.Controls.Primitives.DatePickerTextBox)]=dateTextStyle;form.Children.Add(recordingDate);var visibilityFields=new System.Collections.Generic.List<UIElement>{form.Children[form.Children.IndexOf(privacyCard)-1],privacyCard};var detailsFields=form.Children.Cast<UIElement>().Except(visibilityFields).ToList();var back=new Button{Content=Localization.Translate("Cancelar",prefs.InterfaceLanguage),MinWidth=110,Height=46,HorizontalAlignment=HorizontalAlignment.Left,Margin=new Thickness(0,14,0,0)};Button send=null;var rights=ProjectNotice.UploadNotice(prefs.InterfaceLanguage,prefs.Light);rights.Visibility=Visibility.Collapsed;
   bool visibilityActive=false;Action<bool> showVisibility=active=>{visibilityActive=active;rights.Visibility=active?Visibility.Visible:Visibility.Collapsed;uploadVisibilityStep=active;updateSteps();back.Content=Localization.Translate(active?"Voltar":"Cancelar",prefs.InterfaceLanguage);if(send!=null)send.Content=Localization.Translate(active?"Enviar vídeo":"Próximo",prefs.InterfaceLanguage);foreach(var item in detailsFields)item.Visibility=active?Visibility.Collapsed:Visibility.Visible;foreach(var item in visibilityFields)item.Visibility=active?Visibility.Visible:Visibility.Collapsed;detailsLabel.SetResourceReference(TextBlock.ForegroundProperty,active?"Muted":"Accent");visibilityLabel.SetResourceReference(TextBlock.ForegroundProperty,active?"Accent":"Muted");detailsLabel.FontWeight=active?FontWeights.Normal:FontWeights.SemiBold;visibilityLabel.FontWeight=active?FontWeights.SemiBold:FontWeights.Normal;((TextBlock)detailsMark.Child).Text=active?"✓":"1";((TextBlock)detailsMark.Child).SetResourceReference(TextBlock.ForegroundProperty,active?"Accent":"OnAccent");detailsMark.SetResourceReference(Border.BackgroundProperty,active?"Surface":"Accent");detailsMark.SetResourceReference(Border.BorderBrushProperty,active?"Line":"Accent");visibilityNumber.SetResourceReference(TextBlock.ForegroundProperty,active?"OnAccent":"Muted");visibilityMark.SetResourceReference(Border.BackgroundProperty,active?"Accent":"Surface");visibilityMark.SetResourceReference(Border.BorderBrushProperty,active?"Accent":"Line");};detailsStep.Click+=(s,e)=>showVisibility(false);visibilityStep.Click+=(s,e)=>showVisibility(true);var uploadFooter=new StackPanel{Visibility=Visibility.Collapsed,Margin=new Thickness(0,12,0,0)};Grid.SetRow(uploadFooter,4);panel.Children.Add(uploadFooter);var progress=new ProgressBar{Height=8,Maximum=1,Visibility=Visibility.Collapsed,Margin=new Thickness(0,12,0,8),Foreground=new SolidColorBrush(Color.FromRgb(132,54,242)),Template=UploadProgressTemplate()};uploadFooter.Children.Add(new Border{Height=1,Background=(Brush)window.FindResource("Line")});var uploadPercent=new TextBlock{Text="0%",FontSize=12,MinWidth=42,TextAlignment=TextAlignment.Right,VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(8,2,0,0)};
   uploadPercent.SetResourceReference(TextBlock.ForegroundProperty,"Fg");
   var uploadMeter=new DockPanel{Visibility=Visibility.Collapsed};
   DockPanel.SetDock(uploadPercent,Dock.Right);
   uploadMeter.Children.Add(uploadPercent);
   uploadMeter.Children.Add(progress);
   uploadFooter.Children.Add(uploadMeter);var status=new TextBlock{TextWrapping=TextWrapping.Wrap};uploadFooter.Children.Add(status);uploadFooter.Children.Add(rights);send=new Button{Content="Próximo",Background=(Brush)panel.FindResource("Accent"),Foreground=(Brush)panel.FindResource("OnAccent"),BorderThickness=new Thickness(0),MinWidth=150,Height=46,Padding=new Thickness(24,10,24,10),FontWeight=FontWeights.SemiBold,HorizontalAlignment=HorizontalAlignment.Right,Margin=new Thickness(0,14,0,0),Cursor=System.Windows.Input.Cursors.Hand};var footerActions=new Grid();footerActions.Children.Add(back);footerActions.Children.Add(send);uploadFooter.Children.Add(footerActions);back.Click+=(s,e)=>{if(sending)return;if(visibilityActive)showVisibility(false);else dialog.Close();};string file=null;var cancel=new CancellationTokenSource();Action<string> choose=async value=>{if(closed||sending||uploaded||String.IsNullOrWhiteSpace(value))return;if(!UploadFilePicker.IsSupportedVideo(value)){Toast(Localization.Translate("Escolha um arquivo de vídeo compatível.",prefs.InterfaceLanguage));return;}FileInfo picked;try{picked=new FileInfo(value);if(!picked.Exists||picked.Length<=0){Toast(Localization.Translate("O arquivo selecionado está vazio ou indisponível.",prefs.InterfaceLanguage));return;}}catch{Toast(Localization.Translate("Não foi possível acessar o arquivo selecionado.",prefs.InterfaceLanguage));return;}file=picked.FullName;filename.Text=Path.GetFileName(file);title.Text=Path.GetFileNameWithoutExtension(file);landing.Visibility=Visibility.Collapsed;form.Visibility=Visibility.Visible;editorGrid.Visibility=Visibility.Visible;steps.Visibility=Visibility.Visible;uploadFooter.Visibility=Visibility.Visible;showVisibility(false);PostUi(window.Dispatcher,()=>{if(closed)return;editScroll.ScrollToTop();previewScroll.ScrollToTop();title.Focus();title.CaretIndex=title.Text.Length;},System.Windows.Threading.DispatcherPriority.Loaded);
posterCancel.Cancel();posterCancel.Dispose();posterCancel=new CancellationTokenSource();
var posterToken=posterCancel.Token;
if(thumbnailFile==null){
 poster.Source=null;generatedPoster=null;
 var frame=await ReadUploadPosterAsync(file,posterToken);
 if(!closed&&!posterToken.IsCancellationRequested){generatedPoster=frame;if(thumbnailFile==null&&poster.Source==null)poster.Source=frame;}
}
};select.Click+=async(s,e)=>{select.IsEnabled=false;try{var pickerWindow=Window.GetWindow(panel)??window;var selected=await UploadFilePicker.OpenAsync(pickerWindow,Localization.Translate("Selecionar vídeo",prefs.InterfaceLanguage),UploadFilePicker.VideoFilter(Localization.Translate("Vídeos",prefs.InterfaceLanguage)));if(!closed)choose(selected);}catch(Exception ex){if(!closed)status.Text=CleanError(ex);}finally{if(!closed)select.IsEnabled=true;}};UploadFilePicker.EnableVideoDrop(panel,choose);TransferNotice notice=null;
 int percent=0;
 string progressId=null;
 Action showBackground=()=>{
  if(!closed||notice==null||!sending||notice.Dismissed)return;
  var info=UploadProcessingTracker.Find(progressId);
  ShowTransfer(notice,UpdateLabel(uploaded?"Processando no YouTube":"Enviando…"),
   uploaded?(info==null?null:info.PercentComplete):(int?)percent,false,"");
 };
 dialog.Closed+=(s,e)=>{uploadDialogOpen=false;closed=true;showBackground();posterCancel.Cancel();posterCancel.Dispose();previewClock.Stop();preview.Close();if(!sending)cancel.Dispose();};send.Click+=async(s,e)=>{if(closed||sending||uploaded)return;if(!AccountService.ValidDescription(description.Text)){
    showVisibility(false);
    status.Text=prefs.InterfaceLanguage==1?"Shorten the description to 5,000 UTF-8 bytes.":prefs.InterfaceLanguage==2?"Reduce la descripción a 5000 bytes en UTF-8.":"Reduza a descrição para até 5.000 bytes em UTF-8.";
    description.Focus();description.BringIntoView();return;
   }
   status.Text="";
   if(!visibilityActive){showVisibility(true);send.Content=Localization.Translate("Enviar vídeo",prefs.InterfaceLanguage);return;}if(file==null||String.IsNullOrWhiteSpace(title.Text)||audience.SelectedIndex==0){status.Text=Localization.Translate("Preencha o título e selecione o público.",prefs.InterfaceLanguage);return;}int attempt=++transferRevision;
 if(installingUpdate)return;
 int startProfile=profileStamp;
 string selectedList=Convert.ToString(uploadPlaylist.SelectedValue);
 bool counted=false;
 percent=0;notice=null;progressId=null;
 sending=true;progress.Value=0;progress.Visibility=Visibility.Visible;uploadMeter.Visibility=Visibility.Visible;uploadPercent.Text="0%";send.IsEnabled=false;privacyCard.IsEnabled=false;foreach(var input in detailsFields.Concat(visibilityFields).OfType<Control>())input.IsEnabled=false;detailsStep.IsEnabled=visibilityStep.IsEnabled=false;try{if(!await AuthorizeActions())return;cancel.Token.ThrowIfCancellationRequested();if(closed||installingUpdate||profileStamp!=startProfile)return;
 var source=actions;
 notice=CreateTransferNotice(title.Text);
 pendingTransfers++;counted=true;
 status.Text=Localization.Translate("Enviando…",prefs.InterfaceLanguage);processingOverlay.Visibility=Visibility.Visible;processingProgress.IsIndeterminate=false;processingProgress.Value=0;processingText.Text=Localization.Translate("Enviando…",prefs.InterfaceLanguage);string requestedPrivacy=new[]{"private","unlisted","public"}[privacy.SelectedIndex];string uploadedId=await source.UploadAsync(file,title.Text,description.Text,requestedPrivacy,audience.SelectedIndex==1,tags.Text.Split(',').Select(x=>x.Trim()).Where(x=>x.Length>0).ToArray(),new Progress<double>(p=>{if(uploaded||!sending||attempt!=transferRevision||profileStamp!=startProfile)return;
 if(!double.IsNaN(p)&&!double.IsInfinity(p))percent=Math.Max(percent,(int)Math.Round(Math.Max(0,Math.Min(.99,p))*100));
 if(closed){showBackground();return;}PaintUploadTransfer(progress,uploadPercent,p,false);processingProgress.Value=progress.Value*100;processingText.Text=Localization.Translate("Enviando…",prefs.InterfaceLanguage);status.Text=Localization.Translate("Enviando…",prefs.InterfaceLanguage);}),cancel.Token,new[]{"22","10","20","27","24","28"}[category.SelectedIndex],new[]{"pt-BR","en-US","es-ES"}[language.SelectedIndex],recordingDate.SelectedDate);uploaded=true;progressId=uploadedId;
 if(startProfile!=profileStamp)throw new OperationCanceledException();
 showBackground();if(!closed)PaintUploadTransfer(progress,uploadPercent,1,true);UploadProcessingTracker.Update(uploadedId,new UploadProcessingInfo{Status="processing"});Action<string,UploadProcessingInfo> processingUi=(changedId,info)=>{if(changedId!=uploadedId||info==null)return;Action paintProcessing=async ()=>{if(startProfile!=profileStamp)return;if(closed){showBackground();return;}processingProgress.IsIndeterminate=!info.PercentComplete.HasValue;if(info.PercentComplete.HasValue)processingProgress.Value=info.PercentComplete.Value;processingText.Text=Localization.Translate("Processando no YouTube",prefs.InterfaceLanguage)+(info.PercentComplete.HasValue?" · "+info.PercentComplete.Value.ToString(System.Globalization.CultureInfo.InvariantCulture)+"%":"");
 if(thumbnailFile==null&&NativeBackend.IsThumbnailUrl(info.ThumbnailUrl)){
  ImageSource cover;try{cover=await ImageAssets.Load(info.ThumbnailUrl);}catch{return;}
  var latestCover=UploadProcessingTracker.Find(uploadedId);
  if(!closed&&cover!=null&&latestCover!=null&&latestCover.ThumbnailUrl==info.ThumbnailUrl)poster.Source=cover;
 }
};if(window.Dispatcher.CheckAccess())paintProcessing();else window.Dispatcher.BeginInvoke(paintProcessing);};UploadProcessingTracker.Changed+=processingUi;var processingTask=TrackUploadedProcessing(uploadedId,source);ObserveUiTask(ReleaseProcessingUiAsync(processingTask,processingUi),"upload.monitor");if(!closed){processingProgress.IsIndeterminate=true;processingText.Text=Localization.Translate("Processando no YouTube",prefs.InterfaceLanguage);videoLink.Text="https://www.youtube.com/watch?v="+uploadedId;copyLink.IsEnabled=true;}string followupWarning="";if(startProfile==profileStamp&&!String.IsNullOrEmpty(selectedList))try{await source.AddUploadedVideoToPlaylistAsync(selectedList,uploadedId);}catch(Exception extra){followupWarning=CleanError(extra);}try{
 string selectedThumbnail=thumbnailFile;
 string generatedFile=null;
 try{
  if(selectedThumbnail==null){
   var frame=generatedPoster??await ReadUploadPosterAsync(file,cancel.Token);
   if(frame is System.Windows.Media.Imaging.BitmapSource){
    generatedFile=Path.Combine(Path.GetTempPath(),"InfinityTube-"+Guid.NewGuid().ToString("N")+".jpg");
    var jpeg=new System.Windows.Media.Imaging.JpegBitmapEncoder{QualityLevel=88};
    jpeg.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create((System.Windows.Media.Imaging.BitmapSource)frame));
    using(var output=File.Create(generatedFile))jpeg.Save(output);
    UploadPosterCache.Keep(uploadedId,generatedFile);
    selectedThumbnail=generatedFile;
   }
  }
  if(startProfile!=profileStamp)throw new OperationCanceledException();if(selectedThumbnail!=null)await source.SetVideoThumbnailAsync(uploadedId,selectedThumbnail,cancel.Token);
 }finally{if(generatedFile!=null)try{File.Delete(generatedFile);}catch(IOException){}catch(UnauthorizedAccessException){}}
}catch(OperationCanceledException){throw;}catch(Exception extra){followupWarning+=(followupWarning.Length==0?"":"\n")+CleanError(extra);}if(!closed){status.Text=Localization.Translate("Vídeo enviado. O YouTube está processando o arquivo.",prefs.InterfaceLanguage)+(followupWarning.Length==0?"":"\n"+followupWarning);send.Content=Localization.Translate("Enviado",prefs.InterfaceLanguage);}
 pendingTransfers--;counted=false;
 var processingResult=await processingTask;
 if(startProfile!=profileStamp)throw new OperationCanceledException();
 var state=processingResult==null?"":(processingResult.Status??"").Trim().ToLowerInvariant();
 if(closed){
  bool ok=state=="succeeded";
  bool failed=state=="failed"||state=="terminated";
  string finished=ok?OwnVideoText("Vídeo processado","Video processed","Vídeo procesado"):
   failed?UpdateLabel("O YouTube não conseguiu processar este vídeo."):
   OwnVideoText("Processamento não confirmado","Processing not confirmed","Procesamiento sin confirmar");
  int actual=Array.IndexOf(new[]{"private","unlisted","public"},processingResult==null?null:processingResult.Privacy);
  string detail=actual<0?"":UpdateLabel(privacyNames[actual]);
  if(actual>=0&&processingResult.Privacy!=requestedPrivacy)detail=OwnVideoText("Visibilidade alterada","Visibility changed","Visibilidad modificada")+" · "+detail;
  if(followupWarning.Length>0)detail+="\n"+followupWarning;
  ShowTransfer(notice,finished,ok?(int?)100:null,true,detail);
 }else{if(state=="succeeded"){processingProgress.IsIndeterminate=false;processingProgress.Value=100;processingOverlay.Visibility=Visibility.Collapsed;preview.Source=new Uri(file);previewPlay.IsEnabled=true;status.Text=Localization.Translate("Processamento concluído. Prévia disponível.",prefs.InterfaceLanguage);}else if(state=="failed"||state=="terminated"){processingProgress.IsIndeterminate=false;processingProgress.Visibility=Visibility.Collapsed;processingText.Text=Localization.Translate("O YouTube não conseguiu processar este vídeo.",prefs.InterfaceLanguage);status.Text=processingText.Text;}else{processingProgress.Visibility=Visibility.Collapsed;processingText.Text=prefs.InterfaceLanguage==1?"Processing status unavailable":prefs.InterfaceLanguage==2?"Estado de procesamiento no disponible":"Estado de processamento indisponível";status.Text=processingText.Text;}
if(state=="succeeded"){
 int actual=Array.IndexOf(new[]{"private","unlisted","public"},processingResult.Privacy);
 if(actual<0)status.Text+="\n"+OwnVideoText("Visibilidade não confirmada pelo YouTube.","Visibility not confirmed by YouTube.","YouTube no confirmó la visibilidad.");
 else{
  var value=Localization.Translate(privacyNames[actual],prefs.InterfaceLanguage);
  status.Text+="\n"+(requestedPrivacy==processingResult.Privacy?
   OwnVideoText("Visibilidade no YouTube","Visibility on YouTube","Visibilidad en YouTube"):
   OwnVideoText("Atenção, o YouTube aplicou outra visibilidade","YouTube applied a different visibility","YouTube aplicó otra visibilidad"))+" · "+value;
 }
}
if(followupWarning.Length>0)status.Text+="\n"+followupWarning;
}
 }catch(Exception ex){
  string message=uploaded?OwnVideoText("Envio recebido. Confira Seus vídeos.","Upload received. Check Your videos.","Vídeo recibido. Consulta Tus vídeos."):
   OwnVideoText("Envio não confirmado","Upload not confirmed","Envío sin confirmar");
  if(closed)ShowTransfer(notice,message,null,true,"");
  else status.Text=message+" "+CleanError(ex);
 }finally{if(counted)pendingTransfers--;sending=false;if(!closed&&!uploaded){processingOverlay.Visibility=Visibility.Collapsed;uploadMeter.Visibility=Visibility.Collapsed;progress.Visibility=Visibility.Collapsed;progress.Value=0;}if(closed)cancel.Dispose();else{send.IsEnabled=!uploaded;privacyCard.IsEnabled=!uploaded;foreach(var input in detailsFields.Concat(visibilityFields).OfType<Control>())input.IsEnabled=!uploaded;detailsStep.IsEnabled=visibilityStep.IsEnabled=true;Localization.Apply(panel,prefs.InterfaceLanguage);}}};Localization.Apply(panel,prefs.InterfaceLanguage);return dialog;}
}sealed class UploadPickerOwner:System.Windows.Forms.IWin32Window{public IntPtr Handle{get;private set;}public UploadPickerOwner(IntPtr handle){Handle=handle;}}}
