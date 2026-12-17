using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

namespace YouTubeClient {
 public sealed class AccountVideo : System.ComponentModel.INotifyPropertyChanged {public string PlaylistItemId {get;set;}public string ParentPlaylistId {get;set;}public string RemovalKind {get;set;}public bool CanRemoveEntry {get{return !String.IsNullOrEmpty(RemovalKind);}}public string RemovalLabel {get{return Localization.Translate(RemovalKind=="ownvideo"?"Excluir vídeo da conta":RemovalKind=="liked"?"Remover dos vídeos com Gostei":"Remover da playlist",InAppPanels.Language);}}public event System.ComponentModel.PropertyChangedEventHandler PropertyChanged;public bool ShowRatings {get{return NativeBackend.IsVideoId(Id);}}public string LikesLabel {get{return LikeCount.HasValue?Localization.Number(LikeCount.Value):"0";}}public string DislikesLabel {get{return DislikeCount.HasValue?Localization.Number(DislikeCount.Value):"0";}}public void RefreshMetadata(){if(PropertyChanged!=null)foreach(string name in new[]{"CanRemoveEntry","RemovalLabel","Metadata","LikesLabel","DislikesLabel","ChannelAvatar","Thumbnail"})PropertyChanged(this,new System.ComponentModel.PropertyChangedEventArgs(name));}public long? LikeCount {get;set;}public bool StatisticsLoaded {get;set;}public long? DislikeCount {get;set;}public string ChannelId {get;set;}public string ChannelAvatar {get;set;}public string ChannelInitial {get{return String.IsNullOrEmpty(Channel)?"":Channel.Substring(0,1);}}public double DurationSeconds {get;set;}public long ViewCount {get;set;}public string DurationLabel {get{return DurationSeconds>0?TimeSpan.FromSeconds(DurationSeconds).ToString(DurationSeconds>=3600?@"h\:mm\:ss":@"m\:ss"):"";}}public string Metadata {get{return CardStatistics.Format(StatisticsLoaded||ViewCount>0?ViewCount:-1,LikeCount,DislikeCount,PublishedUtc);}}
  public string Id { get; set; }
  public string Title { get; set; }
  public string Channel { get; set; }
  public DateTime PublishedUtc { get; set; }
  public string Thumbnail { get { return "https://i.ytimg.com/vi/" + Id + "/hqdefault.jpg"; } }
 }
 public sealed class AccountSubscription {public string Description {get;set;}public string Handle {get;set;}public string Statistics {get;set;}
  public string Id { get; set; }
  public string Title { get; set; }
  public string Thumbnail { get; set; }
 }
 public sealed class AccountPlaylist {
  public string Privacy { get; set; }
  public string Id { get; set; }
  public string Title { get; set; }
  public string Channel { get; set; }
  public string Thumbnail { get; set; }
  public int ItemCount { get; set; }
 }
 public sealed class AccountComment {
  public string Id { get; set; }
  public string Author { get; set; }
  public string Text { get; set; }
  public string PublishedAt { get; set; }
  public long LikeCount { get; set; }
 }
 public sealed class AccountSession {
  public string ClientId { get; set; }
  public string ClientSecret { get; set; }
  public string AccessToken { get; set; }
  public string RefreshToken { get; set; }
  public DateTime ExpiresUtc { get; set; }
  public string DisplayName { get; set; } public string ChannelId {get;set;} public string Scopes {get;set;}
 }
 public sealed partial class AccountService : IDisposable {
  const string ApiRoot = "https://www.googleapis.com/youtube/v3/";
  const string TokenEndpoint = "https://oauth2.googleapis.com/token";
  readonly string sessionPath;
  readonly HttpClient http;readonly HttpClient uploadHttp;
  readonly SemaphoreSlim tokenGate = new SemaphoreSlim(1, 1);
  AccountSession session;
  bool loginInProgress, disposed;
  int revision;
  TcpListener loginListener;
  public bool HasSession { get { return !disposed && session != null && (!String.IsNullOrEmpty(session.RefreshToken) || (!String.IsNullOrEmpty(session.AccessToken) && session.ExpiresUtc > DateTime.UtcNow)); } }
  void CheckRevision(int expected){if(disposed||Volatile.Read(ref revision)!=expected)throw new OperationCanceledException("A autorização foi substituída ou encerrada.");}
  public async Task<string> GetPlaybackAccessTokenAsync(){if(!HasSession||String.IsNullOrEmpty(session.Scopes)||!session.Scopes.Split(' ').Any(scope=>(scope.StartsWith("http://gdata.youtube.com",StringComparison.OrdinalIgnoreCase)||scope.Equals("https://www.googleapis.com/auth/youtube",StringComparison.OrdinalIgnoreCase))))return null;return await GetAccessTokenAsync();}
  public string DisplayName { get { return HasSession ? (String.IsNullOrEmpty(session.DisplayName) ? "Conta conectada" : session.DisplayName) : ""; } }
  public bool HasScope(string scope){return HasSession&&!String.IsNullOrEmpty(session.Scopes)&&session.Scopes.Split(' ').Any(s=>s.Trim().Equals(scope,StringComparison.OrdinalIgnoreCase));}
  public string LastNotice { get; private set; }
  public bool RequiresReauthorization {get;private set;}

