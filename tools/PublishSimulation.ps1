# Bangun paket simulasi lokal. Jalankan dari akar repositori.
$ErrorActionPreference = 'Stop'
. "$PSScriptRoot\UseProjectSdk.ps1"
$root = Split-Path -Parent $PSScriptRoot
$artifacts = Join-Path $root 'artifacts'
$folder = Join-Path $artifacts ('simulation-' + [Guid]::NewGuid().ToString('N'))
dotnet publish "$root\src\PowerTimer\PowerTimer.csproj" -c Release -r win-x64 --self-contained true -m:1 `
    -p:EnableWindowsPower=false -p:DebugType=None --artifacts-path "$root\.tools\portable-build" -o $folder
if ($LASTEXITCODE) { throw 'Pembuatan paket gagal.' }
if ((Test-Path "$folder\PowerTimer.Windows.dll") -or
    (Select-String -LiteralPath "$folder\PowerTimer.deps.json" -SimpleMatch 'PowerTimer.Windows/')) {
    throw 'Adapter daya terdeteksi. Paket tidak dibuat.'
}
$zip = Join-Path $artifacts 'PowerTimer-Simulasi-win-x64.zip'
$temp = $folder + '.zip'
[System.IO.Compression.ZipFile]::CreateFromDirectory($folder, $temp)
Move-Item -LiteralPath $temp -Destination $zip -Force
Get-FileHash -LiteralPath $zip -Algorithm SHA256
