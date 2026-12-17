using System;

namespace YouTubeClient {
 public sealed class ContentAccessException:InvalidOperationException {
  public readonly string Title;public readonly DateTime? ScheduledUtc;
  public ContentAccessException(string title,string text,DateTime? scheduledUtc=null):base(text){Title=title;ScheduledUtc=scheduledUtc;}
 }
}
