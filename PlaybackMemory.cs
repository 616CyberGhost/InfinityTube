using System;using System.Linq;using System.Collections.Generic;using System.Windows;using System.Windows.Controls;
namespace YouTubeClient {public partial class Shell {
 DateTime nextProgressSave;
 void RememberProgress(){if(player==null||current==null||player.DurationSeconds<=0)return;double at=player.PositionSeconds;if(Double.IsNaN(at)||at<0)return;if(prefs.ResumePositions==null)prefs.ResumePositions=new Dictionary<string,double>();prefs.ResumePositions[current.Id]=at>=player.DurationSeconds-0.3?0:at;if(prefs.ResumePositions.Count>500){string oldest=prefs.ResumePositions.Keys.FirstOrDefault(x=>x!=current.Id);if(oldest!=null)prefs.ResumePositions.Remove(oldest);}Persist();}
 double ResumeFor(string id){if(current!=null&&current.Id==id&&resumeAt>0)return resumeAt;double at;return prefs.ResumePositions!=null&&prefs.ResumePositions.TryGetValue(id,out at)?at:0;}
 void ProgressTick(){if(DateTime.UtcNow<nextProgressSave)return;nextProgressSave=DateTime.UtcNow.AddSeconds(8);RememberProgress();}
 }}
