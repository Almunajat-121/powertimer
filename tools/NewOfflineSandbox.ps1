# Buat konfigurasi lokal tanpa memasang atau menjalankan Windows Sandbox.
$ErrorActionPreference = 'Stop'
$artifacts = Join-Path (Split-Path -Parent $PSScriptRoot) 'artifacts'
$name = 'PowerTimer-Simulasi-win-x64.zip'
$source = Join-Path $artifacts $name
$hash = (Get-FileHash -LiteralPath $source -Algorithm SHA256).Hash
$inputDir = Join-Path $artifacts ('offline-' + [Guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Path $inputDir | Out-Null
Copy-Item -LiteralPath $source -Destination $inputDir
$archive = Join-Path $inputDir $name
if ((Get-FileHash -LiteralPath $archive -Algorithm SHA256).Hash -ne $hash) {
    throw 'Paket berubah saat disalin. Ulangi setelah build selesai.'
}

$command = @'
powershell.exe -NoProfile -Command "$ErrorActionPreference='Stop'; $zip='C:\PowerTimerInput\PowerTimer-Simulasi-win-x64.zip'; if ((Get-FileHash -LiteralPath $zip -Algorithm SHA256).Hash -ne 'PACKAGE_HASH') { throw 'Hash paket berbeda' }; Expand-Archive -LiteralPath $zip -DestinationPath C:\PowerTimer; if (Test-Path C:\PowerTimer\PowerTimer.Windows.dll) { throw 'Adapter daya terdeteksi' }; Start-Process C:\PowerTimer\PowerTimer.exe -ArgumentList '--simulate --test-profile'"
'@
$config = [xml]@'
<Configuration>
  <Networking>Disable</Networking>
  <ClipboardRedirection>Disable</ClipboardRedirection>
  <MappedFolders>
    <MappedFolder>
      <HostFolder />
      <SandboxFolder>C:\PowerTimerInput</SandboxFolder>
      <ReadOnly>true</ReadOnly>
    </MappedFolder>
  </MappedFolders>
  <LogonCommand><Command /></LogonCommand>
</Configuration>
'@
$config.Configuration.MappedFolders.MappedFolder.HostFolder = $inputDir
$config.Configuration.LogonCommand.Command = $command.Replace('PACKAGE_HASH', $hash)
$path = Join-Path $artifacts 'PowerTimer-Offline.wsb'
$config.Save($path)
Get-Item -LiteralPath $path
