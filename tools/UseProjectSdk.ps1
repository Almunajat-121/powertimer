# Jalankan dengan dot sourcing dari PowerShell agar hanya sesi ini yang berubah.
$root = Split-Path -Parent $PSScriptRoot
$localSdk = Join-Path $root '.tools\dotnet'
if (Test-Path -LiteralPath (Join-Path $localSdk 'dotnet.exe')) {
    $env:DOTNET_ROOT = $localSdk
    if (($env:Path -split ';')[0] -ne $localSdk) {
        $env:Path = "$localSdk;$env:Path"
    }
    $env:DOTNET_CLI_HOME = Join-Path $root '.tools\cli'
    $env:NUGET_PACKAGES = Join-Path $root '.tools\packages'
}
$env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
$env:DOTNET_NOLOGO = '1'
$env:DOTNET_GENERATE_ASPNET_CERTIFICATE = 'false'
$env:DOTNET_ADD_GLOBAL_TOOLS_TO_PATH = 'false'
