using System;
using System.Collections.Generic;
using System.Web.Script.Serialization;

namespace YouTubeClient {
 // App registration belongs to the developer. No file import is shown to users.
 // Set these once for the release using a Google OAuth Desktop application.
 public static partial class OAuthClient {
#if DESKTOP_REGISTRATION
  public static bool Configured {get{return !String.IsNullOrWhiteSpace(ClientId)&&ClientId.EndsWith(".apps.googleusercontent.com",StringComparison.OrdinalIgnoreCase);}}
#else
  public static string ClientId {get{return Environment.GetEnvironmentVariable("INFINITYTUBE_OAUTH_CLIENT_ID")??"";}}
  public static string ClientSecret {get{return Environment.GetEnvironmentVariable("INFINITYTUBE_OAUTH_CLIENT_SECRET")??"";}}
  public static bool Configured {get{return !String.IsNullOrWhiteSpace(ClientId)&&!String.IsNullOrWhiteSpace(ClientSecret)&&ClientId.EndsWith(".apps.googleusercontent.com",StringComparison.OrdinalIgnoreCase);}}
#endif
  public static string Credentials(){if(!Configured)throw new InvalidOperationException("O login Google ainda não está disponível neste pacote. Falta registrar o aplicativo no Google Cloud.");return new JavaScriptSerializer().Serialize(new Dictionary<string,object>{{"installed",new Dictionary<string,string>{{"client_id",ClientId},{"client_secret",ClientSecret}}}});}
 }
}
