using System;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Security.Cryptography;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Documents;

namespace YouTubeClient {
 internal static class ProjectNotice {
  const string TermsUrl="https://www.youtube.com/t/terms";
  const string PolicyUrl="https://policies.google.com/privacy";
  static string Document(string name) {
   string doc=File.ReadAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,name),Encoding.UTF8);
   if(String.IsNullOrWhiteSpace(doc))throw new InvalidDataException(name);
   return doc.Replace("\r\n","\n");
  }
  internal static string Revision(string policy,string terms){
   using(var hash=SHA256.Create())
    return Convert.ToBase64String(hash.ComputeHash(Encoding.UTF8.GetBytes(policy+"\0"+terms)));
  }
  internal static bool Accepted(string path,string revision){
   try{return File.Exists(path)&&File.ReadAllText(path)==revision;}
   catch(IOException){return false;}catch(UnauthorizedAccessException){return false;}
  }
  static string Label(int lang,string pt,string en,string es){return lang==1?en:lang==2?es:pt;}
  static Hyperlink Link(string label,string url,Brush color){
   var link=new Hyperlink(new Run(label)){Foreground=color,ToolTip=url};
   link.Click+=(s,e)=>{
    try{System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(url){UseShellExecute=true});}
    catch(System.ComponentModel.Win32Exception){MessageBox.Show(url,"InfinityTube");}
   };
   return link;
  }
  static FlowDocument ReadDocument(string source,Brush ink,Brush accent){
   var document=new FlowDocument{FontFamily=new FontFamily("Segoe UI"),FontSize=15,Foreground=ink,PagePadding=new Thickness(10),ColumnWidth=Double.PositiveInfinity};
   foreach(string raw in source.Split('\n')){
    var line=raw.Trim();
    if(line.Length==0||line.StartsWith("| ---"))continue;
    bool heading=line.StartsWith("#");
    bool row=line.StartsWith("|");
    line=line.TrimStart('#').Trim().Replace("**","").Replace("`","");
    if(row)line=line.Trim('|').Trim().Replace(" | ","  ·  ");
    if(line.StartsWith("- "))line="•  "+line.Substring(2);
    var p=new Paragraph{Margin=new Thickness(0,heading?9:0,0,12),FontSize=heading?19:15,FontWeight=heading?FontWeights.SemiBold:FontWeights.Normal};
    int offset=0;
    foreach(Match item in Regex.Matches(line,@"\[([^\]]+)\]\(([^)]+)\)")){
     p.Inlines.Add(new Run(line.Substring(offset,item.Index-offset)));
     string label=item.Groups[1].Value,url=item.Groups[2].Value;
     if(url=="LICENSE.txt"||url=="THIRD-PARTY.md"||url=="TERMS.md"||url=="PRIVACY.md")
      url="https://github.com/616CyberGhost/InfinityTube/blob/main/"+url;
     Uri uri;
     if(Uri.TryCreate(url,UriKind.Absolute,out uri)&&uri.Scheme==Uri.UriSchemeHttps&&uri.UserInfo.Length==0)
      p.Inlines.Add(Link(label,url,accent));
     else p.Inlines.Add(new Run(label));
     offset=item.Index+item.Length;
    }
    p.Inlines.Add(new Run(line.Substring(offset)));
    document.Blocks.Add(p);
   }
   return document;
  }
  internal static TextBlock UploadNotice(int lang,bool light){
   var text=new TextBlock{TextWrapping=TextWrapping.Wrap,FontSize=13,Margin=new Thickness(0,9,0,0),
    Foreground=light?Brushes.Black:Brushes.White};
   text.Inlines.Add(Label(lang,
    "Ao clicar em “Enviar vídeo”, você confirma que o conteúdo respeita os ",
    "By selecting “Upload video”, you confirm that your content complies with the ",
    "Al pulsar «Subir video», confirmas que el contenido cumple los "));
   text.Inlines.Add(Link(Label(lang,"Termos de Serviço do YouTube","YouTube Terms of Service","Términos del Servicio de YouTube"),TermsUrl,light?Brushes.Indigo:Brushes.Plum));
   text.Inlines.Add(Label(lang,
    ", incluindo as Diretrizes da Comunidade. Respeite os direitos autorais e a privacidade de terceiros.",
    ", including the Community Guidelines. Respect other people's copyright and privacy.",
    ", incluidas las Normas de la Comunidad. Respeta los derechos de autor y la privacidad de otras personas."));
   return text;
  }
  internal static bool Open(Window owner,Preferences prefs,int tab){
   bool first=owner==null;
   string policy=Document("PRIVACY.md"),terms=Document("TERMS.md");
   string path=Path.Combine(Storage.Folder,"notice-revision.txt"),revision=Revision(policy,terms);
   if(first&&Accepted(path,revision))return true;
   var dialog=Create(owner,prefs,tab,policy,terms);
   if(dialog.ShowDialog()!=true||!first)return false;
   try{Directory.CreateDirectory(Storage.Folder);File.WriteAllText(path,revision);}
   catch(IOException){}catch(UnauthorizedAccessException){}
   return true;
  }
  internal static Window Create(Window owner,Preferences prefs,int tab,string policy,string terms){
   bool first=owner==null;
   Func<string,string,string,string> t=(pt,en,es)=>Label(prefs.InterfaceLanguage,pt,en,es);
   var ink=prefs.Light?Brushes.Black:Brushes.White;
   var paper=new SolidColorBrush(prefs.Light?Color.FromRgb(248,248,250):Color.FromRgb(31,31,34));
   var panel=new DockPanel{Margin=new Thickness(22)};
   var dialog=new Window{Title="InfinityTube",MinWidth=390,MinHeight=400,Width=Math.Min(740,SystemParameters.WorkArea.Width),
    Height=Math.Min(650,SystemParameters.WorkArea.Height),Background=paper,Foreground=ink,
    WindowStartupLocation=first?WindowStartupLocation.CenterScreen:WindowStartupLocation.CenterOwner,Content=panel};
   if(!first)dialog.Owner=owner;
   Action<UIElement,Dock> add=(child,side)=>{DockPanel.SetDock(child,side);panel.Children.Add(child);};
   add(new TextBlock{Text="InfinityTube",FontSize=24,FontWeight=FontWeights.Bold,Margin=new Thickness(0,0,0,12)},Dock.Top);
   var links=new TextBlock{TextWrapping=TextWrapping.Wrap,Margin=new Thickness(0,0,0,14)};
   var accent=prefs.Light?Brushes.Indigo:Brushes.Plum;
   links.Inlines.Add(Link(t("Termos do YouTube","YouTube Terms","Términos de YouTube"),TermsUrl,accent));
   links.Inlines.Add("     ");
   links.Inlines.Add(Link(t("Privacidade do Google","Google Privacy Policy","Privacidad de Google"),PolicyUrl,accent));
   add(links,Dock.Top);
   var actions=new WrapPanel{HorizontalAlignment=HorizontalAlignment.Right,Margin=new Thickness(0,15,0,0)};
   add(actions,Dock.Bottom);
   actions.Children.Add(new Button{Content=first?t("Sair","Exit","Salir"):t("Fechar","Close","Cerrar"),IsCancel=true,Padding=new Thickness(18,7,18,7)});
   if(first){
    var accept=new Button{Content=t("Aceitar e continuar","Agree and continue","Aceptar y continuar"),Padding=new Thickness(18,7,18,7),
     Margin=new Thickness(12,0,0,0),Foreground=Brushes.DimGray,Background=new SolidColorBrush(Color.FromRgb(112,50,206)),IsEnabled=false};
    actions.Children.Add(accept);
    var consent=new CheckBox{Foreground=ink,Margin=new Thickness(0,14,0,0),Content=new TextBlock{TextWrapping=TextWrapping.Wrap,
     Text=t("Concordo com a política de privacidade e os termos do InfinityTube e com os termos do YouTube.",
     "I agree to the InfinityTube privacy policy and terms and the YouTube Terms of Service. Project documents are in Portuguese.",
     "Acepto la política de privacidad y las condiciones de InfinityTube y los términos de YouTube. Los documentos están en portugués.")}};
    add(consent,Dock.Bottom);
    consent.Checked+=(s,e)=>{accept.IsEnabled=true;accept.Foreground=Brushes.White;};
    consent.Unchecked+=(s,e)=>{accept.IsEnabled=false;accept.Foreground=Brushes.DimGray;};
    accept.Click+=(s,e)=>{if(consent.IsChecked==true)dialog.DialogResult=true;};
   }
   var tabs=new TabControl{Background=paper,Padding=new Thickness(8)};
   string[] texts={policy,terms};
   for(int i=0;i<2;i++){
    var reader=new FlowDocumentScrollViewer{Document=ReadDocument(texts[i],ink,accent),IsToolBarVisible=false,
     Background=paper,Foreground=ink,VerticalScrollBarVisibility=ScrollBarVisibility.Auto};
    tabs.Items.Add(new TabItem{Header=i==0?t("Privacidade","Privacy","Privacidad"):t("Termos","Terms","Términos"),Padding=new Thickness(16,7,16,7),Content=reader});
   }
   tabs.SelectedIndex=tab;
   panel.Children.Add(tabs);
   return dialog;
  }
 }
}