  public AccountService(string storageFolder) : this(storageFolder,null) {}
  public AccountService(string storageFolder,HttpMessageHandler handler) {
   if (String.IsNullOrWhiteSpace(storageFolder)) throw new ArgumentException("Informe a pasta de dados da conta.");
   sessionPath = Path.Combine(Path.GetFullPath(storageFolder), "account-session.bin");
   http = handler==null?new HttpClient():new HttpClient(handler);http.Timeout=TimeSpan.FromSeconds(30);uploadHttp=handler==null?new HttpClient():new HttpClient(handler,false);uploadHttp.Timeout=TimeSpan.FromMinutes(10);
   historyHttp=handler==null?new HttpClient(new HttpClientHandler{AllowAutoRedirect=false}):new HttpClient(handler,false);historyHttp.Timeout=TimeSpan.FromSeconds(15);
   LoadSession();
  }

  public Task LoginAsync(){return LoginActionsAsync();}
  public Task LoginAsync(string credentialJson){return LoginAsync(credentialJson,false);}
  public Task LoginAsync(string credentialJson,bool advanced){return LoginWithScopesAsync(credentialJson,advanced?"https://www.googleapis.com/auth/youtube.readonly http://gdata.youtube.com":"https://www.googleapis.com/auth/youtube.readonly");}
  public Task LoginActionsAsync(){return LoginWithScopesAsync(OAuthClient.Credentials(),"https://www.googleapis.com/auth/youtube.readonly https://www.googleapis.com/auth/youtube.force-ssl https://www.googleapis.com/auth/youtube.upload https://www.googleapis.com/auth/youtube");}
  async Task LoginWithScopesAsync(string credentialJson,string scopes) {
   if (disposed) throw new ObjectDisposedException("AccountService");
   if (loginInProgress) throw new InvalidOperationException("Já existe uma solicitação de login aberta no navegador.");
   var credentials = ReadCredentials(credentialJson);
   var previousSession=session;AccountSession pendingSession=null;
   loginInProgress = true;
   int operation = Interlocked.Increment(ref revision);
   TcpListener listener = null;
   try {
    string verifier = RandomValue(64), state = RandomValue(32), challenge = PkceChallenge(verifier);
    listener = new TcpListener(IPAddress.Loopback, 0); listener.Start(8); loginListener = listener;
    int port = ((IPEndPoint)listener.LocalEndpoint).Port;
    string redirect = "http://127.0.0.1:" + port + "/";
    string auth = "https://accounts.google.com/o/oauth2/v2/auth?client_id=" + Uri.EscapeDataString(credentials.ClientId)
     + "&redirect_uri=" + Uri.EscapeDataString(redirect)
     + "&response_type=code&scope=" + Uri.EscapeDataString(scopes)
     + "&access_type=offline&include_granted_scopes=true&prompt=consent&state=" + Uri.EscapeDataString(state)
     + "&code_challenge=" + Uri.EscapeDataString(challenge) + "&code_challenge_method=S256";
    try { Process.Start(new ProcessStartInfo(auth) { UseShellExecute = true }); }
    catch { throw new InvalidOperationException("Não foi possível abrir o navegador padrão para entrar na sua conta Google."); }
    string code = await ReceiveCallbackAsync(listener, state);
    CheckRevision(operation);
    var token = await RequestTokenAsync(new Dictionary<string, string> {
     { "client_id", credentials.ClientId }, { "client_secret", credentials.ClientSecret },
     { "code", code }, { "code_verifier", verifier }, { "redirect_uri", redirect }, { "grant_type", "authorization_code" }
    });
    CheckRevision(operation);
    var next = new AccountSession { ClientId = credentials.ClientId, ClientSecret = credentials.ClientSecret,
     AccessToken = Text(token, "access_token"), RefreshToken = Text(token, "refresh_token"),
     ExpiresUtc = DateTime.UtcNow.AddSeconds(Number(token, "expires_in", 3600)), DisplayName = "Conta conectada",Scopes=String.IsNullOrEmpty(Text(token,"scope"))?scopes:Text(token,"scope") };
    if (String.IsNullOrEmpty(next.AccessToken)) throw new InvalidOperationException("A autorização não retornou uma sessão válida.");
    pendingSession=next;session = next;
    try {
     var profile = await GetJsonAsync("channels?part=snippet&mine=true&maxResults=1");
     var items = Items(profile);
     if (items.Length > 0) {next.DisplayName = Text(Object((Dictionary<string, object>)items[0], "snippet"), "title");next.ChannelId=Text((Dictionary<string,object>)items[0],"id");}
    } catch { next.DisplayName = "Conta conectada"; }
    CheckRevision(operation);
    if(String.IsNullOrEmpty(next.RefreshToken)&&!RequiresReauthorization&&previousSession!=null&&next.ClientId==previousSession.ClientId&&!String.IsNullOrEmpty(next.ChannelId)&&next.ChannelId==previousSession.ChannelId)next.RefreshToken=previousSession.RefreshToken;
    if(String.IsNullOrEmpty(next.RefreshToken))throw new InvalidOperationException("O Google não retornou autorização para manter a sessão. A sessão anterior foi preservada. Reconecte e autorize o acesso offline.");
    RequiresReauthorization=false;SaveSession(); LastNotice = "Conta conectada. Autorização concluída.";
   } catch (Exception) { if(operation==revision&&System.Object.ReferenceEquals(session,pendingSession))session=previousSession;CheckRevision(operation); throw; }
   finally { if (listener != null) listener.Stop(); if (System.Object.ReferenceEquals(loginListener, listener)) loginListener = null; loginInProgress = false; }
  }

