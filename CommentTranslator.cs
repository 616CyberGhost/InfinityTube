using System;
using System.Collections.Concurrent;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace YouTubeClient
{
    public sealed class TranslationRateLimitException:InvalidOperationException { public int RetrySeconds {get;private set;} public TranslationRateLimitException(int seconds):base("Translation service rate limited"){RetrySeconds=seconds;} }
    public static class CommentTranslator
    {
        static readonly HttpClient http = CreateClient();
        static DateTime retryAfterUtc;
        static readonly ConcurrentDictionary<string, string> cache = new ConcurrentDictionary<string, string>();

        static HttpClient CreateClient()
        {
            var client = new HttpClient(new NativeTranslationHandler()) { Timeout = TimeSpan.FromSeconds(12), MaxResponseContentBufferSize = 2 * 1024 * 1024 };
            client.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 Chrome/131.0.0.0 Safari/537.36");
            client.DefaultRequestHeaders.TryAddWithoutValidation("Accept", "application/json,*/*");
            return client;
        }

        public static async Task<string> TranslateAsync(string text, string target)
        {
            if (String.IsNullOrWhiteSpace(text)) return text;
            target = target == "en" || target == "es" ? target : "pt";
            string key = target + "\n" + text;
            string cached;
            if (cache.TryGetValue(key, out cached)) return cached;
            if(DateTime.UtcNow<retryAfterUtc)throw new TranslationRateLimitException((int)Math.Ceiling((retryAfterUtc-DateTime.UtcNow).TotalSeconds));
            if (text.Length > 4500) throw new InvalidOperationException("Este comentário é longo demais para traduzir de uma só vez.");

            string query = "?client=gtx&sl=auto&tl=" + Uri.EscapeDataString(target) + "&dt=t&q=" + Uri.EscapeDataString(text);
            string[] endpoints = { "https://translate.googleapis.com/translate_a/single" + query, "https://translate.google.com/translate_a/single" + query };
            Exception lastError = null;
            foreach (string endpoint in endpoints)
            {
                try
                {
                    using (var request = new HttpRequestMessage(HttpMethod.Get, endpoint))
                    {
                        request.Headers.Referrer = new Uri("https://translate.google.com/");
                        using (var response = await http.SendAsync(request))
                        {
                            if((int)response.StatusCode==429){var retry=response.Headers.RetryAfter;retryAfterUtc=retry!=null&&retry.Date.HasValue?retry.Date.Value.UtcDateTime:DateTime.UtcNow.Add(retry!=null&&retry.Delta.HasValue?retry.Delta.Value:TimeSpan.FromSeconds(60));if(retryAfterUtc<=DateTime.UtcNow)retryAfterUtc=DateTime.UtcNow.AddSeconds(1);throw new TranslationRateLimitException((int)Math.Ceiling((retryAfterUtc-DateTime.UtcNow).TotalSeconds));}
                            if (!response.IsSuccessStatusCode)
                            {
                                lastError = new InvalidOperationException("O serviço de tradução respondeu com HTTP " + (int)response.StatusCode + ".");
                                continue;
                            }
                            string json = await response.Content.ReadAsStringAsync();
                            var serializer = new JavaScriptSerializer { MaxJsonLength = 2000000 };
                            var data = serializer.DeserializeObject(json) as object[];
                            string output = ExtractTranslation(data);
                            if (String.IsNullOrWhiteSpace(output))
                            {
                                lastError = new InvalidOperationException("A tradução não retornou texto.");
                                continue;
                            }
                            if (cache.Count > 500) cache.Clear();
                            cache[key] = output;
                            return output;
                        }
                    }
                }
                catch (TranslationRateLimitException) { throw; }
                catch (Exception error) { lastError = error; }
            }
            throw new InvalidOperationException("Não foi possível traduzir este comentário agora.", lastError);
        }

        static string ExtractTranslation(object[] data)
        {
            if (data == null || data.Length == 0) return null;
            var segments = data[0] as object[];
            if (segments == null) return null;
            var output = "";
            foreach (object segment in segments)
            {
                var parts = segment as object[];
                if (parts != null && parts.Length > 0 && parts[0] != null) output += Convert.ToString(parts[0]);
            }
            return output;
        }
    }
}

