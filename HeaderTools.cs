using System;
using System.Linq;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using System.Windows.Input;
using ShapePath=System.Windows.Shapes.Path;

namespace YouTubeClient {
 public partial class Shell {
  Button headerBack,headerNext;
  Border themeTrack;
  DayNightGlyph themeGlyph;
  TranslateTransform themeSlide;
  bool? headerLight;

  // One reversible clock drives the thumb, track and eclipse together.
  sealed class DayNightGlyph : FrameworkElement {
   public static readonly DependencyProperty PhaseProperty=DependencyProperty.Register("Phase",typeof(double),typeof(DayNightGlyph),
    new FrameworkPropertyMetadata(0d,FrameworkPropertyMetadataOptions.AffectsRender,
     (o,e)=>((DayNightGlyph)o).SyncTrack((double)e.NewValue)));
   readonly TranslateTransform slide;
   readonly SolidColorBrush tint=new SolidColorBrush();
   public DayNightGlyph(TranslateTransform thumb,Border track){
    Width=Height=20;Margin=new Thickness(0,0,7,0);
    slide=thumb;track.Background=tint;SyncTrack(0);
   }
   void SyncTrack(double phase){
    slide.X=16*phase;
    tint.Color=Color.FromRgb((byte)(130+38*phase),(byte)(60-14*phase),(byte)(222+33*phase));
   }
   public void Change(bool light,bool animate){
    double from=(double)GetValue(PhaseProperty),to=light?0:1;
    if(!animate||Math.Abs(to-from)<.001){BeginAnimation(PhaseProperty,null);SetValue(PhaseProperty,to);return;}
    var duration=TimeSpan.FromMilliseconds(390*Math.Sqrt(Math.Abs(to-from)));
    BeginAnimation(PhaseProperty,new DoubleAnimation(from,to,duration){
     EasingFunction=new SineEase{EasingMode=EasingMode.EaseInOut},FillBehavior=FillBehavior.HoldEnd});
   }
   protected override void OnRender(DrawingContext dc){
    double p=(double)GetValue(PhaseProperty);
    var ink=new SolidColorBrush(Color.FromRgb((byte)(122+81*p),(byte)(42+112*p),(byte)(206+49*p)));
    var pen=new Pen(ink,1.6){StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round,LineJoin=PenLineJoin.Round};
    var center=new Point(10,10);
    double r=3.95+3.65*p,ray=1-Math.Min(1,p*1.8);
    if(ray>0){
     dc.PushOpacity(ray);
     for(int i=0;i<8;i++){
      double angle=i*Math.PI/4+p*1.25;
      var direction=new Vector(Math.Cos(angle),Math.Sin(angle));
      dc.DrawLine(pen,center+direction*(9-2.1*ray),center+direction*9);
     }
     dc.Pop();
    }
    Geometry disc=new EllipseGeometry(center,r,r);
    double offset=10.4-6.8*p;
    if(offset*Math.Sqrt(2)<r+6.9)
     disc=new CombinedGeometry(GeometryCombineMode.Exclude,disc,new EllipseGeometry(new Point(10+offset,10-offset),6.9,6.9));
    dc.DrawGeometry(null,pen,disc);
   }
  }
  static ShapePath HeaderLine(string data,double weight){
   return new ShapePath{Data=Geometry.Parse(data),StrokeThickness=weight,StrokeStartLineCap=PenLineCap.Round,
    StrokeEndLineCap=PenLineCap.Round,StrokeLineJoin=PenLineJoin.Round,VerticalAlignment=VerticalAlignment.Center,HorizontalAlignment=HorizontalAlignment.Center};
  }
  static ControlTemplate HeaderButtonTemplate(bool arrow){
   var xaml=@"<ControlTemplate xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation'
     xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' TargetType='Button'>
    <Border x:Name='Pill' Margin='0,1' BorderThickness='1' CornerRadius='12'
      Background='{TemplateBinding Background}' BorderBrush='{TemplateBinding BorderBrush}'>
     <ContentPresenter VerticalAlignment='Center' HorizontalAlignment='Center'/>
    </Border>
    <ControlTemplate.Triggers>
     <Trigger Property='IsMouseOver' Value='True'><Setter TargetName='Pill' Property='Background' Value='#209B42FA'/><Setter TargetName='Pill' Property='BorderBrush' Value='#A958F4'/></Trigger>
     <Trigger Property='IsKeyboardFocused' Value='True'><Setter TargetName='Pill' Property='BorderBrush' Value='#A958F4'/></Trigger>
     <Trigger Property='IsPressed' Value='True'><Setter TargetName='Pill' Property='Background' Value='#7F27C8'/><Setter Property='Foreground' Value='White'/></Trigger>
     <Trigger Property='IsEnabled' Value='False'><Setter Property='Opacity' Value='0.53'/></Trigger>
    </ControlTemplate.Triggers>
   </ControlTemplate>";
   if(!arrow)xaml=xaml.Replace("#7F27C8","#25A958F4");
   return (ControlTemplate)System.Windows.Markup.XamlReader.Parse(xaml);
  }
  Button HistoryArrow(bool back){
   var arrow=HeaderLine(back?"M7,1 L2,6 L7,11 M2,6 H15":"M10,1 L15,6 L10,11 M15,6 H2",1.65);
   var b=new Button{Content=arrow,Width=31,Height=24,Margin=new Thickness(0,0,4,0),IsEnabled=false,Padding=new Thickness(0),
    Cursor=Cursors.Hand,Style=null,FocusVisualStyle=null,Template=HeaderButtonTemplate(true)};
   b.SetResourceReference(Control.ForegroundProperty,"Fg");
   b.SetResourceReference(Control.BackgroundProperty,"Surface");
   b.SetResourceReference(Control.BorderBrushProperty,"Line");
   arrow.SetBinding(ShapePath.StrokeProperty,new System.Windows.Data.Binding("Foreground"){Source=b});
   var shift=new TranslateTransform();arrow.RenderTransform=shift;
   Action<double> move=x=>{
    if(SystemParameters.ClientAreaAnimation)shift.BeginAnimation(TranslateTransform.XProperty,new DoubleAnimation(x,TimeSpan.FromMilliseconds(120)));
   };
   b.MouseEnter+=(s,e)=>{if(b.IsEnabled)move(back?-1:1);};
   b.MouseLeave+=(s,e)=>move(0);
   b.Click+=(s,e)=>GoInHeader(back?-1:1);
   return b;
  }
  void WireHeaderTools(Grid header){
   var nav=new StackPanel{Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Left,VerticalAlignment=VerticalAlignment.Center};
   headerBack=HistoryArrow(true);headerNext=HistoryArrow(false);
   nav.Children.Add(headerBack);nav.Children.Add(headerNext);Grid.SetRow(nav,0);header.Children.Add(nav);
   var toggle=E<Button>("ThemeButton");
   toggle.Style=null;toggle.Template=HeaderButtonTemplate(false);toggle.Background=toggle.BorderBrush=Brushes.Transparent;toggle.FocusVisualStyle=null;toggle.Width=76;toggle.Padding=new Thickness(0);toggle.Cursor=Cursors.Hand;
   var panel=new StackPanel{Orientation=Orientation.Horizontal,IsHitTestVisible=false,VerticalAlignment=VerticalAlignment.Center};
   themeSlide=new TranslateTransform();
   var knob=new Border{Width=16,Height=16,CornerRadius=new CornerRadius(8),Background=Brushes.White,HorizontalAlignment=HorizontalAlignment.Left,
    RenderTransform=themeSlide,Effect=new System.Windows.Media.Effects.DropShadowEffect{BlurRadius=3,ShadowDepth=1,Opacity=.24}};
   themeTrack=new Border{Width=36,Height=20,CornerRadius=new CornerRadius(10),Padding=new Thickness(2),Child=knob};
   themeGlyph=new DayNightGlyph(themeSlide,themeTrack);
   panel.Children.Add(themeGlyph);
   panel.Children.Add(themeTrack);toggle.Content=panel;
   PaintHeaderTheme(false);
  }
  void PaintHeaderTheme(bool animate){
   if(themeTrack==null)return;
   headerBack.ToolTip=OwnVideoText("Voltar","Back","Atrás");
   headerNext.ToolTip=OwnVideoText("Avançar","Forward","Adelante");
   var toggle=E<Button>("ThemeButton");
   string label=prefs.Light?OwnVideoText("Ativar tema escuro","Use dark theme","Activar tema oscuro"):OwnVideoText("Ativar tema claro","Use light theme","Activar tema claro");
   toggle.ToolTip=label;System.Windows.Automation.AutomationProperties.SetName(toggle,label);
   foreach(var arrow in new[]{headerBack,headerNext})System.Windows.Automation.AutomationProperties.SetName(arrow,(string)arrow.ToolTip);
   if(headerLight==prefs.Light)return;
   headerLight=prefs.Light;
   themeGlyph.Change(prefs.Light,animate);
  }

