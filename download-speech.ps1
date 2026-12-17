param([string]$Destination=(Join-Path $PSScriptRoot 'deps/whisper'))
$ErrorActionPreference='Stop'
New-Item -ItemType Directory -Force $Destination | Out-Null
function VerifiedDownload([string]$Url,[string]$Path,[string]$Hash) {
 if(!(Test-Path -LiteralPath $Path) -or (Get-FileHash -LiteralPath $Path -Algorithm SHA256).Hash -ne $Hash) {
  Invoke-WebRequest -Uri $Url -OutFile $Path
  if((Get-FileHash -LiteralPath $Path -Algorithm SHA256).Hash -ne $Hash){throw 'Falha na integridade do pacote de voz.'}
 }
}
VerifiedDownload 'https://github.com/ggml-org/whisper.cpp/releases/download/b5454/whisper-bin-x64.zip' (Join-Path $Destination 'runtime.zip') '6BA69E3482D7826214F90A6A9C84CA07782AEC1E1D0C6A7C30C994FD5D816CCB'
VerifiedDownload 'https://huggingface.co/ggerganov/whisper.cpp/resolve/5359861c739e955e79d9a303bcbc70fb988958b1/ggml-base.bin' (Join-Path $Destination 'ggml-base.bin') '60ED5BC3DD14EEA856493D334349B405782DDCAF0028D4B5DF4088345FBA2EFE'
if(!(Test-Path (Join-Path $Destination 'runtime/Release/whisper-cli.exe'))){Expand-Archive -LiteralPath (Join-Path $Destination 'runtime.zip') -DestinationPath (Join-Path $Destination 'runtime') -Force}
Copy-Item (Join-Path $PSScriptRoot 'notices/whisper-cpp.txt') -Destination (Join-Path $Destination 'LICENSE.txt')
