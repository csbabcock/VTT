# Content authoring templates

Create assets from the Unity Project window:

- `Create > VTT > Content > Presentation Profile`
- `Create > VTT > Content > Weapon Definition`
- `Create > VTT > Content > Spell Definition`
- `Create > VTT > Content > Item Definition`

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

## Example authoring order

1. Create `Presentation/FireBolt` and assign cast animation, projectile, cast
   effect, impact effect, `Fire`, and the release cue.
2. Create `Spells/FireBolt`, set the rules values and reference that profile.
3. Create `Weapons/Longsword`, set `rulesWeaponName` to `Longsword`, and reference
   a sword presentation profile.
4. Create `Items/Longsword`, mark it equippable, and reference the weapon definition.

The next implementation slice is the registry that maps these IDs to the existing
authoritative attack/cast services and presentation adapters. Until then these
assets are safe authoring templates and do not silently change current gameplay.
