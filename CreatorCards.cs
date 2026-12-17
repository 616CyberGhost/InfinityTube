using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
namespace YouTubeClient {
 public sealed class CreatorVideoLink {
  public string VideoId,Title;public double Start,End,Left,Top,Width;public bool Endscreen;
  public static List<CreatorVideoLink> Parse(Dictionary<string,object> root){
   var result=new List<CreatorVideoLink>();object raw;
   if(root==null||!root.TryGetValue("infinity_creator_links",out raw)||!(raw is object[]))return result;
   foreach(var value in (object[])raw){var map=value as Dictionary<string,object>;if(map==null)continue;
    object id,title,endScreen;map.TryGetValue("videoId",out id);map.TryGetValue("title",out title);map.TryGetValue("endscreen",out endScreen);
    var item=new CreatorVideoLink{VideoId=Convert.ToString(id),Title=Convert.ToString(title),Start=Number(map,"start"),End=Number(map,"end"),Left=Number(map,"left"),Top=Number(map,"top"),Width=Number(map,"width"),Endscreen=endScreen is bool&&(bool)endScreen};
    if(!NativeBackend.IsVideoId(item.VideoId)||item.End<=item.Start||item.Start<0||result.Any(x=>x.VideoId==item.VideoId&&x.Start==item.Start))continue;
    item.Width=Math.Max(.12,Math.Min(.45,item.Width));item.Left=Math.Max(0,Math.Min(1-item.Width,item.Left));item.Top=Math.Max(0,Math.Min(.75,item.Top));result.Add(item);if(result.Count==32)break;
   }return result;
  }
  static double Number(Dictionary<string,object> map,string key){object raw;double value;return map.TryGetValue(key,out raw)&&Double.TryParse(Convert.ToString(raw,CultureInfo.InvariantCulture),NumberStyles.Float,CultureInfo.InvariantCulture,out value)&&!Double.IsNaN(value)&&!Double.IsInfinity(value)?value:0;}
 }
 public partial class Shell {
  Canvas creatorCards;NativeStream creatorCardsStream;readonly Dictionary<CreatorVideoLink,Button> creatorCardButtons=new Dictionary<CreatorVideoLink,Button>();
  void UpdateCreatorCards(){
   if(creatorCards==null||player==null)return;
   if(creatorCardsStream!=lastStream){creatorCardsStream=lastStream;creatorCards.Children.Clear();creatorCardButtons.Clear();
    if(lastStream!=null&&lastStream.CreatorLinks!=null)foreach(var item in lastStream.CreatorLinks){var link=item;var body=new StackPanel();
     if(link.Endscreen){var image=new Image{Stretch=Stretch.Uniform};ImageAssets.SetUrl(image,"https://i.ytimg.com/vi/"+link.VideoId+"/mqdefault.jpg");body.Children.Add(image);}
     body.Children.Add(new TextBlock{Text=String.IsNullOrWhiteSpace(link.Title)?"▶":link.Title,TextWrapping=TextWrapping.Wrap,TextTrimming=TextTrimming.CharacterEllipsis,MaxHeight=42,Margin=new Thickness(5),Foreground=Brushes.White});
     var button=new Button{Content=body,ToolTip=link.Title,Padding=new Thickness(3),Background=new SolidColorBrush(Color.FromArgb(225,24,24,24)),Foreground=Brushes.White,Visibility=Visibility.Collapsed};
     button.Click+=(s,e)=>Open(new NativeVideo{Id=link.VideoId,Title=link.Title,Kind="video"});creatorCardButtons.Add(link,button);creatorCards.Children.Add(button);
    }
   }
   double width=creatorCards.ActualWidth,height=creatorCards.ActualHeight,at=player.PositionSeconds;
   foreach(var entry in creatorCardButtons){var link=entry.Key;var button=entry.Value;bool visible=!pipActive&&at>=link.Start&&at<link.End;button.Visibility=visible?Visibility.Visible:Visibility.Collapsed;if(!visible)continue;button.Width=Math.Max(40,width*link.Width);button.MaxHeight=Math.Max(30,height*.45);Canvas.SetLeft(button,width*link.Left);Canvas.SetTop(button,Math.Min(height*link.Top,Math.Max(0,height-button.MaxHeight-95)));}
  }
  bool CreatorCardsVisible(){return creatorCardButtons.Values.Any(b=>b.Visibility==Visibility.Visible);}
 }
}
