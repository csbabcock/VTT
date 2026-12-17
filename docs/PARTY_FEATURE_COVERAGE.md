# Party feature coverage checklist

Captured 2026-12-11; source audit and per-entry mappings updated 2026-12-15. This catalog
supports the implementation plan; no implementation or acceptance pass is implied.

## Policy and evidence

Rules decision (confirmed): Rowan keeps the Artificer class and Cartographer subclass from the supplied published Eberron: Forge of the Artificer sheet. This is the sole revised-rules exception. Everything else uses 2014 rules, including spells, feats, equipment and general combat. Exported 2024 labels outside the retained class/subclass mechanics are provenance only, not selected rules. This supersedes the earlier discretionary mixed-edition policy.

All six first-encounter gates remain mandatory: fully functional character sheets, inventory, interactable objects, animated attacks, spell FX, and 5e combat under the agreed 2014 rules. Manual adjudication cannot substitute for a missing system.

Authoritative source PDFs are retained under
[`Assets/GameData/CharacterSheets/PartyReleaseSource/`](../Assets/GameData/CharacterSheets/PartyReleaseSource/)
with SHA-256 values in [`party-fixtures`](party-fixtures/README.md). They match the
originals in `C:\Users\VULTRON\Documents\D&D\Ephesia\PCs\Character Sheets`
byte-for-byte. Each section identifies PDF pages (one-based). Values were recovered
from page widget annotations: ordinary text extraction contains mostly blank form
labels and the canonical form field tree is empty. Preserve duplicates, quantities,
spell source and preparation markers; these exports are snapshots, not authoritative
rules specifications. The four older in-project PDFs and JSON templates are stale
lower-level snapshots; do not use them as current party fixtures.

Every unchecked row is required coverage to resolve, not a claim of current support.
For S-01a, each entry must record its selected rules source (or explicitly remain
unresolved), disposition, parent task, and acceptance evidence. Use **Automated** as
the target for mechanical actions, costs, timing, defenses and effects; **Tracked**
for reference/narrative content with an identified usable tracking path; **Deferred**
only for the nine user-deferred homebrew effects; and **Unresolved** when source or
mapping still needs investigation. These describe intended treatment, not completion.
Actual implementation and host/client evidence remain unverified until recorded.
Unsupported required entries block release; tracking alone does not satisfy
mechanical combat requirements.

The nine newer-only spell rows marked Tracked are export history only by table decision. Exclude them from preparation and casting without replacement. R-F047 remains open.

### Per-entry mapping records

Every feature, attack, item and spell row below has a mapping link. The linked
records are part of this catalog: [Apateon](party-fixtures/apateon-coverage.md),
[Gideon](party-fixtures/gideon-coverage.md), [Joan](party-fixtures/joan-coverage.md),
[Rowan](party-fixtures/rowan-coverage.md), [Sergio](party-fixtures/sergio-coverage.md).
IDs distinguish feature (`F`), attack (`A`), inventory (`I`) and spell (`S`)
occurrences within each character. Duplicate names, source/marker pairs,
quantities and attunement rows are intentionally retained; rows are not item
instances or additional resource pools until reconciled.

The original references and generic checklist wording below remain export
provenance. The mapping's **Selected rules source** and **Disposition** govern
the release target. Its **Acceptance evidence** distinguishes the retained PDF
page from the pending implementation scenario; no row claims a runtime pass.
Unresolved rows have a recorded investigation/decision requirement, not an
invented replacement. Run `tools/TestPartyCoverage.ps1` for structural coverage
and fixture hash checks; it does not verify mechanics or gameplay.

## Shared acceptance scenarios

- [ ] S-02/S-03/S-06: each named sheet preserves abilities, proficiency/expertise, saves, skills, senses, movement, HP, hit dice, resources and private notes through edit/save/reload; authorized viewers see the correct data.
- [ ] S-04/C-01/C-04: rests, temporary HP, death, action/bonus action/reaction budgets, concentration and effect expiry resolve once and agree across host/client.
- [ ] I-01 through I-05: preserve item instances, quantities, currency and attunement; equip effects, ammunition, charges, consumables and contested transfers work without duplication.
- [ ] O-01 through O-05: confirm and exercise required doors, containers and switches; include item creation, dropped/disarmed objects and map-holder access where party features require them.
- [ ] V-01/V-02: animate each required equipped attack and reaction; confirmed outcomes drive presentation.
- [ ] C-05/V-03/V-04: each agreed spell entry below has casting source, ability, resource, targets, save/attack, effect, concentration/duration and readable FX; no one-demo-spell substitution.
- [ ] G-03: run all five characters plus DM in a Windows rehearsal exercising all six systems.

## Confirmed preparation requirement

The user confirmed that changing spell preparations must be supported. Implement class-appropriate preparation selection, limits, always-prepared entries and save/reload; retain separate spellbook/known-spell and casting-source rules. Do not freeze characters to the PDF preparation snapshot. Exact additional catalog breadth remains to be enumerated.

## Confirmed scope and remaining decisions

- Confirmed: release covers the five level-9 characters; leveling is deferred. Sheet editing and preparation changes remain required.
- Confirmed: use 2014 versions of spells, feats and combat rules; ignore exported mastery labels as implementation requirements. Entries without a suitable 2014-era counterpart require explicit reconciliation, not invented replacements. Existing supplemental class/species choices remain recorded; this does not mean PHB-only content.
- Confirmed: the nine named homebrew items below are deferred. Their effects do not gate this release; preserve their names as inert inventory records if retained, and do not silently apply their bonuses. Reconcile derived sheet totals/loadouts before acceptance.
- Planned item authoring: reusable definitions through ScriptableObject assets/Inspector initially, with a future GUI using the same validated data model. New combinations of supported effects should not require editing core code. Novel mechanics may require a new effect implementation.
- Confirmed object direction: independent entity capabilities for inventory, map representation and durability; see [object and item plan](OBJECT_ITEM_COMPOSITION.md).
- Confirmed: retain Rowan's supplied revised Artificer/Cartographer class and subclass features. Use 2014 versions for everything else. During content mapping, flag newer-only non-class options with no counterpart rather than inventing substitutions; this does not reopen the settled policy.
- Joan's [starting book](party-fixtures/joan-coverage.md#starting-book-and-preparations) is confirmed as the eleven displayed leveled Wizard spells. Legal preparation catalogs and discretionary selections remain open.
- Starting equipment is confirmed in the five fixtures. Rowan starts at DC 16/+8 with the tool stowed. DC 17/+9 requires holding the attuned tool. Recheck derived totals after ability reconciliation.

Deferred homebrew: Nightstalker Rapier, Ring of Warding Wraiths, Cloak of Etherealness, Necklace of Scrying, Umbral Gauntlets, Flamebearer's Amulet, Vronti's Whip, Time Weaver Stopwatch, Spiritforged Longsword.

The per-sheet catalog below preserves original source labels, including 2024 references, for traceability. It is not the final selected rules specification.

## Apateon

Source: [`Apateon.pdf`](../Assets/GameData/CharacterSheets/PartyReleaseSource/Apateon.pdf), 5 pages; see the fixture for its SHA-256. Half-Elf / Bard 9.

Snapshot: STR 8, DEX 16, CON 14, INT 8, WIS 13, CHA 18, AC 15, MaxHP 66, Speed 30 ft. (Walking).

### Features and selected options

- [ ] Additional Bard Spells • TCoE 27 (p. 2). Automated [A-F001](party-fixtures/apateon-coverage.md).
- [ ] Hit Points • PHB 52 (p. 2). Automated [A-F002](party-fixtures/apateon-coverage.md).
- [ ] Proficiencies • PHB 52 (p. 2). Automated [A-F003](party-fixtures/apateon-coverage.md).
- [ ] Spellcasting • PHB 52 (p. 2). Automated [A-F004](party-fixtures/apateon-coverage.md).
- [ ] Bardic Inspiration • PHB 53 (p. 2). Automated [A-F005](party-fixtures/apateon-coverage.md).
- [ ] 4 / Short Rest • 1 Bonus Action (p. 2). Automated [A-F006](party-fixtures/apateon-coverage.md).
- [ ] Magical Inspiration • TCoE 27 (p. 2). Automated [A-F007](party-fixtures/apateon-coverage.md).
- [ ] Special (p. 2). Automated [A-F008](party-fixtures/apateon-coverage.md).
- [ ] Jack of All Trades • PHB 54 (p. 2). Automated [A-F009](party-fixtures/apateon-coverage.md).
- [ ] Song of Rest • PHB 54 (p. 2). Automated [A-F010](party-fixtures/apateon-coverage.md).
- [ ] Bard College • PHB 54 (p. 2). Tracked [A-F011](party-fixtures/apateon-coverage.md).
- [ ] College of Lore (p. 2). Tracked [A-F012](party-fixtures/apateon-coverage.md).
- [ ] Expertise • PHB 54 (p. 2). Automated [A-F013](party-fixtures/apateon-coverage.md).
- [ ] Bonus Proficiencies • PHB 54 (p. 2). Automated [A-F014](party-fixtures/apateon-coverage.md).
- [ ] Cutting Words • PHB 54 (p. 2). Automated [A-F015](party-fixtures/apateon-coverage.md).
- [ ] 1 Reaction (p. 2). Automated [A-F016](party-fixtures/apateon-coverage.md).
- [ ] Bardic Versatility • TCoE (p. 2). Tracked [A-F017](party-fixtures/apateon-coverage.md).
- [ ] Ability Score Improvement • PHB (p. 2). Automated [A-F018](party-fixtures/apateon-coverage.md).
- [ ] Font of Inspiration • PHB (p. 2). Automated [A-F019](party-fixtures/apateon-coverage.md).
- [ ] Countercharm • PHB (p. 2). Automated [A-F020](party-fixtures/apateon-coverage.md).
- [ ] 1 Action (p. 2). Automated [A-F021](party-fixtures/apateon-coverage.md).
- [ ] Additional Magical Secrets • PHB 55 (p. 2). Automated [A-F022](party-fixtures/apateon-coverage.md).
- [ ] Ability Score Increase • BR (p. 2). Automated [A-F023](party-fixtures/apateon-coverage.md).
- [ ] Darkvision • BR 39 (p. 2). Automated [A-F024](party-fixtures/apateon-coverage.md).
- [ ] Fey Ancestry • BR 39 (p. 2). Automated [A-F025](party-fixtures/apateon-coverage.md).
- [ ] Skill Versatility • BR 39 (p. 2). Automated [A-F026](party-fixtures/apateon-coverage.md).
- [ ] Languages • BR (p. 2). Tracked [A-F027](party-fixtures/apateon-coverage.md).
- [ ] Magic Initiate (Warlock) • PHB (p. 2). Automated [A-F028](party-fixtures/apateon-coverage.md).

### Attacks and equipment

- Deferred: Nightstalker Rapier attack mechanics; use the confirmed ordinary Rapier for release validation. Mapping: [A-I006](party-fixtures/apateon-coverage.md) (same deferred item effect, not an additional item).
- [ ] Rapier (p. 1). Automated [A-A001](party-fixtures/apateon-coverage.md).
- [ ] Eldritch Blast (p. 1). Automated [A-A002](party-fixtures/apateon-coverage.md).
- [ ] Unarmed Strike (p. 1). Automated [A-A003](party-fixtures/apateon-coverage.md).

