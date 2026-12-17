using System;
using System.IO;
using System.Windows;

namespace YouTubeClient {
 public static class FeatureTests {
  public static void Run(Action<string,bool> check,Window window){
   check("video filter protocol",new SearchFilters{Type=1}.Encode()=="EgIQAQ==");check("Shorts filter protocol",new SearchFilters{Type=9}.Encode()=="EgIQCQ==");check("channel filter protocol",new SearchFilters{Type=2}.Encode()=="EgIQAg==");check("playlist filter protocol",new SearchFilters{Type=3}.Encode()=="EgIQAw==");check("today filter protocol",new SearchFilters{UploadDate=2}.Encode()=="EgIIAg==");check("3 to 20 minutes protocol",new SearchFilters{Duration=5}.Encode()=="EgIYBQ==");check("popularity protocol",new SearchFilters{Priority=3}.Encode()=="CAM=");var hdr=new SearchFilters();hdr.Features.Add(25);check("HDR filter protocol",hdr.Encode()=="EgPIAQE=");check("search query escaped",SearchFilters.Url("a&sp=bad",new SearchFilters()).Contains("a%26sp%3Dbad"));bool rejected=false;try{new SearchFilters{Type=1000}.Encode();}catch(ArgumentException){rejected=true;}check("invalid filter rejected",rejected);
   check("share start time",ShareLinks.Seconds("1:02:03")==3723);check("share short link",ShareLinks.Link("aqz-KE-bpKQ",83)=="https://youtu.be/aqz-KE-bpKQ?t=83");check("embed start time",ShareLinks.Embed("aqz-KE-bpKQ",83).Contains("?start=83"));check("share escaping",ShareLinks.Destination("E-mail","https://youtu.be/aqz-KE-bpKQ?t=83","a&b").Contains("a%26b"));check("account action controls",window.FindName("LikeButton")!=null&&window.FindName("PostCommentButton")!=null&&window.FindName("ChannelSubscribeButton")!=null);
   Navigation.Build(window);check("all sidebar actions registered",window.FindName("PodcastsButton")!=null&&window.FindName("HelpButton")!=null&&window.FindName("ReportsButton")!=null&&window.FindName("MusicAppButton")!=null&&window.FindName("MyVideosButton")!=null);check("official icon font bundled",File.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Fonts","MaterialIcons-Regular.ttf")));var panel=new FilterPanel(window,f=>{});check("filters panel wired",window.FindName("ApplyFilters")==null&&window.FindName("FilterToggle")!=null);check("no user JSON import",window.FindName("CredentialsButton")==null&&window.FindName("GoogleLoginSettingsButton")!=null);panel.Set(new SearchFilters{Type=2});
  }
 }
}
