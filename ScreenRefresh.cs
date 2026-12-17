using System;using System.Collections.Generic;using System.Runtime.InteropServices;using System.Windows;using System.Windows.Controls;using System.Windows.Interop;using System.Windows.Threading;
namespace YouTubeClient {public partial class Shell {
 readonly Dictionary<string,FrameworkElement> pages=new Dictionary<string,FrameworkElement>();bool refreshPending;
 void ShowOnlyPage(string name){var host=E<Grid>("ContentArea");if(pages.Count==0)foreach(string id in new[]{"Library","Watch","Account","Settings","Embedded","Downloads"})pages[id]=E<FrameworkElement>(id);foreach(var page in pages.Values)page.Visibility=Visibility.Collapsed;host.Children.Clear();FrameworkElement selected;
 if(pages.TryGetValue(name,out selected)){
  DetachFromParent(selected);
  host.Children.Add(selected);
  selected.Visibility=Visibility.Visible;
  if(SystemParameters.ClientAreaAnimation){selected.BeginAnimation(UIElement.OpacityProperty,new System.Windows.Media.Animation.DoubleAnimation(0,1,TimeSpan.FromMilliseconds(170)));if(name!="Watch"&&name!="Embedded"){var move=new System.Windows.Media.TranslateTransform(0,7);selected.RenderTransform=move;move.BeginAnimation(System.Windows.Media.TranslateTransform.YProperty,new System.Windows.Media.Animation.DoubleAnimation(7,0,TimeSpan.FromMilliseconds(180)){EasingFunction=new System.Windows.Media.Animation.CubicEase{EasingMode=System.Windows.Media.Animation.EasingMode.EaseOut}});}}}RefreshScreen();}
 static void DetachFromParent(FrameworkElement element){if(element==null)return;var panel=element.Parent as Panel;if(panel!=null){panel.Children.Remove(element);return;}var content=element.Parent as ContentControl;if(content!=null&&Object.ReferenceEquals(content.Content,element)){content.Content=null;return;}var decorator=element.Parent as Decorator;if(decorator!=null&&Object.ReferenceEquals(decorator.Child,element))decorator.Child=null;}
 void RefreshScreen(){if(refreshPending)return;refreshPending=true;window.Dispatcher.BeginInvoke(new Action(()=>{refreshPending=false;var root=E<FrameworkElement>("Root");root.InvalidateMeasure();root.InvalidateArrange();root.InvalidateVisual();window.UpdateLayout();Localization.Apply(window,prefs.InterfaceLanguage);root.InvalidateVisual();var source=PresentationSource.FromVisual(window) as HwndSource;if(source!=null)RedrawWindow(source.Handle,IntPtr.Zero,IntPtr.Zero,0x785);}),DispatcherPriority.Render);}
 [DllImport("user32.dll")]static extern bool RedrawWindow(IntPtr hwnd,IntPtr rect,IntPtr region,uint flags);
}}
