# Apateon source and coverage mapping

Mapped 2026-12-13 for S-01a. This companion maps every feature, attack, item and spell row in the [catalog](../PARTY_FEATURE_COVERAGE.md), in original order within each kind. IDs retain duplicates; they do not create extra inventory or resources. Source evidence: [Apateon.pdf](../../Assets/GameData/CharacterSheets/PartyReleaseSource/Apateon.pdf), hash in [fixture](apateon.json). Export reference/page labels remain in the catalog. Selected PHB and DMG sources mean their **2014 editions**; TCoE and XGtE are compatible supplements. No revised core rules are selected.

Disposition is the intended release treatment, never a passing implementation result. All behavioral acceptance below is **pending**. The PDF page establishes provenance only. Each row's concrete check also requires these evidence conditions:

- FEATURE/ATTACK/ITEM/SPELL: focused deterministic rule tests, rejected/cancelled requests spend nothing, usable UI, and host/client state agreement. Attack/spell presentation must be inspected.
- SPELL: validate this row's casting source, ability, preparation/known status, components, cost, targets, scaling and duration/concentration; save/reload source state and inspect FX. O/P markers are retained snapshots, not a frozen preparation list.
- TRACK: usable owner/DM sheet or inventory reference, authorized edit/transfer as applicable, save/reload and private-data visibility checks. Tracking does not replace mechanical effects.
- INERT: inventory record may persist; verify no bonus, cast, charge or effect is granted by the deferred source.
- RESOLVE: record the source/choice decision and its fixture consequences before implementation, then add behavior acceptance; not an exclusion from release.

