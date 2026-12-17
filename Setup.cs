using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;

namespace YouTubeSetup {
 static class Engine {
  public static readonly string Destination=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Programs","InfinityTube");
  const string RegistryPath=@"Software\Microsoft\Windows\CurrentVersion\Uninstall\YouTubePersonal";
  public static string SafePath(string root,string name){string prefix=Path.GetFullPath(root).TrimEnd(Path.DirectorySeparatorChar)+Path.DirectorySeparatorChar;string path=Path.GetFullPath(Path.Combine(root,name));if(!path.StartsWith(prefix,StringComparison.OrdinalIgnoreCase))throw new IOException("Entrada inválida no pacote.");return path;}
  public static List<string> Extract(string root){Directory.CreateDirectory(root);var names=new List<string>();using(var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("payload.zip")){if(stream==null)throw new IOException("Pacote de instalação não encontrado.");using(var zip=new ZipArchive(stream,ZipArchiveMode.Read)){foreach(var entry in zip.Entries){if(String.IsNullOrEmpty(entry.Name))continue;string path=SafePath(root,entry.FullName);Directory.CreateDirectory(Path.GetDirectoryName(path));using(var input=entry.Open())using(var output=File.Create(path))input.CopyTo(output);names.Add(entry.FullName);}}}return names;}
  public static bool Running(){return Process.GetProcessesByName("InfinityTube").Any(p=>{try{return String.Equals(Path.GetDirectoryName(p.MainModule.FileName),Destination,StringComparison.OrdinalIgnoreCase);}catch{return true;}});}
  static string StartMenu {get{return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Programs),"InfinityTube");}}
  static void Shortcut(string folder){Directory.CreateDirectory(folder);Type type=Type.GetTypeFromProgID("WScript.Shell");object shell=Activator.CreateInstance(type);object link=type.InvokeMember("CreateShortcut",BindingFlags.InvokeMethod,null,shell,new object[]{Path.Combine(folder,"InfinityTube.lnk")});Type dispatch=link.GetType();dispatch.InvokeMember("TargetPath",BindingFlags.SetProperty,null,link,new object[]{Path.Combine(Destination,"InfinityTube.exe")});dispatch.InvokeMember("WorkingDirectory",BindingFlags.SetProperty,null,link,new object[]{Destination});dispatch.InvokeMember("IconLocation",BindingFlags.SetProperty,null,link,new object[]{Path.Combine(Destination,"InfinityTube.ico")});dispatch.InvokeMember("Save",BindingFlags.InvokeMethod,null,link,null);Marshal.FinalReleaseComObject(link);Marshal.FinalReleaseComObject(shell);}
  static string InstalledVersion(){string exe=Path.Combine(Destination,"InfinityTube.exe");string raw=FileVersionInfo.GetVersionInfo(exe).ProductVersion;Version parsed;if(String.IsNullOrWhiteSpace(raw)||!Version.TryParse(raw,out parsed)||parsed.Major<0||parsed.Minor<0||parsed.Build<0)throw new IOException("Não foi possível ler a versão do InfinityTube instalado.");return parsed.ToString(3);}
  public static int UpdateInstalled(string processId,string version){
   int id;
   Version expected;
   if(!int.TryParse(processId,out id)||id<=0||!Version.TryParse(version,out expected)||expected.Build<0||expected.Revision>=0)
    throw new IOException("Parâmetros da atualização inválidos.");
   var installed=Path.Combine(Destination,"InfinityTube.exe");
   if(!File.Exists(installed)||expected<=Version.Parse(InstalledVersion()))return 1;
   try{
    using(var app=Process.GetProcessById(id)){
     if(!app.HasExited&&!String.Equals(app.MainModule.FileName,installed,StringComparison.OrdinalIgnoreCase))return 1;
     if(!app.WaitForExit(45000))return 1;
    }
   }catch(ArgumentException){}catch(InvalidOperationException){}
   if(Running())return 1;
   var nonce=Guid.NewGuid().ToString("N");
   var staging=Destination+".update-"+nonce;
   var previous=Destination+".backup-"+nonce;
   try{
    var stagedFiles=Extract(staging);
    var staged=Path.Combine(staging,"InfinityTube.exe");
    Version package;
    if(!File.Exists(staged)||!Version.TryParse(FileVersionInfo.GetVersionInfo(staged).ProductVersion,out package)||
       package.Build<0||package.ToString(3)!=expected.ToString(3))throw new IOException("A versão do pacote não corresponde à atualização.");
    File.WriteAllLines(Path.Combine(staging,"installed-files.txt"),stagedFiles);
    if(Running()||expected<=Version.Parse(InstalledVersion()))return 1;
    bool swapped=false;
    Directory.Move(Destination,previous);
    try{
     Directory.Move(staging,Destination);
     swapped=true;
     if(Version.Parse(InstalledVersion())!=expected)throw new IOException("Versão instalada incorreta.");
     Register(false);
    }catch{
     if(swapped)Directory.Move(Destination,staging);
     Directory.Move(previous,Destination);
     throw;
    }
    RemoveUpdateFolder(previous);
   }finally{
    RemoveUpdateFolder(staging);
   }
   Process.Start(new ProcessStartInfo(installed){WorkingDirectory=Destination,UseShellExecute=true});
   return 0;
  }
  static void RemoveUpdateFolder(string path){
   try{if(Directory.Exists(path))Directory.Delete(path,true);}
   catch(IOException){}catch(UnauthorizedAccessException){}
  }
  public static void Register(bool desktop){Shortcut(StartMenu);if(desktop)Shortcut(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory));using(var reg=Registry.CurrentUser.CreateSubKey(RegistryPath)){reg.SetValue("DisplayName","InfinityTube");reg.SetValue("DisplayVersion",InstalledVersion());reg.SetValue("Publisher","InfinityTube");reg.SetValue("InstallLocation",Destination);reg.SetValue("DisplayIcon",Path.Combine(Destination,"InfinityTube.ico"));reg.SetValue("UninstallString","\""+Path.Combine(Destination,"Uninstall.exe")+"\" --uninstall");reg.SetValue("NoModify",1);reg.SetValue("NoRepair",1);reg.SetValue("EstimatedSize",(int)(Directory.GetFiles(Destination,"*",SearchOption.AllDirectories).Sum(f=>new FileInfo(f).Length)/1024));}}
  public static void Uninstall(){if(Running())throw new IOException("Feche o InfinityTube antes de desinstalar.");string manifest=Path.Combine(Destination,"installed-files.txt");if(!File.Exists(manifest))throw new IOException("A instalação não foi encontrada. Reinstale o app para restaurar os arquivos necessários.");foreach(string name in File.ReadAllLines(manifest)){string path=SafePath(Destination,name);if(File.Exists(path))File.Delete(path);}File.Delete(manifest);foreach(var dir in Directory.GetDirectories(Destination,"*",SearchOption.AllDirectories).OrderByDescending(p=>p.Length))if(!Directory.EnumerateFileSystemEntries(dir).Any())Directory.Delete(dir);if(!Directory.EnumerateFileSystemEntries(Destination).Any())Directory.Delete(Destination);string link=Path.Combine(StartMenu,"InfinityTube.lnk");if(File.Exists(link))File.Delete(link);if(Directory.Exists(StartMenu)&&!Directory.EnumerateFileSystemEntries(StartMenu).Any())Directory.Delete(StartMenu);link=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory),"InfinityTube.lnk");if(File.Exists(link))File.Delete(link);Registry.CurrentUser.DeleteSubKeyTree(RegistryPath,false);}
  public static int Verify(string path){var report=new List<string>();int failures=0;Action<string,bool> check=(name,ok)=>{report.Add((ok?"PASS ":"FAIL ")+name);if(!ok)failures++;};using(var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("payload.zip"))using(var zip=new ZipArchive(stream,ZipArchiveMode.Read)){Func<string,bool> has=name=>zip.Entries.Any(entry=>String.Equals((entry.FullName??"").Replace('\\','/'),name,StringComparison.OrdinalIgnoreCase));foreach(string name in new[]{"InfinityTube.exe","Main.xaml","InfinityTube.ico","Tools/libmpv-2.dll","Tools/yt-dlp.exe","Tools/qjs.exe","Tools/Speech/spanish.ready.zip","Uninstall.exe"})check("payload "+name,has(name));check("Studio WebView loader bundled",has("WebView2Loader.dll"));foreach(var entry in zip.Entries)using(var input=entry.Open()){byte[] buffer=new byte[65536];while(input.Read(buffer,0,buffer.Length)>0){}}check("all ZIP entries readable",true);}try{SafePath(Path.GetTempPath(),"../outside");check("path traversal rejected",false);}catch(IOException){check("path traversal rejected",true);}report.Add("Failures: "+failures);File.WriteAllLines(path,report);return failures==0?0:1;}
 }
 class SetupWindow:Form {
  readonly Label info,status;readonly Button install;readonly CheckBox desktop,launch;bool done,busy;
  public SetupWindow(){Text="Instalar InfinityTube";ClientSize=new Size(620,430);FormBorderStyle=FormBorderStyle.FixedDialog;MaximizeBox=false;StartPosition=FormStartPosition.CenterScreen;BackColor=Color.FromArgb(15,15,15);ForeColor=Color.White;Font=new Font("Segoe UI",10);Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);Controls.Add(new PictureBox{Image=Icon.ToBitmap(),SizeMode=PictureBoxSizeMode.Zoom,Location=new Point(36,29),Size=new Size(55,55)});Controls.Add(new Label{Text="InfinityTube",Font=new Font("Segoe UI Semibold",29),Location=new Point(101,27),Size=new Size(460,62)});info=new Label{Text="Instale o InfinityTube neste computador.\n\nDestino:\n"+Engine.Destination,Location=new Point(38,114),Size=new Size(550,104)};Controls.Add(info);desktop=new CheckBox{Text="Criar atalho na área de trabalho",Checked=true,Location=new Point(38,239),AutoSize=true};launch=new CheckBox{Text="Abrir InfinityTube ao concluir",Checked=true,Location=new Point(38,272),AutoSize=true};Controls.Add(desktop);Controls.Add(launch);status=new Label{Text="Pronto para instalar.",ForeColor=Color.Silver,Location=new Point(38,325),Size=new Size(550,42)};Controls.Add(status);install=new Button{Text="Instalar",BackColor=Color.FromArgb(255,0,51),ForeColor=Color.White,FlatStyle=FlatStyle.Flat,Location=new Point(425,373),Size=new Size(155,40)};install.FlatAppearance.BorderSize=0;install.Click+=Install;Controls.Add(install);FormClosing+=(s,e)=>{if(busy)e.Cancel=true;};}
  async void Install(object sender,EventArgs args){if(done){if(launch.Checked)Process.Start(Path.Combine(Engine.Destination,"InfinityTube.exe"));Close();return;}if(Engine.Running()){MessageBox.Show(this,"Feche o InfinityTube antes de instalar.","InfinityTube");return;}busy=true;install.Enabled=false;desktop.Enabled=false;status.Text="Instalando…";bool createDesktop=desktop.Checked;try{await Task.Run(()=>{var names=Engine.Extract(Engine.Destination);File.WriteAllLines(Path.Combine(Engine.Destination,"installed-files.txt"),names);});Engine.Register(createDesktop);done=true;status.Text="Instalação concluída.";install.Text="Concluir";info.Text="Tudo pronto.\n\nClique em Concluir para começar.";}catch(Exception ex){status.Text="Não foi possível concluir a instalação.";desktop.Enabled=true;MessageBox.Show(this,ex.Message,"InfinityTube",MessageBoxButtons.OK,MessageBoxIcon.Error);}finally{busy=false;install.Enabled=true;}}
 }
 static class Program {
  [STAThread] static int Main(string[] args){Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);
#if UNINSTALL
   if(args.Length==0)args=new[]{"--uninstall"};
#else
   // Older versions launched setup without confirmation. They must use the interactive wizard.
   if(args.Length>0&&args[0]=="--update-confirmed"){
    try{return args.Length==3?Engine.UpdateInstalled(args[1],args[2]):1;}
    catch(Exception ex){
     MessageBox.Show("Não foi possível concluir a atualização.\n\n"+ex.Message,"InfinityTube",MessageBoxButtons.OK,MessageBoxIcon.Error);
     return 1;
    }
   }
#endif
   try{if(args.Length==2&&args[0]=="--verify-payload")return Engine.Verify(args[1]);if(args.Length==2&&args[0]=="--extract-test"){string root=Path.GetFullPath(args[1]);if(Directory.Exists(root)&&Directory.EnumerateFileSystemEntries(root).Any())throw new IOException("O destino de teste deve estar vazio.");Engine.Extract(root);return 0;}if(args.Length>0&&args[0]=="--uninstall"){if(Engine.Running())throw new IOException("Feche o InfinityTube antes de desinstalar.");if(MessageBox.Show("Remover InfinityTube deste computador?\n\nSeus dados locais serão preservados.","Desinstalar InfinityTube",MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes)return 0;string temp=Path.Combine(Path.GetTempPath(),"InfinityTube-Uninstall-"+Guid.NewGuid().ToString("N")+".exe");File.Copy(Application.ExecutablePath,temp);Process.Start(new ProcessStartInfo(temp,"--remove"){UseShellExecute=false});return 0;}if(args.Length>0&&args[0]=="--remove"){System.Threading.Thread.Sleep(1200);Engine.Uninstall();MessageBox.Show("InfinityTube removido.","InfinityTube");return 0;}Application.Run(new SetupWindow());return 0;}catch(Exception ex){if(args.Length>0&&(args[0]=="--verify-payload"||args[0]=="--extract-test"))return 1;MessageBox.Show(ex.Message,"InfinityTube",MessageBoxButtons.OK,MessageBoxIcon.Error);return 1;}
  }
 }
}
