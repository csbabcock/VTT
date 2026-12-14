# Active task: first-encounter implementation handoff

Updated 2026-12-13. Continue authorized work through `docs/IMPLEMENTATION_PLAN.md`;
the user asked not to stop at slice boundaries. Preserve existing local changes,
asset GUIDs, pinned Editor/packages, and do not stage or commit. Live multiplayer
verification remains explicitly pending.

## Completed slices and evidence

- F-03 host-authoritative attacks: implementation and 301/301 EditMode tests;
  handoff `tasks/2026-12-12-f03-authoritative-attacks.md`.
- F-04 independent actor identity: implementation and 324/324 full EditMode;
  handoff `tasks/2026-12-13-f04-actor-identity.md`.
- F-05 enemy spawn/control/turn lifecycle: implementation and **340/340** full
  EditMode on pinned Unity 6000.7.0a6. Logs: `Logs/F-05/editmode.xml` and
  `Logs/F-05/tests.log`. Enemy authoring, free grid placement, host spawn/remove/
  reset, actor selection, NPC input isolation and defeat handling are covered.
  Single-host runtime integration passed 2026-12-13: two enemies spawned with unique
  actor IDs, host `CanControlEnemy` authorization and local selection passed, turns
  cycled, removing the active actor advanced the turn, and reset restored authored
  HP and spawn position. This found and fixed an authored-HP clamp defect. The manual
  movement/attack UI was not exercised. Focused regression results and full
  scenario are in [F-05 runtime handoff](tasks/2026-12-13-f05-host-runtime.md).
  Remote-client permission/replication and six-user verification remain pending.

## Completed: S-02a character creation and persistence

Safe unique player-file creation, character mapping, visible validation/write
feedback, main-menu refresh/selection, and background choice persistence are
implemented. Runtime rules catalog: 47 backgrounds and 97 typed choices; the build
processor includes the text sources in StreamingAssets. Unity 6000.7.0a6 full
EditMode passed **383/383**. Connected Editor created a character, preserved two
background languages across a Play mode restart/reload, and refreshed/selected it
in the menu. UI capture: `Temp/UIReview/S-02a-background-choice-final.png`.
Standalone packaging and runtime write failure were not verified. Full evidence:
[S-02a handoff](tasks/2026-12-13-s02a-character-creation.md).

## Current slice: S-01a party fixture/source normalization

F-06 real six-user rehearsal remains pending due to its actual-PC/user requirement;
continue independent S-01a mapping without claiming local tests prove multiplayer.

Acceptance from `docs/IMPLEMENTATION_PLAN.md`: one implementation fixture per PC,
retain the original PDF as evidence, and map each catalog entry to selected rules
source, disposition (Automated / Tracked / Deferred / Unresolved), parent task and
acceptance evidence. Keep the confirmed 2014 policy, with Rowan's published
Artificer/Cartographer class/subclass as the only rules-version exception. Nine
named homebrew item effects stay deferred/inert.

Source audit findings:

- Authoritative originals for all five PCs were imported byte-for-byte, SHA-256
  verified, into `Assets/GameData/CharacterSheets/PartyReleaseSource/`. They are
  all level 9, matching the roster target. Rowan had no older bundled copy.
- The older in-project PDFs and JSON templates for Apateon, Gideon, Joan and Sergio
  are stale snapshots: Apateon Bard 8/59 HP, Gideon Paladin 8/76 HP, Joan Cleric
  2/Wizard 6/53 HP, Sergio Fighter 8/76 HP. Preserve them for history; do not bump
  their fields to fabricate current fixtures.
- Existing JSON templates omit inventory, spells/preparation and many features;
  Rowan's loadout/equipped armor and background mapping also need reconciliation.

Five source/target authoring fixtures now exist in `docs/party-fixtures/`; they link
to the retained PDFs and record class levels, sheet snapshots, release policy, and
the four stale-template hashes. Their catalog mapping status is still Pending.
Next: map each catalog feature, item, and spell to selected rules source, disposition,
parent task, and acceptance evidence. Keep unresolved newer-only choices explicit;
do not rewrite runtime templates until that mapping and the open reconciliation
items are recorded.

Fresh inventory after the F-05 runtime fix: `Logs/DevelopmentHarness/snapshot-20261214-024614-876.json`.
HEAD `d54a4003976b97234bea96bcc1069bc48db5f8db`; preserve the deliberate dirty tree,
all pinned versions and the modified LiberationSans asset. Editor is stopped on the
pinned Unity 6000.7.0a6. Avoid recompiles during Play mode: a prior hot reload caused
one MainMenu initialization exception and two Netcode teardown exceptions; clean
start/stop afterward produced no new errors.

## Preserved worktree and constraints

The tree is deliberately dirty with prior package/ruleset work and F-03/F-04/F-05
changes. The modified LiberationSans asset is preserved as found. Initial F-05
status/backups are under `Logs/F-05/before` and `Logs/F-05/git-before.txt`.
Do not clean or revert unrelated files. Prior pinned versions were verified and
must remain unchanged. Live multiplayer and F-05 remote-client permission/replication
remain unverified; F-05 single-host runtime was checked as recorded above. The S-02a
UI was visually inspected in the connected Editor.
