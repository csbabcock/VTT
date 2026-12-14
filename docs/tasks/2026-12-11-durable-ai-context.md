# Active task: durable AI development context

- Status: complete
- Updated: 2026-12-11 (America/New_York)
- Baseline: d54a400. Existing dirty work includes idle animation metadata, package
  manifest/lock, AI_ASSISTANT_GUIDE and ROADMAP; existing untracked setup/harness files
  include AGENTS.md, .agents, CODEX_SETUP, FIRST_PLAYABLE, CAPABILITY_MAP,
  DEVELOPMENT_HARNESS and tools. Preserve these; they are not disposable scaffolding.

## Goal and acceptance

Reduce lost task context and repeated discovery/tweaking costs during long AI sessions.
The user selected AI workflow and project knowledge as the harness focus and asked to
use helpful Unity skills. A future chat must find the current goal, corrections, source
entry points, actual validation and next action without reading the previous transcript.

- Root instructions point to a durable handoff.
- Resume protocol checks handoff freshness against source and Git.
- Iteration workflow records reproducible acceptance criteria and consequential attempts.
- Template and current handoff exist; documentation links and diffs are checked.

## Constraints and user corrections

Keep this work in AI guidance/docs. Gameplay baseline remains unverified. Use existing
Unity tooling and test infrastructure. Do not add runtime debug UI or a new framework.
Keep the handoff concise and save at meaningful milestones before context is exhausted.

## Relevant files and entry points

- AGENTS.md: discovery and checkpoint requirements.
- docs/DEVELOPMENT_HARNESS.md: resume, iteration and context-budget workflows.
- docs/TASK_TEMPLATE.md: reusable checkpoint structure.
- docs/AI_ASSISTANT_GUIDE.md: targeted resumption versus full project review.
- docs/CAPABILITY_MAP.md: source-backed feature inventory and authority/identity gaps.

## Current state

Added the handoff/template and updated AGENTS, DEVELOPMENT_HARNESS and AI_ASSISTANT_GUIDE.
Existing snapshot tooling is unchanged. Changes are uncommitted.

## Reproduction and validation

Prior harness setup successfully generated a snapshot: 237 source files, 56 test/support
files, 3 scenes, 4 assemblies, 4 character templates. This is inventory, not test results.
No Editor was running during that check. On 2026-12-11, local Markdown links and
whitespace checks passed for all five changed/new guidance files; git diff --check
also passed. No gameplay tests were run for these documentation-only changes.

## Attempts worth remembering

None for this documentation task. For later gameplay tasks, preserve observed unsuccessful
approaches here rather than rediscovering them after compaction.

## Exact next action

On the next substantial task, archive this completed handoff if useful and replace its
contents using TASK_TEMPLATE. Define observable acceptance and a repeatable check before
implementation. Future gameplay priorities remain in FIRST_PLAYABLE; do not automatically
start implementing them as part of this completed harness task.
