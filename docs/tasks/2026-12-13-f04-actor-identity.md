# Active task: F-04 - separate actor identity from ownership

Status: Implementation and automated validation complete; live checks pending.
Updated 2026-12-13. User requested continuation after F-03 and prioritizes automated
work. Do not block independent implementation on unavailable multiplayer testing.

## Outcome and scope

Actors have unique session ActorId values independent of OwnerId. Registry lookup,
initiative/current turn, DM row selection/spectating, attack/movement turn checks and
approved movement routing use actor IDs. Ownership remains a permission boundary.
Same-owner actors retain distinct turns, actions, sheets and selection identities.
Turn resets resolve the exact actor. Removal preserves siblings and advances if needed.
Non-player owned actors cannot inherit/overwrite their owner's global character sheet.
Reopening movement no longer refills an exhausted budget. Delayed approvals move their
original actor rather than a newly selected actor.

This is F-04 infrastructure, not the full enemy creation/control workflow (F-05).
Live multiplayer and visual inspection remain pending. Session actor IDs are not
persistent character IDs; all peers must use the updated network layout.

## Relevant source

- Actors/ActorIdentity.cs, IActor.cs, PlayerActor.cs, ActorRegistry.cs: identity,
  binding/unbinding, exact lookup, explicit local selection and ambiguous-owner rejection.
- EncounterMode/Services/EncounterTurnOrderService.cs, EncounterTurnPolicy.cs:
  actor-keyed initiative, turn permission and removal.
- Networking/Runtime/NetworkEncounterSession.cs, NetworkEncounterParticipant.cs,
  NetworkCharacterIdentity.cs/.Attacks.cs, NetworkPlayerController.cs: bind spawned
  identity, check exact actor turn, reset exact budget and isolate NPC sheets.
- EncounterModeManager.cs: actor-specific approved movement routing.
- DmPlayerSpectateLocator/Gateway/Controller, DmNetworkingToolsBootstrap,
  InGameUIPresenter, DmPlayerRowState and DmPanelView: actor selection and spectating.
- ActorIdentityRegressionTests.cs, DmActorSelectionTests.cs and turn-order tests:
  23 new cases. Existing IActor test doubles migrated to independent IDs.

## Actual validation

- Connected Editor compile passed after correcting IsPlayerObject to
  NetworkObject.IsPlayerObject. Focused run submitted but result not retrieved:
  Editor PID 22464 subsequently closed, confirmed by process inventory and log.
- Full EditMode via CLI batch after confirming no Editor remained:
  **324 passed, 0 failed/skipped/inconclusive**, CLI exit 0, 2026-12-13 10:33 UTC.
  Evidence: Logs/F-04/editmode-final.xml, tests-final.log, full-result.json.
- Command: unity test D:/Projects/VTT --mode EditMode --output
  D:/Projects/VTT/Logs/F-04/editmode-final.xml --timeout 600 --format json --
  -logFile D:/Projects/VTT/Logs/F-04/tests-final.log
- Same-owner identity/selection/sheets/action budgets, delayed movement routing,
  exact turn authorization, removal and actual UI row event bindings passed.
- Diff, documentation links and new-script metadata checked; preservation hashes
  recorded in Logs/F-04/preservation-result.json. No new build or live test verdict.
  Source/docs diff check passes; full worktree check flags only preserved font-asset
  serialization whitespace, left untouched.

## Preserved state

HEAD d54a400 plus prior local changes; no staging/commits. Pre-edit source/docs and
status: Logs/F-04/before and git-before.txt. Pinned Editor 6000.7.0a6 and packages
unchanged. Existing GUIDs preserved. Animation/package changes match saved hashes.
LiberationSans SDF.asset became modified while the prior Editor closed; preserved
as found, and its hash remained unchanged across the batch test.
F-03's 301-test result and pending live checks are archived in the
[F-03 handoff](tasks/2026-12-12-f03-authoritative-attacks.md).

## Exact next step

Begin F-05: author/spawn and explicitly control two DM-owned enemies, wire actor
selection to input/locomotion, and finish turn/defeat/removal/reset lifecycle. Preserve
owner permission checks and independent budgets. Add regressions and full EditMode.
User live scenario still pending: two same-owner actors plus a client, independent
turn/movement/action budgets, correct selection/HP/feedback, removal and encounter reset.

Fixed scope: five level-9 PCs plus DM on Windows, all six first-encounter systems;
2014 rules except Rowan's supplied Artificer/Cartographer. Leveling and nine named
homebrew item effects deferred.