  public void Logout() {
   Interlocked.Increment(ref revision); if (loginListener != null) loginListener.Stop();
   session = null; LastNotice = "Você saiu deste aplicativo.";
   if (File.Exists(sessionPath)) File.Delete(sessionPath);
   if (File.Exists(sessionPath + ".bak")) File.Delete(sessionPath + ".bak");
  }

  public async Task<List<AccountSubscription>> GetSubscriptionsAsync() {
   var result = new List<AccountSubscription>(); string next = null;
   do {
    var root = await GetJsonAsync("subscriptions?part=snippet&mine=true&order=relevance&maxResults=50" + Page(next));
    foreach (var raw in Items(root)) {
     var s = Object((Dictionary<string, object>)raw, "snippet"); var resource = Object(s, "resourceId");
     result.Add(new AccountSubscription { Id = Text(resource, "channelId"), Title = Text(s, "title"), Description=Text(s,"description"), Thumbnail = Thumbnail(s) });
    }
    next = Text(root, "nextPageToken");
   } while (!String.IsNullOrEmpty(next) && result.Count < 1000);
   LastNotice = !String.IsNullOrEmpty(next) ? "Exibindo as primeiras 1000 inscrições." : "";
   return result;
  }

  public async Task<List<AccountVideo>> GetLikedVideosAsync() {
   var result = new List<AccountVideo>(); string next = null;
   do {
    var root = await GetJsonAsync("videos?part=snippet&myRating=like&maxResults=50" + Page(next));
    foreach (var raw in Items(root)) { var item = (Dictionary<string, object>)raw; var s = Object(item, "snippet"); result.Add(new AccountVideo { Id = Text(item, "id"), Title = Text(s, "title"), Channel = Text(s, "channelTitle") }); }
    next = Text(root, "nextPageToken");
   } while (!String.IsNullOrEmpty(next) && result.Count < 1000);
   LastNotice = !String.IsNullOrEmpty(next) ? "Exibindo os primeiros 1000 vídeos marcados com gostei." : "";
   return result;
  }

