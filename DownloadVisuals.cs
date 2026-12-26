using System;using System.Windows;using System.Windows.Media;using System.Windows.Media.Animation;using System.Windows.Shapes;
namespace YouTubeClient {
 public static class DownloadRingAnimation {
  public static readonly DependencyProperty PercentProperty=DependencyProperty.RegisterAttached("Percent",typeof(double),typeof(DownloadRingAnimation),new PropertyMetadata(0.0,Changed));
  static void Changed(DependencyObject sender,DependencyPropertyChangedEventArgs args){var path=sender as Path;if(path==null)return;double value=Math.Max(0,Math.Min(100,(double)args.NewValue));if(value<=0){path.Data=null;return;}if(value>=99.999){path.Data=new EllipseGeometry(new Point(20,20),15,15);return;}double angle=value*3.6,radians=(angle-90)*Math.PI/180;var figure=new PathFigure{StartPoint=new Point(20,5)};figure.Segments.Add(new ArcSegment(new Point(20+15*Math.Cos(radians),20+15*Math.Sin(radians)),new Size(15,15),0,angle>180,SweepDirection.Clockwise,true));path.Data=new PathGeometry(new[]{figure});}
  public static void Set(Path path,double value,bool smooth){double target=Math.Max(0,Math.Min(100,value)),previousTarget=(double)path.GetAnimationBaseValue(PercentProperty);if(Math.Abs(previousTarget-target)<.001)return;double displayed=(double)path.GetValue(PercentProperty);path.BeginAnimation(PercentProperty,null);path.SetValue(PercentProperty,target);if(smooth&&Math.Abs(target-displayed)>.01)path.BeginAnimation(PercentProperty,new DoubleAnimation(displayed,target,TimeSpan.FromMilliseconds(target>=100?150:180)){EasingFunction=new QuadraticEase{EasingMode=EasingMode.EaseOut},FillBehavior=FillBehavior.Stop});}
  public static void Reset(Path path){path.BeginAnimation(PercentProperty,null);path.SetValue(PercentProperty,0.0);path.Data=null;}
 }
}
