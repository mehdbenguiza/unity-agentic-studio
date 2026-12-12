<#
.SYNOPSIS
  Installs the agentic template into a Unity project without overwriting anything.
.EXAMPLE
  ./scripts/install.ps1 -Project "C:\Games\MyUnityGame" -AddPackage
#>
param(
    [Parameter(Mandatory = $true)][string]$Project,
    [switch]$AddPackage
)
$ErrorActionPreference = 'Stop'
$Repo = Split-Path -Parent $PSScriptRoot
$Template = Join-Path $Repo 'template'
if (-not (Test-Path (Join-Path $Project 'ProjectSettings/ProjectVersion.txt'))) {
    throw "Not a Unity project (no ProjectSettings/ProjectVersion.txt): $Project"
}

$copied = 0; $side = 0
Get-ChildItem -Path $Template -Recurse -File -Force | ForEach-Object {
    $rel = $_.FullName.Substring($Template.Length).TrimStart('\', '/')
    $dst = Join-Path $Project $rel
    New-Item -ItemType Directory -Force -Path (Split-Path -Parent $dst) | Out-Null
    if (Test-Path $dst) {
        if ((Get-FileHash $_.FullName).Hash -ne (Get-FileHash $dst).Hash) {
            Copy-Item $_.FullName "$dst.agentic-new"; $side++
            Write-Host "  exists, wrote $rel.agentic-new"
        }
    } else {
        Copy-Item $_.FullName $dst; $copied++
    }
}
Write-Host "Template: $copied file(s) copied, $side side-by-side copies (*.agentic-new) to merge by hand."

if ($AddPackage) {
    $manifest = Join-Path $Project 'Packages/manifest.json'
    $text = Get-Content $manifest -Raw
    if ($text -match '"com\.agentic-studio\.unity-tools"') {
        Write-Host 'Package already in manifest.json.'
    } else {
        Copy-Item $manifest "$manifest.bak-agentic"
        $pkg = 'file:' + ((Join-Path $Repo 'packages/com.agentic-studio.unity-tools') -replace '\\', '/')
        $regex = [regex]'"dependencies"\s*:\s*\{'
        $m = $regex.Match($text)
        if (-not $m.Success) { Write-Host 'No "dependencies" block found; manifest.json left unchanged.'; exit 1 }
        # Trailing comma only if the block is not empty, so a one-line or empty manifest stays valid JSON.
        $after = $text.Substring($m.Index + $m.Length).TrimStart()
        $comma = if ($after.StartsWith('}')) { '' } else { ',' }
        $text = $text.Substring(0, $m.Index + $m.Length) + "`n    `"com.agentic-studio.unity-tools`": `"$pkg`"$comma" + $text.Substring($m.Index + $m.Length)
        [System.IO.File]::WriteAllText($manifest, $text, (New-Object System.Text.UTF8Encoding($false)))
        Write-Host 'Added com.agentic-studio.unity-tools to manifest.json (backup: manifest.json.bak-agentic).'
    }
}
Write-Host 'Bash is required for the hooks: on Windows, install Git for Windows (Git Bash).'
Write-Host 'Next: fill in CLAUDE.md, .claude/rules/project-context.md and .claude/hooks/config.sh.'
