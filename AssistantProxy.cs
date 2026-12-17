using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace YouTubeClient {
 public static class AssistantProxy {
  static readonly HttpClient http=new HttpClient{Timeout=TimeSpan.FromSeconds(90),MaxResponseContentBufferSize=1024*1024};
  static readonly JavaScriptSerializer json=new JavaScriptSerializer{MaxJsonLength=1024*1024};
  static string Language {get{return LanguageCode(InAppPanels.Language);}}
  internal static string LanguageCode(int language){return language==1?"en":language==2?"es":"pt";}
  static string Endpoint{get{try{string path=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Tools","assistant-proxy-url.txt");string value=File.ReadAllText(path).Trim();Uri uri;if(Uri.TryCreate(value,UriKind.Absolute,out uri)&&uri.Scheme=="https"&&String.IsNullOrEmpty(uri.UserInfo))return uri.AbsoluteUri;}catch{}return "";}}
  public static async Task<string> ChatAsync(string question,string context,IEnumerable<KeyValuePair<string,string>> history,string videoId=null,bool publicMetrics=false,Action<string[],string> metadata=null,object currentVideo=null,object[] recent=null,int? uiLanguage=null,Action<string,bool,bool> resolved=null){
   var items=history.ToList();
   var turns=items.Skip(Math.Max(0,items.Count-12)).Select(p=>new{user=Clip(p.Key,700),assistant=Clip(p.Value,1400)}).ToArray();
   int ui=uiLanguage??InAppPanels.Language;
   string replyLanguage=LanguageCode(AssistantFaq.ChatLanguage(question,ui));
   var response=await RequestAsync(new{mode="chat",publicMetrics=publicMetrics,language=replyLanguage,replyLanguage=replyLanguage,clock=AssistantClock.Snapshot(question,ui),question=Clip(question,3000),context=Clip(context,10000),history=recent??turns,currentVideo=currentVideo,videoId=IdParser.Valid(videoId)?videoId:null},IdParser.Valid(videoId)?90:26);
   string reply=ReadReply(response);
   if(resolved!=null){
    object subject,partial,provider;
    resolved(response.TryGetValue("searchTopic",out subject)?Clip(subject as string,170):"",
     response.TryGetValue("partial",out partial)&&true.Equals(partial),response.TryGetValue("webProvider",out provider)&&"news".Equals(provider));
   }
   if(metadata!=null){
    object value;
    var urls=response.TryGetValue("sources",out value)?value as System.Collections.IEnumerable:null;
    var safe=urls==null?new string[0]:urls.Cast<object>().OfType<string>().Where(x=>x.StartsWith("https://",StringComparison.OrdinalIgnoreCase)&&Uri.IsWellFormedUriString(x,UriKind.Absolute)).Take(5).ToArray();
    metadata(safe,response.TryGetValue("googleQuery",out value)?Clip(value as string,180):"");
   }
   return reply;
  }
  public static Task<string> SummarizeAsync(string title,string videoId,int? language=null){return SendAsync(new{mode="summary",language=LanguageCode(language??InAppPanels.Language),title=Clip(title,400),videoId=IdParser.Valid(videoId)?videoId:null});}
  public static Task<string> DescribeAsync(string title,string videoId){
   return SendAsync(new{mode="description",language=Language,title=Clip(title,400),videoId=IdParser.Valid(videoId)?videoId:null});
  }
  internal static async Task<IDictionary<string,object>> VideoTextsAsync(string mode,string title,string videoId,int language,string evidence,string channel="",bool allowWeb=false,bool sparse=false,object music=null){
   var response=await RequestAsync(new{music=music,channel=Clip(channel,160),allowWeb=allowWeb,sparse=sparse,evidence=Clip(evidence,20000),mode=mode,language=LanguageCode(language),title=Clip(title,400),videoId=IdParser.Valid(videoId)?videoId:null});
   if(response==null)throw new InvalidOperationException("O assistente não retornou uma resposta.");
   response["requestMode"]=mode;
   return response;
  }
  static string ErrorText(string lang,string pt,string en,string es){return lang=="en"?en:lang=="es"?es:pt;}
  static string Clip(string text,int max){text=text??"";return text.Length>max?text.Substring(0,max>0&&Char.IsHighSurrogate(text[max-1])?max-1:max):text;}
  static async Task<string> SendAsync(object body,int timeoutSeconds=90){return ReadReply(await RequestAsync(body,timeoutSeconds));}
  internal static string ReadReply(IDictionary<string,object> root){object raw;string answer=root!=null&&root.TryGetValue("reply",out raw)?Convert.ToString(raw):"";if(String.IsNullOrWhiteSpace(answer))throw new InvalidOperationException("O assistente não retornou uma resposta.");return answer.Trim();}
  static async Task<IDictionary<string,object>> RequestAsync(object body,int timeoutSeconds=90){string endpoint=Endpoint;if(endpoint.Length==0)throw new InvalidOperationException("O assistente online ainda não está conectado.");using(var deadline=new CancellationTokenSource(TimeSpan.FromSeconds(timeoutSeconds)))using(var request=new HttpRequestMessage(HttpMethod.Post,endpoint)){request.Headers.TryAddWithoutValidation("X-InfinityTube-Language",Language);request.Content=new StringContent(json.Serialize(body),Encoding.UTF8,"application/json");using(var response=await http.SendAsync(request,deadline.Token)){string payload=await response.Content.ReadAsStringAsync();if(!response.IsSuccessStatusCode){string message=(int)response.StatusCode==429?ErrorText(Language,"O assistente atingiu um limite temporário. Tente novamente em instantes.","The assistant reached a temporary limit. Try again shortly.","El asistente alcanzó un límite temporal. Inténtalo en unos instantes."):ErrorText(Language,"O assistente está temporariamente indisponível.","The assistant is temporarily unavailable.","El asistente no está disponible temporalmente.");try{var error=json.Deserialize<Dictionary<string,object>>(payload);object value;if(error!=null&&error.TryGetValue("error",out value)&&!String.IsNullOrWhiteSpace(Convert.ToString(value)))message=Convert.ToString(value);}catch{}throw new InvalidOperationException(message);}return json.Deserialize<Dictionary<string,object>>(payload);}}}
 }
}