  public async Task<List<AccountPlaylist>> GetPlaylistsAsync() {
   var result = new List<AccountPlaylist>(); string next = null;
   do {
    var root = await GetJsonAsync("playlists?part=snippet,contentDetails&mine=true&maxResults=50" + Page(next));
    foreach (var raw in Items(root)) { var item = (Dictionary<string, object>)raw; var s = Object(item, "snippet"); result.Add(new AccountPlaylist { Id = Text(item, "id"), Title = Text(s, "title"), Channel = Text(s, "channelTitle"), Thumbnail = Thumbnail(s), ItemCount = (int)Number(Object(item, "contentDetails"), "itemCount", 0) }); }
    next = Text(root, "nextPageToken");
   } while (!String.IsNullOrEmpty(next) && result.Count < 500);
   LastNotice = !String.IsNullOrEmpty(next) ? "Exibindo as primeiras 500 playlists." : "";
   return result;
  }

  public async Task<List<AccountVideo>> GetPlaylistVideosAsync(string playlistId) {
   if (String.IsNullOrWhiteSpace(playlistId)) throw new ArgumentException("Selecione uma playlist.");
   var result = new List<AccountVideo>(); string next = null;
   do {
    var root = await GetJsonAsync("playlistItems?part=snippet&playlistId=" + Uri.EscapeDataString(playlistId) + "&maxResults=50" + Page(next));
    foreach (var raw in Items(root)) { var s = Object((Dictionary<string, object>)raw, "snippet"); string id = Text(Object(s, "resourceId"), "videoId"); if (!String.IsNullOrEmpty(id)) result.Add(new AccountVideo { Id = id, PlaylistItemId=Text((Dictionary<string,object>)raw,"id"),ParentPlaylistId=playlistId,Title = Text(s, "title"), Channel = Text(s, "videoOwnerChannelTitle"),ChannelId=Text(s,"videoOwnerChannelId") }); }
    next = Text(root, "nextPageToken");
   } while (!String.IsNullOrEmpty(next) && result.Count < 500);
   LastNotice = !String.IsNullOrEmpty(next) ? "Exibindo os primeiros 500 vídeos desta playlist." : "";
   return result;
  }

  public async Task<List<AccountVideo>> GetChannelVideosAsync(string channelId) {
   if (String.IsNullOrWhiteSpace(channelId)) throw new ArgumentException("Selecione um canal.");
   var root = await GetJsonAsync("channels?part=contentDetails&id=" + Uri.EscapeDataString(channelId));
   var channels = Items(root);
   if (channels.Length == 0) throw new InvalidOperationException("Este canal não está disponível.");
   string uploads = Text(Object(Object((Dictionary<string, object>)channels[0], "contentDetails"), "relatedPlaylists"), "uploads");
   if (String.IsNullOrEmpty(uploads)) return new List<AccountVideo>();
   return await GetPlaylistVideosAsync(uploads);
  }

