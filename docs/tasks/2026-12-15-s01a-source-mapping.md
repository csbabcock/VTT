# S-01a party mapping, 2026-12-15

The [source catalog](../PARTY_FEATURE_COVERAGE.md) preserves each original label,
page and casting source. Each linked ID identifies one row in a character's mapping.
The final column records source evidence and the pending check for that row.
The following counts describe intended treatment. Gameplay acceptance remains open.

| Character | Automated | Tracked | Deferred | Unresolved | Total |
| --- | ---: | ---: | ---: | ---: | ---: |
| [Apateon](../party-fixtures/apateon-coverage.md) | 66 | 6 | 7 | 0 | 79 |
| [Gideon](../party-fixtures/gideon-coverage.md) | 140 | 19 | 6 | 0 | 165 |
| [Joan](../party-fixtures/joan-coverage.md) | 166 | 14 | 2 | 0 | 182 |
| [Rowan](../party-fixtures/rowan-coverage.md) | 144 | 11 | 0 | 1 | 156 |
| [Sergio](../party-fixtures/sergio-coverage.md) | 71 | 10 | 1 | 0 | 82 |
| Total | 587 | 60 | 16 | 1 | 664 |

The 16 deferred occurrences cover nine homebrew effects, including repeated
inventory entries, attunement references and G-S035. Gideon's class casts remain
separate. The deferred Nightstalker attack points to A-I006. Only Rowan's published
Artificer and Cartographer mechanics have a revised-rules exception.

## Table decisions on 2026-12-15

Only R-F047 remains unresolved. Preserve exported +1 DEX and leave the release
feat, final Dexterity and trident proficiency open.

- Track G-S046, G-S057, G-S058, J-S084, R-S023, R-S034, R-S040, R-S059 and
  R-S060 as export history only. No preparation, casting or replacement.
- G-A001 uses G-I012, one ordinary 2014 shortsword with the family name.
- R-I013 and R-I020 are separate 50-foot hempen ropes. S-I007 and S-I028
  contribute one GP each above the 206 GP panel, giving 208 GP.
- Keep the first occurrence of repeated supplies and equipment, including
  Sergio's two-potion stack and Gideon's first stacks. See the
  [fixture conventions](../party-fixtures/README.md) and individual registers.

## Confirmed starting equipment

| Character | Starting equipment | AC check using sheet abilities |
| --- | --- | --- |
| Apateon | Studded leather and rapier, attuned Cittern stowed | 12 + 3 = 15 |
| Gideon | Adamantine plate, ordinary shield and +2 longsword | 18 + 2 = 20 |
| Joan | Scale mail and shield, free hand, attuned Flame Tongue stowed, staff stowed and unattuned | 14 + 2 + 2 = 18 |
| Rowan | Breastplate, shield and trident, attuned tool stowed | 14 + 2 + 2 = 18 |
| Sergio | Half plate and greatsword, shield stowed | 15 + 2 = 17 |

Recheck these targets after ability reconciliation. No deferred effects apply.

## Page 1 reconciliation

Apateon's score screenshot confirms base 8/15/13/8/12/15 and Half-Elf
+1 DEX, +1 CON and +2 CHA. The user confirmed Magic Initiate (Warlock)
at Bard 4, +1 WIS and +1 CHA at Bard 8, and Common and Elvish only.

Joan's 27-point buy starts at 8/14/14/15/12/8. Harengon adds +1 INT
and +2 WIS. Wizard Telekinetic adds +1 INT. The six final scores agree
with the PDF, including INT 17 and WIS 14.

Gideon's score screenshot confirms point buy 15/8/15/8/8/15, Variant Human
+1 CON/+1 CHA, Heavy Armor Master +1 STR and Paladin +2 CHA. The user placed
Shield Master at Paladin 4 and the CHA increase at 8. Use Common only.
With the gauntlets inert, STR 16 gives Athletics +7 and the starting longsword
+9 to hit with 1d8+7 damage while Dueling applies.

Sergio rolled 17/16/15/11/15/12. Orc adds +2 STR and +1 CON.
The user confirmed Slasher (+1 STR) at Fighter 6 and Savage Attacker at 8.
Great Weapon Master at Fighter 4 is inferred from the remaining feat.

All five fixtures preserve page 1 training, languages, skill totals, saves
and initiative. The four older PDFs agree on ability scores and proficiency
markers. One skill differs from the usual calculation. Apateon's Stealth
is +8 on page 1 and +7 in the older PDF, both one point above trained DEX.
The user attributed the extra point to Nightstalker Rapier. Keep Stealth +7 at level 9 while its effect is deferred.

## Skill and tool reconciliation, 2026-12-16

Every displayed trained skill and tool has a source group in the fixture.
Unassigned entries preserve the PDF value without choosing an origin.
Joan’s skills fit Sage (Arcana and History), starting Cleric (Insight and
Religion) and Leporine Senses (Perception). This split is inferred from
the local grants and page 1 saves. The user confirmed Joan’s tools and languages as displayed.
Leave the origin of Tinker’s Tools open. The user also confirmed Apateon’s
Bard, Lore, Half-Elf and Entertainer split and Rowan’s Sailor, Artificer and
Cartographer split. Keep Rowan’s exact background feature and martial
training open. Sergio takes Intimidation through Soldier and Smith’s Tools
through Student of War.

## Validation and follow-up

The user confirmed that A-I007, G-I008, J-I004, R-I006 and S-I003 form Rowan's
active starting set. A-I012 has quantity zero and is historical only. The fixture
validator checks the five distinct assignments against the owning inventories.

Shared gear now has consistent treatment across PCs. Backpacks, rations,
waterskins, hempen rope and tinderboxes have mechanical checks. Hammers and
pitons use inventory tracking and DM notes. All quantities and transfers still
require the shared inventory service.

The user confirmed Rowan's three created items and starting equipment.
R-F010, R-F011, R-A001 and R-I005 now use TCoE item effects under the retained
EFotA creation rules. The supplied score breakdown resolves the exported increases.
See [Rowan's conditional checks](../party-fixtures/rowan-coverage.md) for the
effect of stowing the tool and keeping Martial Weapon Training unresolved.

Run `& ./tools/TestPartyCoverage.ps1` at repository root. It checks catalog order,
links, disposition agreement, quantities, casting sources and markers, fixture
metadata, source hashes and the nine allowed deferrals. The first comparison
caught the missing Spellguard Shield row. G-I003 and subsequent IDs were corrected.
The validator checks local file targets. It does not verify external references,
rule semantics, visual behavior or replication.

Bundled Poppler rendered Rowan's sheet with Symbol and ArialUnicode font warnings.
Pages 1–4 and 6 were legible for the reviewed fields. The visual review corrected
Portal Jump's cost and the source of Faerie Fire concentration protection. The
other four equipment panels, Sergio's additional equipment and Joan's spell pages
were also reviewed. The user confirmed the eleven leveled Wizard spells as
Joan's starting book. The older and current sheets show the same eleven. The
[Joan mapping](../party-fixtures/joan-coverage.md) now expands all nine J-I001
staff casts separately. The user confirmed that the held Time Weaver Stopwatch
explains the +1 to both spell attacks. Its bonus and Half Cover exception remain
deferred. The release baseline is Cleric +6 and Wizard +7 before other equipment.
