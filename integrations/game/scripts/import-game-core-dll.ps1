<#
.SYNOPSIS
    Compila GameCore y copia su DLL al proyecto de Unity.

.DESCRIPTION
    Compila src/game-core/GameCore.csproj (netstandard2.1) y copia GameCore.dll
    a <UnityProject>/Assets/Plugins/GameCore/GameCore.dll para que Unity lo
    detecte como plugin gestionado y pueda usarse desde los scripts del juego.

.PARAMETER UnityProjectPath
    Ruta del proyecto de Unity. Por defecto: integrations/unity/game en la raiz del repo.

.PARAMETER Configuration
    Configuracion de compilacion: Debug o Release. Por defecto: Release.

.PARAMETER NoBuild
    Omite la compilacion y copia la DLL ya existente en bin/<Configuration>/netstandard2.1.

.EXAMPLE
    .\import-game-core-dll.ps1

.EXAMPLE
    .\import-game-core-dll.ps1 -UnityProjectPath "D:\Proyectos\ExoUnity" -Configuration Debug

.EXAMPLE
    .\import-game-core-dll.ps1 -NoBuild
#>
[CmdletBinding()]
param(
    [string]$UnityProjectPath,

    [ValidateSet("Debug", "Release")]
    [string]$Configuration = "Release",

    [switch]$NoBuild
)

$ErrorActionPreference = "Stop"

$repoRoot = (Resolve-Path (Join-Path $PSScriptRoot "..\..\..")).Path
$projectPath = Join-Path $repoRoot "src\game-core\GameCore.csproj"

if (-not $PSBoundParameters.ContainsKey("UnityProjectPath")) {
    $UnityProjectPath = Join-Path $repoRoot "\integrations\unity\game"
}

$unityProject = [System.IO.Path]::GetFullPath($UnityProjectPath)

if (-not (Test-Path -LiteralPath $projectPath -PathType Leaf)) {
    throw "No se encontro el proyecto GameCore en: $projectPath"
}

if (-not (Test-Path -LiteralPath $unityProject -PathType Container)) {
    throw "No se encontro el proyecto de Unity en: $unityProject. Indica su ruta con -UnityProjectPath."
}

$assetsPath = Join-Path $unityProject "Assets"
if (-not (Test-Path -LiteralPath $assetsPath -PathType Container)) {
    throw "La ruta indicada no parece un proyecto de Unity (falta la carpeta Assets): $unityProject"
}

if (-not $NoBuild) {
    if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
        throw "No se encontro el comando 'dotnet'. Instala el SDK de .NET y vuelve a intentarlo."
    }

    Write-Host "Compilando GameCore ($Configuration)..." -ForegroundColor Cyan
    & dotnet build $projectPath -c $Configuration --nologo
    if ($LASTEXITCODE -ne 0) {
        throw "La compilacion de GameCore fallo (codigo de salida: $LASTEXITCODE)."
    }
}

$sourceDll = Join-Path $repoRoot "src\game-core\bin\$Configuration\netstandard2.1\GameCore.dll"
if (-not (Test-Path -LiteralPath $sourceDll -PathType Leaf)) {
    throw "No se encontro la DLL compilada en: $sourceDll. Ejecuta el script sin -NoBuild."
}

$pluginsPath = Join-Path $assetsPath "Plugins\GameCore"
New-Item -ItemType Directory -Force -Path $pluginsPath | Out-Null

$destinationDll = Join-Path $pluginsPath "GameCore.dll"
Copy-Item -LiteralPath $sourceDll -Destination $destinationDll -Force

Write-Host "GameCore.dll importada correctamente:" -ForegroundColor Green
Write-Host "  Origen:  $sourceDll"
Write-Host "  Destino: $destinationDll"
Write-Host "Unity generara el archivo .meta al detectar la DLL en Assets/Plugins/GameCore."
