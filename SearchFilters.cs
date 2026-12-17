using System;
using System.Collections.Generic;
using System.Linq;

namespace YouTubeClient {
 public sealed class SearchFilters {public static string Language="pt",Region="BR";
  // Values observed in the public desktop YouTube search menu on 2026-10-21.
  public int Type {get;set;} // 0 all, 1 videos, 9 Shorts, 2 channels, 3 playlists, 4 movies
  public int UploadDate {get;set;} // 0 any, 2 today, 3 week, 4 month, 5 year
  public int Duration {get;set;} // 0 any, 4 under3, 5 3to20, 2 over20
  public int Priority {get;set;} // 0 relevance, 3 popularity
  public List<int> Features {get;set;}
  public SearchFilters(){Features=new List<int>();}
  public SearchFilters Copy(){return new SearchFilters{Type=Type,UploadDate=UploadDate,Duration=Duration,Priority=Priority,Features=new List<int>(Features??new List<int>())};}
  public bool Active {get{return Type!=0||UploadDate!=0||Duration!=0||Priority!=0||(Features!=null&&Features.Count>0);}}
  public bool MatchesUploadDate(NativeVideo video,DateTime now){
   if(UploadDate==0)return true;
   if(video==null||!video.ShowRatings)return false;
   DateTime published=CardStatistics.Parse(video.Published);
   if(published==DateTime.MinValue)return false;
   DateTime cutoff=UploadDate==2?now.AddDays(-1):UploadDate==3?now.AddDays(-7):UploadDate==4?now.AddMonths(-1):now.AddYears(-1);
   return published>=cutoff&&published<=now.AddMinutes(5);
  }
  public bool MatchesDuration(NativeVideo video){if(Duration==0)return true;if(video==null||!video.ShowRatings||video.DurationSeconds<=0)return false;double seconds=video.DurationSeconds;return Duration==4?seconds<180:Duration==5?seconds>=180&&seconds<=1200:seconds>1200;}
 public string Encode(){
   if(!new[]{0,1,9,2,3,4}.Contains(Type)||!new[]{0,2,3,4,5}.Contains(UploadDate)||!new[]{0,4,5,2}.Contains(Duration)||!new[]{0,3}.Contains(Priority))throw new ArgumentException("Filtro de pesquisa inválido.");
   var outer=new List<byte>();if(Priority!=0)Field(outer,1,Priority);var inner=new List<byte>();if(UploadDate!=0)Field(inner,1,UploadDate);if(Type!=0)Field(inner,2,Type);if(Duration!=0)Field(inner,3,Duration);
   foreach(int feature in (Features??new List<int>()).Distinct().OrderBy(n=>n)){if(!new[]{4,5,6,7,8,9,14,15,23,25,26}.Contains(feature))throw new ArgumentException("Característica de pesquisa inválida.");Field(inner,feature,1);}
   if(inner.Count>0){outer.Add(0x12);Varint(outer,inner.Count);outer.AddRange(inner);}return Convert.ToBase64String(outer.ToArray());
  }
  static void Field(List<byte> bytes,int field,int value){Varint(bytes,field*8);Varint(bytes,value);}
  static void Varint(List<byte> bytes,int value){uint number=(uint)value;while(number>127){bytes.Add((byte)((number&127)|128));number>>=7;}bytes.Add((byte)number);}
  public static string Url(string query,SearchFilters filters){string url="https://www.youtube.com/results?search_query="+Uri.EscapeDataString(query??"")+"&hl="+Language+"&gl="+Region;string parameters=(filters??new SearchFilters()).Encode();return parameters.Length==0?url:url+"&sp="+Uri.EscapeDataString(parameters);}
  public string Summary(){var labels=new List<string>();if(Type!=0)labels.Add(Type==1?"Vídeos":Type==9?"Shorts":Type==2?"Canais":Type==3?"Playlists":"Filmes");if(UploadDate!=0)labels.Add(UploadDate==2?"Hoje":UploadDate==3?"Esta semana":UploadDate==4?"Este mês":"Este ano");if(Duration!=0)labels.Add(Duration==4?"Menos de 3 minutos":Duration==5?"De 3 a 20 minutos":"Mais de 20 minutos");var names=new Dictionary<int,string>{{8,"Ao vivo"},{14,"4K"},{4,"HD"},{5,"Legendas/CC"},{6,"Creative Commons"},{15,"360°"},{26,"VR180"},{7,"3D"},{25,"HDR"},{23,"Local"},{9,"Comprado"}};foreach(int value in Features??new List<int>())if(names.ContainsKey(value))labels.Add(names[value]);if(Priority==3)labels.Add("Popularidade");return labels.Count==0?"Todos os resultados":String.Join(" • ",labels);}
 }
}
