# Verificação pública e sem credenciais. Não consulta o projeto nem executa operações de conta.
$ErrorActionPreference='Stop'
$catalog=Invoke-RestMethod -Uri 'https://www.googleapis.com/discovery/v1/apis/youtube/v3/rest' -TimeoutSec 30
if($catalog.name -ne 'youtube' -or $catalog.version -ne 'v3'){throw 'Catálogo inesperado.'}
$code=Get-Content -LiteralPath "$PSScriptRoot/AccountService.cs" -Raw
$declared=foreach($symbol in 'AccountScope','CommentsScope'){
 $match=[regex]::Match($code,('const string '+$symbol+' = "(https://www.googleapis.com/auth/[^"]+)";'))
 if(!$match.Success){throw "Confira o escopo $symbol em AccountService.cs."}
 $match.Groups[1].Value
}
if(!$code.Contains('const string DesktopScopes = AccountScope + " " + CommentsScope;')){throw 'Atualize a lista de escopos do teste.'}
$methods=@(
 'channels.list','videos.list','subscriptions.list','subscriptions.insert','subscriptions.delete',
 'playlists.list','playlists.insert','playlists.delete','playlistItems.list','playlistItems.insert','playlistItems.delete',
 'videos.getRating','videos.rate','videos.insert','videos.delete','thumbnails.set',
 'commentThreads.list','commentThreads.insert','comments.list','comments.insert','comments.delete'
)
foreach($path in $methods){
 $resource,$method=$path.Split('.')
 $allowed=$catalog.resources.$resource.methods.$method.scopes
 $supported=@($declared | Where-Object {$_ -cin $allowed})
 if(!$supported.Count){throw "Confira $path no catálogo público."}
 Write-Output "$path  $($supported -replace '^https://www.googleapis.com/auth/','')"
}
Write-Output "PASS $($methods.Count) métodos da API pública. A verificação do projeto requer consulta ao Console."
