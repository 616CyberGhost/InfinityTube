using System;using System.IO;using System.Threading;using System.Threading.Tasks;
namespace YouTubeClient {static class DownloadMuxer {
 public static Task<string> EnsureAsync(CancellationToken token){token.ThrowIfCancellationRequested();string folder=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Tools");if(!File.Exists(Path.Combine(folder,"ffmpeg.exe"))||!File.Exists(Path.Combine(folder,"ffprobe.exe")))throw new InvalidOperationException("O componente de download está ausente. Reinstale a versão completa do app.");return Task.FromResult(folder);}
}}
