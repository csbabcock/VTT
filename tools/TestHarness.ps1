# Read-only smoke check for the project instructions. Run from any directory.
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$skill = '.agents/skills/vtt-check-in/SKILL.md'
$files = @('AGENTS.md', 'docs/ACTIVE_TASK.md', 'docs/TASK_TEMPLATE.md',
    'docs/DEVELOPMENT_HARNESS.md', 'docs/AI_ASSISTANT_GUIDE.md', 'docs/CODEX_SETUP.md', $skill)
$links = 0
foreach ($name in $files) {
    $path = Join-Path $root $name
    $body = Get-Content -Raw -Encoding UTF8 -LiteralPath $path
    if ([string]::IsNullOrWhiteSpace($body)) { throw "Empty file $name" }
    if ($name -eq 'docs/ACTIVE_TASK.md') {
        $words = [regex]::Matches($body, '\S+').Count
        if ($words -gt 600 -or [regex]::Matches($body, '(?m)^# ').Count -ne 1) {
            throw "Keep one task heading and at most 600 words. Found $words words. Archive prior notes under docs/tasks/."
        }
    }
    if ($name -eq $skill -and $body -notmatch '^---\r?\nname: vtt-check-in\r?\ndescription: [^\r\n]+\r?\n---') {
        throw "Check name and description in $skill"
    }
    # Relative inline Markdown file links only. Ignore URL schemes and section fragments.
    foreach ($match in [regex]::Matches($body, '\]\(([^)#]+)(?:#[^)]*)?\)')) {
        $target = $match.Groups[1].Value
        if ($target -match '^[a-z]+:') { continue }
        if (!(Test-Path -LiteralPath (Join-Path (Split-Path -Parent $path) $target))) {
            throw "Broken link in $name to $target"
        }
        $links++
    }
}
"OK. $words/600 handoff words, $links local links, check-in skill header."
