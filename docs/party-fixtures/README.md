# Party implementation fixtures

These records separate each current source-sheet snapshot from the level-9
release target. They are authoring references, not loadable `DnD5eCharacterData`
saves. The authoritative PDFs are preserved under
`Assets/GameData/CharacterSheets/PartyReleaseSource/`; their SHA-256 hashes match
the originals in the user's source folder exactly. Older PDFs and JSON templates
remain untouched for historical comparison.

Full item, feature and spell rows remain in
[`PARTY_FEATURE_COVERAGE.md`](../PARTY_FEATURE_COVERAGE.md). S-01a must map each
entry's selected rule source, disposition, parent task and acceptance evidence.
The fixture-level `catalogMappingStatus` remains `Pending` until those per-entry
decisions are recorded. A PDF snapshot is evidence of what was supplied; the
release target is the confirmed party scope. Do not infer missing choices or mark
planned behavior as implemented.

Values were transcribed from PDF widget annotations. Visual page rendering was not
available during this audit (`pdftoppm` and the Python launcher were absent), so
ambiguous equipment, loadout and derived totals still need visual source review
before they are treated as reconciled.
