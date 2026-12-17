param([string]$AppDir='./dist/InfinityTube')
$ErrorActionPreference='Stop'
$fx=Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319'
$app=(Resolve-Path $AppDir).Path
$refs = @('PresentationCore.dll','PresentationFramework.dll','WindowsBase.dll') | ForEach-Object { '/reference:' + (Join-Path $fx "WPF/$_") }
& "$fx\csc.exe" /nologo /platform:x64 /target:exe /r:System.Xaml.dll "/r:$app\InfinityTube.exe" @refs "/out:$app\UpdateProbe.exe" UpdateProbe.cs
if($LASTEXITCODE){throw 'compile'}
Push-Location $app
try{ & .\UpdateProbe.exe | Tee-Object -FilePath ../update-ui-test.txt; if($LASTEXITCODE){throw 'ui'}}finally{Pop-Location; Move-Item -LiteralPath "$app\UpdateProbe.exe" -Destination "$app\..\UpdateProbe.exe" -Force}