  public async Task<List<AccountVideo>> GetOwnVideosAsync(){var root=await GetJsonAsync("channels?part=contentDetails,statistics&mine=true&maxResults=1");var channels=Items(root);if(channels.Length==0)return new List<AccountVideo>();string uploads=Text(Object(Object((Dictionary<string,object>)channels[0],"contentDetails"),"relatedPlaylists"),"uploads");if(String.IsNullOrEmpty(uploads))return new List<AccountVideo>();try{return await GetPlaylistVideosAsync(uploads);}catch(InvalidOperationException ex){if(ex.Message=="Este conteúdo não está disponível.")return new List<AccountVideo>();throw;}}
  public async Task<List<AccountVideo>> GetSubscriptionVideosAsync(List<AccountSubscription> subscriptions) {
   var uploads=new List<string>();
   for(int offset=0;offset<Math.Min(subscriptions.Count,100);offset+=50){
    var channels=await GetJsonAsync("channels?part=contentDetails&id="+Uri.EscapeDataString(String.Join(",",subscriptions.Skip(offset).Take(Math.Min(50,100-offset)).Select(s=>s.Id))));
    foreach(var raw in Items(channels)){string id=Text(Object(Object((Dictionary<string,object>)raw,"contentDetails"),"relatedPlaylists"),"uploads");if(!String.IsNullOrEmpty(id))uploads.Add(id);}
   }
   var gate=new SemaphoreSlim(4);var videos=new List<AccountVideo>();int failures=0;
   try{await Task.WhenAll(uploads.Select(async id=>{await gate.WaitAsync();try{
    var page=await GetJsonAsync("playlistItems?part=snippet&maxResults=5&playlistId="+Uri.EscapeDataString(id));var batch=new List<AccountVideo>();
    foreach(var raw in Items(page)){var s=Object((Dictionary<string,object>)raw,"snippet");string videoId=Text(Object(s,"resourceId"),"videoId");DateTime published;DateTime.TryParse(Text(s,"publishedAt"),System.Globalization.CultureInfo.InvariantCulture,System.Globalization.DateTimeStyles.AdjustToUniversal,out published);if(NativeBackend.IsVideoId(videoId))batch.Add(new AccountVideo{Id=videoId,Title=Text(s,"title"),Channel=Text(s,"videoOwnerChannelTitle"),ChannelId=Text(s,"videoOwnerChannelId"),PublishedUtc=published});}
    lock(videos)videos.AddRange(batch);
   }catch{Interlocked.Increment(ref failures);}finally{gate.Release();}}));}finally{gate.Dispose();}
   if(uploads.Count>0&&failures==uploads.Count)throw new InvalidOperationException("Não foi possível carregar os vídeos das inscrições. Tente novamente.");
   LastNotice="Vídeos recentes dos canais inscritos"+(subscriptions.Count>100?" • primeiros 100 canais":"")+(failures>0?" • alguns canais indisponíveis":"");
   return videos.GroupBy(v=>v.Id).Select(g=>g.First()).OrderByDescending(v=>v.PublishedUtc).Take(200).ToList();
  }
  public async Task<List<AccountComment>> GetCommentsAsync(string videoId) {
   var root = await GetJsonAsync("commentThreads?part=snippet&videoId=" + Uri.EscapeDataString(videoId ?? "") + "&maxResults=50&order=relevance&textFormat=plainText");
   var result = new List<AccountComment>();
   foreach (var raw in Items(root)) {
    var top = Object(Object((Dictionary<string, object>)raw, "snippet"), "topLevelComment"); var s = Object(top, "snippet");
    result.Add(new AccountComment { Id = Text(top, "id"), Author = Text(s, "authorDisplayName"), Text = Text(s, "textDisplay"), PublishedAt = Text(s, "publishedAt"), LikeCount = Number(s, "likeCount", 0) });
   }
   LastNotice = "Até 50 comentários relevantes. Somente leitura."; return result;
  }

