# First-encounter implementation plan

Planning complete for execution, 2026-12-11. Original first task: F-01. The current delivery direction below takes precedence over the original order and acceptance checklist, not a claim that features work. [ROADMAP](ROADMAP.md) retains parent IDs; [coverage catalog](PARTY_FEATURE_COVERAGE.md) retains every supplied sheet entry. No item in that catalog disappears merely because a representative scenario below does not name it.

## Current delivery direction (2026-12-27)

Build one playable example across each major system before expanding coverage.
For each example, connect the UI to real game state, keep the existing authority
and save boundaries, verify the example once end to end, then move on.
Fix blockers that prevent the example from working. Record variants and broader
regression work for later. The detailed tables below remain a coverage backlog.

1. Character sheets and resources — stop here after the verified multiplayer counters.
2. Inventory — carry a stack, change its count and reload it.
3. Combat — equip one weapon and resolve one host-validated attack on a turn.
4. Spellcasting — cast one spell, spend its resource and apply one effect.
5. World interaction — take one item from a chest into that same inventory.
6. Presentation — show one synchronized attack animation and one spell effect.
7. Group rehearsal — play the connected encounter, then prioritize gaps from play.

Keep the full party catalog available for later. Defer exhaustive class, ancestry,
subclass and individual feature work during this pass.

## Fixed scope

- Five level-9 characters plus DM on Windows. Level advancement is deferred; usable creation/editing, persistence, rests and changing preparations are required.
- 2014 rules throughout, except Rowan retains his supplied published Artificer class and Cartographer subclass. This does not retain his 2024 feats, spell versions or weapon mastery labels.
- Named homebrew item effects are deferred as listed in the coverage catalog. Preserve inert records where useful; remove their mechanical contributions from release fixtures and recompute totals.
- Fully functional sheets, inventory, interactable objects, animated attacks, spell FX and combat must all work before the first group encounter. Manual adjudication supplements these systems.
- Entity composition must demonstrate inventory + map representation + optional durability. Reusable item authoring begins with definitions editable in the Inspector; a runtime authoring GUI is later.

## Execution order

Work one observable slice at a time. Each row below may span sessions; no whole-subsystem weekly promise is implied.

| Order | Parent tasks | Deliverable and exit check |
| --- | --- | --- |
| 1 | F-01 | Fresh pinned-editor compile and full EditMode baseline with dated report and actual counts; classify launch, compile and assertion failures separately. |
| 2 | F-02 | Windows host/client smoke test from menu through scene; record connection and state mismatches before expanding features. |
| 3 | F-03 | Host validates an attack request and resolves outcome once; reject forged damage, wrong owner, wrong turn and invalid range without spending resources. |
| 4 | F-04/F-05 | Two DM-controlled actors have separate identities/turns; removing or defeating one does not strand the encounter. |
| 5 | F-06 | Early six-instance connection/permissions rehearsal; document recovery. Repeat on actual PCs at release. |
| 6 | S-01a/S-02/S-03 | Normalize party fixtures, then create/save/reload and edit each sheet with correct derived stats. |
| 7 | I-01/I-02/I-03/I-06 | Persistent inventory, authorized transfers, equipped effects and reusable item definition authoring. |
| 8 | S-04/C-01/C-02/C-03 | Resources/rests, action economy, equipped attacks, dice, saves and defenses. Add ammunition and consumables through I-04. |
| 9 | C-04/C-05 | Timing, concentration, reactions, preparation and reusable spell effect families. |
| 10 | C-06 | Complete the named party slices below and every remaining in-scope catalog entry. |
| 11 | O-01/O-06/O-03/O-07 | Build the composable chest incrementally; loot/destruction must survive concurrent requests and reload. |
| 12 | O-02/O-04/O-05/I-05 | Door, linked switch and persistence/reset; use shared capabilities and inventory service. |
| 13 | V-01 through V-05 | Cover party attacks and spell families visually, including ongoing areas and interruption cleanup. Can interleave once corresponding authoritative rules work. |
| 14 | S-05/S-06/C-07 | Full sheet/action integration, party save/reload/rest and clear result/rejection history. |
| 15 | G-01 through G-04 | Prepare, package, rehearse and complete the real encounter with all six mandatory systems. |

Dependencies override the suggested order. Presentation and objects can interleave with content once their prerequisite services pass. F-02/F-06 actual hardware availability may be an external blocker; record it explicitly rather than claiming local instances prove remote connectivity.

## Sheet normalization and acceptance fixtures

S-01a produces one implementation fixture per character, retaining the original PDF as evidence. For every catalog entry record original name/source, selected rules source, disposition (Automated / Tracked / Deferred / Unresolved), parent task and acceptance evidence. Automated is the required target for mechanical actions/effects; tracked describes narrative/reference content, not a substitute for required automation. Current implementation status remains unverified until tested.

