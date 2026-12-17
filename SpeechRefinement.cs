using System;using System.IO;using System.Text;using System.Linq;using System.Threading.Tasks;using System.Diagnostics;
namespace YouTubeClient {
 public sealed partial class OfflineSpeech {
  readonly MemoryStream captured=new MemoryStream();
  public Task<string> RefineAsync(bool english,string hint) {return RefineAsync(english?1:0,hint);}
  public async Task<string> RefineAsync(int language,string hint) {
   byte[] pcm=captured.ToArray();captured.SetLength(0);if(pcm.Length<6400)return "";
   string directory=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Tools","Speech","Whisper"),executable=Path.Combine(directory,"whisper-cli.exe"),modelFile=Path.Combine(directory,"model.bin");
   if(!File.Exists(executable)||!File.Exists(modelFile))return "";
   string prefix=Path.Combine(Path.GetTempPath(),"youtube-voice-"+Guid.NewGuid().ToString("N")),wave=prefix+".wav";
   try {
    using(var writer=new BinaryWriter(File.Create(wave))){writer.Write(Encoding.ASCII.GetBytes("RIFF"));writer.Write(pcm.Length+36);writer.Write(Encoding.ASCII.GetBytes("WAVEfmt "));writer.Write(16);writer.Write((short)1);writer.Write((short)1);writer.Write(16000);writer.Write(32000);writer.Write((short)2);writer.Write((short)16);writer.Write(Encoding.ASCII.GetBytes("data"));writer.Write(pcm.Length);writer.Write(pcm);}
    var arguments=new[]{"-m",modelFile,"-f",wave,"-l",language==1?"en":language==2?"es":"pt","-t","4","-ng","-otxt","-of",prefix,"--prompt",String.IsNullOrWhiteSpace(hint)?"":hint.Substring(0,Math.Min(700,hint.Length))};
    var info=new ProcessStartInfo(executable,String.Join(" ",arguments.Select(NativeBackend.Quote))){UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true,RedirectStandardError=true,WorkingDirectory=directory};
    using(var process=new Process{StartInfo=info}){process.Start();var output=process.StandardOutput.ReadToEndAsync();var error=process.StandardError.ReadToEndAsync();if(!await Task.Run(()=>process.WaitForExit(60000))){try{process.Kill();}catch{}return "";}await output;await error;if(process.ExitCode!=0||!File.Exists(prefix+".txt"))return "";string text=File.ReadAllText(prefix+".txt",Encoding.UTF8).Trim();return System.Text.RegularExpressions.Regex.Replace(text,@"\[(BLANK_AUDIO|MUSIC|SILENCE)\]","",System.Text.RegularExpressions.RegexOptions.IgnoreCase).Trim();}
   } finally {try{File.Delete(wave);File.Delete(prefix+".txt");}catch{}}
  }
 }
}
