# Party feature coverage checklist

Captured 2026-12-11; source audit and fixture links updated 2026-12-13. This catalog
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
- Open: class-appropriate preparation catalogs and Joan's spellbook contents; do not infer a wizard spellbook from the full cleric list.
- Open: reconcile derived totals against included equipment, including Rowan's feature-text DC 16/+8 and spell-list DC 17/+9. Do not ask the user to re-enter values before investigating equipment.

Deferred homebrew: Nightstalker Rapier, Ring of Warding Wraiths, Cloak of Etherealness, Necklace of Scrying, Umbral Gauntlets, Flamebearer's Amulet, Vronti's Whip, Time Weaver Stopwatch, Spiritforged Longsword.

The per-sheet catalog below preserves original source labels, including 2024 references, for traceability. It is not the final selected rules specification.

## Apateon

Source: [`Apateon.pdf`](../Assets/GameData/CharacterSheets/PartyReleaseSource/Apateon.pdf), 5 pages; see the fixture for its SHA-256. Half-Elf / Bard 9.

Snapshot: STR 8, DEX 16, CON 14, INT 8, WIS 13, CHA 18, AC 15, MaxHP 66, Speed 30 ft. (Walking).

### Features and selected options

- [ ] Additional Bard Spells • TCoE 27 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Hit Points • PHB 52 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Proficiencies • PHB 52 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Spellcasting • PHB 52 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Bardic Inspiration • PHB 53 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] 4 / Short Rest • 1 Bonus Action (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Magical Inspiration • TCoE 27 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Special (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Jack of All Trades • PHB 54 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Song of Rest • PHB 54 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Bard College • PHB 54 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] College of Lore (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Expertise • PHB 54 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Bonus Proficiencies • PHB 54 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Cutting Words • PHB 54 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] 1 Reaction (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Bardic Versatility • TCoE (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Ability Score Improvement • PHB (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Font of Inspiration • PHB (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Countercharm • PHB (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] 1 Action (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Additional Magical Secrets • PHB 55 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Ability Score Increase • BR (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Darkvision • BR 39 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Fey Ancestry • BR 39 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Skill Versatility • BR 39 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Languages • BR (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Magic Initiate (Warlock) • PHB (p. 2; S-03/S-04/C-06; mechanical effects require automation).

### Attacks and equipment

- Deferred: Nightstalker Rapier attack mechanics; choose a supported loadout for release validation.
- [ ] Rapier (p. 1; I-03/C-02/V-02; resolve loadout, properties and animation).
- [ ] Eldritch Blast (p. 1; I-03/C-02/V-02; resolve loadout, properties and animation).
- [ ] Unarmed Strike (p. 1; I-03/C-02/V-02; resolve loadout, properties and animation).

| Item | Quantity | Page | Coverage |
| --- | --- | --- | --- |
| Mac-Fuirmidh Cittern | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Mystery Key | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Potion of Healing | 2 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Ring of Warding Wraiths | 1 | 2 | Deferred by user; inert record only, no effect acceptance gate |
| Cloak of Etherealness | 1 | 2 | Deferred by user; inert record only, no effect acceptance gate |
| Nightstalker Rapier | 1 | 2 | Deferred by user; inert record only, no effect acceptance gate |
| Adventurer’s Map | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Necklace of Scrying | 1 | 2 | Deferred by user; inert record only, no effect acceptance gate |
| Rapier | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Backpack | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Clothes, Common | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Cartographers map | 0 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Studded Leather | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Rations | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Rations | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Rations | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Rations | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Necklace of Scrying | 1 | 2 | Deferred by user; inert record only, no effect acceptance gate |
| Mac-Fuirmidh Cittern (attuned) | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Ring of Warding Wraiths (attuned) | 1 | 2 | Deferred by user; inert record only, no effect acceptance gate |
| Cloak of Etherealness (attuned) | 1 | 2 | Deferred by user; inert record only, no effect acceptance gate |

### Spell coverage

Each row remains open for C-05/C-06 and V-03/V-04. Preserve casting-source distinctions even when names repeat.

| Spell | Marker | Source | Reference | Page | Acceptance |
| --- | --- | --- | --- | --- | --- |
| Message | O | Bard | PHB 259 | 5 | [ ] rules, resource, targeting, FX, host/client |
| Vicious Mockery | O | Bard | PHB-2024 337 | 5 | [ ] rules, resource, targeting, FX, host/client |
| Minor Illusion | O | Bard | PHB-2024 298 | 5 | [ ] rules, resource, targeting, FX, host/client |
| Eldritch Blast | O | Magic Initiate (Warlock) | PHB 237 | 5 | [ ] rules, resource, targeting, FX, host/client |
| Mind Sliver | O | Magic Initiate (Warlock) | TCoE 108 | 5 | [ ] rules, resource, targeting, FX, host/client |
| Healing Word | O | Bard | PHB 250 | 5 | [ ] rules, resource, targeting, FX, host/client |
| Command | O | Bard | PHB 223 | 5 | [ ] rules, resource, targeting, FX, host/client |
| Dissonant Whispers | O | Bard | PHB 234 | 5 | [ ] rules, resource, targeting, FX, host/client |
| Silvery Barbs | O | Bard | SACoC 38 | 5 | [ ] rules, resource, targeting, FX, host/client |
| Cure Wounds | O | Mac-Fuirmidh Cittern | PHB 230 | 5 | [ ] rules, resource, targeting, FX, host/client |
| Fog Cloud | O | Mac-Fuirmidh Cittern | PHB 243 | 5 | [ ] rules, resource, targeting, FX, host/client |
| Protection from Evil and Good | O | Mac-Fuirmidh Cittern | PHB 270 | 5 | [ ] rules, resource, targeting, FX, host/client |
| Hex | O | Magic Initiate (Warlock) | PHB 251 | 5 | [ ] rules, resource, targeting, FX, host/client |
| Suggestion | O | Bard | PHB 279 | 5 | [ ] rules, resource, targeting, FX, host/client |
| Hold Person | O | Bard | PHB-2024 286 | 5 | [ ] rules, resource, targeting, FX, host/client |
| Mirror Image | O | Bard | PHB-2024 299 | 5 | [ ] rules, resource, targeting, FX, host/client |
| Barkskin | O | Mac-Fuirmidh Cittern | PHB 217 | 5 | [ ] rules, resource, targeting, FX, host/client |
| Invisibility | O | Mac-Fuirmidh Cittern | PHB 254 | 5 | [ ] rules, resource, targeting, FX, host/client |
| Levitate | O | Mac-Fuirmidh Cittern | PHB 255 | 5 | [ ] rules, resource, targeting, FX, host/client |
| Ray of Enfeeblement | O | Additional Magical Secrets | PHB 271 | 5 | [ ] rules, resource, targeting, FX, host/client |
| Slow | O | Bard | PHB 277 | 5 | [ ] rules, resource, targeting, FX, host/client |
| Hypnotic Pattern | O | Bard | PHB 252 | 5 | [ ] rules, resource, targeting, FX, host/client |
| Fly | O | Mac-Fuirmidh Cittern | PHB 243 | 5 | [ ] rules, resource, targeting, FX, host/client |
| Lightning Bolt | O | Additional Magical Secrets | PHB-2024 292 | 5 | [ ] rules, resource, targeting, FX, host/client |
| Polymorph | O | Bard | PHB-2024 306 | 5 | [ ] rules, resource, targeting, FX, host/client |
| Greater Invisibility | O | Bard | PHB-2024 281 | 5 | [ ] rules, resource, targeting, FX, host/client |
| Hold Monster | O | Bard | PHB-2024 285 | 5 | [ ] rules, resource, targeting, FX, host/client |

## Gideon

Source: [`Gideon.pdf`](../Assets/GameData/CharacterSheets/PartyReleaseSource/Gideon.pdf), 7 pages; see the fixture for its SHA-256. Variant Human / Paladin 9.

Snapshot: STR 19, DEX 8, CON 16, INT 8, WIS 8, CHA 18, AC 20, MaxHP 85, Speed 30 ft. (Walking).

### Features and selected options

- [ ] Hit Points • PHB 84 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Proficiencies • PHB 84 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Divine Sense • PHB 84 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] 5 / Long Rest • 1 Action (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Lay on Hands • PHB 84 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Lay on Hands Pool: 45 / Long Rest • 1 Action (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Additional Paladin Spells • TCoE 52 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Fighting Style • PHB 84 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Dueling • PHB (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Spellcasting • PHB 84 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Divine Smite • PHB 85 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Special (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Harness Divine Power • TCoE 53 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] 2 / Long Rest • 1 Bonus Action (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Divine Health • PHB 85 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Sacred Oath • PHB 85 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Oath of Redemption (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Channel Divinity: 1 / Short Rest • 1 Action (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Oath Spells • XGtE 39 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Channel Divinity • XGtE 39 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Channel Divinity: Emissary of Peace: 1 Bonus Action (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Channel Divinity: Rebuke the Violent: 1 Reaction (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Martial Versatility • TCoE 53 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Ability Score Improvement • PHB 85 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Extra Attack • PHB 85 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] 1 Action (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Aura of Protection • PHB 85 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Aura of the Guardian • XGtE 39 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] 1 Reaction (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Languages • BR 31 (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Ability Score Increase • BR 31 (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Skills • BR 31 (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Feat • BR 31 (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Shield Master • PHB 170 (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Shield Master Shove: 1 Bonus Action (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Shield Master Evasion: 1 Reaction (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Heavy Armor Master • PHB 167 (p. 3; S-03/S-04/C-06; mechanical effects require automation).

### Attacks and equipment

- [ ] Father's Short Sword (p. 1; I-03/C-02/V-02; resolve loadout, properties and animation).
- [ ] Javelin (p. 1; I-03/C-02/V-02; resolve loadout, properties and animation).
- [ ] Longsword, +2 (p. 1; I-03/C-02/V-02; resolve loadout, properties and animation).
- [ ] Unarmed Strike (p. 1; I-03/C-02/V-02; resolve loadout, properties and animation).

| Item | Quantity | Page | Coverage |
| --- | --- | --- | --- |
| Boots of Elvenkind | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Umbral Gauntlets | 1 | 2 | Deferred by user; inert record only, no effect acceptance gate |
| Spellguard Shield | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Adamantine Plate | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Longsword, +2 | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Flamebearer’s Amulet | 1 | 2 | Deferred by user; inert record only, no effect acceptance gate |
| Vronti’s Whip | 1 | 2 | Deferred by user; inert record only, no effect acceptance gate |
| Adventurer’s Map | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Shield | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Longsword | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Javelin | 5 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Father's Short Sword | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Backpack | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Clothes, Fine | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Signet Ring | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Holy Symbol | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Hooded Lantern | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Potion of Healing | 3 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Standard Cultist Mask | 2 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Gold Cultist Mask | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Bedroll | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Mess Kit | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Letter from Icarion | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Letter from Ironhawk | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Rations (1 day) | 10 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Rations (1 day) | 9 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Umbral Gauntlets (attuned) | 1 | 2 | Deferred by user; inert record only, no effect acceptance gate |
| Flamebearer’s Amulet (attuned) | 1 | 2 | Deferred by user; inert record only, no effect acceptance gate |
| Rope, Hempen (50 feet) | 1 | 4 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Tinderbox | 1 | 4 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Torch | 10 | 4 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Waterskin | 1 | 4 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Smith's Tools | 1 | 4 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Bedroll | 1 | 4 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Mess Kit | 1 | 4 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Potion of Healing | 1 | 4 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Rations (1 day) | 10 | 4 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Rope, Hempen (50 feet) | 1 | 4 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Tinderbox | 1 | 4 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Torch | 10 | 4 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Waterskin | 1 | 4 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Standard Cultist Mask | 2 | 4 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Gold Cultist Mask | 1 | 4 | [ ] I-01/I-03/I-04; effects unresolved until specified |

### Spell coverage

Each row remains open for C-05/C-06 and V-03/V-04. Preserve casting-source distinctions even when names repeat.

| Spell | Marker | Source | Reference | Page | Acceptance |
| --- | --- | --- | --- | --- | --- |
| Thunderous Smite | O | Paladin | PHB 282 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Divine Favor | O | Paladin | PHB 234 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Shield of Faith | O | Paladin | PHB 275 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Protection from Evil and Good | O | Paladin | PHB 270 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Searing Smite | O | Paladin | PHB 274 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Cure Wounds | O | Paladin | PHB 230 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Wrathful Smite | O | Paladin | PHB 289 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Sanctuary | P | Paladin (Always Prepared) | PHB 272 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Sleep | P | Paladin (Always Prepared) | PHB 276 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Bless | O | Paladin | PHB 219 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Command | O | Paladin | PHB 223 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Detect Evil and Good | O | Paladin | PHB 231 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Detect Magic | O | Paladin | PHB 231 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Detect Poison and Disease | O | Paladin | PHB 231 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Heroism | O | Paladin | PHB 250 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Purify Food and Drink | O | Paladin | PHB 270 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Compelled Duel | O | Paladin | PHB 224 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Ceremony | O | Paladin | XGtE 151 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Divine Smite | O | Paladin | PHB-2024 265 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Protection from Evil and Good | O | Paladin | PHB-2024 309 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Purify Food and Drink | O | Paladin | PHB-2024 310 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Bless | O | Paladin | PHB-2024 247 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Command | O | Paladin | PHB-2024 251 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Compelled Duel | O | Paladin | PHB-2024 252 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Searing Smite | O | Paladin | PHB-2024 314 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Shield of Faith | O | Paladin | PHB-2024 316 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Cure Wounds | O | Paladin | PHB-2024 259 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Detect Evil and Good | O | Paladin | PHB-2024 261 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Detect Poison and Disease | O | Paladin | PHB-2024 262 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Detect Magic | O | Paladin | PHB-2024 262 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Divine Favor | O | Paladin | PHB-2024 265 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Heroism | O | Paladin | PHB-2024 285 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Thunderous Smite | O | Paladin | PHB-2024 334 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Wrathful Smite | O | Paladin | PHB-2024 343 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Cure Wounds | O | Flamebearer’s Amulet | PHB-2024 259 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Lesser Restoration | O | Paladin | PHB 255 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Calm Emotions | P | Paladin (Always Prepared) | PHB 221 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Hold Person | P | Paladin (Always Prepared) | PHB 251 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Aid | O | Paladin | PHB 211 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Find Steed | O | Paladin | PHB 240 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Locate Object | O | Paladin | PHB 256 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Magic Weapon | O | Paladin | PHB 257 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Protection from Poison | O | Paladin | PHB 270 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Zone of Truth | O | Paladin | PHB 289 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Branding Smite | O | Paladin | PHB 219 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Shining Smite | O | Paladin | PHB-2024 316 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Aid | O | Paladin | PHB-2024 239 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Find Steed | O | Paladin | PHB-2024 272 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Prayer of Healing | O | Paladin | PHB-2024 307 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Protection from Poison | O | Paladin | PHB-2024 310 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Gentle Repose | O | Paladin | PHB-2024 278 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Locate Object | O | Paladin | PHB-2024 293 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Lesser Restoration | O | Paladin | PHB-2024 291 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Magic Weapon | O | Paladin | PHB-2024 295 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Warding Bond | O | Paladin | PHB-2024 340 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Zone of Truth | O | Paladin | PHB-2024 343 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Searing Orb | O | Paladin | DDBD | 7 | [ ] rules, resource, targeting, FX, host/client |
| Pinky Swear | O | Paladin | DDBD | 7 | [ ] rules, resource, targeting, FX, host/client |
| Counterspell | P | Paladin (Always Prepared) | PHB 228 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Hypnotic Pattern | P | Paladin (Always Prepared) | PHB 252 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Create Food and Water | O | Paladin | PHB 229 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Daylight | O | Paladin | PHB 230 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Dispel Magic | O | Paladin | PHB 234 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Magic Circle | O | Paladin | PHB 256 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Remove Curse | O | Paladin | PHB 271 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Revivify | O | Paladin | PHB 272 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Aura of Vitality | O | Paladin | PHB 216 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Blinding Smite | O | Paladin | PHB 219 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Crusader's Mantle | O | Paladin | PHB 230 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Elemental Weapon | O | Paladin | PHB 237 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Spirit Shroud | O | Paladin | TCoE 108 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Aura of Vitality | O | Paladin | PHB-2024 244 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Blinding Smite | O | Paladin | PHB-2024 247 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Remove Curse | O | Paladin | PHB-2024 312 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Revivify | O | Paladin | PHB-2024 312 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Magic Circle | O | Paladin | PHB-2024 293 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Crusader's Mantle | O | Paladin | PHB-2024 259 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Create Food and Water | O | Paladin | PHB-2024 258 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Daylight | O | Paladin | PHB-2024 260 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Dispel Magic | O | Paladin | PHB-2024 265 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Elemental Weapon | O | Paladin | PHB-2024 268 | 7 | [ ] rules, resource, targeting, FX, host/client |

## Joan

Source: [`Joan.pdf`](../Assets/GameData/CharacterSheets/PartyReleaseSource/Joan.pdf), 7 pages; see the fixture for its SHA-256. Harengon / Cleric 3 / Wizard 6.

Snapshot: STR 8, DEX 14, CON 14, INT 17, WIS 14, CHA 8, AC 18, MaxHP 60, Speed 30 ft. (Walking).

### Features and selected options

- [ ] Additional Wizard Spells • TCoE 75 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Hit Points • PHB 113 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Proficiencies • PHB 113 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Spellcasting • PHB 114 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Arcane Recovery • PHB 115 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] 1 / Long Rest • Special (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Arcane Tradition • PHB 115 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Chronurgy Magic (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Chronal Shift • EGtW 184 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] 2 / Long Rest • 1 Reaction (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Temporal Awareness • EGtW 184 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Cantrip Formulas • TCoE 76 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Special (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Ability Score Improvement • PHB 115 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Momentary Stasis • EGtW 184 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] 3 / Long Rest • 1 Action (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Additional Cleric Spells • TCoE 30 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Hit Points • PHB 57 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Proficiencies • PHB 57 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Spellcasting • PHB 58 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Divine Domain • PHB 58 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Twilight Domain (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Domain Spells • TCoE 34 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Bonus Proficiencies • TCoE 34 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Eyes of Night • TCoE 34 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] 1 / Long Rest • 1 Action (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Vigilant Blessing • TCoE 35 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] 1 Action (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Harness Divine Power • TCoE 30 (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] 1 / Long Rest • 1 Bonus Action (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Channel Divinity • PHB 58 (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] 1 / Short Rest • Special (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Channel Divinity: Turn Undead: 1 Action (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Channel Divinity: Twilight Sanctuary • TCoE 35 (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] 1 Action (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Ability Score Increases • MotM 12 (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Increase two scores (+2 / +1) • (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Languages • MotM 12 (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Creature Type • MotM 13 (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Size • MotM 13 (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Speed • MotM 13 (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Hare-Trigger • MotM 13 (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Leporine Senses • MotM 13 (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Lucky Footwork • MotM 13 (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] 1 Reaction (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Rabbit Hop • MotM 13 (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] 4 / Long Rest • 1 Bonus Action (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Telekinetic • TCoE 81 (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Intelligence • (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Telekinetic: Shove: 1 Bonus Action (p. 3; S-03/S-04/C-06; mechanical effects require automation).

### Attacks and equipment

- [ ] Crossbow, Light (p. 1; I-03/C-02/V-02; resolve loadout, properties and animation).
- [ ] Flame Tongue Shortsword (p. 1; I-03/C-02/V-02; resolve loadout, properties and animation).
- [ ] Staff of Power (p. 1; I-03/C-02/V-02; resolve loadout, properties and animation).
- [ ] Warhammer (p. 1; I-03/C-02/V-02; resolve loadout, properties and animation).
- [ ] Chill Touch (p. 1; I-03/C-02/V-02; resolve loadout, properties and animation).
- [ ] Fire Bolt (p. 1; I-03/C-02/V-02; resolve loadout, properties and animation).

| Item | Quantity | Page | Coverage |
| --- | --- | --- | --- |
| Staff of Power | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Time Weaver Stopwatch | 1 | 2 | Deferred by user; inert record only, no effect acceptance gate |
| Flame Tongue Shortsword | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Adventurer’s Map | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Scale Mail | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Shield | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Crossbow, Light | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Warhammer | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Crossbow Bolts | 20 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Ink (1 ounce bottle) | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Backpack | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Clothes, Common | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Potion of Healing | 2 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Alms Box | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Small Knife | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Holy Symbol | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Blanket | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Candle | 10 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Crowbar | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Hammer | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Holy Water (flask) | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Manacles | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Mirror, Steel | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Oil (flask) | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Rations (1 day) | 2 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Tinderbox | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Time Weaver Stopwatch (attuned) | 1 | 2 | Deferred by user; inert record only, no effect acceptance gate |
| Flame Tongue Shortsword (attuned) | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Tinderbox | 1 | 4 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Torch | 3 | 4 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Waterskin | 1 | 4 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Stake (Wooden) | 9 | 4 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Block of Incense | 2 | 4 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Censer | 1 | 4 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Vestments | 1 | 4 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Holy Symbol | 1 | 4 | [ ] I-01/I-03/I-04; effects unresolved until specified |

### Spell coverage

Each row remains open for C-05/C-06 and V-03/V-04. Preserve casting-source distinctions even when names repeat.

| Spell | Marker | Source | Reference | Page | Acceptance |
| --- | --- | --- | --- | --- | --- |
| Guidance | O | Cleric | PHB 248 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Word of Radiance | O | Cleric | XGtE 171 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Spare the Dying | O | Cleric | PHB 277 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Shape Water | O | Wizard | EE 164 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Fire Bolt | O | Wizard | PHB 242 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Message | O | Wizard | PHB 259 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Chill Touch | O | Wizard | PHB 221 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Mage Hand | O | Telekinetic | PHB 256 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Guiding Bolt | O | Cleric | PHB 248 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Cure Wounds | O | Cleric | PHB 230 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Healing Word | O | Cleric | PHB 250 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Sleep | P | Cleric (Always Prepared) | PHB 276 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Faerie Fire | P | Cleric (Always Prepared) | PHB 239 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Bane | O | Cleric | PHB 216 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Bless | O | Cleric | PHB 219 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Command | O | Cleric | PHB 223 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Create or Destroy Water | O | Cleric | PHB 229 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Detect Evil and Good | O | Cleric | PHB 231 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Detect Magic [R] | O | Cleric | PHB 231 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Detect Poison and Disease [R] | O | Cleric | PHB 231 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Inflict Wounds | O | Cleric | PHB 253 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Protection from Evil and Good | O | Cleric | PHB 270 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Purify Food and Drink [R] | O | Cleric | PHB 270 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Sanctuary | O | Cleric | PHB 272 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Shield of Faith | O | Cleric | PHB 275 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Ceremony [R] | O | Cleric | XGtE 151 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Bane | O | Cleric | PHB-2024 245 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Protection from Evil and Good | O | Cleric | PHB-2024 309 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Purify Food and Drink [R] | O | Cleric | PHB-2024 310 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Bless | O | Cleric | PHB-2024 247 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Command | O | Cleric | PHB-2024 251 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Sanctuary | O | Cleric | PHB-2024 313 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Shield of Faith | O | Cleric | PHB-2024 316 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Create or Destroy Water | O | Cleric | PHB-2024 258 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Cure Wounds | O | Cleric | PHB-2024 259 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Detect Evil and Good | O | Cleric | PHB-2024 261 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Detect Poison and Disease [R] | O | Cleric | PHB-2024 262 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Detect Magic [R] | O | Cleric | PHB-2024 262 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Guiding Bolt | O | Cleric | PHB-2024 282 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Healing Word | O | Cleric | PHB-2024 284 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Inflict Wounds | O | Cleric | PHB-2024 288 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Magic Missile | O | Wizard | PHB 257 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Shield | O | Wizard | PHB 275 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Gift of Alacrity | O | Wizard | EGtW 186 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Detect Magic [R] | O | Wizard | PHB 231 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Find Familiar [R] | O | Wizard | PHB 240 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Find Traps | O | Cleric | PHB 241 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Prayer of Healing | O | Cleric | PHB 267 | 7 | [ ] rules, resource, targeting, FX, host/client |
| See Invisibility | P | Cleric (Always Prepared) | PHB 274 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Moonbeam | P | Cleric (Always Prepared) | PHB 261 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Aid | O | Cleric | PHB 211 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Augury [R] | O | Cleric | PHB 215 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Blindness/Deafness | O | Cleric | PHB 219 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Calm Emotions | O | Cleric | PHB 221 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Continual Flame | O | Cleric | PHB 227 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Enhance Ability | O | Cleric | PHB 237 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Gentle Repose [R] | O | Cleric | PHB 245 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Hold Person | O | Cleric | PHB 251 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Lesser Restoration | O | Cleric | PHB 255 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Locate Object | O | Cleric | PHB 256 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Protection from Poison | O | Cleric | PHB 270 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Silence [R] | O | Cleric | PHB 275 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Spiritual Weapon | O | Cleric | PHB 278 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Warding Bond | O | Cleric | PHB 287 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Zone of Truth | O | Cleric | PHB 289 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Borrowed Knowledge | O | Cleric | SACoC 37 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Aid | O | Cleric | PHB-2024 239 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Augury [R] | O | Cleric | PHB-2024 244 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Find Traps | O | Cleric | PHB-2024 273 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Prayer of Healing | O | Cleric | PHB-2024 307 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Protection from Poison | O | Cleric | PHB-2024 310 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Blindness/Deafness | O | Cleric | PHB-2024 248 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Gentle Repose [R] | O | Cleric | PHB-2024 278 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Calm Emotions | O | Cleric | PHB-2024 249 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Locate Object | O | Cleric | PHB-2024 293 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Lesser Restoration | O | Cleric | PHB-2024 291 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Silence [R] | O | Cleric | PHB-2024 316 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Continual Flame | O | Cleric | PHB-2024 256 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Spiritual Weapon | O | Cleric | PHB-2024 318 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Hold Person | O | Cleric | PHB-2024 286 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Enhance Ability | O | Cleric | PHB-2024 268 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Warding Bond | O | Cleric | PHB-2024 340 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Zone of Truth | O | Cleric | PHB-2024 343 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Searing Orb | O | Cleric | DDBD | 7 | [ ] rules, resource, targeting, FX, host/client |
| Web | O | Wizard | PHB 287 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Misty Step | O | Wizard | PHB 260 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Dragon's Breath | O | Wizard | XGtE 154 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Fireball | O | Wizard | PHB 241 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Leomund's Tiny Hut [R] | O | Wizard | PHB 255 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Lightning Bolt | O | Wizard | PHB 255 | 7 | [ ] rules, resource, targeting, FX, host/client |

## Rowan

Source: [`Rowan.pdf`](../Assets/GameData/CharacterSheets/PartyReleaseSource/Rowan.pdf), 7 pages; see the fixture for its SHA-256. Firbolg / Artificer 9.

Snapshot: STR 15, DEX 18, CON 16, INT 19, WIS 12, CHA 12, AC 18, MaxHP 75, Speed 30 ft. (Walking), 60 ft. (Swimming).

### Features and selected options

- [ ] Core Artificer Traits • EFotA 7 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Spellcasting • EFotA 7 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Tinker’s Magic • EFotA 8 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] 4 / Long Rest • 1 Action (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Replicate Magic Item • EFotA 8 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Magic Item Plans • EFotA (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Boots of Elvenkind • DMG-2024 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Cloak of the Manta Ray • DMG-2024 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Goggles of Night • DMG-2024 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Returning Trident • EFotA (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Spell-Refueling Ring • EFotA (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Artificer Subclass • EFotA 10 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Cartographer (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Tools of the Trade • EFotA 20 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Cartographer Spells • EFotA 20 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Adventurer's Atlas • EFotA 20 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Awareness: Special (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Create Magical Maps: 5 / Long Rest • Special (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Mapping Magic • EFotA 21 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Portal Jump: Special (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Ability Score Improvement • EFotA 10 (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Guided Precision • EFotA 21 (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Magic Item Tinker • EFotA 10 (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Charge Magic Item: 1 Bonus Action (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Drain Magic Item: 1 / Long Rest • 1 Bonus Action (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Transmute Magic Item: 1 / Long Rest • 1 Action (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Flash of Genius • EFotA 10 (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] 4 / Long Rest • 1 Reaction (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] 8: Ability Score Improvement • EFotA 10 (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Ingenious Movement • EFotA 21 (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Special (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Ability Score Increases • MotM 5 (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Increase three scores (+1 / +1 / +1) • (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Languages • MotM 5 (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Creature Type • MotM 15 (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Size • MotM 15 (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Speed • MotM 15 (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Firbolg Magic • MotM 15 (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Intelligence • (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Hidden Step • MotM 15 (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] 4 / Long Rest • 1 Bonus Action (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Powerful Build • MotM 15 (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Speech of Beast and Leaf • MotM 15 (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Special (p. 4; S-03/S-04/C-06; mechanical effects require automation).
- [ ] War Caster • PHB-2024 209 (p. 4; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Reactive Spell: 1 Reaction (p. 4; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Martial Weapon Training • PHB-2024 205 (p. 4; S-03/S-04/C-06; mechanical effects require automation).
- [ ] All Purpose Tool Cantrip • (p. 4; S-03/S-04/C-06; mechanical effects require automation).

### Attacks and equipment

- [ ] Returning Trident (p. 1; I-03/C-02/V-02; resolve loadout, properties and animation).
- [ ] Ray of Frost (p. 1; I-03/C-02/V-02; resolve loadout, properties and animation).
- [ ] Unarmed Strike (p. 1; I-03/C-02/V-02; resolve loadout, properties and animation).

| Item | Quantity | Page | Coverage |
| --- | --- | --- | --- |
| Boots of Elvenkind | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Ring of Spell Storing | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| All-Purpose Tool, +1 | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Cloak of the Manta Ray | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Returning Trident | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Adventurer’s Map | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Shield | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Leather | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Breastplate | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Dagger | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Backpack | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Thieves' Tools | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Rope | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Navigator's Tools | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Traveler's Clothes | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Crowbar | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Hammer | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Piton | 10 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Rations (1 day) | 10 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Rope, Hempen (50 feet) | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Tinderbox | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Waterskin | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Ring of Spell Storing (attuned) | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| All-Purpose Tool, +1 (attuned) | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Cloak of the Manta Ray (attuned) | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |

### Spell coverage

Each row remains open for C-05/C-06 and V-03/V-04. Preserve casting-source distinctions even when names repeat.

| Spell | Marker | Source | Reference | Page | Acceptance |
| --- | --- | --- | --- | --- | --- |
| Ray of Frost | O | Artificer | PHB-2024 311 | 6 | [ ] rules, resource, targeting, FX, host/client |
| True Strike | O | Artificer | PHB-2024 336 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Light | O | All Purpose Tool Cantrip | PHB-2024 292 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Mending | P | Tinker’s Magic (Always Prepared) | PHB-2024 297 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Feather Fall | O | Artificer | PHB-2024 271 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Sanctuary | O | Artificer | PHB-2024 313 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Absorb Elements | O | Artificer | EE 150 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Catapult | O | Artificer | EE 150 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Snare | O | Artificer | XGtE 165 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Tasha's Caustic Brew | O | Artificer | TCoE 115 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Faerie Fire | O | Artificer | PHB-2024 271 | 6 | [ ] rules, resource, targeting, FX, host/client |
| False Life | O | Artificer | PHB-2024 271 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Purify Food and Drink [R] | O | Artificer | PHB-2024 310 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Grease | O | Artificer | PHB-2024 280 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Jump | O | Artificer | PHB-2024 290 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Longstrider | O | Artificer | PHB-2024 293 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Cure Wounds | O | Artificer | PHB-2024 259 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Detect Magic [R] | O | Artificer | PHB-2024 262 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Disguise Self | O | Artificer | PHB-2024 262 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Identify [R] | O | Artificer | PHB-2024 287 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Expeditious Retreat | O | Artificer | PHB-2024 270 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Alarm [R] | O | Artificer | PHB-2024 239 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Quick Clothier | O | Artificer | DDBD | 6 | [ ] rules, resource, targeting, FX, host/client |
| Detect Magic | O | Firbolg Magic | PHB 231 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Detect Magic | P | Firbolg Magic (Always Prepared) | PHB 231 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Disguise Self | O | Firbolg Magic | PHB 233 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Disguise Self | P | Firbolg Magic (Always Prepared) | PHB 233 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Faerie Fire | P | Cartographer Spells (Always Prepared) | PHB-2024 271 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Guiding Bolt | P | Cartographer Spells (Always Prepared) | PHB-2024 282 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Healing Word | P | Cartographer Spells (Always Prepared) | PHB-2024 284 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Faerie Fire | P | Mapping Magic (Always Prepared) | PHB-2024 271 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Blur | O | Artificer | PHB-2024 248 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Invisibility | O | Artificer | PHB-2024 289 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Tortoise Shell | O | Artificer | DDBD | 6 | [ ] rules, resource, targeting, FX, host/client |
| Pyrotechnics | O | Artificer | EE 163 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Skywrite [R] | O | Artificer | EE 165 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Kinetic Jaunt | O | Artificer | SACoC 37 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Vortex Warp | O | Artificer | SACoC 38 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Air Bubble | O | Artificer | SAiS 22 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Arcane Vigor | O | Artificer | PHB-2024 242 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Aid | O | Artificer | PHB-2024 239 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Alter Self | O | Artificer | PHB-2024 239 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Arcane Lock | O | Artificer | PHB-2024 242 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Protection from Poison | O | Artificer | PHB-2024 310 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Rope Trick | O | Artificer | PHB-2024 312 | 6 | [ ] rules, resource, targeting, FX, host/client |
| Levitate | O | Artificer | PHB-2024 291 | 7 | [ ] rules, resource, targeting, FX, host/client |
| See Invisibility | O | Artificer | PHB-2024 314 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Lesser Restoration | O | Artificer | PHB-2024 291 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Magic Mouth [R] | O | Artificer | PHB-2024 295 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Magic Weapon | O | Artificer | PHB-2024 295 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Continual Flame | O | Artificer | PHB-2024 256 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Spider Climb | O | Artificer | PHB-2024 318 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Darkvision | O | Artificer | PHB-2024 260 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Heat Metal | O | Artificer | PHB-2024 284 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Dragon's Breath | O | Artificer | PHB-2024 266 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Enhance Ability | O | Artificer | PHB-2024 268 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Enlarge/Reduce | O | Artificer | PHB-2024 268 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Web | O | Artificer | PHB-2024 340 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Homunculus Servant [R] | O | Artificer | EFotA 21 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Conjure Tools | O | Artificer | DDBD | 7 | [ ] rules, resource, targeting, FX, host/client |
| Locate Object | P | Cartographer Spells (Always Prepared) | PHB-2024 293 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Mind Spike | P | Cartographer Spells (Always Prepared) | PHB-2024 298 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Water Breathing [R] | O | Artificer | PHB-2024 340 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Dispel Magic | O | Artificer | PHB-2024 265 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Blink | O | Artificer | PHB-2024 248 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Tiny Servant | O | Artificer | XGtE 168 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Flame Arrows | O | Artificer | EE 156 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Catnap | O | Artificer | XGtE 151 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Intellect Fortress | O | Artificer | TCoE 107 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Ashardalon's Stride | O | Artificer | FToD 19 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Protection from Energy | O | Artificer | PHB-2024 309 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Fly | O | Artificer | PHB-2024 276 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Glyph of Warding | O | Artificer | PHB-2024 279 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Revivify | O | Artificer | PHB-2024 312 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Create Food and Water | O | Artificer | PHB-2024 258 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Haste | O | Artificer | PHB-2024 284 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Elemental Weapon | O | Artificer | PHB-2024 268 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Water Walk [R] | O | Artificer | PHB-2024 340 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Call Lightning | P | Cartographer Spells (Always Prepared) | PHB-2024 248 | 7 | [ ] rules, resource, targeting, FX, host/client |
| Clairvoyance | P | Cartographer Spells (Always Prepared) | PHB-2024 250 | 7 | [ ] rules, resource, targeting, FX, host/client |

## Sergio

Source: [`Sergio.pdf`](../Assets/GameData/CharacterSheets/PartyReleaseSource/Sergio.pdf), 6 pages; see the fixture for its SHA-256. Orc / Fighter 9.

Snapshot: STR 20, DEX 16, CON 16, INT 11, WIS 15, CHA 12, AC 17, MaxHP 85, Speed 30 ft. (Walking).

### Features and selected options

- [ ] Fighting Style Options • TCoE 41 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Hit Points • PHB 71 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Proficiencies • PHB 71 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Fighting Style • PHB 72 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Great Weapon Fighting • PHB (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Second Wind • PHB 72 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] 1 / Short Rest • 1 Bonus Action (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Action Surge • PHB 72 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] 1 / Short Rest • Special (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Martial Archetype • PHB 72 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Battle Master (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Combat Superiority • PHB 73 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Superiority Dice: 5 / Short Rest • 1 Action (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Student of War • PHB 73 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Maneuvers • PHB 74 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Disarming Attack • PHB (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Maneuvers: Disarming Attack: Special (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Parry • PHB (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Maneuvers: Parry: 1 Reaction (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Precision Attack • PHB (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Maneuvers: Precision Attack: Special (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Riposte • PHB (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Maneuvers: Riposte: 1 Reaction (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Trip Attack • PHB (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Maneuvers: Trip Attack: Special (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Martial Versatility • TCoE 42 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Ability Score Improvement • PHB 72 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Extra Attack • PHB 72 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Special (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Know Your Enemy • PHB 73 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] 1 Minute (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Indomitable • PHB 72 (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] 1 / Long Rest • Special (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Ability Score Increases • MotM (p. 2; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Increase two scores (+2 / +1) • (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Languages • MotM 5 (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Creature Type • MotM 28 (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Size • MotM 28 (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Speed • MotM 28 (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Adrenaline Rush • MotM 28 (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] 4 / Long Rest • 1 Bonus Action (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Darkvision • MotM 28 (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Powerful Build • MotM 28 (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Relentless Endurance • MotM 28 (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] 1 / Long Rest • Special (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Great Weapon Master • PHB 167 (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Great Weapon Master Attack: 1 Bonus Action (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Slasher • TCoE 81 (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Slasher: Reduce Speed: Special (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Slasher: Critical Hit: Special (p. 3; S-03/S-04/C-06; mechanical effects require automation).
- [ ] Savage Attacker • PHB 169 (p. 3; S-03/S-04/C-06; mechanical effects require automation).

### Attacks and equipment

- [ ] Greatsword (p. 1; I-03/C-02/V-02; resolve loadout, properties and animation).
- [ ] Shortbow (p. 1; I-03/C-02/V-02; resolve loadout, properties and animation).
- [ ] Unarmed Strike (p. 1; I-03/C-02/V-02; resolve loadout, properties and animation).

| Item | Quantity | Page | Coverage |
| --- | --- | --- | --- |
| Potion of Healing | 2 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Spiritforged Longsword | 1 | 2 | Deferred by user; inert record only, no effect acceptance gate |
| Adventurer’s Map | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Shield | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Half Plate | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Chain Mail | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Gold | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Handaxe | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Handaxe | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Shortbow | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Greatsword | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Backpack | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Clothes, Common | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Playing Card Set | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Dagger | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Dagger | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Dagger | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Greataxe | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Arrows | 12 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Hammer | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Piton | 10 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Potion of Healing | 8 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Rations (1 day) | 8 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Rope, Hempen (50 feet) | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Tinderbox | 1 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Torch | 10 | 2 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Waterskin | 1 | 4 | [ ] I-01/I-03/I-04; effects unresolved until specified |
| Gold | 1 | 4 | [ ] I-01/I-03/I-04; effects unresolved until specified |

### Spell coverage

Each row remains open for C-05/C-06 and V-03/V-04. Preserve casting-source distinctions even when names repeat.

| Spell | Marker | Source | Reference | Page | Acceptance |
| --- | --- | --- | --- | --- | --- |


Execution order and named acceptance scenarios: [IMPLEMENTATION_PLAN](IMPLEMENTATION_PLAN.md). First task is F-01; no runtime acceptance is implied by planning completion.
