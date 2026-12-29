# Content authoring templates

Create assets from the Unity Project window:

- `Create > VTT > Content > Presentation Profile`
- `Create > VTT > Content > Weapon Definition`
- `Create > VTT > Content > Spell Definition`
- `Create > VTT > Content > Item Definition`
- `Create > VTT > Content > Feature Definition`

Definitions are immutable content templates. Character sheets should store only
definition IDs plus mutable state such as quantity, equipped, prepared, charges,
and spent slots. Never store mutable quantities on a ScriptableObject asset.

## Presentation ownership

The content definition owns the reference to its presentation profile. The profile
owns optional model, projectile, cast, impact, and animation references plus the
effect category and release timing. This keeps rules data independent from Unity
prefabs while allowing the same effect profile to be reused by multiple spells or
weapons.

`WeaponContentDefinition.modelPrefab` and `ItemContentDefinition.modelPrefab` are
intentional per-item overrides for carried/equipped props. Leave them empty when
the presentation profile is the source of truth. A future content registry will
resolve profile references by stable ID for network-safe presentation.

## Party fixture import

Use `VTT > Content > Import Authoritative Party Fixtures` to create the current
five release sheets and `PartyContentCatalog.asset` from `docs/party-fixtures`.
The importer keeps source-row IDs, source references and dispositions, including
deferred/inert, duplicate and zero-quantity rows. It uses the release-target
abilities when supplied and otherwise the authoritative source snapshot; it does
not fall back to generic class defaults.

The importer wires only the supported runtime action IDs (`spell.fire-bolt`,
`spell.chill-touch`, `spell.spare-the-dying`, `spell.cure-wounds`,
`spell.healing-word`, `spell.magic-missile`, `spell.guiding-bolt`,
`spell.inflict-wounds`, `spell.ray-of-frost`, `item.potion-of-healing`, and
existing equipped weapon families, including the authored Light Crossbow,
Warhammer and ordinary Trident profiles). `spell.magic-missile` uses a
dedicated three-missile force impact presentation; upcasting and independent
dart allocation are not implemented. `spell.guiding-bolt` uses a dedicated
radiant-bolt impact presentation; upcasting and its advantage rider are not
implemented. `spell.inflict-wounds` uses a dedicated necrotic claw impact
presentation; upcasting and additional spell riders are not implemented.
`spell.chill-touch` uses a dedicated spectral-hand projectile and impact
presentation; its undead disadvantage and no-regain-HP riders are not
implemented.
`spell.fire-bolt` uses a named fiery bolt projectile with the existing fire
impact/trail presentation; no additional spell rider is implemented.
`spell.cure-wounds` uses a restorative cross healing presentation and
`spell.healing-word` uses a rose-gold word-sigil healing presentation; upcasting
and additional healing riders are not implemented.
`spell.spare-the-dying` uses a dedicated stabilization halo presentation; it
does not heal, spend a slot or apply additional death-save riders.
`spell.ray-of-frost` uses a dedicated frost-ray projectile and impact
presentation in the existing host-authoritative ranged path for a 60 ft,
Intelligence, level-scaled cold attack; its speed-reduction rider is not
implemented. `item.potion-of-healing` uses a dedicated healing-vial
presentation, is consumed through the owner-authoritative network sheet-save
path and heals `2d4+2`; it is not an offline/direct-authority action yet.
Only Automated source rows receive runtime action IDs; deferred/item-granted rows
remain source records without granting an action. Other authored rows
remain visible records with their explicit disposition and do not become casts,
attacks or feature effects automatically.

The same command emits `Party-*.json` bridge templates under
`Assets/StreamingAssets/Characters` for the existing character picker. Only the
five level-nine party templates ship. Saved sheets take precedence by filename.

Use `VTT > Content > Publish Party Sheets` to refresh the item inclusion flags
from the coverage files and export existing character assets without rebuilding
the catalog. The full import recreates subassets. Keep manual presentation
work separate until the importer preserves those references.

`ContentCatalogAsset.LoadParty()` loads `Assets/Content/Authoring/Resources/PartyContentCatalog.asset`.
Editable rows carry definition IDs. Positive tracked stacks are included even
when there is no automated action. Duplicate, attunement, currency reference,
deferred and zero-count records stay in the source catalog. Spell entries with
the same name and casting source merge and retain prepared status.

## Example authoring order

1. Create `Presentation/FireBolt` and assign cast animation, projectile, cast
   effect, impact effect, `Fire`, and the release cue.
2. Create `Spells/FireBolt`, set the rules values and reference that profile.
3. Create `Weapons/Longsword`, set `rulesWeaponName` to `Longsword`, and reference
   a sword presentation profile.
4. Create `Items/Longsword`, mark it equippable, and reference the weapon definition.

The next slice is verifying one selected party sheet through the connected
encounter UI and exercising the supported action paths. Presentation profiles
remain optional until a supported action needs a distinct effect.
