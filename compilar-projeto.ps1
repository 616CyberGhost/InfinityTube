# Perfil do mantenedor. Use apenas em uma árvore revisada e de confiança.
param(
 [string]$Saida = (Join-Path $PSScriptRoot 'dist/projeto'),
 [switch]$Testar
)
$ErrorActionPreference='Stop'
$registro=Join-Path $env:LOCALAPPDATA 'InfinityTube/Build/desktop.dpapi'
if (!(Test-Path -LiteralPath $registro -PathType Leaf)) {
 throw 'Registro do projeto ausente neste perfil. Consulte docs/PROJETO.md ou use ./compilar.ps1 para a cópia independente.'
}
foreach($servico in 'assistant-proxy-url','update-feed-url'){
 if(Test-Path -LiteralPath (Join-Path $PSScriptRoot "Tools/$servico.local.txt")){
  throw 'O perfil do projeto exige os endereços de referência. Confira os arquivos locais em Tools.'
 }
}
& (Join-Path $PSScriptRoot 'compilar.ps1') -Saida $Saida -CanalDoProjeto -OAuth $registro -Testar:$Testar