| Item | Quantity | Page | Coverage |
| --- | --- | --- | --- |
| Mac-Fuirmidh Cittern | 1 | 2 | Automated [A-I001](party-fixtures/apateon-coverage.md) |
| Mystery Key | 1 | 2 | Automated [A-I002](party-fixtures/apateon-coverage.md) |
| Potion of Healing | 2 | 2 | Automated [A-I003](party-fixtures/apateon-coverage.md) |
| Ring of Warding Wraiths | 1 | 2 | Deferred [A-I004](party-fixtures/apateon-coverage.md) |
| Cloak of Etherealness | 1 | 2 | Deferred [A-I005](party-fixtures/apateon-coverage.md) |
| Nightstalker Rapier | 1 | 2 | Deferred [A-I006](party-fixtures/apateon-coverage.md) |
| Adventurer’s Map | 1 | 2 | Automated [A-I007](party-fixtures/apateon-coverage.md) |
| Necklace of Scrying | 1 | 2 | Deferred [A-I008](party-fixtures/apateon-coverage.md) |
| Rapier | 1 | 2 | Automated [A-I009](party-fixtures/apateon-coverage.md) |
| Backpack | 1 | 2 | Automated [A-I010](party-fixtures/apateon-coverage.md) |
| Clothes, Common | 1 | 2 | Tracked [A-I011](party-fixtures/apateon-coverage.md) |
| Cartographers map | 0 | 2 | Tracked [A-I012](party-fixtures/apateon-coverage.md) |
| Studded Leather | 1 | 2 | Automated [A-I013](party-fixtures/apateon-coverage.md) |
| Rations | 1 | 2 | Automated [A-I014](party-fixtures/apateon-coverage.md) |
| Rations | 1 | 2 | Automated [A-I015](party-fixtures/apateon-coverage.md) |
| Rations | 1 | 2 | Automated [A-I016](party-fixtures/apateon-coverage.md) |
| Rations | 1 | 2 | Automated [A-I017](party-fixtures/apateon-coverage.md) |
| Necklace of Scrying | 1 | 2 | Deferred [A-I018](party-fixtures/apateon-coverage.md) |
| Mac-Fuirmidh Cittern (attuned) | 1 | 2 | Automated [A-I019](party-fixtures/apateon-coverage.md) |
| Ring of Warding Wraiths (attuned) | 1 | 2 | Deferred [A-I020](party-fixtures/apateon-coverage.md) |
| Cloak of Etherealness (attuned) | 1 | 2 | Deferred [A-I021](party-fixtures/apateon-coverage.md) |

### Spell coverage

Each row remains open for C-05/C-06 and V-03/V-04. Preserve casting-source distinctions even when names repeat.

| Spell | Marker | Source | Reference | Page | Acceptance |
| --- | --- | --- | --- | --- | --- |
| Message | O | Bard | PHB 259 | 5 | Automated [A-S001](party-fixtures/apateon-coverage.md) |
| Vicious Mockery | O | Bard | PHB-2024 337 | 5 | Automated [A-S002](party-fixtures/apateon-coverage.md) |
| Minor Illusion | O | Bard | PHB-2024 298 | 5 | Automated [A-S003](party-fixtures/apateon-coverage.md) |
| Eldritch Blast | O | Magic Initiate (Warlock) | PHB 237 | 5 | Automated [A-S004](party-fixtures/apateon-coverage.md) |
| Mind Sliver | O | Magic Initiate (Warlock) | TCoE 108 | 5 | Automated [A-S005](party-fixtures/apateon-coverage.md) |
| Healing Word | O | Bard | PHB 250 | 5 | Automated [A-S006](party-fixtures/apateon-coverage.md) |
| Command | O | Bard | PHB 223 | 5 | Automated [A-S007](party-fixtures/apateon-coverage.md) |
| Dissonant Whispers | O | Bard | PHB 234 | 5 | Automated [A-S008](party-fixtures/apateon-coverage.md) |
| Silvery Barbs | O | Bard | SACoC 38 | 5 | Automated [A-S009](party-fixtures/apateon-coverage.md) |
| Cure Wounds | O | Mac-Fuirmidh Cittern | PHB 230 | 5 | Automated [A-S010](party-fixtures/apateon-coverage.md) |
| Fog Cloud | O | Mac-Fuirmidh Cittern | PHB 243 | 5 | Automated [A-S011](party-fixtures/apateon-coverage.md) |
| Protection from Evil and Good | O | Mac-Fuirmidh Cittern | PHB 270 | 5 | Automated [A-S012](party-fixtures/apateon-coverage.md) |
| Hex | O | Magic Initiate (Warlock) | PHB 251 | 5 | Automated [A-S013](party-fixtures/apateon-coverage.md) |
| Suggestion | O | Bard | PHB 279 | 5 | Automated [A-S014](party-fixtures/apateon-coverage.md) |
| Hold Person | O | Bard | PHB-2024 286 | 5 | Automated [A-S015](party-fixtures/apateon-coverage.md) |
| Mirror Image | O | Bard | PHB-2024 299 | 5 | Automated [A-S016](party-fixtures/apateon-coverage.md) |
| Barkskin | O | Mac-Fuirmidh Cittern | PHB 217 | 5 | Automated [A-S017](party-fixtures/apateon-coverage.md) |
| Invisibility | O | Mac-Fuirmidh Cittern | PHB 254 | 5 | Automated [A-S018](party-fixtures/apateon-coverage.md) |
| Levitate | O | Mac-Fuirmidh Cittern | PHB 255 | 5 | Automated [A-S019](party-fixtures/apateon-coverage.md) |
| Ray of Enfeeblement | O | Additional Magical Secrets | PHB 271 | 5 | Automated [A-S020](party-fixtures/apateon-coverage.md) |
| Slow | O | Bard | PHB 277 | 5 | Automated [A-S021](party-fixtures/apateon-coverage.md) |
| Hypnotic Pattern | O | Bard | PHB 252 | 5 | Automated [A-S022](party-fixtures/apateon-coverage.md) |
| Fly | O | Mac-Fuirmidh Cittern | PHB 243 | 5 | Automated [A-S023](party-fixtures/apateon-coverage.md) |
| Lightning Bolt | O | Additional Magical Secrets | PHB-2024 292 | 5 | Automated [A-S024](party-fixtures/apateon-coverage.md) |
| Polymorph | O | Bard | PHB-2024 306 | 5 | Automated [A-S025](party-fixtures/apateon-coverage.md) |
| Greater Invisibility | O | Bard | PHB-2024 281 | 5 | Automated [A-S026](party-fixtures/apateon-coverage.md) |
| Hold Monster | O | Bard | PHB-2024 285 | 5 | Automated [A-S027](party-fixtures/apateon-coverage.md) |

## Gideon

Source: [`Gideon.pdf`](../Assets/GameData/CharacterSheets/PartyReleaseSource/Gideon.pdf), 7 pages; see the fixture for its SHA-256. Variant Human / Paladin 9.

Snapshot: STR 19, DEX 8, CON 16, INT 8, WIS 8, CHA 18, AC 20, MaxHP 85, Speed 30 ft. (Walking).

