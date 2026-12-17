# Apenas para o responsável pela distribuição em um PC de compilação confiável.
param([Parameter(Mandatory)][string]$OAuth)
$ErrorActionPreference='Stop'
$path=(Resolve-Path -LiteralPath $OAuth).Path
$repo=[IO.Path]::GetFullPath($PSScriptRoot).TrimEnd('\')+'\'
if ($path.StartsWith($repo,[StringComparison]::OrdinalIgnoreCase)) {throw 'Mantenha o JSON fora do repositório.'}
try { $client=(Get-Content -LiteralPath $path -Raw -Encoding UTF8 | ConvertFrom-Json -ErrorAction Stop).installed }
catch { throw 'Não foi possível ler o JSON OAuth.' }
if ($client.client_id -isnot [string] -or $client.client_id -cnotmatch '\A[A-Za-z0-9-]+\.apps\.googleusercontent\.com\z' -or
    $client.client_secret -isnot [string] -or $client.client_secret -cnotmatch '\A[A-Za-z0-9._~-]+\z') {
 throw 'Selecione um registro para aplicativo de computador.'
}
$json=@{installed=@{client_id=$client.client_id;client_secret=$client.client_secret}} | ConvertTo-Json -Compress
$folder = Join-Path $env:LOCALAPPDATA 'InfinityTube/Build'
New-Item -ItemType Directory -Path $folder -Force | Out-Null
$target=Join-Path $folder 'desktop.dpapi'
$bytes=[Text.Encoding]::UTF8.GetBytes($json)
try {
 $protected=[Security.Cryptography.ProtectedData]::Protect($bytes,$null,[Security.Cryptography.DataProtectionScope]::CurrentUser)
 [IO.File]::WriteAllBytes($target,$protected)
} finally { [Array]::Clear($bytes,0,$bytes.Length) }
Write-Host 'Registro do projeto preparado para este perfil do Windows.'
