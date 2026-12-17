using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;

namespace YouTubeClient {
 public partial class Shell {
  static readonly HttpClient suggestionHttp=new HttpClient{Timeout=TimeSpan.FromSeconds(5)};
  Popup searchSuggestionsPopup;StackPanel searchSuggestionRows;List<Button> searchSuggestionButtons=new List<Button>();List<string> searchSuggestionItems=new List<string>();int searchSuggestionIndex=-1;CancellationTokenSource suggestionRequest;int suggestionRevision;
  void AlignSearchPlaceholder(){var input=E<TextBox>("Search");var hint=E<TextBlock>("SearchPlaceholder");if(input==null||hint==null||input.Text.Length!=0||!input.IsLoaded)return;var rect=input.GetRectFromCharacterIndex(0);var parent=hint.Parent as UIElement;if(rect.IsEmpty||parent==null)return;Point at=input.TranslatePoint(new Point(rect.X,0),parent);if(!Double.IsNaN(at.X)&&!Double.IsInfinity(at.X))hint.Margin=new Thickness(Math.Max(0,at.X+2),0,0,0);}
  void WireSearchSuggestions(){var input=E<TextBox>("Search");input.Loaded+=(s,e)=>input.Dispatcher.BeginInvoke(new Action(AlignSearchPlaceholder));input.SizeChanged+=(s,e)=>input.Dispatcher.BeginInvoke(new Action(AlignSearchPlaceholder));input.GotKeyboardFocus+=(s,e)=>{if(input.Text.Length==0)input.CaretIndex=0;input.Dispatcher.BeginInvoke(new Action(AlignSearchPlaceholder));};input.SelectionChanged+=(s,e)=>{if(input.Text.Length==0&&input.CaretIndex!=0)input.CaretIndex=0;};searchSuggestionRows=new StackPanel();var body=new Border{CornerRadius=new CornerRadius(12),Padding=new Thickness(6),BorderThickness=new Thickness(1),Child=searchSuggestionRows};body.SetResourceReference(Border.BackgroundProperty,"Surface");body.SetResourceReference(Border.BorderBrushProperty,"Line");body.Resources.MergedDictionaries.Add(window.Resources);searchSuggestionsPopup=new Popup{PlacementTarget=input,Placement=PlacementMode.Bottom,StaysOpen=true,AllowsTransparency=true,PopupAnimation=PopupAnimation.Fade,Child=body};input.TextChanged+=(s,e)=>RequestSearchSuggestions(input.Text);input.GotKeyboardFocus+=(s,e)=>RequestSearchSuggestions(input.Text);input.PreviewMouseLeftButtonDown+=(s,e)=>{if(input.IsKeyboardFocusWithin&&!searchSuggestionsPopup.IsOpen)RequestSearchSuggestions(input.Text);};input.PreviewKeyDown+=(s,e)=>{if(!searchSuggestionsPopup.IsOpen)return;if(e.Key==Key.Escape){HideSearchSuggestions();e.Handled=true;}else if(e.Key==Key.Down){MoveSuggestion(1);e.Handled=true;}else if(e.Key==Key.Up){MoveSuggestion(-1);e.Handled=true;}else if(e.Key==Key.Enter&&searchSuggestionIndex>=0&&searchSuggestionIndex<searchSuggestionItems.Count){ChooseSearchSuggestion(searchSuggestionItems[searchSuggestionIndex]);e.Handled=true;}};input.LostKeyboardFocus+=(s,e)=>window.Dispatcher.BeginInvoke(new Action(()=>{if(searchSuggestionsPopup!=null&&!searchSuggestionsPopup.IsMouseOver&&!input.IsKeyboardFocusWithin)searchSuggestionsPopup.IsOpen=false;}),System.Windows.Threading.DispatcherPriority.Background);window.PreviewMouseDown+=(s,e)=>{if(searchSuggestionsPopup!=null&&searchSuggestionsPopup.IsOpen&&!searchSuggestionsPopup.IsMouseOver&&!input.IsMouseOver)searchSuggestionsPopup.IsOpen=false;};window.Deactivated+=(s,e)=>HideSearchSuggestions();window.StateChanged+=(s,e)=>{if(window.WindowState==WindowState.Minimized)HideSearchSuggestions();};window.IsVisibleChanged+=(s,e)=>{if(!window.IsVisible)HideSearchSuggestions();};window.Closing+=(s,e)=>HideSearchSuggestions();}
  async void RequestSearchSuggestions(string raw){if(!CanShowSearchSuggestions()){HideSearchSuggestions();return;}int revision=++suggestionRevision;if(suggestionRequest!=null){suggestionRequest.Cancel();suggestionRequest.Dispose();}suggestionRequest=new CancellationTokenSource();var cancel=suggestionRequest.Token;string query=(raw??"").Trim();RenderSearchSuggestions(query,new List<string>());if(query.Length>=2){try{await Task.Delay(280,cancel);string url="https://suggestqueries.google.com/complete/search?client=firefox&ds=yt&q="+Uri.EscapeDataString(query);string response;using(var result=await suggestionHttp.GetAsync(url,HttpCompletionOption.ResponseContentRead,cancel)){result.EnsureSuccessStatusCode();response=await result.Content.ReadAsStringAsync();}cancel.ThrowIfCancellationRequested();var root=new JavaScriptSerializer().DeserializeObject(response) as object[];var values=root!=null&&root.Length>1?root[1] as object[]:null;var remote=values==null?new List<string>():values.Select(Convert.ToString).Where(x=>!String.IsNullOrWhiteSpace(x)).Distinct(StringComparer.CurrentCultureIgnoreCase).Take(8).ToList();if(revision!=suggestionRevision||!String.Equals(query,(E<TextBox>("Search").Text??"").Trim(),StringComparison.CurrentCultureIgnoreCase))return;RenderSearchSuggestions(query,remote);}catch(OperationCanceledException){}catch{if(revision==suggestionRevision)RenderSearchSuggestions(query,new List<string>());}return;}RenderSearchSuggestions(query,new List<string>());}
  void RenderSearchSuggestions(string query,List<string> suggestions){
   if(searchSuggestionRows==null)return;
   if(!CanShowSearchSuggestions()){HideSearchSuggestions();return;}
   BuildLocalSearchSuggestions(query,suggestions);
   searchSuggestionsPopup.Width=Math.Max(260,E<TextBox>("Search").ActualWidth);
   searchSuggestionsPopup.IsOpen=searchSuggestionItems.Count>0;
  }

