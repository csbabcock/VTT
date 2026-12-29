using System.Collections.Generic;
using GameCore.PlayerData;
using UnityEngine;

namespace GameCore.Content
{
    [System.Serializable]
    public sealed class CharacterContentEntry
    {
        public string definitionId;
        [Min(0)] public int quantity = 1;
        public bool equipped;
        public bool prepared;
    }

    /// <summary>Editor-authored character preset. Runtime persistence remains JSON/plain data.</summary>
    [CreateAssetMenu(fileName = "CharacterSheet", menuName = "VTT/Content/Character Sheet")]
    public sealed class CharacterSheetAsset : ScriptableObject
    {
        [Header("Identity")]
        public string characterName;
        public string characterClass;
        public string subclass;
        public string race;
        public string background;
        public int level = 1;
        [Header("Abilities")]
        [Range(1, 30)] public int strength = 10;
        [Range(1, 30)] public int dexterity = 10;
        [Range(1, 30)] public int constitution = 10;
        [Range(1, 30)] public int intelligence = 10;
        [Range(1, 30)] public int wisdom = 10;
        [Range(1, 30)] public int charisma = 10;
        [Header("Combat")]
        public int maxHitPoints = 10;
        public int currentHitPoints = 10;
        public int armorClass = 10;
        public int initiative;
        public int walkingSpeed = 30;
        public int swimmingSpeed;
        public string hitDice;
        public int firstLevelSpellSlots;
        public string cureWoundsAbility = "CHA";
        [Header("Proficiencies")]
        public List<string> savingThrows = new();
        public List<string> skills = new();
        public List<string> expertise = new();
        public List<string> armor = new();
        public List<string> weaponProficiencies = new();
        public List<string> tools = new();
        public List<string> languages = new();
        [Header("Content IDs")]
        public List<CharacterContentEntry> items = new();
        public List<CharacterContentEntry> weapons = new();
        public List<CharacterContentEntry> spells = new();
        public List<CharacterContentEntry> features = new();
        public List<CharacterContentEntry> traits = new();

