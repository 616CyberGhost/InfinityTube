using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using System.Windows.Shell;
using System.Windows.Threading;

namespace YouTubeClient {
 public partial class Shell {
  bool pipActive,miniHover,miniSeeking,miniUpdating,miniVolumeDragging;
  Window miniWindow;bool miniClosing,miniAppClosing;Grid miniPlaceholder;
  Grid miniControls;TextBlock miniTitle,miniTime;Slider miniSeek,miniVolume;Button miniPlay,miniRepeat,miniMute,miniCapsuleMute,miniCaption,miniCast,miniPreviousChapter,miniNextChapter;Canvas miniChapterTicks;Popup miniVolumePopup;Border miniVolumeCapsule;double miniChapterWidth=-1,miniChapterDuration=-1;NativeStream miniChapterStream;DispatcherTimer miniClock,miniVolumeCloseTimer;
  [StructLayout(LayoutKind.Sequential)]struct MiniRect{public int Left,Top,Right,Bottom;public Rect Bounds{get{return new Rect(Left,Top,Math.Max(1,Right-Left),Math.Max(1,Bottom-Top));}}}
  [StructLayout(LayoutKind.Sequential)]struct MiniPoint{public int X,Y;}
  [DllImport("user32.dll",EntryPoint="GetWindowRect")]static extern bool MiniGetWindowRect(IntPtr hwnd,out MiniRect rect);
  [DllImport("user32.dll",EntryPoint="GetCursorPos")]static extern bool MiniGetCursorPos(out MiniPoint point);
  IntPtr MiniOverlayHitTest(IntPtr handle,int message,IntPtr wParam,IntPtr lParam,ref bool handled){
   if(!pipActive||message!=0x0084)return IntPtr.Zero;
   MiniRect bounds;MiniPoint cursor;if(!MiniGetWindowRect(new WindowInteropHelper(miniWindow??window).Handle,out bounds)||!MiniGetCursorPos(out cursor))return IntPtr.Zero;
   double edge=6*MonitorLayout.Scale(miniWindow??window);
   if(cursor.X<bounds.Left+edge||cursor.X>bounds.Right-edge||cursor.Y<bounds.Top+edge||cursor.Y>bounds.Bottom-edge){handled=true;return new IntPtr(-1);}return IntPtr.Zero;
  }


