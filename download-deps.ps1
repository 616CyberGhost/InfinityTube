param([string]$Destination = $PSScriptRoot)
$ErrorActionPreference='Stop'
New-Item -ItemType Directory -Force $Destination | Out-Null
$items=@(
 @{Name='yt-dlp.exe';Url='https://github.com/yt-dlp/yt-dlp/releases/download/2026.12.12/yt-dlp.exe';Hash='4ecf269cf8d492df9a1e5c8b52658a2b531bb18cb7739045229707fa3d8c76b6'},
 @{Name='qjs.exe';Url='https://github.com/quickjs-ng/quickjs/releases/download/v0.18.0/qjs-windows-x86_64.exe';Hash='ff03398d74ea6e6bd3a8e58058f7003225abcac229d7d57775b7aaae812a49c7'},
 @{Name='libmpv.zip';Url='https://github.com/mpv-player/mpv/releases/download/v0.42.0/libmpv-v0.42.0-x86_64-w64-mingw32-lgpl.zip';Hash='8e5f77430efc53ef175804ba6618527e3af0448a0dcabf04d3cc72659d1a6fce'}
)
foreach($item in $items){
 $file=Join-Path $Destination $item.Name
 if(!(Test-Path $file)){Invoke-WebRequest $item.Url -OutFile $file}
 if((Get-FileHash $file -Algorithm SHA256).Hash -ne $item.Hash){throw "Hash incorreto: $($item.Name)"}
}
Expand-Archive (Join-Path $Destination 'libmpv.zip') -DestinationPath (Join-Path $Destination 'mpv') -Force
if((Get-FileHash (Join-Path $Destination 'mpv\libmpv-2.dll') -Algorithm SHA256).Hash -ne '94fb87247732c59915cd59808bc582e843a71c22214b7b6c1e5563aa8149cef4'){throw 'Hash incorreto da DLL libmpv.'}
Write-Output 'Dependências verificadas.'