  async Task<Dictionary<string, object>> GetJsonAsync(string resource) {for(int attempt=0;attempt<2;attempt++){string token=await GetAccessTokenAsync();using(var request=new HttpRequestMessage(HttpMethod.Get,ApiRoot+resource)){request.Headers.Authorization=new AuthenticationHeaderValue("Bearer",token);using(var response=await http.SendAsync(request)){if(response.IsSuccessStatusCode)return Decode(await response.Content.ReadAsStringAsync());int code=(int)response.StatusCode;if(code==401&&attempt==0){await tokenGate.WaitAsync();try{if(session!=null&&session.AccessToken==token)session.ExpiresUtc=DateTime.MinValue;}finally{tokenGate.Release();}continue;}string error=await response.Content.ReadAsStringAsync();if(error.Contains("commentsDisabled"))throw new InvalidOperationException("Os comentários foram desativados neste vídeo.");if(code==401)throw new InvalidOperationException("Autorize sua conta novamente para continuar.");if(code==403)throw new InvalidOperationException("Esta consulta não está disponível no momento.");if(code==404)throw new InvalidOperationException("Este conteúdo não está disponível.");throw new InvalidOperationException("Não foi possível carregar os dados da conta.");}}}throw new InvalidOperationException("Não foi possível renovar a sessão.");}  async Task<string> GetAccessTokenAsync() {
   if (disposed) throw new ObjectDisposedException("AccountService");
   await tokenGate.WaitAsync();
   try {
    if (session == null) throw new InvalidOperationException("Faça login para acessar os dados da sua conta.");
    var active = session;
    if (!String.IsNullOrEmpty(session.AccessToken) && session.ExpiresUtc > DateTime.UtcNow.AddMinutes(1)) return session.AccessToken;
    if (String.IsNullOrEmpty(session.RefreshToken)) throw new InvalidOperationException("Sua sessão expirou. Faça login novamente.");
    var response = await RequestTokenAsync(new Dictionary<string, string> { { "client_id", session.ClientId }, { "client_secret", session.ClientSecret }, { "refresh_token", session.RefreshToken }, { "grant_type", "refresh_token" } });
    if (disposed || !System.Object.ReferenceEquals(session, active)) throw new OperationCanceledException("A sessão foi encerrada.");
    session.AccessToken = Text(response, "access_token"); session.ExpiresUtc = DateTime.UtcNow.AddSeconds(Number(response, "expires_in", 3600));
    if (!String.IsNullOrEmpty(Text(response, "refresh_token"))) session.RefreshToken = Text(response, "refresh_token");
    RequiresReauthorization=false;SaveSession(); return session.AccessToken;
   } finally { tokenGate.Release(); }
  }
  async Task<HttpResponseMessage> SendSessionRequestAsync(HttpClient client,Func<HttpRequestMessage> create,CancellationToken cancel){
   for(int attempt=0;attempt<2;attempt++){
    cancel.ThrowIfCancellationRequested();var active=session;int operation=revision;string token=await GetAccessTokenAsync();
    if(disposed||operation!=revision||!System.Object.ReferenceEquals(active,session))throw new OperationCanceledException("A sessão foi alterada.");
    HttpResponseMessage response;using(var request=create()){request.Headers.Authorization=new AuthenticationHeaderValue("Bearer",token);response=await client.SendAsync(request,cancel);}
    if(response.StatusCode!=HttpStatusCode.Unauthorized||attempt!=0)return response;
    response.Dispose();await tokenGate.WaitAsync(cancel);try{if(operation!=revision||!System.Object.ReferenceEquals(active,session))throw new OperationCanceledException("A sessão foi alterada.");if(session.AccessToken==token)session.ExpiresUtc=DateTime.MinValue;}finally{tokenGate.Release();}
   }
   throw new InvalidOperationException("Não foi possível renovar a sessão.");
  }
  async Task<Dictionary<string, object>> RequestTokenAsync(Dictionary<string, string> fields) {
   using (var body = new FormUrlEncodedContent(fields)) using (var response = await http.PostAsync(TokenEndpoint, body)) {
    if (!response.IsSuccessStatusCode){string error=await response.Content.ReadAsStringAsync();if(error.Contains("invalid_grant")){RequiresReauthorization=true;throw new InvalidOperationException("A autorização salva expirou ou foi revogada pelo Google. Reconecte a conta para sincronizar o histórico.");}throw new InvalidOperationException("O Google não concluiu a autorização. Confira as credenciais Desktop do seu projeto e tente entrar novamente.");}
    return Decode(await response.Content.ReadAsStringAsync());
   }
  }

