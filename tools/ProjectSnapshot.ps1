[CmdletBinding()]
param()

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path -Parent $PSScriptRoot
if (-not (Test-Path -LiteralPath (Join-Path $projectRoot 'ProjectSettings/ProjectVersion.txt'))) {
    throw 'Run the snapshot script from its VTT tools directory.'
}

function Get-RelativeFiles([string] $Folder, [string] $Filter) {
    $directory = Join-Path $projectRoot $Folder
    if (Test-Path -LiteralPath $directory) {
        Get-ChildItem -LiteralPath $directory -Recurse -File -Filter $Filter |
            ForEach-Object { $_.FullName.Substring($projectRoot.Length + 1).Replace('\', '/') } |
            Sort-Object
    }
}

Push-Location -LiteralPath $projectRoot
try {
    $gitStatus = @(& git status --short)
    if ($LASTEXITCODE -ne 0) { throw 'git status failed; snapshot was not generated.' }
    $commit = & git rev-parse HEAD
    if ($LASTEXITCODE -ne 0) { throw 'git rev-parse failed; snapshot was not generated.' }
    $tests = @(Get-RelativeFiles 'Assets/Tests' '*.cs')
    $report = [ordered]@{
        schemaVersion = 1
        capturedUtc = [DateTime]::UtcNow.ToString('o')
        projectRoot = $projectRoot
        commit = $commit
        worktreeStatus = $gitStatus
        evidence = 'Filesystem/source inventory only. No compilation, test discovery, tests or runtime verification performed.'
        editorVersion = (Get-Content -LiteralPath 'ProjectSettings/ProjectVersion.txt' -Raw).Trim()
        dependencies = (Get-Content -LiteralPath 'Packages/manifest.json' -Raw | ConvertFrom-Json).dependencies
        buildSettings = (Get-Content -LiteralPath 'ProjectSettings/EditorBuildSettings.asset' -Raw)
        scenes = @(Get-RelativeFiles 'Assets/Scenes' '*.unity')
        assemblies = @(Get-RelativeFiles 'Assets' '*.asmdef')
        sourceFiles = @((Get-RelativeFiles 'Assets/Scripts' '*.cs'); (Get-RelativeFiles 'Assets/UI' '*.cs'); (Get-RelativeFiles 'Assets/Editor' '*.cs'))
        testSourceFiles = $tests
        testSourceFileCount = $tests.Count
        characterTemplateFiles = @(Get-RelativeFiles 'Assets/StreamingAssets/Characters' '*.json')
    }
    $outputDirectory = Join-Path $projectRoot 'Logs/DevelopmentHarness'
    New-Item -ItemType Directory -Force -Path $outputDirectory | Out-Null
    $outputPath = Join-Path $outputDirectory ('snapshot-' + [DateTime]::UtcNow.ToString('yyyyMMdd-HHmmss-fff') + '.json')
    $report | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath $outputPath -Encoding utf8
    Write-Output $outputPath
}
finally {
    Pop-Location
}
