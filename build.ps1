param([string]$BuildRoot = (Join-Path $PSScriptRoot 'dist'), [string]$DepsRoot = (Join-Path $PSScriptRoot 'deps/native'), [switch]$SkipPackage, [string]$ComponentsRoot=(Join-Path $PSScriptRoot 'deps'), [switch]$CanalDoProjeto, [string]$OAuth)
$ErrorActionPreference = 'Stop'
$BuildRoot = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($BuildRoot)
$DepsRoot = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($DepsRoot)
$ComponentsRoot=$ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($ComponentsRoot)
$appDir = Join-Path $BuildRoot 'InfinityTube'
New-Item -ItemType Directory -Force $appDir, (Join-Path $appDir 'Tools'), (Join-Path $appDir 'Licenses'), (Join-Path $appDir 'Fonts') | Out-Null
if ((Get-ChildItem -LiteralPath $appDir -File -Recurse -Force | Select-Object -First 1)) { throw 'Escolha um diretório de saída vazio para evitar empacotar arquivos antigos.' }
if (!(Test-Path (Join-Path $DepsRoot 'mpv\libmpv-2.dll'))) {
    & (Join-Path $PSScriptRoot 'download-deps.ps1') -Destination $DepsRoot
}
$icon = Join-Path $PSScriptRoot 'Assets/Brand/InfinityTube.ico'
if (!(Test-Path $icon)) { throw 'Falta Assets/Brand/InfinityTube.ico. Verifique o checkout.' }
$csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$fx = Split-Path $csc
$wpf = Join-Path $fx 'WPF'
$refs = @('System.dll','System.Core.dll','System.Xml.dll','System.Xml.Linq.dll','System.IO.Compression.dll','System.IO.Compression.FileSystem.dll','System.Net.Http.dll','System.Web.Extensions.dll','System.Security.dll','System.Xaml.dll','System.Windows.Forms.dll') | ForEach-Object { '/reference:' + (Join-Path $fx $_) }
$refs += @('PresentationCore.dll','PresentationFramework.dll','WindowsBase.dll','System.Speech.dll') | ForEach-Object { '/reference:' + (Join-Path $wpf $_) }
$webview = Join-Path $ComponentsRoot 'webview2'
$refs += '/reference:' + (Join-Path $webview 'lib\net462\Microsoft.Web.WebView2.Core.dll')
$refs += '/reference:' + (Join-Path $webview 'lib\net462\Microsoft.Web.WebView2.Wpf.dll')
$sources = @('PremiereUI.cs','BrandCursors.cs','CreatorCards.cs','MusicRecovery.cs','AccountPlaybackHistory.cs','CardRemoval.cs','MiniPlayer.cs','MonitorLayout.cs','LoadingIndicators.cs','DownloadVisuals.cs','DownloadModes.cs','ResponsiveVideoPanel.cs','SubtitlePolicy.cs','UiPolishFixes.cs','PlaybackTraffic.cs','ContentAccessException.cs','AssistantFaq.cs','AssistantProxy.cs','Localization.cs','LocalizationReview.cs','SubtitleCache.cs','SearchSuggestions.cs','ChannelPhotos.cs','PlaybackSession.cs','AutomaticPaging.cs','SpeechRefinement.cs','CardAvatars.cs','WatchPolish.cs','TvSession.cs','ImageAssets.cs','SubscriptionNotifications.cs','OfficialPlayer.cs','AppAlerts.cs','OwnComments.cs','CardMetadata.cs','NotificationsView.cs','VoteTotals.cs','LocalText.cs','LocalAssistant.cs','CommentTranslator.cs','DownloadsPage.cs','DownloadMuxer.cs','EmojiPicker.cs','PlaybackMemory.cs','DescriptionView.cs','MenuAppearance.cs','OfflineSpeech.cs','InAppPanels.cs','DesktopFeatures.cs','HeaderTools.cs','CastDevices.cs','App.cs','ProfileMenu.cs','SubscriptionViews.cs','FeedMetadata.cs','VoiceSearch.cs','EmbeddedServices.cs','ApplicationUpdates.cs','AccountHistory.cs','AccountSignals.cs','ShareDialog.cs','ScreenRefresh.cs','WatchLayout.cs','CommentsView.cs','CommentReplies.cs','CommentActions.cs','WindowMode.cs','PlayerSettings.cs','UploadFilePicker.cs','UploadDialog.cs','UploadProcessingUI.cs','PlayerOverlay.cs','SocialIcons.cs','NativeActionsUI.cs','CacheStore.cs','AccountActions.cs','NativeBackend.cs','NativePlayer.cs','AccountService.cs','AccountViews.cs','VideoData.cs','InternalBrowse.cs','InternalViews.cs','HomeDiscovery.cs','PlaylistPicker.cs','WatchFeatures.cs','ChannelView.cs','AssemblyInfo.cs','SearchFilters.cs','OAuthClient.cs','Navigation.cs','FilterPanel.cs','FeatureTests.cs') | ForEach-Object { Join-Path $PSScriptRoot $_ }
# Optional Authenticode. Never infer a signing identity from the user's certificate store.
$signThumb = $env:INFINITYTUBE_SIGN_THUMBPRINT
if ($signThumb) {
 if ($signThumb -notmatch '\A[0-9a-fA-F]{40}\z') { throw 'Impressão digital inválida.' }
 $cert = Get-Item -LiteralPath "Cert:\CurrentUser\My\$signThumb" -ErrorAction SilentlyContinue
 if (!$cert -or !$cert.HasPrivateKey -or $cert.NotBefore -gt (Get-Date) -or $cert.NotAfter -lt (Get-Date)) {
  throw 'Certificado de assinatura indisponível ou expirado. A compilação foi interrompida.'
 }
 $tsa = $env:INFINITYTUBE_TIMESTAMP_URL
 if (!$tsa -or ![Uri]::IsWellFormedUriString($tsa,[UriKind]::Absolute) -or ([uri]$tsa).Scheme -ne 'https' -or ([uri]$tsa).UserInfo) {
  throw 'Defina INFINITYTUBE_TIMESTAMP_URL com o endereço HTTPS do serviço RFC 3161 da certificadora.'
 }
 $signToolPath=(Get-ChildItem -Path "${env:ProgramFiles(x86)}\Windows Kits\10\bin\*\x64\signtool.exe" -File |
  Sort-Object { [version]$_.Directory.Parent.Name } -Descending | Select-Object -First 1).FullName
 if (!$signToolPath) {throw 'Instale o SignTool do Windows SDK.'}
}
function Set-InfinityTubeSignature([string]$Target) {
 if (!$signThumb) {return}
 & $signToolPath sign /sha1 $signThumb /fd SHA256 /tr $tsa /td SHA256 $Target
 if ($LASTEXITCODE) {throw 'Falha ao assinar o executável.'}
 & $signToolPath verify /pa /all $Target
 $status=Get-AuthenticodeSignature -LiteralPath $Target
 if ($LASTEXITCODE -or $status.Status -ne 'Valid' -or !$status.TimeStamperCertificate -or $status.SignerCertificate.Thumbprint -ne $signThumb) {
  throw 'Assinatura ou carimbo de tempo inválido.'
 }
}
# Only the reviewed source set can use the signed project channel through this build script.
$channel = Join-Path $PSScriptRoot 'Tools/channel.txt'
if($CanalDoProjeto -and !$OAuth -and $env:INFINITYTUBE_PRINT_BUILD_HASH -ne '1'){
 throw 'A distribuição do projeto exige o registro de compilação autorizado.'
}
if ($CanalDoProjeto -or (Test-Path "$PSScriptRoot/Tools/update-feed-url.local.txt")) {
 $files = @($sources) + @("$PSScriptRoot/Main.xaml","$PSScriptRoot/InfinityTube.exe.config","$PSScriptRoot/Setup.cs","$PSScriptRoot/Plugins/native-account/yt_dlp_plugins/extractor/native_account.py")
 $hashes = foreach($file in $files){
  $normalized=[IO.File]::ReadAllText($file).Replace("`r`n","`n")
  [Convert]::ToBase64String([Security.Cryptography.SHA256]::HashData([Text.Encoding]::UTF8.GetBytes($normalized)))
 }
 $fingerprint=[Convert]::ToHexString([Security.Cryptography.SHA256]::HashData([Text.Encoding]::ASCII.GetBytes(($hashes -join '|')))).ToLowerInvariant()
 if(!$CanalDoProjeto){$channel=Join-Path $PSScriptRoot 'Tools/channel.local.txt'}
 if($env:INFINITYTUBE_PRINT_BUILD_HASH -eq '1'){Write-Output $fingerprint;return}
 if($CanalDoProjeto -and (Test-Path "$PSScriptRoot/Tools/update-feed-url.local.txt")){throw 'Use -Independente com um canal próprio.'}
 if($CanalDoProjeto -or (Get-Content "$PSScriptRoot/Tools/update-feed-url.local.txt" -Raw).Trim()){
  if(!(Test-Path $channel) -or !(Get-Content $channel -Raw).StartsWith($fingerprint+':')){throw 'Fontes fora da edição assinada. Compile com ./compilar.ps1 -Independente ou assine seu canal.'}
  Copy-Item $channel "$appDir/Tools/channel.txt"
  $refs += "/resource:$channel,InfinityTube.Channel"
 }
}
$registration = $null
try {
 if ($OAuth) {
  try {
   if ([IO.Path]::GetExtension($OAuth) -eq '.dpapi') {
    $encrypted=[IO.File]::ReadAllBytes((Resolve-Path -LiteralPath $OAuth).Path)
    $raw=[Security.Cryptography.ProtectedData]::Unprotect($encrypted,$null,[Security.Cryptography.DataProtectionScope]::CurrentUser)
    try { $json=[Text.Encoding]::UTF8.GetString($raw) } finally { [Array]::Clear($raw,0,$raw.Length) }
   } else { $json = Get-Content -LiteralPath $OAuth -Raw -Encoding UTF8 }
   $desktop = ($json | ConvertFrom-Json -ErrorAction Stop).installed
  }
  catch { throw 'Não foi possível ler o JSON de registro OAuth.' }
  if ($desktop.client_id -isnot [string] -or $desktop.client_id -cnotmatch '\A[A-Za-z0-9-]+\.apps\.googleusercontent\.com\z' -or
      $desktop.client_secret -isnot [string] -or $desktop.client_secret -cnotmatch '\A[A-Za-z0-9._~-]+\z') {
   throw 'Use o JSON de um cliente OAuth para computador. Clientes web e tokens pessoais não são aceitos.'
  }
  $registration = [IO.Path]::Combine([IO.Path]::GetTempPath(), "InfinityTube-$([guid]::NewGuid()).cs")
  $code = 'namespace YouTubeClient { public static partial class OAuthClient { public const string ClientId="' +
          $desktop.client_id + '"; public const string ClientSecret="' + $desktop.client_secret + '"; } }'
  [IO.File]::WriteAllText($registration, $code)
  $sources += $registration
  $refs += '/define:DESKTOP_REGISTRATION'
  if($CanalDoProjeto){$refs += '/define:SIGNED_PROJECT_PACKAGE'}
 }
 & $csc /nologo /target:winexe /platform:x64 /optimize+ /langversion:5 "/win32manifest:$PSScriptRoot\app.manifest" "/win32icon:$icon" "/out:$appDir\InfinityTube.exe" @refs @sources
 if ($LASTEXITCODE -ne 0) { throw 'Falha ao compilar o aplicativo.' }
} finally {
 if ($registration -and (Test-Path -LiteralPath $registration)) { Remove-Item -LiteralPath $registration -Force }
}
Copy-Item "$PSScriptRoot\Main.xaml", "$PSScriptRoot\InfinityTube.exe.config" $appDir -Force
Copy-Item (Join-Path $webview 'lib\net462\Microsoft.Web.WebView2.Core.dll'), (Join-Path $webview 'lib\net462\Microsoft.Web.WebView2.Wpf.dll'), (Join-Path $webview 'runtimes\win-x64\native\WebView2Loader.dll') $appDir -Force
Copy-Item (Join-Path $webview 'LICENSE.txt') (Join-Path $appDir 'Licenses\WebView2.txt') -Force
Copy-Item $icon (Join-Path $appDir 'InfinityTube.ico') -Force
Copy-Item (Join-Path $DepsRoot 'mpv\libmpv-2.dll'), (Join-Path $DepsRoot 'yt-dlp.exe'), (Join-Path $DepsRoot 'qjs.exe') (Join-Path $appDir 'Tools') -Force
foreach($name in 'assistant-proxy-url','update-feed-url'){
 $custom=Join-Path $PSScriptRoot "Tools/$name.local.txt"
 if($name -eq 'update-feed-url' -and !$CanalDoProjeto -and (Test-Path -LiteralPath $custom)){
  $configuredUrl = Get-Content -LiteralPath $custom -Raw
  if($configuredUrl -match 'infinitytube-updates[.]infinitytube-app[.]workers[.]dev'){throw 'Configure um serviço de atualização próprio.'}
 }
 if($name -eq 'update-feed-url' -and !$CanalDoProjeto -and !(Test-Path -LiteralPath $custom)){
  # A personal build must not silently switch to the maintainer's distribution.
  [IO.File]::WriteAllText((Join-Path $appDir 'Tools/update-feed-url.txt'),'')
  continue
 }
 $source=if(Test-Path $custom){$custom}else{Join-Path $PSScriptRoot "Tools/$name.txt"}
 Copy-Item -LiteralPath $source -Destination (Join-Path $appDir "Tools/$name.txt")
}
$nativePlugin=Join-Path $appDir 'Tools/yt-dlp-plugins/native-account/yt_dlp_plugins/extractor'
New-Item -ItemType Directory -Force $nativePlugin | Out-Null
Copy-Item (Join-Path $PSScriptRoot 'Plugins/native-account/yt_dlp_plugins/extractor/native_account.py') $nativePlugin -Force
Copy-Item (Join-Path $DepsRoot 'mpv\LICENSE.LGPL') (Join-Path $appDir 'Licenses\mpv-LGPL.txt') -Force
if (Test-Path (Join-Path $DepsRoot 'licenses')) { Copy-Item (Join-Path $DepsRoot 'licenses\*') (Join-Path $appDir 'Licenses') -Exclude 'llama-cpp-MIT.txt','Qwen-Apache-2.0.txt','yt-dlp-ThirdParty.txt','NativeComponents-Provenance.txt' -Force }
foreach($name in @('LEIA-ME.md','PRIVACY.md','TERMS.md','THIRD-PARTY.md','LICENSE.txt')) { if(Test-Path (Join-Path $PSScriptRoot $name)){ Copy-Item (Join-Path $PSScriptRoot $name) $appDir -Force } }
Copy-Item (Join-Path $DepsRoot 'Fonts\MaterialIcons-Regular.ttf') (Join-Path $appDir 'Fonts') -Force
$ffmpegRoot = Join-Path $ComponentsRoot 'ffmpeg'
foreach ($file in @('ffmpeg.exe','ffprobe.exe')) { if (!(Test-Path (Join-Path $ffmpegRoot $file))) { throw 'FFmpeg embutido ausente em deps/ffmpeg.' }; Copy-Item (Join-Path $ffmpegRoot $file) (Join-Path $appDir 'Tools') -Force }
Copy-Item (Join-Path $ffmpegRoot 'LICENSE') (Join-Path $appDir 'Licenses/FFmpeg.txt') -Force
if(Test-Path (Join-Path $PSScriptRoot 'Assets')) { Copy-Item (Join-Path $PSScriptRoot 'Assets') $appDir -Recurse -Force }
$speechOut=Join-Path $appDir 'Tools/Speech'
New-Item -ItemType Directory -Force $speechOut | Out-Null
Copy-Item (Join-Path $ComponentsRoot 'vosk/model.zip') (Join-Path $speechOut 'model.ready.zip') -Force
Copy-Item (Join-Path $ComponentsRoot 'vosk/runtime.zip') (Join-Path $speechOut 'runtime.ready.zip') -Force
Copy-Item (Join-Path $ComponentsRoot 'vosk-model-small-en-us-0.15.zip') (Join-Path $speechOut 'english.ready.zip') -Force
$spanishModel=Join-Path $ComponentsRoot 'vosk-model-small-es-0.42.zip'
if(!(Test-Path $spanishModel)){
    $spanishModel=Join-Path $ComponentsRoot 'vosk-model-small-es-0.42.zip'
    $partial=$spanishModel+'.partial'
    New-Item -ItemType Directory -Force (Split-Path $spanishModel) | Out-Null
    try { [Net.ServicePointManager]::SecurityProtocol=[Net.SecurityProtocolType]::Tls12; Invoke-WebRequest -Uri 'https://alphacephei.com/vosk/models/vosk-model-small-es-0.42.zip' -OutFile $partial -UseBasicParsing; $actual=(Get-FileHash -LiteralPath $partial -Algorithm SHA256).Hash.ToLowerInvariant(); if($actual -ne '09b239888f633ef2f0b4e09736e3d9936acfd810bc65d53fad45261762c6511f'){throw 'O pacote espanhol não passou na validação SHA-256.'}; Move-Item -LiteralPath $partial -Destination $spanishModel -Force }
    catch { if(Test-Path $partial){Remove-Item -LiteralPath $partial -Force}; throw 'Não foi possível obter e validar o modelo de voz em espanhol. O pacote de instalação precisa deste arquivo em deps/vosk-model-small-es-0.42.zip.' }
}
$spanishHash=(Get-FileHash -LiteralPath $spanishModel -Algorithm SHA256).Hash.ToLowerInvariant(); if($spanishHash -ne '09b239888f633ef2f0b4e09736e3d9936acfd810bc65d53fad45261762c6511f'){throw 'O modelo espanhol local tem hash inválido.'}
Copy-Item $spanishModel (Join-Path $speechOut 'spanish.ready.zip') -Force
if(!(Test-Path (Join-Path $ComponentsRoot 'whisper/ggml-base.bin')) -or !(Test-Path (Join-Path $ComponentsRoot 'whisper/runtime/Release/whisper-cli.exe'))){ & (Join-Path $PSScriptRoot 'download-speech.ps1') -Destination (Join-Path $ComponentsRoot 'whisper') }
$whisperOut=Join-Path $speechOut 'Whisper'
New-Item -ItemType Directory -Force $whisperOut | Out-Null
Copy-Item (Join-Path $ComponentsRoot 'whisper/runtime/Release/whisper-cli.exe'), (Join-Path $ComponentsRoot 'whisper/runtime/Release/*.dll') $whisperOut -Force
Copy-Item (Join-Path $ComponentsRoot 'whisper/ggml-base.bin') (Join-Path $whisperOut 'model.bin') -Force
Copy-Item (Join-Path $ComponentsRoot 'whisper/LICENSE.txt') (Join-Path $appDir 'Licenses/whisper-cpp.txt') -Force
Copy-Item (Join-Path $PSScriptRoot 'notices/*.txt') (Join-Path $appDir 'Licenses') -Force
Copy-Item (Join-Path $ComponentsRoot 'ffmpeg/README.txt') (Join-Path $appDir 'Licenses/FFmpeg-build.txt') -Force
Copy-Item (Join-Path $ComponentsRoot 'vosk/LICENSE.txt') (Join-Path $appDir 'Licenses/Vosk-Apache.txt') -Force
$guide = Join-Path $appDir 'docs'
New-Item -Type Directory -Path $guide -Force | Out-Null
Copy-Item -LiteralPath "$PSScriptRoot/docs/img" -Destination $guide -Recurse
Copy-Item -LiteralPath "$PSScriptRoot/docs/MANUAL.md","$PSScriptRoot/docs/cartilha-infinitytube.pdf" -Destination $guide
Set-InfinityTubeSignature (Join-Path $appDir 'InfinityTube.exe')
if($OAuth -and $CanalDoProjeto){
 if(!$env:INFINITYTUBE_SIGNING_KEY){throw 'Defina INFINITYTUBE_SIGNING_KEY para assinar o cliente do mantenedor.'}
 & node "$PSScriptRoot/update-worker/sign-client.mjs" $appDir
 if($LASTEXITCODE){throw 'Falha na assinatura da edição.'}
}
$inventory = Get-ChildItem -Path $appDir -File -Recurse | Where-Object { $_.Extension -in '.exe','.dll','.bin','.zip','.ttf' } | ForEach-Object {
    [ordered]@{ file=$_.FullName.Substring($appDir.Length+1).Replace('\','/'); bytes=$_.Length; sha256=(Get-FileHash -LiteralPath $_.FullName).Hash }
}
$inventory | ConvertTo-Json | Set-Content (Join-Path $appDir 'Licenses/components.json') -Encoding UTF8
if($SkipPackage){ Write-Output "Compilado: $appDir/InfinityTube.exe"; return }
$setupRefs = @('System.dll','System.Core.dll','System.Drawing.dll','System.Windows.Forms.dll','System.IO.Compression.dll','System.IO.Compression.FileSystem.dll') | ForEach-Object { '/reference:' + (Join-Path $fx $_) }
& $csc /nologo /target:winexe /platform:x64 /optimize+ /langversion:5 /define:UNINSTALL "/win32manifest:$PSScriptRoot\app.manifest" "/win32icon:$icon" "/out:$appDir\Uninstall.exe" @setupRefs "$PSScriptRoot\Setup.cs"
if ($LASTEXITCODE -ne 0) { throw 'Falha ao compilar o desinstalador.' }
Set-InfinityTubeSignature (Join-Path $appDir 'Uninstall.exe')
$payload = Join-Path $BuildRoot 'payload.zip'
Compress-Archive -Path "$appDir\*" -DestinationPath $payload -CompressionLevel Optimal -Force
& $csc /nologo /target:winexe /platform:x64 /optimize+ /langversion:5 "/win32manifest:$PSScriptRoot\app.manifest" "/win32icon:$icon" "/out:$BuildRoot\InfinityTube-Setup.exe" "/resource:$payload,payload.zip" @setupRefs "$PSScriptRoot\Setup.cs" "$PSScriptRoot\AssemblyInfo.cs"
if ($LASTEXITCODE -ne 0) { throw 'Falha ao compilar o instalador.' }
Set-InfinityTubeSignature (Join-Path $BuildRoot 'InfinityTube-Setup.exe')
Write-Output "Compilado: $BuildRoot\InfinityTube-Setup.exe"
