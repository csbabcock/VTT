# Project assessment for feature planning

Rules decision (confirmed): Rowan keeps the Artificer class and Cartographer subclass from the supplied published Eberron: Forge of the Artificer sheet. This is the sole revised-rules exception. Everything else uses 2014 rules, including spells, feats, equipment and general combat. Exported 2024 labels outside the retained class/subclass mechanics are provenance only, not selected rules. This supersedes the earlier discretionary mixed-edition policy.

Confirmed scope: the first release supports the actual party's classes, levels, spells and features, not every 2014 core class across levels 1-20. All six required systems still gate the first group encounter. The five level-9 characters are recorded in [PARTY_ROSTER](PARTY_ROSTER.md); exact selections and subclass sources remain to be captured.

Reviewed 2026-12-11 against main at `d54a400` and the current worktree.
This is a source/documentation assessment, not a new gameplay test verdict.

## Confirmed goal

The user confirmed that the first milestone remains a completed combat encounter
with their real D&D group. The DM must run both sides and correct outcomes without
Unity Editor interaction. Target: Windows PC, about six users including DM, 2014 5e.
All six must-haves must work before that encounter: complete character sheet, inventory,
interactable objects, animated attacks, spell FX and 5e combat. Manual corrections remain
useful but cannot replace missing required systems. Aim for one or two feature slices/week.

The longer-term vision in [README](../README.md) is a 3D tabletop that reduces DM
preparation and bookkeeping while preserving improvisation: immersive/tactical views,
spatial rules, fast scene building, and 2D sheets, handouts, notes, maps and audio.
Those ambitions are not all first-release requirements.

## Current state

Substantial encounter and character foundations exist. A complete group-ready workflow
has not been established by the evidence reviewed here. A percentage complete would
be misleading before release scope and acceptance have been demonstrated.

| Capability | Evidence | Gap or next verification |
| --- | --- | --- |
| Character creation | Ability modes and rules-backed character previews exist. | Create handler still logs/closes; save and list refresh are TODOs. Exercise validation and selection UI. |
| Character loading | CharacterFileService enumerates template/user JSON; four templates exist. | Actual party data, assignment and packaged paths need verification. |
| Host/join | NetworkSessionLauncher configures address/port, host DM role and NGO scene load. | Remote connectivity, platforms, disconnect recovery and build flow are unverified. |
| Movement | Grid, paths, reachability, movement tracking, dash and validation foundations exist. | Compare both peers and exercise invalid requests and interrupted moves. |
| Turns | Initiative service and replicated encounter authority exist. | Turn identity uses owner IDs; multiple DM creatures need individual identity. End-turn request currently requires DM role. |
| Combat | Unarmed targeting, flat-damage execution, HP and condition services exist. | Weapon dice/ranged/spell workflows are not established; attack authority needs attention. |
| DM tools | Fly camera, spectate, sheets and encounter controls exist. | Independently controlling two enemies, defeat/removal and manual adjudication need end-to-end proof. |
| Presentation | First/third-person views, attack/hit feedback, outcome popups and log foundations exist. | Live synchronization remains unverified. Top-down scripts alone do not establish an accessible tactical view. |
| Session/preparation tools | Product vision is documented. | General scene authoring, campaign persistence, journals, sharing/audio and spatial automation remain later scope unless separately verified. |

See [CAPABILITY_MAP](CAPABILITY_MAP.md) for broader source/test navigation.

## Dependencies confirmed in source

1. **Attack validation before combat expansion.** InGameCombatController invokes
   CombatActionExecutor locally. ApplyCombatDamageServerRpc accepts an amount and
   calls ApplyCombatDamage; its body does not validate sender, attacker, turn, range,
   roll or damage. RPC invocation permissions and live behavior still need verification.
   Server-written HP is insufficient evidence of server-resolved attacks.
2. **Individual actor identity before multiple enemies.** EncounterTurnOrderService
   stores owner IDs, ActorRegistry.GetByOwner returns the first match, and encounter
   authority resets movement by owner. Creature identity must be distinct from permission
   to control it.
3. **Complete workflows before content volume.** Creation save/refresh TODOs remain,
   and CombatActionExecutor rejects non-flat damage. Definitions/calculators do not
   establish playable weapon or spell support.

Source anchors:

- [Character creation](../Assets/UI/MainMenu/Presenters/CharacterCreationPresenter.cs)
- [Combat entry point](../Assets/UI/InGame/Services/InGameCombatController.cs)
- [Combat executor](../Assets/Scripts/Combat/Services/CombatActionExecutor.cs)
- [Network character authority](../Assets/Scripts/Networking/Runtime/NetworkCharacterIdentity.cs)
- [Turn service](../Assets/Scripts/EncounterMode/Services/EncounterTurnOrderService.cs)
- [Encounter authority](../Assets/Scripts/Networking/Runtime/NetworkEncounterSession.cs)
- [Actor registry](../Assets/Scripts/Actors/ActorRegistry.cs)

## Architecture and evidence

Plain C# services, MVP UI, a separate networking assembly and focused test sources
provide a useful base. Improve authority/identity boundaries for concrete workflows;
a general rewrite or extra ruleset framework is not a first-release gate.

Fresh inventory: 237 owned source files, 56 test/support files, three scenes, four
assemblies and four templates. These are file counts, not passing tests.
Local artifact: `Logs/DevelopmentHarness/snapshot-20261211-214231-030.json`.

September health notes report focused passes, including 32 combat-outcome tests,
while leaving live multiplayer unverified. No Unity compile, test, build or live
session was run in this assessment. Current full test/build health remains unknown.

Existing local work includes idle animation metadata, package manifest/lock, guidance
and roadmap changes plus untracked harness/setup files. Preserve these. Planning
files remain uncommitted; creating them is not a backup of the worktree.

## Planning implications

- Prove build/connectivity early; address attack authority before automation expansion.
- Explicitly plan multi-enemy identity/control instead of assuming spawning supplies it.
- User superseded the older manual-first scope: all six required systems gate the first fight.
- Inventory has tab references but no established item workflow in inspected owned source;
  the Interaction folder contains screen-picking helpers, not a complete world-object system.
  Equipment-aware AC and usable spell/resource workflows need dedicated development.
- Replace stale TASKS.md references: the file is absent, and old notes are not fresh defects.
- Detail near-term tasks; refine later releases after group feedback.

## Open inputs

Party classes/levels/actions, desired content/level range, optional rules, exact sheet
coverage, object types, connection constraints and deadline remain open. Windows,
approximately six users and 2014 rules are confirmed. Public/commercial distribution
is not assumed. The one-to-two-slices/week target is not a subsystem completion estimate.

Next: review [ROADMAP](ROADMAP.md), then select one task starting with a fresh baseline.