  static AccountSession ReadCredentials(string json) {
   if (String.IsNullOrWhiteSpace(json)) throw new InvalidOperationException("Importe o JSON de credenciais OAuth do tipo Aplicativo para computador, criado no seu Google Cloud. Uma chave de API não permite fazer login.");
   try {
    var root = Decode(json); var installed = Object(root, "installed");
    string id = Text(installed, "client_id"), secret = Text(installed, "client_secret");
    if (String.IsNullOrEmpty(id) || !id.EndsWith(".apps.googleusercontent.com", StringComparison.OrdinalIgnoreCase) || String.IsNullOrEmpty(secret)) throw new FormatException();
    return new AccountSession { ClientId = id, ClientSecret = secret };
   } catch { throw new InvalidOperationException("O arquivo não contém credenciais OAuth Desktop válidas. No Google Cloud, crie um cliente do tipo Aplicativo para computador e baixe seu JSON."); }
  }
  void SaveSession() {
   Directory.CreateDirectory(Path.GetDirectoryName(sessionPath));
   byte[] plain = Encoding.UTF8.GetBytes(new JavaScriptSerializer().Serialize(session));
   byte[] data = ProtectedData.Protect(plain, null, DataProtectionScope.CurrentUser); Array.Clear(plain, 0, plain.Length);
   string temp = sessionPath + "."+Guid.NewGuid().ToString("N")+".tmp"; File.WriteAllBytes(temp, data);
   if (File.Exists(sessionPath)) File.Replace(temp, sessionPath, sessionPath + ".bak"); else File.Move(temp, sessionPath);
  }
  void LoadSession(){
   string root=Path.GetDirectoryName(sessionPath);var candidates=new[]{sessionPath,sessionPath+".bak",Path.Combine(root,"Actions","account-session.bin"),Path.Combine(root,"Actions","account-session.bin.bak"),Path.Combine(root,"Advanced","account-session.bin"),Path.Combine(root,"Advanced","account-session.bin.bak")};AccountSession best=null;string bestPath=null;int bestScore=-1;
   foreach(string path in candidates)try{if(!File.Exists(path))continue;byte[] data=ProtectedData.Unprotect(File.ReadAllBytes(path),null,DataProtectionScope.CurrentUser);try{var restored=new JavaScriptSerializer().Deserialize<AccountSession>(Encoding.UTF8.GetString(data));if(restored==null||String.IsNullOrEmpty(restored.ClientId))continue;if(String.IsNullOrEmpty(restored.RefreshToken)&&restored.ExpiresUtc<=DateTime.UtcNow)continue;if(best!=null&&path!=sessionPath&&(String.IsNullOrEmpty(best.ChannelId)||String.IsNullOrEmpty(restored.ChannelId)||best.ChannelId!=restored.ChannelId||best.ClientId!=restored.ClientId))continue;if(best!=null&&path!=sessionPath&&restored.ExpiresUtc<=DateTime.UtcNow.AddMinutes(1))continue;string scopes=restored.Scopes??"";int score=(scopes.Split(' ').Contains("https://www.googleapis.com/auth/youtube")?16:0)+(scopes.Contains("youtube.force-ssl")?8:0)+(scopes.Contains("youtube.upload")?4:0)+(scopes.Contains("gdata.youtube.com")?2:0)+(scopes.Contains("youtube.readonly")?1:0);if(path==sessionPath)score+=1;if(best==null){best=restored;bestPath=path;bestScore=score;}}finally{Array.Clear(data,0,data.Length);}}catch{}
   session=best;if(best!=null&&bestPath!=sessionPath)try{SaveSession();}catch{}
  }  static async Task<string> ReceiveCallbackAsync(TcpListener listener, string expectedState) {
   DateTime deadline = DateTime.UtcNow.AddMinutes(3);
   while (true) {
    TimeSpan remaining = deadline - DateTime.UtcNow;
    if (remaining <= TimeSpan.Zero) throw new TimeoutException("O tempo para concluir o login terminou. Tente entrar novamente.");
    var accepting = listener.AcceptTcpClientAsync();
    if (await Task.WhenAny(accepting, Task.Delay(remaining)) != accepting) throw new TimeoutException("O tempo para concluir o login terminou. Tente entrar novamente.");
    using (var connection = await accepting) using (var stream = connection.GetStream()) {
     string request;
     try { request = await ReadRequestAsync(stream, deadline); }
     catch (IOException) { continue; }
     catch (TimeoutException) { continue; }
     catch (InvalidOperationException) { continue; }
     var values = new Dictionary<string, string>();
     string line = request.Split(new[] { "\r\n" }, StringSplitOptions.None)[0]; string[] parts = line.Split(' ');
     if (parts.Length >= 2 && parts[0] == "GET" && parts[1].StartsWith("/?", StringComparison.Ordinal)) {
      try { values = ParseQuery(parts[1].Substring(2)); } catch (UriFormatException) { }
     }
     bool valid = SecureEquals(expectedState, Get(values, "state"));
     try { await RespondAsync(stream, valid); } catch (IOException) { if (!valid) continue; }
     if (!valid) continue;
     string error = Get(values, "error"), code = Get(values, "code");
     if (!String.IsNullOrEmpty(error)) throw new InvalidOperationException(error == "access_denied" ? "O login foi cancelado ou a permissão foi recusada." : "O Google não autorizou o login. Confira a configuração do cliente OAuth e os usuários de teste.");
     if (String.IsNullOrEmpty(code)) throw new InvalidOperationException("O Google não retornou um código de autorização.");
     return code;
    }
   }
  }
  static async Task RespondAsync(NetworkStream stream, bool valid) {
   string page = "<!doctype html><html lang=\"pt-BR\"><meta charset=\"utf-8\"><meta http-equiv=\"Content-Security-Policy\" content=\"default-src 'none'; style-src 'unsafe-inline'\"><title>Voltar ao aplicativo</title><body style=\"background:#0f0f0f;color:#eee;font:18px Segoe UI,sans-serif;max-width:600px;margin:100px auto\"><h1>" + (valid ? "Volte ao aplicativo" : "Aguardando autenticação") + "</h1><p>" + (valid ? "A resposta de autenticação foi recebida. Você pode fechar esta aba." : "Esta solicitação não corresponde ao login aberto. Continue a autenticação no Google.") + "</p></body></html>";
   byte[] body = Encoding.UTF8.GetBytes(page);
   byte[] header = Encoding.ASCII.GetBytes("HTTP/1.1 " + (valid ? "200 OK" : "400 Bad Request") + "\r\nContent-Type: text/html; charset=utf-8\r\nCache-Control: no-store\r\nConnection: close\r\nContent-Length: " + body.Length + "\r\n\r\n");
   await stream.WriteAsync(header, 0, header.Length); await stream.WriteAsync(body, 0, body.Length);
  }
  static async Task<string> ReadRequestAsync(NetworkStream stream, DateTime totalDeadline) {
   DateTime deadline = DateTime.UtcNow.AddSeconds(10); if (totalDeadline < deadline) deadline = totalDeadline;
   var buffer = new byte[8192]; int used = 0;
   while (used < buffer.Length) {
    TimeSpan remaining = deadline - DateTime.UtcNow; if (remaining <= TimeSpan.Zero) throw new TimeoutException("A resposta de login demorou para chegar. Tente novamente.");
    var reading = stream.ReadAsync(buffer, used, buffer.Length - used);
    if (await Task.WhenAny(reading, Task.Delay(remaining)) != reading) throw new TimeoutException("A resposta de login demorou para chegar. Tente novamente.");
    int count = await reading; if (count == 0) break; used += count;
    string request = Encoding.ASCII.GetString(buffer, 0, used); if (request.Contains("\r\n\r\n")) return request;
   }
   throw new InvalidOperationException("A resposta de autenticação recebida é inválida.");
  }
  static Dictionary<string, string> ParseQuery(string query) {
   var result = new Dictionary<string, string>(); foreach (string pair in query.Split('&')) { string[] kv = pair.Split(new[] { '=' }, 2); if (kv.Length == 2) result[Uri.UnescapeDataString(kv[0].Replace("+", " "))] = Uri.UnescapeDataString(kv[1].Replace("+", " ")); } return result;
  }
  static bool SecureEquals(string a, string b) { if (a == null || b == null || a.Length != b.Length) return false; int different = 0; for (int i = 0; i < a.Length; i++) different |= a[i] ^ b[i]; return different == 0; }
  static string PkceChallenge(string verifier) { using (var sha = SHA256.Create()) return Base64Url(sha.ComputeHash(Encoding.ASCII.GetBytes(verifier))); }
  static string RandomValue(int bytes) { var value = new byte[bytes]; using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(value); return Base64Url(value); }
  static string Base64Url(byte[] value) { return Convert.ToBase64String(value).TrimEnd('=').Replace('+', '-').Replace('/', '_'); }
  static string Page(string value) { return String.IsNullOrEmpty(value) ? "" : "&pageToken=" + Uri.EscapeDataString(value); }
  static string Get(Dictionary<string, string> value, string key) { string result; return value.TryGetValue(key, out result) ? result : ""; }
  static Dictionary<string, object> Decode(string json) { return (Dictionary<string, object>)new JavaScriptSerializer().DeserializeObject(json); }
  static Dictionary<string, object> Object(Dictionary<string, object> value, string key) { object result; return value.TryGetValue(key, out result) && result is Dictionary<string, object> ? (Dictionary<string, object>)result : new Dictionary<string, object>(); }
  static string Text(Dictionary<string, object> value, string key) { object result; return value.TryGetValue(key, out result) && result != null ? Convert.ToString(result) : ""; }
  static long Number(Dictionary<string, object> value, string key, long fallback) { long result; return Int64.TryParse(Text(value, key), out result) ? result : fallback; }
  static object[] Items(Dictionary<string, object> value) { object result; return value.TryGetValue("items", out result) && result is object[] ? (object[])result : new object[0]; }
  static string Thumbnail(Dictionary<string, object> snippet) { var thumbs = Object(snippet, "thumbnails"); string image = Text(Object(thumbs, "medium"), "url"); if (String.IsNullOrEmpty(image)) image = Text(Object(thumbs, "default"), "url"); return image; }
  public void Dispose() { if (disposed) return; disposed = true; Interlocked.Increment(ref revision); if (loginListener != null) loginListener.Stop(); http.Dispose();uploadHttp.Dispose();historyHttp.Dispose(); }
 }
}
