param(
 [string]$Saida = (Join-Path $PSScriptRoot 'dist'),
 [switch]$CanalDoProjeto, [string]$OAuth,
 [switch]$Independente, [switch]$Testar
)
$ErrorActionPreference = 'Stop'
if($Independente -and $CanalDoProjeto){throw 'Escolha apenas um canal.'}
if(!$Independente -and !$OAuth){$CanalDoProjeto=$true}
if(!$CanalDoProjeto -and (Test-Path "$PSScriptRoot/Tools/update-feed-url.local.txt")){
 $url=(Get-Content "$PSScriptRoot/Tools/update-feed-url.local.txt" -Raw)
 if($url -match 'infinitytube-updates[.]infinitytube-app[.]workers[.]dev'){throw 'Use seu próprio canal de atualizações.'}
}
$destino = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Saida)
if ($OAuth) { $OAuth = (Resolve-Path -LiteralPath $OAuth).Path }
Push-Location -LiteralPath $PSScriptRoot
try {
 & ./prepare-deps.ps1
 & ./build.ps1 -BuildRoot $destino -OAuth $OAuth -CanalDoProjeto:$CanalDoProjeto
 if ($Testar) { & ./test.ps1 -BuildRoot $destino }
 Write-Host "Aplicativo: $destino\InfinityTube\InfinityTube.exe"
 Write-Host "Instalador local: $destino\InfinityTube-Setup.exe"
} finally {
 Pop-Location
}
