using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
namespace YouTubeClient {
 internal static class UploadPosterCache {
  static string PathFor(string id){
   return System.IO.Path.Combine(Storage.Folder,"UploadPosters",id+".jpg");
  }
  internal static void Keep(string id,string file){
   if(!NativeBackend.IsVideoId(id))return;
   try{
    string path=PathFor(id);
    System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(path));
    System.IO.File.Copy(file,path,true);
   }catch(System.IO.IOException){}catch(UnauthorizedAccessException){}
  }
  internal static System.Windows.Media.Imaging.BitmapSource Read(string url){
   Uri uri;
   if(!Uri.TryCreate(url,UriKind.Absolute,out uri)||uri.Host!="i.ytimg.com")return null;
   var parts=uri.AbsolutePath.Split('/');
   if(parts.Length!=4||(parts[1]!="vi"&&parts[1]!="vi_webp")||!NativeBackend.IsVideoId(parts[2]))return null;
   try{
    var bitmap=new System.Windows.Media.Imaging.BitmapImage();
    using(var input=System.IO.File.OpenRead(PathFor(parts[2]))){
     bitmap.BeginInit();
     bitmap.CacheOption=System.Windows.Media.Imaging.BitmapCacheOption.OnLoad;
     bitmap.StreamSource=input;
     bitmap.EndInit();
    }
    bitmap.Freeze();
    return bitmap;
   }catch(System.IO.IOException){return null;}catch(UnauthorizedAccessException){return null;}catch(NotSupportedException){return null;}catch(System.Runtime.InteropServices.COMException){return null;}
  }
 }
 public static class UploadProcessingProgress {
  public static int? Calculate(string processed,string total){decimal done,count;if(!Decimal.TryParse(processed,System.Globalization.NumberStyles.None,CultureInfo.InvariantCulture,out done)||!Decimal.TryParse(total,System.Globalization.NumberStyles.None,CultureInfo.InvariantCulture,out count)||count<=0||done<0)return null;return (int)Math.Max(0,Math.Min(100,Math.Floor(done/count*100)));}
 }
 public partial class Shell {
  System.Threading.CancellationTokenSource uploadMonitorLifetime;bool uploadMonitorWired;readonly System.Collections.Generic.Dictionary<string,System.Threading.Tasks.Task<UploadProcessingInfo>> uploadMonitors=new System.Collections.Generic.Dictionary<string,System.Threading.Tasks.Task<UploadProcessingInfo>>();
  void EnsureUploadMonitor(){if(uploadMonitorWired)return;uploadMonitorWired=true;uploadMonitorLifetime=new System.Threading.CancellationTokenSource();window.Closed+=(s,e)=>uploadMonitorLifetime.Cancel();}
  System.Threading.Tasks.Task<UploadProcessingInfo> TrackUploadedProcessing(string id,AccountService source){EnsureUploadMonitor();System.Threading.Tasks.Task<UploadProcessingInfo> task;if(uploadMonitors.TryGetValue(id,out task)&&!task.IsCompleted)return task;task=MonitorUploadedProcessing(id,source,profileStamp,uploadMonitorLifetime.Token);uploadMonitors[id]=task;ReleaseUploadMonitor(id,task);return task;}
  async void ReleaseUploadMonitor(string id,System.Threading.Tasks.Task<UploadProcessingInfo> task){
   try{await task;}catch{ /* The upload dialog observes failures separately. */ }
   System.Threading.Tasks.Task<UploadProcessingInfo> current;
   if(uploadMonitors.TryGetValue(id,out current)&&current==task)uploadMonitors.Remove(id);
  }
  async System.Threading.Tasks.Task<UploadProcessingInfo> MonitorUploadedProcessing(string id,AccountService source,int profile,System.Threading.CancellationToken cancel){UploadProcessingInfo latest=null;int failures=0;try{for(int attempt=0;attempt<120;attempt++){cancel.ThrowIfCancellationRequested();if(profile!=profileStamp)return latest;bool failed=false;try{var update=await source.GetUploadProcessingInfoAsync(id,cancel);if(update==null||String.IsNullOrWhiteSpace(update.Status))throw new InvalidOperationException("Missing upload processing response.");if(latest!=null&&!NativeBackend.IsThumbnailUrl(update.ThumbnailUrl))update.ThumbnailUrl=latest.ThumbnailUrl;latest=update;failures=0;}catch(System.OperationCanceledException){return latest;}catch{failed=true;}if(failed){if(++failures>=5)return latest;await System.Threading.Tasks.Task.Delay(TimeSpan.FromSeconds(30),cancel);continue;}if(profile!=profileStamp||cancel.IsCancellationRequested)return latest;UploadProcessingTracker.Update(id,latest);string state=(latest.Status??"").Trim().ToLowerInvariant();if(state=="succeeded"||state=="failed"||state=="terminated")return latest;await System.Threading.Tasks.Task.Delay(TimeSpan.FromSeconds(attempt<6?10:30),cancel);}}catch(System.OperationCanceledException){}return latest;}
 }
 public sealed class UploadProcessingCardConverter : IMultiValueConverter {
  public object Convert(object[] values,Type targetType,object parameter,CultureInfo culture){
   string id=values!=null&&values.Length>0?values[0] as string:null;
   string mode=parameter as string;
   if(String.IsNullOrWhiteSpace(id)){
    if(mode=="thumbnail")return values!=null&&values.Length>1&&values[1]!=DependencyProperty.UnsetValue?values[1]:null;
    if(mode=="label")return String.Empty;
    if(mode=="percent")return 0d;
    return Visibility.Collapsed;
   }
   if(mode=="thumbnail"){var info=UploadProcessingTracker.Find(id);return info!=null&&NativeBackend.IsThumbnailUrl(info.ThumbnailUrl)?info.ThumbnailUrl:values.Length>1?values[1]:null;}if(mode=="label")return UploadProcessingTracker.Label(id,InAppPanels.Language);
   if(mode=="percent")return UploadProcessingTracker.Percent(id);
   return UploadProcessingTracker.IsPending(id)?Visibility.Visible:Visibility.Collapsed;
  }
  public object[] ConvertBack(object value,Type[] targetTypes,object parameter,CultureInfo culture){throw new NotSupportedException();}
 }
}
