using System;using System.IO;using System.Reflection;using System.Runtime.Serialization;
class Test{
static void Main(){
var asm=Assembly.LoadFrom("InfinityTube.exe");var t=asm.GetType("YouTubeClient.NativePlayer");
var obj=FormatterServices.GetUninitializedObject(t);var m=t.GetMethod("FirstSurfaceClick",BindingFlags.NonPublic|BindingFlags.Instance);
Func<int,int,int,bool> hit=(n,time,x)=>(bool)m.Invoke(obj,new object[]{n,time,x,20,500u,6,6});
if(!hit(1,100,25)||hit(2,170,25)||!hit(0,300,25)||hit(0,430,26)||!hit(0,2000,26)||!hit(0,2100,44))throw new Exception("click");
Console.WriteLine("PASS WPF and native pairs toggle once, separate clicks toggle normally");
var v=asm.GetType("YouTubeClient.SignedAppUpdate").GetMethod("VerifyEdition",BindingFlags.Static|BindingFlags.NonPublic);
var g=File.ReadAllText("Tools/channel.txt").Trim();v.Invoke(null,new object[]{g});
try{v.Invoke(null,new object[]{g+"a"});throw new Exception("invalid");}catch(TargetInvocationException){}
Console.WriteLine("PASS authentic edition, modified credential rejected");
}}
