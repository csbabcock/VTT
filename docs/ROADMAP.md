# Feature roadmap

## You are here — 2026-12-28

**Milestone 5 in progress. Melee, healing and the local six-instance rehearsal verified.**

Build one playable example per pillar. Test the connected flow, defer variants
and move on. See the [delivery sequence](IMPLEMENTATION_PLAN.md#current-delivery-direction-2026-12-27).

For the separate-PC rehearsal, use matching builds and choose the
shared-network address under Host IP. Direct sessions now use WebSockets
on TCP 7777. One Windows PC passed the six-process bind and reconnect
check using its Wi-Fi address. Cross-machine testing remains open.

- **Verified** — Character resources, inventory, equipped longsword, self and ally Cure Wounds, and one chest transferring a torch into saved inventory. Host and client also showed the same melee damage and advanced turns with the attacker animator disabled.
- **Verified locally** — DM and two clients observed matching Cure Wounds amounts, a melee miss and turn advancement after interrupted healing feedback.
- **Next** — Repeat the [six-instance rehearsal](tasks/2026-12-27-f06-local.md) on separate PCs. The local DM and five clients passed permissions, torch contention, interrupted and clean reconnects. A rendered Windows DM and two clients completed three rounds on one PC with two enemies, ranged and melee attacks, healing, defeat and reset. See [active task](ACTIVE_TASK.md) for evidence and limits. Actual party and separate-PC checks remain open.

Rules decision (confirmed): Rowan keeps the Artificer class and Cartographer subclass from the supplied published Eberron: Forge of the Artificer sheet. This is the sole revised-rules exception. Everything else uses 2014 rules, including spells, feats, equipment and general combat. Exported 2024 labels outside the retained class/subclass mechanics are provenance only, not selected rules. This supersedes the earlier discretionary mixed-edition policy.

Confirmed scope: the first release supports the actual party's classes, levels, spells and features, not every 2014 core class across levels 1-20. All six required systems still gate the first group encounter. The five level-9 characters are recorded in [PARTY_ROSTER](PARTY_ROSTER.md); sheet selections are captured in PARTY_FEATURE_COVERAGE.md; the rules policy is confirmed; the [664 source mappings](PARTY_FEATURE_COVERAGE.md) are recorded. Reconciliation remains open.

Updated 2026-12-27. Target: Windows PC, about six users including DM, D&D 5e **2014**.
Pace: aim for one or two small, finished feature slices per week. This is a planning
cadence, not an estimate that an entire subsystem takes one week. No deadline set.

## Product goal and release gate

Build a 3D tabletop that reduces DM bookkeeping while preserving improvisation.
The first group encounter requires all six user-selected areas to work:

1. Fully functional character sheet.
2. Inventory.
3. Interactable scene objects.
4. Animated attacks.
5. Spell effects.
6. D&D 5e 2014 combat.

The user explicitly rejected using a manual-only encounter as the first-release
finish line. Manual DM corrections remain useful, but cannot substitute for these
features. Internal tests and rehearsals can happen before the release is complete.
The level-9 party scope, preparation support and rules policy are settled; detailed
content mappings follow the execution plan; do not silently redefine functional 5e as unarmed combat or one demo spell.

## Navigation and organization

- [Execution plan](IMPLEMENTATION_PLAN.md): ordered slices, named party scenarios and verification gates.
- [Assessment](PROJECT_ASSESSMENT.md): current implementation and evidence limits.
- [First encounter acceptance](FIRST_PLAYABLE.md): integrated release checklist.
- [Capability map](CAPABILITY_MAP.md): existing source and test entry points.
- [Active task](ACTIVE_TASK.md): one current task and exact next action.
- [Previous roadmap](tasks/2026-12-11-roadmap-before-replan.md): archived plan.

F-01 passed on 2026-12-12; F-02 has a successful Windows build and local host launch, with client/remote checks incomplete. F-03 implementation and automated validation passed (301 EditMode tests); live multiplayer verification is pending. F-04 implementation passed 324 EditMode tests on 2026-12-13; live two-actor checks remain pending. F-05 passed 340 EditMode tests and a single-host Editor runtime scenario on 2026-12-13; remote-client permissions, replication, and manual enemy movement/attack UI remain pending. S-02a creation/save/reload passed in the connected Editor with 383/383 full EditMode tests; standalone text-catalog packaging and runtime write-failure paths remain unverified. S-01a mapping is recorded with one unresolved occurrence (Rowan’s Martial Weapon Training). S-03a passed owner and DM edits, save conflict and rejoin checks with two local Editor clients. Standalone verification remains open. S-04a HP, temporary HP and zero-HP/death outcomes passed host/client Editor checks, including stabilization, host-rolled death saves and DM revival. Host and client verified turn-gated saves and unconscious grid movement, Dash and attack restrictions. Short-rest Hit Dice and long-rest recovery passed local host/client checks. Six single-class resource counters have EditMode coverage. Local host and client verified Paladin recharge, variable Lay on Hands spending, DM refunds and turn and zero-HP restrictions. A DM and two local Editor clients verified Bardic Inspiration, Second Wind and Action Surge caps, permissions, DM refunds, turn restrictions and rest recovery. Other unconscious effects, additional pools and feature resolution remain open. Existing code is a starting
point, not a Done verdict. Use Ready / In progress / Blocked / Done and record dated
acceptance evidence. Keep one task in progress. Copy its done check into ACTIVE_TASK,
then split any large row into one observable behavior per development session.

Each week: select one primary slice and an optional second only after the first passes.
Include rules tests, authority checks and UI/live verification in the slice. Carry
unfinished work forward; do not add another feature just to meet a count. Estimate
later work after several measured slices. No whole-project completion date is implied.

## Milestone 0: Establish a trustworthy multiplayer foundation

| ID | Task | Depends on | Acceptance |
| --- | --- | --- | --- |
| F-01 Complete | Compile with pinned Editor and run EditMode suite. | None | Record environment/results; distinguish startup failure from failed assertions; list reproducible blockers. |
| F-02 Partial | Produce Windows build and verify host/client connection on actual computers. | F-01 blockers resolved | Menu -> character selection -> scene works outside Editor; both peers compare position, turn and HP; record mismatches. |
| F-03 In progress (live check pending) | Make attack requests host-validated and host-resolved. | F-01; F-02 for live check | 2026-12-12: host validation/resolution, replay rejection and shared action budget implemented; 301/301 EditMode passed. Peer agreement remains unverified. |
| F-04 Implemented (live check pending) | Separate actor identity from owner identity through registry, turns, selection and movement. | F-01 | 2026-12-13: actor-keyed registry/turns/selection, isolated sheets and exact movement routing implemented; full EditMode 324/324. Live two-actor budget/selection verification pending. |
| F-05 Implemented (spawn/turn lifecycle runtime checked) | DM controls two enemies; finish turn/removal/reset lifecycle. | F-04 | 2026-12-13: full EditMode 340/340 and single-host runtime check for two enemy spawns, host authorization/selection, turn cycling, active removal, authored-HP and spawn-position reset. Manual movement/attack UI, remote-client permissions and replication remain unverified. |
| F-06 | Verify permissions, state synchronization and disconnect behavior with six instances/users. | F-02 through F-05 | Five player roles plus DM agree on state; wrong-owner actions rejected; documented recovery works. Repeat at final release gate. |

Fix concrete baseline defects as small linked tasks. Do not upgrade engine/packages or
rewrite architecture unless a demonstrated blocker requires it.

## Milestone 1: Complete the character sheet

Current base: character data, derived stats, creation UI, sheet views and combat state.
S-02a creation/save/reload is implemented and Editor-verified; a fully functional sheet includes usable
state changes and persistence, not just displaying calculated values.

| ID | Feature slice | Depends on | Acceptance |
| --- | --- | --- | --- |
| S-01 Mapping recorded, audit paused | Define 2014 coverage matrix for the actual level-9 party; leveling deferred. | Party details | List each sheet section/class feature/resource as automated, tracked, or unsupported; explicitly agree exclusions. |
| S-02 Implemented (2026-12-13) | Create -> validate -> save -> refresh list -> reload. | F-01 | Connected Editor create/restart/reload passed; 383/383 EditMode. Invalid/write-failure regressions pass at service/form-state level. Standalone text catalog packaging and runtime write failure remain unverified. |
| S-03 In progress | Complete identity, ability, skill, save/proficiency and derived-stat display/edit flow. | S-01, S-02 | Changes consistently update derived values; persistence and authorized DM/player edits work. |
| S-04 In progress | Complete combat state, hit dice/rest and limited-resource tracking. | S-03, F-03 | Damage/healing/temporary HP, conditions/death state and selected resources update correctly; agreed reset rules tested. |
| S-05 | Connect equipment, actions, spells and features to sheet UI. | I-03, C-05, S-04 | Sheet reflects equipped loadout, usable actions, known/prepared spells and resource availability; no essential placeholder tabs. |
| S-06 | Validate full party sheets across save/reload and multiplayer. | S-05 | Each actual character is usable for a full turn and rest/resource workflow with correct ownership and replicated public state. |

S-01 must define the coverage boundary; an omitted party feature blocks acceptance.
Private sheet information needs an explicit visibility policy, not blanket replication.

## Milestone 2: Inventory and equipment

Current evidence: inventory tab references exist; complete item state/UI/persistence and
equipment effects are not established. Derived AC currently documents no equipped armor.

| ID | Feature slice | Depends on | Acceptance |
| --- | --- | --- | --- |
| I-01 Partial | Item definitions/instances, quantities and character inventory persistence. | S-02 | Add/remove/stack/split supported items; save/reload preserves identity and quantities. |
| I-02 Partial | Inventory UI and authorized item mutations. | I-01, F-03 authority pattern | Player manages own inventory; DM can adjudicate; invalid quantities/ownership requests rejected and peers agree. |
| I-03 Partial | Equip/unequip weapons, armor and shields; connect derived stats and actions. | I-02, S-03 | Loadout updates AC/attack choices under agreed rules; incompatible equipment handled clearly. |
| I-04 | Consumables, ammunition, currency and item transfers. | I-02, C-02 for ammunition | Use/transfer consumes exactly once; concurrent requests cannot duplicate items; failures do not lose items. |
| I-05 Partial | Loot container -> inventory integration. | I-04, O-03 | Two players attempt same loot; only valid transfer succeeds, quantity remains consistent, and state persists. |

The named homebrew effects are deferred; published equipment remains in scope. Item definition authoring is planned in [OBJECT_ITEM_COMPOSITION](OBJECT_ITEM_COMPOSITION.md).

Weight/capacity, magic item effects and attunement need explicit coverage decisions in
S-01; do not silently count them as finished because item lists exist.

## Milestone 3: D&D 5e 2014 combat

Current base: unarmed/flat-damage execution, reach/action economy and combat state.
Develop the host rules path before connecting richer presentation.

| ID | Feature slice | Depends on | Acceptance |
| --- | --- | --- | --- |
| C-01 | Turn/action economy and movement rules audit against agreed 2014 coverage. | F-03 through F-05, S-01 | Movement, action/bonus action/reaction availability and selected common actions behave correctly; invalid requests fail with useful reasons. |
| C-02 Partial | Equipped melee and ranged weapons with dice damage. | C-01, I-03 | Normal/critical outcomes, selected weapon properties, range and ammunition resolve on host and replicate once. Split melee/ranged into separate weekly slices. |
| C-03 | Saving throws, damage/healing effects and applicable defenses. | C-01, S-04 | Deterministic tests and live scenarios cover selected resistance/immunity/vulnerability, saves and damage interactions. |
| C-04 | Conditions, durations, concentration and reaction timing. | C-03 | Selected ongoing effects expire/update at agreed times; interrupts/reactions do not corrupt turns; DM correction remains possible. |
| C-05 Partial | Spell selection, preparation/resource use and targeting. | C-03, C-04, S-03 | Class-appropriate preparation changes persist, with limits and always-prepared spells respected; selected attacks, saves, healing/buffs and area effects work; invalid/cancelled casts do not wrongly consume resources. |
| C-06 | Party class features and remaining required 2014 cases. | C-02 through C-05, S-01 | Coverage matrix has no unsupported must-have party action; each has focused tests and multiplayer scenarios. |
| C-07 | Encounter history and understandable rejection/result feedback. | C-06 | Everyone sees appropriate rolls, modifiers, targets, costs and results; correction history is clear and UI does not recalculate outcomes. |

C-04/C-05/C-06 are feature groups expanded into named slices in IMPLEMENTATION_PLAN.md,
not one-week promises. Remaining content mappings are bounded follow-ups. Validate rules
against the chosen 2014 references during implementation; this roadmap is not a rules spec.

## Milestone 4: Interactable scene objects

Current Interaction folder provides screen picking; it does not establish doors,
containers or shared world-object interaction. Initial object types below are proposed
acceptance examples to confirm with the user, not a limit on the requested feature.

| ID | Feature slice | Depends on | Acceptance |
| --- | --- | --- | --- |
| O-01 Partial | Select/inspect an object and request a validated interaction. | F-03 authority pattern, F-04 | Prompt appears; host checks actor/range/permission; blocked requests explain why. |
| O-02 | Door open/close with shared state and movement consequences. | O-01 | Both peers see door state; movement/collision reflects it; repeated requests remain consistent. |
| O-03 Partial | Container open/inspect/loot and DM state controls. | O-01, I-02 | Access rules and contents agree across players; transfer uses inventory authority. |
| O-04 | Switch/lever controlling one linked object. | O-01, O-02 | One interaction updates linked object consistently; DM can override and reset. |
| O-05 | Persist/reset world-object state with the prepared encounter. | O-02 through O-04, I-05 | Reload/reset restores agreed object and loot state without duplication; simultaneous interaction cases tested. |

Add these slices to the object milestone:

| ID | Feature slice | Depends on | Acceptance |
| --- | --- | --- | --- |
| O-06 | Compose entity inventory, map representation and durability independently. | F-04, I-01, O-01 | The same inventory capability works on a chest and another entity; adding an image makes it selectable on the map; adding durability makes it damageable without a chest-specific rewrite. |
| O-07 | Resolve object destruction and inventory lifecycle. | O-06, C-03, O-03 | Host resolves destruction once; configured contents remain recoverable or are destroyed explicitly; simultaneous loot/damage never duplicates items; save/reload restores state. |
| I-06 | Author item definitions through reusable assets and Inspector fields. | I-01, I-03 | User creates a new item combining supported properties/effects without changing core code; distinct instances retain independent charges and quantities. |

O-06/O-07 join the G-01 object acceptance dependencies. Item authoring starts with an Editor workflow; a packaged runtime GUI is a later convenience, not yet a first-encounter gate. See [composition plan](OBJECT_ITEM_COMPOSITION.md) for boundaries and scenarios.

A general map editor is not required to place these in a prepared scene.

## Milestone 5: Animated attacks and spell effects

Attack approach/strike/hit/popups already exist. Validate and extend these boundaries;
confirmed gameplay outcomes drive presentation. Animated combat and spell effects are
required before the group encounter, not deferred cosmetic extras.

| ID | Feature slice | Depends on | Acceptance |
| --- | --- | --- | --- |
| V-01 | Reliable existing melee animation on host/client. | F-03, C-02 melee | Approach/strike/hit-or-miss/return are readable, face correct target and preserve occupied cell. |
| V-02 | Required weapon/ranged animation coverage. | V-01, C-02 | Party's required attacks animate clearly; projectiles/impact show correct target/outcome without applying damage twice. |
| V-03 | Spell casting and targeted effects. | C-05 | Required spell families have readable cast/target/impact or ongoing effects; effects use confirmed result and clean up. |
| V-04 | Area/persistent spell indicators and expiry. | V-03, C-04 | Intended affected area is clear; effect lifetime follows authoritative state and cleans up on interruption/end. |
| V-05 | Presentation interruption, duplicate and six-user validation. | V-02 through V-04, F-06 | Missing/delayed animation cannot block rules; each viewer gets the intended effect once; all six can identify actor/target/result. |

Reuse clips/effects where suitable; unique animation for every weapon/spell is not
assumed. Agree the required visual coverage with the party action list in S-01.

## Milestone 6: Integrated Windows group encounter

| ID | Task | Depends on | Acceptance |
| --- | --- | --- | --- |
| G-01 | Prepare encounter, party/enemies and required interactive objects. | S-06, I-05, C-07, O-05, O-06, O-07, V-05 | All six must-have areas can be exercised in one prepared scenario. |
| G-02 | Package Windows build, content, controls and recovery instructions. | G-01 | Clean installation works on actual PCs; data survives agreed restart/recovery flow. |
| G-03 | Full rehearsal including six-user state and object/item contention. | G-02 | Required actions, sheets, inventory, object interactions, attacks and spell FX work; release-blocking defects resolved. |
| G-04 | Complete the real group encounter. | G-03 | DM plus five players finish the fight using all required systems; record next three improvements. |

[First-playable acceptance](FIRST_PLAYABLE.md) is the integrated checklist.

## Later feature groups

Defer until the first release is accepted unless user reprioritizes:

| Group | First useful expansion |
| --- | --- |
| Session convenience | General encounter/campaign save slots, richer recovery and reusable creature roster. |
| Scene preparation | Runtime blockout/terrain editor and reusable encounter layouts. |
| Spatial automation | Expanded elevation, cover, visibility/darkness and hidden-information tools beyond agreed combat scope. |
| Campaign workspace | Journals, handouts, shared images/maps and audio. |
| Broader rules/content | Additional classes/levels/spells outside agreed initial coverage; import/export and content packs. |
| Wider distribution | Discovery/hosting services only if actual connectivity or product scope calls for them. |
| Other systems | A real second ruleset before generalizing more architecture. |

## Execution handoff

Planning is complete in [IMPLEMENTATION_PLAN](IMPLEMENTATION_PLAN.md). F-01 passed on 2026-12-12 (compile and 267/267 EditMode tests); see [ACTIVE_TASK](ACTIVE_TASK.md).
F-02-D1 packaged ruleset repair passed (271 EditMode tests and Windows startup). F-03 is next; user owns remaining multiplayer verification. All gameplay rows remain unverified; planning completion
is not gameplay completion. S-01a performs fixture normalization and content mapping
before the affected class/spell slices. Missing content receives a targeted follow-up,
not another broad scope questionnaire.

[Party feature coverage](PARTY_FEATURE_COVERAGE.md) preserves the supplied sheet catalog.
The sole revised-rules exception is Rowan's supplied class/subclass; all other rules
use 2014. Preparation changes are required, leveling and named homebrew effects deferred.
The full six-system gate remains mandatory.
