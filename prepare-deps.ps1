# PowerShell 7. Run from the project root. Sources and hashes are pinned.
[CmdletBinding()]
param([string]$Root=(Join-Path $PSScriptRoot 'deps'))
$ErrorActionPreference='Stop'
function Get-VerifiedAsset([string]$Name,[string]$Address,[string]$Expected){
 $file=Join-Path $Root $Name
 New-Item -ItemType Directory -Force (Split-Path $file) | Out-Null
 if(!(Test-Path -LiteralPath $file)){Invoke-WebRequest -Uri $Address -OutFile $file}
 if((Get-FileHash -LiteralPath $file -Algorithm SHA256).Hash -ne $Expected){throw "SHA-256 inválido em $Name"}
}
Get-VerifiedAsset webview2.zip https://api.nuget.org/v3-flatcontainer/microsoft.web.webview2/1.0.4258.31/microsoft.web.webview2.1.0.4258.31.nupkg 56F7F4B8BF9AEE4B8EFEFBBDD4F67D5F74EBD1B100ED0806DA71BF76AF481AA9
Expand-Archive (Join-Path $Root 'webview2.zip') -DestinationPath (Join-Path $Root webview2) -Force
Get-VerifiedAsset vosk/model.zip https://alphacephei.com/vosk/models/vosk-model-small-pt-0.3.zip 6E1CE909032E1AFA7A88E68A3D628ECAFFF302BDF195BEFAB308826C395E93B7
Get-VerifiedAsset vosk/runtime.zip https://github.com/alphacep/vosk-api/releases/download/v0.3.45/vosk-win64-0.3.45.zip F1DCC9CCA460630F81EA8F71794F69C80BED6556D2A4E6237B5785E1D2DFF34B
Copy-Item (Join-Path $PSScriptRoot notices/Vosk-Apache.txt) (Join-Path $Root vosk/LICENSE.txt)
Get-VerifiedAsset vosk-model-small-en-us-0.15.zip https://alphacephei.com/vosk/models/vosk-model-small-en-us-0.15.zip 30F26242C4EB449F948E42CB302DD7A686CB29A3423A8367F99FF41780942498
Get-VerifiedAsset vosk-model-small-es-0.42.zip https://alphacephei.com/vosk/models/vosk-model-small-es-0.42.zip 09B239888F633EF2F0B4E09736E3D9936ACFD810BC65D53FAD45261762C6511F
Get-VerifiedAsset ffmpeg.zip https://github.com/GyanD/codexffmpeg/releases/download/8.1.2/ffmpeg-8.1.2-essentials_build.zip DB580001CAA24AC104C8CB856CD113A87B0A443F7BDF47D8C12B1D740584A2EC
Expand-Archive (Join-Path $Root ffmpeg.zip) -DestinationPath (Join-Path $Root unpacked) -Force
$ff=Join-Path $Root 'unpacked/ffmpeg-8.1.2-essentials_build'
$dest=New-Item -ItemType Directory -Force (Join-Path $Root ffmpeg)
foreach($name in 'bin/ffmpeg.exe','bin/ffprobe.exe','LICENSE','README.txt'){Copy-Item (Join-Path $ff $name) $dest -Force}
Get-VerifiedAsset native/Fonts/MaterialIcons-Regular.ttf https://raw.githubusercontent.com/google/material-design-icons/master/font/MaterialIcons-Regular.ttf EF149F08BDD2FF09A4E2C8573476B7B0F3FBB15B623954ADE59899E7175BEDDA
& (Join-Path $PSScriptRoot download-deps.ps1) -Destination (Join-Path $Root native)
& (Join-Path $PSScriptRoot download-speech.ps1) -Destination (Join-Path $Root whisper)
