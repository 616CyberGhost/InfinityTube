using System;using System.Collections.Generic;using System.Windows;using System.Windows.Controls;
namespace YouTubeClient {
 public static class ResponsiveLayout {
  public static double FitScale(double available,double desired,double maximum=1){if(Double.IsNaN(available)||Double.IsInfinity(available)||available<=0||desired<=0)return maximum;return Math.Min(maximum,available/desired);}
  public static void ObserveViewport(FrameworkElement viewport,Action<Size> apply){bool queued=false;Size previous=new Size();Action request=()=>{if(queued||viewport.Dispatcher.HasShutdownStarted)return;queued=true;viewport.Dispatcher.BeginInvoke(new Action(()=>{queued=false;var size=new Size(Math.Max(0,viewport.ActualWidth),Math.Max(0,viewport.ActualHeight));if(size.Width<=0||size.Height<=0||Math.Abs(size.Width-previous.Width)<.25&&Math.Abs(size.Height-previous.Height)<.25)return;previous=size;apply(size);}),System.Windows.Threading.DispatcherPriority.Loaded);};viewport.SizeChanged+=(s,e)=>request();viewport.Loaded+=(s,e)=>{previous=new Size();request();};request();}
 }
 public partial class Shell {
  bool responsiveLayoutWired;
  void WireResponsiveLayout(){if(responsiveLayoutWired)return;responsiveLayoutWired=true;var root=E<Grid>("Root");ResponsiveLayout.ObserveViewport(root,size=>{var header=E<Grid>("Header");ResizeHeaderForWidth(Math.Max(1,size.Width-header.Margin.Left-header.Margin.Right));ResizeNavigationForSize(size.Width,size.Height);ResizeCards();SizeChannelLayout();SizeWatch();ResizePlayerToolbar();});}
 }
 public sealed class ResponsiveVideoPanel:Panel {
  int columns=1;readonly List<double> rowHeights=new List<double>();
  public static int ColumnsFor(double width){return Math.Max(1,(int)Math.Floor((Math.Max(1,width)+18)/298));}
  double WidthFor(double supplied){if(!Double.IsNaN(supplied)&&!Double.IsInfinity(supplied)&&supplied>0)return supplied;var items=ItemsControl.GetItemsOwner(this);if(items!=null&&items.ActualWidth>0)return items.ActualWidth;var window=Window.GetWindow(this);return window==null?900:Math.Max(240,window.ActualWidth-300);}
  protected override Size MeasureOverride(Size available){double width=WidthFor(available.Width);columns=ColumnsFor(width);rowHeights.Clear();double cell=width/columns;for(int i=0;i<InternalChildren.Count;i++){var child=InternalChildren[i];child.Measure(new Size(cell,Double.PositiveInfinity));int row=i/columns;if(row==rowHeights.Count)rowHeights.Add(0);rowHeights[row]=Math.Max(rowHeights[row],child.DesiredSize.Height);}double height=0;foreach(double row in rowHeights)height+=row;return new Size(width,height);}
  protected override Size ArrangeOverride(Size final){double cell=final.Width/columns,y=0;for(int i=0;i<InternalChildren.Count;i++){int row=i/columns;if(i>0&&i%columns==0)y+=rowHeights[row-1];double height=row<rowHeights.Count?rowHeights[row]:InternalChildren[i].DesiredSize.Height;InternalChildren[i].Arrange(new Rect(i%columns*cell,y,cell,height));}return final;}
 }
 public sealed class VideoAspectBorder:Border {
  protected override Size MeasureOverride(Size available){double width=Double.IsInfinity(available.Width)?304:Math.Max(1,available.Width);double height=Double.IsNaN(Height)?width*9/16:Height;base.MeasureOverride(new Size(width,height));return new Size(width,height);}
 }
}
