param(
 [string]$Saida = (Join-Path $PSScriptRoot 'dist'),
 [switch]$Testar
)
$ErrorActionPreference = 'Stop'
$destino = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Saida)
Push-Location -LiteralPath $PSScriptRoot
try {
 & ./prepare-deps.ps1
 & ./build.ps1 -BuildRoot $destino
 if ($Testar) { & ./test.ps1 -BuildRoot $destino }
 Write-Host "Aplicativo: $destino\InfinityTube\InfinityTube.exe"
 Write-Host "Instalador local: $destino\InfinityTube-Setup.exe"
} finally {
 Pop-Location
}