  sealed class HeaderLocation {internal string Key;internal Action Open;}
  readonly List<HeaderLocation> headerTrail=new List<HeaderLocation>();
  int headerIndex=-1;
  bool headerQueued;
  string headerServiceUrl;
  void ClearHeaderTrail(){headerTrail.Clear();headerIndex=-1;PaintHeaderTrail();}
  void PaintHeaderTrail(){
   if(headerBack==null)return;
   headerBack.IsEnabled=headerIndex>0;
   headerNext.IsEnabled=headerIndex>=0&&headerIndex<headerTrail.Count-1;
  }
  void RecordHeaderLocation(string key,Action go){
   if(go==null)return;
   var here=new HeaderLocation{Key=key,Open=go};
   if(headerIndex>=0&&headerTrail[headerIndex].Key==key)headerTrail[headerIndex]=here;
   else{
    if(headerIndex+1<headerTrail.Count)headerTrail.RemoveRange(headerIndex+1,headerTrail.Count-headerIndex-1);
    headerTrail.Add(here);
    if(headerTrail.Count>48)headerTrail.RemoveAt(0);
    headerIndex=headerTrail.Count-1;
   }
   PaintHeaderTrail();
  }
  void GoInHeader(int step){
   int next=headerIndex+step;
   if(next<0||next>=headerTrail.Count)return;
   int prior=headerIndex;
   headerIndex=next;PaintHeaderTrail();
   try{headerTrail[next].Open();}catch(Exception ex){headerIndex=prior;PaintHeaderTrail();Toast(CleanError(ex));}
  }
  // Coalesce page switches made while constructing a channel or loading more cards.
  void QueueHeaderLocation(){
   if(headerBack==null||headerQueued)return;
   headerQueued=true;
   window.Dispatcher.BeginInvoke(new Action(()=>{headerQueued=false;CaptureHeaderLocation();}),DispatcherPriority.Normal);
  }
  void CaptureHeaderLocation(){
   string key=section;
   switch(section){
    case "history":RecordHeaderLocation(key,()=>LocalList(false));break;
    case "favorites":RecordHeaderLocation(key,ShowFavorites);break;
    case "downloads":case "later":RecordHeaderLocation("downloads",ShowDownloads);break;
    case "settings":RecordHeaderLocation(key,Settings);break;
    case "category":{
     string title=categoryTitle,q=categoryQuery;int type=categoryType;bool live=categoryLive;
     RecordHeaderLocation(key+":"+q+":"+type+":"+live,()=>CategoryPage(title,q,type,live,false));break;}
    case "shorts":case "search":{
     var filters=activeFilters.Copy();string q=lastQuery;bool shorts=section=="shorts";
     RecordHeaderLocation(key+":"+q,()=>{activeFilters=filters.Copy();Search(q,shorts);});break;}
    case "internal":RecordHeaderLocation(key+":"+internalId,accountReload);break;
    case "account":{
     var hero=E<FrameworkElement>("ChannelHero");
     if(hero!=null&&hero.Visibility==Visibility.Visible&&channelPage!=null){
      var channel=channelPage;string tab=channelTabName;
      RecordHeaderLocation("channel:"+channel.Id+":"+tab,()=>{requestedChannelTab=tab;Channel(channel);});
     }else RecordHeaderLocation(key+":"+prefs.LastAccountTitle,accountReload);
     break;}
    case "browse":{var list=returnPlaylist;if(list!=null)RecordHeaderLocation(key+":"+list.Id,()=>OpenResult(list));break;}
    case "watch":{
     var video=current;if(video==null)return;
     var source=queue==null?new List<NativeVideo>():queue.ToList();
     bool fromList=playlistQueue,local=playingDownloads,audio=requestedLocalAudio==true||(lastStream!=null&&String.Equals(System.IO.Path.GetExtension(lastStream.LocalPath),".mp3",StringComparison.OrdinalIgnoreCase));
     // Keep a playlist as one stop even after auto-advance. Forward resumes the latest item.
     RecordHeaderLocation(fromList?"watch:playlist":key+":"+video.Id,()=>{
      if(local)PlaySavedMedia(video,audio);else Open(video);
      queue=source.ToList();playlistQueue=fromList;
     });break;}
    case "embedded":{var url=headerServiceUrl;if(!String.IsNullOrEmpty(url))RecordHeaderLocation(key+":"+url,()=>EmbeddedService(url));break;}
   }
  }
 }
}