  // Move only the video surface: one decoder/audio session, with the main page still open.
  void PictureInPicture(){
   if(pipActive){RestoreMiniPlayer();return;}if(player==null||lastStream==null||current==null)return;
   if(videoDetailWindow!=null)videoDetailWindow.Close();if(expanded)Expand(false);
   try{AttachPlayerOverlay();EnsureMiniPlayerControls();EnsureMiniPlaceholder();}catch(Exception ex){System.Diagnostics.Trace.WriteLine("Miniplayer controls failed: "+ex.GetType().Name);Toast((prefs.InterfaceLanguage==1?"Could not open the miniplayer.":prefs.InterfaceLanguage==2?"No se pudo abrir el minirreproductor.":"Não foi possível abrir o miniplayer."));return;}
   var work=MonitorLayout.Bounds(window,true);double dpi=MonitorLayout.Scale(window),width=Math.Min(480*dpi,work.Width-24*dpi),height=width*9/16;
   miniClosing=false;miniAppClosing=false;pipActive=true;miniHover=false;
   miniWindow=new Window{Title="InfinityTube · "+current.Title,Width=width/dpi,Height=height/dpi,MinWidth=Math.Min(480,width/dpi),MinHeight=Math.Min(480,width/dpi)*9/16,Topmost=true,ShowInTaskbar=false,WindowStyle=WindowStyle.None,ResizeMode=ResizeMode.CanResize,Background=Brushes.Black,Content=new Grid{Background=Brushes.Black}};
   WindowChrome.SetWindowChrome(miniWindow,new WindowChrome{CaptionHeight=0,ResizeBorderThickness=new Thickness(5),GlassFrameThickness=new Thickness(0),CornerRadius=new CornerRadius(16),UseAeroCaptionButtons=false});
   ConfigureMiniResizeLimits();miniDisplay=MonitorLayout.Current(miniWindow);miniWindow.SizeChanged+=(o,e)=>{ConstrainMiniResize(e.WidthChanged);SizeMiniPlayer();};miniWindow.LocationChanged+=(o,e)=>{var display=MonitorLayout.Current(miniWindow);if(display!=miniDisplay){miniDisplay=display;ConfigureMiniResizeLimits();}SyncMiniPlayerOverlay();};miniWindow.PreviewKeyDown+=HandleAppKey;
   miniWindow.Closing+=(o,e)=>{miniClosing=true;if(pipActive)RestoreMiniPlayer();};
   miniWindow.Show();MonitorLayout.Place(miniWindow,new Rect(work.Right-width-16*dpi,work.Bottom-height-16*dpi,width,height));
   playerOverlay.Hide();playerOverlay.Owner=miniWindow;playerOverlay.Topmost=true;
   E<FrameworkElement>("PlayerControls").Visibility=Visibility.Collapsed;if(hoverTransport!=null)hoverTransport.Visibility=Visibility.Collapsed;
   miniPlaceholder.Visibility=Visibility.Visible;miniControls.Visibility=Visibility.Visible;miniControls.Opacity=0;
   if(miniClock==null){miniClock=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(100)};miniClock.Tick+=(o,e)=>MiniPlayerTick();}miniClock.Start();SizeMiniPlayer();MiniPlayerTick();
  }
  void EnsureMiniPlaceholder(){
   if(miniPlaceholder!=null)return;miniPlaceholder=new Grid{Background=Brushes.Black,Visibility=Visibility.Collapsed};Grid.SetRow(miniPlaceholder,1);Panel.SetZIndex(miniPlaceholder,20);
   var stack=new StackPanel{VerticalAlignment=VerticalAlignment.Center,HorizontalAlignment=HorizontalAlignment.Center,Margin=new Thickness(24)};
   stack.Children.Add(new TextBlock{Text="\uE911",FontFamily=Navigation.Icons,FontSize=42,Foreground=Brushes.White,HorizontalAlignment=HorizontalAlignment.Center,Margin=new Thickness(0,0,0,14)});
   stack.Children.Add(new TextBlock{Text=Localization.Translate("O vídeo está sendo reproduzido no miniplayer.",prefs.InterfaceLanguage),Foreground=Brushes.White,FontSize=17,TextAlignment=TextAlignment.Center,TextWrapping=TextWrapping.Wrap});
   stack.Children.Add(new TextBlock{Text=Localization.Translate("Feche o miniplayer ou volte ao vídeo para continuar nesta página.",prefs.InterfaceLanguage),Foreground=Brushes.LightGray,FontSize=13,TextAlignment=TextAlignment.Center,TextWrapping=TextWrapping.Wrap,Margin=new Thickness(0,10,0,16)});
   miniPlaceholder.Children.Add(stack);E<Grid>("WatchMain").Children.Add(miniPlaceholder);
  }
  void RestoreMiniPlayer(){
    if(!pipActive)return;CloseCaptionHover();pipActive=false;miniDragPending=false;StopMiniPlayerClock();miniHover=false;miniSeeking=false;miniVolumeDragging=false;if(miniVolumeCloseTimer!=null)miniVolumeCloseTimer.Stop();if(miniVolumePopup!=null)miniVolumePopup.IsOpen=false;
   if(player!=null)player.ReturnVideoSurface();if(miniPlaceholder!=null)miniPlaceholder.Visibility=Visibility.Collapsed;
   if(miniControls!=null){miniControls.BeginAnimation(UIElement.OpacityProperty,null);miniControls.Visibility=Visibility.Collapsed;}
   if(playerOverlay!=null){playerOverlay.Hide();playerOverlay.Topmost=false;SetWindowRgn(new WindowInteropHelper(playerOverlay).Handle,IntPtr.Zero,true);if(!miniAppClosing)playerOverlay.Owner=window;}
   var floating=miniWindow;miniWindow=null;if(floating!=null&&!miniClosing)floating.Close();miniClosing=false;
   if(hoverTransport!=null)hoverTransport.Visibility=Visibility.Visible;
   if(!miniAppClosing){window.UpdateLayout();SizeWatch();ShowPlayerControls();try{if(window.WindowState==WindowState.Minimized)window.WindowState=WindowState.Normal;window.Activate();}catch(InvalidOperationException){}window.Dispatcher.BeginInvoke(new Action(()=>{SizeWatch();SyncPlayerOverlay();if(player!=null)player.Focus();}),DispatcherPriority.Loaded);}
  }
  void CloseMiniPlayer(){RestoreMiniPlayer();}
  void StopMiniPlayerClock(){if(miniClock!=null)miniClock.Stop();}

