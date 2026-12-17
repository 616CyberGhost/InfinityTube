using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace YouTubeClient {
 public partial class Shell {
  sealed class CommentReplyState {
   public readonly List<CommentEntry> Items=new List<CommentEntry>();
   public string Key,VideoId,ParentId,RootId,Next;
   public CommentEntry Comment;
   public StackPanel Replies;
   public Border Branch;
   public Button Toggle,More;
   public TextBlock Status;
   public bool Loaded,Loading,OfficialLoaded;
   public int Rendered,Revision;
  }
  readonly Dictionary<string,CommentReplyState> commentReplyStates=new Dictionary<string,CommentReplyState>(StringComparer.Ordinal);

  void AddCommentReplies(CommentEntry comment,string videoId,string rootId,StackPanel body,StackPanel replies,Border branch){
   if(String.IsNullOrWhiteSpace(comment.Id))return;
   string key=videoId+"|"+comment.Id;CommentReplyState state;
   if(!commentReplyStates.TryGetValue(key,out state)){state=new CommentReplyState{Key=key};commentReplyStates[key]=state;}
   state.VideoId=videoId;state.ParentId=comment.Id;state.RootId=rootId;state.Comment=comment;state.Replies=replies;state.Branch=branch;state.Revision=commentRevision;state.Rendered=0;
   List<CommentEntry> fallback=null;
   if(publicComments!=null&&publicComments.Replies!=null)publicComments.Replies.TryGetValue(comment.Id,out fallback);
   if(!state.Loaded&&fallback!=null&&fallback.Count>0){state.Items.AddRange(fallback);state.Loaded=true;}
   state.Toggle=new Button{Background=Brushes.Transparent,HorizontalAlignment=HorizontalAlignment.Left,Padding=new Thickness(10,8,10,8),FontWeight=FontWeights.SemiBold};
   state.Toggle.SetResourceReference(Control.ForegroundProperty,"Accent");
   body.Children.Insert(body.Children.Count-1,state.Toggle);
   state.Status=new TextBlock{Margin=new Thickness(12,6,0,8),TextWrapping=TextWrapping.Wrap};state.Status.SetResourceReference(TextBlock.ForegroundProperty,"Muted");replies.Children.Add(state.Status);LoadingIndicators.Wrap(state.Status,true,true);
   state.More=new Button{Content=Localization.Translate("Carregar mais respostas",prefs.InterfaceLanguage),Background=Brushes.Transparent,HorizontalAlignment=HorizontalAlignment.Left,Padding=new Thickness(10,7,10,7),Visibility=Visibility.Collapsed};state.More.SetResourceReference(Control.ForegroundProperty,"Accent");replies.Children.Add(state.More);
   state.Toggle.Click+=async(s,e)=>{bool show=state.Branch.Visibility!=Visibility.Visible;state.Branch.Visibility=show?Visibility.Visible:Visibility.Collapsed;PaintCommentReplyControls(state);if(!show)return;RenderCommentReplyItems(state);if(!state.OfficialLoaded&&account.HasSession)await LoadCommentReplyPageAsync(state);};
   state.More.Click+=async(s,e)=>await LoadCommentReplyPageAsync(state);
   PaintCommentReplyControls(state);if(state.Loaded)RenderCommentReplyItems(state);
  }

  void PaintCommentReplyControls(CommentReplyState state){
   if(state==null||state.Toggle==null)return;
   long count=Math.Max(state.Comment==null?0:state.Comment.Replies,state.Items.Count);
   state.Toggle.Content=Localization.Translate(state.Branch!=null&&state.Branch.Visibility==Visibility.Visible?"Ocultar respostas":"Ver respostas",prefs.InterfaceLanguage)+" ("+count.ToString("N0")+")";
   if(state.More!=null)state.More.Visibility=account.HasSession&&!String.IsNullOrEmpty(state.Next)?Visibility.Visible:Visibility.Collapsed;
  }

  void RenderCommentReplyItems(CommentReplyState state){
   if(state==null||state.Replies==null)return;
   while(state.Rendered<state.Items.Count)RenderComment(state.Replies,state.Items[state.Rendered++],state.RootId);
   if(state.More!=null){state.Replies.Children.Remove(state.More);state.Replies.Children.Add(state.More);}
   PaintCommentReplyControls(state);
  }

  async Task LoadCommentReplyPageAsync(CommentReplyState state){
   if(state==null||state.Loading||!account.HasSession||state.OfficialLoaded&&String.IsNullOrEmpty(state.Next))return;
   state.Loading=true;state.Status.Text=Localization.Translate("Carregando respostas…",prefs.InterfaceLanguage);state.More.IsEnabled=false;
   try{
    var page=await account.GetCommentRepliesAsync(state.ParentId,state.OfficialLoaded?state.Next:null);
    if(current==null||current.Id!=state.VideoId||state.Revision!=commentRevision)return;
    var seen=new HashSet<string>(state.Items.Select(x=>x.Id),StringComparer.Ordinal);
    foreach(var item in page.Items??new List<CommentEntry>())if(item!=null&&!String.IsNullOrWhiteSpace(item.Id)&&seen.Add(item.Id))state.Items.Add(item);
    state.Next=page.Next;state.Loaded=true;state.OfficialLoaded=true;state.Status.Text="";RenderCommentReplyItems(state);
   }catch{
    if(current!=null&&current.Id==state.VideoId&&state.Revision==commentRevision)state.Status.Text=Localization.Translate("Não foi possível carregar as respostas.",prefs.InterfaceLanguage);
   }finally{state.Loading=false;state.More.IsEnabled=true;PaintCommentReplyControls(state);}
  }
 }
}