        public DnD5eCharacterData ToRuntime(ContentCatalogAsset catalog)
        {
            int maxHp = Mathf.Max(1, maxHitPoints);
            var result = new DnD5eCharacterData
            {
                characterName = characterName, characterClass = characterClass, subclass = subclass,
                race = race, background = background, level = level,
                strength = strength, dexterity = dexterity, constitution = constitution,
                intelligence = intelligence, wisdom = wisdom, charisma = charisma,
                maxHitPoints = maxHp, currentHitPoints = Mathf.Clamp(currentHitPoints > 0 ? currentHitPoints : maxHp, 0, maxHp),
                useAuthoredMaxHitPoints = true, armorClass = Mathf.Max(1, armorClass), initiative = initiative,
                walkingSpeed = walkingSpeed > 0 ? walkingSpeed : 30, swimmingSpeed = swimmingSpeed,
                hitDice = hitDice ?? "", firstLevelSpellSlots = Mathf.Max(0, firstLevelSpellSlots),
                cureWoundsAbility = string.IsNullOrWhiteSpace(cureWoundsAbility) ? "CHA" : cureWoundsAbility
            };
            result.proficientSavingThrows = new List<string>(savingThrows ?? new List<string>());
            result.proficientArmor = new List<string>(armor ?? new List<string>());
            result.proficientWeapons = new List<string>(weaponProficiencies ?? new List<string>());
            result.proficientTools = new List<string>(tools ?? new List<string>());
            result.languages = new List<string>(languages ?? new List<string>());
            result.SetProficientSkills(ParseSkills(skills));
            result.SetExpertiseSkills(ParseSkills(expertise));

            foreach (var entry in items ?? new List<CharacterContentEntry>())
            {
                if (entry == null || string.IsNullOrWhiteSpace(entry.definitionId) || catalog == null) continue;
                AddUnique(result.authoredItemIds, entry.definitionId);
                if (catalog.TryGetItem(entry.definitionId, out var item))
                {
                    if (entry.quantity <= 0 || item.sourceOnly) continue;
                    result.inventory.Add(new SheetItem { definitionId = item.id,
                        name = item.displayName,
                        quantity = Mathf.Max(1, entry.quantity), equipped = entry.equipped });
                }
                else if (entry.quantity > 0 && catalog.TryGetWeapon(entry.definitionId, out var weapon))
                    result.inventory.Add(new SheetItem { definitionId = weapon.id, name = weapon.rulesWeaponName, quantity = Mathf.Max(1, entry.quantity), equipped = entry.equipped });
            }
            foreach (var entry in weapons ?? new List<CharacterContentEntry>())
            {
                if (entry == null || string.IsNullOrWhiteSpace(entry.definitionId) || catalog == null ||
                    !catalog.TryGetWeapon(entry.definitionId, out var weapon)) continue;
                AddUnique(result.authoredWeaponIds, entry.definitionId);
                AddUnique(result.authoredWeaponIds, weapon.runtimeActionId);
            }
            foreach (var entry in spells ?? new List<CharacterContentEntry>())
            {
                if (entry == null || string.IsNullOrWhiteSpace(entry.definitionId) || catalog == null ||
                    !catalog.TryGetSpell(entry.definitionId, out var spell)) continue;
                AddUnique(result.authoredSpellIds, entry.definitionId);
                if (spell.sourceOnly) continue;
                AddUnique(result.authoredSpellIds, spell.runtimeActionId);
                string source = string.IsNullOrWhiteSpace(spell.castingSource) ? spell.school : spell.castingSource;
                var existing = result.spellbook.Find(s =>
                    string.Equals(s.name, spell.displayName, System.StringComparison.OrdinalIgnoreCase) &&
                    string.Equals(s.source, source, System.StringComparison.OrdinalIgnoreCase));
                if (existing != null)
                {
                    if (entry.prepared) existing.status = SpellRecordStatus.Prepared;
                    continue;
                }
                result.spellbook.Add(new SheetSpell { definitionId = spell.id, name = spell.displayName,
                    source = source, level = spell.level,
                    status = entry.prepared ? SpellRecordStatus.Prepared : SpellRecordStatus.Known });
            }
            CopyFeatures(features, false, result, catalog);
            CopyFeatures(traits, true, result, catalog);
            return result;
        }

        public string ToJson(ContentCatalogAsset catalog, bool prettyPrint = true) =>
            PlayerDataJsonLoader.ToJson(ToRuntime(catalog), prettyPrint);

        [ContextMenu("Validate IDs")]
        private void ValidateIds() => Debug.Log($"Character sheet '{name}' has {(items?.Count ?? 0)} item, {(weapons?.Count ?? 0)} weapon, {(spells?.Count ?? 0)} spell and {(features?.Count ?? 0) + (traits?.Count ?? 0)} feature/trait references.", this);

        private static void AddUnique(List<string> values, string value)
        {
            if (!string.IsNullOrWhiteSpace(value) && !values.Contains(value)) values.Add(value);
        }

        private static List<DnD5eSkill> ParseSkills(List<string> values)
        {
            var result = new List<DnD5eSkill>();
            foreach (var value in values ?? new List<string>())
            {
                var skill = DnD5eSkillExtensions.FromString(value);
                if (skill.HasValue && !result.Contains(skill.Value)) result.Add(skill.Value);
            }
            return result;
        }

        private static void CopyFeatures(List<CharacterContentEntry> entries, bool trait,
            DnD5eCharacterData result, ContentCatalogAsset catalog)
        {
            foreach (var entry in entries ?? new List<CharacterContentEntry>())
            {
                if (entry == null || string.IsNullOrWhiteSpace(entry.definitionId) || catalog == null ||
                    !catalog.TryGetFeature(entry.definitionId, out var definition)) continue;
                var target = trait ? result.authoredTraits : result.authoredFeatures;
                target.Add(new SheetFeature { id = definition.id, name = definition.displayName,
                    source = definition.sourceReference, disposition = definition.disposition, trait = trait });
            }
        }
    }
}
