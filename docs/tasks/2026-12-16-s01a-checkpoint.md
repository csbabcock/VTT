# S-01a checkpoint before sheet editing

Updated 2026-12-16. S-01a skill and tool sources in review. Preserve the
2014 policy and Rowan's Artificer/Cartographer-only exception. No staging,
committing or runtime template changes. Keep confirmed starting loadouts.

## Verified checkout and source

- HEAD `063e7f15f33b416d1cc87c127059e228352f9255`; preserved uncommitted
  catalog, fixtures, screenshots, docs and validator.
- Fresh inventory: `Logs/DevelopmentHarness/snapshot-20261217-004506-107.json`.
  Inventory is not gameplay verification. Unity remains pinned to 6000.7.0a6;
  packages, assets, runtime templates and gameplay code were not edited.
- Five retained source PDFs and four older PDF/template pairs match fixture SHA-256
  hashes. All source targets are level 9. Older Apateon/Gideon/Joan/Sergio templates
  remain stale level-8 snapshots; Rowan has no older runtime template.
- Current source retains the authored-HP opt-in in `EnemyDefinition`,
  `DnD5eCharacterData` and `CharacterHitPoints`.

## Mapping completed; reconciliation open

[Coverage catalog](../PARTY_FEATURE_COVERAGE.md) links every occurrence to five
[fixture companions](../party-fixtures/README.md): **664 rows** (Apateon 79, Gideon 165,
Joan 182, Rowan 156, Sergio 82). Each records selected source or explicit unresolved
mapping, target disposition, parent task and PDF provenance plus pending acceptance
scenario. Duplicate inventory/attunement rows and spell casting sources/markers are
preserved. Only Rowan has an unresolved catalog row. Runtime acceptance remains open.

- 587 Automated, 60 Tracked, 16 Deferred and 1 Unresolved occurrence. Deferred
  occurrences refer only to the nine named homebrew effects, including their
  attunement echoes and Flamebearer-granted Cure Wounds. No active bonuses inferred.
- The user excluded eight newer-only spell names across nine rows from 2014
  preparation and casting. Retain as export history only without replacement.
- The user confirmed G-A001 and G-I012 are one ordinary 2014 shortsword with
  its family name. Rowan carries two separate 50-foot hempen ropes. Sergio
  starts with 208 GP including two extra coins above the 206 GP panel.
- Keep one of each repeated item, using Gideon's first stacks and Sergio's
  two-potion stack. The fixtures identify 21 duplicate rows and ten attunement
  references. Neither adds inventory. All five starting loadouts are confirmed.
- Joan's [casting record](../party-fixtures/joan-coverage.md) separates her book
  from nine conditional Staff of Power casts. Export timing labels remain
  provenance. Divine Smite maps to the 2014 class feature.

## Ability and proficiency reconciliation

All five current page 1 snapshots now include saving throws, initiative,
skill tiers, training and languages. The four older PDFs agree on scores
and proficiency markers. Their level-dependent bonuses remain stale.
Gideon’s screenshot confirms base 15/8/15/8/8/15 and +1 CON/+1 CHA.
His user-confirmed STR 16 includes Heavy Armor Master at creation.
Shield Master is Paladin 4 and +2 CHA is Paladin 8. Use Common only.
The starting longsword is +9 to hit and 1d8+7 with Dueling. AC stays 20.
Apateon’s 27-point buy is 8/15/13/8/12/15. Half-Elf adds +1 DEX, +1 CON
and +2 CHA. Magic Initiate (Warlock) is Bard 4. Bard 8 adds +1 WIS and
+1 CHA. Keep Common and Elvish only.
Joan’s screenshot confirms 8/14/14/15/12/8 before Harengon +1 INT/+2 WIS
and Wizard Telekinetic +1 INT. Final INT 17 and WIS 14 match the PDF.
Sergio rolled 17/16/15/11/15/12. Orc adds +2 STR and +1 CON. The user
confirmed Slasher (+1 STR) at Fighter 6 and Savage Attacker at 8. Great
Weapon Master at Fighter 4 is inferred from the remaining feat.
The user confirmed Nightstalker Rapier supplies Apateon's extra Stealth
point. Preserve +8 on page 1 and use +7 with A-I006 deferred.

