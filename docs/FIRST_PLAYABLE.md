# First group encounter: acceptance checklist

Rules decision (confirmed): Rowan keeps the Artificer class and Cartographer subclass from the supplied published Eberron: Forge of the Artificer sheet. This is the sole revised-rules exception. Everything else uses 2014 rules, including spells, feats, equipment and general combat. Exported 2024 labels outside the retained class/subclass mechanics are provenance only, not selected rules. This supersedes the earlier discretionary mixed-edition policy.

Confirmed scope: the first release supports the actual party's classes, levels, spells and features, not every 2014 core class across levels 1-20. All six required systems still gate the first group encounter. The five level-9 characters are recorded in [PARTY_ROSTER](PARTY_ROSTER.md); sheet selections are captured in PARTY_FEATURE_COVERAGE.md; the rules policy is confirmed; the [664 source mappings](PARTY_FEATURE_COVERAGE.md) are recorded. Reconciliation remains open.

Updated 2026-12-11 from explicit user requirements. Target: Windows PC, approximately
six people including DM, D&D 5e 2014. Development cadence: one or two finished feature
slices/week; no delivery date promised.

## Finish line

The DM and five players complete a prepared combat encounter outside the Unity Editor.
All six required systems work: fully functional character sheets, inventory,
interactable objects, animated attacks, spell effects and 2014 5e combat.

The user explicitly requires all six before the first group encounter. This replaces
the older manual-first release scope. Manual DM corrections remain supported, but
external sheets/dice/manual outcomes cannot stand in for missing required systems.
Internal tests and rehearsals can occur earlier.

[ROADMAP](ROADMAP.md) defines task IDs and dependency order.
[Assessment](PROJECT_ASSESSMENT.md) separates foundations from verified capabilities.
[Previous plan](tasks/2026-12-11-first-playable-before-scope-change.md) is historical only.

## Scope agreement before implementation expands

- [x] Record party classes, levels, common attacks, spells and features. See the [coverage catalog](PARTY_FEATURE_COVERAGE.md).
- [ ] Agree level range, class/content coverage and optional rules for initial release.
- [ ] Define complete sheet requirements, including editing, rest/resources, spell preparation and progression.
- [ ] Confirm inventory/equipment behavior and required object types (proposed: doors, containers, switches).
- [ ] List each rule/feature as automated, tracked or unsupported; explicitly resolve every must-have gap.

No checkbox below is complete based solely on source presence or historical tests.

## Build, authority and encounter control

- [ ] Windows build installs/launches on actual machines; host and five players connect.
- [ ] Clients agree on actors, movement, turn, HP, conditions and required shared state.
- [ ] DM independently controls at least two enemies through three rounds.
- [ ] Ownership, turn/action/range and interaction permissions are validated on host.
- [ ] Turn progression, defeat/removal and encounter reset leave no stuck state.
- [ ] A tested disconnect/recovery procedure preserves or restores agreed state.

## Fully functional sheets

- [ ] Create/edit/save/select/reload works with invalid-data and failed-save feedback.
- [ ] Required stats, skills/saves, combat state, equipment, actions, spells and features are usable.
- [ ] Required resources/rest workflows update and persist correctly.
- [ ] All actual party sheets pass the agreed coverage matrix; ownership/visibility rules hold.

## Inventory

- [ ] Items/quantities persist and can be managed through usable UI.
- [ ] Equipment changes derived stats and available actions correctly.
- [ ] Required consumables/ammunition/currency/transfers work without loss/duplication.
- [ ] Two players competing for the same loot cannot both receive it incorrectly.

## Interactable objects

- [ ] Required objects expose clear inspect/use feedback and validate requests.
- [ ] Door/container/switch scenarios (or agreed substitutes) replicate state correctly.
- [ ] Object state affects relevant movement/loot and can be reset/restored.
- [ ] DM can adjudicate object state without Editor interaction.

## 2014 combat

- [ ] Agreed movement/action/reaction rules and equipped melee/ranged attacks work.
- [ ] Required damage/healing, saves, conditions/defenses and ongoing effects work.
- [ ] Required spells, resources, concentration and class features pass coverage scenarios.
- [ ] Rejected actions explain why and do not consume resources incorrectly.
- [ ] Host resolves results once; UI/log and all clients agree.

## Animated attacks and spell FX

- [ ] Party-required melee/ranged actions animate with correct actor/target/outcome.
- [ ] Required spells have readable cast, target/area and impact/ongoing effects.
- [ ] Effects expire/clean up and do not leak hidden information.
- [ ] Interrupted or missing presentation never blocks rules or turn completion.
- [ ] All six users receive correct, nonduplicated feedback.

## Rehearsal and release

- [ ] A non-developer can follow installation/control instructions and complete a turn.
- [ ] Rehearsal exercises every required system in one prepared encounter.
- [ ] Release-blocking defects are reproduced, fixed and verified.
- [ ] Group completes the actual fight; record three highest-impact improvements.

Report dated evidence per checked item. Unit tests establish rules behavior; builds,
UI inspection and live six-user scenarios establish the integrated experience.

## Sheet-derived coverage draft (2026-12-11)

[Party feature coverage](PARTY_FEATURE_COVERAGE.md) records all five supplied PDFs, named features/options, equipment and spell entries with page/source/preparation provenance. Planning is finalized in IMPLEMENTATION_PLAN.md; S-01a has mapped every supplied occurrence and recorded open decisions in the [fixture companions](party-fixtures/README.md); no gameplay acceptance box is completed. All six release gates remain unchanged. The confirmed policy is 2014 rules with only Rowan's supplied class/subclass retained as an exception.

## Latest scope decisions

Use 2014 rules, retaining only Rowan's supplied revised Artificer/Cartographer class and subclass mechanics.
Leveling and the named homebrew item effects are deferred. Preparation changes remain required.
Object acceptance includes independent inventory, map representation and durability capabilities:
- [ ] Compose a lootable chest with a map image and optional AC/HP/saves.
- [ ] Reuse the same inventory capability on another entity without chest-specific logic.
- [ ] Destroy the chest through host-validated combat; contents follow an explicit destruction policy without duplication or loss from races.
- [ ] Persist and restore component state across the agreed reload flow.

These refine the six mandatory systems; they do not replace or waive any of them.

Execution order and named acceptance scenarios: [IMPLEMENTATION_PLAN](IMPLEMENTATION_PLAN.md). First task is F-01; no runtime acceptance is implied by planning completion.