| ID | Entry | Selected rules source | Disposition | Parent task | Acceptance evidence |
| --- | --- | --- | --- | --- | --- |
| A-F001 | Additional Bard Spells • TCoE 27 | TCoE 27; Additional Bard Spells | Automated | C-06-A3/C-05a | Apateon.pdf p. 2; pending FEATURE: legal expanded bard choices |
| A-F002 | Hit Points • PHB 52 | PHB 2014 Bard | Automated | S-03a/S-04a | Apateon.pdf p. 2; pending FEATURE: level-9 HP and hit dice; damage/rest |
| A-F003 | Proficiencies • PHB 52 | PHB 2014 Bard | Automated | S-03a | Apateon.pdf p. 2; pending FEATURE: selected skill, save, weapon and tool proficiencies |
| A-F004 | Spellcasting • PHB 52 | PHB 2014 Bard Spellcasting | Automated | C-06-A3/C-05a | Apateon.pdf p. 2; pending FEATURE: known-spell limits, Charisma and slots |
| A-F005 | Bardic Inspiration • PHB 53 | PHB 2014 Bardic Inspiration | Automated | C-06-A1 | Apateon.pdf p. 2; pending FEATURE: grant/use/expire die and shared pool |
| A-F006 | 4 / Short Rest • 1 Bonus Action | PHB 2014 Bardic Inspiration + Font of Inspiration | Automated | C-06-A1/S-04a | Apateon.pdf p. 2; pending FEATURE: same pool as A-F005; bonus action and short-rest recharge |
| A-F007 | Magical Inspiration • TCoE 27 | TCoE 27; Magical Inspiration | Automated | C-06-A1 | Apateon.pdf p. 2; pending FEATURE: eligible damage/healing use consumes inspiration |
| A-F008 | Special | TCoE 27; Magical Inspiration (continuation) | Automated | C-06-A1 | Apateon.pdf p. 2; pending FEATURE: same trigger as A-F007, not a second feature |
| A-F009 | Jack of All Trades • PHB 54 | PHB 2014 Jack of All Trades | Automated | C-06-A2 | Apateon.pdf p. 2; pending FEATURE: eligible nonproficient ability checks only |
| A-F010 | Song of Rest • PHB 54 | PHB 2014 Song of Rest | Automated | C-06-A2/S-04a | Apateon.pdf p. 2; pending FEATURE: eligible short-rest healing only |
| A-F011 | Bard College • PHB 54 | PHB 2014 Bard College | Tracked | S-03a | Apateon.pdf p. 2; pending TRACK: persist College of Lore selection |
| A-F012 | College of Lore | PHB 2014 College of Lore | Tracked | S-03a | Apateon.pdf p. 2; pending TRACK: persist subclass reference and linked features |
| A-F013 | Expertise • PHB 54 | PHB 2014 Expertise | Automated | C-06-A2/S-03a | Apateon.pdf p. 2; pending FEATURE: selected skills receive expertise once |
| A-F014 | Bonus Proficiencies • PHB 54 | PHB 2014 College of Lore Bonus Proficiencies | Automated | C-06-A2/S-03a | Apateon.pdf p. 2; pending FEATURE: three selected skills persisted without duplicate bonuses |
| A-F015 | Cutting Words • PHB 54 | PHB 2014 Cutting Words | Automated | C-06-A1 | Apateon.pdf p. 2; pending FEATURE: reaction window, eligibility, shared inspiration pool |
| A-F016 | 1 Reaction | PHB 2014 Cutting Words (continuation) | Automated | C-06-A1 | Apateon.pdf p. 2; pending FEATURE: same reaction and pool as A-F015 |
| A-F017 | Bardic Versatility • TCoE | TCoE Bardic Versatility | Tracked | S-03a | Apateon.pdf p. 2; pending TRACK: record current selections and level-up-only replacement restriction; leveling out of scope |
| A-F018 | Ability Score Improvement • PHB | PHB 2014 Ability Score Improvement | Automated | S-03a | Apateon.pdf p. 2; pending FEATURE: apply +1 WIS and +1 CHA once at Bard 8 |
| A-F019 | Font of Inspiration • PHB | PHB 2014 Font of Inspiration | Automated | C-06-A2/S-04a | Apateon.pdf p. 2; pending FEATURE: short-rest reset of the existing inspiration pool |
| A-F020 | Countercharm • PHB | PHB 2014 Countercharm | Automated | C-06-A2/C-04a | Apateon.pdf p. 2; pending FEATURE: action, eligible nearby allies and effect expiry |
| A-F021 | 1 Action | PHB 2014 Countercharm (continuation) | Automated | C-06-A2/C-01a | Apateon.pdf p. 2; pending FEATURE: same action/effect as A-F020 |
| A-F022 | Additional Magical Secrets • PHB 55 | PHB 2014 Lore Additional Magical Secrets | Automated | C-06-A3/C-05a | Apateon.pdf p. 2; pending FEATURE: retain two chosen spells with bard casting source |
| A-F023 | Ability Score Increase • BR | PHB 2014 / Basic Rules Half-Elf | Automated | S-03a | Apateon.pdf p. 2; pending FEATURE: apply +1 DEX, +1 CON and +2 CHA once |
| A-F024 | Darkvision • BR 39 | PHB 2014 / Basic Rules Half-Elf Darkvision | Automated | S-03a/C-04a | Apateon.pdf p. 2; pending FEATURE: sense range and visibility restrictions |
| A-F025 | Fey Ancestry • BR 39 | PHB 2014 / Basic Rules Half-Elf Fey Ancestry | Automated | C-06-A2/C-03a | Apateon.pdf p. 2; pending FEATURE: charm save defense and magical-sleep immunity |
| A-F026 | Skill Versatility • BR 39 | PHB 2014 / Basic Rules Half-Elf Skill Versatility | Automated | S-03a | Apateon.pdf p. 2; pending FEATURE: two selected skills persisted without duplicate bonuses |
| A-F027 | Languages • BR | PHB 2014 / Basic Rules Half-Elf Languages | Tracked | S-03a/S-06 | Apateon.pdf p. 2; pending TRACK: retain Common and Elvish only per user decision |
| A-F028 | Magic Initiate (Warlock) • PHB | PHB 2014 Magic Initiate (Warlock) | Automated | C-06-A3/C-05a | Apateon.pdf p. 2; pending FEATURE: Bard 4 cantrips and Hex use feat ability/source and separate limited cast |
| A-A001 | Rapier | PHB 2014 Rapier | Automated | I-03/C-02a/V-02 | Apateon.pdf p. 1; pending ATTACK: equipped hit/miss/critical, damage, budget and readable animation |
| A-A002 | Eldritch Blast | PHB 2014 Eldritch Blast | Automated | C-05b/C-06-A3/V-03 | Apateon.pdf p. 1; pending SPELL: feat-source Charisma, level-scaled beams and independent target attack rolls |
| A-A003 | Unarmed Strike | PHB 2014 Unarmed Strike | Automated | I-03/C-02a/V-02 | Apateon.pdf p. 1; pending ATTACK: equipped hit/miss/critical, damage, budget and readable animation |
| A-I001 | Mac-Fuirmidh Cittern; qty 1 | DMG 2014 Instruments of the Bards: Mac-Fuirmidh Cittern | Automated | I-03/I-04/C-06-A3 | Apateon.pdf p. 2; pending ITEM: attunement, per-spell daily uses, casting and charm interaction |
| A-I002 | Mystery Key; qty 1 | XGtE Mystery Key | Automated | I-04/O-02 | Apateon.pdf p. 2; pending ITEM: eligible lock attempt, chance and key disappearance |
| A-I003 | Potion of Healing; qty 2 | PHB 2014 / DMG 2014 Potion of Healing | Automated | I-04/S-04a | Apateon.pdf p. 2; pending ITEM: action, healing roll and consume one instance |
| A-I004 | Ring of Warding Wraiths; qty 1 | User-confirmed homebrew deferral; no active rules effect | Deferred | I-01/S-01a | Apateon.pdf p. 2; pending INERT |
| A-I005 | Cloak of Etherealness; qty 1 | User-confirmed homebrew deferral; no active rules effect | Deferred | I-01/S-01a | Apateon.pdf p. 2; pending INERT |
| A-I006 | Nightstalker Rapier; qty 1 | User-confirmed homebrew deferral; no active rules effect | Deferred | I-01/S-01a | Apateon.pdf p. 2; pending INERT |
| A-I007 | Adventurer’s Map; qty 1 | EFotA Cartographer, Adventurer’s Atlas (R-F016) | Automated | C-06-R2/I-01 | Apateon.pdf p. 2 and user confirmation. Pending ATLAS check. Apply one Awareness die even with A-I012 in the source. |
| A-I008 | Necklace of Scrying; qty 1 | User-confirmed homebrew deferral; no active rules effect | Deferred | I-01/S-01a | Apateon.pdf p. 2; pending INERT |
| A-I009 | Rapier; qty 1 | PHB 2014 Equipment: Rapier | Automated | I-03/C-02a/S-03a | Apateon.pdf p. 2; pending ITEM: equipped eligibility, AC or attack properties and derived totals |
| A-I010 | Backpack; qty 1 | PHB 2014 Equipment: Backpack | Automated | I-01/I-02 | Apateon.pdf p. 2. Pending. Preserve container contents on transfer and reload without duplicating stacks. |
| A-I011 | Clothes, Common; qty 1 | PHB 2014 Equipment: Clothes, Common | Tracked | I-01/I-02 | Apateon.pdf p. 2; pending TRACK: preserve quantity/instance, contents or consumption record and transfer/save/reload |
| A-I012 | Cartographers map; qty 0 | User-confirmed historical entry only | Tracked | S-01a/I-01 | Apateon.pdf p. 2. Preserve the source row. Pending import and reload check for zero instances, no transfer, initiative die or position access from this row. |
| A-I013 | Studded Leather; qty 1 | PHB 2014 Equipment: Studded Leather | Automated | I-03/C-02a/S-03a | Apateon.pdf p. 2; pending ITEM: equipped eligibility, AC or attack properties and derived totals |
| A-I014 | Rations; qty 1 | PHB 2014 Equipment: Rations | Automated | I-01/I-04 | Apateon.pdf p. 2. Pending. Consume one ration from the selected stack. Reject empty stacks and preserve other quantities on reload. |
| A-I015 | Rations; qty 1 | PHB 2014 Equipment: Rations | Automated | I-01/I-04 | Apateon.pdf p. 2. Duplicate of A-I014. Verify no extra quantity or effect on reload. |
| A-I016 | Rations; qty 1 | PHB 2014 Equipment: Rations | Automated | I-01/I-04 | Apateon.pdf p. 2. Duplicate of A-I014. Verify no extra quantity or effect on reload. |
| A-I017 | Rations; qty 1 | PHB 2014 Equipment: Rations | Automated | I-01/I-04 | Apateon.pdf p. 2. Duplicate of A-I014. Verify no extra quantity or effect on reload. |
| A-I018 | Necklace of Scrying; qty 1 | User-confirmed homebrew deferral; no active rules effect | Deferred | I-01/S-01a | Apateon.pdf p. 2. Duplicate of A-I008. Verify no extra quantity or effect on reload. |
| A-I019 | Mac-Fuirmidh Cittern (attuned); qty 1 | DMG 2014 Instruments of the Bards: Mac-Fuirmidh Cittern | Automated | I-03/I-04/C-06-A3 | Apateon.pdf p. 2; pending ITEM: attunement, per-spell daily uses, casting and charm interaction |
| A-I020 | Ring of Warding Wraiths (attuned); qty 1 | User-confirmed homebrew deferral; no active rules effect | Deferred | I-01/S-01a | Apateon.pdf p. 2; pending INERT |
| A-I021 | Cloak of Etherealness (attuned); qty 1 | User-confirmed homebrew deferral; no active rules effect | Deferred | I-01/S-01a | Apateon.pdf p. 2; pending INERT |
| A-S001 | Message; Bard; marker O | PHB 2014; Message | Automated | C-05a/C-05f/V-03/V-04/C-06-A3 | Apateon.pdf p. 5; pending SPELL: private message targeting and reply |
| A-S002 | Vicious Mockery; Bard; marker O | PHB 2014; Vicious Mockery | Automated | C-05a/C-05b/V-03/V-04/C-06-A3 | Apateon.pdf p. 5; pending SPELL: Wisdom save, damage and next-attack disadvantage |
| A-S003 | Minor Illusion; Bard; marker O | PHB 2014; Minor Illusion | Automated | C-05a/C-05f/V-03/V-04/C-06-A3 | Apateon.pdf p. 5; pending SPELL: illusion placement, inspection and expiry |
| A-S004 | Eldritch Blast; Magic Initiate (Warlock); marker O | PHB 2014; Eldritch Blast | Automated | C-05a/C-05b/V-03/V-04/C-06-A3 | Apateon.pdf p. 5; pending SPELL: level-scaled beams, separate attack rolls and targets |
| A-S005 | Mind Sliver; Magic Initiate (Warlock); marker O | TCoE 108 (2014-compatible supplement); Mind Sliver | Automated | C-05a/C-05b/V-03/V-04/C-06-A3 | Apateon.pdf p. 5; pending SPELL: Intelligence save, damage and next-save penalty |
| A-S006 | Healing Word; Bard; marker O | PHB 2014; Healing Word | Automated | C-05a/C-05c/V-03/V-04/C-06-A3 | Apateon.pdf p. 5; pending SPELL: bonus-action ranged healing |
| A-S007 | Command; Bard; marker O | PHB 2014; Command | Automated | C-05a/C-05b/V-03/V-04/C-06-A3 | Apateon.pdf p. 5; pending SPELL: eligible command, save and next-turn behavior |
| A-S008 | Dissonant Whispers; Bard; marker O | PHB 2014; Dissonant Whispers | Automated | C-05a/C-05b/V-03/V-04/C-06-A3 | Apateon.pdf p. 5; pending SPELL: save, damage and reaction movement |
| A-S009 | Silvery Barbs; Bard; marker O | SACoC 38 (2014-compatible supplement); Silvery Barbs | Automated | C-05a/C-05b/V-03/V-04/C-06-A3 | Apateon.pdf p. 5; pending SPELL: reaction reroll and advantage recipient |
| A-S010 | Cure Wounds; Mac-Fuirmidh Cittern; marker O | PHB 2014; Cure Wounds | Automated | C-05a/C-05c/V-03/V-04/C-06-A3 | Apateon.pdf p. 5; pending SPELL: touch healing and upcast |
| A-S011 | Fog Cloud; Mac-Fuirmidh Cittern; marker O | PHB 2014; Fog Cloud | Automated | C-05a/C-05d/V-03/V-04/C-06-A3 | Apateon.pdf p. 5; pending SPELL: area obscurement and concentration cleanup |
| A-S012 | Protection from Evil and Good; Mac-Fuirmidh Cittern; marker O | PHB 2014; Protection from Evil and Good | Automated | C-05a/C-05b/V-03/V-04/C-06-A3 | Apateon.pdf p. 5; pending SPELL: eligible creature defenses and concentration |
| A-S013 | Hex; Magic Initiate (Warlock); marker O | PHB 2014; Hex | Automated | C-05a/C-05b/V-03/V-04/C-06-A3 | Apateon.pdf p. 5; pending SPELL: bonus damage trigger, check disadvantage and target transfer |
| A-S014 | Suggestion; Bard; marker O | PHB 2014; Suggestion | Automated | C-05a/C-05b/V-03/V-04/C-06-A3 | Apateon.pdf p. 5; pending SPELL: eligible suggestion, save and concentration |
| A-S015 | Hold Person; Bard; marker O | PHB 2014; Hold Person | Automated | C-05a/C-05b/V-03/V-04/C-06-A3 | Apateon.pdf p. 5; pending SPELL: humanoid targeting, paralysis and repeated saves |
| A-S016 | Mirror Image; Bard; marker O | PHB 2014; Mirror Image | Automated | C-05a/C-05b/V-03/V-04/C-06-A3 | Apateon.pdf p. 5; pending SPELL: duplicate targeting and destruction |
| A-S017 | Barkskin; Mac-Fuirmidh Cittern; marker O | PHB 2014; Barkskin | Automated | C-05a/C-05b/V-03/V-04/C-06-A3 | Apateon.pdf p. 5; pending SPELL: 2014 AC floor and concentration |
| A-S018 | Invisibility; Mac-Fuirmidh Cittern; marker O | PHB 2014; Invisibility | Automated | C-05a/C-05e/V-03/V-04/C-06-A3 | Apateon.pdf p. 5; pending SPELL: visibility, attack/cast break and concentration |
| A-S019 | Levitate; Mac-Fuirmidh Cittern; marker O | PHB 2014; Levitate | Automated | C-05a/C-05e/V-03/V-04/C-06-A3 | Apateon.pdf p. 5; pending SPELL: weight/target eligibility, vertical movement and concentration |
| A-S020 | Ray of Enfeeblement; Additional Magical Secrets; marker O | PHB 2014; Ray of Enfeeblement | Automated | C-05a/C-05b/V-03/V-04/C-06-A3 | Apateon.pdf p. 5; pending SPELL: attack, Strength-weapon damage reduction and repeat save |
| A-S021 | Slow; Bard; marker O | PHB 2014; Slow | Automated | C-05a/C-05d/V-03/V-04/C-06-A3 | Apateon.pdf p. 5; pending SPELL: per-target saves and affected action/movement restrictions |
| A-S022 | Hypnotic Pattern; Bard; marker O | PHB 2014; Hypnotic Pattern | Automated | C-05a/C-05d/V-03/V-04/C-06-A3 | Apateon.pdf p. 5; pending SPELL: area saves, incapacitation and interruption |
| A-S023 | Fly; Mac-Fuirmidh Cittern; marker O | PHB 2014; Fly | Automated | C-05a/C-05e/V-03/V-04/C-06-A3 | Apateon.pdf p. 5; pending SPELL: flight speed, concentration loss and falling |
| A-S024 | Lightning Bolt; Additional Magical Secrets; marker O | PHB 2014; Lightning Bolt | Automated | C-05a/C-05d/V-03/V-04/C-06-A3 | Apateon.pdf p. 5; pending SPELL: line targeting, per-target Dexterity saves and damage |
| A-S025 | Polymorph; Bard; marker O | PHB 2014; Polymorph | Automated | C-05a/C-05e/V-03/V-04/C-06-A3 | Apateon.pdf p. 5; pending SPELL: replacement statistics and restoration |
| A-S026 | Greater Invisibility; Bard; marker O | PHB 2014; Greater Invisibility | Automated | C-05a/C-05e/V-03/V-04/C-06-A3 | Apateon.pdf p. 5; pending SPELL: invisibility persists through attacks; concentration expiry |
| A-S027 | Hold Monster; Bard; marker O | PHB 2014; Hold Monster | Automated | C-05a/C-05b/V-03/V-04/C-06-A3 | Apateon.pdf p. 5; pending SPELL: eligible creature paralysis and repeated saves |

