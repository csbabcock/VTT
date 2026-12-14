# Composable objects and item authoring

Planning only, 2026-12-11. User requested entity/component composition; no gameplay implementation authorized by this plan.

## Concrete goal

An entity with Inventory holds items. Add Map Representation and it has an image/token or 3D representation that can be placed and selected. Add Durability and it can have AC, HP and applicable saves, take damage and be destroyed. A chest is one configured combination, not the owner of all three systems.

| Capability | Responsibility | Example reuse |
| --- | --- | --- |
| Entity identity | Stable identity independent of controlling player; component state belongs to this identity. | Chest, creature, door, dropped object. |
| Inventory | Item instances, quantities and validated add/remove/transfer. | Chest, character, loot pile. |
| Map representation | Image/token/model, placement and selection adapter. | Chest sticker or 3D chest; neither requires HP. |
| Durability | Current/max HP and rules-facing defenses; explicit destruction transition. | Chest, door, destructible prop. |
| Interaction | Available actions derived from attached capabilities; host checks reach and permission. | Inspect, loot, open, activate. |
| Optional extensions | Lock, open/closed state, linked activation or trap behavior. | Locked chest, switch-operated door. |

Locks and traps are extension examples, not a commitment to a full trap editor before the first encounter. Inventory, representation and durability composition must be demonstrated before that encounter.

## Architecture boundaries

Follow [architecture standards](ARCHITECTURE_STANDARDS.md): plain C# state and services, thin Unity/network adapters, and MVP for substantive authoring UI. Component composition does not require a DOTS/ECS migration, universal plugin framework or rewriting existing characters. Introduce shared contracts only where the chest/character or chest/door cases demonstrate reuse.

Host validates transfers, damage, interaction permissions and component compatibility. Rendering cannot apply authoritative damage or own item contents. Missing capabilities produce unavailable actions, not silent failures. AC and saving-throw interpretation stay behind the existing ruleset boundary; objects do not automatically receive creature rules.

Persist entity and item instance IDs, component state, definition references, quantities and charges. Definitions are reusable templates; mutable HP/contents/charges belong to instances. Two chests sharing a template must not share mutable inventory.

Destruction needs an explicit policy. Proposed default for a loot chest: remove its usable chest representation and expose surviving contents as loot. Alternative content-destruction behavior must be configured explicitly. Host serialization of loot/destruction requests must prevent duplicate transfers. The default is a design proposal, not a confirmed table ruling.

## Item authoring

Start with ScriptableObject definitions editable in the Unity Inspector: stable ID, name, description, icon, category, stack limits, weight, equipment properties, supported modifiers/effects and optional charge configuration. Keep runtime item instances separate. Validate definitions before use and make unsupported effects visible.

Acceptance: author an example item from existing supported properties, instantiate it twice, equip/use one, and show that its quantity/charges do not mutate the other instance or the definition. Save/reload and host/client agreement must hold. This is roadmap I-06.

A future user-facing GUI should author the same definition model through a persistence adapter suitable for packaged builds. ScriptableObject assets alone are not a runtime content-saving solution. New combinations of implemented effects should need no code changes; genuinely new mechanics may need a new tested effect handler. Arbitrary user script execution is not required.

The nine named homebrew effects are deferred by the user. Item authoring is an extension goal, not an obligation to implement those effects now.

## Small verification slices

1. Inventory alone: two containers use the same transfer service; contested transfer succeeds once.
2. Add map representation: place/select the chest and show its inventory through the same service.
3. Add durability: damage a chest and a door through the shared authority path; inventory remains independent.
4. Destruction lifecycle: simultaneous damage/loot, configured content outcome, save/reload and repeat requests preserve consistent state.
5. Add a lock or linked activation using the existing interaction boundary when required, without editing the inventory implementation.

These map to I-01/I-02, O-01/O-03, O-06/O-07 and C-03. All six release systems remain required; composition is the implementation direction for the object and inventory requirements.
