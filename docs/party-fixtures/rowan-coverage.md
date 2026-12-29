# Rowan source and disposition mapping

S-01a mapping recorded 2026-12-13. This is an authoring record, not a runtime save or a passing acceptance report. Every ID corresponds in order to a row of the [coverage catalog](../PARTY_FEATURE_COVERAGE.md#rowan); duplicate rows, zero quantities, casting sources and preparation markers remain distinct. Source evidence is [Rowan.pdf](../../Assets/GameData/CharacterSheets/PartyReleaseSource/Rowan.pdf), pages shown per row, with hash in [rowan.json](rowan.json).

Selected policy: published **Eberron: Forge of the Artificer (EFotA)** Artificer/Cartographer class mechanics only; 2014 core rules and compatible supplements elsewhere. PHB means Player's Handbook (2014); DMG means Dungeon Master's Guide (2014); MotM means Mordenkainen Presents: Monsters of the Multiverse (2022); TCoE means Tasha's Cauldron of Everything (2020); XGtE means Xanathar's Guide to Everything (2017); EE means Elemental Evil Player's Companion (2015); SACoC means Strixhaven: A Curriculum of Chaos (2021); SAiS means Spelljammer: Adventures in Space (2022); FToD means Fizban's Treasury of Dragons (2021). Original 2024 reference/page labels remain in the catalog; those page numbers must not be reused as 2014 page citations.

Automated/Tracked describe required treatment, not current implementation. All acceptance scenarios below are **pending**. PDF evidence establishes provenance only. Mechanical scenarios require deterministic rule tests, usable UI and host/client agreement; cancellation/rejection must not consume costs. Narrative adjudication must retain a usable owner/DM record, not expose secret information automatically.

## Evidence scenarios

- **SHEET**: persist the named choice/value, recompute its dependent sheet/action values, reload, and enforce owner/DM visibility and editing.
- **CREATE**: create the named effect/item once, enforce level/plan/created-item limits and replacement/expiry, preserve instance identity through reload; selected item effects use their selected older source independently of EFotA creation.
- **ATLAS** checks holder assignment, Awareness and same-plane Positioning. Verify holder targeting restrictions, deny nonholder access, expire old maps on replacement or creator death and synchronize positions.
- **TINKER**: exercise the named charge/drain/transmute/Flash of Genius/Ingenious Movement operation; validate trigger, target and independent use/slot/item budgets, including rejection and rest reset.
- **TRAIT**: exercise the named species/feat effect with its selected limits, eligible checks/targets, expiry and reset; preserve separate Firbolg and class casting sources.
- **ITEM**: save/transfer the named instance and quantity once; equip/unequip or activate its selected effect with prerequisites, attunement, charges and expiry, then verify derived values and reload.
- **TRACK**: preserve the named reference or mundane inventory instance/quantity through edit, authorized transfer and reload; provide owner/DM notes or adjudication workflow for its narrative use. Any derived mechanical effect remains an Automated dependency.
- **ATTACK**: resolve eligible melee/thrown/spell attack hit/miss/critical, range, ability and damage with the selected loadout; spend costs once and show the confirmed animation on peers.
- **SPELL**: for this exact named spell and casting-source row, verify preparation/known-source eligibility, ability, components, costs, targets, attack/save and selected-version effect; test duration/concentration cleanup, rejection, reload and cast/impact/persistent FX. Family-specific check is appended per row. O/P and [R] are retained export markers, not independent grants of eligibility or preparation.
- **RESOLVE**: document a supported source or explicit table decision for this named option before implementation, retain original evidence, and test the resulting mapping; no substitution or exclusion is approved here.

## Features and selected options

| ID | Entry | Selected rules source | Disposition | Parent task | Acceptance evidence |
| --- | --- | --- | --- | --- | --- |
| R-F001 | Core Artificer Traits • EFotA 7 | EFotA Artificer, Core Traits | Automated | S-03a | PDF p. 2; pending SHEET: class proficiencies/HP |
| R-F002 | Spellcasting • EFotA 7 | EFotA Artificer, Spellcasting; selected spell effects below | Automated | C-05a/C-06-R3 | PDF p. 2; pending SPELL: preparation limits and class source |
| R-F003 | Tinker’s Magic • EFotA 8 | EFotA Artificer, Tinker’s Magic | Automated | C-06-R1 | PDF p. 2; pending CREATE: object choices and Mending source |
| R-F004 | 4 / Long Rest • 1 Action | EFotA Tinker’s Magic (continuation) | Automated | C-06-R1 | PDF p. 2; pending CREATE: shared use count, action and reset |
| R-F005 | Replicate Magic Item • EFotA 8 | EFotA Artificer, Replicate Magic Item | Automated | C-06-R1 | PDF p. 2; pending CREATE: five plans/three created items at level 9 |
| R-F006 | Magic Item Plans • EFotA | EFotA Replicate Magic Item, plan selection | Automated | C-06-R1 | PDF p. 2; pending CREATE: legal plan selection and persistence |
| R-F007 | Boots of Elvenkind • DMG-2024 | DMG, Boots of Elvenkind; EFotA plan creation | Automated | C-06-R1/I-03 | PDF p. 2; pending ITEM: stealth effect and no phantom instance from plan |
| R-F008 | Cloak of the Manta Ray • DMG-2024 | DMG, Cloak of the Manta Ray; EFotA plan creation | Automated | C-06-R1/I-03 | PDF p. 2; pending ITEM: hood state, swimming/breathing |
| R-F009 | Goggles of Night • DMG-2024 | DMG, Goggles of Night; EFotA plan creation | Automated | C-06-R1/I-03 | PDF p. 2; pending ITEM: darkvision with and without existing sense |
| R-F010 | Returning Trident • EFotA | EFotA creation, PHB 2014 trident with TCoE Returning Weapon | Automated | C-06-R1/I-03 | PDF p. 2, pending CREATE. Bind the effect to one created trident and remove it with that instance on replacement. |
| R-F011 | Spell-Refueling Ring • EFotA | EFotA creation, TCoE Spell-Refueling Ring | Automated | C-06-R1/I-04 | PDF p. 2, pending CREATE and ITEM. Require worn and attuned state, spend an action to recover one expended slot up to level 3, reject reuse until dawn. |
| R-F012 | Artificer Subclass • EFotA 10 | EFotA Artificer subclass selection | Tracked | S-03a | PDF p. 2; pending TRACK: Cartographer selection; mechanics in following rows |
| R-F013 | Cartographer | EFotA Cartographer | Tracked | S-03a | PDF p. 2; pending TRACK: subclass identity; mechanics in following rows |
| R-F014 | Tools of the Trade • EFotA 20 | EFotA Cartographer, Tools of the Trade | Automated | S-03a/C-06-R1 | PDF p. 2; pending SHEET: tool proficiency and crafting effect |
| R-F015 | Cartographer Spells • EFotA 20 | EFotA Cartographer spell grants; selected spell effects below | Automated | C-05a/C-06-R3 | PDF p. 2; pending SPELL: always-prepared grants separate from discretionary preparations |
| R-F016 | Adventurer's Atlas • EFotA 20 | EFotA Cartographer, Adventurer’s Atlas | Automated | C-06-R2 | PDF p. 2; pending ATLAS: holder assignment and map state |
| R-F017 | Awareness: Special | EFotA Adventurer’s Atlas, Awareness | Automated | C-06-R2 | PDF p. 2; pending ATLAS: awareness only for eligible holders |
| R-F018 | Create Magical Maps: 5 / Long Rest • Special | EFotA Adventurer’s Atlas, Create Magical Maps | Automated | C-06-R2 | PDF p. 2; pending ATLAS: map creation capacity/reset |
| R-F019 | Mapping Magic • EFotA 21 | EFotA Cartographer, Mapping Magic with PHB Faerie Fire | Automated | C-06-R3 | PDF p. 2, pending SPELL. Validate slot-free casts against the shared limited pool and long-rest reset. |
| R-F020 | Portal Jump: Special | EFotA Cartographer, Portal Jump | Automated | C-06-R2 | PDF pp. 2–3, pending ATLAS. Validate visible unoccupied destination, proximity to a holder or self, half-speed movement cost and zero-speed rejection. Preserve the map. |
| R-F021 | Ability Score Improvement • EFotA 10 | EFotA level-4 advancement grant; 2014 feat/ASI effects | Automated | S-03a | PDF p. 3; pending SHEET: recorded choice and contribution ledger, no automatic revised feat bonus |
| R-F022 | Guided Precision • EFotA 21 | EFotA Cartographer, Guided Precision | Automated | C-06-R3 | PDF p. 3, pending TRAIT. Verify the once-per-turn damage bonus and protection against damage breaking Faerie Fire concentration. Test replacement separately. |
| R-F023 | Magic Item Tinker • EFotA 10 | EFotA Artificer, Magic Item Tinker | Automated | C-06-R4 | PDF p. 3; pending TINKER: eligible created items |
| R-F024 | Charge Magic Item: 1 Bonus Action | EFotA Magic Item Tinker, Charge Magic Item | Automated | C-06-R4 | PDF p. 3; pending TINKER: charges, slot and bonus action |
| R-F025 | Drain Magic Item: 1 / Long Rest • 1 Bonus Action | EFotA Magic Item Tinker, Drain Magic Item | Automated | C-06-R4 | PDF p. 3; pending TINKER: destruction/slot recovery and reset |
| R-F026 | Transmute Magic Item: 1 / Long Rest • 1 Action | EFotA Magic Item Tinker, Transmute Magic Item | Automated | C-06-R4 | PDF p. 3; pending TINKER: replace eligible instance without duplication |
| R-F027 | Flash of Genius • EFotA 10 | EFotA Artificer, Flash of Genius | Automated | C-06-R4 | PDF p. 3; pending TINKER: reaction timing and eligible roll |
| R-F028 | 4 / Long Rest • 1 Reaction | EFotA Flash of Genius (continuation) | Automated | C-06-R4 | PDF p. 3; pending TINKER: same pool/reaction, no duplicate resource |
| R-F029 | 8: Ability Score Improvement • EFotA 10 | EFotA level-8 advancement grant; 2014 feat/ASI effects | Automated | S-03a | PDF p. 3; pending SHEET: separate level-8 choice contribution |
| R-F030 | Ingenious Movement • EFotA 21 | EFotA Cartographer, Ingenious Movement | Automated | C-06-R4 | PDF p. 3; pending TINKER: linked teleport and destination validation |
| R-F031 | Special | EFotA Ingenious Movement (continuation) | Automated | C-06-R4 | PDF p. 3; pending TINKER: same reaction, no second cost |
| R-F032 | Ability Score Increases • MotM 5 | MotM character creation, ability increases | Automated | S-03a | PDF p. 3; pending SHEET: ability contribution ledger |
| R-F033 | Increase three scores (+1 / +1 / +1) • | MotM character creation, three-score option | Automated | S-03a | PDF p. 3; pending SHEET: three distinct choices, no double application |
| R-F034 | Languages • MotM 5 | MotM character creation, Languages | Tracked | S-03a/S-06 | PDF p. 3; pending TRACK: selected languages available to owner/DM |
| R-F035 | Creature Type • MotM 15 | MotM Firbolg, Creature Type | Automated | S-03a/C-03a | PDF p. 3; pending TRAIT: type-dependent targeting |
| R-F036 | Size • MotM 15 | MotM Firbolg, Size | Automated | S-03a/C-01a | PDF p. 3; pending TRAIT: size-dependent eligibility |
| R-F037 | Speed • MotM 15 | MotM Firbolg, Speed | Automated | S-03a/C-01a | PDF p. 3; pending TRAIT: base movement and modifiers |
| R-F038 | Firbolg Magic • MotM 15 | MotM Firbolg, Firbolg Magic | Automated | C-06-R5 | PDF p. 3; pending SPELL: independent species cast and slot eligibility |
| R-F039 | Intelligence • | MotM Firbolg Magic ability choice: Intelligence | Automated | C-06-R5 | PDF p. 3; pending SHEET: source-specific ability persisted |
| R-F040 | Hidden Step • MotM 15 | MotM Firbolg, Hidden Step | Automated | C-06-R5 | PDF p. 3; pending TRAIT: bonus action, invisibility termination and reset |
| R-F041 | 4 / Long Rest • 1 Bonus Action | MotM Hidden Step (continuation) | Automated | C-06-R5 | PDF p. 3; pending TRAIT: same pool, no duplicate resource |
| R-F042 | Powerful Build • MotM 15 | MotM Firbolg, Powerful Build | Automated | S-03a/I-01 | PDF p. 3; pending TRAIT: carrying/push/drag/lift eligibility |
| R-F043 | Speech of Beast and Leaf • MotM 15 | MotM Firbolg, Speech of Beast and Leaf | Automated | C-06-R5 | PDF p. 3; pending TRAIT: eligible social check modifier; DM records communication result |
| R-F044 | Special | MotM Speech of Beast and Leaf (continuation) | Automated | C-06-R5 | PDF p. 4; pending TRAIT: same communication/check benefit |
| R-F045 | War Caster • PHB-2024 209 | PHB, War Caster (2014) | Automated | C-06-R5/C-04b | PDF p. 4; pending TRAIT: concentration/somatic/reaction eligibility; omit 2024 ability increase |
| R-F046 | Reactive Spell: 1 Reaction | PHB War Caster opportunity-spell benefit; export label retained | Automated | C-06-R5/C-04b | PDF p. 4; pending TRAIT: selected 2014 trigger and single-target spell validation |
| R-F047 | Martial Weapon Training • PHB-2024 205 | Unresolved by user decision on 2026-12-15 | Unresolved | S-01a/C-06-R5 | PDF p. 4 and score screenshot. Preserve exported DEX +1. Leave final DEX and trident proficiency open without substituting a feat. |
| R-F048 | All Purpose Tool Cantrip • | TCoE, All-Purpose Tool cantrip property | Automated | C-06-R5/I-04 | PDF p. 4; pending SPELL: tool choice/duration/recharge separate from class cantrips |

## Attacks

| ID | Entry | Selected rules source | Disposition | Parent task | Acceptance evidence |
| --- | --- | --- | --- | --- | --- |
| R-A001 | Returning Trident | PHB 2014 trident with TCoE Returning Weapon | Automated | I-03/C-02a/C-02b/V-02a | PDF p. 1; ordinary authored `weapon:trident` 1d6 piercing/STR melee action and dedicated presentation are implemented; +1/thrown/return/versatile riders remain unsupported. Test proficiency separately under R-F047. |
| R-A002 | Ray of Frost | PHB, Ray of Frost (2014); EFotA class source | Automated | C-05b/C-06-R3/V-03a | PDF p. 1; implemented as authored `spell.ray-of-frost` ranged hit/damage with a dedicated frost-ray projectile/impact presentation; speed reduction expiry remains unsupported |
| R-A003 | Unarmed Strike | PHB combat (2014, errata) | Automated | C-02a/V-02a | PDF p. 1; pending ATTACK: unarmed damage and ability, no weapon mastery |

## Items

| ID | Entry | Selected rules source | Disposition | Parent task | Acceptance evidence |
| --- | --- | --- | --- | --- | --- |
| R-I001 | Boots of Elvenkind; quantity 1 | DMG, Boots of Elvenkind | Automated | I-03/I-04 | PDF p. 2; pending ITEM: stealth |
| R-I002 | Ring of Spell Storing; quantity 1 | DMG, Ring of Spell Storing | Automated | I-03/I-04 | PDF p. 2; pending ITEM: stored spell capacity, original caster parameters, store/cast once |
| R-I003 | All-Purpose Tool, +1; quantity 1 | TCoE, All-Purpose Tool +1 | Automated | I-03/I-04/C-06-R5 | PDF p. 2; pending ITEM: held/attuned bonus applies to Artificer spells only; tool proficiency and cantrip source |
| R-I004 | Cloak of the Manta Ray; quantity 1 | DMG, Cloak of the Manta Ray | Automated | I-03/I-04 | PDF p. 2; pending ITEM: hood state, swimming/breathing; no attunement requirement in selected version |
| R-I005 | Returning Trident; quantity 1 | PHB 2014 trident with TCoE Returning Weapon | Automated | I-03/C-06-R1 | PDF p. 2; imported as the equipped ordinary `Trident` action asset; +1 bonus, thrown range, return state and versatile damage remain unsupported. |
| R-I006 | Adventurer’s Map; quantity 1 | EFotA Cartographer, Adventurer’s Atlas (R-F016) | Automated | C-06-R2/I-01 | PDF p. 2 and user confirmation. Pending ATLAS check. Count Rowan among the five and revoke the old set on replacement or creator death. |
| R-I007 | Shield; quantity 1 | PHB, equipment (2014) | Automated | I-03/S-03a | PDF p. 2; pending ITEM: selected armor/weapon properties and equipped loadout |
| R-I008 | Leather; quantity 1 | PHB, equipment (2014) | Automated | I-03/S-03a | PDF p. 2; pending ITEM: selected armor/weapon properties and equipped loadout |
| R-I009 | Breastplate; quantity 1 | PHB, equipment (2014) | Automated | I-03/S-03a | PDF p. 2; pending ITEM: selected armor/weapon properties and equipped loadout |
| R-I010 | Dagger; quantity 1 | PHB, equipment (2014) | Automated | I-03/S-03a | PDF p. 2; pending ITEM: selected armor/weapon properties and equipped loadout |
| R-I011 | Backpack; quantity 1 | PHB, adventuring gear (2014) | Automated | I-01/I-02 | PDF p. 2. Pending. Preserve container contents on transfer and reload without duplicating stacks. |
| R-I012 | Thieves' Tools; quantity 1 | PHB, adventuring gear (2014) | Automated | I-03/S-03a | PDF p. 2; pending ITEM: tool/check eligibility and equipment benefit |
| R-I013 | Rope; quantity 1 | PHB 2014 hempen rope, 50 feet | Automated | I-01/O-06 | PDF p. 2. Transfer separately from R-I020 and verify one coil remains. |
| R-I014 | Navigator's Tools; quantity 1 | PHB, adventuring gear (2014) | Automated | I-03/S-03a | PDF p. 2; pending ITEM: tool/check eligibility and equipment benefit |
| R-I015 | Traveler's Clothes; quantity 1 | PHB, adventuring gear (2014) | Tracked | I-01/I-02 | PDF p. 2; pending TRACK: instance/quantity and narrative use |
| R-I016 | Crowbar; quantity 1 | PHB, adventuring gear (2014) | Automated | I-03/S-03a | PDF p. 2; pending ITEM: tool/check eligibility and equipment benefit |
| R-I017 | Hammer; quantity 1 | PHB, adventuring gear (2014) | Tracked | I-01/I-02 | PDF p. 2. Pending. Preserve quantity and owner notes through transfer and reload. Record uses for DM adjudication. |
| R-I018 | Piton; quantity 10 | PHB, adventuring gear (2014) | Tracked | I-01/I-02 | PDF p. 2. Pending. Preserve quantity and owner notes through transfer and reload. Record uses for DM adjudication. |
| R-I019 | Rations (1 day); quantity 10 | PHB, adventuring gear (2014) | Automated | I-01/I-04 | PDF p. 2. Pending. Consume one ration from the selected stack. Reject empty stacks and preserve other quantities on reload. |
| R-I020 | Rope, Hempen (50 feet); quantity 1 | PHB, adventuring gear (2014) | Automated | I-01/O-06 | PDF p. 2. Pending. Preserve length and instance identity. Check the published break DC for this rope. |
| R-I021 | Tinderbox; quantity 1 | PHB, adventuring gear (2014) | Automated | I-01/I-04 | PDF p. 2. Pending. Apply lighting time for the selected fuel and reject ignition without a valid target. |
| R-I022 | Waterskin; quantity 1 | PHB, adventuring gear (2014) | Automated | I-01/I-04 | PDF p. 2. Pending. Preserve remaining contents on transfer and reload. Reject use when empty. |
| R-I023 | Ring of Spell Storing (attuned); quantity 1 | DMG, Ring of Spell Storing | Automated | I-03/I-04 | PDF p. 2; pending ITEM: stored spell capacity, original caster parameters, store/cast once |
| R-I024 | All-Purpose Tool, +1 (attuned); quantity 1 | TCoE, All-Purpose Tool +1 | Automated | I-03/I-04/C-06-R5 | PDF p. 2; pending ITEM: held/attuned bonus applies to Artificer spells only; tool proficiency and cantrip source |
| R-I025 | Cloak of the Manta Ray (attuned); quantity 1 | DMG, Cloak of the Manta Ray | Automated | I-03/I-04 | PDF p. 2; pending ITEM: hood state, swimming/breathing; no attunement requirement in selected version |

## Spells

| ID | Entry | Selected rules source | Disposition | Parent task | Acceptance evidence |
| --- | --- | --- | --- | --- | --- |
| R-S001 | Ray of Frost; O; Artificer | PHB, Ray of Frost (2014) | Automated | C-05b/C-06-R3/V-03a/V-04a | PDF p. 6; implemented as authored `spell.ray-of-frost` 60 ft cold attack with a dedicated frost-ray projectile/impact presentation; speed reduction remains unsupported |
| R-S002 | True Strike; O; Artificer | PHB, True Strike (2014) | Automated | C-05f/C-06-R3/V-03a/V-04a | PDF p. 6; pending SPELL: 2014 concentration/next-turn advantage; no revised weapon attack or ability substitution |
| R-S003 | Light; O; All Purpose Tool Cantrip | PHB, Light (2014) | Automated | C-05f/C-06-R5/V-03a/V-04a | PDF p. 6; pending SPELL: named utility/reaction/buff effect and ritual/component handling where applicable |
| R-S004 | Mending; P; Tinker’s Magic (Always Prepared) | PHB, Mending (2014) | Automated | C-05f/C-06-R3/V-03a/V-04a | PDF p. 6; pending SPELL: named utility/reaction/buff effect and ritual/component handling where applicable |
| R-S005 | Feather Fall; O; Artificer | PHB, Feather Fall (2014) | Automated | C-05f/C-06-R3/V-03a/V-04a | PDF p. 6; pending SPELL: named utility/reaction/buff effect and ritual/component handling where applicable |
| R-S006 | Sanctuary; O; Artificer | PHB, Sanctuary (2014) | Automated | C-05f/C-06-R3/V-03a/V-04a | PDF p. 6; pending SPELL: named utility/reaction/buff effect and ritual/component handling where applicable |
| R-S007 | Absorb Elements; O; Artificer | EE 150 (2014-compatible supplement) | Automated | C-05f/C-06-R3/V-03a/V-04a | PDF p. 6; pending SPELL: named utility/reaction/buff effect and ritual/component handling where applicable |
| R-S008 | Catapult; O; Artificer | EE 150 (2014-compatible supplement) | Automated | C-05b/C-06-R3/V-03a/V-04a | PDF p. 6; pending SPELL: attack/save result and damage |
| R-S009 | Snare; O; Artificer | XGtE 165 (2014-compatible supplement) | Automated | C-05f/C-06-R3/V-03a/V-04a | PDF p. 6; pending SPELL: named utility/reaction/buff effect and ritual/component handling where applicable |
| R-S010 | Tasha's Caustic Brew; O; Artificer | TCoE 115 (2014-compatible supplement) | Automated | C-05f/C-06-R3/V-03a/V-04a | PDF p. 6; pending SPELL: named utility/reaction/buff effect and ritual/component handling where applicable |
| R-S011 | Faerie Fire; O; Artificer | PHB, Faerie Fire (2014) | Automated | C-05d/C-06-R3/V-03a/V-04a | PDF p. 6; pending SPELL: area placement, per-target outcome and lifetime |
| R-S012 | False Life; O; Artificer | PHB, False Life (2014) | Automated | C-05c/C-06-R3/V-03a/V-04a | PDF p. 6; pending SPELL: healing/temp HP/condition or revival eligibility |
| R-S013 | Purify Food and Drink [R]; O; Artificer | PHB, Purify Food and Drink [R] (2014) | Automated | C-05f/C-06-R3/V-03a/V-04a | PDF p. 6; pending SPELL: named utility/reaction/buff effect and ritual/component handling where applicable |
| R-S014 | Grease; O; Artificer | PHB, Grease (2014) | Automated | C-05d/C-06-R3/V-03a/V-04a | PDF p. 6; pending SPELL: area placement, per-target outcome and lifetime |
| R-S015 | Jump; O; Artificer | PHB, Jump (2014) | Automated | C-05e/C-06-R3/V-03a/V-04a | PDF p. 6; pending SPELL: movement/visibility/transformation or sustained effect cleanup |
| R-S016 | Longstrider; O; Artificer | PHB, Longstrider (2014) | Automated | C-05e/C-06-R3/V-03a/V-04a | PDF p. 6; pending SPELL: movement/visibility/transformation or sustained effect cleanup |
| R-S017 | Cure Wounds; O; Artificer | PHB, Cure Wounds (2014) | Automated | C-05c/C-06-R3/V-03a/V-04a | PDF p. 6; pending SPELL: healing/temp HP/condition or revival eligibility |
| R-S018 | Detect Magic [R]; O; Artificer | PHB, Detect Magic [R] (2014) | Automated | C-05f/C-06-R3/V-03a/V-04a | PDF p. 6; pending SPELL: named utility/reaction/buff effect and ritual/component handling where applicable |
| R-S019 | Disguise Self; O; Artificer | PHB, Disguise Self (2014) | Automated | C-05f/C-06-R3/V-03a/V-04a | PDF p. 6; pending SPELL: named utility/reaction/buff effect and ritual/component handling where applicable |
| R-S020 | Identify [R]; O; Artificer | PHB, Identify [R] (2014) | Automated | C-05f/C-06-R3/V-03a/V-04a | PDF p. 6; pending SPELL: named utility/reaction/buff effect and ritual/component handling where applicable |
| R-S021 | Expeditious Retreat; O; Artificer | PHB, Expeditious Retreat (2014) | Automated | C-05e/C-06-R3/V-03a/V-04a | PDF p. 6; pending SPELL: movement/visibility/transformation or sustained effect cleanup |
| R-S022 | Alarm [R]; O; Artificer | PHB, Alarm [R] (2014) | Automated | C-05f/C-06-R3/V-03a/V-04a | PDF p. 6; pending SPELL: named utility/reaction/buff effect and ritual/component handling where applicable |
| R-S023 | Quick Clothier; O; Artificer | DDBD export history only under 2014 policy | Tracked | S-01a/C-05a | PDF p. 6. Verify absent from preparation and casting lists, with no replacement. |
| R-S024 | Detect Magic; O; Firbolg Magic | PHB, Detect Magic (2014) | Automated | C-05f/C-06-R5/V-03a/V-04a | PDF p. 6; pending SPELL: named utility/reaction/buff effect and ritual/component handling where applicable |
| R-S025 | Detect Magic; P; Firbolg Magic (Always Prepared) | PHB, Detect Magic (2014) | Automated | C-05f/C-06-R5/V-03a/V-04a | PDF p. 6; pending SPELL: named utility/reaction/buff effect and ritual/component handling where applicable |
| R-S026 | Disguise Self; O; Firbolg Magic | PHB, Disguise Self (2014) | Automated | C-05f/C-06-R5/V-03a/V-04a | PDF p. 6; pending SPELL: named utility/reaction/buff effect and ritual/component handling where applicable |
| R-S027 | Disguise Self; P; Firbolg Magic (Always Prepared) | PHB, Disguise Self (2014) | Automated | C-05f/C-06-R5/V-03a/V-04a | PDF p. 6; pending SPELL: named utility/reaction/buff effect and ritual/component handling where applicable |
| R-S028 | Faerie Fire; P; Cartographer Spells (Always Prepared) | PHB, Faerie Fire (2014) | Automated | C-05d/C-06-R3/V-03a/V-04a | PDF p. 6; pending SPELL: area placement, per-target outcome and lifetime; EFotA grant/concentration interaction, no duplicate cast/pool |
| R-S029 | Guiding Bolt; P; Cartographer Spells (Always Prepared) | PHB, Guiding Bolt (2014) | Automated | C-05b/C-06-R3/V-03a/V-04a | PDF p. 6; implemented as authored first-level `4d6` radiant attack at 120 ft with a dedicated radiant-bolt impact presentation; upcasting and the advantage rider remain unsupported |
| R-S030 | Healing Word; P; Cartographer Spells (Always Prepared) | PHB, Healing Word (2014) | Automated | C-05c/C-06-R3/V-03a/V-04a | PDF p. 6; pending SPELL: healing/temp HP/condition or revival eligibility |
| R-S031 | Faerie Fire; P; Mapping Magic (Always Prepared) | PHB, Faerie Fire (2014) | Automated | C-05d/C-06-R3/V-03a/V-04a | PDF p. 6; pending SPELL: area placement, per-target outcome and lifetime; EFotA grant/concentration interaction, no duplicate cast/pool |
| R-S032 | Blur; O; Artificer | PHB, Blur (2014) | Automated | C-05f/C-06-R3/V-03a/V-04a | PDF p. 6; pending SPELL: named utility/reaction/buff effect and ritual/component handling where applicable |
| R-S033 | Invisibility; O; Artificer | PHB, Invisibility (2014) | Automated | C-05e/C-06-R3/V-03a/V-04a | PDF p. 6; pending SPELL: movement/visibility/transformation or sustained effect cleanup |
| R-S034 | Tortoise Shell; O; Artificer | DDBD export history only under 2014 policy | Tracked | S-01a/C-05a | PDF p. 6. Verify absent from preparation and casting lists, with no replacement. |
| R-S035 | Pyrotechnics; O; Artificer | EE 163 (2014-compatible supplement) | Automated | C-05f/C-06-R3/V-03a/V-04a | PDF p. 6; pending SPELL: named utility/reaction/buff effect and ritual/component handling where applicable |
| R-S036 | Skywrite [R]; O; Artificer | EE 165 (2014-compatible supplement) | Automated | C-05f/C-06-R3/V-03a/V-04a | PDF p. 6; pending SPELL: named utility/reaction/buff effect and ritual/component handling where applicable |
| R-S037 | Kinetic Jaunt; O; Artificer | SACoC 37 (2014-compatible supplement) | Automated | C-05e/C-06-R3/V-03a/V-04a | PDF p. 6; pending SPELL: movement/visibility/transformation or sustained effect cleanup |
| R-S038 | Vortex Warp; O; Artificer | SACoC 38 (2014-compatible supplement) | Automated | C-05e/C-06-R3/V-03a/V-04a | PDF p. 6; pending SPELL: movement/visibility/transformation or sustained effect cleanup |
| R-S039 | Air Bubble; O; Artificer | SAiS 22 (2014-compatible supplement) | Automated | C-05f/C-06-R3/V-03a/V-04a | PDF p. 6; pending SPELL: named utility/reaction/buff effect and ritual/component handling where applicable |
| R-S040 | Arcane Vigor; O; Artificer | PHB-2024 242 export history only under 2014 policy | Tracked | S-01a/C-05a | PDF p. 6. Verify absent from preparation and casting lists, with no replacement. |
| R-S041 | Aid; O; Artificer | PHB, Aid (2014) | Automated | C-05c/C-06-R3/V-03a/V-04a | PDF p. 6; pending SPELL: healing/temp HP/condition or revival eligibility |
| R-S042 | Alter Self; O; Artificer | PHB, Alter Self (2014) | Automated | C-05e/C-06-R3/V-03a/V-04a | PDF p. 6; pending SPELL: movement/visibility/transformation or sustained effect cleanup |
| R-S043 | Arcane Lock; O; Artificer | PHB, Arcane Lock (2014) | Automated | C-05f/C-06-R3/V-03a/V-04a | PDF p. 6; pending SPELL: named utility/reaction/buff effect and ritual/component handling where applicable |
| R-S044 | Protection from Poison; O; Artificer | PHB, Protection from Poison (2014) | Automated | C-05c/C-06-R3/V-03a/V-04a | PDF p. 6; pending SPELL: healing/temp HP/condition or revival eligibility |
| R-S045 | Rope Trick; O; Artificer | PHB, Rope Trick (2014) | Automated | C-05f/C-06-R3/V-03a/V-04a | PDF p. 6; pending SPELL: named utility/reaction/buff effect and ritual/component handling where applicable |
| R-S046 | Levitate; O; Artificer | PHB, Levitate (2014) | Automated | C-05e/C-06-R3/V-03a/V-04a | PDF p. 7; pending SPELL: movement/visibility/transformation or sustained effect cleanup |
| R-S047 | See Invisibility; O; Artificer | PHB, See Invisibility (2014) | Automated | C-05f/C-06-R3/V-03a/V-04a | PDF p. 7; pending SPELL: named utility/reaction/buff effect and ritual/component handling where applicable |
| R-S048 | Lesser Restoration; O; Artificer | PHB, Lesser Restoration (2014) | Automated | C-05c/C-06-R3/V-03a/V-04a | PDF p. 7; pending SPELL: healing/temp HP/condition or revival eligibility |
| R-S049 | Magic Mouth [R]; O; Artificer | PHB, Magic Mouth [R] (2014) | Automated | C-05f/C-06-R3/V-03a/V-04a | PDF p. 7; pending SPELL: named utility/reaction/buff effect and ritual/component handling where applicable |
| R-S050 | Magic Weapon; O; Artificer | PHB, Magic Weapon (2014) | Automated | C-05f/C-06-R3/V-03a/V-04a | PDF p. 7; pending SPELL: named utility/reaction/buff effect and ritual/component handling where applicable |
| R-S051 | Continual Flame; O; Artificer | PHB, Continual Flame (2014) | Automated | C-05f/C-06-R3/V-03a/V-04a | PDF p. 7; pending SPELL: named utility/reaction/buff effect and ritual/component handling where applicable |
| R-S052 | Spider Climb; O; Artificer | PHB, Spider Climb (2014) | Automated | C-05e/C-06-R3/V-03a/V-04a | PDF p. 7; pending SPELL: movement/visibility/transformation or sustained effect cleanup |
| R-S053 | Darkvision; O; Artificer | PHB, Darkvision (2014) | Automated | C-05f/C-06-R3/V-03a/V-04a | PDF p. 7; pending SPELL: named utility/reaction/buff effect and ritual/component handling where applicable |
| R-S054 | Heat Metal; O; Artificer | PHB, Heat Metal (2014) | Automated | C-05e/C-06-R3/V-03a/V-04a | PDF p. 7; pending SPELL: movement/visibility/transformation or sustained effect cleanup |
| R-S055 | Dragon's Breath; O; Artificer | XGtE, Dragon's Breath (2017) | Automated | C-05b/C-06-R3/V-03a/V-04a | PDF p. 7; pending SPELL: attack/save result and damage |
| R-S056 | Enhance Ability; O; Artificer | PHB, Enhance Ability (2014) | Automated | C-05f/C-06-R3/V-03a/V-04a | PDF p. 7; pending SPELL: named utility/reaction/buff effect and ritual/component handling where applicable |
| R-S057 | Enlarge/Reduce; O; Artificer | PHB, Enlarge/Reduce (2014) | Automated | C-05e/C-06-R3/V-03a/V-04a | PDF p. 7; pending SPELL: movement/visibility/transformation or sustained effect cleanup |
| R-S058 | Web; O; Artificer | PHB, Web (2014) | Automated | C-05d/C-06-R3/V-03a/V-04a | PDF p. 7; pending SPELL: area placement, per-target outcome and lifetime |
| R-S059 | Homunculus Servant [R]; O; Artificer | EFotA 21 export history only under 2014 policy | Tracked | S-01a/C-05a | PDF p. 7. Verify absent from preparation and casting lists, with no replacement. |
| R-S060 | Conjure Tools; O; Artificer | DDBD export history only under 2014 policy | Tracked | S-01a/C-05a | PDF p. 7. Verify absent from preparation and casting lists, with no replacement. |
| R-S061 | Locate Object; P; Cartographer Spells (Always Prepared) | PHB, Locate Object (2014) | Automated | C-05f/C-06-R3/V-03a/V-04a | PDF p. 7; pending SPELL: named utility/reaction/buff effect and ritual/component handling where applicable |
| R-S062 | Mind Spike; P; Cartographer Spells (Always Prepared) | XGtE, Mind Spike (2017) | Automated | C-05b/C-06-R3/V-03a/V-04a | PDF p. 7; pending SPELL: attack/save result and damage |
| R-S063 | Water Breathing [R]; O; Artificer | PHB, Water Breathing [R] (2014) | Automated | C-05f/C-06-R3/V-03a/V-04a | PDF p. 7; pending SPELL: named utility/reaction/buff effect and ritual/component handling where applicable |
| R-S064 | Dispel Magic; O; Artificer | PHB, Dispel Magic (2014) | Automated | C-05f/C-06-R3/V-03a/V-04a | PDF p. 7; pending SPELL: named utility/reaction/buff effect and ritual/component handling where applicable |
| R-S065 | Blink; O; Artificer | PHB, Blink (2014) | Automated | C-05e/C-06-R3/V-03a/V-04a | PDF p. 7; pending SPELL: movement/visibility/transformation or sustained effect cleanup |
| R-S066 | Tiny Servant; O; Artificer | XGtE 168 (2014-compatible supplement) | Automated | C-05f/C-06-R3/V-03a/V-04a | PDF p. 7; pending SPELL: named utility/reaction/buff effect and ritual/component handling where applicable |
| R-S067 | Flame Arrows; O; Artificer | EE 156 (2014-compatible supplement) | Automated | C-05f/C-06-R3/V-03a/V-04a | PDF p. 7; pending SPELL: named utility/reaction/buff effect and ritual/component handling where applicable |
| R-S068 | Catnap; O; Artificer | XGtE 151 (2014-compatible supplement) | Automated | C-05f/C-06-R3/V-03a/V-04a | PDF p. 7; pending SPELL: named utility/reaction/buff effect and ritual/component handling where applicable |
| R-S069 | Intellect Fortress; O; Artificer | TCoE 107 (2014-compatible supplement) | Automated | C-05f/C-06-R3/V-03a/V-04a | PDF p. 7; pending SPELL: named utility/reaction/buff effect and ritual/component handling where applicable |
| R-S070 | Ashardalon's Stride; O; Artificer | FToD 19 (2014-compatible supplement) | Automated | C-05e/C-06-R3/V-03a/V-04a | PDF p. 7; pending SPELL: movement/visibility/transformation or sustained effect cleanup |
| R-S071 | Protection from Energy; O; Artificer | PHB, Protection from Energy (2014) | Automated | C-05f/C-06-R3/V-03a/V-04a | PDF p. 7; pending SPELL: named utility/reaction/buff effect and ritual/component handling where applicable |
| R-S072 | Fly; O; Artificer | PHB, Fly (2014) | Automated | C-05e/C-06-R3/V-03a/V-04a | PDF p. 7; pending SPELL: movement/visibility/transformation or sustained effect cleanup |
| R-S073 | Glyph of Warding; O; Artificer | PHB, Glyph of Warding (2014) | Automated | C-05d/C-06-R3/V-03a/V-04a | PDF p. 7; pending SPELL: area placement, per-target outcome and lifetime |
| R-S074 | Revivify; O; Artificer | PHB, Revivify (2014) | Automated | C-05c/C-06-R3/V-03a/V-04a | PDF p. 7; pending SPELL: healing/temp HP/condition or revival eligibility |
| R-S075 | Create Food and Water; O; Artificer | PHB, Create Food and Water (2014) | Automated | C-05f/C-06-R3/V-03a/V-04a | PDF p. 7; pending SPELL: named utility/reaction/buff effect and ritual/component handling where applicable |
| R-S076 | Haste; O; Artificer | PHB, Haste (2014) | Automated | C-05f/C-06-R3/V-03a/V-04a | PDF p. 7; pending SPELL: named utility/reaction/buff effect and ritual/component handling where applicable |
| R-S077 | Elemental Weapon; O; Artificer | PHB, Elemental Weapon (2014) | Automated | C-05f/C-06-R3/V-03a/V-04a | PDF p. 7; pending SPELL: named utility/reaction/buff effect and ritual/component handling where applicable |
| R-S078 | Water Walk [R]; O; Artificer | PHB, Water Walk [R] (2014) | Automated | C-05f/C-06-R3/V-03a/V-04a | PDF p. 7; pending SPELL: named utility/reaction/buff effect and ritual/component handling where applicable |
| R-S079 | Call Lightning; P; Cartographer Spells (Always Prepared) | PHB, Call Lightning (2014) | Automated | C-05d/C-06-R3/V-03a/V-04a | PDF p. 7; pending SPELL: area placement, per-target outcome and lifetime |
| R-S080 | Clairvoyance; P; Cartographer Spells (Always Prepared) | PHB, Clairvoyance (2014) | Automated | C-05f/C-06-R3/V-03a/V-04a | PDF p. 7; pending SPELL: named utility/reaction/buff effect and ritual/component handling where applicable |

## Visual source review, 2026-12-15

Pages 1–4 and 6 of the retained sheet establish these limits on reconciliation.

- Page 1 lists Navigator's Tools, Vehicles (Water), Athletics and Perception. It gives the background name but does not attribute these proficiencies to specific grants. Page 3 selects the three-score species increase. Page 4 lists two revised feat increases without identifying the scores raised. Keep exported scores and martial proficiency separate from release calculations until the choices are established.
- Page 2 lists five plans. Boots, cloak and trident also appear in inventory. This overlap alone cannot establish who created them. The inventory lists two different rope weights, 5 lb and 10 lb. Preserve both rows. The attunement panel names the tool, cloak and Ring of Spell Storing. No equipped armor or held item flag is visible.
- Page 2 gives DC 16/+8. Page 6 gives DC 17/+9 and page 1 shows Ray of Frost at +9. Check both states with the tool held and released. The displayed totals alone cannot establish which hand is free.
- Pages 2–3 identify movement as the Portal Jump cost. Map replacement and expiry have separate triggers. Guided Precision supplies the damage-related concentration protection. Mapping Magic supplies the limited casts.

## Selected item sources and conditional checks

The five plans on page 2 use EFotA for creation, limits and expiry. For the
two EFotA-labeled plans the [local 2014-era Artificer source](../../Assets/GameData/Rulesets/DnD5e/classes/source/artificer.txt)
provides the corresponding TCoE effects under Returning Weapon and Spell-Refueling Ring.
The first applies to a thrown weapon and the sheet names the trident explicitly.
The ring uses an action and resets at dawn. The legacy infusion progression
does not apply. The inventory's Ring of Spell Storing remains a separate item.

Use the [2014 equipment tables](https://www.dndbeyond.com/sources/dnd/basic-rules-2014/equipment)
and the [All-Purpose Tool description](https://www.dndbeyond.com/posts/1354-artificer-201-the-best-magic-items-for-artificers)
for these pending checks. All examples use exported scores. Recalculate after
ability reconciliation.

| State | Expected result |
| --- | --- |
| DEX 18, leather | AC 15 alone or 17 with shield |
| DEX 18, breastplate | AC 16 alone or 18 with shield |
| STR 15, Returning Trident | +3 to hit before proficiency, +7 if proficient. One-handed or thrown damage 1d6+3, two-handed melee 1d8+3. Thrown range 20/60 ft. |
| Shield in use | No two-handed trident damage. With the trident in the other hand, the tool cannot also be held. |
| INT 19, proficiency +4 | Artificer DC 16 and +8 normally, DC 17 and +9 when holding the attuned +1 tool. Firbolg casting stays at its own source values. |

The older campaign note describes a level-8 Battle Smith with Wayfarer background.
Use the retained level-9 Cartographer sheet for this release. Page 5 confirms
Medium size. The [local Sailor record](../../Assets/GameData/Rulesets/DnD5e/backgrounds/Sailor.txt)
does not identify the Baldur's Gate feature choice. Check Ship's Passage versus
Smuggler's Sense from *Baldur's Gate: Descent into Avernus* before binding it.

## Confirmed starting state, 2026-12-15

The user confirmed three created items. Link R-F007 to R-I001 (boots),
R-F008 to R-I004 (cloak) and R-F010 to R-I005 (trident). The goggles and
Spell-Refueling Ring are plans only. R-I002 is the separate Ring of Spell Storing.
R-I023–025 refer back to R-I002, R-I003 and R-I004 respectively. The 2014 cloak
does not require an attunement slot.

The user selected breastplate, shield and trident with the tool stowed.
Keep leather unequipped. AC is 18 with either DEX 17 or 18. Start at Artificer
DC 16/+8. Swapping the trident for the attuned tool yields DC 17/+9.
Test that stowing the tool restores the baseline and does not change Firbolg Magic.

The [score calculation screenshot](rowan-score-calculations.png) resolves the
exported increases. Apply the Firbolg choices once to the base scores.

| Score | Base | Firbolg | Revised feat in export | Export | Before unresolved feat |
| --- | ---: | ---: | --- | ---: | ---: |
| STR | 14 | +1 | — | 15 | 15 |
| DEX | 17 | 0 | Martial Weapon Training +1 | 18 | 17 |
| CON | 15 | +1 | — | 16 | 16 |
| INT | 17 | +1 | War Caster +1 | 19 | 18 |
| WIS | 12 | 0 | — | 12 | 12 |
| CHA | 12 | 0 | — | 12 | 12 |

2014 War Caster leaves INT at 18 with a +4 modifier. The user explicitly left
R-F047 unresolved. DEX 17 is an intermediate value. Keep the final Dexterity,
initiative, Dexterity checks and trident proficiency open. Check trident behavior
in both proficiency states without inferring proficiency from the exported +7.

## Atlas acceptance

On 2026-12-15 the user confirmed that all five PCs carry one active map each.
The [Rowan fixture](rowan.json) links the set to the five existing inventory
rows under `releaseTarget.startingAtlas`. Each ID refers to one item already
listed on that recipient's sheet. Apateon's historical A-I012 creates nothing.
The set is separate from Replicate Magic Item and its three created items.

Pending C-06-R2 scenarios from Rowan's PDF pp. 2–3, using the host and five
players. Check each recipient and a nonholder actor independently.

- **Creation and expiry.** After a long rest, check the tool and touch requirements,
  at least two willing recipients and the five-recipient limit. Rowan may be one.
  Reject an invalid request without changing the set. A new valid set or Rowan's
  death ends the old set. Rest alone does not destroy the maps.
- **Awareness.** On initiative, add one independently rolled d4 per eligible
  carrier, including Rowan. Keep the saved initiative modifier unchanged. Verify
  no bonus for a nonholder or expired map. The current `EncounterTurnOrderService`
  rolls a d20 plus a supplied modifier, so this extra die still needs implementation.
- **Positioning.** Show other carriers' positions on the same plane only. A player
  without a map must receive no Atlas position data. Check a holder losing access
  and rejoining. For an effect that requires seeing the target, test another holder
  within range despite sight or cover restrictions. Reject an out-of-range target.
- **Portal Jump.** Only Rowan receives this ability. With speed 30 ft, spend 15 ft
  for a visible, unoccupied destination within 10 ft of Rowan or within 5 ft of a
  map holder who is within 30 ft of Rowan. Test both boundaries, zero speed,
  insufficient movement and an occupied destination. Rejections spend nothing.
  Keep the map after the jump.

The host must resolve the current actor and carried map for each check. Initial
fixture assignments alone cannot authorize later access. Verify all clients agree
on public outcomes without revealing private map data.

## Page 1 proficiency checks

CON/INT saves agree with Artificer. R-F014 names Calligrapher's Supplies
and Cartographer's Tools. The user confirmed Athletics, Perception,
Navigator's Tools and water vehicles from Sailor – Baldur's Gate. Artificer
grants Investigation, Sleight of Hand, Mason's Tools, Thieves' Tools and
Tinker's Tools. The user confirmed the two R-F014 grants above. Keep the exact Sailor feature open.
The [local Sailor file](../../Assets/GameData/Rulesets/DnD5e/backgrounds/Sailor.txt)
is a comparison for grants only. Page 1 lists Common and Goblin. Keep the martial weapons entry,
initiative +4 and DEX save +4 as export evidence only. Before R-F047 the
DEX modifier is +3. Do not fix release initiative or trident proficiency.

## Open reconciliation

1. Martial Weapon Training remains unresolved. Keep Quick Clothier, Tortoise Shell, Arcane Vigor, Homunculus Servant and Conjure Tools as export history only. The class exception does not include the EFotA spell. No replacement or infusion is granted. Relevant publication evidence: [published EFotA source](https://www.dndbeyond.com/sources/dnd/efota), [Homunculus Servant spell entry](https://www.dndbeyond.com/spells/3107729-homunculus-servant), and [Drops spell index](https://dnd2024.wikidot.com/spell%3Adrops). UA search results are not selected rules.
2. The user confirmed R-I013 and R-I020 are separate 50-foot hempen ropes. Preserve 5 lb and 10 lb as exported evidence. Apply the same 2014 gear definition to each.
3. Confirm hood state before applying the [2014 Cloak of the Manta Ray](https://www.dndbeyond.com/magic-items/4609-cloak-of-the-manta-ray) swimming and breathing benefits.
4. Leave the exact Sailor - Baldur's Gate feature open per user direction.
5. Preserve O/P and repeated Firbolg, Cartographer and Mapping Magic entries. C-05a must enumerate the legal level-9 preparation catalog, retain separate species and tool sources and avoid duplicate resource grants.

Validation: mapping row counts are checked against catalog order and names; no gameplay, UI or multiplayer acceptance was run for this documentation work.
