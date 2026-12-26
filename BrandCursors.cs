using System;using System.IO;using System.Windows;using System.Windows.Input;using System.Windows.Controls;using System.Windows.Controls.Primitives;using System.Windows.Media;
namespace YouTubeClient {
 public static class BrandCursors {
  static Cursor arrow,hand;static bool initialized;
  public static void Initialize(){if(initialized)return;initialized=true;try{
   string folder=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Assets","Cursors");arrow=new Cursor(InstalledResources.Open(Path.Combine(folder,"arrow.cur")));hand=new Cursor(InstalledResources.Open(Path.Combine(folder,"hand.cur")));
   EventManager.RegisterClassHandler(typeof(Window),FrameworkElement.LoadedEvent,new RoutedEventHandler((s,e)=>{var window=s as Window;if(window!=null&&window.Cursor==null)window.Cursor=arrow;}));
   EventManager.RegisterClassHandler(typeof(FrameworkElement),Mouse.QueryCursorEvent,new QueryCursorEventHandler(Apply),true);
  }catch{arrow=hand=null;}}
  static Cursor Desired(DependencyObject source,Cursor proposed){
   if(proposed==Cursors.None||proposed==Cursors.Wait||proposed==Cursors.SizeWE||proposed==Cursors.SizeNS||proposed==Cursors.SizeNWSE||proposed==Cursors.SizeNESW)return proposed;
   for(int depth=0;source!=null&&depth<40;depth++){
    if(source is TextBoxBase||source is PasswordBox)return Cursors.IBeam;
    var element=source as FrameworkElement;var local=element==null?null:element.Cursor;
    if(local!=null&&local!=arrow){if(local==Cursors.Hand||local==Cursors.SizeAll)return hand;if(local==Cursors.Arrow)return arrow;return local;}
    var button=source as ButtonBase;if(button!=null&&button.IsEnabled)return hand;
    var menu=source as MenuItem;if(menu!=null&&menu.IsEnabled)return hand;
    DependencyObject parent=null;if(source is Visual)parent=VisualTreeHelper.GetParent(source);if(parent==null)parent=LogicalTreeHelper.GetParent(source);source=parent;
   }
   return proposed==Cursors.Hand||proposed==Cursors.SizeAll?hand:proposed==Cursors.Arrow?arrow:proposed;
  }
  static void Apply(object sender,QueryCursorEventArgs e){if(arrow==null||hand==null)return;var desired=Desired(sender as DependencyObject,e.Cursor);if(desired!=null){e.Cursor=desired;if(desired==arrow||desired==hand)e.Handled=true;}}
 }
}