namespace YouTubeClient {
 // Isolated Windows transport: no account cookies, credentials or global TLS changes.
 internal sealed class NativeTranslationHandler:System.Net.Http.HttpMessageHandler {
  static readonly System.Threading.SemaphoreSlim gate=new System.Threading.SemaphoreSlim(1,1);
  protected override async System.Threading.Tasks.Task<System.Net.Http.HttpResponseMessage> SendAsync(System.Net.Http.HttpRequestMessage message,System.Threading.CancellationToken cancel){
   await gate.WaitAsync(cancel).ConfigureAwait(false);
   try{return await System.Threading.Tasks.Task.Run(()=>Send(message,cancel),cancel).ConfigureAwait(false);}finally{gate.Release();}
  }
  static System.Net.Http.HttpResponseMessage Send(System.Net.Http.HttpRequestMessage message,System.Threading.CancellationToken cancel){
   var uri=message.RequestUri;if(uri==null||uri.Scheme!="https"||!(uri.Host=="translate.googleapis.com"||uri.Host=="translate.google.com")||uri.AbsolutePath!="/translate_a/single")throw new System.Net.Http.HttpRequestException("Destino de tradução inválido.");
   cancel.ThrowIfCancellationRequested();
   using(var session=new NativeTranslationHandle(WinHttpOpen("InfinityTube/3.7",0,null,null,0))){
    Check(!session.IsInvalid,"open");uint tls12=0x800;Check(WinHttpSetOption(session,84,ref tls12,4),"tls12");Check(WinHttpSetTimeouts(session,4000,8000,8000,8000),"timeouts");
    using(var connection=new NativeTranslationHandle(WinHttpConnect(session,uri.Host,443,0))){
     Check(!connection.IsInvalid,"connect");using(var request=new NativeTranslationHandle(WinHttpOpenRequest(connection,"GET",uri.PathAndQuery,null,null,System.IntPtr.Zero,0x800000))){
      Check(!request.IsInvalid,"request");uint disableRedirects=2;Check(WinHttpSetOption(request,63,ref disableRedirects,4),"redirects");cancel.ThrowIfCancellationRequested();
      Check(WinHttpSendRequest(request,"Accept: application/json\r\n",0xffffffff,System.IntPtr.Zero,0,0,System.IntPtr.Zero),"send");cancel.ThrowIfCancellationRequested();Check(WinHttpReceiveResponse(request,System.IntPtr.Zero),"receive");cancel.ThrowIfCancellationRequested();
      uint status=0,size=4;Check(QueryStatus(request,19|0x20000000,null,ref status,ref size,System.IntPtr.Zero),"status");
      var response=new System.Net.Http.HttpResponseMessage((System.Net.HttpStatusCode)status);string retry=ReadHeader(request,"Retry-After");if(!System.String.IsNullOrEmpty(retry))response.Headers.TryAddWithoutValidation("Retry-After",retry);
      using(var body=new System.IO.MemoryStream()){
       if(status>=200&&status<300){byte[] buffer=new byte[8192];uint read;do{cancel.ThrowIfCancellationRequested();Check(WinHttpReadData(request,buffer,(uint)buffer.Length,out read),"read");if(body.Length+read>2*1024*1024)throw new System.Net.Http.HttpRequestException("Resposta de tradução muito grande.");body.Write(buffer,0,(int)read);}while(read>0);}
       response.Content=new System.Net.Http.ByteArrayContent(body.ToArray());response.Content.Headers.ContentType=new System.Net.Http.Headers.MediaTypeHeaderValue("application/json"){CharSet="utf-8"};return response;
      }
     }
    }
   }
  }
  static void Check(bool result,string operation){if(!result){int error=System.Runtime.InteropServices.Marshal.GetLastWin32Error();throw new System.Net.Http.HttpRequestException("Falha na conexão de tradução ("+operation+", "+error+").",new System.ComponentModel.Win32Exception(error));}}
  static string ReadHeader(NativeTranslationHandle request,string name){uint bytes=0;QueryText(request,65535,name,null,ref bytes,System.IntPtr.Zero);if(bytes==0||bytes>8192)return null;var value=new System.Text.StringBuilder((int)bytes/2);return QueryText(request,65535,name,value,ref bytes,System.IntPtr.Zero)?value.ToString():null;}
  sealed class NativeTranslationHandle:Microsoft.Win32.SafeHandles.SafeHandleZeroOrMinusOneIsInvalid {public NativeTranslationHandle(System.IntPtr value):base(true){SetHandle(value);}protected override bool ReleaseHandle(){return WinHttpCloseHandle(handle);}}
  [System.Runtime.InteropServices.DllImport("winhttp.dll",CharSet=System.Runtime.InteropServices.CharSet.Unicode,SetLastError=true)]static extern System.IntPtr WinHttpOpen(string agent,uint access,string proxy,string bypass,uint flags);
  [System.Runtime.InteropServices.DllImport("winhttp.dll",CharSet=System.Runtime.InteropServices.CharSet.Unicode,SetLastError=true)]static extern System.IntPtr WinHttpConnect(NativeTranslationHandle session,string server,ushort port,uint reserved);
  [System.Runtime.InteropServices.DllImport("winhttp.dll",CharSet=System.Runtime.InteropServices.CharSet.Unicode,SetLastError=true)]static extern System.IntPtr WinHttpOpenRequest(NativeTranslationHandle connection,string verb,string path,string version,string referer,System.IntPtr accept,uint flags);
  [System.Runtime.InteropServices.DllImport("winhttp.dll",SetLastError=true)]static extern bool WinHttpSetOption(NativeTranslationHandle handle,uint option,ref uint value,uint length);
  [System.Runtime.InteropServices.DllImport("winhttp.dll",SetLastError=true)]static extern bool WinHttpSetTimeouts(NativeTranslationHandle handle,int resolve,int connect,int send,int receive);
  [System.Runtime.InteropServices.DllImport("winhttp.dll",CharSet=System.Runtime.InteropServices.CharSet.Unicode,SetLastError=true)]static extern bool WinHttpSendRequest(NativeTranslationHandle request,string headers,uint headersLength,System.IntPtr optional,uint optionalLength,uint totalLength,System.IntPtr context);
  [System.Runtime.InteropServices.DllImport("winhttp.dll",SetLastError=true)]static extern bool WinHttpReceiveResponse(NativeTranslationHandle request,System.IntPtr reserved);
  [System.Runtime.InteropServices.DllImport("winhttp.dll",EntryPoint="WinHttpQueryHeaders",CharSet=System.Runtime.InteropServices.CharSet.Unicode,SetLastError=true)]static extern bool QueryStatus(NativeTranslationHandle request,uint info,string name,ref uint buffer,ref uint length,System.IntPtr index);
  [System.Runtime.InteropServices.DllImport("winhttp.dll",EntryPoint="WinHttpQueryHeaders",CharSet=System.Runtime.InteropServices.CharSet.Unicode,SetLastError=true)]static extern bool QueryText(NativeTranslationHandle request,uint info,string name,System.Text.StringBuilder buffer,ref uint length,System.IntPtr index);
  [System.Runtime.InteropServices.DllImport("winhttp.dll",SetLastError=true)]static extern bool WinHttpReadData(NativeTranslationHandle request,byte[] buffer,uint bytes,out uint read);
  [System.Runtime.InteropServices.DllImport("winhttp.dll")]static extern bool WinHttpCloseHandle(System.IntPtr handle);
 }
}
