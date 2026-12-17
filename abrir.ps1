param(
 [string]$Pasta = (Join-Path $PSScriptRoot 'dist/InfinityTube'),
 [string]$OAuth
)
$ErrorActionPreference = 'Stop'
$programa = Get-Item -LiteralPath (Join-Path $Pasta 'InfinityTube.exe')
if($OAuth){
 $credenciais = (Get-Content -LiteralPath $OAuth -Raw -Encoding UTF8 | ConvertFrom-Json).installed
 if($credenciais.client_id -notmatch '^[A-Za-z0-9-]+\.apps\.googleusercontent\.com$' -or
    [string]::IsNullOrWhiteSpace($credenciais.client_secret)){
  throw 'Escolha o JSON de um cliente OAuth do tipo App para computador, obtido no Google Cloud.'
 }
}
$idAnterior = $env:INFINITYTUBE_OAUTH_CLIENT_ID
$segredoAnterior = $env:INFINITYTUBE_OAUTH_CLIENT_SECRET
try {
 if($OAuth){
  $env:INFINITYTUBE_OAUTH_CLIENT_ID = $credenciais.client_id
  $env:INFINITYTUBE_OAUTH_CLIENT_SECRET = $credenciais.client_secret
 }
 Start-Process -FilePath $programa.FullName -WorkingDirectory $programa.DirectoryName
} finally {
 if($OAuth){
  $env:INFINITYTUBE_OAUTH_CLIENT_ID = $idAnterior
  $env:INFINITYTUBE_OAUTH_CLIENT_SECRET = $segredoAnterior
 }
}
