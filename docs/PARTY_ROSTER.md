# First-release party roster

Rules decision (confirmed): Rowan keeps the Artificer class and Cartographer subclass from the supplied published Eberron: Forge of the Artificer sheet. This is the sole revised-rules exception. Everything else uses 2014 rules, including spells, feats, equipment and general combat. Exported 2024 labels outside the retained class/subclass mechanics are provenance only, not selected rules. This supersedes the earlier discretionary mixed-edition policy.

Confirmed by the user. Five level-9 player characters plus the DM; Windows PC.
Use the 2014 5e rules baseline with the party's selected supplemental options.
The five supplied PDFs are preserved byte-for-byte in
`Assets/GameData/CharacterSheets/PartyReleaseSource/` and hashed in
[`party-fixtures`](party-fixtures/README.md). These authoritative source snapshots
are all level 9. The four older PDFs/JSON templates bundled at the asset roots are
stale lower-level snapshots and are retained only for historical comparison; Rowan
had no older bundled copy. Fixtures separate the supplied snapshot from its release
target and do not claim rules or gameplay validation.

| Character | Class and subclass | Class levels | Total level |
| --- | --- | --- | --- |
| Apateon (Half-elf) | Bard, College of Lore | Bard 9 | 9 |
| Gideon (Variant Human) | Paladin, Oath of Redemption | Paladin 9 | 9 |
| Joan (Harengon) | Cleric, Twilight Domain / Wizard, Chronurgy | Cleric 3 / Wizard 6 | 9 |
| Rowan (Firbolg) | Artificer, Cartographer (Eberron: Forge of the Artificer) | Artificer 9 | 9 |
| Sergio (Orc) | Fighter, Battle Master | Fighter 9 | 9 |

## Coverage work to derive from the actual sheets

These are planning categories, not verified rule implementations. The supplied
Artificer sheet is now captured in the fixture set and the named class features are
catalogued; the [S-01a mapping](PARTY_FEATURE_COVERAGE.md) records source, disposition, parent task and pending evidence for every occurrence.

- Shared: species traits, abilities, proficiencies, saves, skills, equipment, attacks,
  resources, conditions, rests and persistent character state.
- Bard: selected spells, subclass features and inspiration-related resources/actions.
- Paladin: selected spells, subclass features, auras and attack/resource interactions.
- Cleric/Wizard: class-specific spell knowledge/preparation, shared multiclass resource
  rules, casting abilities, subclass features and reaction/effect timing. Do not treat
  total level 9 as level 9 in either class when deriving available features/spells.
- Artificer: confirm Cartographer source and exact features; capture chosen spells,
  infusions, items and related resource/companion/object behavior if applicable.
- Fighter: chosen maneuvers, superiority resources, attack sequencing and reactions.

Joan's [starting book](party-fixtures/joan-coverage.md#starting-book-and-preparations)
contains the eleven displayed leveled Wizard spells, confirmed on 2026-12-15.

## Remaining inputs

- Rowan's Martial Weapon Training remains open by request. Confirm background,
  proficiency and ability choices where the sheet lacks a breakdown.
- The five starting loadouts are recorded in the fixtures. Recheck derived
  values after ability reconciliation. Joan starts with her staff stowed and
  unattuned.
- Any missing details needed to implement a catalogued feature; ask only when the
  source and project references cannot resolve them.

Implement party-required features first. Do not infer selections from class names.
Level advancement is deferred. All six required systems still gate the first
encounter. This roster defines coverage; it does not claim any feature has passed
tests or live verification.

## Confirmed Artificer source

User specified Eberron: Forge of the Artificer (published version, not Unearthed Arcana).
The official product description identifies a revised Artificer for the new Core Rules.
Source: https://wpn.wizards.com/en/products/product-details-or-d-and-d-or-eberron-forge-of-the-artificer
The user confirmed retaining this class/subclass. All other rules use 2014; this is not permission to retain Rowan's 2024 feats or spell versions.

## Sheet-derived coverage draft (2026-12-11)

[Party feature coverage](PARTY_FEATURE_COVERAGE.md) records all five supplied PDFs, named features/options, equipment and spell entries with page/source/preparation provenance. Planning is finalized in IMPLEMENTATION_PLAN.md; S-01a has mapped every supplied occurrence and recorded open decisions in the [fixture companions](party-fixtures/README.md); no gameplay acceptance box is completed. All six release gates remain unchanged. The confirmed policy is 2014 rules with only Rowan's supplied class/subclass retained as an exception.

Execution order and named acceptance scenarios: [IMPLEMENTATION_PLAN](IMPLEMENTATION_PLAN.md). First task is F-01; no runtime acceptance is implied by planning completion.
