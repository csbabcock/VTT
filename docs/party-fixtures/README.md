# Party implementation fixtures

These records separate each current source-sheet snapshot from the level-9
release target. They are authoring references, not loadable `DnD5eCharacterData`
saves. The authoritative PDFs are preserved under
`Assets/GameData/CharacterSheets/PartyReleaseSource/`; their SHA-256 hashes match
the originals in the user's source folder exactly. Older PDFs and JSON templates
remain untouched for historical comparison.

Full item, feature and spell rows remain in
[`PARTY_FEATURE_COVERAGE.md`](../PARTY_FEATURE_COVERAGE.md), with per-row links to
the selected rule source, disposition, parent task and acceptance evidence in
each character's `*-coverage.md` companion. `Recorded` means every occurrence has
a disposition with no unresolved rows. `RecordedWithUnresolvedEntries` flags
remaining source decisions. Either status can still have open loadout questions.
The JSON `mappingDocument` points to that companion and its reconciliation register.
A PDF snapshot is evidence of what was supplied; the release target is the
confirmed party scope. Do not infer missing choices or mark planned behavior as
implemented. All behavioral acceptance remains pending.

The [starting Atlas](rowan.json) references each PC's existing inventory row.
The validator checks all five recipients and excludes Apateon's historical map.
See the [Atlas scenarios](rowan-coverage.md#atlas-acceptance) for gameplay checks.

Each `sourceSnapshot.coinPanelPage2` preserves the separate CP, SP, EP, GP
and PP fields as displayed. Do not add item quantities to these balances
without a separate currency decision. Sergio's two Gold rows are confirmed
additional coins and are consumed once in his 208 GP starting balance.

The user confirmed these inventory and spell decisions on 2026-12-15.

- In `duplicateInventoryRows`, each key is an excluded source row and its
  value identifies the retained first stack. Use only the retained quantity.
  Rowan's two hempen ropes remain independent.
- `attunementReferences` links each panel entry to existing inventory. These
  references add no items and cannot activate a deferred effect.
- `exportOnlySpellRows` keeps the nine excluded occurrences for audit. Omit
  these from preparation and casting choices without replacement.

Run `& ./tools/TestPartyCoverage.ps1` from the repository to check mapping IDs,
row names/order, quantities, spell sources/markers, required fields, approved
deferred effects, inventory references, starting loadouts, export-only spells
and retained PDF/template hashes. This is a document integrity
check, not a rules, UI or multiplayer test. Outstanding proficiency sources, Rowan’s feat and legal
preparation choices must be addressed before runtime fixture acceptance.

Each page 1 snapshot records all 18 skill totals and six saves. The skill
lists are disjoint. Combine skills and expertise to find trained skills.
Half proficiency is separate. Permission to use a weapon or language at
release depends on the reconciled grants. In particular, Rowan's exported
martial training remains open. Preserve initiative without the Atlas die.

## Skill and tool sources

In each fixture, `releaseTarget.proficiencySources` groups trained skills and
tools by their grant. The background key refers to the named sheet background.
A feature ID points to that character's coverage row. The unassigned group
retains training whose origin still needs confirmation. Never offer those
entries as additional choices or drop them on reload. Count expertise skills
once here and apply the expertise multiplier separately. Half proficiency
does not grant training. The validator compares source groups and languages
with the sheet and checks the individual assignments separately.

The local [background parser](../../Assets/Scripts/PlayerData/Rulesets/RulesetContentService.cs)
numbers choices in file order. The [character builder](../../Assets/UI/MainMenu/Services/CharacterCreationCharacterBuilder.cs)
combines the fixed entries and choices. These fixture groups are evidence for
that work. They are independent of generated choice IDs. When testing edits,
change a background pick and check that unrelated class training persists.

The original audit used PDF widget annotations. On 2026-12-15 the bundled Poppler
renderer enabled [visual review of Rowan's sheet](rowan-coverage.md). Starting equipment is confirmed.
Some background choices and derived totals still require confirmation. See each companion
for the limits of its source evidence.
