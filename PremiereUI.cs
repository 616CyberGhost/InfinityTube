using System;using System.Collections.Generic;using System.Globalization;using System.Linq;using System.Threading;using System.Windows;using System.Windows.Controls;using System.Windows.Media;using System.Windows.Media.Animation;using System.Windows.Shapes;using System.Windows.Threading;
namespace YouTubeClient {
 public partial class NativeVideo {
  public DateTime? ScheduledUtc {get;set;}public bool IsUpcoming {get;set;}
  public string PremiereLabel {get{int lang=InAppPanels.Language;return !ScheduledUtc.HasValue?(lang==1?"Scheduled premiere":lang==2?"Estreno programado":"Estreia agendada"):(lang==1?"Premieres in ":lang==2?"Estreno en ":"Estreia em ")+PremiereDisplay.Countdown(ScheduledUtc.Value-DateTime.UtcNow,lang);}}
  public void RefreshPremiereLabel(){if(PropertyChanged!=null)PropertyChanged(this,new System.ComponentModel.PropertyChangedEventArgs("DurationLabel"));}
 }
 public sealed class PremiereStartGate {
  string video;DateTime nextAttemptUtc;
  public bool TryTake(string videoId,DateTime? scheduledUtc,DateTime nowUtc){
   if(!NativeBackend.IsVideoId(videoId)||!scheduledUtc.HasValue||scheduledUtc.Value>nowUtc)return false;
   if(video==videoId&&nowUtc<nextAttemptUtc)return false;
   video=videoId;nextAttemptUtc=nowUtc.AddSeconds(30);return true;
  }
 }
 public static class PremiereDisplay {
  public static string Countdown(TimeSpan remaining,int lang){if(remaining.TotalSeconds<=0)return lang==1?"Waiting for premiere":lang==2?"Esperando estreno":"Aguardando estreia";return (remaining.Days>0?remaining.Days.ToString(CultureInfo.InvariantCulture)+"d ":"")+remaining.ToString(@"hh\:mm\:ss");}
  public static Grid Clock(){var clock=new Grid{Width=54,Height=54,HorizontalAlignment=HorizontalAlignment.Center,Margin=new Thickness(0,0,0,16)};clock.Children.Add(new Ellipse{Stroke=Brushes.White,StrokeThickness=2});clock.Children.Add(new Ellipse{Width=4,Height=4,Fill=Brushes.White});var now=DateTime.Now;double[] angles={(now.Hour%12)*30+now.Minute*.5,now.Minute*6+now.Second*.1,now.Second*6};double[] lengths={13,19,21};double[] seconds={43200,3600,60};for(int i=0;i<3;i++){var rotate=new RotateTransform(angles[i],27,27);var hand=new Line{X1=27,Y1=27,X2=27,Y2=27-lengths[i],Stroke=i==2?new SolidColorBrush(Color.FromRgb(255,55,100)):Brushes.White,StrokeThickness=i==0?3:2,StrokeEndLineCap=PenLineCap.Round,RenderTransform=rotate};clock.Children.Add(hand);double duration=seconds[i],angle=angles[i];hand.Loaded+=(s,e)=>rotate.BeginAnimation(RotateTransform.AngleProperty,new DoubleAnimation(angle,angle+360,TimeSpan.FromSeconds(duration)){RepeatBehavior=RepeatBehavior.Forever});hand.Unloaded+=(s,e)=>rotate.BeginAnimation(RotateTransform.AngleProperty,null);}return clock;}
 }
 public partial class Shell {
  DispatcherTimer premiereTimer;CancellationTokenSource premiereRequest;Grid premiereStage;TextBlock premiereSchedule;DateTime nextPremiereCardTick;PremiereStartGate premiereStartGate;bool premiereStartQueued;
  void StopScheduledPremiere(){if(premiereRequest!=null){premiereRequest.Cancel();premiereRequest.Dispose();premiereRequest=null;}if(premiereTimer!=null){premiereTimer.Stop();premiereTimer=null;}premiereStage=null;premiereSchedule=null;}
  void ShowScheduledPremiere(string title,string message,DateTime? scheduledUtc){
   StopScheduledPremiere();if(current==null||section!="watch")return;current.IsUpcoming=true;if(scheduledUtc.HasValue)current.ScheduledUtc=scheduledUtc;current.RefreshPremiereLabel();
   var host=E<Border>("PlayerHost");var stage=new Grid{Background=Brushes.Black};premiereStage=stage;
   var notice=new StackPanel{VerticalAlignment=VerticalAlignment.Center,HorizontalAlignment=HorizontalAlignment.Center,Margin=new Thickness(28),MaxWidth=660};notice.Children.Add(PremiereDisplay.Clock());
   notice.Children.Add(new TextBlock{Text=title,Foreground=Brushes.White,FontSize=22,FontWeight=FontWeights.SemiBold,TextWrapping=TextWrapping.Wrap,TextAlignment=TextAlignment.Center});
   notice.Children.Add(new TextBlock{Text=message,Foreground=Brushes.LightGray,FontSize=15,Margin=new Thickness(0,12,0,0),TextWrapping=TextWrapping.Wrap,TextAlignment=TextAlignment.Center});
   premiereSchedule=new TextBlock{Foreground=Brushes.White,FontSize=16,Margin=new Thickness(0,18,0,0),TextWrapping=TextWrapping.Wrap,TextAlignment=TextAlignment.Center};notice.Children.Add(premiereSchedule);
   stage.Children.Add(notice);host.Child=stage;UpdatePremiereSchedule();premiereTimer=new DispatcherTimer{Interval=TimeSpan.FromSeconds(1)};premiereTimer.Tick+=(s,e)=>UpdatePremiereSchedule();premiereTimer.Start();
   stage.Unloaded+=(s,e)=>{if(premiereStage==stage)StopScheduledPremiere();};E<TextBlock>("PlayerStatus").Text="";SizeWatch();WatchSuggestions();
  }
  void UpdatePremiereSchedule(){if(premiereSchedule==null||current==null||section!="watch")return;int lang=prefs.InterfaceLanguage;if(!current.ScheduledUtc.HasValue){premiereSchedule.Text=lang==1?"Checking official premiere time…":lang==2?"Consultando la hora oficial del estreno…":"Consultando o horário oficial da estreia…";return;}premiereSchedule.Text=(lang==1?"Premiere: ":lang==2?"Estreno: ":"Estreia: ")+current.ScheduledUtc.Value.ToLocalTime().ToString("g",Localization.Culture)+Environment.NewLine+PremiereDisplay.Countdown(current.ScheduledUtc.Value-DateTime.UtcNow,lang);QueuePremierePlayback();}
  void QueuePremierePlayback(){
   if(premiereStartQueued||premiereStage==null||current==null||section!="watch"||player!=null||!current.ScheduledUtc.HasValue||current.ScheduledUtc.Value>DateTime.UtcNow||window.Dispatcher.HasShutdownStarted||window.Dispatcher.HasShutdownFinished)return;
   if(premiereStartGate==null)premiereStartGate=new PremiereStartGate();if(!premiereStartGate.TryTake(current.Id,current.ScheduledUtc,DateTime.UtcNow))return;
   var stage=premiereStage;var video=current;int stamp=generation;premiereStartQueued=true;
   window.Dispatcher.BeginInvoke(new Action(()=>{premiereStartQueued=false;if(stage!=premiereStage||current!=video||stamp!=generation||section!="watch"||player!=null)return;Open(video);}),DispatcherPriority.Background);
  }
  async void LoadScheduledPremiereTime(NativeVideo video,int stamp){
   if(premiereStage==null)return;var stage=premiereStage;var cancel=new CancellationTokenSource();premiereRequest=cancel;
   try{var date=video.ScheduledUtc??await NativeBackend.GetOfficialPremiereUtcAsync(video.Id,cancel.Token);if(cancel.IsCancellationRequested||stage!=premiereStage||stamp!=generation||current!=video||section!="watch")return;
    if(date.HasValue){video.ScheduledUtc=date;video.RefreshPremiereLabel();UpdatePremiereSchedule();}else if(premiereSchedule!=null){int lang=prefs.InterfaceLanguage;premiereSchedule.Text=lang==1?"YouTube has not provided a premiere time.":lang==2?"YouTube no ha proporcionado la hora del estreno.":"O YouTube não forneceu o horário da estreia.";if(premiereTimer!=null)premiereTimer.Stop();}
   }catch(OperationCanceledException){}catch{}finally{if(premiereRequest==cancel){premiereRequest=null;cancel.Dispose();}}
  }
  void PremiereCardTick(){if(DateTime.UtcNow<nextPremiereCardTick||section!="search")return;nextPremiereCardTick=DateTime.UtcNow.AddSeconds(1);foreach(var video in displayed.Where(v=>v.IsUpcoming))video.RefreshPremiereLabel();}
 }
}
