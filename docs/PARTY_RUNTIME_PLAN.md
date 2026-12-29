# Party inventory and spell delivery

Finish a small playable set before expanding the library. Use the five level-nine
release sheets as fixtures. Keep 2014 rules as the working baseline.

## 1. Publish the party data (initial checkpoint complete)

| Character | Inventory stacks | Spell entries |
| --- | ---: | ---: |
| Apateon | 9 | 27 |
| Gideon | 27 | 45 |
| Joan | 31 | 57 |
| Rowan | 22 | 75 |
| Sergio | 21 | 0 |

The catalog retains 664 source rows across all categories. Counts describe
editable records, not distinct database definitions or working actions.
Reconcile deferred possessions, currency and equipped flags against the PDFs
before declaring parity. Check Joan's weapon selection explicitly.

## 2. Prove join and persistence

1. Start with Joan and Rowan on a host and one client. Compare sheet, live
   inventory, spellbook, visible gear and slot counts with published data.
2. Seed only new characters. Version saves and backfill missing IDs only on
   unambiguous matches. Preserve existing edits, deletions and spent resources.
3. Equip Rowan's trident, consume one potion and change preparation. Rejoin and
   restart the host. Verify each change once, including on a late observer.
   Test rejection of stale writes, forged IDs and another player's edits.

## 3. Make inventory interactive

1. Separate reusable definition IDs from source rows and owned instance IDs.
   Index definitions once per campaign. Bind rules to trusted IDs so renaming
   never changes an action. Keep labels, quantities, charges and equipment in saves.
2. Add a searchable inventory tab and detail panel using the existing sheet
   controls. Start with a potion, Returning Trident and one tracked tool.
3. Route add, equip, unequip, use, rename and confirmed removal through a shared
   host command service. Check owner permissions and DM overrides. Show why
   unavailable actions are disabled. Test the 32-stack limit before adding gear.

## 4. Reuse the controls for spells

1. Add catalog search, details, grant, remove, rename and prepare. Recompute
   allowed actions after each change. Filter source duplicates and inert records.
2. Separate target selection from resolution. Start with self and creature,
   then objects, points, areas and multiple targets. Preview range and legality.
   Allow free placement for DM narration independently of rules resolution.
3. Verify Fire Bolt, Cure Wounds and Magic Missile first. Check cancellation,
   invalid targets, slot spending and reconnects. Track partial rules explicitly.

## 5. Produce models and effects in parallel once IDs are stable

- Fit low-poly trident, sword and shield to hand and stowed sockets on the
  player rig. Check scale, grip, clipping and observer visibility during movement
  and attacks. Then do bows, crossbows, axes, hammers, foci and carried props.
- Give every spell a school, animation cue and cast, travel and impact profile.
  Reuse school effects with spell-specific timing and geometry. Start with
  fiery projectile, touch heal and three force darts. Pool effects and verify
  one playback per cast across peers. Keep damage independent of presentation.

## 6. Extend coverage in small batches

Finish party gear and spells first. Audit every entry for data, UI, rules,
visuals, save/reload and multiplayer separately. Then add basic handbook
equipment in batches of five by family, starting with simple melee weapons,
ranged weapons and ammo, armor, adventuring gear and tools. Add spells in
batches of three by level and targeting pattern, starting with cantrips.
Require a repeatable import, unique IDs, focused tests and a connected
demonstration before marking any batch playable.