- Map spells and feats with a 2014 counterpart to that version; keep the class/subclass exception only for Rowan. Ignore weapon mastery properties. Verify exact rules against the chosen references when implementing, not from export labels.
- Preserve supplemental options compatible with the 2014 baseline; 2014 does not mean PHB-only.
- Explicitly flag newer-only names/options for targeted mapping before implementing affected content: examples include Shining Smite, Arcane Vigor and Rowan's Martial Weapon Training. Do not silently invent a replacement or exclude a party requirement. These are content follow-ups, not blockers to F-01.
- Store class spell knowledge/preparation separately: Apateon's known spells, Gideon's prepared/oath spells, Joan's wizard spellbook/preparations plus cleric preparations/domain spells, and Rowan's class/subclass preparations. Item/species/feat casts have independent sources and costs.
- Support preparation changes from legal level-9 choices. Inventory the applicable class catalogs during C-05a and use Joan's [confirmed eleven-spell starting book](party-fixtures/joan-coverage.md#starting-book-and-preparations). Available multiclass slots must not grant class spells beyond that class's level.
- Recompute AC, attack/save bonuses, hit dice and resources after removing deferred effects. Inspect equipment before treating displayed discrepancies as house rules. Keep recorded values and computed values distinguishable during reconciliation.
- Working visibility default: owner and DM can edit permitted sheet data; other players receive needed encounter state, not private notes or full inventories. Verify this in S-06; do not expose private data merely to simplify replication.

## Common rules and spell slices

| Slice | Depends on | Observable acceptance scenario |
| --- | --- | --- |
| S-02a | F-01 | Create one character, save, restart and reload; invalid/write-failure paths preserve existing data. |
| S-03a | S-02a, S-01a | Edit an ability/proficiency and equipment-dependent value; every dependent display/action agrees after reload. |
| S-04a | S-03a, F-03 | Damage/heal/temp HP/death state change once; rest resets only appropriate resources and preserves others. |
| C-01a | F-03/F-05 | Consume action, bonus action, reaction and movement independently; invalid repeated requests do not change budgets. |
| C-02a | I-03, C-01a | Melee hit/miss/critical with equipped weapon and selected damage modifiers resolves on host. |
| C-02b | C-02a, I-04 | Ranged attack validates range and ammunition; failed/cancelled request consumes neither ammunition nor action. |
| C-03a | S-04a, C-01a | Save, defense and damage/healing calculations yield identical authoritative state across peers. |
| C-04a | C-03a | Apply/end conditions at defined turn boundaries; concentration replacement, interruption and expiry remove associated effects. |
| C-04b | C-04a | Reaction opportunity has explicit trigger/decision/result phases; timeout/decline proceeds and only one valid reaction spends its cost. |
| C-05a | S-03a | Change preparations, enforce class limits and always-prepared entries, save/reload; reject illegal multiclass spell selections. |
| C-05b | C-04b, C-05a | Spell attack and saving-throw spells validate targets and spend the correct casting source once; upcast and cancellation work. |
| C-05c | C-05b | Healing Word/Cure Wounds and temporary-HP/buff families change correct targets; repeated effects obey selected stacking rules. |
| C-05d | C-05b | Lightning Bolt/Hypnotic Pattern/Faerie Fire families select areas, resolve per-target outcomes and retain duration/concentration state. |
| C-05e | C-05d | Invisibility, movement/teleportation, sustained damage and transformation families update targeting and actor state; cleanly restore on expiry. |
| C-05f | C-05e | Rituals, utility, item-granted spells and remaining catalog spells each have an explicit usable workflow; narrative choices retain DM adjudication. |

Each family is split further per named spell when behavior differs. Representative spells do not establish coverage for all members. Before C-05 closes, every in-scope entry has its own selected version, costs, target/effect semantics, tests and presentation mapping.

## Party-specific class slices

Each row requires deterministic rule tests plus host/client agreement and usable UI. Rejection/cancellation must not spend resources. Feature names below are grounded in the supplied sheets; exact mechanics are verified during implementation.

