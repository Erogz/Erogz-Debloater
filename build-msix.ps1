param()

# Builds the Microsoft Store MSIX package (x64) from the unpackaged WinUI 3 app.
# The package is unsigned: the Store signs it. The Store build uses the asInvoker
# manifest from msix\app.manifest and skips the GitHub update check at runtime.

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$project = Join-Path $root "src\ErogzDebloater.App\ErogzDebloater.App.csproj"
$msixDir = Join-Path $root "msix"
$distDir = Join-Path $root "dist"
$stageDir = Join-Path $distDir "msix-stage"

$props = Get-Content (Join-Path $root "Directory.Build.props") -Raw
$version = [regex]::Match($props, '<Version>([^<]+)</Version>').Groups[1].Value
if (-not $version) {
    throw "Could not read the application version."
}

if (-not (Test-Path (Join-Path $msixDir "Assets\StoreLogo.png"))) {
    throw "MSIX assets are missing. Run: python tools\make_msix_assets.py"
}

Remove-Item $stageDir -Recurse -Force -ErrorAction SilentlyContinue
New-Item -ItemType Directory $stageDir | Out-Null

$manifest = Get-Content (Join-Path $msixDir "Package.appxmanifest") -Raw
$manifest = $manifest -replace '(?m)(<Identity\b[^>]*\bVersion=")[^"]+(")', ('${1}' + $version + '.0${2}')
$stagedManifest = Join-Path $stageDir "Package.appxmanifest"
Set-Content $stagedManifest $manifest -Encoding UTF8

$appOut = Join-Path $stageDir "app"
$packageOut = Join-Path $stageDir "out"

dotnet publish $project -c Release -o $appOut `
    -p:WindowsPackageType=MSIX `
    -p:EnableMsixTooling=true `
    -p:PublishAppxPackage=true `
    -p:AppxPackageSigningEnabled=false `
    -p:AppxManifestFile=$stagedManifest `
    -p:AppxPackageDir=$packageOut `
    -p:PublishReadyToRun=true
if ($LASTEXITCODE -ne 0) {
    throw "Application publish failed."
}

$built = Get-ChildItem $packageOut -Recurse -Filter "*.msix" | Select-Object -First 1
if (-not $built) {
    throw "No MSIX package was produced."
}

$output = Join-Path $distDir "ErogzDebloater-$version.msix"
Copy-Item $built.FullName $output -Force

$package = Get-Item $output
Write-Host ""
Write-Host "Version: $version"
Write-Host "MSIX:    $output"
Write-Host "Size:    $([math]::Round($package.Length / 1MB, 1)) MB"