  void BuildLocalSearchSuggestions(string query,List<string> suggestions){
   searchSuggestionRows.Children.Clear();
   searchSuggestionButtons.Clear();
   searchSuggestionItems.Clear();
   searchSuggestionIndex=-1;
   var history=prefs.SearchHistory;
   var recent=(history??new List<string>()).Where(value=>!String.IsNullOrWhiteSpace(value)&&
    value.IndexOf(query,StringComparison.CurrentCultureIgnoreCase)>=0).Take(8).ToList();
   if(recent.Count>0){
    var header=new DockPanel{LastChildFill=false,Margin=new Thickness(10,4,8,2)};
    var label=new TextBlock{Text=OwnVideoText("Pesquisas recentes","Recent searches","Búsquedas recientes"),
     FontSize=12,FontWeight=FontWeights.SemiBold,VerticalAlignment=VerticalAlignment.Center};
    label.SetResourceReference(TextBlock.ForegroundProperty,"Muted");
    DockPanel.SetDock(label,Dock.Left);
    header.Children.Add(label);
    string clearLabel=OwnVideoText("Limpar tudo","Clear all","Borrar todo");
    var clear=new Button{Content=clearLabel,Padding=new Thickness(6,2,6,2),Background=Brushes.Transparent,
     BorderThickness=new Thickness(0),FontSize=12,Cursor=Cursors.Hand,Focusable=false};
    clear.SetResourceReference(Control.ForegroundProperty,"Muted");
    DockPanel.SetDock(clear,Dock.Right);
    header.Children.Add(clear);
    clear.Click+=(s,e)=>{history.Clear();Persist();RenderSearchSuggestions(query,suggestions);};
    searchSuggestionRows.Children.Add(header);
    foreach(string value in recent)AddLocalSearchRow(value,true,query,suggestions);
   }
   foreach(string value in (suggestions??new List<string>()).Where(value=>!recent.Contains(value,StringComparer.CurrentCultureIgnoreCase)))
    AddLocalSearchRow(value,false,query,suggestions);
  }

