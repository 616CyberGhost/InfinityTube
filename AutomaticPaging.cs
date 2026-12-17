using System;using System.Collections.Generic;using System.Linq;using System.Windows;using System.Windows.Controls;
namespace YouTubeClient {public partial class Shell {
 int searchOffset=1;bool searchHasMore,searchLoading,commentHasMore,commentLoading,commentsUseOfficial;string commentNext;
 void WireAutomaticPaging(){ LoadingIndicators.Wrap(E<TextBlock>("SearchPagingStatus"));LoadingIndicators.Wrap(E<TextBlock>("PageSubtitle"),true,true);var commentStatus=E<TextBlock>("CommentsStatus");((Panel)commentStatus.Parent).Children.Remove(commentStatus);var footer=(StackPanel)E<StackPanel>("CommentsList").Parent;Grid.SetRow(commentStatus,0);commentStatus.Margin=new Thickness(0,12,0,12);footer.Children.Insert(1,commentStatus);LoadingIndicators.Wrap(commentStatus,true,true);
  E<Button>("MoreButton").Visibility=Visibility.Collapsed;E<Button>("MoreCommentsButton").Visibility=Visibility.Collapsed;
  E<ScrollViewer>("Library").ScrollChanged+=(s,e)=>{var view=E<ScrollViewer>("Library");if(e.VerticalChange>0&&view.ScrollableHeight-view.VerticalOffset<450&&!searchLoading&&searchHasMore&&(section=="search"||section=="shorts"||section=="category"||section=="internal"))MoreResults();};
  E<ScrollViewer>("CommentsScroll").ScrollChanged+=(s,e)=>{var view=E<ScrollViewer>("CommentsScroll");if(e.VerticalChange>0&&view.ScrollableHeight-view.VerticalOffset<300&&commentHasMore&&!commentLoading&&videoDetailName=="CommentsCard")LoadComments(false);};
 }
 async void LoadComments(bool reset){
  if(current==null||commentLoading&&!reset)return;
  string id=current.Id;bool requestedRecent=recentComments;int stamp=reset?++commentRevision:commentRevision;commentLoading=true;double offset=reset?0:E<ScrollViewer>("CommentsScroll").VerticalOffset;
  if(reset){publicComments=null;commentReplyStates.Clear();ResetCommentDislikeEstimates();E<Button>("PostCommentButton").IsEnabled=true;commentOwnerId=ownProfile==null?null:ownProfile.Id;commentLimit=20;commentNext=null;commentsUseOfficial=account.HasSession;commentHasMore=false;E<StackPanel>("CommentsList").Children.Clear();}else commentLimit=Math.Min(200,commentLimit+20);
  E<TextBlock>("CommentsStatus").Text="Carregando…";
  try{
   PublicComments page=null;
   if(commentsUseOfficial)try{var part=await account.GetCommentPageAsync(id,reset?null:commentNext,requestedRecent);if(current==null||current.Id!=id||stamp!=commentRevision)return;commentNext=part.Next;page=new PublicComments{Items=(reset||publicComments==null?new List<CommentEntry>():publicComments.Items).Concat(part.Items).GroupBy(c=>c.Id).Select(g=>g.First()).ToList(),Replies=publicComments==null?new Dictionary<string,List<CommentEntry>>():publicComments.Replies,More=!String.IsNullOrEmpty(commentNext)};}catch(InvalidOperationException ex){if(ex.Message=="Os comentários foram desativados neste vídeo."){if(current!=null&&current.Id==id&&stamp==commentRevision){commentHasMore=false;publicComments=null;E<StackPanel>("CommentsList").Children.Clear();E<TextBlock>("CommentsStatus").Text=Localization.Translate("Comentários desativados neste vídeo.",prefs.InterfaceLanguage);E<Button>("PostCommentButton").IsEnabled=false;}return;}if(current==null||current.Id!=id||stamp!=commentRevision)return;commentsUseOfficial=false;}catch{if(current==null||current.Id!=id||stamp!=commentRevision)return;commentsUseOfficial=false;}
   if(current==null||current.Id!=id||stamp!=commentRevision)return;
   if(page==null)page=await commentsBackend.GetPublicCommentsAsync(id,commentLimit,requestedRecent);
   if(current==null||current.Id!=id||stamp!=commentRevision)return;
   publicComments=page;commentHasMore=page.More;RefreshCommentList(!reset);RefreshCommentDislikeEstimates(id,stamp);E<TextBlock>("CommentsStatus").Text=page.Items.Count==0?Localization.Translate("Este vídeo ainda não tem comentários.",prefs.InterfaceLanguage):"";
   if(!reset)window.Dispatcher.BeginInvoke(new Action(()=>{if(current!=null&&current.Id==id&&stamp==commentRevision)E<ScrollViewer>("CommentsScroll").ScrollToVerticalOffset(offset);}));
  }catch{if(current!=null&&current.Id==id&&stamp==commentRevision)E<TextBlock>("CommentsStatus").Text=Localization.Translate("Não foi possível carregar os comentários.",prefs.InterfaceLanguage);}
  finally{if(stamp==commentRevision){commentLoading=false;E<Button>("MoreCommentsButton").Visibility=Visibility.Collapsed;}}
 }
}}