## Reconciliation recorded, still open

- Visual review of page 2 confirms the Cittern, Ring of Warding Wraiths and Cloak of Etherealness in the attunement panel. Keep the ring and cloak inert. The two Necklace entries appear in the equipment columns outside that panel.

- Keep one ration (A-I014) and one inert Necklace (A-I008). A-I015 through A-I018 add nothing. Attunement rows reference existing items.
- Only A-I007 belongs to [Rowan's starting Atlas](rowan-coverage.md#atlas-acceptance). A-I012 remains in the source history.
- Start with Studded Leather and the ordinary Rapier. The Cittern is attuned and stowed. Check AC 12 + 3 = 15 at displayed DEX 16. No homebrew bonus applies.
- Reconcile level-9 known Bard spells, two Lore secrets and the Warlock Magic Initiate choices against class limits. Cittern entries are item-source casts, not class-slot casts. Its per-spell use limits must not be modeled as invented fungible charges.
- Standalone Special/action/resource rows refer to the adjacent named feature identified above, not separate abilities. Confirm those associations during PDF visual review. Bardic Versatility is retained as reference because level advancement is outside release scope; selected abilities still require editable persistence.
- Published Cittern attribution is corroborated by Wizards' [2014 magic-item list](https://media.wizards.com/2014/downloads/dnd/MagicItemsRarity_printerfriendly.pdf); detailed mechanics still require the selected DMG entry during implementation.

## Ability allocation

The [score breakdown](apateon-score-calculations.png) shows 27 points spent
and zero remaining. In STR/DEX/CON/INT/WIS/CHA order, the base scores are
8/15/13/8/12/15. A-F023 contributes +1 DEX, +1 CON and +2 CHA. The user
confirmed Magic Initiate (Warlock) at Bard 4 (A-F028) and +1 WIS and +1 CHA
at Bard 8 (A-F018). The resulting **8/16/14/8/13/18** matches page 1.
The Origin label replaces the original increase. Apply the bonuses once.

## Page 1 proficiency checks

DEX/CHA saves agree with Bard. The ten trained skills include Deception and
Persuasion at expertise. At CHA 18 and proficiency +4 both are +12.
The other eight skills have half proficiency from A-F009. Initiative uses
DEX +3 and half proficiency +2 once. Keep the Atlas die separate.

[Entertainer](../../Assets/GameData/Rulesets/DnD5e/backgrounds/Entertainer.txt)
accounts for Acrobatics, Performance and the Disguise Kit. The remaining eight
skills fit three Bard, three Lore and two Half-Elf choices. The user chose Flute
for Entertainer. Bard grants Lute, Lyre and Viol. The user assigned Deception,
Persuasion and Insight to Bard (A-F003), Arcana, Intimidation and Medicine
to Lore (A-F014), and Sleight of Hand and Stealth to Half-Elf (A-F026). The user confirmed
Common and Elvish only despite the three Origin Language choices shown.

Page 1 shows Stealth +8 at level 9 and +7 in the older level 8 PDF. Both are one above DEX plus proficiency. The user confirmed A-I006 Nightstalker Rapier accounts for the extra point. At release, DEX +3 and proficiency +4 give **Stealth +7**. Verify that transferring or reloading the deferred item never restores the bonus.
