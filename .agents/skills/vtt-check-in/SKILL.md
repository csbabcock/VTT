---
name: vtt-check-in
description: Read-only VTT status, architecture and next-task review on request. Use the active handoff for ordinary implementation resumes.
---

# VTT check-in

1. From the VTT root use AGENTS.md once. Check git status --short, recent commits and relevant diffs. Separate committed, local and planned work.
2. Read docs/ACTIVE_TASK.md, the top priority in docs/ROADMAP.md and relevant gates in docs/FIRST_PLAYABLE.md. Search docs/PROJECT_HEALTH.md by topic and date. Inspect only relevant architecture sections, source and tests. Check ownership, MVP, assemblies and host validation where applicable.
3. Report progress, evidence dates, unknowns and concrete risks with file references. Recommend one next action, up to three if useful. Preserve all six release gates even when manual DM corrections are available.
4. Leave files and Unity untouched unless specifically asked for a saved handoff or fresh checks. Follow docs/CODEX_SETUP.md for requested tests. Distinguish startup failures from assertion failures.
