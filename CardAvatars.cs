using System;using System.Linq;using System.Collections.Generic;using System.Threading.Tasks;using System.Windows.Controls;
namespace YouTubeClient {
 public sealed partial class AccountService {
  public async Task<Dictionary<string,string>> ChannelAvatarsAsync(List<string> ids){var result=new Dictionary<string,string>();for(int offset=0;offset<ids.Count;offset+=50){var root=await GetJsonAsync("channels?part=snippet&id="+Uri.EscapeDataString(String.Join(",",ids.Skip(offset).Take(50))));foreach(var raw in Items(root)){var row=raw as Dictionary<string,object>;if(row!=null)result[Text(row,"id")]=Thumbnail(Object(row,"snippet"));}}return result;}
 }
 public partial class Shell {
  readonly Dictionary<string,string> cardAvatarCache=new Dictionary<string,string>();
  void ApplyCardAvatars(List<NativeVideo> videos,Action notify){foreach(var video in videos){string photo;if(!String.IsNullOrEmpty(video.ChannelId)&&cardAvatarCache.TryGetValue(video.ChannelId,out photo))video.ChannelAvatar=photo;}notify();}
  async void HydrateCardAvatars(ItemsControl control,int stamp,List<NativeVideo> videos,Action notify){try{var ids=videos.Where(v=>!String.IsNullOrEmpty(v.ChannelId)&&!NativeBackend.IsThumbnailUrl(v.ChannelAvatar)).Select(v=>v.ChannelId).Distinct().ToList();ApplyCardAvatars(videos,notify);var missing=ids.Where(id=>!cardAvatarCache.ContainsKey(id)).ToList();if(account.HasSession&&missing.Count>0)try{var photos=await account.ChannelAvatarsAsync(missing);if(cardRequests[control]!=stamp)return;foreach(var photo in photos)if(NativeBackend.IsThumbnailUrl(photo.Value))cardAvatarCache[photo.Key]=photo.Value;ApplyCardAvatars(videos,notify);}catch{}await Task.WhenAll(missing.Where(id=>!cardAvatarCache.ContainsKey(id)).Select(async id=>{if(cardRequests[control]!=stamp)return;string photo=await ChannelPhotos.GetAsync(id);if(cardRequests[control]!=stamp)return;if(NativeBackend.IsThumbnailUrl(photo)){cardAvatarCache[id]=photo;ApplyCardAvatars(videos,notify);}}));}catch{}}
 }
}