  Button MiniButton(string glyph,string label,Action action,double size=36){
   var button=new Button{Content=glyph,FontFamily=Navigation.Icons,FontSize=size>=44?28:size>=30?21:18,Width=size,Height=size,MinHeight=size,Padding=new Thickness(0),Margin=new Thickness(1),Foreground=Brushes.White,Background=Brushes.Transparent,BorderThickness=new Thickness(0),Style=(Style)window.Resources["Round"],ToolTip=PlayerShortcutTip(label)};
   System.Windows.Automation.AutomationProperties.SetName(button,label);
   button.Click+=(s,e)=>{action();MiniPlayerTick();e.Handled=true;};return button;
  }
  UIElement MiniRestoreIcon(){
   var icon=new Grid{Width=24,Height=22,IsHitTestVisible=false};
   icon.Children.Add(new Border{Width=24,Height=18,CornerRadius=new CornerRadius(2),BorderThickness=new Thickness(2),BorderBrush=Brushes.White,VerticalAlignment=VerticalAlignment.Center});
   icon.Children.Add(new Rectangle{Width=8,Height=6,Fill=Brushes.White,HorizontalAlignment=HorizontalAlignment.Left,VerticalAlignment=VerticalAlignment.Top,Margin=new Thickness(4,6,0,0)});
   return icon;
  }
  void EnsureMiniPlayerControls(){
   if(miniControls!=null)return;
   var root=playerOverlay==null?null:playerOverlay.Content as Grid;
   try{EnsureMiniPlayerControlsCore();}
   catch{
    if(miniVolumeCloseTimer!=null)miniVolumeCloseTimer.Stop();
    if(miniVolumePopup!=null){miniVolumePopup.IsOpen=false;miniVolumePopup.Child=null;}
    if(root!=null&&miniControls!=null)root.Children.Remove(miniControls);
    miniControls=null;miniTitle=null;miniTime=null;miniSeek=null;miniVolume=null;
    miniPlay=null;miniRepeat=null;miniMute=null;miniCapsuleMute=null;miniCaption=null;miniCast=null;miniPreviousChapter=null;miniNextChapter=null;miniSpeedButton=null;
    miniChapterTicks=null;miniVolumePopup=null;miniVolumeCapsule=null;miniVolumeCloseTimer=null;
    throw;
   }
  }
  void EnsureMiniPlayerControlsCore(){
   if(miniControls!=null)return;
   var root=(Grid)playerOverlay.Content;
   miniControls=new Grid{Visibility=Visibility.Collapsed,Opacity=0};miniControls.Resources["Fg"]=Brushes.White;miniControls.Resources["Hover"]=new SolidColorBrush(Color.FromRgb(54,54,60));
   root.Children.Add(miniControls);
   var top=new Grid{Height=54,VerticalAlignment=VerticalAlignment.Top,Background=new LinearGradientBrush(Color.FromArgb(215,0,0,0),Color.FromArgb(0,0,0,0),90)};
   top.ColumnDefinitions.Add(new ColumnDefinition());top.ColumnDefinitions.Add(new ColumnDefinition{Width=GridLength.Auto});
   miniTitle=new TextBlock{Foreground=Brushes.White,FontSize=13,FontWeight=FontWeights.SemiBold,TextTrimming=TextTrimming.CharacterEllipsis,VerticalAlignment=VerticalAlignment.Top,Margin=new Thickness(14,14,4,0),Cursor=Cursors.SizeAll};
   
   top.Children.Add(miniTitle);var close=MiniButton("\uE5CD","Fechar miniplayer",CloseMiniPlayer,32);Grid.SetColumn(close,1);close.VerticalAlignment=VerticalAlignment.Top;close.Margin=new Thickness(4,7,7,0);top.Children.Add(close);miniControls.Children.Add(top);
   var transport=new StackPanel{Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Center};
   transport.Children.Add(HoverTransportButton("\uE045","Vídeo anterior",()=>{int index=current==null?-1:queue.FindIndex(v=>v.Id==current.Id);if(index>0)QueueStep(-1);else if(player!=null)SeekPlayer(0);},44,true));
   transport.Children.Add(HoverTransportButton("\uE059","Voltar 10 segundos",()=>{if(player!=null)SeekPlayer(player.PositionSeconds-10);},44,true));
   miniPlay=HoverTransportButton("\uE037","Reproduzir / pausar",()=>{if(player!=null)player.TogglePause();},50,true);transport.Children.Add(miniPlay);
   transport.Children.Add(HoverTransportButton("\uE056","Avançar 10 segundos",()=>{if(player!=null)SeekPlayer(Math.Min(player.DurationSeconds,player.PositionSeconds+10));},44,true));
   transport.Children.Add(HoverTransportButton("\uE044","Próximo vídeo",()=>QueueStep(1),44,true));
   miniControls.Children.Add(new Viewbox{Child=transport,Stretch=Stretch.Uniform,StretchDirection=StretchDirection.DownOnly,HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center,MaxWidth=330,Margin=new Thickness(12,46,12,62)});
   var bottom=new Grid{VerticalAlignment=VerticalAlignment.Bottom,Background=new LinearGradientBrush(Color.FromArgb(0,0,0,0),Color.FromArgb(230,0,0,0),90),Margin=new Thickness(0)};
   bottom.RowDefinitions.Add(new RowDefinition{Height=new GridLength(24)});bottom.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto,MinHeight=40});
   miniSeek=new Slider{Minimum=0,Maximum=1,Value=0,IsMoveToPointEnabled=true,VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(12,0,12,0),Foreground=new SolidColorBrush(Color.FromRgb(255,0,51)),ToolTip=Localization.Translate("Posição do vídeo",prefs.InterfaceLanguage)};
    miniSeek.Template=(ControlTemplate)XamlReader.Parse(@"<ControlTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' TargetType='Slider'><Grid Height='20' Background='Transparent'><Track x:Name='PART_Track' Orientation='Horizontal' Minimum='{TemplateBinding Minimum}' Maximum='{TemplateBinding Maximum}' Value='{Binding Value,RelativeSource={RelativeSource TemplatedParent},Mode=TwoWay}' IsDirectionReversed='False'><Track.DecreaseRepeatButton><RepeatButton Command='Slider.DecreaseLarge' Focusable='False'><RepeatButton.Template><ControlTemplate TargetType='RepeatButton'><Border Background='Transparent'/></ControlTemplate></RepeatButton.Template></RepeatButton></Track.DecreaseRepeatButton><Track.Thumb><Thumb Width='10' Height='10'><Thumb.Template><ControlTemplate TargetType='Thumb'><Ellipse Fill='{Binding Foreground,RelativeSource={RelativeSource AncestorType=Slider}}'/></ControlTemplate></Thumb.Template></Thumb></Track.Thumb><Track.IncreaseRepeatButton><RepeatButton Command='Slider.IncreaseLarge' Focusable='False'><RepeatButton.Template><ControlTemplate TargetType='RepeatButton'><Border Background='Transparent'/></ControlTemplate></RepeatButton.Template></RepeatButton></Track.IncreaseRepeatButton></Track></Grid></ControlTemplate>");miniChapterTicks=new Canvas{Height=20,Margin=miniSeek.Margin,VerticalAlignment=VerticalAlignment.Center,IsHitTestVisible=false};Panel.SetZIndex(miniChapterTicks,1);Panel.SetZIndex(miniSeek,2);Grid.SetColumnSpan(miniSeek,2);Grid.SetColumnSpan(miniChapterTicks,2);bottom.Children.Add(miniSeek);bottom.Children.Add(miniChapterTicks);
   miniSeek.PreviewMouseLeftButtonDown+=(s,e)=>miniSeeking=true;
   miniSeek.PreviewMouseLeftButtonUp+=(s,e)=>{if(player!=null)SeekPlayer(miniSeek.Value);miniSeeking=false;};
   miniSeek.LostMouseCapture+=(s,e)=>{if(miniSeeking&&player!=null)SeekPlayer(miniSeek.Value);miniSeeking=false;};
    miniSeek.ValueChanged+=(s,e)=>{if(player==null||miniUpdating)return;UpdateMiniChapters(player.DurationSeconds,e.NewValue);if(!miniSeeking&&miniSeek.IsKeyboardFocusWithin)SeekPlayer(e.NewValue);};miniSeek.MouseMove+=(s,e)=>{if(player==null||miniSeek.ActualWidth<12)return;double track=Math.Max(1,miniSeek.ActualWidth-10),at=Math.Max(0,Math.Min(1,(e.GetPosition(miniSeek).X-5)/track))*player.DurationSeconds;var chapter=VisibleChapters(player.DurationSeconds).FindLast(c=>c.Start<=at);UpdateChapterHover(miniSeek,chapter,at,e.GetPosition(miniSeek).X,true);};
   bottom.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(1,GridUnitType.Star)});bottom.ColumnDefinitions.Add(new ColumnDefinition{Width=GridLength.Auto});
    var leftGroup=new StackPanel{Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Left,VerticalAlignment=VerticalAlignment.Center,Height=30,Margin=new Thickness(6,0,2,0)};Grid.SetRow(leftGroup,1);Grid.SetColumn(leftGroup,0);
    miniPreviousChapter=MiniButton("","Capítulo anterior",()=>SeekVideoChapter(-1),24);miniPreviousChapter.Content=new Viewbox{Width=19,Height=19,Child=ChapterPreviousIcon()};miniPreviousChapter.Margin=new Thickness(1);miniNextChapter=MiniButton("","Próximo capítulo",()=>SeekVideoChapter(1),24);miniNextChapter.Content=new Viewbox{Width=19,Height=19,Child=ChapterNextIcon()};miniNextChapter.Margin=new Thickness(1);leftGroup.Children.Add(miniPreviousChapter);leftGroup.Children.Add(miniNextChapter);
    miniTime=new TextBlock{Foreground=Brushes.White,FontSize=11,VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(3,0,4,0)};leftGroup.Children.Add(miniTime);miniMute=MiniButton("\uE050","Silenciar (M)",ToggleMute,26);leftGroup.Children.Add(miniMute);
    miniVolume=new Slider{Minimum=0,Maximum=100,Width=58,Height=20,VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(0),Foreground=Brushes.White,Template=MiniVolumeTemplate(),IsMoveToPointEnabled=true,ToolTip=Localization.Translate("Volume",prefs.InterfaceLanguage)+" (↑ / ↓)"};miniVolume.ValueChanged+=(s,e)=>{if(!miniUpdating)E<Slider>("VolumeSlider").Value=e.NewValue;};miniCapsuleMute=MiniButton("\uE050","Silenciar (M)",ToggleMute,26);miniCapsuleMute.Margin=new Thickness(0,0,4,0);var volumeContents=new StackPanel{Orientation=Orientation.Horizontal};volumeContents.Children.Add(miniCapsuleMute);volumeContents.Children.Add(miniVolume);miniVolumeCapsule=new Border{Background=new SolidColorBrush(Color.FromArgb(238,28,28,28)),BorderBrush=new SolidColorBrush(Color.FromArgb(150,255,255,255)),BorderThickness=new Thickness(1),CornerRadius=new CornerRadius(14),Padding=new Thickness(2,0,8,0),Height=28,Child=volumeContents};miniVolumePopup=new Popup{PlacementTarget=miniMute,Placement=PlacementMode.Relative,HorizontalOffset=-2,VerticalOffset=-1,StaysOpen=true,AllowsTransparency=true,PopupAnimation=PopupAnimation.None,Child=miniVolumeCapsule};miniVolumePopup.Opened+=(s,e)=>{if(miniMute!=null)miniMute.Opacity=0;};miniVolumePopup.Closed+=(s,e)=>{if(miniMute!=null)miniMute.Opacity=1;};miniMute.MouseEnter+=(s,e)=>ShowMiniVolume();miniMute.MouseLeave+=(s,e)=>ScheduleMiniVolumeClose();miniVolumeCapsule.MouseEnter+=(s,e)=>{if(miniVolumeCloseTimer!=null)miniVolumeCloseTimer.Stop();};miniVolumeCapsule.MouseLeave+=(s,e)=>ScheduleMiniVolumeClose();miniVolume.PreviewMouseLeftButtonDown+=(s,e)=>{miniVolumeDragging=true;if(miniVolumeCloseTimer!=null)miniVolumeCloseTimer.Stop();};miniVolume.PreviewMouseLeftButtonUp+=(s,e)=>{miniVolumeDragging=false;ScheduleMiniVolumeClose();};miniVolume.LostMouseCapture+=(s,e)=>{if(miniVolumeDragging){miniVolumeDragging=false;ScheduleMiniVolumeClose();}};miniVolumeCloseTimer=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(220)};miniVolumeCloseTimer.Tick+=(s,e)=>{miniVolumeCloseTimer.Stop();if(!miniVolumeDragging&&(miniMute==null||!miniMute.IsMouseOver)&&(miniVolumeCapsule==null||!miniVolumeCapsule.IsMouseOver)&&miniVolumePopup!=null)miniVolumePopup.IsOpen=false;};var fittedLeft=new Viewbox{Child=leftGroup,Stretch=Stretch.Uniform,StretchDirection=StretchDirection.Both,HorizontalAlignment=HorizontalAlignment.Left,VerticalAlignment=VerticalAlignment.Center};Grid.SetRow(fittedLeft,1);Grid.SetColumn(fittedLeft,0);bottom.Children.Add(fittedLeft);
    var row=new StackPanel{Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Right,VerticalAlignment=VerticalAlignment.Center,Height=30,Margin=new Thickness(2,0,5,0)};Grid.SetRow(row,1);Grid.SetColumn(row,1);
    miniSpeedButton=CreateSpeedButton(true);miniSpeedButton.Height=26;miniSpeedButton.MinHeight=26;miniSpeedButton.Margin=new Thickness(1,0,1,0);row.Children.Add(miniSpeedButton);PaintSpeedButtons();miniRepeat=MiniButton("\uE040","Repetição desativada",CycleRepeatMode,22);row.Children.Add(miniRepeat);miniCaption=MiniButton("\uE01C","Legendas",ToggleCaptions,21);WireCaptionHover(miniCaption);miniCaption.ToolTip=Localization.Translate("Legendas",prefs.InterfaceLanguage)+" (C)";row.Children.Add(miniCaption);miniCast=MiniButton("\uE307","Transmitir",()=>{RestoreMiniPlayer();CastMenu();},21);miniCast.ToolTip=Localization.Translate("Transmitir",prefs.InterfaceLanguage)+" (T)";row.Children.Add(miniCast);
    var restore=MiniButton("","Voltar ao vídeo",RestoreMiniPlayer,22);restore.Content=new Viewbox{Width=19,Height=19,Child=MiniRestoreIcon()};row.Children.Add(restore);var fittedRow=new Viewbox{Child=row,Stretch=Stretch.Uniform,StretchDirection=StretchDirection.Both,HorizontalAlignment=HorizontalAlignment.Right,VerticalAlignment=VerticalAlignment.Center};Grid.SetRow(fittedRow,1);Grid.SetColumn(fittedRow,1);bottom.Children.Add(fittedRow);miniControls.Children.Add(bottom);Action fitTray=()=>{if(bottom.ActualWidth<=0)return;leftGroup.Measure(new Size(Double.PositiveInfinity,Double.PositiveInfinity));row.Measure(new Size(Double.PositiveInfinity,Double.PositiveInfinity));double leftWidth=leftGroup.DesiredSize.Width,rightWidth=row.DesiredSize.Width,total=leftWidth+rightWidth;double available=pipActive&&playerOverlay!=null&&playerOverlay.Width>0?playerOverlay.Width:bottom.ActualWidth;double proportional=Math.Max(.75,Math.Min(1.5,available/480));double factor=Math.Min(proportional,Math.Max(1,available-16)/Math.Max(1,total));fittedLeft.Width=leftWidth*factor;fittedRow.Width=rightWidth*factor;fittedLeft.Height=fittedRow.Height=30*factor;ResizeMiniVolumeCapsule(factor);};miniTrayFit=fitTray;bottom.SizeChanged+=(s,e)=>fitTray();miniTime.SizeChanged+=(s,e)=>fitTray();miniPreviousChapter.IsVisibleChanged+=(s,e)=>fitTray();miniNextChapter.IsVisibleChanged+=(s,e)=>fitTray();
   playerOverlay.SizeChanged+=(s,e)=>{if(pipActive)RoundMiniPlayer(playerOverlay);};   Action wireHitTest=()=>{var source=PresentationSource.FromVisual(playerOverlay) as HwndSource;if(source!=null)source.AddHook(MiniOverlayHitTest);};
   if(PresentationSource.FromVisual(playerOverlay)!=null)wireHitTest();else playerOverlay.SourceInitialized+=(s,e)=>wireHitTest();
