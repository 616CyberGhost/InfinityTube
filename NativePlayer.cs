using System;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Threading;

namespace YouTubeClient {
 public sealed class NativePlayer:HwndHost {
  static readonly object libraryGate=new object();static IntPtr loadedModule;
  IntPtr hwnd,context;readonly string tools;string compatibleUrl,compatibleAgent;bool startupFailed;string pendingUrl,pendingAudio,pendingUserAgent,pendingSubtitle;bool disposed,pendingLocal,mediaLoaded,subtitleWanted;double pendingVolume=80,pendingSpeed=1;bool pendingLoop,normalizeAudio,voiceAudio,endSignaled;double pendingSubtitlePosition=100;DispatcherTimer events;
  public event Action<string> PlaybackError;
  public event Action PlaybackEnded;public event Action CaptionError;
  public event Action PointerMoved;public event Action<int> ShortcutRequested;
  public event Action FullscreenRequested;
  public event Action EscapeRequested;public event Action WindowModeRequested;
  IntPtr nativeParent,externalParent;Rect nativePosition;
  protected override void OnWindowPositionChanged(Rect bounds){nativePosition=bounds;if(externalParent==IntPtr.Zero)base.OnWindowPositionChanged(bounds);}
  public bool PresentVideoSurface(IntPtr parent,int width,int height){
   if(disposed||hwnd==IntPtr.Zero||context==IntPtr.Zero||parent==IntPtr.Zero)return false;
   if(externalParent!=parent){SetNativeParent(hwnd,parent);externalParent=parent;}
   SetNativeRegion(hwnd,IntPtr.Zero,false);MiniClientRect client;if(GetClientRect(parent,out client)){width=client.Right-client.Left;height=client.Bottom-client.Top;}PlaceNative(hwnd,IntPtr.Zero,0,0,Math.Max(1,width),Math.Max(1,height),0x14);ShowNative(hwnd,5);return true;
  }
  public void ReturnVideoSurface(){if(hwnd==IntPtr.Zero||externalParent==IntPtr.Zero)return;SetNativeParent(hwnd,nativeParent);externalParent=IntPtr.Zero;base.OnWindowPositionChanged(nativePosition);InvalidateArrange();}
  public NativePlayer():this(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Tools")){}
  public NativePlayer(string toolsDirectory){tools=Path.GetFullPath(toolsDirectory);MinHeight=100;Focusable=true;}
  public bool EndReached {get{if(startupFailed||!mediaLoaded)return false;int flag=0;if(context!=IntPtr.Zero)GetFlag(context,"eof-reached",3,out flag);return flag!=0;}}
  public bool IsMuted {get{int flag=0;if(context!=IntPtr.Zero)GetFlag(context,"mute",3,out flag);return flag!=0;}}
  public bool IsReady {get{return context!=IntPtr.Zero;}}
  public double DisplayAspect {get{return Number("video-params/aspect");}}
  public double PositionSeconds {get{return Number("time-pos");}}
  public double DurationSeconds {get{return Number("duration");}}
  public bool IsPaused {get{int flag=0;if(context!=IntPtr.Zero)GetFlag(context,"pause",3,out flag);return flag!=0;}}
  double? pendingSeek;
  internal bool FailedBeforeStart{get{return startupFailed&&!mediaLoaded;}}
  public void Load(NativeStream stream){if(stream==null)throw new ArgumentNullException("stream");if(!String.IsNullOrEmpty(stream.LocalPath)){LoadLocal(stream.LocalPath);return;}pendingUserAgent=stream.UserAgent;LoadMedia(stream.Url,stream.AudioUrl,stream.IsLive?null:stream.CompatibleUrl,stream.CompatibleUserAgent);}
  public void Load(string url){Load(url,null);}
  public void Load(string url,string audio){LoadMedia(url,audio,null,null);}
  void LoadMedia(string url,string audio,string alternate,string agent){if(!NativeBackend.IsMediaUrl(url)||(!String.IsNullOrEmpty(audio)&&!NativeBackend.IsMediaUrl(audio)))throw new ArgumentException("Fonte de mídia não permitida.");startupFailed=false;pendingSeek=null;compatibleUrl=NativeBackend.IsMediaUrl(alternate)&&alternate!=url?alternate:null;compatibleAgent=agent;pendingLocal=false;endSignaled=false;pendingUrl=url;pendingAudio=audio;mediaLoaded=false;pendingSubtitle=null;subtitleWanted=false;if(context!=IntPtr.Zero)StartPendingMedia();}
  void StartPendingMedia(){
   mediaLoaded=false;
   SetProperty(context,"sid","no");
   if(!String.IsNullOrEmpty(pendingUserAgent))SetProperty(context,"user-agent",pendingUserAgent);
   bool accepted=pendingLocal||String.IsNullOrEmpty(pendingAudio)
    ?SendCommand(false,"loadfile",pendingUrl,"replace")
    :SendCommand(false,"loadfile",pendingUrl,"replace","-1","audio-files=%"+Encoding.UTF8.GetByteCount(pendingAudio).ToString(CultureInfo.InvariantCulture)+"%"+pendingAudio);
   if(!accepted){HandleMediaFailure();return;}
   SetProperty(context,"pause","no");
  }
  void HandleMediaFailure(){
   if(startupFailed||disposed)return;
   if(!mediaLoaded&&compatibleUrl!=null){
    pendingUrl=compatibleUrl;compatibleUrl=null;pendingAudio=null;
    if(!String.IsNullOrEmpty(compatibleAgent))pendingUserAgent=compatibleAgent;
    StartPendingMedia();return;
   }
   startupFailed=true;
   var handler=PlaybackError;
   if(handler!=null)handler("Não foi possível reproduzir o vídeo.");
  }
  public void LoadLocal(string file){string path=Path.GetFullPath(file);string ext=Path.GetExtension(path).ToLowerInvariant();if(path.StartsWith(@"\\")||!File.Exists(path)||!(ext==".mp4"||ext==".webm"||ext==".mkv"||ext==".m4v"||ext==".mov"||ext==".3gp"||ext==".mp3"))throw new ArgumentException("Arquivo de vídeo inválido.");startupFailed=false;pendingSeek=null;compatibleUrl=null;pendingLocal=true;pendingUrl=path;pendingAudio=null;pendingUserAgent=null;endSignaled=false;mediaLoaded=false;pendingSubtitle=null;subtitleWanted=false;if(context!=IntPtr.Zero)StartPendingMedia();}
  [DllImport("user32.dll")] static extern uint GetDoubleClickTime();
  [DllImport("user32.dll")] static extern int GetSystemMetrics(int index);
  [DllImport("user32.dll")] static extern uint GetMessagePos();
  int lastX,lastY,lastTick;bool pendingPair;
  internal bool FirstSurfaceClick(int count,int tick,int x,int y,uint interval,int width,int height){
   bool second=count==2||(count<=1&&pendingPair&&unchecked((uint)(tick-lastTick))<=interval&&
    Math.Abs(x-lastX)<=width/2&&Math.Abs(y-lastY)<=height/2);
   pendingPair=!second;lastTick=tick;lastX=x;lastY=y;
   return !second;
  }
  public void SurfaceClick(int count){
   uint pos=GetMessagePos();
   if(FirstSurfaceClick(count,Environment.TickCount,(short)pos,(short)(pos>>16),GetDoubleClickTime(),GetSystemMetrics(36),GetSystemMetrics(37)))TogglePause();
  }
  public void TogglePause(){if(context!=IntPtr.Zero)Command("cycle","pause");}
  public void Speed(double value){if(value<0.25||value>4)return;pendingSpeed=value;if(context!=IntPtr.Zero){SetProperty(context,"demuxer-readahead-secs",(60*Math.Max(1,value)).ToString(CultureInfo.InvariantCulture));SetProperty(context,"cache-pause-wait",Math.Max(.5,value*.5).ToString(CultureInfo.InvariantCulture));SetProperty(context,"speed",value.ToString(CultureInfo.InvariantCulture));}}
  public static string AudioFilterGraph(bool normalize,bool voice){var filters=new System.Collections.Generic.List<string>();if(voice){filters.Add("aformat=channel_layouts=stereo");filters.Add("dialoguenhance=original=0:enhance=2:voice=4");filters.Add("pan=stereo|c0=c0+0.65*c2|c1=c1+0.65*c2");filters.Add("highpass=f=70");filters.Add("equalizer=f=2500:t=q:w=1.2:g=3");}if(normalize){filters.Add("dynaudnorm=f=150:g=5:p=0.90:m=4:r=0.18");filters.Add("acompressor=threshold=0.125:ratio=4:attack=10:release=200:makeup=1.5:detection=rms");}if(normalize||voice)filters.Add("alimiter=limit=0.95:level=false:attack=5:release=100");return filters.Count==0?"":"lavfi=["+String.Join(",",filters)+"]";} public bool AudioEffects(bool normalize,bool voice){string graph=AudioFilterGraph(normalize,voice);if(context!=IntPtr.Zero&&SetProperty(context,"af",graph)<0){SetProperty(context,"af",AudioFilterGraph(normalizeAudio,voiceAudio));return false;}normalizeAudio=normalize;voiceAudio=voice;return true;}
  public void Mute(){if(context!=IntPtr.Zero)Command("cycle","mute");}
  public void Loop(bool enabled){pendingLoop=enabled;if(context!=IntPtr.Zero)SetProperty(context,"loop-file",enabled?"inf":"no");}
  public void Subtitle(string url){if(context!=IntPtr.Zero&&NativeBackend.IsCaptionUrl(url))Command("sub-add",url,"select");}
  public void SubtitleFile(string path){if(!SubtitleCache.IsManagedFile(path))return;pendingSubtitle=Path.GetFullPath(path);subtitleWanted=true;ApplyPendingCaption();} void ApplyPendingCaption(){if(context==IntPtr.Zero||!mediaLoaded)return;if(!subtitleWanted||String.IsNullOrEmpty(pendingSubtitle)){SetProperty(context,"sid","no");return;}if(!SendCommand(false,"sub-add",pendingSubtitle,"select")){subtitleWanted=false;pendingSubtitle=null;SetProperty(context,"sid","no");var handler=CaptionError;if(handler!=null)handler();}}
  public void SubtitleClearance(double hiddenFraction){pendingSubtitlePosition=Math.Max(40,Math.Min(100,100-hiddenFraction*100));if(context!=IntPtr.Zero)SetProperty(context,"sub-pos",pendingSubtitlePosition.ToString(CultureInfo.InvariantCulture));}
  public void SubtitlesOff(){subtitleWanted=false;pendingSubtitle=null;if(context!=IntPtr.Zero)SetProperty(context,"sid","no");}
  protected override IntPtr WndProc(IntPtr window,int message,IntPtr wParam,IntPtr lParam,ref bool handled){
   if(message==0x200){var pointer=PointerMoved;if(pointer!=null)pointer();}
   if(message==0x202){SurfaceClick(0);handled=true;}
   if(message==0x100||message==0x104){int key=wParam.ToInt32();if((key==0x79||key==0x7A||key==70||key==73||key==77||key==65||key==66||key==82||key==83||key==84||key==86||key==219||key==221)&&(lParam.ToInt64()&0x40000000)!=0){handled=true;return IntPtr.Zero;}if(key>=48&&key<=57||key==67||key==74||key==75||key==76||key==77||key==70||key==73||key==38||key==40||key==36||key==35||key==78||key==80||key==65||key==66||key==82||key==83||key==84||key==86||key==219||key==221||key>=96&&key<=105){var shortcut=ShortcutRequested;if(shortcut!=null)shortcut(key);handled=true;return IntPtr.Zero;}if(key==0x79){var mode=WindowModeRequested;if(mode!=null)mode();handled=true;}else if(key==0x7A){var full=FullscreenRequested;if(full!=null)full();handled=true;}else if(key==27){var escape=EscapeRequested;if(escape!=null)escape();handled=true;}else if(key==32){TogglePause();handled=true;}else if(key==37){Seek(PositionSeconds-5);handled=true;}else if(key==39){Seek(PositionSeconds+5);handled=true;}}
   if(externalParent!=IntPtr.Zero&&message==0x0046&&lParam!=IntPtr.Zero){MiniClientRect rect;if(GetClientRect(externalParent,out rect)){var pos=(ExternalPosition)Marshal.PtrToStructure(lParam,typeof(ExternalPosition));pos.X=pos.Y=0;pos.Width=Math.Max(1,rect.Right-rect.Left);pos.Height=Math.Max(1,rect.Bottom-rect.Top);pos.Flags&=~3u;Marshal.StructureToPtr(pos,lParam,false);}handled=true;return IntPtr.Zero;}
   return base.WndProc(window,message,wParam,lParam,ref handled);
  }
  public void Pause(bool value){if(context!=IntPtr.Zero)SetProperty(context,"pause",value?"yes":"no");}
  public void Seek(double absoluteSeconds){if(Double.IsNaN(absoluteSeconds)||Double.IsInfinity(absoluteSeconds))return;if(!mediaLoaded){if(!startupFailed&&pendingUrl!=null)pendingSeek=absoluteSeconds;return;}if(context!=IntPtr.Zero)Command("seek",Math.Max(0,absoluteSeconds).ToString("0.###",CultureInfo.InvariantCulture),"absolute");}
  public void Volume(double value){if(Double.IsNaN(value)||Double.IsInfinity(value))return;pendingVolume=Math.Max(0,Math.Min(100,value));if(context!=IntPtr.Zero)SetProperty(context,"volume",pendingVolume.ToString(CultureInfo.InvariantCulture));}
  protected override HandleRef BuildWindowCore(HandleRef parent){
   nativeParent=parent.Handle;
   if(disposed)throw new ObjectDisposedException("NativePlayer");hwnd=CreateWindowEx(0,"static","",0x52000004,0,0,Math.Max(1,(int)ActualWidth),Math.Max(1,(int)ActualHeight),parent.Handle,IntPtr.Zero,IntPtr.Zero,IntPtr.Zero);if(hwnd==IntPtr.Zero)throw new InvalidOperationException("Não foi possível criar a área de reprodução.");
   try{string dll=Path.Combine(tools,"libmpv-2.dll");if(!File.Exists(dll))throw new FileNotFoundException("Componente de reprodução ausente. Reinstale o aplicativo.");lock(libraryGate){if(loadedModule==IntPtr.Zero){loadedModule=LoadLibraryEx(dll,IntPtr.Zero,0x00000008);if(loadedModule==IntPtr.Zero)throw new InvalidOperationException("Não foi possível carregar o componente de reprodução (Windows "+Marshal.GetLastWin32Error()+").");}}
    context=Create();if(context==IntPtr.Zero)throw new InvalidOperationException("Não foi possível iniciar o player.");
    Option("wid",hwnd.ToInt64().ToString(CultureInfo.InvariantCulture));Option("terminal","no");Option("title","InfinityTube");Option("config","no");Option("osc","no");Option("input-default-bindings","no");Option("input-vo-keyboard","no");Option("hwdec","auto-safe");Option("framedrop","vo");Option("video-sync","audio");Option("audio-pitch-correction","yes");Option("vo","gpu-next,gpu");Option("gpu-api","d3d11");Option("keep-open","yes");Option("idle","yes");Option("volume","80");Option("cache","yes");Option("cache-on-disk","yes");Option("demuxer-max-bytes","1099511627776");Option("cache-pause-initial","no");Option("cache-pause-wait","0.5");Option("demuxer-readahead-secs","60");Option("cache-secs","60");Option("demuxer-max-back-bytes","8388608");Option("ytdl","no");Option("load-scripts","no");Option("sid","no");Option("sub-font","Segoe UI");Option("sub-color","#FFFFFF");Option("sub-back-color","#000000");Option("sub-border-style","background-box");Option("sub-shadow-offset","3");Option("sub-border-size","0");Option("sub-ass-override","force");Option("sub-margin-y","18");Option("sub-pos",pendingSubtitlePosition.ToString(CultureInfo.InvariantCulture));Option("screenshot-template",Path.Combine(Path.GetTempPath(),"youtube-screenshot"));
    int result=Initialize(context);if(result<0)throw new InvalidOperationException("Não foi possível iniciar a saída de vídeo ("+result+").");Volume(pendingVolume);AudioEffects(normalizeAudio,voiceAudio);Speed(pendingSpeed);Loop(pendingLoop);events=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(250)};events.Tick+=(s,e)=>DrainEvents();events.Start();if(pendingUrl!=null)StartPendingMedia();
   }catch{if(context!=IntPtr.Zero){Terminate(context);context=IntPtr.Zero;}DestroyWindow(hwnd);hwnd=IntPtr.Zero;throw;}
   return new HandleRef(this,hwnd);
  }
  void Option(string name,string value){SetOption(context,name,value);}
  void NotifyEnd(){if(endSignaled)return;endSignaled=true;Dispatcher.BeginInvoke(new Action(()=>{var handler=PlaybackEnded;if(!disposed&&handler!=null)handler();}));}
  void DrainEvents(){if(context==IntPtr.Zero)return;for(int i=0;i<20;i++){IntPtr p=WaitEvent(context,0);if(p==IntPtr.Zero)break;var item=(MpvEvent)Marshal.PtrToStructure(p,typeof(MpvEvent));if(item.id==0)break;if(item.id==8){mediaLoaded=true;ApplyPendingCaption();if(pendingSeek.HasValue){double target=pendingSeek.Value;pendingSeek=null;Seek(target);}}if(item.id==7){var end=item.data==IntPtr.Zero?new MpvEnd():(MpvEnd)Marshal.PtrToStructure(item.data,typeof(MpvEnd));if(end.error<0){HandleMediaFailure();return;}else if(end.reason==0)NotifyEnd();}}int eof=0;if(!startupFailed&&mediaLoaded&&context!=IntPtr.Zero&&GetFlag(context,"eof-reached",3,out eof)>=0&&eof!=0)NotifyEnd();}  double Number(string name){double value=0;if(context!=IntPtr.Zero)GetNumber(context,name,5,out value);return Double.IsNaN(value)||Double.IsInfinity(value)?0:value;}
  void Command(params string[] values){SendCommand(true,values);} bool SendCommand(bool report,params string[] values){if(context==IntPtr.Zero)return false;var allocated=new IntPtr[values.Length];IntPtr array=Marshal.AllocHGlobal((values.Length+1)*IntPtr.Size);try{for(int i=0;i<values.Length;i++){byte[] bytes=Encoding.UTF8.GetBytes(values[i]+"\0");allocated[i]=Marshal.AllocHGlobal(bytes.Length);Marshal.Copy(bytes,0,allocated[i],bytes.Length);Marshal.WriteIntPtr(array,i*IntPtr.Size,allocated[i]);}Marshal.WriteIntPtr(array,values.Length*IntPtr.Size,IntPtr.Zero);int result=RunCommand(context,array);if(result<0&&report){
    // A seek or toggle can race a media change. Only a failed load is a playback failure.
    System.Diagnostics.Debug.WriteLine("mpv command "+values[0]+" returned "+result);
    if(values[0]=="sub-add"){var handler=CaptionError;if(handler!=null)handler();}
   }return result>=0;}finally{foreach(var p in allocated)if(p!=IntPtr.Zero)Marshal.FreeHGlobal(p);Marshal.FreeHGlobal(array);}}
  protected override void DestroyWindowCore(HandleRef handle){Release();if(handle.Handle!=IntPtr.Zero)DestroyWindow(handle.Handle);hwnd=IntPtr.Zero;}
  protected override void Dispose(bool disposing){if(!disposed){disposed=true;Release();}base.Dispose(disposing);}
  void Release(){if(events!=null){events.Stop();events=null;}if(context!=IntPtr.Zero){Terminate(context);context=IntPtr.Zero;}}
  [StructLayout(LayoutKind.Sequential)]struct MpvEvent {public int id;public int error;public ulong userdata;public IntPtr data;}
  [StructLayout(LayoutKind.Sequential)]struct MpvEnd {public int reason;public int error;public long playlistEntryId;public long playlistInsertId;public int playlistInsertNumEntries;}
  [DllImport("kernel32",CharSet=CharSet.Unicode,SetLastError=true)]static extern IntPtr LoadLibraryEx(string name,IntPtr file,int flags);
  [DllImport("user32",CharSet=CharSet.Unicode,SetLastError=true)]static extern IntPtr CreateWindowEx(int ex,string cls,string text,int style,int x,int y,int w,int h,IntPtr parent,IntPtr menu,IntPtr instance,IntPtr param);
  [DllImport("user32",SetLastError=true)]static extern bool DestroyWindow(IntPtr handle);
  [StructLayout(LayoutKind.Sequential)]struct ExternalPosition{public IntPtr Hwnd,After;public int X,Y,Width,Height;public uint Flags;}
  [StructLayout(LayoutKind.Sequential)]struct MiniClientRect{public int Left,Top,Right,Bottom;}[DllImport("user32.dll",EntryPoint="GetClientRect")]static extern bool GetClientRect(IntPtr hwnd,out MiniClientRect rect);[DllImport("user32.dll",EntryPoint="SetParent")]static extern IntPtr SetNativeParent(IntPtr child,IntPtr parent);
  [DllImport("user32.dll",EntryPoint="SetWindowPos")]static extern bool PlaceNative(IntPtr hwnd,IntPtr after,int x,int y,int width,int height,uint flags);
  [DllImport("user32.dll",EntryPoint="SetWindowRgn")]static extern int SetNativeRegion(IntPtr hwnd,IntPtr region,bool redraw);
  [DllImport("user32.dll",EntryPoint="ShowWindow")]static extern bool ShowNative(IntPtr hwnd,int command);
  [DllImport("libmpv-2.dll",CallingConvention=CallingConvention.Cdecl,EntryPoint="mpv_create")]static extern IntPtr Create();
  [DllImport("libmpv-2.dll",CallingConvention=CallingConvention.Cdecl,EntryPoint="mpv_initialize")]static extern int Initialize(IntPtr context);
  [DllImport("libmpv-2.dll",CallingConvention=CallingConvention.Cdecl,EntryPoint="mpv_terminate_destroy")]static extern void Terminate(IntPtr context);
  [DllImport("libmpv-2.dll",CallingConvention=CallingConvention.Cdecl,EntryPoint="mpv_set_option_string")]static extern int SetOption(IntPtr context,string name,string value);
  [DllImport("libmpv-2.dll",CallingConvention=CallingConvention.Cdecl,EntryPoint="mpv_set_property_string")]static extern int SetProperty(IntPtr context,string name,string value);
  [DllImport("libmpv-2.dll",CallingConvention=CallingConvention.Cdecl,EntryPoint="mpv_get_property")]static extern int GetNumber(IntPtr context,string name,int format,out double value);
  [DllImport("libmpv-2.dll",CallingConvention=CallingConvention.Cdecl,EntryPoint="mpv_get_property")]static extern int GetFlag(IntPtr context,string name,int format,out int value);
  [DllImport("libmpv-2.dll",CallingConvention=CallingConvention.Cdecl,EntryPoint="mpv_command")]static extern int RunCommand(IntPtr context,IntPtr values);
  [DllImport("libmpv-2.dll",CallingConvention=CallingConvention.Cdecl,EntryPoint="mpv_wait_event")]static extern IntPtr WaitEvent(IntPtr context,double timeout);
 }
}