  void AddLocalSearchRow(string value,bool recent,string query,List<string> suggestions){
   var content=new DockPanel{LastChildFill=true};
   var icon=new TextBlock{Text=recent?"\uE889":"\uE8B6",FontFamily=Navigation.Icons,FontSize=18,
    Margin=new Thickness(0,0,10,0),VerticalAlignment=VerticalAlignment.Center};
   icon.SetResourceReference(TextBlock.ForegroundProperty,"Muted");
   DockPanel.SetDock(icon,Dock.Left);
   content.Children.Add(icon);
   content.Children.Add(new TextBlock{Text=value,VerticalAlignment=VerticalAlignment.Center,TextTrimming=TextTrimming.CharacterEllipsis});
   var choose=new Button{Content=content,HorizontalContentAlignment=HorizontalAlignment.Stretch,
    Padding=recent?new Thickness(10,8,8,8):new Thickness(12,9,12,9),Background=Brushes.Transparent,
    BorderThickness=new Thickness(0),Cursor=Cursors.Hand,Focusable=false};
   choose.SetResourceReference(Control.ForegroundProperty,"Fg");
   System.Windows.Automation.AutomationProperties.SetName(choose,value);
   choose.Click+=(s,e)=>ChooseSearchSuggestion(value);
   if(recent){
    var row=new Grid();
    row.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(1,GridUnitType.Star)});
    row.ColumnDefinitions.Add(new ColumnDefinition{Width=GridLength.Auto});
    row.Children.Add(choose);
    var remove=new Button{Content="×",ToolTip=OwnVideoText("Remover pesquisa","Remove search","Eliminar búsqueda"),
     Padding=new Thickness(10,4,10,4),Background=Brushes.Transparent,BorderThickness=new Thickness(0),
     FontSize=17,Cursor=Cursors.Hand,Focusable=false};
    remove.SetResourceReference(Control.ForegroundProperty,"Muted");
    Grid.SetColumn(remove,1);
    row.Children.Add(remove);
    remove.Click+=(s,e)=>{
     prefs.SearchHistory.RemoveAll(item=>String.Equals(item,value,StringComparison.CurrentCultureIgnoreCase));
     Persist();
     RenderSearchSuggestions(query,suggestions);
    };
    searchSuggestionRows.Children.Add(row);
   }else searchSuggestionRows.Children.Add(choose);
   searchSuggestionItems.Add(value);
   searchSuggestionButtons.Add(choose);
  }

  bool CanShowSearchSuggestions(){var input=E<TextBox>("Search");return window!=null&&window.IsActive&&window.IsVisible&&window.WindowState!=WindowState.Minimized&&input!=null&&input.IsVisible&&(input.IsKeyboardFocusWithin||searchSuggestionsPopup!=null&&(searchSuggestionsPopup.IsKeyboardFocusWithin||searchSuggestionsPopup.IsMouseOver));}
  void MoveSuggestion(int offset){if(searchSuggestionItems.Count==0)return;searchSuggestionIndex=Math.Max(0,Math.Min(searchSuggestionItems.Count-1,searchSuggestionIndex+offset));for(int i=0;i<searchSuggestionButtons.Count;i++)searchSuggestionButtons[i].SetResourceReference(Control.BackgroundProperty,i==searchSuggestionIndex?"Hover":"Surface");}
  void HideSearchSuggestions(){suggestionRevision++;if(suggestionRequest!=null){suggestionRequest.Cancel();suggestionRequest.Dispose();suggestionRequest=null;}if(searchSuggestionsPopup!=null)searchSuggestionsPopup.IsOpen=false;}
  void ChooseSearchSuggestion(string value){HideSearchSuggestions();var input=E<TextBox>("Search");input.Text=value;input.CaretIndex=input.Text.Length;Submit();}
 }
}