root.PreviewMouseLeftButtonDown+=MiniDragStart;root.PreviewMouseMove+=MiniDragMove;root.PreviewMouseLeftButtonUp+=MiniDragEnd;root.MouseEnter+=(s,e)=>MiniPlayerTick();root.MouseLeave+=(s,e)=>MiniPlayerTick();
  }

  void PaintMiniPlayerRepeat(){
   if(miniRepeat==null)return;miniRepeat.Content=repeatMode==1?"\uE041":"\uE040";
   miniRepeat.ToolTip=Localization.Translate(repeatMode==1?"Repetir uma vez e avançar":repeatMode==2?"Repetir vídeo continuamente":"Repetição desativada",prefs.InterfaceLanguage)+" (R)";
   if(repeatMode==0){miniRepeat.Foreground=Brushes.White;miniRepeat.Background=Brushes.Transparent;}else{miniRepeat.SetResourceReference(Control.ForegroundProperty,"Accent");miniRepeat.SetResourceReference(Control.BackgroundProperty,"Hover");}
  }
   ControlTemplate MiniVolumeTemplate(){return (ControlTemplate)XamlReader.Parse(@"<ControlTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' TargetType='Slider'><Grid Height='20' Background='Transparent'><Track x:Name='PART_Track' Orientation='Horizontal' Minimum='{TemplateBinding Minimum}' Maximum='{TemplateBinding Maximum}' Value='{Binding Value,RelativeSource={RelativeSource TemplatedParent},Mode=TwoWay}'><Track.DecreaseRepeatButton><RepeatButton Command='Slider.DecreaseLarge' Focusable='False'><RepeatButton.Template><ControlTemplate TargetType='RepeatButton'><Border Background='White' Height='3' CornerRadius='1.5' VerticalAlignment='Center'/></ControlTemplate></RepeatButton.Template></RepeatButton></Track.DecreaseRepeatButton><Track.Thumb><Thumb Width='10' Height='10'><Thumb.Template><ControlTemplate TargetType='Thumb'><Ellipse Fill='White'/></ControlTemplate></Thumb.Template></Thumb></Track.Thumb><Track.IncreaseRepeatButton><RepeatButton Command='Slider.IncreaseLarge' Focusable='False'><RepeatButton.Template><ControlTemplate TargetType='RepeatButton'><Border Background='#888888' Height='3' CornerRadius='1.5' VerticalAlignment='Center'/></ControlTemplate></RepeatButton.Template></RepeatButton></Track.IncreaseRepeatButton></Track></Grid></ControlTemplate>");}
  void ResizeMiniVolumeCapsule(double factor){if(miniVolumeCapsule==null||miniVolumePopup==null)return;var scale=miniVolumeCapsule.LayoutTransform as ScaleTransform;if(scale==null||Math.Abs(scale.ScaleX-factor)>.001)miniVolumeCapsule.LayoutTransform=new ScaleTransform(factor,factor);miniVolumePopup.HorizontalOffset=-3*factor;miniVolumePopup.VerticalOffset=-factor;}
  void ShowMiniVolume(){if(!pipActive||miniVolumePopup==null)return;if(miniVolumeCloseTimer!=null)miniVolumeCloseTimer.Stop();if(miniTrayFit!=null)miniTrayFit();miniVolumePopup.IsOpen=true;}
   void ScheduleMiniVolumeClose(){if(!pipActive||miniVolumeCloseTimer==null)return;miniVolumeCloseTimer.Stop();miniVolumeCloseTimer.Start();}
   void MiniPlayerTick(){
   if(!pipActive||miniControls==null)return;
   if(current!=null){miniTitle.Text=current.Title;miniTitle.ToolTip=current.Title;if(miniWindow!=null)miniWindow.Title="InfinityTube · "+current.Title;}
   miniPlay.Content=player==null||player.IsPaused?"\uE037":"\uE034";miniPlay.IsEnabled=player!=null;miniSeek.IsEnabled=player!=null&&player.DurationSeconds>0;
   double duration=player==null?0:player.DurationSeconds,position=player==null?0:player.PositionSeconds;
   miniUpdating=true;miniSeek.Maximum=Math.Max(1,duration);if(!miniSeeking)miniSeek.Value=position;miniUpdating=false;
   miniUpdating=true;if(miniVolume!=null)miniVolume.Value=player==null||player.IsMuted||mutePreference?0:E<Slider>("VolumeSlider").Value;miniUpdating=false;
   if(miniMute!=null){miniMute.Content=player==null||player.IsMuted||mutePreference||miniVolume.Value==0?"\uE04F":"\uE050";miniMute.ToolTip=Localization.Translate(player!=null&&(player.IsMuted||mutePreference)?"Ativar som (M)":"Silenciar (M)",prefs.InterfaceLanguage);}
   if(miniCapsuleMute!=null&&miniMute!=null){miniCapsuleMute.Content=miniMute.Content;miniCapsuleMute.ToolTip=miniMute.ToolTip;}miniTime.Text=Time(position)+" / "+Time(duration);UpdateMiniChapters(duration,miniSeeking?miniSeek.Value:position);miniCaption.IsEnabled=lastStream!=null&&lastStream.Captions!=null&&lastStream.Captions.Count>0;miniCaption.Foreground=E<ComboBox>("WatchCaptions").SelectedIndex>0?ChapterPurple:Brushes.White;PaintMiniPlayerRepeat();SyncMiniPlayerOverlay();
  }

    void SeekVideoChapter(int direction){
   if(player==null)return;
   var chapters=VisibleChapters(player.DurationSeconds);
   double at=player.PositionSeconds;
   int active=chapters.FindLastIndex(c=>c.Start<=at);
   int target=active+direction;
   if(target>=0&&target<chapters.Count)SeekPlayer(chapters[target].Start);
  }
  void UpdateMiniChapters(double duration,double position){
   var chapters=player==null?EmptyTimeline:VisibleChapters(duration);
   var visibility=chapters.Count>0?Visibility.Visible:Visibility.Collapsed;
   if(miniPreviousChapter!=null)miniPreviousChapter.Visibility=visibility;
   if(miniNextChapter!=null)miniNextChapter.Visibility=visibility;
   if(miniChapterTicks==null||miniChapterTicks.ActualWidth<12)return;
   miniChapterStream=lastStream;miniChapterWidth=miniChapterTicks.ActualWidth;miniChapterDuration=duration;
   DrawTimeline(miniChapterTicks,miniSeek,duration,position,chapters,true);
  }