Release STR is 16 including Heavy Armor Master. See the [Gideon checks](party-fixtures/gideon-coverage.md#strength-and-proficiency-checks) for the confirmed point buy and derived changes.

### Features and selected options

- [ ] Hit Points • PHB 84 (p. 2). Automated [G-F001](party-fixtures/gideon-coverage.md).
- [ ] Proficiencies • PHB 84 (p. 2). Automated [G-F002](party-fixtures/gideon-coverage.md).
- [ ] Divine Sense • PHB 84 (p. 2). Automated [G-F003](party-fixtures/gideon-coverage.md).
- [ ] 5 / Long Rest • 1 Action (p. 2). Automated [G-F004](party-fixtures/gideon-coverage.md).
- [ ] Lay on Hands • PHB 84 (p. 2). Automated [G-F005](party-fixtures/gideon-coverage.md).
- [ ] Lay on Hands Pool: 45 / Long Rest • 1 Action (p. 2). Automated [G-F006](party-fixtures/gideon-coverage.md).
- [ ] Additional Paladin Spells • TCoE 52 (p. 2). Automated [G-F007](party-fixtures/gideon-coverage.md).
- [ ] Fighting Style • PHB 84 (p. 2). Automated [G-F008](party-fixtures/gideon-coverage.md).
- [ ] Dueling • PHB (p. 2). Automated [G-F009](party-fixtures/gideon-coverage.md).
- [ ] Spellcasting • PHB 84 (p. 2). Automated [G-F010](party-fixtures/gideon-coverage.md).
- [ ] Divine Smite • PHB 85 (p. 2). Automated [G-F011](party-fixtures/gideon-coverage.md).
- [ ] Special (p. 2). Automated [G-F012](party-fixtures/gideon-coverage.md).
- [ ] Harness Divine Power • TCoE 53 (p. 2). Automated [G-F013](party-fixtures/gideon-coverage.md).
- [ ] 2 / Long Rest • 1 Bonus Action (p. 2). Automated [G-F014](party-fixtures/gideon-coverage.md).
- [ ] Divine Health • PHB 85 (p. 2). Automated [G-F015](party-fixtures/gideon-coverage.md).
- [ ] Sacred Oath • PHB 85 (p. 2). Tracked [G-F016](party-fixtures/gideon-coverage.md).
- [ ] Oath of Redemption (p. 2). Tracked [G-F017](party-fixtures/gideon-coverage.md).
- [ ] Channel Divinity: 1 / Short Rest • 1 Action (p. 2). Automated [G-F018](party-fixtures/gideon-coverage.md).
- [ ] Oath Spells • XGtE 39 (p. 2). Automated [G-F019](party-fixtures/gideon-coverage.md).
- [ ] Channel Divinity • XGtE 39 (p. 2). Automated [G-F020](party-fixtures/gideon-coverage.md).
- [ ] Channel Divinity: Emissary of Peace: 1 Bonus Action (p. 2). Automated [G-F021](party-fixtures/gideon-coverage.md).
- [ ] Channel Divinity: Rebuke the Violent: 1 Reaction (p. 2). Automated [G-F022](party-fixtures/gideon-coverage.md).
- [ ] Martial Versatility • TCoE 53 (p. 2). Tracked [G-F023](party-fixtures/gideon-coverage.md).
- [ ] Ability Score Improvement • PHB 85 (p. 2). Automated [G-F024](party-fixtures/gideon-coverage.md).
- [ ] Extra Attack • PHB 85 (p. 2). Automated [G-F025](party-fixtures/gideon-coverage.md).
- [ ] 1 Action (p. 2). Automated [G-F026](party-fixtures/gideon-coverage.md).
- [ ] Aura of Protection • PHB 85 (p. 2). Automated [G-F027](party-fixtures/gideon-coverage.md).
- [ ] Aura of the Guardian • XGtE 39 (p. 2). Automated [G-F028](party-fixtures/gideon-coverage.md).
- [ ] 1 Reaction (p. 2). Automated [G-F029](party-fixtures/gideon-coverage.md).
- [ ] Languages • BR 31 (p. 3). Tracked [G-F030](party-fixtures/gideon-coverage.md).
- [ ] Ability Score Increase • BR 31 (p. 3). Automated [G-F031](party-fixtures/gideon-coverage.md).
- [ ] Skills • BR 31 (p. 3). Automated [G-F032](party-fixtures/gideon-coverage.md).
- [ ] Feat • BR 31 (p. 3). Automated [G-F033](party-fixtures/gideon-coverage.md).
- [ ] Shield Master • PHB 170 (p. 3). Automated [G-F034](party-fixtures/gideon-coverage.md).
- [ ] Shield Master Shove: 1 Bonus Action (p. 3). Automated [G-F035](party-fixtures/gideon-coverage.md).
- [ ] Shield Master Evasion: 1 Reaction (p. 3). Automated [G-F036](party-fixtures/gideon-coverage.md).
- [ ] Heavy Armor Master • PHB 167 (p. 3). Automated [G-F037](party-fixtures/gideon-coverage.md).

### Attacks and equipment

- [ ] Father's Short Sword (p. 1). Automated [G-A001](party-fixtures/gideon-coverage.md).
- [ ] Javelin (p. 1). Automated [G-A002](party-fixtures/gideon-coverage.md).
- [ ] Longsword, +2 (p. 1). Automated [G-A003](party-fixtures/gideon-coverage.md).
- [ ] Unarmed Strike (p. 1). Automated [G-A004](party-fixtures/gideon-coverage.md).

| Item | Quantity | Page | Coverage |
| --- | --- | --- | --- |
| Boots of Elvenkind | 1 | 2 | Automated [G-I001](party-fixtures/gideon-coverage.md) |
| Umbral Gauntlets | 1 | 2 | Deferred [G-I002](party-fixtures/gideon-coverage.md) |
| Spellguard Shield | 1 | 2 | Automated [G-I003](party-fixtures/gideon-coverage.md) |
| Adamantine Plate | 1 | 2 | Automated [G-I004](party-fixtures/gideon-coverage.md) |
| Longsword, +2 | 1 | 2 | Automated [G-I005](party-fixtures/gideon-coverage.md) |
| Flamebearer’s Amulet | 1 | 2 | Deferred [G-I006](party-fixtures/gideon-coverage.md) |
| Vronti’s Whip | 1 | 2 | Deferred [G-I007](party-fixtures/gideon-coverage.md) |
| Adventurer’s Map | 1 | 2 | Automated [G-I008](party-fixtures/gideon-coverage.md) |
| Shield | 1 | 2 | Automated [G-I009](party-fixtures/gideon-coverage.md) |
| Longsword | 1 | 2 | Automated [G-I010](party-fixtures/gideon-coverage.md) |
| Javelin | 5 | 2 | Automated [G-I011](party-fixtures/gideon-coverage.md) |
| Father's Short Sword | 1 | 2 | Automated [G-I012](party-fixtures/gideon-coverage.md) |
| Backpack | 1 | 2 | Automated [G-I013](party-fixtures/gideon-coverage.md) |
| Clothes, Fine | 1 | 2 | Tracked [G-I014](party-fixtures/gideon-coverage.md) |
| Signet Ring | 1 | 2 | Tracked [G-I015](party-fixtures/gideon-coverage.md) |
| Holy Symbol | 1 | 2 | Automated [G-I016](party-fixtures/gideon-coverage.md) |
| Hooded Lantern | 1 | 2 | Automated [G-I017](party-fixtures/gideon-coverage.md) |
| Potion of Healing | 3 | 2 | Automated [G-I018](party-fixtures/gideon-coverage.md) |
| Standard Cultist Mask | 2 | 2 | Tracked [G-I019](party-fixtures/gideon-coverage.md) |
| Gold Cultist Mask | 1 | 2 | Tracked [G-I020](party-fixtures/gideon-coverage.md) |
| Bedroll | 1 | 2 | Tracked [G-I021](party-fixtures/gideon-coverage.md) |
| Mess Kit | 1 | 2 | Tracked [G-I022](party-fixtures/gideon-coverage.md) |
| Letter from Icarion | 1 | 2 | Tracked [G-I023](party-fixtures/gideon-coverage.md) |
| Letter from Ironhawk | 1 | 2 | Tracked [G-I024](party-fixtures/gideon-coverage.md) |
| Rations (1 day) | 10 | 2 | Automated [G-I025](party-fixtures/gideon-coverage.md) |
| Rations (1 day) | 9 | 2 | Automated [G-I026](party-fixtures/gideon-coverage.md) |
| Umbral Gauntlets (attuned) | 1 | 2 | Deferred [G-I027](party-fixtures/gideon-coverage.md) |
| Flamebearer’s Amulet (attuned) | 1 | 2 | Deferred [G-I028](party-fixtures/gideon-coverage.md) |
| Rope, Hempen (50 feet) | 1 | 4 | Automated [G-I029](party-fixtures/gideon-coverage.md) |
| Tinderbox | 1 | 4 | Automated [G-I030](party-fixtures/gideon-coverage.md) |
| Torch | 10 | 4 | Automated [G-I031](party-fixtures/gideon-coverage.md) |
| Waterskin | 1 | 4 | Automated [G-I032](party-fixtures/gideon-coverage.md) |
| Smith's Tools | 1 | 4 | Automated [G-I033](party-fixtures/gideon-coverage.md) |
| Bedroll | 1 | 4 | Tracked [G-I034](party-fixtures/gideon-coverage.md) |
| Mess Kit | 1 | 4 | Tracked [G-I035](party-fixtures/gideon-coverage.md) |
| Potion of Healing | 1 | 4 | Automated [G-I036](party-fixtures/gideon-coverage.md) |
| Rations (1 day) | 10 | 4 | Automated [G-I037](party-fixtures/gideon-coverage.md) |
| Rope, Hempen (50 feet) | 1 | 4 | Automated [G-I038](party-fixtures/gideon-coverage.md) |
| Tinderbox | 1 | 4 | Automated [G-I039](party-fixtures/gideon-coverage.md) |
| Torch | 10 | 4 | Automated [G-I040](party-fixtures/gideon-coverage.md) |
| Waterskin | 1 | 4 | Automated [G-I041](party-fixtures/gideon-coverage.md) |
| Standard Cultist Mask | 2 | 4 | Tracked [G-I042](party-fixtures/gideon-coverage.md) |
| Gold Cultist Mask | 1 | 4 | Tracked [G-I043](party-fixtures/gideon-coverage.md) |

### Spell coverage

Each row remains open for C-05/C-06 and V-03/V-04. Preserve casting-source distinctions even when names repeat.

| Spell | Marker | Source | Reference | Page | Acceptance |
| --- | --- | --- | --- | --- | --- |
| Thunderous Smite | O | Paladin | PHB 282 | 6 | Automated [G-S001](party-fixtures/gideon-coverage.md) |
| Divine Favor | O | Paladin | PHB 234 | 6 | Automated [G-S002](party-fixtures/gideon-coverage.md) |
| Shield of Faith | O | Paladin | PHB 275 | 6 | Automated [G-S003](party-fixtures/gideon-coverage.md) |
| Protection from Evil and Good | O | Paladin | PHB 270 | 6 | Automated [G-S004](party-fixtures/gideon-coverage.md) |
| Searing Smite | O | Paladin | PHB 274 | 6 | Automated [G-S005](party-fixtures/gideon-coverage.md) |
| Cure Wounds | O | Paladin | PHB 230 | 6 | Automated [G-S006](party-fixtures/gideon-coverage.md) |
| Wrathful Smite | O | Paladin | PHB 289 | 6 | Automated [G-S007](party-fixtures/gideon-coverage.md) |
| Sanctuary | P | Paladin (Always Prepared) | PHB 272 | 6 | Automated [G-S008](party-fixtures/gideon-coverage.md) |
| Sleep | P | Paladin (Always Prepared) | PHB 276 | 6 | Automated [G-S009](party-fixtures/gideon-coverage.md) |
| Bless | O | Paladin | PHB 219 | 6 | Automated [G-S010](party-fixtures/gideon-coverage.md) |
| Command | O | Paladin | PHB 223 | 6 | Automated [G-S011](party-fixtures/gideon-coverage.md) |
| Detect Evil and Good | O | Paladin | PHB 231 | 6 | Automated [G-S012](party-fixtures/gideon-coverage.md) |
| Detect Magic | O | Paladin | PHB 231 | 6 | Automated [G-S013](party-fixtures/gideon-coverage.md) |
| Detect Poison and Disease | O | Paladin | PHB 231 | 6 | Automated [G-S014](party-fixtures/gideon-coverage.md) |
| Heroism | O | Paladin | PHB 250 | 6 | Automated [G-S015](party-fixtures/gideon-coverage.md) |
| Purify Food and Drink | O | Paladin | PHB 270 | 6 | Automated [G-S016](party-fixtures/gideon-coverage.md) |
| Compelled Duel | O | Paladin | PHB 224 | 6 | Automated [G-S017](party-fixtures/gideon-coverage.md) |
| Ceremony | O | Paladin | XGtE 151 | 6 | Automated [G-S018](party-fixtures/gideon-coverage.md) |
| Divine Smite | O | Paladin | PHB-2024 265 | 6 | Automated [G-S019](party-fixtures/gideon-coverage.md) |
| Protection from Evil and Good | O | Paladin | PHB-2024 309 | 6 | Automated [G-S020](party-fixtures/gideon-coverage.md) |
| Purify Food and Drink | O | Paladin | PHB-2024 310 | 6 | Automated [G-S021](party-fixtures/gideon-coverage.md) |
| Bless | O | Paladin | PHB-2024 247 | 6 | Automated [G-S022](party-fixtures/gideon-coverage.md) |
| Command | O | Paladin | PHB-2024 251 | 6 | Automated [G-S023](party-fixtures/gideon-coverage.md) |
| Compelled Duel | O | Paladin | PHB-2024 252 | 6 | Automated [G-S024](party-fixtures/gideon-coverage.md) |
| Searing Smite | O | Paladin | PHB-2024 314 | 6 | Automated [G-S025](party-fixtures/gideon-coverage.md) |
| Shield of Faith | O | Paladin | PHB-2024 316 | 6 | Automated [G-S026](party-fixtures/gideon-coverage.md) |
| Cure Wounds | O | Paladin | PHB-2024 259 | 6 | Automated [G-S027](party-fixtures/gideon-coverage.md) |
| Detect Evil and Good | O | Paladin | PHB-2024 261 | 6 | Automated [G-S028](party-fixtures/gideon-coverage.md) |
| Detect Poison and Disease | O | Paladin | PHB-2024 262 | 6 | Automated [G-S029](party-fixtures/gideon-coverage.md) |
| Detect Magic | O | Paladin | PHB-2024 262 | 6 | Automated [G-S030](party-fixtures/gideon-coverage.md) |
| Divine Favor | O | Paladin | PHB-2024 265 | 6 | Automated [G-S031](party-fixtures/gideon-coverage.md) |
| Heroism | O | Paladin | PHB-2024 285 | 6 | Automated [G-S032](party-fixtures/gideon-coverage.md) |
| Thunderous Smite | O | Paladin | PHB-2024 334 | 6 | Automated [G-S033](party-fixtures/gideon-coverage.md) |
| Wrathful Smite | O | Paladin | PHB-2024 343 | 6 | Automated [G-S034](party-fixtures/gideon-coverage.md) |
| Cure Wounds | O | Flamebearer’s Amulet | PHB-2024 259 | 6 | Deferred [G-S035](party-fixtures/gideon-coverage.md) |
| Lesser Restoration | O | Paladin | PHB 255 | 6 | Automated [G-S036](party-fixtures/gideon-coverage.md) |
| Calm Emotions | P | Paladin (Always Prepared) | PHB 221 | 6 | Automated [G-S037](party-fixtures/gideon-coverage.md) |
| Hold Person | P | Paladin (Always Prepared) | PHB 251 | 6 | Automated [G-S038](party-fixtures/gideon-coverage.md) |
| Aid | O | Paladin | PHB 211 | 6 | Automated [G-S039](party-fixtures/gideon-coverage.md) |
| Find Steed | O | Paladin | PHB 240 | 6 | Automated [G-S040](party-fixtures/gideon-coverage.md) |
| Locate Object | O | Paladin | PHB 256 | 6 | Automated [G-S041](party-fixtures/gideon-coverage.md) |
| Magic Weapon | O | Paladin | PHB 257 | 6 | Automated [G-S042](party-fixtures/gideon-coverage.md) |
| Protection from Poison | O | Paladin | PHB 270 | 6 | Automated [G-S043](party-fixtures/gideon-coverage.md) |
| Zone of Truth | O | Paladin | PHB 289 | 6 | Automated [G-S044](party-fixtures/gideon-coverage.md) |
| Branding Smite | O | Paladin | PHB 219 | 6 | Automated [G-S045](party-fixtures/gideon-coverage.md) |
| Shining Smite | O | Paladin | PHB-2024 316 | 6 | Tracked [G-S046](party-fixtures/gideon-coverage.md) |
| Aid | O | Paladin | PHB-2024 239 | 7 | Automated [G-S047](party-fixtures/gideon-coverage.md) |
| Find Steed | O | Paladin | PHB-2024 272 | 7 | Automated [G-S048](party-fixtures/gideon-coverage.md) |
| Prayer of Healing | O | Paladin | PHB-2024 307 | 7 | Automated [G-S049](party-fixtures/gideon-coverage.md) |
| Protection from Poison | O | Paladin | PHB-2024 310 | 7 | Automated [G-S050](party-fixtures/gideon-coverage.md) |
| Gentle Repose | O | Paladin | PHB-2024 278 | 7 | Automated [G-S051](party-fixtures/gideon-coverage.md) |
| Locate Object | O | Paladin | PHB-2024 293 | 7 | Automated [G-S052](party-fixtures/gideon-coverage.md) |
| Lesser Restoration | O | Paladin | PHB-2024 291 | 7 | Automated [G-S053](party-fixtures/gideon-coverage.md) |
| Magic Weapon | O | Paladin | PHB-2024 295 | 7 | Automated [G-S054](party-fixtures/gideon-coverage.md) |
| Warding Bond | O | Paladin | PHB-2024 340 | 7 | Automated [G-S055](party-fixtures/gideon-coverage.md) |
| Zone of Truth | O | Paladin | PHB-2024 343 | 7 | Automated [G-S056](party-fixtures/gideon-coverage.md) |
| Searing Orb | O | Paladin | DDBD | 7 | Tracked [G-S057](party-fixtures/gideon-coverage.md) |
| Pinky Swear | O | Paladin | DDBD | 7 | Tracked [G-S058](party-fixtures/gideon-coverage.md) |
| Counterspell | P | Paladin (Always Prepared) | PHB 228 | 7 | Automated [G-S059](party-fixtures/gideon-coverage.md) |
| Hypnotic Pattern | P | Paladin (Always Prepared) | PHB 252 | 7 | Automated [G-S060](party-fixtures/gideon-coverage.md) |
| Create Food and Water | O | Paladin | PHB 229 | 7 | Automated [G-S061](party-fixtures/gideon-coverage.md) |
| Daylight | O | Paladin | PHB 230 | 7 | Automated [G-S062](party-fixtures/gideon-coverage.md) |
| Dispel Magic | O | Paladin | PHB 234 | 7 | Automated [G-S063](party-fixtures/gideon-coverage.md) |
| Magic Circle | O | Paladin | PHB 256 | 7 | Automated [G-S064](party-fixtures/gideon-coverage.md) |
| Remove Curse | O | Paladin | PHB 271 | 7 | Automated [G-S065](party-fixtures/gideon-coverage.md) |
| Revivify | O | Paladin | PHB 272 | 7 | Automated [G-S066](party-fixtures/gideon-coverage.md) |
| Aura of Vitality | O | Paladin | PHB 216 | 7 | Automated [G-S067](party-fixtures/gideon-coverage.md) |
| Blinding Smite | O | Paladin | PHB 219 | 7 | Automated [G-S068](party-fixtures/gideon-coverage.md) |
| Crusader's Mantle | O | Paladin | PHB 230 | 7 | Automated [G-S069](party-fixtures/gideon-coverage.md) |
| Elemental Weapon | O | Paladin | PHB 237 | 7 | Automated [G-S070](party-fixtures/gideon-coverage.md) |
| Spirit Shroud | O | Paladin | TCoE 108 | 7 | Automated [G-S071](party-fixtures/gideon-coverage.md) |
| Aura of Vitality | O | Paladin | PHB-2024 244 | 7 | Automated [G-S072](party-fixtures/gideon-coverage.md) |
| Blinding Smite | O | Paladin | PHB-2024 247 | 7 | Automated [G-S073](party-fixtures/gideon-coverage.md) |
| Remove Curse | O | Paladin | PHB-2024 312 | 7 | Automated [G-S074](party-fixtures/gideon-coverage.md) |
| Revivify | O | Paladin | PHB-2024 312 | 7 | Automated [G-S075](party-fixtures/gideon-coverage.md) |
| Magic Circle | O | Paladin | PHB-2024 293 | 7 | Automated [G-S076](party-fixtures/gideon-coverage.md) |
| Crusader's Mantle | O | Paladin | PHB-2024 259 | 7 | Automated [G-S077](party-fixtures/gideon-coverage.md) |
| Create Food and Water | O | Paladin | PHB-2024 258 | 7 | Automated [G-S078](party-fixtures/gideon-coverage.md) |
| Daylight | O | Paladin | PHB-2024 260 | 7 | Automated [G-S079](party-fixtures/gideon-coverage.md) |
| Dispel Magic | O | Paladin | PHB-2024 265 | 7 | Automated [G-S080](party-fixtures/gideon-coverage.md) |
| Elemental Weapon | O | Paladin | PHB-2024 268 | 7 | Automated [G-S081](party-fixtures/gideon-coverage.md) |

## Joan

Source: [`Joan.pdf`](../Assets/GameData/CharacterSheets/PartyReleaseSource/Joan.pdf), 7 pages; see the fixture for its SHA-256. Harengon / Cleric 3 / Wizard 6.

Snapshot: STR 8, DEX 14, CON 14, INT 17, WIS 14, CHA 8, AC 18, MaxHP 60, Speed 30 ft. (Walking).

### Features and selected options

- [ ] Additional Wizard Spells • TCoE 75 (p. 2). Automated [J-F001](party-fixtures/joan-coverage.md).
- [ ] Hit Points • PHB 113 (p. 2). Automated [J-F002](party-fixtures/joan-coverage.md).
- [ ] Proficiencies • PHB 113 (p. 2). Automated [J-F003](party-fixtures/joan-coverage.md).
- [ ] Spellcasting • PHB 114 (p. 2). Automated [J-F004](party-fixtures/joan-coverage.md).
- [ ] Arcane Recovery • PHB 115 (p. 2). Automated [J-F005](party-fixtures/joan-coverage.md).
- [ ] 1 / Long Rest • Special (p. 2). Automated [J-F006](party-fixtures/joan-coverage.md).
- [ ] Arcane Tradition • PHB 115 (p. 2). Tracked [J-F007](party-fixtures/joan-coverage.md).
- [ ] Chronurgy Magic (p. 2). Tracked [J-F008](party-fixtures/joan-coverage.md).
- [ ] Chronal Shift • EGtW 184 (p. 2). Automated [J-F009](party-fixtures/joan-coverage.md).
- [ ] 2 / Long Rest • 1 Reaction (p. 2). Automated [J-F010](party-fixtures/joan-coverage.md).
- [ ] Temporal Awareness • EGtW 184 (p. 2). Automated [J-F011](party-fixtures/joan-coverage.md).
- [ ] Cantrip Formulas • TCoE 76 (p. 2). Automated [J-F012](party-fixtures/joan-coverage.md).
- [ ] Special (p. 2). Automated [J-F013](party-fixtures/joan-coverage.md).
- [ ] Ability Score Improvement • PHB 115 (p. 2). Automated [J-F014](party-fixtures/joan-coverage.md).
- [ ] Momentary Stasis • EGtW 184 (p. 2). Automated [J-F015](party-fixtures/joan-coverage.md).
- [ ] 3 / Long Rest • 1 Action (p. 2). Automated [J-F016](party-fixtures/joan-coverage.md).
- [ ] Additional Cleric Spells • TCoE 30 (p. 2). Automated [J-F017](party-fixtures/joan-coverage.md).
- [ ] Hit Points • PHB 57 (p. 2). Automated [J-F018](party-fixtures/joan-coverage.md).
- [ ] Proficiencies • PHB 57 (p. 2). Automated [J-F019](party-fixtures/joan-coverage.md).
- [ ] Spellcasting • PHB 58 (p. 2). Automated [J-F020](party-fixtures/joan-coverage.md).
- [ ] Divine Domain • PHB 58 (p. 2). Tracked [J-F021](party-fixtures/joan-coverage.md).
- [ ] Twilight Domain (p. 2). Tracked [J-F022](party-fixtures/joan-coverage.md).
- [ ] Domain Spells • TCoE 34 (p. 2). Automated [J-F023](party-fixtures/joan-coverage.md).
- [ ] Bonus Proficiencies • TCoE 34 (p. 2). Automated [J-F024](party-fixtures/joan-coverage.md).
- [ ] Eyes of Night • TCoE 34 (p. 2). Automated [J-F025](party-fixtures/joan-coverage.md).
- [ ] 1 / Long Rest • 1 Action (p. 2). Automated [J-F026](party-fixtures/joan-coverage.md).
- [ ] Vigilant Blessing • TCoE 35 (p. 2). Automated [J-F027](party-fixtures/joan-coverage.md).
- [ ] 1 Action (p. 2). Automated [J-F028](party-fixtures/joan-coverage.md).
- [ ] Harness Divine Power • TCoE 30 (p. 3). Automated [J-F029](party-fixtures/joan-coverage.md).
- [ ] 1 / Long Rest • 1 Bonus Action (p. 3). Automated [J-F030](party-fixtures/joan-coverage.md).
- [ ] Channel Divinity • PHB 58 (p. 3). Automated [J-F031](party-fixtures/joan-coverage.md).
- [ ] 1 / Short Rest • Special (p. 3). Automated [J-F032](party-fixtures/joan-coverage.md).
- [ ] Channel Divinity: Turn Undead: 1 Action (p. 3). Automated [J-F033](party-fixtures/joan-coverage.md).
- [ ] Channel Divinity: Twilight Sanctuary • TCoE 35 (p. 3). Automated [J-F034](party-fixtures/joan-coverage.md).
- [ ] 1 Action (p. 3). Automated [J-F035](party-fixtures/joan-coverage.md).
- [ ] Ability Score Increases • MotM 12 (p. 3). Automated [J-F036](party-fixtures/joan-coverage.md).
- [ ] Increase two scores (+2 / +1) • (p. 3). Automated [J-F037](party-fixtures/joan-coverage.md).
- [ ] Languages • MotM 12 (p. 3). Tracked [J-F038](party-fixtures/joan-coverage.md).
- [ ] Creature Type • MotM 13 (p. 3). Automated [J-F039](party-fixtures/joan-coverage.md).
- [ ] Size • MotM 13 (p. 3). Automated [J-F040](party-fixtures/joan-coverage.md).
- [ ] Speed • MotM 13 (p. 3). Automated [J-F041](party-fixtures/joan-coverage.md).
- [ ] Hare-Trigger • MotM 13 (p. 3). Automated [J-F042](party-fixtures/joan-coverage.md).
- [ ] Leporine Senses • MotM 13 (p. 3). Automated [J-F043](party-fixtures/joan-coverage.md).
- [ ] Lucky Footwork • MotM 13 (p. 3). Automated [J-F044](party-fixtures/joan-coverage.md).
- [ ] 1 Reaction (p. 3). Automated [J-F045](party-fixtures/joan-coverage.md).
- [ ] Rabbit Hop • MotM 13 (p. 3). Automated [J-F046](party-fixtures/joan-coverage.md).
- [ ] 4 / Long Rest • 1 Bonus Action (p. 3). Automated [J-F047](party-fixtures/joan-coverage.md).
- [ ] Telekinetic • TCoE 81 (p. 3). Automated [J-F048](party-fixtures/joan-coverage.md).
- [ ] Intelligence • (p. 3). Automated [J-F049](party-fixtures/joan-coverage.md).
- [ ] Telekinetic: Shove: 1 Bonus Action (p. 3). Automated [J-F050](party-fixtures/joan-coverage.md).

### Attacks and equipment

- [ ] Crossbow, Light (p. 1). Automated [J-A001](party-fixtures/joan-coverage.md).
- [ ] Flame Tongue Shortsword (p. 1). Automated [J-A002](party-fixtures/joan-coverage.md).
- [ ] Staff of Power (p. 1). Automated [J-A003](party-fixtures/joan-coverage.md).
- [ ] Warhammer (p. 1). Automated [J-A004](party-fixtures/joan-coverage.md).
- [ ] Chill Touch (p. 1). Automated [J-A005](party-fixtures/joan-coverage.md).
- [ ] Fire Bolt (p. 1). Automated [J-A006](party-fixtures/joan-coverage.md).

| Item | Quantity | Page | Coverage |
| --- | --- | --- | --- |
| Staff of Power | 1 | 2 | Automated [J-I001](party-fixtures/joan-coverage.md) |
| Time Weaver Stopwatch | 1 | 2 | Deferred [J-I002](party-fixtures/joan-coverage.md) |
| Flame Tongue Shortsword | 1 | 2 | Automated [J-I003](party-fixtures/joan-coverage.md) |
| Adventurer’s Map | 1 | 2 | Automated [J-I004](party-fixtures/joan-coverage.md) |
| Scale Mail | 1 | 2 | Automated [J-I005](party-fixtures/joan-coverage.md) |
| Shield | 1 | 2 | Automated [J-I006](party-fixtures/joan-coverage.md) |
| Crossbow, Light | 1 | 2 | Automated [J-I007](party-fixtures/joan-coverage.md) |
| Warhammer | 1 | 2 | Automated [J-I008](party-fixtures/joan-coverage.md) |
| Crossbow Bolts | 20 | 2 | Automated [J-I009](party-fixtures/joan-coverage.md) |
| Ink (1 ounce bottle) | 1 | 2 | Tracked [J-I010](party-fixtures/joan-coverage.md) |
| Backpack | 1 | 2 | Automated [J-I011](party-fixtures/joan-coverage.md) |
| Clothes, Common | 1 | 2 | Tracked [J-I012](party-fixtures/joan-coverage.md) |
| Potion of Healing | 2 | 2 | Automated [J-I013](party-fixtures/joan-coverage.md) |
| Alms Box | 1 | 2 | Tracked [J-I014](party-fixtures/joan-coverage.md) |
| Small Knife | 1 | 2 | Tracked [J-I015](party-fixtures/joan-coverage.md) |
| Holy Symbol | 1 | 2 | Automated [J-I016](party-fixtures/joan-coverage.md) |
| Blanket | 1 | 2 | Automated [J-I017](party-fixtures/joan-coverage.md) |
| Candle | 10 | 2 | Automated [J-I018](party-fixtures/joan-coverage.md) |
| Crowbar | 1 | 2 | Automated [J-I019](party-fixtures/joan-coverage.md) |
| Hammer | 1 | 2 | Tracked [J-I020](party-fixtures/joan-coverage.md) |
| Holy Water (flask) | 1 | 2 | Automated [J-I021](party-fixtures/joan-coverage.md) |
| Manacles | 1 | 2 | Automated [J-I022](party-fixtures/joan-coverage.md) |
| Mirror, Steel | 1 | 2 | Automated [J-I023](party-fixtures/joan-coverage.md) |
| Oil (flask) | 1 | 2 | Automated [J-I024](party-fixtures/joan-coverage.md) |
| Rations (1 day) | 2 | 2 | Automated [J-I025](party-fixtures/joan-coverage.md) |
| Tinderbox | 1 | 2 | Automated [J-I026](party-fixtures/joan-coverage.md) |
| Time Weaver Stopwatch (attuned) | 1 | 2 | Deferred [J-I027](party-fixtures/joan-coverage.md) |
| Flame Tongue Shortsword (attuned) | 1 | 2 | Automated [J-I028](party-fixtures/joan-coverage.md) |
| Tinderbox | 1 | 4 | Automated [J-I029](party-fixtures/joan-coverage.md) |
| Torch | 3 | 4 | Automated [J-I030](party-fixtures/joan-coverage.md) |
| Waterskin | 1 | 4 | Automated [J-I031](party-fixtures/joan-coverage.md) |
| Stake (Wooden) | 9 | 4 | Automated [J-I032](party-fixtures/joan-coverage.md) |
| Block of Incense | 2 | 4 | Tracked [J-I033](party-fixtures/joan-coverage.md) |
| Censer | 1 | 4 | Tracked [J-I034](party-fixtures/joan-coverage.md) |
| Vestments | 1 | 4 | Tracked [J-I035](party-fixtures/joan-coverage.md) |
| Holy Symbol | 1 | 4 | Automated [J-I036](party-fixtures/joan-coverage.md) |

### Spell coverage

Each row remains open for C-05/C-06 and V-03/V-04. Preserve casting-source distinctions even when names repeat.

| Spell | Marker | Source | Reference | Page | Acceptance |
| --- | --- | --- | --- | --- | --- |
| Guidance | O | Cleric | PHB 248 | 6 | Automated [J-S001](party-fixtures/joan-coverage.md) |
| Word of Radiance | O | Cleric | XGtE 171 | 6 | Automated [J-S002](party-fixtures/joan-coverage.md) |
| Spare the Dying | O | Cleric | PHB 277 | 6 | Automated [J-S003](party-fixtures/joan-coverage.md) |
| Shape Water | O | Wizard | EE 164 | 6 | Automated [J-S004](party-fixtures/joan-coverage.md) |
| Fire Bolt | O | Wizard | PHB 242 | 6 | Automated [J-S005](party-fixtures/joan-coverage.md) |
| Message | O | Wizard | PHB 259 | 6 | Automated [J-S006](party-fixtures/joan-coverage.md) |
| Chill Touch | O | Wizard | PHB 221 | 6 | Automated [J-S007](party-fixtures/joan-coverage.md) |
| Mage Hand | O | Telekinetic | PHB 256 | 6 | Automated [J-S008](party-fixtures/joan-coverage.md) |
| Guiding Bolt | O | Cleric | PHB 248 | 6 | Automated [J-S009](party-fixtures/joan-coverage.md) |
| Cure Wounds | O | Cleric | PHB 230 | 6 | Automated [J-S010](party-fixtures/joan-coverage.md) |
| Healing Word | O | Cleric | PHB 250 | 6 | Automated [J-S011](party-fixtures/joan-coverage.md) |
| Sleep | P | Cleric (Always Prepared) | PHB 276 | 6 | Automated [J-S012](party-fixtures/joan-coverage.md) |
| Faerie Fire | P | Cleric (Always Prepared) | PHB 239 | 6 | Automated [J-S013](party-fixtures/joan-coverage.md) |
| Bane | O | Cleric | PHB 216 | 6 | Automated [J-S014](party-fixtures/joan-coverage.md) |
| Bless | O | Cleric | PHB 219 | 6 | Automated [J-S015](party-fixtures/joan-coverage.md) |
| Command | O | Cleric | PHB 223 | 6 | Automated [J-S016](party-fixtures/joan-coverage.md) |
| Create or Destroy Water | O | Cleric | PHB 229 | 6 | Automated [J-S017](party-fixtures/joan-coverage.md) |
| Detect Evil and Good | O | Cleric | PHB 231 | 6 | Automated [J-S018](party-fixtures/joan-coverage.md) |
| Detect Magic [R] | O | Cleric | PHB 231 | 6 | Automated [J-S019](party-fixtures/joan-coverage.md) |
| Detect Poison and Disease [R] | O | Cleric | PHB 231 | 6 | Automated [J-S020](party-fixtures/joan-coverage.md) |
| Inflict Wounds | O | Cleric | PHB 253 | 6 | Automated [J-S021](party-fixtures/joan-coverage.md) |
| Protection from Evil and Good | O | Cleric | PHB 270 | 6 | Automated [J-S022](party-fixtures/joan-coverage.md) |
| Purify Food and Drink [R] | O | Cleric | PHB 270 | 6 | Automated [J-S023](party-fixtures/joan-coverage.md) |
| Sanctuary | O | Cleric | PHB 272 | 6 | Automated [J-S024](party-fixtures/joan-coverage.md) |
| Shield of Faith | O | Cleric | PHB 275 | 6 | Automated [J-S025](party-fixtures/joan-coverage.md) |
| Ceremony [R] | O | Cleric | XGtE 151 | 6 | Automated [J-S026](party-fixtures/joan-coverage.md) |
| Bane | O | Cleric | PHB-2024 245 | 6 | Automated [J-S027](party-fixtures/joan-coverage.md) |
| Protection from Evil and Good | O | Cleric | PHB-2024 309 | 6 | Automated [J-S028](party-fixtures/joan-coverage.md) |
| Purify Food and Drink [R] | O | Cleric | PHB-2024 310 | 6 | Automated [J-S029](party-fixtures/joan-coverage.md) |
| Bless | O | Cleric | PHB-2024 247 | 6 | Automated [J-S030](party-fixtures/joan-coverage.md) |
| Command | O | Cleric | PHB-2024 251 | 6 | Automated [J-S031](party-fixtures/joan-coverage.md) |
| Sanctuary | O | Cleric | PHB-2024 313 | 6 | Automated [J-S032](party-fixtures/joan-coverage.md) |
| Shield of Faith | O | Cleric | PHB-2024 316 | 6 | Automated [J-S033](party-fixtures/joan-coverage.md) |
| Create or Destroy Water | O | Cleric | PHB-2024 258 | 6 | Automated [J-S034](party-fixtures/joan-coverage.md) |
| Cure Wounds | O | Cleric | PHB-2024 259 | 6 | Automated [J-S035](party-fixtures/joan-coverage.md) |
| Detect Evil and Good | O | Cleric | PHB-2024 261 | 6 | Automated [J-S036](party-fixtures/joan-coverage.md) |
| Detect Poison and Disease [R] | O | Cleric | PHB-2024 262 | 6 | Automated [J-S037](party-fixtures/joan-coverage.md) |
| Detect Magic [R] | O | Cleric | PHB-2024 262 | 6 | Automated [J-S038](party-fixtures/joan-coverage.md) |
| Guiding Bolt | O | Cleric | PHB-2024 282 | 6 | Automated [J-S039](party-fixtures/joan-coverage.md) |
| Healing Word | O | Cleric | PHB-2024 284 | 6 | Automated [J-S040](party-fixtures/joan-coverage.md) |
| Inflict Wounds | O | Cleric | PHB-2024 288 | 6 | Automated [J-S041](party-fixtures/joan-coverage.md) |
| Magic Missile | O | Wizard | PHB 257 | 6 | Automated [J-S042](party-fixtures/joan-coverage.md) |
| Shield | O | Wizard | PHB 275 | 6 | Automated [J-S043](party-fixtures/joan-coverage.md) |
| Gift of Alacrity | O | Wizard | EGtW 186 | 6 | Automated [J-S044](party-fixtures/joan-coverage.md) |
| Detect Magic [R] | O | Wizard | PHB 231 | 6 | Automated [J-S045](party-fixtures/joan-coverage.md) |
| Find Familiar [R] | O | Wizard | PHB 240 | 6 | Automated [J-S046](party-fixtures/joan-coverage.md) |
| Find Traps | O | Cleric | PHB 241 | 7 | Automated [J-S047](party-fixtures/joan-coverage.md) |
| Prayer of Healing | O | Cleric | PHB 267 | 7 | Automated [J-S048](party-fixtures/joan-coverage.md) |
| See Invisibility | P | Cleric (Always Prepared) | PHB 274 | 7 | Automated [J-S049](party-fixtures/joan-coverage.md) |
| Moonbeam | P | Cleric (Always Prepared) | PHB 261 | 7 | Automated [J-S050](party-fixtures/joan-coverage.md) |
| Aid | O | Cleric | PHB 211 | 7 | Automated [J-S051](party-fixtures/joan-coverage.md) |
| Augury [R] | O | Cleric | PHB 215 | 7 | Automated [J-S052](party-fixtures/joan-coverage.md) |
| Blindness/Deafness | O | Cleric | PHB 219 | 7 | Automated [J-S053](party-fixtures/joan-coverage.md) |
| Calm Emotions | O | Cleric | PHB 221 | 7 | Automated [J-S054](party-fixtures/joan-coverage.md) |
| Continual Flame | O | Cleric | PHB 227 | 7 | Automated [J-S055](party-fixtures/joan-coverage.md) |
| Enhance Ability | O | Cleric | PHB 237 | 7 | Automated [J-S056](party-fixtures/joan-coverage.md) |
| Gentle Repose [R] | O | Cleric | PHB 245 | 7 | Automated [J-S057](party-fixtures/joan-coverage.md) |
| Hold Person | O | Cleric | PHB 251 | 7 | Automated [J-S058](party-fixtures/joan-coverage.md) |
| Lesser Restoration | O | Cleric | PHB 255 | 7 | Automated [J-S059](party-fixtures/joan-coverage.md) |
| Locate Object | O | Cleric | PHB 256 | 7 | Automated [J-S060](party-fixtures/joan-coverage.md) |
| Protection from Poison | O | Cleric | PHB 270 | 7 | Automated [J-S061](party-fixtures/joan-coverage.md) |
| Silence [R] | O | Cleric | PHB 275 | 7 | Automated [J-S062](party-fixtures/joan-coverage.md) |
| Spiritual Weapon | O | Cleric | PHB 278 | 7 | Automated [J-S063](party-fixtures/joan-coverage.md) |
| Warding Bond | O | Cleric | PHB 287 | 7 | Automated [J-S064](party-fixtures/joan-coverage.md) |
| Zone of Truth | O | Cleric | PHB 289 | 7 | Automated [J-S065](party-fixtures/joan-coverage.md) |
| Borrowed Knowledge | O | Cleric | SACoC 37 | 7 | Automated [J-S066](party-fixtures/joan-coverage.md) |
| Aid | O | Cleric | PHB-2024 239 | 7 | Automated [J-S067](party-fixtures/joan-coverage.md) |
| Augury [R] | O | Cleric | PHB-2024 244 | 7 | Automated [J-S068](party-fixtures/joan-coverage.md) |
| Find Traps | O | Cleric | PHB-2024 273 | 7 | Automated [J-S069](party-fixtures/joan-coverage.md) |
| Prayer of Healing | O | Cleric | PHB-2024 307 | 7 | Automated [J-S070](party-fixtures/joan-coverage.md) |
| Protection from Poison | O | Cleric | PHB-2024 310 | 7 | Automated [J-S071](party-fixtures/joan-coverage.md) |
| Blindness/Deafness | O | Cleric | PHB-2024 248 | 7 | Automated [J-S072](party-fixtures/joan-coverage.md) |
| Gentle Repose [R] | O | Cleric | PHB-2024 278 | 7 | Automated [J-S073](party-fixtures/joan-coverage.md) |
| Calm Emotions | O | Cleric | PHB-2024 249 | 7 | Automated [J-S074](party-fixtures/joan-coverage.md) |
| Locate Object | O | Cleric | PHB-2024 293 | 7 | Automated [J-S075](party-fixtures/joan-coverage.md) |
| Lesser Restoration | O | Cleric | PHB-2024 291 | 7 | Automated [J-S076](party-fixtures/joan-coverage.md) |
| Silence [R] | O | Cleric | PHB-2024 316 | 7 | Automated [J-S077](party-fixtures/joan-coverage.md) |
| Continual Flame | O | Cleric | PHB-2024 256 | 7 | Automated [J-S078](party-fixtures/joan-coverage.md) |
| Spiritual Weapon | O | Cleric | PHB-2024 318 | 7 | Automated [J-S079](party-fixtures/joan-coverage.md) |
| Hold Person | O | Cleric | PHB-2024 286 | 7 | Automated [J-S080](party-fixtures/joan-coverage.md) |
| Enhance Ability | O | Cleric | PHB-2024 268 | 7 | Automated [J-S081](party-fixtures/joan-coverage.md) |
| Warding Bond | O | Cleric | PHB-2024 340 | 7 | Automated [J-S082](party-fixtures/joan-coverage.md) |
| Zone of Truth | O | Cleric | PHB-2024 343 | 7 | Automated [J-S083](party-fixtures/joan-coverage.md) |
| Searing Orb | O | Cleric | DDBD | 7 | Tracked [J-S084](party-fixtures/joan-coverage.md) |
| Web | O | Wizard | PHB 287 | 7 | Automated [J-S085](party-fixtures/joan-coverage.md) |
| Misty Step | O | Wizard | PHB 260 | 7 | Automated [J-S086](party-fixtures/joan-coverage.md) |
| Dragon's Breath | O | Wizard | XGtE 154 | 7 | Automated [J-S087](party-fixtures/joan-coverage.md) |
| Fireball | O | Wizard | PHB 241 | 7 | Automated [J-S088](party-fixtures/joan-coverage.md) |
| Leomund's Tiny Hut [R] | O | Wizard | PHB 255 | 7 | Automated [J-S089](party-fixtures/joan-coverage.md) |
| Lightning Bolt | O | Wizard | PHB 255 | 7 | Automated [J-S090](party-fixtures/joan-coverage.md) |

## Rowan

Source: [`Rowan.pdf`](../Assets/GameData/CharacterSheets/PartyReleaseSource/Rowan.pdf), 7 pages; see the fixture for its SHA-256. Firbolg / Artificer 9.

Snapshot: STR 15, DEX 18, CON 16, INT 19, WIS 12, CHA 12, AC 18, MaxHP 75, Speed 30 ft. (Walking), 60 ft. (Swimming).

### Features and selected options

- [ ] Core Artificer Traits • EFotA 7 (p. 2). Automated [R-F001](party-fixtures/rowan-coverage.md).
- [ ] Spellcasting • EFotA 7 (p. 2). Automated [R-F002](party-fixtures/rowan-coverage.md).
- [ ] Tinker’s Magic • EFotA 8 (p. 2). Automated [R-F003](party-fixtures/rowan-coverage.md).
- [ ] 4 / Long Rest • 1 Action (p. 2). Automated [R-F004](party-fixtures/rowan-coverage.md).
- [ ] Replicate Magic Item • EFotA 8 (p. 2). Automated [R-F005](party-fixtures/rowan-coverage.md).
- [ ] Magic Item Plans • EFotA (p. 2). Automated [R-F006](party-fixtures/rowan-coverage.md).
- [ ] Boots of Elvenkind • DMG-2024 (p. 2). Automated [R-F007](party-fixtures/rowan-coverage.md).
- [ ] Cloak of the Manta Ray • DMG-2024 (p. 2). Automated [R-F008](party-fixtures/rowan-coverage.md).
- [ ] Goggles of Night • DMG-2024 (p. 2). Automated [R-F009](party-fixtures/rowan-coverage.md).
- [ ] Returning Trident • EFotA (p. 2). Automated [R-F010](party-fixtures/rowan-coverage.md).
- [ ] Spell-Refueling Ring • EFotA (p. 2). Automated [R-F011](party-fixtures/rowan-coverage.md).
- [ ] Artificer Subclass • EFotA 10 (p. 2). Tracked [R-F012](party-fixtures/rowan-coverage.md).
- [ ] Cartographer (p. 2). Tracked [R-F013](party-fixtures/rowan-coverage.md).
- [ ] Tools of the Trade • EFotA 20 (p. 2). Automated [R-F014](party-fixtures/rowan-coverage.md).
- [ ] Cartographer Spells • EFotA 20 (p. 2). Automated [R-F015](party-fixtures/rowan-coverage.md).
- [ ] Adventurer's Atlas • EFotA 20 (p. 2). Automated [R-F016](party-fixtures/rowan-coverage.md).
- [ ] Awareness: Special (p. 2). Automated [R-F017](party-fixtures/rowan-coverage.md).
- [ ] Create Magical Maps: 5 / Long Rest • Special (p. 2). Automated [R-F018](party-fixtures/rowan-coverage.md).
- [ ] Mapping Magic • EFotA 21 (p. 2). Automated [R-F019](party-fixtures/rowan-coverage.md).
- [ ] Portal Jump: Special (p. 3). Automated [R-F020](party-fixtures/rowan-coverage.md).
- [ ] Ability Score Improvement • EFotA 10 (p. 3). Automated [R-F021](party-fixtures/rowan-coverage.md).
- [ ] Guided Precision • EFotA 21 (p. 3). Automated [R-F022](party-fixtures/rowan-coverage.md).
- [ ] Magic Item Tinker • EFotA 10 (p. 3). Automated [R-F023](party-fixtures/rowan-coverage.md).
- [ ] Charge Magic Item: 1 Bonus Action (p. 3). Automated [R-F024](party-fixtures/rowan-coverage.md).
- [ ] Drain Magic Item: 1 / Long Rest • 1 Bonus Action (p. 3). Automated [R-F025](party-fixtures/rowan-coverage.md).
- [ ] Transmute Magic Item: 1 / Long Rest • 1 Action (p. 3). Automated [R-F026](party-fixtures/rowan-coverage.md).
- [ ] Flash of Genius • EFotA 10 (p. 3). Automated [R-F027](party-fixtures/rowan-coverage.md).
- [ ] 4 / Long Rest • 1 Reaction (p. 3). Automated [R-F028](party-fixtures/rowan-coverage.md).
- [ ] 8: Ability Score Improvement • EFotA 10 (p. 3). Automated [R-F029](party-fixtures/rowan-coverage.md).
- [ ] Ingenious Movement • EFotA 21 (p. 3). Automated [R-F030](party-fixtures/rowan-coverage.md).
- [ ] Special (p. 3). Automated [R-F031](party-fixtures/rowan-coverage.md).
- [ ] Ability Score Increases • MotM 5 (p. 3). Automated [R-F032](party-fixtures/rowan-coverage.md).
- [ ] Increase three scores (+1 / +1 / +1) • (p. 3). Automated [R-F033](party-fixtures/rowan-coverage.md).
- [ ] Languages • MotM 5 (p. 3). Tracked [R-F034](party-fixtures/rowan-coverage.md).
- [ ] Creature Type • MotM 15 (p. 3). Automated [R-F035](party-fixtures/rowan-coverage.md).
- [ ] Size • MotM 15 (p. 3). Automated [R-F036](party-fixtures/rowan-coverage.md).
- [ ] Speed • MotM 15 (p. 3). Automated [R-F037](party-fixtures/rowan-coverage.md).
- [ ] Firbolg Magic • MotM 15 (p. 3). Automated [R-F038](party-fixtures/rowan-coverage.md).
- [ ] Intelligence • (p. 3). Automated [R-F039](party-fixtures/rowan-coverage.md).
- [ ] Hidden Step • MotM 15 (p. 3). Automated [R-F040](party-fixtures/rowan-coverage.md).
- [ ] 4 / Long Rest • 1 Bonus Action (p. 3). Automated [R-F041](party-fixtures/rowan-coverage.md).
- [ ] Powerful Build • MotM 15 (p. 3). Automated [R-F042](party-fixtures/rowan-coverage.md).
- [ ] Speech of Beast and Leaf • MotM 15 (p. 3). Automated [R-F043](party-fixtures/rowan-coverage.md).
- [ ] Special (p. 4). Automated [R-F044](party-fixtures/rowan-coverage.md).
- [ ] War Caster • PHB-2024 209 (p. 4). Automated [R-F045](party-fixtures/rowan-coverage.md).
- [ ] Reactive Spell: 1 Reaction (p. 4). Automated [R-F046](party-fixtures/rowan-coverage.md).
- [ ] Martial Weapon Training • PHB-2024 205 (p. 4). Unresolved [R-F047](party-fixtures/rowan-coverage.md).
- [ ] All Purpose Tool Cantrip • (p. 4). Automated [R-F048](party-fixtures/rowan-coverage.md).

### Attacks and equipment

- [ ] Returning Trident (p. 1). Automated [R-A001](party-fixtures/rowan-coverage.md).
- [ ] Ray of Frost (p. 1). Automated [R-A002](party-fixtures/rowan-coverage.md).
- [ ] Unarmed Strike (p. 1). Automated [R-A003](party-fixtures/rowan-coverage.md).

| Item | Quantity | Page | Coverage |
| --- | --- | --- | --- |
| Boots of Elvenkind | 1 | 2 | Automated [R-I001](party-fixtures/rowan-coverage.md) |
| Ring of Spell Storing | 1 | 2 | Automated [R-I002](party-fixtures/rowan-coverage.md) |
| All-Purpose Tool, +1 | 1 | 2 | Automated [R-I003](party-fixtures/rowan-coverage.md) |
| Cloak of the Manta Ray | 1 | 2 | Automated [R-I004](party-fixtures/rowan-coverage.md) |
| Returning Trident | 1 | 2 | Automated [R-I005](party-fixtures/rowan-coverage.md) |
| Adventurer’s Map | 1 | 2 | Automated [R-I006](party-fixtures/rowan-coverage.md) |
| Shield | 1 | 2 | Automated [R-I007](party-fixtures/rowan-coverage.md) |
| Leather | 1 | 2 | Automated [R-I008](party-fixtures/rowan-coverage.md) |
| Breastplate | 1 | 2 | Automated [R-I009](party-fixtures/rowan-coverage.md) |
| Dagger | 1 | 2 | Automated [R-I010](party-fixtures/rowan-coverage.md) |
| Backpack | 1 | 2 | Automated [R-I011](party-fixtures/rowan-coverage.md) |
| Thieves' Tools | 1 | 2 | Automated [R-I012](party-fixtures/rowan-coverage.md) |
| Rope | 1 | 2 | Automated [R-I013](party-fixtures/rowan-coverage.md) |
| Navigator's Tools | 1 | 2 | Automated [R-I014](party-fixtures/rowan-coverage.md) |
| Traveler's Clothes | 1 | 2 | Tracked [R-I015](party-fixtures/rowan-coverage.md) |
| Crowbar | 1 | 2 | Automated [R-I016](party-fixtures/rowan-coverage.md) |
| Hammer | 1 | 2 | Tracked [R-I017](party-fixtures/rowan-coverage.md) |
| Piton | 10 | 2 | Tracked [R-I018](party-fixtures/rowan-coverage.md) |
| Rations (1 day) | 10 | 2 | Automated [R-I019](party-fixtures/rowan-coverage.md) |
| Rope, Hempen (50 feet) | 1 | 2 | Automated [R-I020](party-fixtures/rowan-coverage.md) |
| Tinderbox | 1 | 2 | Automated [R-I021](party-fixtures/rowan-coverage.md) |
| Waterskin | 1 | 2 | Automated [R-I022](party-fixtures/rowan-coverage.md) |
| Ring of Spell Storing (attuned) | 1 | 2 | Automated [R-I023](party-fixtures/rowan-coverage.md) |
| All-Purpose Tool, +1 (attuned) | 1 | 2 | Automated [R-I024](party-fixtures/rowan-coverage.md) |
| Cloak of the Manta Ray (attuned) | 1 | 2 | Automated [R-I025](party-fixtures/rowan-coverage.md) |

### Spell coverage

Each row remains open for C-05/C-06 and V-03/V-04. Preserve casting-source distinctions even when names repeat.

| Spell | Marker | Source | Reference | Page | Acceptance |
| --- | --- | --- | --- | --- | --- |
| Ray of Frost | O | Artificer | PHB-2024 311 | 6 | Automated [R-S001](party-fixtures/rowan-coverage.md) |
| True Strike | O | Artificer | PHB-2024 336 | 6 | Automated [R-S002](party-fixtures/rowan-coverage.md) |
| Light | O | All Purpose Tool Cantrip | PHB-2024 292 | 6 | Automated [R-S003](party-fixtures/rowan-coverage.md) |
| Mending | P | Tinker’s Magic (Always Prepared) | PHB-2024 297 | 6 | Automated [R-S004](party-fixtures/rowan-coverage.md) |
| Feather Fall | O | Artificer | PHB-2024 271 | 6 | Automated [R-S005](party-fixtures/rowan-coverage.md) |
| Sanctuary | O | Artificer | PHB-2024 313 | 6 | Automated [R-S006](party-fixtures/rowan-coverage.md) |
| Absorb Elements | O | Artificer | EE 150 | 6 | Automated [R-S007](party-fixtures/rowan-coverage.md) |
| Catapult | O | Artificer | EE 150 | 6 | Automated [R-S008](party-fixtures/rowan-coverage.md) |
| Snare | O | Artificer | XGtE 165 | 6 | Automated [R-S009](party-fixtures/rowan-coverage.md) |
| Tasha's Caustic Brew | O | Artificer | TCoE 115 | 6 | Automated [R-S010](party-fixtures/rowan-coverage.md) |
| Faerie Fire | O | Artificer | PHB-2024 271 | 6 | Automated [R-S011](party-fixtures/rowan-coverage.md) |
| False Life | O | Artificer | PHB-2024 271 | 6 | Automated [R-S012](party-fixtures/rowan-coverage.md) |
| Purify Food and Drink [R] | O | Artificer | PHB-2024 310 | 6 | Automated [R-S013](party-fixtures/rowan-coverage.md) |
| Grease | O | Artificer | PHB-2024 280 | 6 | Automated [R-S014](party-fixtures/rowan-coverage.md) |
| Jump | O | Artificer | PHB-2024 290 | 6 | Automated [R-S015](party-fixtures/rowan-coverage.md) |
| Longstrider | O | Artificer | PHB-2024 293 | 6 | Automated [R-S016](party-fixtures/rowan-coverage.md) |
| Cure Wounds | O | Artificer | PHB-2024 259 | 6 | Automated [R-S017](party-fixtures/rowan-coverage.md) |
| Detect Magic [R] | O | Artificer | PHB-2024 262 | 6 | Automated [R-S018](party-fixtures/rowan-coverage.md) |
| Disguise Self | O | Artificer | PHB-2024 262 | 6 | Automated [R-S019](party-fixtures/rowan-coverage.md) |
| Identify [R] | O | Artificer | PHB-2024 287 | 6 | Automated [R-S020](party-fixtures/rowan-coverage.md) |
| Expeditious Retreat | O | Artificer | PHB-2024 270 | 6 | Automated [R-S021](party-fixtures/rowan-coverage.md) |
| Alarm [R] | O | Artificer | PHB-2024 239 | 6 | Automated [R-S022](party-fixtures/rowan-coverage.md) |
| Quick Clothier | O | Artificer | DDBD | 6 | Tracked [R-S023](party-fixtures/rowan-coverage.md) |
| Detect Magic | O | Firbolg Magic | PHB 231 | 6 | Automated [R-S024](party-fixtures/rowan-coverage.md) |
| Detect Magic | P | Firbolg Magic (Always Prepared) | PHB 231 | 6 | Automated [R-S025](party-fixtures/rowan-coverage.md) |
| Disguise Self | O | Firbolg Magic | PHB 233 | 6 | Automated [R-S026](party-fixtures/rowan-coverage.md) |
| Disguise Self | P | Firbolg Magic (Always Prepared) | PHB 233 | 6 | Automated [R-S027](party-fixtures/rowan-coverage.md) |
| Faerie Fire | P | Cartographer Spells (Always Prepared) | PHB-2024 271 | 6 | Automated [R-S028](party-fixtures/rowan-coverage.md) |
| Guiding Bolt | P | Cartographer Spells (Always Prepared) | PHB-2024 282 | 6 | Automated [R-S029](party-fixtures/rowan-coverage.md) |
| Healing Word | P | Cartographer Spells (Always Prepared) | PHB-2024 284 | 6 | Automated [R-S030](party-fixtures/rowan-coverage.md) |
| Faerie Fire | P | Mapping Magic (Always Prepared) | PHB-2024 271 | 6 | Automated [R-S031](party-fixtures/rowan-coverage.md) |
| Blur | O | Artificer | PHB-2024 248 | 6 | Automated [R-S032](party-fixtures/rowan-coverage.md) |
| Invisibility | O | Artificer | PHB-2024 289 | 6 | Automated [R-S033](party-fixtures/rowan-coverage.md) |
| Tortoise Shell | O | Artificer | DDBD | 6 | Tracked [R-S034](party-fixtures/rowan-coverage.md) |
| Pyrotechnics | O | Artificer | EE 163 | 6 | Automated [R-S035](party-fixtures/rowan-coverage.md) |
| Skywrite [R] | O | Artificer | EE 165 | 6 | Automated [R-S036](party-fixtures/rowan-coverage.md) |
| Kinetic Jaunt | O | Artificer | SACoC 37 | 6 | Automated [R-S037](party-fixtures/rowan-coverage.md) |
| Vortex Warp | O | Artificer | SACoC 38 | 6 | Automated [R-S038](party-fixtures/rowan-coverage.md) |
| Air Bubble | O | Artificer | SAiS 22 | 6 | Automated [R-S039](party-fixtures/rowan-coverage.md) |
| Arcane Vigor | O | Artificer | PHB-2024 242 | 6 | Tracked [R-S040](party-fixtures/rowan-coverage.md) |
| Aid | O | Artificer | PHB-2024 239 | 6 | Automated [R-S041](party-fixtures/rowan-coverage.md) |
| Alter Self | O | Artificer | PHB-2024 239 | 6 | Automated [R-S042](party-fixtures/rowan-coverage.md) |
| Arcane Lock | O | Artificer | PHB-2024 242 | 6 | Automated [R-S043](party-fixtures/rowan-coverage.md) |
| Protection from Poison | O | Artificer | PHB-2024 310 | 6 | Automated [R-S044](party-fixtures/rowan-coverage.md) |
| Rope Trick | O | Artificer | PHB-2024 312 | 6 | Automated [R-S045](party-fixtures/rowan-coverage.md) |
| Levitate | O | Artificer | PHB-2024 291 | 7 | Automated [R-S046](party-fixtures/rowan-coverage.md) |
| See Invisibility | O | Artificer | PHB-2024 314 | 7 | Automated [R-S047](party-fixtures/rowan-coverage.md) |
| Lesser Restoration | O | Artificer | PHB-2024 291 | 7 | Automated [R-S048](party-fixtures/rowan-coverage.md) |
| Magic Mouth [R] | O | Artificer | PHB-2024 295 | 7 | Automated [R-S049](party-fixtures/rowan-coverage.md) |
| Magic Weapon | O | Artificer | PHB-2024 295 | 7 | Automated [R-S050](party-fixtures/rowan-coverage.md) |
| Continual Flame | O | Artificer | PHB-2024 256 | 7 | Automated [R-S051](party-fixtures/rowan-coverage.md) |
| Spider Climb | O | Artificer | PHB-2024 318 | 7 | Automated [R-S052](party-fixtures/rowan-coverage.md) |
| Darkvision | O | Artificer | PHB-2024 260 | 7 | Automated [R-S053](party-fixtures/rowan-coverage.md) |
| Heat Metal | O | Artificer | PHB-2024 284 | 7 | Automated [R-S054](party-fixtures/rowan-coverage.md) |
| Dragon's Breath | O | Artificer | PHB-2024 266 | 7 | Automated [R-S055](party-fixtures/rowan-coverage.md) |
| Enhance Ability | O | Artificer | PHB-2024 268 | 7 | Automated [R-S056](party-fixtures/rowan-coverage.md) |
| Enlarge/Reduce | O | Artificer | PHB-2024 268 | 7 | Automated [R-S057](party-fixtures/rowan-coverage.md) |
| Web | O | Artificer | PHB-2024 340 | 7 | Automated [R-S058](party-fixtures/rowan-coverage.md) |
| Homunculus Servant [R] | O | Artificer | EFotA 21 | 7 | Tracked [R-S059](party-fixtures/rowan-coverage.md) |
| Conjure Tools | O | Artificer | DDBD | 7 | Tracked [R-S060](party-fixtures/rowan-coverage.md) |
| Locate Object | P | Cartographer Spells (Always Prepared) | PHB-2024 293 | 7 | Automated [R-S061](party-fixtures/rowan-coverage.md) |
| Mind Spike | P | Cartographer Spells (Always Prepared) | PHB-2024 298 | 7 | Automated [R-S062](party-fixtures/rowan-coverage.md) |
| Water Breathing [R] | O | Artificer | PHB-2024 340 | 7 | Automated [R-S063](party-fixtures/rowan-coverage.md) |
| Dispel Magic | O | Artificer | PHB-2024 265 | 7 | Automated [R-S064](party-fixtures/rowan-coverage.md) |
| Blink | O | Artificer | PHB-2024 248 | 7 | Automated [R-S065](party-fixtures/rowan-coverage.md) |
| Tiny Servant | O | Artificer | XGtE 168 | 7 | Automated [R-S066](party-fixtures/rowan-coverage.md) |
| Flame Arrows | O | Artificer | EE 156 | 7 | Automated [R-S067](party-fixtures/rowan-coverage.md) |
| Catnap | O | Artificer | XGtE 151 | 7 | Automated [R-S068](party-fixtures/rowan-coverage.md) |
| Intellect Fortress | O | Artificer | TCoE 107 | 7 | Automated [R-S069](party-fixtures/rowan-coverage.md) |
| Ashardalon's Stride | O | Artificer | FToD 19 | 7 | Automated [R-S070](party-fixtures/rowan-coverage.md) |
| Protection from Energy | O | Artificer | PHB-2024 309 | 7 | Automated [R-S071](party-fixtures/rowan-coverage.md) |
| Fly | O | Artificer | PHB-2024 276 | 7 | Automated [R-S072](party-fixtures/rowan-coverage.md) |
| Glyph of Warding | O | Artificer | PHB-2024 279 | 7 | Automated [R-S073](party-fixtures/rowan-coverage.md) |
| Revivify | O | Artificer | PHB-2024 312 | 7 | Automated [R-S074](party-fixtures/rowan-coverage.md) |
| Create Food and Water | O | Artificer | PHB-2024 258 | 7 | Automated [R-S075](party-fixtures/rowan-coverage.md) |
| Haste | O | Artificer | PHB-2024 284 | 7 | Automated [R-S076](party-fixtures/rowan-coverage.md) |
| Elemental Weapon | O | Artificer | PHB-2024 268 | 7 | Automated [R-S077](party-fixtures/rowan-coverage.md) |
| Water Walk [R] | O | Artificer | PHB-2024 340 | 7 | Automated [R-S078](party-fixtures/rowan-coverage.md) |
| Call Lightning | P | Cartographer Spells (Always Prepared) | PHB-2024 248 | 7 | Automated [R-S079](party-fixtures/rowan-coverage.md) |
| Clairvoyance | P | Cartographer Spells (Always Prepared) | PHB-2024 250 | 7 | Automated [R-S080](party-fixtures/rowan-coverage.md) |

## Sergio

Source: [`Sergio.pdf`](../Assets/GameData/CharacterSheets/PartyReleaseSource/Sergio.pdf), 6 pages; see the fixture for its SHA-256. Orc / Fighter 9.

Snapshot: STR 20, DEX 16, CON 16, INT 11, WIS 15, CHA 12, AC 17, MaxHP 85, Speed 30 ft. (Walking).

### Features and selected options

- [ ] Fighting Style Options • TCoE 41 (p. 2). Automated [S-F001](party-fixtures/sergio-coverage.md).
- [ ] Hit Points • PHB 71 (p. 2). Automated [S-F002](party-fixtures/sergio-coverage.md).
- [ ] Proficiencies • PHB 71 (p. 2). Automated [S-F003](party-fixtures/sergio-coverage.md).
- [ ] Fighting Style • PHB 72 (p. 2). Automated [S-F004](party-fixtures/sergio-coverage.md).
- [ ] Great Weapon Fighting • PHB (p. 2). Automated [S-F005](party-fixtures/sergio-coverage.md).
- [ ] Second Wind • PHB 72 (p. 2). Automated [S-F006](party-fixtures/sergio-coverage.md).
- [ ] 1 / Short Rest • 1 Bonus Action (p. 2). Automated [S-F007](party-fixtures/sergio-coverage.md).
- [ ] Action Surge • PHB 72 (p. 2). Automated [S-F008](party-fixtures/sergio-coverage.md).
- [ ] 1 / Short Rest • Special (p. 2). Automated [S-F009](party-fixtures/sergio-coverage.md).
- [ ] Martial Archetype • PHB 72 (p. 2). Tracked [S-F010](party-fixtures/sergio-coverage.md).
- [ ] Battle Master (p. 2). Tracked [S-F011](party-fixtures/sergio-coverage.md).
- [ ] Combat Superiority • PHB 73 (p. 2). Automated [S-F012](party-fixtures/sergio-coverage.md).
- [ ] Superiority Dice: 5 / Short Rest • 1 Action (p. 2). Automated [S-F013](party-fixtures/sergio-coverage.md).
- [ ] Student of War • PHB 73 (p. 2). Automated [S-F014](party-fixtures/sergio-coverage.md).
- [ ] Maneuvers • PHB 74 (p. 2). Automated [S-F015](party-fixtures/sergio-coverage.md).
- [ ] Disarming Attack • PHB (p. 2). Automated [S-F016](party-fixtures/sergio-coverage.md).
- [ ] Maneuvers: Disarming Attack: Special (p. 2). Automated [S-F017](party-fixtures/sergio-coverage.md).
- [ ] Parry • PHB (p. 2). Automated [S-F018](party-fixtures/sergio-coverage.md).
- [ ] Maneuvers: Parry: 1 Reaction (p. 2). Automated [S-F019](party-fixtures/sergio-coverage.md).
- [ ] Precision Attack • PHB (p. 2). Automated [S-F020](party-fixtures/sergio-coverage.md).
- [ ] Maneuvers: Precision Attack: Special (p. 2). Automated [S-F021](party-fixtures/sergio-coverage.md).
- [ ] Riposte • PHB (p. 2). Automated [S-F022](party-fixtures/sergio-coverage.md).
- [ ] Maneuvers: Riposte: 1 Reaction (p. 2). Automated [S-F023](party-fixtures/sergio-coverage.md).
- [ ] Trip Attack • PHB (p. 2). Automated [S-F024](party-fixtures/sergio-coverage.md).
- [ ] Maneuvers: Trip Attack: Special (p. 2). Automated [S-F025](party-fixtures/sergio-coverage.md).
- [ ] Martial Versatility • TCoE 42 (p. 2). Tracked [S-F026](party-fixtures/sergio-coverage.md).
- [ ] Ability Score Improvement • PHB 72 (p. 2). Automated [S-F027](party-fixtures/sergio-coverage.md).
- [ ] Extra Attack • PHB 72 (p. 2). Automated [S-F028](party-fixtures/sergio-coverage.md).
- [ ] Special (p. 2). Automated [S-F029](party-fixtures/sergio-coverage.md).
- [ ] Know Your Enemy • PHB 73 (p. 2). Tracked [S-F030](party-fixtures/sergio-coverage.md).
- [ ] 1 Minute (p. 2). Tracked [S-F031](party-fixtures/sergio-coverage.md).
- [ ] Indomitable • PHB 72 (p. 2). Automated [S-F032](party-fixtures/sergio-coverage.md).
- [ ] 1 / Long Rest • Special (p. 2). Automated [S-F033](party-fixtures/sergio-coverage.md).
- [ ] Ability Score Increases • MotM (p. 2). Automated [S-F034](party-fixtures/sergio-coverage.md).
- [ ] Increase two scores (+2 / +1) • (p. 3). Automated [S-F035](party-fixtures/sergio-coverage.md).
- [ ] Languages • MotM 5 (p. 3). Tracked [S-F036](party-fixtures/sergio-coverage.md).
- [ ] Creature Type • MotM 28 (p. 3). Automated [S-F037](party-fixtures/sergio-coverage.md).
- [ ] Size • MotM 28 (p. 3). Automated [S-F038](party-fixtures/sergio-coverage.md).
- [ ] Speed • MotM 28 (p. 3). Automated [S-F039](party-fixtures/sergio-coverage.md).
- [ ] Adrenaline Rush • MotM 28 (p. 3). Automated [S-F040](party-fixtures/sergio-coverage.md).
- [ ] 4 / Long Rest • 1 Bonus Action (p. 3). Automated [S-F041](party-fixtures/sergio-coverage.md).
- [ ] Darkvision • MotM 28 (p. 3). Automated [S-F042](party-fixtures/sergio-coverage.md).
- [ ] Powerful Build • MotM 28 (p. 3). Automated [S-F043](party-fixtures/sergio-coverage.md).
- [ ] Relentless Endurance • MotM 28 (p. 3). Automated [S-F044](party-fixtures/sergio-coverage.md).
- [ ] 1 / Long Rest • Special (p. 3). Automated [S-F045](party-fixtures/sergio-coverage.md).
- [ ] Great Weapon Master • PHB 167 (p. 3). Automated [S-F046](party-fixtures/sergio-coverage.md).
- [ ] Great Weapon Master Attack: 1 Bonus Action (p. 3). Automated [S-F047](party-fixtures/sergio-coverage.md).
- [ ] Slasher • TCoE 81 (p. 3). Automated [S-F048](party-fixtures/sergio-coverage.md).
- [ ] Slasher: Reduce Speed: Special (p. 3). Automated [S-F049](party-fixtures/sergio-coverage.md).
- [ ] Slasher: Critical Hit: Special (p. 3). Automated [S-F050](party-fixtures/sergio-coverage.md).
- [ ] Savage Attacker • PHB 169 (p. 3). Automated [S-F051](party-fixtures/sergio-coverage.md).

### Attacks and equipment

- [ ] Greatsword (p. 1). Automated [S-A001](party-fixtures/sergio-coverage.md).
- [ ] Shortbow (p. 1). Automated [S-A002](party-fixtures/sergio-coverage.md).
- [ ] Unarmed Strike (p. 1). Automated [S-A003](party-fixtures/sergio-coverage.md).

| Item | Quantity | Page | Coverage |
| --- | --- | --- | --- |
| Potion of Healing | 2 | 2 | Automated [S-I001](party-fixtures/sergio-coverage.md) |
| Spiritforged Longsword | 1 | 2 | Deferred [S-I002](party-fixtures/sergio-coverage.md) |
| Adventurer’s Map | 1 | 2 | Automated [S-I003](party-fixtures/sergio-coverage.md) |
| Shield | 1 | 2 | Automated [S-I004](party-fixtures/sergio-coverage.md) |
| Half Plate | 1 | 2 | Automated [S-I005](party-fixtures/sergio-coverage.md) |
| Chain Mail | 1 | 2 | Automated [S-I006](party-fixtures/sergio-coverage.md) |
| Gold | 1 | 2 | Automated [S-I007](party-fixtures/sergio-coverage.md) |
| Handaxe | 1 | 2 | Automated [S-I008](party-fixtures/sergio-coverage.md) |
| Handaxe | 1 | 2 | Automated [S-I009](party-fixtures/sergio-coverage.md) |
| Shortbow | 1 | 2 | Automated [S-I010](party-fixtures/sergio-coverage.md) |
| Greatsword | 1 | 2 | Automated [S-I011](party-fixtures/sergio-coverage.md) |
| Backpack | 1 | 2 | Automated [S-I012](party-fixtures/sergio-coverage.md) |
| Clothes, Common | 1 | 2 | Tracked [S-I013](party-fixtures/sergio-coverage.md) |
| Playing Card Set | 1 | 2 | Tracked [S-I014](party-fixtures/sergio-coverage.md) |
| Dagger | 1 | 2 | Automated [S-I015](party-fixtures/sergio-coverage.md) |
| Dagger | 1 | 2 | Automated [S-I016](party-fixtures/sergio-coverage.md) |
| Dagger | 1 | 2 | Automated [S-I017](party-fixtures/sergio-coverage.md) |
| Greataxe | 1 | 2 | Automated [S-I018](party-fixtures/sergio-coverage.md) |
| Arrows | 12 | 2 | Automated [S-I019](party-fixtures/sergio-coverage.md) |
| Hammer | 1 | 2 | Tracked [S-I020](party-fixtures/sergio-coverage.md) |
| Piton | 10 | 2 | Tracked [S-I021](party-fixtures/sergio-coverage.md) |
| Potion of Healing | 8 | 2 | Automated [S-I022](party-fixtures/sergio-coverage.md) |
| Rations (1 day) | 8 | 2 | Automated [S-I023](party-fixtures/sergio-coverage.md) |
| Rope, Hempen (50 feet) | 1 | 2 | Automated [S-I024](party-fixtures/sergio-coverage.md) |
| Tinderbox | 1 | 2 | Automated [S-I025](party-fixtures/sergio-coverage.md) |
| Torch | 10 | 2 | Automated [S-I026](party-fixtures/sergio-coverage.md) |
| Waterskin | 1 | 4 | Automated [S-I027](party-fixtures/sergio-coverage.md) |
| Gold | 1 | 4 | Automated [S-I028](party-fixtures/sergio-coverage.md) |

### Spell coverage

Each row remains open for C-05/C-06 and V-03/V-04. Preserve casting-source distinctions even when names repeat.

| Spell | Marker | Source | Reference | Page | Acceptance |
| --- | --- | --- | --- | --- | --- |


Execution order and named acceptance scenarios: [IMPLEMENTATION_PLAN](IMPLEMENTATION_PLAN.md). First task is F-01; no runtime acceptance is implied by planning completion.
