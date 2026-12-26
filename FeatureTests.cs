using System;
using System.IO;
using System.Windows;

namespace YouTubeClient {
 public static class FeatureTests {
  // Synthetic, unexpired grants in an isolated Windows profile folder. No sign-in or network traffic.
  static void CheckSavedGrant(Action<string,bool> check,string scopes,string testName){
   string folder=Path.Combine(Path.GetTempPath(),"InfinityTube-Grant-"+Guid.NewGuid().ToString("N"));
   Directory.CreateDirectory(folder);
   string file=Path.Combine(folder,"account-session.bin");
   try {
    var sample=new AccountSession {ClientId="test.invalid",ChannelId="demo",AccessToken="fixture",
     Scopes=scopes,ExpiresUtc=DateTime.UtcNow.AddHours(1)};
    var json=new System.Web.Script.Serialization.JavaScriptSerializer().Serialize(sample);
    var bytes=System.Security.Cryptography.ProtectedData.Protect(System.Text.Encoding.UTF8.GetBytes(json),null,
     System.Security.Cryptography.DataProtectionScope.CurrentUser);
    File.WriteAllBytes(file,bytes);
    using(var service=new AccountService(folder)){
     check(testName,service.HasSession && !service.RequiresReauthorization &&
      service.GetPlaybackAccessTokenAsync().GetAwaiter().GetResult()=="fixture" &&
      Convert.ToBase64String(bytes)==Convert.ToBase64String(File.ReadAllBytes(file)));
    }
   } finally {
    File.Delete(file);
    Directory.Delete(folder);
   }
  }
  public static void Run(Action<string,bool> check,Window window){
   check("Upload description UTF-8 boundary",AccountService.ValidDescription(new string('á',2500))&&!AccountService.ValidDescription(new string('á',2500)+"x"));
   check("Upload description emoji",AccountService.ValidDescription(new string('a',4996)+"🎬")&&!AccountService.ValidDescription(new string('a',4997)+"🎬"));
   for(int lang=0;lang<3;lang++)check("Upload notice "+lang,ProjectNotice.UploadNotice(lang,false).Inlines.Count==3);
   string notice=Path.GetTempFileName();
   try{
    string before=ProjectNotice.Revision("p","t");
    check("No implicit agreement",!ProjectNotice.Accepted(notice,before));
    File.WriteAllText(notice,before);
    check("Current notice acknowledged",ProjectNotice.Accepted(notice,before));
    check("Changed documents require new agreement",!ProjectNotice.Accepted(notice,ProjectNotice.Revision("P","t"))&&!ProjectNotice.Accepted(notice,ProjectNotice.Revision("p","T")));
   }finally{File.Delete(notice);}

   CheckSavedGrant(check,AccountService.DesktopScopes,"new desktop grant reloads without a new login");
   CheckSavedGrant(check,AccountService.DesktopScopes+" https://www.googleapis.com/auth/youtube.readonly https://www.googleapis.com/auth/youtube.upload","previous desktop grant preserved");
   CheckSavedGrant(check,"https://www.googleapis.com/auth/youtube.readonly http://gdata.youtube.com","previous legacy grant preserved");
   check("desktop consent includes the account and comment permissions",
    AccountService.DesktopScopes=="https://www.googleapis.com/auth/youtube https://www.googleapis.com/auth/youtube.force-ssl");
   check("video filter protocol",new SearchFilters{Type=1}.Encode()=="EgIQAQ==");check("Shorts filter protocol",new SearchFilters{Type=9}.Encode()=="EgIQCQ==");check("channel filter protocol",new SearchFilters{Type=2}.Encode()=="EgIQAg==");check("playlist filter protocol",new SearchFilters{Type=3}.Encode()=="EgIQAw==");check("today filter protocol",new SearchFilters{UploadDate=2}.Encode()=="EgIIAg==");check("3 to 20 minutes protocol",new SearchFilters{Duration=5}.Encode()=="EgIYBQ==");check("popularity protocol",new SearchFilters{Priority=3}.Encode()=="CAM=");var hdr=new SearchFilters();hdr.Features.Add(25);check("HDR filter protocol",hdr.Encode()=="EgPIAQE=");check("search query escaped",SearchFilters.Url("a&sp=bad",new SearchFilters()).Contains("a%26sp%3Dbad"));bool rejected=false;try{new SearchFilters{Type=1000}.Encode();}catch(ArgumentException){rejected=true;}check("invalid filter rejected",rejected);
   check("share start time",ShareLinks.Seconds("1:02:03")==3723);check("share short link",ShareLinks.Link("aqz-KE-bpKQ",83)=="https://youtu.be/aqz-KE-bpKQ?t=83");check("embed start time",ShareLinks.Embed("aqz-KE-bpKQ",83).Contains("?start=83"));check("share escaping",ShareLinks.Destination("E-mail","https://youtu.be/aqz-KE-bpKQ?t=83","a&b").Contains("a%26b"));check("account action controls",window.FindName("LikeButton")!=null&&window.FindName("PostCommentButton")!=null&&window.FindName("ChannelSubscribeButton")!=null);
   Navigation.Build(window);check("all sidebar actions registered",window.FindName("PodcastsButton")!=null&&window.FindName("HelpButton")!=null&&window.FindName("ReportsButton")!=null&&window.FindName("MusicAppButton")!=null&&window.FindName("MyVideosButton")!=null);check("official icon font bundled",File.Exists(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Fonts","MaterialIcons-Regular.ttf")));var panel=new FilterPanel(window,f=>{});check("filters panel wired",window.FindName("ApplyFilters")==null&&window.FindName("FilterToggle")!=null);check("no user JSON import",window.FindName("CredentialsButton")==null&&window.FindName("GoogleLoginSettingsButton")!=null);panel.Set(new SearchFilters{Type=2});
  }
 }
}