| Slice | Dependencies | Acceptance |
| --- | --- | --- |
| C-06-A1 Apateon inspiration | C-04b, S-04a | Grant/use/expire Bardic Inspiration; Cutting Words acts at its own decision window and shares the pool; Magical Inspiration applies to the selected eligible result. |
| C-06-A2 Apateon rest/passives | S-03a/S-04a, C-04a | Expertise/Jack of All Trades apply to eligible checks; Song of Rest and Font reset correctly; Countercharm and Fey defenses apply/expire correctly. |
| C-06-A3 Apateon casting sources | C-05f, I-04 | Known bard spells, Magical Secrets, Magic Initiate and Cittern spells use the correct ability/source/resources; item charges do not spend class slots. |
| C-06-G1 Gideon weapon/smite | C-02a, C-05b | Extra Attack and Dueling respect loadout; selected 2014 Divine Smite spends a slot on a valid hit with correct damage treatment. |
| C-06-G2 Gideon pools | S-04a, C-04b | Lay on Hands, Divine Sense, Channel Divinity and Harness Divine Power spend/reset their own pools and enforce costs. |
| C-06-G3 Gideon protection | C-03a/C-04b | Aura of Protection follows range/consciousness; Aura of the Guardian and Rebuke the Violent use correct reaction targets and damage flow; Shield Master/Heavy Armor Master respect eligibility. |
| C-06-J1 Joan casting | C-05a/C-05b | Cleric and Wizard use separate abilities, preparation lists and ritual permissions with shared slot accounting; Arcane Recovery respects its limits. |
| C-06-J2 Joan chronurgy | C-04b | Chronal Shift reroll timing and costs work; Temporal Awareness affects initiative; Momentary Stasis ends on its specified interruption/expiry. |
| C-06-J3 Joan twilight | C-04a, S-04a | Eyes of Night sharing, Vigilant Blessing, Turn Undead and Twilight Sanctuary use separate lifetimes/resources; sanctuary follows Joan and offers an eligible end-turn benefit. |
| C-06-J4 Joan movement | C-01a/C-04b | Rabbit Hop, Lucky Footwork, Hare-Trigger and Telekinetic use correct budgets, movement/target checks and initiative/save behavior. |
| C-06-R1 Rowan item creation | I-06, S-04a | Tinker's Magic and Replicate Magic Item create bounded instances; five selected plans/three created items follow the retained class rules, with correct replacement and expiry. |
| C-06-R2 Rowan atlas | C-01a, F-04, O-06 | Assign map holders, apply Awareness and Positioning, validate Portal Jump; nonholders cannot access map-only information. |
| C-06-R3 Rowan spell interactions | C-05d/C-04b | Mapping Magic, Guided Precision and class-specific Faerie Fire concentration behavior work with selected 2014 spell mechanics. |
| C-06-R4 Rowan reactions/tinkering | C-04b, C-06-R1 | Flash of Genius/Ingenious Movement resolve once; charge, drain and transmute operate on eligible instances and preserve item/slot invariants. |
| C-06-R5 Rowan other traits | C-05f/C-04a | Firbolg Magic/Hidden Step, supported feat mapping and All-Purpose Tool casting preserve separate source/resource state under the 2014 policy. |
| C-06-S1 Sergio attack sequence | C-02a/C-01a | Extra Attack, Action Surge, Great Weapon Fighting, Great Weapon Master, Slasher and Savage Attacker apply only at their eligible windows. |
| C-06-S2 Sergio maneuvers | C-04b/C-03a | Disarming Attack, Parry, Precision Attack, Riposte and Trip Attack each spend a superiority die exactly once and apply their own target/save/reaction requirements. |
| C-06-S3 Sergio resilience | S-04a/C-04b | Second Wind, Indomitable, Adrenaline Rush and Relentless Endurance consume/reset correctly; temporary HP and zero-HP transitions agree across peers. |

Remaining proficiencies, senses, species/background traits, references and published equipment effects stay in the coverage catalog and must receive an explicit disposition. Narrative features such as Know Your Enemy need usable DM-mediated information flow, not necessarily automated secret-stat disclosure.

## Object and presentation slices

Follow [composition plan](OBJECT_ITEM_COMPOSITION.md). Inventory transfers reuse I-02; they do not have a separate chest implementation.

| Slice | Acceptance |
| --- | --- |
| O-06a | Attach inventory to chest and second entity; add/remove/transfer without a visual representation. Instances never share mutable contents. |
| O-06b | Add map representation and selection; opening inventory uses the same service. Representation does not imply durability. |
| O-06c | Add durability to chest and door; eligible damage/defenses resolve through host authority without duplicating creature rules. |
| O-07a | Destroy chest while another player loots; one authoritative transition, no duplication, configured surviving contents remain recoverable. |
| O-05a | Reload/reset restores entity IDs, contents, durability and open/closed state. |
| V-01a/V-02a | Each required melee/ranged/reaction attack has readable actor, target and outcome; missing/delayed animation cannot stall a turn. |
| V-03a | Map each selected spell to cast/target/impact presentation; all peers receive the confirmed result once. |
| V-04a | Persistent areas/auras/concentration effects follow authoritative lifetime and cleanup, including defeat and disconnect. |

Locks/traps remain supported extension directions; a comprehensive trap editor is not a release requirement. Working destruction default is recoverable surviving loot; make this configurable rather than hardcoding disappearance.

## Completion evidence and bounded follow-ups

For each slice, update ACTIVE_TASK with the smallest current behavior, source entry points, exact test command/report, actual outcome and next step. Pure rules need focused tests; UI needs visual inspection; state changes need host/client evidence. Only G-03 proves the integrated six-user rehearsal. Preserve the six gates in [FIRST_PLAYABLE](FIRST_PLAYABLE.md).

Content follow-ups are limited to missing spellbook selections, newer-only option mapping and fixture/loadout reconciliation. Hardware/address constraints are collected during F-02. These do not reopen settled rules, leveling, preparation or homebrew decisions and do not delay F-01. Record an affected slice as blocked if it needs a real table decision; continue independent authorized work.

See the [F-01 baseline](tasks/2026-12-12-f01-baseline-passed.md). No gameplay work or tests were performed while writing this plan.
