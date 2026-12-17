# Gideon source and coverage mapping

Mapped 2026-12-13 for S-01a. This companion maps every feature, attack, item and spell row in the [catalog](../PARTY_FEATURE_COVERAGE.md), in original order within each kind. IDs retain duplicates; they do not create extra inventory or resources. Source evidence: [Gideon.pdf](../../Assets/GameData/CharacterSheets/PartyReleaseSource/Gideon.pdf), hash in [fixture](gideon.json). Export reference/page labels remain in the catalog. Selected PHB and DMG sources mean their **2014 editions**; TCoE and XGtE are compatible supplements. No revised core rules are selected.

Disposition is the intended release treatment, never a passing implementation result. All behavioral acceptance below is **pending**. The PDF page establishes provenance only. Each row's concrete check also requires these evidence conditions:

- FEATURE/ATTACK/ITEM/SPELL: focused deterministic rule tests, rejected/cancelled requests spend nothing, usable UI, and host/client state agreement. Attack/spell presentation must be inspected.
- SPELL: validate this row's casting source, ability, preparation/known status, components, cost, targets, scaling and duration/concentration; save/reload source state and inspect FX. O/P markers are retained snapshots, not a frozen preparation list.
- TRACK: usable owner/DM sheet or inventory reference, authorized edit/transfer as applicable, save/reload and private-data visibility checks. Tracking does not replace mechanical effects.
- INERT: inventory record may persist; verify no bonus, cast, charge or effect is granted by the deferred source.
- RESOLVE: record the source/choice decision and its fixture consequences before implementation, then add behavior acceptance; not an exclusion from release.

