param([string]$BuildRoot='./dist')
$ErrorActionPreference='Stop'
$root=(Resolve-Path -LiteralPath $BuildRoot).Path
function Test-InfinityTubePackage([string]$File,[string]$Flag,[string]$Log) {
 $target=Join-Path $root $File
 $logPath=Join-Path $root $Log
 $process=Start-Process -FilePath $target -WorkingDirectory (Split-Path $target) -ArgumentList @($Flag,('"'+$logPath+'"')) -WindowStyle Hidden -Wait -PassThru
 if($process.ExitCode -or !(Select-String -LiteralPath $logPath -Pattern '^Failures: 0$' -Quiet)){throw "Falha em $Flag"}
 Get-Content -LiteralPath $logPath
}
Push-Location $PSScriptRoot
try {
 Test-InfinityTubePackage 'InfinityTube/InfinityTube.exe' '--self-test' 'self-test.txt'
 Test-InfinityTubePackage 'InfinityTube-Setup.exe' '--verify-payload' 'installer-check.txt'
 foreach($test in Get-ChildItem ./ai-proxy -File -Filter '*.mjs'){
  node $test.FullName
  if($LASTEXITCODE){throw $test.Name}
  Write-Output "PASS $($test.Name)"
 }
}finally{Pop-Location}
