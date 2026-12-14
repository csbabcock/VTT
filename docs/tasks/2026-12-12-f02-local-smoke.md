# Active task: F-02 - Windows build and local connectivity smoke

Status: Partial; moving on requested, next task awaiting clarification. Updated 2026-12-12.
User restricted checks to this PC, then stopped Computer Use and said it was good to move on.
That feedback does not establish unobserved connection or replication results.

## Scope and verified state

- HEAD d54a4003976b97234bea96bcc1069bc48db5f8db; pinned Editor 6000.7.0a6
  (b5c7d4d317b3), CLI 1.3.0. Existing animation metadata, package changes
  (Pipeline 1.0.1), documentation and untracked guidance preserved.
- F-01 passed compile and all 267 EditMode tests; archived in
  [F-01 evidence](tasks/2026-12-12-f01-baseline-passed.md).
- No Editor was open at build launch. One batch Editor built and exited 0.
- Twenty font/rendering assets were reserialized by the build. Generated copies
  retained under Logs/F-02-20261212/build-generated-assets; restored to exact
  pre-build SHA256 values. No gameplay changes, package upgrades, commits or staging.

## Evidence

```powershell
unity build D:/Projects/VTT --target StandaloneWindows64 --output D:/Projects/VTT/Builds/F-02-20261212/VTT.exe --allow-dirty-build --timeout 1200 --log-file D:/Projects/VTT/Logs/F-02-20261212/build.log --no-tail --format json
```

Editor started 2026-12-12 11:37:34 UTC; command completed 11:42:15 UTC, exit 0.
Log explicitly says Build Finished, Result: Success. Executable exists at the
output path with MainMenu and Playground enabled in build settings.
Build/provenance and logs are local ignored artifacts; do not publish raw logs
without checking them for command-line credentials.

Evidence directory: Logs/F-02-20261212. Includes build-result.json,
build-completion.json, build.log, worktree-before.json, restored-assets.json,
host-startup.log, client-interactive.log. Build provenance is beside VTT.exe.

Observed via standalone UI: main menu rendered; selected Playground; Start Hosting
loaded the scene with DM controls. UDP endpoint 127.0.0.1:7777 belonged to host PID
17460. A second interactive instance launched, but client selection/join and
position/turn/HP agreement were not verified. Latest client log shows shutdown.
Remote PC testing is deferred by user instruction.

## Findings, limitations and next step

- F-02-D1: packaged ruleset directory missing. RulesetContentService.cs:42 uses
  Application.dataPath/GameData/Rulesets/DnD5e; standalone logs warn at startup and
  LoadContent returns early at lines 84-87. Build StreamingAssets contains Characters,
  not the ruleset catalogs. Reproduce by launching the untouched build and checking
  the player log. Follow-up: package catalogs and resolve their runtime location,
  with focused path/content tests and standalone revalidation.
- Host currently listens on loopback. NetworkSessionLauncher.ConfigureTransport
  calls SetConnectionData(address, port) with default 127.0.0.1; remote listening
  still needs explicit verification/configuration before a real-PC rehearsal.
- Stripped/unsupported postprocessing shader warnings also appear in player logs;
  no visible menu/scene failure was established from them.
- Desktop activation initially failed; user focused VTT and hosting then worked.
  Computer Use stopped via physical Escape before client joining. Do not repeat
  that automation without renewed instruction.
- No fresh EditMode run needed for this build-only investigation; no source changed.
- User's last message ended at "move on with". Clarification pending: F-03 authority
  slice versus the packaged ruleset defect. No new gameplay implementation started.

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
