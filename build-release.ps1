# Builds the submission artefacts:
#   1. runs the unit tests
#   2. publishes a standalone Accretion.exe (no .NET install needed) to .\dist\Accretion
#   3. optionally zips everything for Blackboard:  .\build-release.ps1 -Zip -GroupName "Group01"
param(
    [switch]$Zip,
    [string]$GroupName = "GroupXX"
)

$ErrorActionPreference = "Stop"
Set-Location $PSScriptRoot

Write-Host "== Running unit tests" -ForegroundColor Cyan
dotnet test .\tests\Accretion.Tests\Accretion.Tests.csproj -c Release
if ($LASTEXITCODE -ne 0) { throw "Unit tests failed." }

Write-Host "== Publishing standalone executable" -ForegroundColor Cyan
$dist = Join-Path $PSScriptRoot "dist\Accretion"
if (Test-Path $dist) { Remove-Item $dist -Recurse -Force }
dotnet publish .\src\Accretion.Wpf\Accretion.Wpf.csproj -c Release -o $dist
if ($LASTEXITCODE -ne 0) { throw "Publish failed." }
Copy-Item .\README.md $dist
Write-Host "Standalone game: $dist\Accretion.exe" -ForegroundColor Green

if ($Zip) {
    Write-Host "== Creating submission zip" -ForegroundColor Cyan
    $stage = Join-Path $PSScriptRoot "dist\submission"
    if (Test-Path $stage) { Remove-Item $stage -Recurse -Force }
    New-Item -ItemType Directory $stage | Out-Null

    # Visual Studio solution (sources only, no bin/obj)
    $src = Join-Path $stage "VisualStudioProject"
    robocopy $PSScriptRoot $src /E /XD bin obj dist .vs .git .claude TestResults /XF *.user /NFL /NDL /NJH /NJS | Out-Null
    # robocopy exit codes 0-7 mean success (1 = files copied); 8+ is a failure.
    if ($LASTEXITCODE -ge 8) { throw "Copying the project failed (robocopy exit code $LASTEXITCODE)." }

    Copy-Item $dist (Join-Path $stage "StandalonePlayable") -Recurse

    foreach ($extra in @("Report.pdf", "Demo.mp4")) {
        if (Test-Path $extra) { Copy-Item $extra $stage }
        else { Write-Warning "$extra not found in the project folder - add it before submitting." }
    }

    $zipPath = Join-Path $PSScriptRoot "dist\$GroupName.zip"
    if (Test-Path $zipPath) { Remove-Item $zipPath }
    Compress-Archive -Path (Join-Path $stage "*") -DestinationPath $zipPath
    Write-Host "Submission zip: $zipPath" -ForegroundColor Green
}

exit 0