## Skill and tool sources

The five fixtures now reconcile 28 trained skills (including two expertise
skills) and 17 displayed tool proficiencies against page 1. Preserve training
even when its exact source is unassigned. The user confirmed Apateon’s
and Rowan’s splits. Keep Rowan’s exact Sailor feature open. Joan keeps
Common, Celestial and Tinker’s Tools with the tool source open. Her skill
split is inferred from Sage, Cleric and Leporine Senses. Sergio’s Soldier
choice is Intimidation. Student of War grants Smith’s Tools.

## Validation

`& ./tools/TestPartyCoverage.ps1` passes all 664 IDs/names/order, quantities,
spell sources/markers, required fields, five fixture paths/status/levels, retained
hashes and nine-effect deferral checks. The expanded validator also checks
Joan's starting book, Atlas assignments, inventory references, spell exclusions,
starting equipment and per-character handoff counts.
The checks cover 90 skill totals, 30 saves, five initiative values and
all five score breakdowns, Joan’s casting and Gideon’s four attacks. In-memory negative checks
rejected STR 19 at release, a doubled attack bonus, a repeated aura and
an altered initiative modifier.
Five additional in-memory checks rejected swapped Bard/Lore skills,
duplicate Smith’s Tools, missing Mason’s Tools, an extra language and
an unknown grant. All 786 local file links and `git diff --check` passed. A missing Spellguard Shield row
was found by validation, restored, and subsequent Gideon IDs corrected.
No Unity compile, gameplay tests, UI inspection or multiplayer run was needed/run.
See the [S-01a mapping handoff](2026-12-15-s01a-source-mapping.md).

## Preserved evidence limits

[F-05 runtime handoff](2026-12-13-f05-host-runtime.md): single-host spawn,
selection/authorization, turns/removal and authored-HP/position reset checked.
Post-fix checks passed **17/17 EnemyEncounterTests and 4/4 CharacterHitPoints**;
full suite was not rerun after that fix. Manual DM movement/attack UI, remote-client
permissions/replication and live multiplayer remain unverified. Earlier F-03/F-04
and [S-02a](2026-12-13-s02a-character-creation.md) reports retain their original
scope/date; they are not acceptance for these content mappings.

## Preserved decisions

All five equipment panels and Joan's spell pages were reviewed. On
2026-12-15 the user confirmed all 11 displayed leveled Wizard spells as Joan's
starting book. Keep preparations editable and separate. The user also confirmed
that the held Time Weaver Stopwatch accounts for Joan's +1 to spell attacks and
ignores Half Cover on those attacks. Both effects remain deferred. Use Cleric +6
and Wizard +7 before other active equipment, preserving exported +7/+8 and DCs 14/15.

The user confirmed Rowan created the boots, cloak and trident. Start with breastplate,
shield and trident, tool stowed (AC 18, DC 16/+8). The [Rowan fixture](../party-fixtures/rowan.json)
records the screenshot and ability contributions. Firbolg raises STR, CON and INT.
War Caster 2014 leaves INT 18. The user explicitly left Martial Weapon Training open.
DEX 17 precedes that decision. Do not finalize DEX or trident proficiency.
The validator checks the screenshot hash, exported totals and plan references.

The user confirmed all five PCs start carrying Rowan's active maps. A-I012 is
historical only. The [Atlas checks](../party-fixtures/rowan-coverage.md#atlas-acceptance)
cover initiative, position privacy, targeting, expiry and Portal Jump. Current
initiative uses a d20 plus a modifier. Awareness is still pending implementation.

## Historical follow-up (paused by user direction)

Reconcile ability and proficiency sources before rewriting runtime templates.
Confirm Sergio’s Soldier gaming choice, Gideon’s skill and tool sources
and his custom background feature. Recheck AC and active actions against the
[confirmed loadouts](2026-12-15-s01a-source-mapping.md#confirmed-starting-equipment).
Joan starts with a free hand, Flame Tongue attuned and stowed, staff stowed
and unattuned (10/20 displayed charges). Keep R-F047 open. F-06 remains pending.
