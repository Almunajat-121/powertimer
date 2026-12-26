param([switch]$Offline)

$ErrorActionPreference = 'Stop'
. "$PSScriptRoot\UseProjectSdk.ps1"
$root = Split-Path -Parent $PSScriptRoot
$build = Join-Path $root '.tools\portable-power-build'
$folder = Join-Path $root 'artifacts\PowerTimer-Portable-win-x64'
$options = @()
if ($Offline) {
    # Hindari unduhan paket tambahan untuk penganalisis ILLink.
    $options = @('--source', "$root\.tools\packages", '-p:EnableSingleFileAnalyzer=false')
}

dotnet publish "$root\src\PowerTimer\PowerTimer.csproj" -c Release -r win-x64 --self-contained true -m:1 `
    -p:EnableWindowsPower=true -p:PortablePower=true -p:PublishSingleFile=true `
    -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true `
    -p:DebugType=None --artifacts-path $build -o $folder @options
if ($LASTEXITCODE) { throw 'Pembuatan paket portable gagal.' }

$exe = Join-Path $folder 'PowerTimer.exe'
if (!(Test-Path -LiteralPath $exe -PathType Leaf) -or (Get-ChildItem -LiteralPath $folder -File | Where-Object Name -ne PowerTimer.exe)) {
    throw 'Hasil publikasi harus berupa satu berkas PowerTimer.exe.'
}
Get-FileHash -LiteralPath $exe -Algorithm SHA256
