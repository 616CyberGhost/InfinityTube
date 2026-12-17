param([string]$Source=(Join-Path (Split-Path $PSScriptRoot) 'Setup.cs'))
$ErrorActionPreference='Stop'
$testRoot=Join-Path ([System.IO.Path]::GetTempPath()) ('InfinityTube-Updater-Probe-'+[Guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $testRoot | Out-Null
$install=Join-Path $testRoot 'simulated-install'
$payload=Join-Path $testRoot 'package'
New-Item -ItemType Directory -Path $install,$payload | Out-Null
$compiled=Join-Path $testRoot 'UpdaterProbe.exe'
$compiler=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$fixture=@'
using System;
using System.IO;
using System.Reflection;
[assembly:AssemblyVersion("FIXTURE_VERSION")]
[assembly:AssemblyFileVersion("FIXTURE_VERSION")]
[assembly:AssemblyInformationalVersion("FIXTURE_VERSION")]
class Fixture {
 static int Main(){File.WriteAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"restarted.txt"),"FIXTURE_VERSION");return 0;}
}
'@
foreach($item in @(@{Version='3.10.29';Directory=$install},@{Version='3.10.30';Directory=$payload})){
 $fixtureFile=Join-Path $item.Directory 'Fixture.cs'
 $fixture.Replace('FIXTURE_VERSION',$item.Version) | Set-Content -LiteralPath $fixtureFile
 & $compiler /nologo /target:exe "/out:$($item.Directory)\InfinityTube.exe" $fixtureFile
 if($LASTEXITCODE -ne 0){throw 'Falha na compilação do aplicativo de teste.'}
 Remove-Item -LiteralPath $fixtureFile
}
$zip=Join-Path $testRoot 'payload.zip'
Compress-Archive -LiteralPath (Join-Path $payload 'InfinityTube.exe') -DestinationPath $zip
$sourceText=Get-Content -LiteralPath $Source -Raw
$sourceText=$sourceText.Replace('Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Programs","InfinityTube")','Environment.GetEnvironmentVariable("INFINITYTUBE_PROBE_DEST")')
$sourceText=$sourceText.Replace('Register(false);','if(Environment.GetEnvironmentVariable("INFINITYTUBE_PROBE_FAIL")=="yes")throw new IOException("Falha de teste.");')
if(!$sourceText.Contains('INFINITYTUBE_PROBE_DEST') -or !$sourceText.Contains('INFINITYTUBE_PROBE_FAIL')){throw 'Não foi possível isolar os efeitos do instalador.'}
$probeSource=Join-Path $testRoot 'SetupProbe.cs'
$sourceText | Set-Content -LiteralPath $probeSource -Encoding utf8
$entry=Join-Path $testRoot 'Harness.cs'
@'
using System;
class Harness {
 static int Main(string[] args){
  try{return YouTubeSetup.Engine.UpdateInstalled(args[0],args[1]);}
  catch{return 99;}
 }
}
'@ | Set-Content -LiteralPath $entry
& $compiler /nologo /platform:x64 /target:exe /main:Harness /reference:System.Drawing.dll /reference:System.Windows.Forms.dll /reference:System.IO.Compression.dll "/out:$compiled" "/resource:$zip,payload.zip" $probeSource $entry
if($LASTEXITCODE -ne 0){throw 'Falha na compilação do instalador de teste.'}
$env:INFINITYTUBE_PROBE_DEST=$install
$env:INFINITYTUBE_PROBE_FAIL='yes'
$expected=Get-FileHash -LiteralPath (Join-Path $payload 'InfinityTube.exe')
$original=Get-FileHash -LiteralPath (Join-Path $install 'InfinityTube.exe')
& $compiled 2147483646 3.10.30
if($LASTEXITCODE -ne 99 -or (Get-FileHash -LiteralPath (Join-Path $install 'InfinityTube.exe')).Hash -ne $original.Hash){throw 'Falhou a restauração após erro.'}
Write-Output 'PASS restauração automática após falha'
$env:INFINITYTUBE_PROBE_FAIL='no'
& $compiled 2147483646 3.10.30
if($LASTEXITCODE -ne 0 -or (Get-FileHash -LiteralPath (Join-Path $install 'InfinityTube.exe')).Hash -ne $expected.Hash){throw 'Falhou a substituição do pacote.'}
Write-Output 'PASS substituição automática do executável'
$flag=Join-Path $install 'restarted.txt'
for($attempt=0;$attempt -lt 15 -and !(Test-Path -LiteralPath $flag);$attempt++){Start-Sleep -Milliseconds 200}
if(!(Test-Path -LiteralPath $flag) -or (Get-Content -LiteralPath $flag) -ne '3.10.30'){throw 'Falhou a abertura da nova versão.'}
Write-Output 'PASS abertura da nova versão'
& $compiled 2147483646 3.10.29
if($LASTEXITCODE -ne 1){throw 'Uma versão anterior foi aceita.'}
Write-Output 'PASS rejeição de versão anterior'
if(Get-ChildItem -LiteralPath $testRoot -Directory | Where-Object {$_.Name -like 'simulated-install.*'}){throw 'Sobrou pasta temporária da atualização.'}
Write-Output 'PASS limpeza das pastas temporárias'
