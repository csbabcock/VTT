using System.Collections.Generic;
using GameCore.PlayerData;
using UnityEngine;

namespace GameCore.Content
{
    [System.Serializable]
    public sealed class CharacterContentEntry
    {
        public string definitionId;
        [Min(1)] public int quantity = 1;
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
        public int level = 1;
        [Header("Abilities")]
        [Range(1, 30)] public int strength = 10;
        [Range(1, 30)] public int dexterity = 10;
        [Range(1, 30)] public int constitution = 10;
        [Range(1, 30)] public int intelligence = 10;
        [Range(1, 30)] public int wisdom = 10;
        [Range(1, 30)] public int charisma = 10;
        [Header("Content IDs")]
        public List<CharacterContentEntry> items = new();
        public List<CharacterContentEntry> spells = new();

        public DnD5eCharacterData ToRuntime(ContentCatalogAsset catalog)
        {
            var result = new DnD5eCharacterData
            {
                characterName = characterName, characterClass = characterClass, subclass = subclass, level = level,
                strength = strength, dexterity = dexterity, constitution = constitution,
                intelligence = intelligence, wisdom = wisdom, charisma = charisma
            };
            foreach (var entry in items ?? new List<CharacterContentEntry>())
            {
                if (entry == null || string.IsNullOrWhiteSpace(entry.definitionId) || catalog == null) continue;
                if (catalog.TryGetItem(entry.definitionId, out var item))
                    result.inventory.Add(new SheetItem { name = item.weapon ? item.weapon.rulesWeaponName : item.displayName,
                        quantity = Mathf.Max(1, entry.quantity), equipped = entry.equipped });
                else if (catalog.TryGetWeapon(entry.definitionId, out var weapon))
                    result.inventory.Add(new SheetItem { name = weapon.rulesWeaponName, quantity = Mathf.Max(1, entry.quantity), equipped = entry.equipped });
            }
            foreach (var entry in spells ?? new List<CharacterContentEntry>())
            {
                if (entry == null || string.IsNullOrWhiteSpace(entry.definitionId) || catalog == null ||
                    !catalog.TryGetSpell(entry.definitionId, out var spell)) continue;
                result.spellbook.Add(new SheetSpell { name = spell.displayName, source = spell.school, level = spell.level,
                    status = entry.prepared ? SpellRecordStatus.Prepared : SpellRecordStatus.Known });
            }
            return result;
        }

        public string ToJson(ContentCatalogAsset catalog, bool prettyPrint = true) =>
            PlayerDataJsonLoader.ToJson(ToRuntime(catalog), prettyPrint);

        [ContextMenu("Validate IDs")]
        private void ValidateIds() => Debug.Log($"Character sheet '{name}' has {(items?.Count ?? 0)} item and {(spells?.Count ?? 0)} spell references.", this);
    }
}
