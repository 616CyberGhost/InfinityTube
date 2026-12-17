using System;
using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using YouTubeClient;
class UpdateProbe {
 const BindingFlags f=BindingFlags.NonPublic|BindingFlags.Instance|BindingFlags.Public;
 static Shell shell;
 static object Get(string field){return typeof(Shell).GetField(field,f).GetValue(shell);}
 static void Set(string field,object value){typeof(Shell).GetField(field,f).SetValue(shell,value);}
 static object Call(string name,params object[] args){return typeof(Shell).GetMethod(name,f).Invoke(shell,args);}
 static void Check(bool valid,string what){if(!valid)throw new Exception(what);Console.WriteLine("PASS "+what);}
 static void Pump(int ms){
  var frame=new DispatcherFrame();var timer=new DispatcherTimer(DispatcherPriority.Normal);
  timer.Interval=TimeSpan.FromMilliseconds(ms);timer.Tick+=(s,e)=>{timer.Stop();frame.Continue=false;};timer.Start();Dispatcher.PushFrame(frame);
 }
 [STAThread] static int Main(){
  try{
   System.Threading.SynchronizationContext.SetSynchronizationContext(new DispatcherSynchronizationContext());shell=new Shell();var w=(Window)Get("window");var prefs=(Preferences)Get("prefs");
   var root=(Grid)w.FindName("Root");var button=(Button)Get("updateHeader");var dot=(Border)Get("updateDot");
   Check(dot.Visibility==Visibility.Collapsed,"no dot when current");
   if(Call("UpdateFeed")==null){
    Check(button.Visibility==Visibility.Collapsed && ((Button)Get("checkUpdateButton")).Visibility==Visibility.Collapsed
      && !((DispatcherTimer)Get("updateTimer")).IsEnabled,"source-only build without updater");
    // The remaining checks exercise the update interface using an offline manifest.
    button.Visibility=Visibility.Visible;
    ((Button)Get("checkUpdateButton")).Visibility=Visibility.Visible;
   }else Check(button.Visibility==Visibility.Visible,"configured update channel");
   prefs.AutoCheckUpdates=false;
   prefs.AutoDownloadUpdates=false;
   var testWindow=new Window();
   var testTimer=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(30)};
   int quietChecks=0;
   Func<bool,System.Threading.Tasks.Task> offlineCheck=quiet=>{
    Check(quiet,"automatic check is quiet");
    quietChecks++;
    if(quietChecks==2)testTimer.Stop();
    return System.Threading.Tasks.Task.FromResult(0);
   };
   typeof(Shell).GetMethod("WireAutomaticUpdateChecks",BindingFlags.NonPublic|BindingFlags.Static)
    .Invoke(null,new object[]{testWindow,testTimer,offlineCheck});
   testWindow.RaiseEvent(new RoutedEventArgs(FrameworkElement.LoadedEvent));
   Check(quietChecks==1&&testTimer.IsEnabled,"startup check with legacy settings off");
   Pump(250);
   Check(quietChecks==2&&!prefs.AutoDownloadUpdates,"periodic check with legacy settings off");
   testTimer.Start();
   testWindow.Close();
   Check(!testTimer.IsEnabled,"timer stops when the window closes");
   prefs.InterfaceLanguage=0;var manifest=new AppUpdateManifest{Version=typeof(Shell).Assembly.GetName().Version.ToString(3),ReleaseDate="2026-12-17",NotesPt="Pequenas correções de bugs.",NotesEn="Minor bug fixes.",NotesEs="Pequeñas correcciones de errores.",Sha256=new string('0',64)};
   Set("availableUpdate",manifest);dot.Visibility=Visibility.Visible;
   Call("UpdateMessage","Baixando em segundo plano. Você escolhe quando instalar.",true);
   Check(Get("updateCard")==null,"delay until intro finishes");
   Call("RevealStartupUpdate");Check(Get("updateCard")!=null,"queued hint");
   Check(((TextBlock)Get("hintHeading")).Text=="Atualização disponível"&&(string)((Button)Get("hintAction")).Content=="Baixar","available and download");
   var firstCard=Get("updateCard");
   Set("downloadedUpdate",Assembly.GetExecutingAssembly().Location);
   Call("ReadyMessage",true);
   Check(firstCard==Get("updateCard")&&((TextBlock)Get("hintHeading")).Text=="Atualização pronta","same card turns ready");
   Call("HideUpdateHint");Call("ReadyMessage",true);
   Check(Get("updateCard")==null,"no repeat until restart");
   var previous=shell;
   shell=new Shell();
   try{
    ((Preferences)Get("prefs")).InterfaceLanguage=0;
    Set("availableUpdate",manifest);
    Set("downloadedUpdate",Assembly.GetExecutingAssembly().Location);
    Call("ReadyMessage",true);
    Check(Get("updateCard")==null,"cached package waits for intro");
    Call("RevealStartupUpdate");
    Check(Get("updateCard")!=null&&((TextBlock)Get("hintHeading")).Text=="Atualização pronta"
     &&(string)((Button)Get("hintAction")).Content=="Instalar","first hint after restart is ready");
    Check(((DispatcherTimer)Get("updateHintTimer")).Interval==TimeSpan.FromSeconds(8),"hint duration");
    Call("HideUpdateHint");Call("ReadyMessage",true);
    Check(Get("updateCard")==null,"cached package does not notify twice");
   }finally{shell=previous;}
   foreach(bool light in new[]{false,true}){
    prefs.Light=light;Call("Theme");
    foreach(int language in new[]{0,1,2}){
     prefs.InterfaceLanguage=language;Set("updateHintShown",false);Call("ReadyMessage",true);
     var card=(Border)Get("updateCard");
     root.Measure(new Size(1080,720));root.Arrange(new Rect(0,0,1080,720));root.UpdateLayout();
     Pump(300);
     var pos=card.TranslatePoint(new Point(),root);
     Check(card.ActualWidth==360&&card.ActualHeight>=70&&pos.Y>=100&&pos.X+card.ActualWidth<=1080,"card fits "+language+" light "+light);
     Console.WriteLine("dot "+dot.ActualWidth+" vis "+dot.Visibility+" button "+button.ActualWidth+" "+button.Visibility+" parent "+button.Parent);Check(Math.Abs(dot.ActualWidth-10)<1&&dot.Visibility==Visibility.Visible&&button.ActualWidth>=32,"dot stays after download");
     Check(Get("checkUpdateButton") is Button,"settings can check the app update");
     var dialog=(Window)Call("BuildReleaseDialog",manifest);
     var panel=(StackPanel)dialog.Content;dialog.Content=null;
     var actions=(StackPanel)panel.Children[3];
     var notes=(TextBlock)((ScrollViewer)((Border)panel.Children[1]).Child).Content;
     Check(notes.Text==new[]{manifest.NotesPt,manifest.NotesEn,manifest.NotesEs}[language],"translated notes");
     Check((string)((Button)actions.Children[1]).Content==new[]{"Instalar","Install","Instalar"}[language],"install action");
     if(language==0){
      var preview=new Border{Child=panel,Padding=new Thickness(0,35,0,0),CornerRadius=new CornerRadius(20),Width=490,
       Background=(Brush)w.Resources["Surface"],HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center};
      Grid.SetRowSpan(preview,3);root.Children.Add(preview);root.Measure(new Size(1080,720));root.Arrange(new Rect(0,0,1080,720));root.UpdateLayout(); Pump(70);
      var shot=new RenderTargetBitmap(490,(int)Math.Ceiling(preview.ActualHeight),96,96,PixelFormats.Pbgra32);
      var visual=new DrawingVisual();using(var dc=visual.RenderOpen()){dc.DrawRectangle(new VisualBrush(preview),null,new Rect(0,0,490,preview.ActualHeight));}shot.Render(visual);var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(shot));
      using(var stream=File.Create("../notes-"+(light?"light":"dark")+".png"))png.Save(stream);
      root.Children.Remove(preview);
     }
     ((Button)actions.Children[0]).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
     Check(Get("downloadedUpdate")!=null&&!(bool)Get("downloadingUpdate"),"dismiss does not install");
     if(language==0){
      var bitmap=new RenderTargetBitmap(1080,720,96,96,PixelFormats.Pbgra32);bitmap.Render(root);
      var crop=new CroppedBitmap(bitmap,new Int32Rect(670,0,410,260));var encoder=new PngBitmapEncoder();encoder.Frames.Add(BitmapFrame.Create(crop));
      using(var stream=File.Create("../update-"+(light?"light":"dark")+".png"))encoder.Save(stream);
     }
     var x=(Button)((Grid)card.Child).Children[2];x.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
     Check(Get("updateCard")==null&&dot.Visibility==Visibility.Visible,"dismiss leaves dot");
    }
   }
   var installWindow=(Window)Call("BuildReleaseDialog",manifest);
   var installRow=(StackPanel)((StackPanel)installWindow.Content).Children[3];
   ((Button)installRow.Children[1]).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
   Pump(350);
   Check(Get("downloadedUpdate")==null&&dot.Visibility==Visibility.Visible,"click rejects corrupt cached file");
   return 0;
  }catch(Exception e){Console.WriteLine(e);return 1;}
 }
}





