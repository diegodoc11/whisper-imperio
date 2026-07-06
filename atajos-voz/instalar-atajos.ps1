# Compila snippets.exe (atajos de voz para Handy).
# No instala nada: usa el compilador de C# que ya viene incluido en Windows.
$ErrorActionPreference = "Stop"

$csc = Join-Path $env:WINDIR "Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if (-not (Test-Path $csc)) { $csc = Join-Path $env:WINDIR "Microsoft.NET\Framework\v4.0.30319\csc.exe" }
if (-not (Test-Path $csc)) {
    Write-Host "[X] No se encontro el compilador de .NET (deberia venir con Windows)."
    Write-Host "    Pide ayuda en la comunidad Imperio con una captura de esta ventana."
    exit 1
}

& $csc /nologo /target:winexe /out:"$PSScriptRoot\snippets.exe" /r:System.Windows.Forms.dll "$PSScriptRoot\snippets.cs"

if ($LASTEXITCODE -eq 0 -and (Test-Path "$PSScriptRoot\snippets.exe")) {
    Write-Host ""
    Write-Host "[OK] Listo. Se creo:"
    Write-Host "     $PSScriptRoot\snippets.exe"
    Write-Host ""
    Write-Host "Ultimo paso, en Handy:"
    Write-Host "  Ajustes -> Paste method -> External script -> elegir snippets.exe"
    Write-Host "  (instrucciones detalladas en el README de esta carpeta)"
    exit 0
}

Write-Host "[X] Fallo la compilacion. Pide ayuda en la comunidad con una captura de este error."
exit 1
