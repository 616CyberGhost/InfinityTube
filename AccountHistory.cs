using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Windows;
using System.Windows.Controls;

namespace YouTubeClient {
 public sealed partial class AccountService {
  public async Task ClearAccountWatchHistoryAsync(){
   var page=await StateRequest("browse",new Dictionary<string,object>{{"browseId","FEhistory"}});string token=HistoryControlToken(page,"DELETE");
   foreach(var map in CommentObjects(page)){if(!String.IsNullOrEmpty(token))break;var button=Object(map,"buttonRenderer");string text=LocalText.Normalize(StateText(Object(button,"text")));if((text.Contains("clear")||text.Contains("limpar")||text.Contains("borrar"))&&(text.Contains("history")||text.Contains("histor"))){token=FindString(button,"feedbackToken");if(!String.IsNullOrEmpty(token))break;}}
   if(String.IsNullOrEmpty(token)){await ClearHistoryEntriesAsync();return;}
   var result=await StateRequest("feedback",new Dictionary<string,object>{{"feedbackTokens",new[]{token}}});object raw;
   if(!result.TryGetValue("feedbackResponses",out raw)||!(raw is object[])||!((object[])raw).OfType<Dictionary<string,object>>().Any(x=>x.ContainsKey("isProcessed")&&x["isProcessed"] is bool&&(bool)x["isProcessed"]))throw new InvalidOperationException("O Google não confirmou a limpeza do histórico.");
  }
  internal static string HistoryControlToken(object page,string icon){
   foreach(var node in CommentObjects(page)){object raw;if(!node.TryGetValue("browseFeedActionsRenderer",out raw))continue;foreach(var item in CommentObjects(raw)){var button=Object(item,"buttonRenderer");if(Text(Object(button,"icon"),"iconType")!=icon)continue;foreach(var command in CommentObjects(button)){object endpoint;if(!command.TryGetValue("feedbackEndpoint",out endpoint))continue;var feedback=endpoint as Dictionary<string,object>;if(feedback==null)continue;string token=Text(feedback,"feedbackToken");if(!String.IsNullOrEmpty(token))return token;object tokens;if(feedback.TryGetValue("feedbackTokens",out tokens)&&tokens is object[])return ((object[])tokens).OfType<string>().FirstOrDefault();}}}return null;
  }
  async Task ClearHistoryEntriesAsync(){
   for(int page=0;page<200;page++){
    var history=await BrowseInternalAsync("FEhistory");if(history.Videos.Count==0){if(!String.IsNullOrEmpty(history.Next))throw new InvalidOperationException("O Google não retornou os itens desta parte do histórico. A limpeza não foi confirmada.");return;}
    var tokens=history.Videos.Select(v=>v.HistoryRemovalToken).Where(t=>!String.IsNullOrEmpty(t)).Distinct().ToArray();if(tokens.Length!=history.Videos.Count)throw new InvalidOperationException("O Google não forneceu permissão para remover todos os itens. A limpeza não foi concluída.");
    var result=await StateRequest("feedback",new Dictionary<string,object>{{"feedbackTokens",tokens}});object raw;
    if(!result.TryGetValue("feedbackResponses",out raw)||!(raw is object[])||((object[])raw).OfType<Dictionary<string,object>>().Count(x=>x.ContainsKey("isProcessed")&&x["isProcessed"] is bool&&(bool)x["isProcessed"])!=tokens.Length)throw new InvalidOperationException("O Google não confirmou todas as remoções. Atualize o histórico para conferir os itens restantes.");
    await Task.Delay(750);
   }throw new InvalidOperationException("A limpeza atingiu o limite desta operação. Os itens já confirmados foram removidos; há mais histórico para limpar.");
  }
  public async Task<BrowsePage> SetWatchHistoryPausedAsync(bool paused){
   var body=new {context=new {client=new {clientName="TVHTML5",clientVersion="7.20261020.18.00",hl="pt",gl="BR"}},nop="false"};
   string route=paused?"pause_watch_history":"resume_watch_history";
   using(var request=new HttpRequestMessage(HttpMethod.Post,"https://www.youtube.com/youtubei/v1/history/"+route+"?prettyPrint=false")){
    request.Headers.Authorization=new AuthenticationHeaderValue("Bearer",await GetAccessTokenAsync());
    request.Content=new StringContent(new JavaScriptSerializer().Serialize(body),Encoding.UTF8,"application/json");
    using(var response=await http.SendAsync(request)){
     string json=await response.Content.ReadAsStringAsync();
     if(!response.IsSuccessStatusCode)throw new InvalidOperationException("O Google não autorizou a alteração do histórico nesta sessão. Entre novamente na conta e tente de novo.");
     if(!String.IsNullOrWhiteSpace(json)&&Decode(json).ContainsKey("error"))throw new InvalidOperationException("O Google não confirmou a alteração do histórico.");
    }
   }
   // Only read again after a write; never repeat the account change automatically.
   for(int attempt=0;attempt<5;attempt++){
    if(attempt>0)await Task.Delay(attempt*600);
    var page=await BrowseInternalAsync("FEhistory");
    if(page.HistoryPaused.HasValue&&page.HistoryPaused.Value==paused)return page;
   }
   throw new InvalidOperationException("HISTORY_STATE_PENDING: o Google ainda não confirmou o novo estado do histórico.");
  }
 }
 public partial class Shell {
  Button reconnectHistoryButton,clearAccountHistoryButton;
  void PaintAccountHistoryActions(){
   var host=E<WrapPanel>("HistorySwitcher");if(host==null)return;
   if(reconnectHistoryButton==null){reconnectHistoryButton=new Button{Content="Reconectar conta",Margin=new Thickness(12,0,0,0)};host.Children.Add(reconnectHistoryButton);reconnectHistoryButton.Click+=async(s,e)=>{reconnectHistoryButton.IsEnabled=false;try{await account.LoginActionsAsync();UpdateAccount();historyRecordFinished=false;historyRecordAttempts=0;historyRecordRetry=DateTime.MinValue;InternalLibrary("FEhistory","Histórico");}catch(Exception ex){Toast(CleanError(ex));}finally{reconnectHistoryButton.IsEnabled=true;}};
    clearAccountHistoryButton=new Button{Content="Limpar histórico da conta",Margin=new Thickness(12,0,0,0)};host.Children.Add(clearAccountHistoryButton);clearAccountHistoryButton.Click+=(s,e)=>ConfirmClearAccountHistory();}
   bool history=section=="internal"&&internalId=="FEhistory";bool fullHistory=account.HasScope("https://www.googleapis.com/auth/youtube")||account.HasScope("http://gdata.youtube.com");bool reconnect=account.RequiresReauthorization||!fullHistory;reconnectHistoryButton.Content=Localization.Translate(account.RequiresReauthorization?"Reconectar conta":"Autorizar histórico",prefs.InterfaceLanguage);reconnectHistoryButton.Visibility=history&&reconnect?Visibility.Visible:Visibility.Collapsed;clearAccountHistoryButton.Visibility=history&&!reconnect&&remoteHistoryPaused==false?Visibility.Visible:Visibility.Collapsed;clearAccountHistoryButton.IsEnabled=!historyControlBusy&&remoteHistoryPaused==false&&displayed.Count>0;
   if(history&&account.RequiresReauthorization)E<TextBlock>("PageSubtitle").Text=Localization.Translate("A autorização salva expirou ou foi revogada pelo Google. Reconecte a conta para sincronizar o histórico.",prefs.InterfaceLanguage);
  }
  void ConfirmClearAccountHistory(){var dialog=new Window{Title="Limpar histórico da conta",Width=520};var body=new StackPanel{Margin=new Thickness(24)};body.Children.Add(new TextBlock{Text="Remover todo o histórico de exibição da sua conta Google? Esta ação não pode ser desfeita.",TextWrapping=TextWrapping.Wrap});var row=new StackPanel{Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Right,Margin=new Thickness(0,18,0,0)};var cancel=new Button{Content="Cancelar",Margin=new Thickness(0,0,8,0)};var confirm=new Button{Content="Limpar histórico da conta"};row.Children.Add(cancel);row.Children.Add(confirm);body.Children.Add(row);dialog.Content=body;cancel.Click+=(s,e)=>dialog.Close();confirm.Click+=async(s,e)=>{confirm.IsEnabled=false;try{await HistoryAccount.ClearAccountWatchHistoryAsync();dialog.Close();InternalLibrary("FEhistory","Histórico");}catch(Exception ex){Toast(CleanError(ex));}finally{confirm.IsEnabled=true;}};InAppPanels.Show(window,dialog);}
  AccountService HistoryAccount {get{return advancedAccount!=null&&advancedAccount.HasSession&&!advancedAccount.RequiresReauthorization?advancedAccount:actions!=null&&actions.HasSession&&!actions.RequiresReauthorization?actions:account;}}
  bool? remoteHistoryPaused;bool historyControlBusy;int historyControlRevision;
  void PaintHistoryControl(bool? paused,bool busy){
   var home=E<Button>("HomeHistoryButton");var resume=E<Button>("ResumeHistoryButton");if(clearAccountHistoryButton!=null){clearAccountHistoryButton.Visibility=section=="internal"&&internalId=="FEhistory"&&paused==false?Visibility.Visible:Visibility.Collapsed;clearAccountHistoryButton.IsEnabled=!busy&&paused==false&&displayed.Count>0;}
   bool homePage=section=="internal"&&internalId=="default",historyPage=section=="internal"&&internalId=="FEhistory";
   var recommendations=E<TextBlock>("HomeRecommendationsHeading");recommendations.Text=Localization.Translate("Recomendações",prefs.InterfaceLanguage);recommendations.Visibility=homePage&&paused==false&&displayed.Count>0?Visibility.Visible:Visibility.Collapsed;
   if(home!=null){home.Visibility=homePage&&paused.HasValue?Visibility.Visible:Visibility.Collapsed;home.IsEnabled=!busy;home.Content=Localization.Translate(busy?"Atualizando…":paused==true?"Retomar histórico da conta":"Pausar histórico da conta",prefs.InterfaceLanguage);home.ToolTip=Localization.Translate(paused==true?"O histórico da conta está pausado.":"O histórico da conta está ativo.",prefs.InterfaceLanguage);}
   if(resume!=null){resume.Content=Localization.Translate(busy?"Atualizando…":paused==true?"Retomar histórico da conta":"Pausar histórico da conta",prefs.InterfaceLanguage);resume.IsEnabled=!busy;resume.Visibility=historyPage&&paused.HasValue?Visibility.Visible:Visibility.Collapsed;}
  }
  void HistoryPageControl(){if(historyControlBusy)return;OpenHistoryControls();}
  async void RefreshHistoryControl(int stamp,bool? known){
   int revision=++historyControlRevision;remoteHistoryPaused=known;PaintHistoryControl(known,!known.HasValue);
   if(known.HasValue||HistoryAccount==null||!HistoryAccount.HasSession)return;
   try{var page=await HistoryAccount.BrowseInternalAsync("FEhistory");if(stamp!=generation||revision!=historyControlRevision)return;remoteHistoryPaused=page.HistoryPaused;PaintHistoryControl(remoteHistoryPaused,false);}
   catch{if(stamp==generation&&revision==historyControlRevision)PaintHistoryControl(null,false);}
  }
  async void OpenHistoryControls(){
   if(historyControlBusy)return;
   if(!account.HasSession){OfferStartupLogin();return;}
   if(HistoryAccount==null||!HistoryAccount.HasSession){Toast("Entre novamente na conta para consultar o histórico do Google.");return;}
   historyControlBusy=true;bool change=remoteHistoryPaused.HasValue;bool returnHome=section=="internal"&&internalId=="default";string refreshId=returnHome?"default":"FEhistory",refreshTitle=returnHome?"Início":"Histórico";int stamp=generation;PaintHistoryControl(remoteHistoryPaused,true);
   try{
    if(change&&(advancedAccount==null||!advancedAccount.HasSession)&&(actions==null||!actions.HasSession)&&!await AuthorizeActions())return;
    var page=await HistoryAccount.BrowseInternalAsync("FEhistory");
    if(stamp!=generation)return;
    if(!page.HistoryPaused.HasValue)throw new InvalidOperationException("O Google não informou o estado do histórico desta conta. Tente atualizar novamente.");
    remoteHistoryPaused=page.HistoryPaused;
    if(change){var confirmed=await HistoryAccount.SetWatchHistoryPausedAsync(!page.HistoryPaused.Value);remoteHistoryPaused=confirmed.HistoryPaused;CancelAccountPlaybackHistory();if(stamp!=generation)return;historyControlRevision++;historyControlBusy=false;InternalLibrary(refreshId,refreshTitle,false,confirmed.HistoryPaused);}
   }catch(Exception ex){if(stamp==generation){remoteHistoryPaused=null;if(ex==null||!ex.Message.StartsWith("HISTORY_STATE_PENDING:",StringComparison.Ordinal)){Toast(CleanError(ex));}if(returnHome||change){historyControlRevision++;historyControlBusy=false;InternalLibrary(refreshId,refreshTitle);}}}
   finally{historyControlBusy=false;if(stamp==generation)PaintHistoryControl(remoteHistoryPaused,false);}
  }
 }
}
