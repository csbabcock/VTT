# Active task: F-01 - fresh compile and EditMode baseline

Status: Complete; baseline passed. Updated 2026-12-12.
Scope: compile and full EditMode baseline only; no gameplay implementation or upgrades.

## Verified environment and preservation

- Project: D:/Projects/VTT; HEAD d54a4003976b97234bea96bcc1069bc48db5f8db.
- Editor: 6000.7.0a6 (b5c7d4d317b3); CLI 1.3.0, confirmed current by self-update --check.
- No Editor was open before launch: Pipeline status had no instances; process inspection
  found CLI/MCP helpers only. The single batch Editor exited after testing.
- Existing animation metadata, package files (including Pipeline 1.0.1), guide, roadmap
  and untracked planning/tooling files were preserved. No commits or staging.
- Unity reserialized LiberationSans SDF.asset during testing. Saved the generated copy
  in the evidence directory, then restored the exact pre-run SHA256 (including LF).
  Editor/package pins and all other existing files are unchanged except the three
  intentional documentation updates: this handoff, ROADMAP and PROJECT_HEALTH.

## Fresh validation

Evidence directory: `Logs/F-01-20261212-1136/` (ignored, local only).
Started 2026-12-12 06:34:20 -05:00; completed 06:35:11 -05:00; CLI exit 0.

```powershell
unity test D:/Projects/VTT --mode EditMode --output D:/Projects/VTT/Logs/F-01-20261212-1136/editmode-results.xml --timeout 600 --format json -- -logFile D:/Projects/VTT/Logs/F-01-20261212-1136/editor.log
```

- Fresh incremental compilation succeeded: ScriptCompilationBuildProgram and Bee exit 0;
  Tundra build success; script compilation 7.137520 seconds. No C# compiler errors.
  This was not a clean-cache rebuild.
- Full unfiltered EditMode suite: **267 total, 267 passed, 0 failed, 0 skipped,
  0 inconclusive**, GameCore.Tests.EditMode.dll. XML execution 11:35:07-11:35:08 UTC,
  duration 1.3954926 seconds. Editor explicitly reports test completion and exit 0.
- Artifacts: `editor.log`, `editmode-results.xml`, `cli-result.json`, `completion.json`,
  `worktree-before.json`, `preservation-check.json`, `git-status-before.txt`.
- Inventory: `Logs/DevelopmentHarness/snapshot-20261212-113348-445.json`.
  Snapshot is inventory only, not test evidence.
- Guidance used: official using-unity index, unity-cli.md and references/build-run-test.md;
  repository CODEX_SETUP.md and DEVELOPMENT_HARNESS.md.

## Findings and next step

No launch, compile or assertion blockers. Non-blocking diagnostics include licensing
client validation (entitlements subsequently resolved), D3D12 info-queue lookup,
ILPP duplicate hint paths, Cinemachine HDRP sample asmref/partial-class messages,
and Mono/debugger shutdown messages. Preserve logs; none prevented this baseline.
No gameplay defect or repair is established by these diagnostics.

Next authorized slice, when requested: F-02 Windows build and actual host/client
connectivity smoke per [IMPLEMENTATION_PLAN](IMPLEMENTATION_PLAN.md). No Windows build,
PlayMode, UI, network replication or six-user encounter was verified by F-01.
Do not begin F-02 or new gameplay features on the strength of this handoff alone.
Planning context: [archive](tasks/2026-12-11-party-planning-complete.md).

## Fixed requirements

- Five level-9 characters plus DM, Windows PC; leveling deferred.
- 2014 rules for everything except Rowan's supplied published Artificer class and
  Cartographer subclass. The exception does not extend to 2024 spells/feats/equipment.
- Changing preparations is required, with class-appropriate lists and resources.
- Nine named homebrew item effects are deferred; reusable item definitions/authoring
  remain planned. See PARTY_FEATURE_COVERAGE.md for exact exclusions.
- Independent inventory, map representation and durability capabilities must compose
  into a lootable, visible, destroyable chest. No DOTS/ECS migration is required.
- ALL six systems gate the first group encounter: complete sheets, inventory,
  interactable objects, animated attacks, spell FX and combat. Manual adjudication
  cannot replace a missing system.
