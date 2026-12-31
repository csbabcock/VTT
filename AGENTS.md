# VTT project instructions

Work from the Git root. Before edits check `git status --short` and relevant diffs.
Preserve unrelated changes. Current user instructions set scope. Verify saved claims
against source. Handoffs grant no authorization.

Default to medium effort and one independently testable task per chat. Stop after
each testable step to verify it. Finish the requested scope before starting another
task. Make design decisions independently and explain consequential choices at
handoff. Ask only when a missing answer materially changes the outcome.

## Choose the shortest applicable route

- Read only docs relevant to the task. Do not open linked history files unless asked.
  Filter verbose output to failures and brief result counts.
- Specific request or follow-up — go directly to the owning code and nearest test.
  Search with `rg` in owned folders. Read bounded sections and avoid
  reloading unchanged context. No routine inventory or project review.
- Resume — read [current task](docs/ACTIVE_TASK.md), check HEAD and listed changes,
  then continue the requested step.
- Planning — consult the current direction in [plan](docs/IMPLEMENTATION_PLAN.md),
  top of [roadmap](docs/ROADMAP.md) and relevant [release gates](docs/FIRST_PLAYABLE.md).
  Build one connected example per pillar first. DM corrections remain available.
  All six systems are required for the Windows group encounter.
- Status review — use $vtt-check-in. Use [capability map](docs/CAPABILITY_MAP.md)
  for unknown entry points and [harness](docs/DEVELOPMENT_HARNESS.md) by section as needed.
- Work solo by default. Delegate substantial independent work when it saves time
  or improves correctness enough to justify the cost. At most two concurrent
  subagents, no nesting. Show each agent's task and status in chat on changes.
  See [scope rules](docs/DEVELOPMENT_HARNESS.md#subagents).

## Implement and verify

- Define the observable outcome and a repeatable check before substantial edits.
  Trace the nearest working example through input, authority and view. Fix the
  shared cause across affected consumers. Preserve unrelated behavior and user
  corrections. Compare the same scenario after edits. After two ineffective attempts,
  improve reproduction or instrumentation before another change.
- Apply relevant [architecture sections](docs/ARCHITECTURE_STANDARDS.md). Plain C#
  rules, thin Unity adapters, MVP for nontrivial UI, existing GameCore domains and
  assembly boundaries. Isolate D&D rules. Preserve serialization and network compatibility.
  Reuse TargetingSession for aimed actions. Keep eligibility, costs and effects outside it.
  Host validates ownership, permissions, turn and costs. Avoid speculative frameworks.
- Preserve GUIDs and .meta files. Use Unity operations for asset moves. Leave generated
  files, vendor code and pinned versions alone. For live Editor work prefer Unity
  CLI/Pipeline and load their skills only then. Check `unity status --format json`,
  target this root with `--project-path` and never
  run another batch Editor on an open project. See [setup](docs/CODEX_SETUP.md).
- For logic, start with a failing EditMode regression test when practical.
  Run related tests while iterating and the full applicable suite once before
  handoff. Check lifecycle in PlayMode, inspect UI and motion visually, and
  verify replication and rejection with host/client.
  For docs/tooling check links, skills, changed scripts and diff. Report actual results
  and gaps. Broaden tests for integration risks. Review the diff against the
  requested behavior, architecture, compatibility and regression risks.
- For substantial work replace the current checkpoint at meaningful changes and before
  leaving unfinished work. One task, aim for 250 words, maximum 600. Archive useful
  prior details under docs/tasks/. Run `./tools/TestHarness.ps1` after handoff changes.
  Update lasting docs only when facts change.
