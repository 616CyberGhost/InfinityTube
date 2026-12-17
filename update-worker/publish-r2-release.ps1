param(
 [Parameter(Mandatory=$true)][string]$Version,
 [Parameter(Mandatory=$true)][string]$Installer,
 [Parameter(Mandatory=$true)][string]$SigningKey,
 [string]$WranglerScript,[switch]$PrepareOnly,[switch]$StageOnly
)
$ErrorActionPreference='Stop'
if($StageOnly -and $PrepareOnly){throw 'Escolha apenas uma das opções.'}
$package=Get-Item -LiteralPath $Installer
if($package.Name -ne 'InfinityTube-Setup.exe'){throw 'O instalador deve se chamar InfinityTube-Setup.exe.'}
if($package.VersionInfo.ProductVersion -ne $Version){throw 'A versão do arquivo não corresponde ao manifesto.'}
$proof=Join-Path ([System.IO.Path]::GetTempPath()) ('InfinityTube-Payload-'+[Guid]::NewGuid().ToString('N')+'.txt')
$arguments=@('--verify-payload','"'+$proof+'"')
$validation=Start-Process -FilePath $package.FullName -ArgumentList $arguments -PassThru -Wait -WindowStyle Hidden
if($validation.ExitCode -ne 0){throw 'O instalador não passou na verificação.'}
if(!(Test-Path -LiteralPath $proof) -or !(Select-String -LiteralPath $proof -Pattern "^Failures: 0$" -Quiet)){throw "Falha na prova do pacote."}
Get-Content -LiteralPath $proof
$signer=(Get-Item -LiteralPath $SigningKey).FullName
$wrangler=if($PrepareOnly){'unused'}else{(Get-Item -LiteralPath $WranglerScript).FullName}
Push-Location -LiteralPath $PSScriptRoot
try{
 $options=@()
 if($StageOnly){$options+='--stage-only'}
 if($PrepareOnly){$options+='--prepare'}

 & node publish-release.mjs $Version $package.FullName $signer $wrangler @options
 if($LASTEXITCODE -ne 0){throw 'A publicação não foi concluída.'}
}finally{Pop-Location}
