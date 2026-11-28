# Box3D for Windows: .\build-box3d-windows.ps1 [-Architecture x64] [-BuildType Release]  ->  libs\windows\<arch>\<release|debug>\box3d.dll
param([string]$Architecture = "x64", [string]$BuildType = "Release")
$ErrorActionPreference = "Stop"
$Box3DDir = Split-Path -Parent (Split-Path -Parent $MyInvocation.MyCommand.Path)
$BuildDir = Join-Path $Box3DDir "build-windows-$Architecture"
$Validate = if ($BuildType -eq "Debug") { "ON" } else { "OFF" }
cmake -S $Box3DDir -B $BuildDir -A $Architecture -DBUILD_SHARED_LIBS=ON -DBOX3D_SAMPLES=OFF -DBOX3D_UNIT_TESTS=OFF `
    -DBOX3D_BENCHMARKS=OFF -DBOX3D_DOCS=OFF -DBOX3D_VALIDATE="$Validate"
if ($LASTEXITCODE -ne 0) { exit 1 }
cmake --build $BuildDir --config $BuildType --target box3d
if ($LASTEXITCODE -ne 0) { exit 1 }
$Dll = Get-ChildItem -Path $BuildDir -Recurse -Filter "box3d.dll" | Select-Object -First 1
if (-not $Dll) { Write-Host "box3d.dll not found"; exit 1 }
$Out = Join-Path $Box3DDir "libs\windows\$Architecture\$($BuildType.ToLower())"
New-Item -ItemType Directory -Force -Path $Out | Out-Null
Copy-Item $Dll.FullName $Out -Force
Write-Host "Copied $($Dll.FullName) to $Out"
