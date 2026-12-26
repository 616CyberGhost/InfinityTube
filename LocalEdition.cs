using System.Reflection;
using System.Windows;
using System.Windows.Controls;

namespace YouTubeClient {
 public partial class Shell {
  bool installingUpdate { get { return false; } }
  string UpdateLabel(string pt){return Localization.Translate(pt,prefs.InterfaceLanguage);}
  void RevealStartupUpdate(){}
  void WireUpdates(){
   var settings=E<FrameworkElement>("LocalFilesSettings").Parent as StackPanel;
   if(settings==null)return;
   var version=new TextBlock { Text="InfinityTube "+Assembly.GetExecutingAssembly().GetName().Version.ToString(3), Margin=new Thickness(0,20,0,8)};
   settings.Children.Insert(settings.Children.IndexOf(E<FrameworkElement>("LocalFilesSettings")),version);
  }
 }
}
