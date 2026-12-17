using System;using System.Runtime.InteropServices;using System.Windows;using System.Windows.Controls;using System.Windows.Interop;using System.Windows.Media;using System.Windows.Threading;
namespace YouTubeClient {
 public static class MonitorLayout {
  [StructLayout(LayoutKind.Sequential)]struct NativeRect{public int Left,Top,Right,Bottom;public Rect Rect{get{return new Rect(Left,Top,Math.Max(1,Right-Left),Math.Max(1,Bottom-Top));}}}
  [StructLayout(LayoutKind.Sequential)]struct MonitorInfo{public int Size;public NativeRect Monitor,Work;public uint Flags;}
  [DllImport("user32.dll")]static extern IntPtr MonitorFromWindow(IntPtr handle,uint flags);
  [DllImport("user32.dll",CharSet=CharSet.Auto)]static extern bool GetMonitorInfo(IntPtr monitor,ref MonitorInfo info);
  [DllImport("user32.dll")]static extern bool SetWindowPos(IntPtr handle,IntPtr after,int x,int y,int width,int height,uint flags);
  [DllImport("user32.dll")]static extern uint GetDpiForWindow(IntPtr handle);
  public static IntPtr Current(Window window){return MonitorFromWindow(new WindowInteropHelper(window).Handle,2);}
  public static Rect Bounds(Window window,bool work){var info=new MonitorInfo{Size=Marshal.SizeOf(typeof(MonitorInfo))};if(GetMonitorInfo(Current(window),ref info))return work?info.Work.Rect:info.Monitor.Rect;return work?SystemParameters.WorkArea:new Rect(0,0,SystemParameters.PrimaryScreenWidth,SystemParameters.PrimaryScreenHeight);}
  public static double Scale(Window window){try{uint dpi=GetDpiForWindow(new WindowInteropHelper(window).Handle);if(dpi>0)return dpi/96.0;}catch(EntryPointNotFoundException){}var source=PresentationSource.FromVisual(window);return source!=null&&source.CompositionTarget!=null?source.CompositionTarget.TransformToDevice.M11:1;}
  public static Rect WindowedBounds(Rect work,double scale){double width=Math.Min(1280*scale,Math.Max(1,work.Width-80*scale)),height=Math.Min(800*scale,Math.Max(1,work.Height-80*scale));return new Rect(work.Left+(work.Width-width)/2,work.Top+(work.Height-height)/2,width,height);}
  public static void Place(Window window,Rect bounds){var handle=new WindowInteropHelper(window).Handle;if(handle!=IntPtr.Zero)SetWindowPos(handle,IntPtr.Zero,(int)Math.Round(bounds.X),(int)Math.Round(bounds.Y),(int)Math.Round(bounds.Width),(int)Math.Round(bounds.Height),0x14);}
 }
 public partial class Shell {
  HwndSource displaySource;DispatcherTimer displayResizeTimer;IntPtr activeDisplay;
  void WireMonitorLayout(){displayResizeTimer=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(90)};displayResizeTimer.Tick+=(s,e)=>{displayResizeTimer.Stop();if(window.WindowState==WindowState.Minimized)return;activeDisplay=MonitorLayout.Current(window);if(shellFullscreen&&!expanded){var bounds=MonitorLayout.Bounds(window,false);MonitorLayout.Place(window,bounds);}ResizeCards();SizeChannelLayout();SizeWatch();SyncPlayerOverlay();};window.SourceInitialized+=(s,e)=>{displaySource=HwndSource.FromHwnd(new WindowInteropHelper(window).Handle);if(displaySource!=null)displaySource.AddHook(DisplayMessage);activeDisplay=MonitorLayout.Current(window);};window.LocationChanged+=(s,e)=>{if(displaySource!=null&&MonitorLayout.Current(window)!=activeDisplay)QueueDisplayResize();};window.SizeChanged+=(s,e)=>QueueDisplayResize();window.Closed+=(s,e)=>{displayResizeTimer.Stop();if(displaySource!=null)displaySource.RemoveHook(DisplayMessage);};}
  void QueueDisplayResize(){if(displayResizeTimer==null||window.Dispatcher.HasShutdownStarted)return;displayResizeTimer.Stop();displayResizeTimer.Start();}
  IntPtr DisplayMessage(IntPtr hwnd,int message,IntPtr wParam,IntPtr lParam,ref bool handled){if(message==0x02E0||message==0x007E||message==0x001A)QueueDisplayResize();return IntPtr.Zero;}
 }
}