| ID | Entry | Selected rules source | Disposition | Parent task | Acceptance evidence |
| --- | --- | --- | --- | --- | --- |
| G-F001 | Hit Points • PHB 84 | PHB 2014 Paladin | Automated | S-03a/S-04a | Gideon.pdf p. 2; pending FEATURE: level-9 HP and hit dice; damage/rest |
| G-F002 | Proficiencies • PHB 84 | PHB 2014 Paladin | Automated | S-03a | Gideon.pdf p. 2; pending FEATURE: selected save, skill, weapon and armor proficiencies |
| G-F003 | Divine Sense • PHB 84 | PHB 2014 Divine Sense | Automated | C-06-G2 | Gideon.pdf p. 2; pending FEATURE: action, eligible detection, use and long-rest reset |
| G-F004 | 5 / Long Rest • 1 Action | PHB 2014 Divine Sense (continuation) | Automated | C-06-G2 | Gideon.pdf p. 2; pending FEATURE: same pool as G-F003; reconcile 1 + Charisma modifier |
| G-F005 | Lay on Hands • PHB 84 | PHB 2014 Lay on Hands | Automated | C-06-G2 | Gideon.pdf p. 2; pending FEATURE: touch, heal/cure choice and pool debit |
| G-F006 | Lay on Hands Pool: 45 / Long Rest • 1 Action | PHB 2014 Lay on Hands (continuation) | Automated | C-06-G2 | Gideon.pdf p. 2; pending FEATURE: same 45-point pool as G-F005; long-rest reset |
| G-F007 | Additional Paladin Spells • TCoE 52 | TCoE 52; Additional Paladin Spells | Automated | C-05a | Gideon.pdf p. 2; pending FEATURE: expanded legal preparation choices |
| G-F008 | Fighting Style • PHB 84 | PHB 2014 Fighting Style | Automated | C-06-G1/S-03a | Gideon.pdf p. 2; pending FEATURE: persist Dueling choice and apply to eligible loadout |
| G-F009 | Dueling • PHB | PHB 2014 Dueling | Automated | C-06-G1 | Gideon.pdf p. 2; pending FEATURE: one-handed melee weapon eligibility and damage modifier |
| G-F010 | Spellcasting • PHB 84 | PHB 2014 Paladin Spellcasting | Automated | C-05a | Gideon.pdf p. 2; pending FEATURE: Charisma, preparation count, slots and oath exceptions |
| G-F011 | Divine Smite • PHB 85 | PHB 2014 Divine Smite class feature | Automated | C-06-G1 | Gideon.pdf p. 2; pending FEATURE: optional slot expenditure after eligible hit; critical and creature treatment |
| G-F012 | Special | PHB 2014 Divine Smite (continuation) | Automated | C-06-G1 | Gideon.pdf p. 2; pending FEATURE: same hit trigger as G-F011, not a bonus-action spell |
| G-F013 | Harness Divine Power • TCoE 53 | TCoE 53; Harness Divine Power | Automated | C-06-G2 | Gideon.pdf p. 2; pending FEATURE: Channel Divinity cost, limited uses, eligible slot recovery |
| G-F014 | 2 / Long Rest • 1 Bonus Action | TCoE 53; Harness Divine Power (continuation) | Automated | C-06-G2 | Gideon.pdf p. 2; pending FEATURE: same two-use long-rest limit as G-F013; bonus action |
| G-F015 | Divine Health • PHB 85 | PHB 2014 Divine Health | Automated | C-03a/C-06-G3 | Gideon.pdf p. 2; pending FEATURE: disease immunity on eligible effects |
| G-F016 | Sacred Oath • PHB 85 | PHB 2014 Sacred Oath | Tracked | S-03a | Gideon.pdf p. 2; pending TRACK: persist Redemption choice |
| G-F017 | Oath of Redemption | XGtE 39; Oath of Redemption | Tracked | S-03a | Gideon.pdf p. 2; pending TRACK: persist oath reference and linked features |
| G-F018 | Channel Divinity: 1 / Short Rest • 1 Action | PHB 2014 Channel Divinity; XGtE Redemption options | Automated | C-06-G2 | Gideon.pdf p. 2; pending FEATURE: shared pool and short-rest reset; cost comes from chosen option |
| G-F019 | Oath Spells • XGtE 39 | XGtE 39; Oath Spells | Automated | C-05a | Gideon.pdf p. 2; pending FEATURE: oath list always prepared without consuming normal preparation count |
| G-F020 | Channel Divinity • XGtE 39 | XGtE 39; Redemption Channel Divinity | Automated | C-06-G2 | Gideon.pdf p. 2; pending FEATURE: both options share one pool; action type is option-specific |
| G-F021 | Channel Divinity: Emissary of Peace: 1 Bonus Action | XGtE 39; Emissary of Peace | Automated | C-06-G2 | Gideon.pdf p. 2; pending FEATURE: bonus action, Persuasion benefit and expiry |
| G-F022 | Channel Divinity: Rebuke the Violent: 1 Reaction | XGtE 39; Rebuke the Violent | Automated | C-06-G3/C-04b | Gideon.pdf p. 2; pending FEATURE: reaction trigger, eligible attacker, save and damage flow |
| G-F023 | Martial Versatility • TCoE 53 | TCoE 53; Martial Versatility | Tracked | S-03a | Gideon.pdf p. 2; pending TRACK: record Dueling and level-up-only replacement restriction; leveling out of scope |
| G-F024 | Ability Score Improvement • PHB 85 | PHB 2014 Ability Score Improvement | Automated | S-03a | Gideon.pdf p. 2; pending FEATURE: Shield Master at Paladin 4 and +2 CHA at Paladin 8. Recalculate once |
| G-F025 | Extra Attack • PHB 85 | PHB 2014 Extra Attack | Automated | C-06-G1/C-01a | Gideon.pdf p. 2; pending FEATURE: two attacks within one Attack action |
| G-F026 | 1 Action | PHB 2014 Extra Attack (continuation) | Automated | C-06-G1/C-01a | Gideon.pdf p. 2; pending FEATURE: same Attack action as G-F025, not a second action |
| G-F027 | Aura of Protection • PHB 85 | PHB 2014 Aura of Protection | Automated | C-06-G3 | Gideon.pdf p. 2; pending FEATURE: range, consciousness, Charisma and allied saves |
| G-F028 | Aura of the Guardian • XGtE 39 | XGtE 39; Aura of the Guardian | Automated | C-06-G3/C-04b | Gideon.pdf p. 2; pending FEATURE: reaction eligibility and transferred damage |
| G-F029 | 1 Reaction | XGtE 39; Aura of the Guardian (continuation) | Automated | C-06-G3/C-04b | Gideon.pdf p. 2; pending FEATURE: same reaction as G-F028 |
| G-F030 | Languages • BR 31 | PHB 2014 / Basic Rules Variant Human | Tracked | S-03a/S-06 | Gideon.pdf p. 3; pending TRACK: page 1 and user confirm Common only. Do not auto-fill an extra language |
| G-F031 | Ability Score Increase • BR 31 | PHB 2014 / Basic Rules Variant Human | Automated | S-03a | Gideon.pdf p. 3; pending FEATURE: +1 CON and +1 CHA, each applied once |
| G-F032 | Skills • BR 31 | PHB 2014 / Basic Rules Variant Human | Automated | S-03a | Gideon.pdf p. 3; pending FEATURE: selected skill proficiency without duplicate bonuses |
| G-F033 | Feat • BR 31 | PHB 2014 / Basic Rules Variant Human feat choice | Automated | S-03a | Gideon.pdf p. 3; pending FEATURE: grant G-F037 once from Variant Human |
| G-F034 | Shield Master • PHB 170 | PHB 2014 Shield Master | Automated | C-06-G3 | Gideon.pdf p. 3; pending FEATURE: shield eligibility, shove timing and Dexterity-save benefits |
| G-F035 | Shield Master Shove: 1 Bonus Action | PHB 2014 Shield Master shove | Automated | C-06-G3/C-01a | Gideon.pdf p. 3; pending FEATURE: eligible Attack action and bonus-action shove |
| G-F036 | Shield Master Evasion: 1 Reaction | PHB 2014 Shield Master evasion | Automated | C-06-G3/C-04b | Gideon.pdf p. 3; pending FEATURE: reaction on eligible successful Dexterity save |
| G-F037 | Heavy Armor Master • PHB 167 | PHB 2014 Heavy Armor Master | Automated | C-06-G3/S-03a | Gideon.pdf p. 3; pending FEATURE: heavy armor and eligible nonmagical damage; ability increase |
| G-A001 | Father's Short Sword | PHB 2014 shortsword, custom display name | Automated | S-01a/I-03/C-02a | Gideon.pdf p. 1. Verify attack uses G-I012 once when equipped and disappears when transferred. |
| G-A002 | Javelin | PHB 2014 Javelin | Automated | I-03/C-02a/C-02b/V-02 | Gideon.pdf p. 1; pending ATTACK: equipped hit/miss/critical, damage, budget and readable animation |
| G-A003 | Longsword, +2 | DMG 2014 Weapon +2; PHB 2014 Longsword | Automated | I-03/C-02a/V-02 | Gideon.pdf p. 1; pending ATTACK: equipped hit/miss/critical, damage, budget and readable animation |
| G-A004 | Unarmed Strike | PHB 2014 Unarmed Strike | Automated | I-03/C-02a/V-02 | Gideon.pdf p. 1; pending ATTACK: equipped hit/miss/critical, damage, budget and readable animation |
| G-I001 | Boots of Elvenkind; qty 1 | DMG 2014 Boots of Elvenkind | Automated | I-03/S-03a | Gideon.pdf p. 2; pending ITEM: silent steps and eligible Stealth advantage |
| G-I002 | Umbral Gauntlets; qty 1 | User-confirmed homebrew deferral; no active rules effect | Deferred | I-01/S-01a | Gideon.pdf p. 2; pending INERT |
| G-I003 | Spellguard Shield; qty 1 | DMG 2014 Spellguard Shield | Automated | I-03/C-03a | Gideon.pdf p. 2; pending ITEM: attunement, equipped shield AC, spell/magical-effect saving throw advantage and spell attack disadvantage |
| G-I004 | Adamantine Plate; qty 1 | DMG 2014 Adamantine Armor + PHB 2014 Plate | Automated | I-03/C-03a | Gideon.pdf p. 2; pending ITEM: plate AC/loadout and incoming critical treated as normal hit |
| G-I005 | Longsword, +2; qty 1 | DMG 2014 Weapon +2 + PHB 2014 Longsword | Automated | I-03/C-02a | Gideon.pdf p. 2; pending ITEM: attack/damage bonus and one/two-handed damage |
| G-I006 | Flamebearer’s Amulet; qty 1 | User-confirmed homebrew deferral; no active rules effect | Deferred | I-01/S-01a | Gideon.pdf p. 2; pending INERT |
| G-I007 | Vronti’s Whip; qty 1 | User-confirmed homebrew deferral; no active rules effect | Deferred | I-01/S-01a | Gideon.pdf p. 2; pending INERT |
| G-I008 | Adventurer’s Map; qty 1 | EFotA Cartographer, Adventurer’s Atlas (R-F016) | Automated | C-06-R2/I-01 | Gideon.pdf p. 2 and user confirmation. Pending [ATLAS](rowan-coverage.md#atlas-acceptance) check. Verify same-plane holder positions and loss of access when no longer carrying the map. |
| G-I009 | Shield; qty 1 | PHB 2014 Equipment: Shield | Automated | I-03/C-02a/S-03a | Gideon.pdf p. 2; pending ITEM: equipped eligibility, AC or attack properties and derived totals |
| G-I010 | Longsword; qty 1 | PHB 2014 Equipment: Longsword | Automated | I-03/C-02a/S-03a | Gideon.pdf p. 2; pending ITEM: equipped eligibility, AC or attack properties and derived totals |
| G-I011 | Javelin; qty 5 | PHB 2014 Equipment: Javelin | Automated | I-03/C-02a/S-03a | Gideon.pdf p. 2; pending ITEM: equipped eligibility, AC or attack properties and derived totals |
| G-I012 | Father's Short Sword; qty 1 | PHB 2014 shortsword | Automated | S-01a/I-03/C-02a | Gideon.pdf p. 2. Preserve family name on one ordinary item through reload, with no extra effect. |
| G-I013 | Backpack; qty 1 | PHB 2014 Equipment: Backpack | Automated | I-01/I-02 | Gideon.pdf p. 2. Pending. Preserve container contents on transfer and reload without duplicating stacks. |
| G-I014 | Clothes, Fine; qty 1 | PHB 2014 Equipment: Clothes, Fine | Tracked | I-01/I-02 | Gideon.pdf p. 2; pending TRACK: preserve quantity/instance, contents or consumption record and transfer/save/reload |
| G-I015 | Signet Ring; qty 1 | PHB 2014 Equipment: Signet Ring | Tracked | I-01/I-02 | Gideon.pdf p. 2; pending TRACK: preserve quantity/instance, contents or consumption record and transfer/save/reload |
| G-I016 | Holy Symbol; qty 1 | PHB 2014 Equipment: Holy Symbol | Automated | I-01/I-03/I-04/O-02 | Gideon.pdf p. 2; pending ITEM: preserve instance and exercise applicable focus, light/fuel, tool or object interaction |
| G-I017 | Hooded Lantern; qty 1 | PHB 2014 Equipment: Hooded Lantern | Automated | I-01/I-03/I-04/O-02 | Gideon.pdf p. 2; pending ITEM: preserve instance and exercise applicable focus, light/fuel, tool or object interaction |
| G-I018 | Potion of Healing; qty 3 | PHB 2014 / DMG 2014 Potion of Healing | Automated | I-04/S-04a | Gideon.pdf p. 2; pending ITEM: action, healing roll and consume one instance |
| G-I019 | Standard Cultist Mask; qty 2 | Supplied campaign item; narrative record only, no mechanics specified | Tracked | I-01/I-02/S-06 | Gideon.pdf p. 2; pending TRACK: persist name, quantity, private text and owner/DM access; any claimed effect needs reconciliation |
| G-I020 | Gold Cultist Mask; qty 1 | Supplied campaign item; narrative record only, no mechanics specified | Tracked | I-01/I-02/S-06 | Gideon.pdf p. 2; pending TRACK: persist name, quantity, private text and owner/DM access; any claimed effect needs reconciliation |
| G-I021 | Bedroll; qty 1 | PHB 2014 Equipment: Bedroll | Tracked | I-01/I-02 | Gideon.pdf p. 2; pending TRACK: preserve quantity/instance, contents or consumption record and transfer/save/reload |
| G-I022 | Mess Kit; qty 1 | PHB 2014 Equipment: Mess Kit | Tracked | I-01/I-02 | Gideon.pdf p. 2; pending TRACK: preserve quantity/instance, contents or consumption record and transfer/save/reload |
| G-I023 | Letter from Icarion; qty 1 | Supplied campaign item; narrative record only, no mechanics specified | Tracked | I-01/I-02/S-06 | Gideon.pdf p. 2; pending TRACK: persist name, quantity, private text and owner/DM access; any claimed effect needs reconciliation |
| G-I024 | Letter from Ironhawk; qty 1 | Supplied campaign item; narrative record only, no mechanics specified | Tracked | I-01/I-02/S-06 | Gideon.pdf p. 2; pending TRACK: persist name, quantity, private text and owner/DM access; any claimed effect needs reconciliation |
| G-I025 | Rations (1 day); qty 10 | PHB 2014 Equipment: Rations (1 day) | Automated | I-01/I-04 | Gideon.pdf p. 2. Pending. Consume one ration from the selected stack. Reject empty stacks and preserve other quantities on reload. |
| G-I026 | Rations (1 day); qty 9 | PHB 2014 Equipment: Rations (1 day) | Automated | I-01/I-04 | Gideon.pdf p. 2. Duplicate of G-I025. Verify no extra quantity or effect on reload. |
| G-I027 | Umbral Gauntlets (attuned); qty 1 | User-confirmed homebrew deferral; no active rules effect | Deferred | I-01/S-01a | Gideon.pdf p. 2; pending INERT |
| G-I028 | Flamebearer’s Amulet (attuned); qty 1 | User-confirmed homebrew deferral; no active rules effect | Deferred | I-01/S-01a | Gideon.pdf p. 2; pending INERT |
| G-I029 | Rope, Hempen (50 feet); qty 1 | PHB 2014 Equipment: Rope, Hempen (50 feet) | Automated | I-01/O-06 | Gideon.pdf p. 4. Pending. Preserve length and instance identity. Check the published break DC for this rope. |
| G-I030 | Tinderbox; qty 1 | PHB 2014 Equipment: Tinderbox | Automated | I-01/I-04 | Gideon.pdf p. 4. Pending. Apply lighting time for the selected fuel and reject ignition without a valid target. |
| G-I031 | Torch; qty 10 | PHB 2014 Equipment: Torch | Automated | I-01/I-03/I-04/O-02 | Gideon.pdf p. 4; pending ITEM: preserve instance and exercise applicable focus, light/fuel, tool or object interaction |
| G-I032 | Waterskin; qty 1 | PHB 2014 Equipment: Waterskin | Automated | I-01/I-04 | Gideon.pdf p. 4. Pending. Preserve remaining contents on transfer and reload. Reject use when empty. |
| G-I033 | Smith's Tools; qty 1 | PHB 2014 Equipment: Smith's Tools | Automated | I-01/I-03/I-04/O-02 | Gideon.pdf p. 4; pending ITEM: preserve instance and exercise applicable focus, light/fuel, tool or object interaction |
| G-I034 | Bedroll; qty 1 | PHB 2014 Equipment: Bedroll | Tracked | I-01/I-02 | Gideon.pdf p. 4. Duplicate of G-I021. Verify no extra quantity or effect on reload. |
| G-I035 | Mess Kit; qty 1 | PHB 2014 Equipment: Mess Kit | Tracked | I-01/I-02 | Gideon.pdf p. 4. Duplicate of G-I022. Verify no extra quantity or effect on reload. |
| G-I036 | Potion of Healing; qty 1 | PHB 2014 / DMG 2014 Potion of Healing | Automated | I-04/S-04a | Gideon.pdf p. 4. Duplicate of G-I018. Verify no extra quantity or effect on reload. |
| G-I037 | Rations (1 day); qty 10 | PHB 2014 Equipment: Rations (1 day) | Automated | I-01/I-04 | Gideon.pdf p. 4. Duplicate of G-I025. Verify no extra quantity or effect on reload. |
| G-I038 | Rope, Hempen (50 feet); qty 1 | PHB 2014 Equipment: Rope, Hempen (50 feet) | Automated | I-01/O-06 | Gideon.pdf p. 4. Duplicate of G-I029. Verify no extra quantity or effect on reload. |
| G-I039 | Tinderbox; qty 1 | PHB 2014 Equipment: Tinderbox | Automated | I-01/I-04 | Gideon.pdf p. 4. Duplicate of G-I030. Verify no extra quantity or effect on reload. |
| G-I040 | Torch; qty 10 | PHB 2014 Equipment: Torch | Automated | I-01/I-03/I-04/O-02 | Gideon.pdf p. 4. Duplicate of G-I031. Verify no extra quantity or effect on reload. |
| G-I041 | Waterskin; qty 1 | PHB 2014 Equipment: Waterskin | Automated | I-01/I-04 | Gideon.pdf p. 4. Duplicate of G-I032. Verify no extra quantity or effect on reload. |
| G-I042 | Standard Cultist Mask; qty 2 | Supplied campaign item; narrative record only, no mechanics specified | Tracked | I-01/I-02/S-06 | Gideon.pdf p. 4. Duplicate of G-I019. Verify no extra quantity or effect on reload. |
| G-I043 | Gold Cultist Mask; qty 1 | Supplied campaign item; narrative record only, no mechanics specified | Tracked | I-01/I-02/S-06 | Gideon.pdf p. 4. Duplicate of G-I020. Verify no extra quantity or effect on reload. |
| G-S001 | Thunderous Smite; Paladin; marker O | PHB 2014; Thunderous Smite | Automated | C-05a/C-05b/V-03/V-04 | Gideon.pdf p. 6; pending SPELL: concentration, next qualifying hit, save and push/prone |
| G-S002 | Divine Favor; Paladin; marker O | PHB 2014; Divine Favor | Automated | C-05a/C-05b/V-03/V-04 | Gideon.pdf p. 6; pending SPELL: 2014 concentration and qualifying weapon bonus damage |
| G-S003 | Shield of Faith; Paladin; marker O | PHB 2014; Shield of Faith | Automated | C-05a/C-05c/V-03/V-04 | Gideon.pdf p. 6; pending SPELL: AC bonus and concentration cleanup |
| G-S004 | Protection from Evil and Good; Paladin; marker O | PHB 2014; Protection from Evil and Good | Automated | C-05a/C-05b/V-03/V-04 | Gideon.pdf p. 6; pending SPELL: eligible creature defenses and concentration |
| G-S005 | Searing Smite; Paladin; marker O | PHB 2014; Searing Smite | Automated | C-05a/C-05b/V-03/V-04 | Gideon.pdf p. 6; pending SPELL: next qualifying hit, ongoing fire and save/ending |
| G-S006 | Cure Wounds; Paladin; marker O | PHB 2014; Cure Wounds | Automated | C-05a/C-05c/V-03/V-04 | Gideon.pdf p. 6; pending SPELL: touch healing and upcast |
| G-S007 | Wrathful Smite; Paladin; marker O | PHB 2014; Wrathful Smite | Automated | C-05a/C-05b/V-03/V-04 | Gideon.pdf p. 6; pending SPELL: next qualifying hit, frightened state and ending check |
| G-S008 | Sanctuary; Paladin (Always Prepared); marker P | PHB 2014; Sanctuary | Automated | C-05a/C-05b/V-03/V-04 | Gideon.pdf p. 6; pending SPELL: 2014 warding save and actions that end ward |
| G-S009 | Sleep; Paladin (Always Prepared); marker P | PHB 2014; Sleep | Automated | C-05a/C-05d/V-03/V-04 | Gideon.pdf p. 6; pending SPELL: 2014 hit-point budget and awakening |
| G-S010 | Bless; Paladin; marker O | PHB 2014; Bless | Automated | C-05a/C-05c/V-03/V-04 | Gideon.pdf p. 6; pending SPELL: eligible targets, attack/save die and concentration |
| G-S011 | Command; Paladin; marker O | PHB 2014; Command | Automated | C-05a/C-05b/V-03/V-04 | Gideon.pdf p. 6; pending SPELL: eligible command, save and next-turn behavior |
| G-S012 | Detect Evil and Good; Paladin; marker O | PHB 2014; Detect Evil and Good | Automated | C-05a/C-05f/V-03/V-04 | Gideon.pdf p. 6; pending SPELL: eligible creature detection and obstruction |
| G-S013 | Detect Magic; Paladin; marker O | PHB 2014; Detect Magic | Automated | C-05a/C-05f/V-03/V-04 | Gideon.pdf p. 6; pending SPELL: aura detection and concentration |
| G-S014 | Detect Poison and Disease; Paladin; marker O | PHB 2014; Detect Poison and Disease | Automated | C-05a/C-05f/V-03/V-04 | Gideon.pdf p. 6; pending SPELL: eligible detection and obstruction |
| G-S015 | Heroism; Paladin; marker O | PHB 2014; Heroism | Automated | C-05a/C-05c/V-03/V-04 | Gideon.pdf p. 6; pending SPELL: fear immunity and recurring temporary HP |
| G-S016 | Purify Food and Drink; Paladin; marker O | PHB 2014; Purify Food and Drink | Automated | C-05a/C-05f/V-03/V-04 | Gideon.pdf p. 6; pending SPELL: eligible food/water purification |
| G-S017 | Compelled Duel; Paladin; marker O | PHB 2014; Compelled Duel | Automated | C-05a/C-05b/V-03/V-04 | Gideon.pdf p. 6; pending SPELL: save, movement restriction and interruption |
| G-S018 | Ceremony; Paladin; marker O | XGtE 151 (2014-compatible supplement); Ceremony | Automated | C-05a/C-05f/V-03/V-04 | Gideon.pdf p. 6; pending SPELL: chosen ceremony, material cost and eligible targets |
| G-S019 | Divine Smite; Paladin; marker O | PHB 2014 Divine Smite class feature; export spell row aliases G-F011 | Automated | C-06-G1 | Gideon.pdf p. 6; pending FEATURE: after-hit slot choice once; no prepared spell or second smite implementation |
| G-S020 | Protection from Evil and Good; Paladin; marker O | PHB 2014; Protection from Evil and Good | Automated | C-05a/C-05b/V-03/V-04 | Gideon.pdf p. 6; pending SPELL: eligible creature defenses and concentration |
| G-S021 | Purify Food and Drink; Paladin; marker O | PHB 2014; Purify Food and Drink | Automated | C-05a/C-05f/V-03/V-04 | Gideon.pdf p. 6; pending SPELL: eligible food/water purification |
| G-S022 | Bless; Paladin; marker O | PHB 2014; Bless | Automated | C-05a/C-05c/V-03/V-04 | Gideon.pdf p. 6; pending SPELL: eligible targets, attack/save die and concentration |
| G-S023 | Command; Paladin; marker O | PHB 2014; Command | Automated | C-05a/C-05b/V-03/V-04 | Gideon.pdf p. 6; pending SPELL: eligible command, save and next-turn behavior |
| G-S024 | Compelled Duel; Paladin; marker O | PHB 2014; Compelled Duel | Automated | C-05a/C-05b/V-03/V-04 | Gideon.pdf p. 6; pending SPELL: save, movement restriction and interruption |
| G-S025 | Searing Smite; Paladin; marker O | PHB 2014; Searing Smite | Automated | C-05a/C-05b/V-03/V-04 | Gideon.pdf p. 6; pending SPELL: next qualifying hit, ongoing fire and save/ending |
| G-S026 | Shield of Faith; Paladin; marker O | PHB 2014; Shield of Faith | Automated | C-05a/C-05c/V-03/V-04 | Gideon.pdf p. 6; pending SPELL: AC bonus and concentration cleanup |
| G-S027 | Cure Wounds; Paladin; marker O | PHB 2014; Cure Wounds | Automated | C-05a/C-05c/V-03/V-04 | Gideon.pdf p. 6; pending SPELL: touch healing and upcast |
| G-S028 | Detect Evil and Good; Paladin; marker O | PHB 2014; Detect Evil and Good | Automated | C-05a/C-05f/V-03/V-04 | Gideon.pdf p. 6; pending SPELL: eligible creature detection and obstruction |
| G-S029 | Detect Poison and Disease; Paladin; marker O | PHB 2014; Detect Poison and Disease | Automated | C-05a/C-05f/V-03/V-04 | Gideon.pdf p. 6; pending SPELL: eligible detection and obstruction |
| G-S030 | Detect Magic; Paladin; marker O | PHB 2014; Detect Magic | Automated | C-05a/C-05f/V-03/V-04 | Gideon.pdf p. 6; pending SPELL: aura detection and concentration |
| G-S031 | Divine Favor; Paladin; marker O | PHB 2014; Divine Favor | Automated | C-05a/C-05b/V-03/V-04 | Gideon.pdf p. 6; pending SPELL: 2014 concentration and qualifying weapon bonus damage |
| G-S032 | Heroism; Paladin; marker O | PHB 2014; Heroism | Automated | C-05a/C-05c/V-03/V-04 | Gideon.pdf p. 6; pending SPELL: fear immunity and recurring temporary HP |
| G-S033 | Thunderous Smite; Paladin; marker O | PHB 2014; Thunderous Smite | Automated | C-05a/C-05b/V-03/V-04 | Gideon.pdf p. 6; pending SPELL: concentration, next qualifying hit, save and push/prone |
| G-S034 | Wrathful Smite; Paladin; marker O | PHB 2014; Wrathful Smite | Automated | C-05a/C-05b/V-03/V-04 | Gideon.pdf p. 6; pending SPELL: next qualifying hit, frightened state and ending check |
| G-S035 | Cure Wounds; Flamebearer’s Amulet; marker O | PHB 2014 Cure Wounds; granting homebrew source deferred | Deferred | I-01/S-01a | Gideon.pdf p. 6; pending INERT: no item-granted cast; ordinary Paladin Cure Wounds remains separate |
| G-S036 | Lesser Restoration; Paladin; marker O | PHB 2014; Lesser Restoration | Automated | C-05a/C-05c/V-03/V-04 | Gideon.pdf p. 6; pending SPELL: select one eligible disease/condition removal |
| G-S037 | Calm Emotions; Paladin (Always Prepared); marker P | PHB 2014; Calm Emotions | Automated | C-05a/C-05d/V-03/V-04 | Gideon.pdf p. 6; pending SPELL: area saves and selected suppression/indifference |
| G-S038 | Hold Person; Paladin (Always Prepared); marker P | PHB 2014; Hold Person | Automated | C-05a/C-05b/V-03/V-04 | Gideon.pdf p. 6; pending SPELL: humanoid targeting, paralysis and repeated saves |
| G-S039 | Aid; Paladin; marker O | PHB 2014; Aid | Automated | C-05a/C-05c/V-03/V-04 | Gideon.pdf p. 6; pending SPELL: 2014 current/max HP changes and expiry |
| G-S040 | Find Steed; Paladin; marker O | PHB 2014; Find Steed | Automated | C-05a/C-05e/V-03/V-04 | Gideon.pdf p. 6; pending SPELL: bonded creature summon, control and dismissal |
| G-S041 | Locate Object; Paladin; marker O | PHB 2014; Locate Object | Automated | C-05a/C-05f/V-03/V-04 | Gideon.pdf p. 6; pending SPELL: eligible object detection and barriers |
| G-S042 | Magic Weapon; Paladin; marker O | PHB 2014; Magic Weapon | Automated | C-05a/C-05b/V-03/V-04 | Gideon.pdf p. 6; pending SPELL: eligible weapon bonus, concentration and expiry |
| G-S043 | Protection from Poison; Paladin; marker O | PHB 2014; Protection from Poison | Automated | C-05a/C-05c/V-03/V-04 | Gideon.pdf p. 6; pending SPELL: neutralization choice and poison defenses |
| G-S044 | Zone of Truth; Paladin; marker O | PHB 2014; Zone of Truth | Automated | C-05a/C-05f/V-03/V-04 | Gideon.pdf p. 6; pending SPELL: per-target saves and DM-mediated truth constraint |
| G-S045 | Branding Smite; Paladin; marker O | PHB 2014; Branding Smite | Automated | C-05a/C-05b/V-03/V-04 | Gideon.pdf p. 6; pending SPELL: 2014 next weapon hit and invisibility prevention |
| G-S046 | Shining Smite; Paladin; marker O | PHB-2024 316 export history only under 2014 policy | Tracked | S-01a/C-05a | Gideon.pdf p. 6. Verify absent from preparation and casting lists, with no replacement. |
| G-S047 | Aid; Paladin; marker O | PHB 2014; Aid | Automated | C-05a/C-05c/V-03/V-04 | Gideon.pdf p. 7; pending SPELL: 2014 current/max HP changes and expiry |
| G-S048 | Find Steed; Paladin; marker O | PHB 2014; Find Steed | Automated | C-05a/C-05e/V-03/V-04 | Gideon.pdf p. 7; pending SPELL: bonded creature summon, control and dismissal |
| G-S049 | Prayer of Healing; Paladin; marker O | PHB 2014; Prayer of Healing | Automated | C-05a/C-05c/V-03/V-04 | Gideon.pdf p. 7; pending SPELL: 2014 casting time, target cap and healing; no revised short rest |
| G-S050 | Protection from Poison; Paladin; marker O | PHB 2014; Protection from Poison | Automated | C-05a/C-05c/V-03/V-04 | Gideon.pdf p. 7; pending SPELL: neutralization choice and poison defenses |
| G-S051 | Gentle Repose; Paladin; marker O | PHB 2014; Gentle Repose | Automated | C-05a/C-05f/V-03/V-04 | Gideon.pdf p. 7; pending SPELL: corpse preservation and revival-time accounting |
| G-S052 | Locate Object; Paladin; marker O | PHB 2014; Locate Object | Automated | C-05a/C-05f/V-03/V-04 | Gideon.pdf p. 7; pending SPELL: eligible object detection and barriers |
| G-S053 | Lesser Restoration; Paladin; marker O | PHB 2014; Lesser Restoration | Automated | C-05a/C-05c/V-03/V-04 | Gideon.pdf p. 7; pending SPELL: select one eligible disease/condition removal |
| G-S054 | Magic Weapon; Paladin; marker O | PHB 2014; Magic Weapon | Automated | C-05a/C-05b/V-03/V-04 | Gideon.pdf p. 7; pending SPELL: eligible weapon bonus, concentration and expiry |
| G-S055 | Warding Bond; Paladin; marker O | PHB 2014; Warding Bond | Automated | C-05a/C-05b/V-03/V-04 | Gideon.pdf p. 7; pending SPELL: target AC/save/resistance and linked damage |
| G-S056 | Zone of Truth; Paladin; marker O | PHB 2014; Zone of Truth | Automated | C-05a/C-05f/V-03/V-04 | Gideon.pdf p. 7; pending SPELL: per-target saves and DM-mediated truth constraint |
| G-S057 | Searing Orb; Paladin; marker O | DDBD export history only under 2014 policy | Tracked | S-01a/C-05a | Gideon.pdf p. 7. Verify absent from preparation and casting lists, with no replacement. |
| G-S058 | Pinky Swear; Paladin; marker O | DDBD export history only under 2014 policy | Tracked | S-01a/C-05a | Gideon.pdf p. 7. Verify absent from preparation and casting lists, with no replacement. |
| G-S059 | Counterspell; Paladin (Always Prepared); marker P | PHB 2014; Counterspell | Automated | C-05a/C-05b/V-03/V-04 | Gideon.pdf p. 7; pending SPELL: reaction timing, slot comparison/check and interrupted cast |
| G-S060 | Hypnotic Pattern; Paladin (Always Prepared); marker P | PHB 2014; Hypnotic Pattern | Automated | C-05a/C-05d/V-03/V-04 | Gideon.pdf p. 7; pending SPELL: area saves, incapacitation and interruption |
| G-S061 | Create Food and Water; Paladin; marker O | PHB 2014; Create Food and Water | Automated | C-05a/C-05f/V-03/V-04 | Gideon.pdf p. 7; pending SPELL: created quantities and food expiry |
| G-S062 | Daylight; Paladin; marker O | PHB 2014; Daylight | Automated | C-05a/C-05f/V-03/V-04 | Gideon.pdf p. 7; pending SPELL: light area and darkness interaction; no invented sunlight |
| G-S063 | Dispel Magic; Paladin; marker O | PHB 2014; Dispel Magic | Automated | C-05a/C-05b/V-03/V-04 | Gideon.pdf p. 7; pending SPELL: effect-level checks and effect removal |
| G-S064 | Magic Circle; Paladin; marker O | PHB 2014; Magic Circle | Automated | C-05a/C-05f/V-03/V-04 | Gideon.pdf p. 7; pending SPELL: creature eligibility, boundary and duration |
| G-S065 | Remove Curse; Paladin; marker O | PHB 2014; Remove Curse | Automated | C-05a/C-05f/V-03/V-04 | Gideon.pdf p. 7; pending SPELL: eligible curse/attunement handling |
| G-S066 | Revivify; Paladin; marker O | PHB 2014; Revivify | Automated | C-05a/C-05c/V-03/V-04 | Gideon.pdf p. 7; pending SPELL: death-time limit, consumed material and restored HP |
| G-S067 | Aura of Vitality; Paladin; marker O | PHB 2014; Aura of Vitality | Automated | C-05a/C-05c/V-03/V-04 | Gideon.pdf p. 7; pending SPELL: concentration aura, bonus-action healing and expiry |
| G-S068 | Blinding Smite; Paladin; marker O | PHB 2014; Blinding Smite | Automated | C-05a/C-05b/V-03/V-04 | Gideon.pdf p. 7; pending SPELL: next qualifying hit, damage and repeated saves |
| G-S069 | Crusader's Mantle; Paladin; marker O | PHB 2014; Crusader's Mantle | Automated | C-05a/C-05b/V-03/V-04 | Gideon.pdf p. 7; pending SPELL: aura eligibility and weapon damage bonus |
| G-S070 | Elemental Weapon; Paladin; marker O | PHB 2014; Elemental Weapon | Automated | C-05a/C-05b/V-03/V-04 | Gideon.pdf p. 7; pending SPELL: eligible weapon, selected element and concentration |
| G-S071 | Spirit Shroud; Paladin; marker O | TCoE 108 (2014-compatible supplement); Spirit Shroud | Automated | C-05a/C-05e/V-03/V-04 | Gideon.pdf p. 7; pending SPELL: nearby attack damage, movement reduction and healing prevention |
| G-S072 | Aura of Vitality; Paladin; marker O | PHB 2014; Aura of Vitality | Automated | C-05a/C-05c/V-03/V-04 | Gideon.pdf p. 7; pending SPELL: concentration aura, bonus-action healing and expiry |
| G-S073 | Blinding Smite; Paladin; marker O | PHB 2014; Blinding Smite | Automated | C-05a/C-05b/V-03/V-04 | Gideon.pdf p. 7; pending SPELL: next qualifying hit, damage and repeated saves |
| G-S074 | Remove Curse; Paladin; marker O | PHB 2014; Remove Curse | Automated | C-05a/C-05f/V-03/V-04 | Gideon.pdf p. 7; pending SPELL: eligible curse/attunement handling |
| G-S075 | Revivify; Paladin; marker O | PHB 2014; Revivify | Automated | C-05a/C-05c/V-03/V-04 | Gideon.pdf p. 7; pending SPELL: death-time limit, consumed material and restored HP |
| G-S076 | Magic Circle; Paladin; marker O | PHB 2014; Magic Circle | Automated | C-05a/C-05f/V-03/V-04 | Gideon.pdf p. 7; pending SPELL: creature eligibility, boundary and duration |
| G-S077 | Crusader's Mantle; Paladin; marker O | PHB 2014; Crusader's Mantle | Automated | C-05a/C-05b/V-03/V-04 | Gideon.pdf p. 7; pending SPELL: aura eligibility and weapon damage bonus |
| G-S078 | Create Food and Water; Paladin; marker O | PHB 2014; Create Food and Water | Automated | C-05a/C-05f/V-03/V-04 | Gideon.pdf p. 7; pending SPELL: created quantities and food expiry |
| G-S079 | Daylight; Paladin; marker O | PHB 2014; Daylight | Automated | C-05a/C-05f/V-03/V-04 | Gideon.pdf p. 7; pending SPELL: light area and darkness interaction; no invented sunlight |
| G-S080 | Dispel Magic; Paladin; marker O | PHB 2014; Dispel Magic | Automated | C-05a/C-05b/V-03/V-04 | Gideon.pdf p. 7; pending SPELL: effect-level checks and effect removal |
| G-S081 | Elemental Weapon; Paladin; marker O | PHB 2014; Elemental Weapon | Automated | C-05a/C-05b/V-03/V-04 | Gideon.pdf p. 7; pending SPELL: eligible weapon, selected element and concentration |

## Strength and proficiency checks

The [score breakdown](gideon-score-calculations.png) shows 27/27 points spent.
Base STR/DEX/CON/INT/WIS/CHA are 15/8/15/8/8/15. Variant Human adds +1 CON
and +1 CHA, Heavy Armor Master adds +1 STR and Paladin 8 adds +2 CHA.
The confirmed release scores are **16/8/16/8/8/18** without Umbral Gauntlets. Keep the page 1 STR 19 as evidence only. Never add G-F037 again.
The [Paladin source](../../Assets/GameData/Rulesets/DnD5e/classes/source/paladin.txt)
and G-F009/G-F027 distinguish Dueling and the conscious aura from permanent stats.

| Check | Export | Release with STR 16 |
| --- | --- | --- |
| Athletics, including Shield Master contests | +8 | +7 |
| STR save with own aura | +8 | +7 (+3 without aura) |
| G-A003 starting +2 longsword | +10, 1d8+8 | +9, 1d8+7 |
| G-A001 shortsword or G-A002 melee javelin | +8, 1d6+6 | +7, 1d6+5 |
| G-A004 unarmed strike | +8, 5 | +7, 4 |

Each weapon check assumes that weapon alone in one hand with the ordinary
shield. Swap weapons before checking alternatives. Remove the +2 Dueling
damage if ineligible. The aura adds +4 to all six saves while active, never
to checks. AC stays 20. Check save/reload without granting gauntlet bonuses.

Page 1 shows WIS/CHA saves and five skills. Perception falls outside the
Paladin list. It must come from the background or Variant Human. The other
four are class-eligible. Smith's Tools and land vehicles are displayed but
the custom background feature and exact skill grants are missing.

## Reconciliation recorded, still open

- Visual review of page 2 confirms both a plain Shield and Spellguard Shield. Only Umbral Gauntlets and Flamebearer’s Amulet appear under attuned items. Preserve that evidence without granting Spellguard benefits from possession alone.

- Keep Shining Smite, Searing Orb and Pinky Swear as export history only. Branding Smite retains its independent 2014 entry.
- Divine Smite's exported 2024 spell row maps to the confirmed 2014 class feature G-F011, not an extra prepared spell, bonus-action cost or additional use. Reconcile duplicate 2014/2024 spell rows into source-qualified choices without losing export provenance.
- Prayer of Healing, Gentle Repose and Warding Bond use their PHB 2014 spells with TCoE Additional Paladin Spells eligibility. The local [Paladin source](../../Assets/GameData/Rulesets/DnD5e/classes/source/paladin.txt) explicitly lists those additions; keep oath always-prepared entries separate.
- Session 53 confirms ownership. The user confirmed G-A001 refers to one ordinary 2014 shortsword (G-I012) named Father's Short Sword. The heirloom starts stowed.
- Cultist masks and letters are campaign narrative records; no combat bonuses are inferred. Preserve their private content through owner/DM access. Any later claimed mechanical effect requires source reconciliation.
- Keep the first stacks only. Start with 10 rations, 3 healing potions, 2 standard masks, 1 gold mask, 10 torches and one each of bedroll, mess kit, hempen rope, tinderbox and waterskin. Start with Adamantine Plate, ordinary Shield and Longsword +2. Check AC 18 + 2 = 20. Spellguard Shield is stowed and unattuned. Use the checks above without Umbral Gauntlets, Flamebearer's Amulet or Vronti's Whip. Flamebearer item-granted Cure Wounds stays inert; Paladin Cure Wounds remains required.
- The user confirmed G-F037 at creation, G-F034 at Paladin 4 and +2 CHA at Paladin 8. Retain only Common per user decision despite the extra language offered on page 3. Standalone pool/action rows bind to the named feature indicated above; Channel Divinity costs follow the chosen option rather than the export's generic 1 Action label.
