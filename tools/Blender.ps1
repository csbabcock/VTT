param(
    [ValidateSet('Open','Status','Run','Inspect')]
    [string]$Action = 'Status',
    [string]$File,
    [string]$Code,
    [int]$TimeoutSeconds = 45
)
$ErrorActionPreference = 'Stop'
$base = Join-Path $env:LOCALAPPDATA 'VTT\BlenderLive'
$pointer = Join-Path $base 'session'
$session = $null
if (Test-Path -LiteralPath $pointer) {
    $session = Join-Path $base ([guid](Get-Content -LiteralPath $pointer -Raw)).ToString()
    $owner = Get-Process -Id ([int](Get-Content -LiteralPath "$session\pid")) -ErrorAction SilentlyContinue
    if ($owner.ProcessName -ne 'blender') { $session = $null }
}
if ($Action -in 'Open','Inspect') {
    $exe = $env:BLENDER_EXE
    if (!$exe) {
        $exe = (Get-ChildItem "$env:ProgramFiles\Blender Foundation\Blender *\blender.exe" |
            Sort-Object { $_.VersionInfo.FileVersionRaw } -Descending | Select-Object -First 1).FullName
    }
    if (!$exe) { throw 'Set BLENDER_EXE to the full path of blender.exe.' }
    if ($File) {
        $File = (Get-Item -LiteralPath $File).FullName
        if ([IO.Path]::GetExtension($File) -ne '.blend') { throw 'Expected a .blend file.' }
    }
    if ($Action -eq 'Inspect') {
        if (!$File) { throw 'Inspect requires -File.' }
        & $exe -b --factory-startup -Y $File --python-exit-code 1 --python-expr "import bpy,json; print(json.dumps(dict(file=bpy.data.filepath, objects=len(bpy.context.scene.objects), actions=list(bpy.data.actions.keys()))))"
        if ($LASTEXITCODE) { throw 'Blender inspection failed.' }
        return
    }
    if ($session) { throw 'Already connected. Use Status or close the connected window first.' }
    $id = [guid]::NewGuid().ToString()
    $session = Join-Path $base $id
    New-Item -ItemType Directory -Path $session | Out-Null
    $arguments = @('-Y')
    if ($File) { $arguments += ('"{0}"' -f $File) }
    $arguments += @('--python', ('"{0}\BlenderLive.py"' -f $PSScriptRoot), '--', ('"{0}"' -f $session))
    $process = Start-Process -FilePath $exe -ArgumentList $arguments -PassThru
    $deadline = (Get-Date).AddSeconds($TimeoutSeconds)
    while (!(Test-Path -LiteralPath "$session\pid")) {
        if ($process.HasExited -or (Get-Date) -gt $deadline) { throw 'Blender bridge failed to start.' }
        Start-Sleep -Milliseconds 150
    }
    Set-Content -LiteralPath $pointer -Value $id -NoNewline
}
if (!$session) { throw 'No connected window. Run .\tools\Blender.ps1 Open first.' }
if ($Action -ne 'Run') { $Code = 'pass' }
if (!$Code) { throw 'Run requires -Code.' }
$key = Join-Path $session ([guid]::NewGuid().ToString())
Set-Content -LiteralPath "$key.writing" -Value $Code -Encoding utf8
[IO.File]::Move("$key.writing", "$key.request")
$deadline = (Get-Date).AddSeconds($TimeoutSeconds)
while (!(Test-Path -LiteralPath "$key.reply")) {
    if ((Get-Date) -gt $deadline) {
        [IO.File]::Delete("$key.request")
        throw 'No reply. A running operation may still finish. Check Blender before retrying.'
    }
    Start-Sleep -Milliseconds 100
}
$result = Get-Content -LiteralPath "$key.reply" -Raw -Encoding utf8 | ConvertFrom-Json
Remove-Item -LiteralPath "$key.reply"
if ($result.error) { throw $result.error }
$result | ConvertTo-Json -Depth 5