[DllImport("user32.dll",EntryPoint="ReleaseCapture")]static extern bool MiniReleaseCapture();
  [DllImport("user32.dll",EntryPoint="SendMessageW")]static extern IntPtr MiniSendMessage(IntPtr hwnd,int message,IntPtr wParam,IntPtr lParam);
  static bool MiniInteractiveSource(DependencyObject source){while(source!=null){if(source is ButtonBase||source is Slider||source is System.Windows.Controls.Primitives.Thumb)return true;source=source is Visual?VisualTreeHelper.GetParent(source):LogicalTreeHelper.GetParent(source);}return false;}
  void MiniDragStart(object sender,MouseButtonEventArgs e){if(!pipActive||miniWindow==null||MiniInteractiveSource(e.OriginalSource as DependencyObject))return;if(e.ClickCount==2){miniDragPending=false;RestoreMiniPlayer();e.Handled=true;return;}miniDragOrigin=e.GetPosition((IInputElement)sender);miniDragPending=true;e.Handled=true;}
  void MiniDragMove(object sender,MouseEventArgs e){if(!miniDragPending)return;if(!pipActive||miniWindow==null||e.LeftButton!=MouseButtonState.Pressed){miniDragPending=false;return;}var at=e.GetPosition((IInputElement)sender);if(Math.Abs(at.X-miniDragOrigin.X)<SystemParameters.MinimumHorizontalDragDistance&&Math.Abs(at.Y-miniDragOrigin.Y)<SystemParameters.MinimumVerticalDragDistance)return;miniDragPending=false;MiniReleaseCapture();MiniSendMessage(new WindowInteropHelper(miniWindow).Handle,0x00A1,new IntPtr(2),IntPtr.Zero);e.Handled=true;}
  void MiniDragEnd(object sender,MouseButtonEventArgs e){if(!miniDragPending)return;miniDragPending=false;if(pipActive&&player!=null&&!(e.OriginalSource is TextBlock))player.TogglePause();e.Handled=true;}
  Action miniTrayFit;bool miniResizing;IntPtr miniDisplay;bool miniDragPending;Point miniDragOrigin;
  static Size MiniMaximumSize(double workWidth,double workHeight){double width=Math.Max(1,Math.Min(960,Math.Min(Math.Max(1,workWidth-32),Math.Max(1,workHeight-32)*16/9)));return new Size(width,width*9/16);}
  void ConfigureMiniResizeLimits(){if(miniWindow==null)return;double dpi=MonitorLayout.Scale(miniWindow);var work=MonitorLayout.Bounds(miniWindow,true);var max=MiniMaximumSize(work.Width/dpi,work.Height/dpi);double min=Math.Min(480,max.Width);miniWindow.MinWidth=min;miniWindow.MinHeight=min*9/16;miniWindow.MaxWidth=max.Width;miniWindow.MaxHeight=max.Height;}
  void ConstrainMiniResize(bool widthChanged){if(miniWindow==null||miniResizing)return;miniResizing=true;try{double width=widthChanged?miniWindow.Width:miniWindow.Height*16/9;width=Math.Max(miniWindow.MinWidth,Math.Min(miniWindow.MaxWidth,width));if(Math.Abs(miniWindow.Width-width)>.5)miniWindow.Width=width;double height=width*9/16;if(Math.Abs(miniWindow.Height-height)>.5)miniWindow.Height=height;}finally{miniResizing=false;}}
  void SizeMiniPlayer(){
   if(!pipActive||miniWindow==null)return;RoundMiniPlayer(miniWindow);
   if(player!=null){double scale=MonitorLayout.Scale(miniWindow);player.PresentVideoSurface(new WindowInteropHelper(miniWindow).Handle,(int)Math.Round(miniWindow.ActualWidth*scale),(int)Math.Round(miniWindow.ActualHeight*scale));}SyncMiniPlayerOverlay();
  }
  void SyncMiniPlayerOverlay(){
   if(!pipActive||miniWindow==null||playerOverlay==null||miniControls==null)return;
   if(!miniWindow.IsVisible||miniWindow.WindowState==WindowState.Minimized||InAppPanels.IsOpen(window)){playerOverlay.Hide();return;}
   var source=PresentationSource.FromVisual(miniWindow);if(source==null||source.CompositionTarget==null)return;
   Point origin=source.CompositionTarget.TransformFromDevice.Transform(miniWindow.PointToScreen(new Point()));playerOverlay.Left=origin.X;playerOverlay.Top=origin.Y;playerOverlay.Width=miniWindow.ActualWidth;playerOverlay.Height=miniWindow.ActualHeight;miniControls.Width=miniWindow.ActualWidth;if(miniTrayFit!=null)miniTrayFit();
   if(player!=null){double scale=MonitorLayout.Scale(miniWindow);player.PresentVideoSurface(new WindowInteropHelper(miniWindow).Handle,(int)Math.Round(miniWindow.ActualWidth*scale),(int)Math.Round(miniWindow.ActualHeight*scale));}
   MiniPoint cursor;MiniRect bounds;bool hovered=miniSeeking||miniVolumeDragging||(captionHoverPopup!=null&&captionHoverPopup.IsOpen)||(miniVolumePopup!=null&&miniVolumePopup.IsOpen&&miniVolumeCapsule!=null&&miniVolumeCapsule.IsMouseOver)||MiniGetCursorPos(out cursor)&&MiniGetWindowRect(new WindowInteropHelper(miniWindow).Handle,out bounds)&&bounds.Bounds.Contains(new Point(cursor.X,cursor.Y));
   if(player!=null)player.SubtitleClearance(hovered?Math.Min(.5,66/Math.Max(1,miniWindow.ActualHeight)):0);
   if(hovered!=miniHover){miniHover=hovered;var fade=new DoubleAnimation(hovered?1:0,TimeSpan.FromMilliseconds(160));if(!hovered)fade.Completed+=(o,e)=>{if(pipActive&&!miniHover)playerOverlay.Hide();};miniControls.BeginAnimation(UIElement.OpacityProperty,fade);}
   if(hovered&&!playerOverlay.IsVisible){playerOverlay.Topmost=true;playerOverlay.Show();RoundMiniPlayer(playerOverlay);}
  }
  void RoundMiniPlayer(Window target){
   if(!pipActive||target==null)return;var source=PresentationSource.FromVisual(target) as HwndSource;if(source==null||source.CompositionTarget==null)return;var dpi=source.CompositionTarget.TransformToDevice;IntPtr region=CreateRoundRectRgn(0,0,(int)(target.ActualWidth*dpi.M11)+1,(int)(target.ActualHeight*dpi.M22)+1,(int)(28*dpi.M11),(int)(28*dpi.M22));if(region!=IntPtr.Zero&&SetWindowRgn(source.Handle,region,true)==0)DeleteObject(region);
  }
 }
}
