using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace YouTubeClient {
 public partial class Shell {

  AccountService advancedAccount;string internalId,internalTitle,internalNext;
  async void InternalLibrary(string id,string title,bool more=false,bool? verifiedHistory=null){
   if(id=="default"){if(!more)try{await ShowLocalRecommendations();}catch{if(section=="internal"&&internalId=="default"){searchLoading=false;Status("");}}return;}
   if(advancedAccount==null)advancedAccount=new AccountService(System.IO.Path.Combine(Storage.Folder,"Advanced"));
   var internalAccount=HistoryAccount;if(!internalAccount.HasSession){OfferStartupLogin();return;}
   searchLoading=true;searchHasMore=false;backend.CancelPending();int stamp=++generation;section="internal";internalId=id;internalTitle=title;accountReload=()=>InternalLibrary(id,title);var prior=more?displayed.ToList():new List<NativeVideo>();Render(title,id=="FEhistory"?"Carregando histórico da conta…":"Carregando dados da conta…",prior,false);E<TextBlock>("Empty").Visibility=Visibility.Collapsed;var paging=E<TextBlock>("SearchPagingStatus");if(paging!=null){paging.Text="Carregando mais resultados…";paging.Visibility=more?Visibility.Visible:Visibility.Collapsed;}if(id=="FEhistory")E<Button>("ResumeHistoryButton").Visibility=Visibility.Collapsed;Selected(id=="FEhistory"?"HistoryButton":id=="VLWL"?"LaterButton":id=="VLLL"?"LikesButton":id=="FEsubscriptions"?"SubscriptionsButton":"HomeButton");Status("Carregando…");
   try{
    BrowsePage page=await internalAccount.BrowseInternalAsync(id,more?internalNext:null);if(stamp!=generation)return;if(id=="VLLL"&&!more&&page.Videos.Count==0&&String.IsNullOrEmpty(page.Next)&&account.HasSession){try{var official=await account.GetLikedVideosAsync();if(stamp!=generation)return;if(official.Count>0){foreach(var entry in official){var native=ToNative(entry);native.RemovalKind="liked";page.Videos.Add(native);}page.Message=null;}}catch{page.Message=prefs.InterfaceLanguage==1?"Could not confirm the liked videos list.":prefs.InterfaceLanguage==2?"No se pudo confirmar la lista de vídeos que te gustan.":"Não foi possível confirmar a lista de vídeos com Gostei.";}}
    if(id=="FEhistory"&&verifiedHistory.HasValue)page.HistoryPaused=verifiedHistory;
    internalNext=page.Next;var videos=prior.Concat(page.Videos).GroupBy(v=>v.Id).Select(g=>g.First()).ToList();

    if(stamp!=generation)return;Render(title,advancedAccount.DisplayName,videos,false);searchLoading=false;searchHasMore=!String.IsNullOrEmpty(internalNext);E<Button>("MoreButton").Visibility=Visibility.Collapsed;if(paging!=null)paging.Visibility=Visibility.Collapsed;
    E<TextBlock>("Empty").Text=String.IsNullOrEmpty(page.Message)?"Nenhum vídeo disponível nesta seção.":page.Message;

    if(id=="FEhistory")RefreshHistoryControl(stamp,page.HistoryPaused);Status("");
   }
   catch{PaintAccountHistoryActions();if(stamp==generation){searchLoading=false;if(paging!=null)paging.Visibility=Visibility.Collapsed;E<TextBlock>("PageSubtitle").Text="";E<TextBlock>("Empty").Text="Não foi possível carregar esta seção.";E<TextBlock>("Empty").Visibility=Visibility.Visible;Status("");}}
   
  }
  public sealed class LocalRecommendationCache {
   public string Key {get;set;}
   public List<NativeVideo> Cards {get;set;}
   public List<NativeVideo> Reserve {get;set;}
  }
  HomeDiscovery homeDiscovery;
  void RefreshHomeProfile(){
   homeDiscovery=new HomeDiscovery(prefs,DateTime.UtcNow);
   homeInterestQueries=homeDiscovery.Queries;
  }
  List<NativeVideo> RankFreshHome(IEnumerable<NativeVideo> videos,IEnumerable<NativeVideo> visible=null,int limit=48){
   if(homeDiscovery==null)RefreshHomeProfile();
   return homeDiscovery.Rank(videos,visible,v=>12.0*RecommendationPenalty(v)+RecommendationTopicPenalty(v),limit);
  }
  void SaveLocalHomeCards(ItemsControl control){
   if(homeDiscovery==null||control!=E<ItemsControl>("Cards")||section!="internal"||internalId!="default")return;
   var cards=CardObjects(control).OfType<NativeVideo>().Take(24).ToList();
   var extras=BufferCurrent(homeBuffer)?homeBuffer.Ready:homeRecommendationPool;
   prefs.HomeCache=new LocalRecommendationCache{Key=homeDiscovery.Key,Cards=cards,Reserve=RankFreshHome(extras,cards,24)};
   Persist();
  }
  async Task ShowLocalRecommendations(){
   if(section=="watch"&&player!=null&&current!=null&&player.PositionSeconds>0)RememberProgress();
   backend.CancelPending();int stamp=++generation;
   section="internal";internalId="default";internalTitle="Início";internalNext=null;accountReload=Home;
   searchHasMore=false;searchLoading=true;homeBuffer=null;homeRefillOffsets.Clear();
   recommendationQueryIndexes.Remove("home:query-index");
   RefreshHomeProfile();
   Selected("HomeButton");
   var cache=prefs.HomeCache;
   bool valid=cache!=null&&cache.Key==homeDiscovery.Key&&cache.Cards!=null;
   var candidates=new List<NativeVideo>();
   if(valid){
    candidates.AddRange(cache.Cards);
    if(cache.Reserve!=null)candidates.AddRange(cache.Reserve);
   }
   homeRecommendationPool=RankFreshHome(candidates);
   if(homeRecommendationPool.Count>=24||homeInterestQueries.Count==0){
    searchLoading=false;
    Render("","",homeRecommendationPool.Take(24).ToList(),homeInterestQueries.Count==0);
    Status("");return;
   }
   Render("","",homeRecommendationPool.Take(24).ToList(),false);
   if(homeRecommendationPool.Count==0)E<TextBlock>("Empty").Visibility=Visibility.Collapsed;
   Status("Carregando…");
   int cursor=0;
   // Round-robin the different interests. If most hits are already known, advance the page.
   for(;cursor<7;cursor++){
    if(stamp!=generation)return;
    if(homeRecommendationPool.Count>=24&&cursor>=Math.Min(4,homeInterestQueries.Count))break;
    if(homeInterestQueries.Count==0)break;
    string query=homeInterestQueries[cursor%homeInterestQueries.Count];
    string key="home:"+LocalText.Normalize(query);
    int start;if(!homeRefillOffsets.TryGetValue(key,out start))start=1;
    try{
     var page=await backend.SearchAsync(query,new SearchFilters{Type=1},20,start);
     if(stamp!=generation)return;
     homeRefillOffsets[key]=start+20;
     candidates.AddRange(page);
     homeRecommendationPool=RankFreshHome(candidates);
     if(homeRecommendationPool.Count>0)Render("","",homeRecommendationPool.Take(24).ToList(),false);
    }catch(OperationCanceledException){if(stamp!=generation)return;break;}
    catch{if(stamp!=generation)return;break;}
   }
   if(stamp!=generation)return;
   recommendationQueryIndexes["home:query-index"]=cursor;
   searchLoading=false;Status("");
   if(homeRecommendationPool.Count==0){
    if(!valid&&cache!=null&&cache.Cards!=null&&cache.Key!=null&&cache.Key.StartsWith("home-discovery-v2:",StringComparison.Ordinal))
     homeRecommendationPool=RankFreshHome(cache.Cards.Concat(cache.Reserve??new List<NativeVideo>()));
    Render("","",homeRecommendationPool.Take(24).ToList(),false);
   }
   if(homeRecommendationPool.Count>0)SaveLocalHomeCards(E<ItemsControl>("Cards"));
  }
  void MoreResults(){if(section=="internal")InternalLibrary(internalId,internalTitle,true);else if(section=="category")CategoryPage(categoryTitle,categoryQuery,categoryType,categoryLive,true);else Search(lastQuery,false,true);}
  void NativeService(string url){
   if(url.Contains("/feed/history")){ShowHistory();return;}
   if(url.Contains("list=WL")){InternalLibrary("VLWL","Assistir mais tarde");return;}
   if(url.Contains("studio.youtube")){EmbeddedService("https://studio.youtube.com/");return;}
   if(url.Contains("music.youtube")){Category("música");return;}
   if(url.Contains("youtubekids")){Category("YouTube Kids desenhos infantis");return;}
   if(url.Contains("/feed/hype")){Category("em alta Brasil");return;}
   if(url.Contains("/feed/shopping")){Category("produtos reviews compras");return;}
   if(url.Contains("/premium")){Notice("YouTube Premium","Assinaturas, pagamentos e benefícios Premium não são disponibilizados para gerenciamento por este cliente.");return;}
   if(url.Contains("reporthistory")){Notice("Histórico de denúncias","O InfinityTube não disponibiliza a consulta de denúncias da conta por este acesso.");return;}
   if(url.Contains("contact_us")){Notice("Enviar feedback","Para relatar um problema com este cliente, anote a versão e o que aconteceu. Nenhuma mensagem é enviada automaticamente ao InfinityTube.");return;}
   if(url.Contains("/privacy")){Notice("Privacidade","Sua sessão fica protegida neste computador. Pesquisa, vídeos, dados da conta e autenticação se conectam diretamente aos serviços Google e InfinityTube. O cliente não possui servidor próprio de coleta de dados.");return;}
   if(url.Contains("/terms")){Notice("Termos","Este cliente pessoal é independente. O acesso ao YouTube está sujeito aos termos do serviço e das APIs do Google. A reprodução direta usa componentes independentes e pode ser afetada por alterações do YouTube.");return;}
   Notice("Ajuda","Pesquise vídeos pela barra superior. Inscrições, playlists, vídeos com Gostei e seus vídeos consultam a conta conectada. Histórico e Assistir mais tarde usam uma autorização adicional. No player, use Espaço para pausar, as setas para avançar ou voltar e F11 para tela cheia.");
  }
 }
}
