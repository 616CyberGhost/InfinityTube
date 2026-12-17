using System;using System.Windows.Documents;using System.Collections.Generic;using System.Windows;using System.Windows.Controls;using System.Windows.Input;using System.Windows.Media;using System.Windows.Media.Animation;
namespace YouTubeClient {
 public static class InAppPanels {
  static readonly Dictionary<Window,List<Window>> active=new Dictionary<Window,List<Window>>();
  public static int Language;
  public static bool IsOpen(Window owner){return active.ContainsKey(owner);}
  public static void Show(Window owner,Window dialog,bool aboveCurrentPanel=false){
   List<Window> currentLayers;
   Window visualOwner=aboveCurrentPanel&&active.TryGetValue(owner,out currentLayers)&&currentLayers.Count>0
    ?currentLayers[currentLayers.Count-1]:owner;
   var root=owner.FindName("Root") as FrameworkElement;if(root==null)return;
   var content=dialog.Content as UIElement;Localization.Apply(content,Language);dialog.Content=null;
   var shade=new Grid{Background=new SolidColorBrush(Color.FromArgb(170,0,0,0)),Focusable=true};
   var card=new Border{Opacity=0,CornerRadius=new CornerRadius(20),Width=Math.Min(dialog.Width,Math.Max(280,owner.ActualWidth-48)),MaxHeight=Math.Max(200,owner.ActualHeight-48),HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center,BorderThickness=new Thickness(1)};
   if(dialog.Title=="Notificações"){card.HorizontalAlignment=HorizontalAlignment.Right;card.VerticalAlignment=VerticalAlignment.Top;card.Margin=new Thickness(0,100,20,20);card.Width=Math.Min(600,owner.ActualWidth-40);}
   card.SetResourceReference(Border.BorderBrushProperty,"Line");card.SetResourceReference(Border.BackgroundProperty,"Surface");card.SetResourceReference(TextElement.ForegroundProperty,"Fg");
   var body=new DockPanel();var close=new Button{Content="\uE5CD",FontFamily=Navigation.Icons,FontSize=21,Width=34,Height=34,Padding=new Thickness(0),Style=(Style)owner.Resources["Round"],HorizontalAlignment=HorizontalAlignment.Right,ToolTip=Localization.Translate("Fechar",Language),Margin=new Thickness(0,10,12,4)};DockPanel.SetDock(close,Dock.Top);body.Children.Add(close);if(content!=null)body.Children.Add(content);card.Child=body;shade.Children.Add(card);
   // An owned surface covers HWND video without removing or pausing its decoder.
   var layer=new Window{Owner=visualOwner,WindowStyle=WindowStyle.None,AllowsTransparency=true,Background=Brushes.Transparent,ShowInTaskbar=false,ResizeMode=ResizeMode.NoResize,Content=shade,FontFamily=owner.FontFamily,FontSize=owner.FontSize};layer.Resources.MergedDictionaries.Add(owner.Resources);layer.SetResourceReference(Control.ForegroundProperty,"Fg");
   List<Window> layers;if(!active.TryGetValue(owner,out layers)){layers=new List<Window>();active[owner]=layers;}layers.Add(layer);
   Action place=()=>{if(!owner.IsVisible||owner.WindowState==WindowState.Minimized){layer.Hide();return;}var source=PresentationSource.FromVisual(owner);if(source==null||source.CompositionTarget==null)return;var at=source.CompositionTarget.TransformFromDevice.Transform(root.PointToScreen(new Point()));layer.Left=at.X;layer.Top=at.Y;layer.Width=Math.Max(1,root.ActualWidth);layer.Height=Math.Max(1,root.ActualHeight);card.MaxHeight=Math.Max(120,root.ActualHeight-40);card.Width=Math.Min(dialog.Width,Math.Max(280,root.ActualWidth-48));if(!layer.IsVisible)layer.Show();};
   EventHandler moved=(s,e)=>place();SizeChangedEventHandler resized=(s,e)=>place();EventHandler state=(s,e)=>place();owner.LocationChanged+=moved;owner.SizeChanged+=resized;owner.StateChanged+=state;
   bool closed=false,layerClosing=false;layer.Closing+=(s,e)=>layerClosing=true;dialog.Closed+=(s,e)=>{if(closed)return;closed=true;owner.LocationChanged-=moved;owner.SizeChanged-=resized;owner.StateChanged-=state;List<Window> remaining;if(active.TryGetValue(owner,out remaining)){remaining.Remove(layer);if(remaining.Count==0)active.Remove(owner);}layer.Content=null;if(content!=null)body.Children.Remove(content);if(!layerClosing)layer.Close();if(aboveCurrentPanel&&visualOwner.IsVisible)visualOwner.Activate();else if(owner.IsVisible&&!active.ContainsKey(owner))owner.Activate();};
   layer.Closed+=(s,e)=>{if(!closed)dialog.Close();};close.Click+=(s,e)=>dialog.Close();shade.PreviewMouseDown+=(s,e)=>{if(Object.ReferenceEquals(e.OriginalSource,shade)){dialog.Close();e.Handled=true;}};layer.PreviewKeyDown+=(s,e)=>{if(e.Key==Key.Escape){dialog.Close();e.Handled=true;}};
   var move=new TranslateTransform(0,6);card.RenderTransform=move;layer.ContentRendered+=(s,e)=>{card.BeginAnimation(UIElement.OpacityProperty,new DoubleAnimation(0,1,TimeSpan.FromMilliseconds(180)){FillBehavior=FillBehavior.HoldEnd});move.BeginAnimation(TranslateTransform.YProperty,new DoubleAnimation(6,0,TimeSpan.FromMilliseconds(200)){EasingFunction=new CubicEase{EasingMode=EasingMode.EaseOut}});};place();shade.Focus();
  }
 }
}
