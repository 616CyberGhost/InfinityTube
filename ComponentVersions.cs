using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Windows;
using System.Windows.Controls;

namespace YouTubeClient {
 public sealed class ComponentRelease {public string Name {get;set;}public string Version {get;set;}}
 public sealed class ComponentSnapshot {public DateTime CheckedUtc {get;set;}public List<ComponentRelease> Releases {get;set;}}
 public partial class Shell {
  bool checkingComponents;TextBlock componentStatus;Button componentCheck;
  void WireComponentVersions(StackPanel panel){
   componentCheck=new Button{Content="Verificar componentes",HorizontalAlignment=HorizontalAlignment.Left,Margin=new Thickness(0,8,0,8)};panel.Children.Add(componentCheck);
   componentStatus=new TextBlock{Text=InstalledComponentText()+" As versões publicadas são consultadas nos repositórios oficiais; atualizações compatíveis chegam junto com as novas versões do app.",TextWrapping=TextWrapping.Wrap,Margin=new Thickness(0,0,0,12)};componentStatus.SetResourceReference(TextBlock.ForegroundProperty,"Muted");panel.Children.Add(componentStatus);
   componentCheck.Click+=async(s,e)=>await CheckComponentVersions(true);window.Loaded+=async(s,e)=>{if(prefs.AutoCheckUpdates)await CheckComponentVersions(false);};
  }
  async Task CheckComponentVersions(bool force){
   if(checkingComponents)return;checkingComponents=true;componentCheck.IsEnabled=false;UpdateCheckButton(componentCheck,"Verificando versões…",true);string file=Path.Combine(Storage.Folder,"component-versions.json");
   try{
    ComponentSnapshot cached=null;try{cached=new JavaScriptSerializer().Deserialize<ComponentSnapshot>(File.ReadAllText(file));}catch{}
    if(!force&&cached!=null&&cached.Releases!=null&&DateTime.UtcNow-cached.CheckedUtc<TimeSpan.FromDays(1)){componentStatus.Text=ComponentVersionText(cached);return;}
    componentStatus.Text="Consultando os repositórios oficiais…";
    using(var http=new HttpClient{Timeout=TimeSpan.FromSeconds(12),MaxResponseContentBufferSize=1000000}){
     http.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent","InfinityTube-UpdateCheck/3.6");
     var releases=await Task.WhenAll(new[]{"yt-dlp/yt-dlp","mpv-player/mpv","alphacep/vosk-api","ggml-org/whisper.cpp"}.Select(async repo=>{
      try{var json=await http.GetStringAsync("https://api.github.com/repos/"+repo+"/releases/latest");var root=new JavaScriptSerializer().Deserialize<Dictionary<string,object>>(json);object tag;if(!root.TryGetValue("tag_name",out tag)||!(tag is string)||((string)tag).Length>100)return null;return new ComponentRelease{Name=repo.Substring(repo.IndexOf('/')+1),Version=(string)tag};}catch{return null;}
     }));
     var result=new ComponentSnapshot{CheckedUtc=DateTime.UtcNow,Releases=releases.Where(r=>r!=null).ToList()};
     if(result.Releases.Count==0){componentStatus.Text="Não foi possível consultar os componentes agora. O aplicativo continuará usando as versões instaladas.";return;}
     Directory.CreateDirectory(Storage.Folder);File.WriteAllText(file,new JavaScriptSerializer().Serialize(result));componentStatus.Text=ComponentVersionText(result)+(result.Releases.Count<4?" Alguns repositórios não responderam.":"");
    }
   }catch{componentStatus.Text="Não foi possível concluir a consulta dos componentes. Tente novamente.";}finally{checkingComponents=false;componentCheck.IsEnabled=true;UpdateCheckButton(componentCheck,"Verificar componentes",false);}
  }
  string InstalledComponentText(){string root=AppDomain.CurrentDomain.BaseDirectory;Func<string,string> version=path=>{try{var v=FileVersionInfo.GetVersionInfo(path);return !String.IsNullOrWhiteSpace(v.ProductVersion)?v.ProductVersion:v.FileVersion;}catch{return "não disponível";}};string yt=version(Path.Combine(root,"Tools","yt-dlp.exe")),mpv=version(Path.Combine(root,"Tools","libmpv-2.dll")),whisper=version(Path.Combine(root,"Tools","Speech","Whisper","whisper-cli.exe"));return "Instalados: yt-dlp "+yt+" · mpv "+mpv+" · Whisper "+whisper+". ";}
  string ComponentVersionText(ComponentSnapshot snapshot){return InstalledComponentText()+"Versões publicadas: "+String.Join(" · ",snapshot.Releases.Select(r=>r.Name+" "+r.Version))+". Consulta: "+snapshot.CheckedUtc.ToLocalTime().ToString("dd/MM/yyyy HH:mm")+". As versões instaladas só mudam por uma atualização do app.";}
 }
}
