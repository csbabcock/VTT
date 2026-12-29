using System;
using System.Collections.Generic;
using System.Linq;
using GameCore.Combat.Feedback;
using UnityEngine;

namespace GameCore.PlayerData
{
    [Serializable]
    public sealed class SheetItem
    {
        public const int MaxEntries = 32;
        public const int MaxNameLength = 48;
        public const int MaxQuantity = 999;

        public string definitionId = "";
        public string name = "";
        public int quantity = 1;
        public bool equipped;
        public string RulesName => DnD5eWeaponCalculator.RulesWeaponName(name);
        public bool CanEquip => quantity > 0 && CombatGear.Weapon(RulesName) != CombatProp.None;

        public static List<SheetItem> Copy(List<SheetItem> items) =>
            items?.Select(item => item == null ? new SheetItem() : new SheetItem
            {
                definitionId = item.definitionId, name = item.name, quantity = item.quantity, equipped = item.equipped
            }).ToList() ?? new List<SheetItem>();

        public static bool Validate(List<SheetItem> items, out string error)
        {
            if (items == null || items.Count > MaxEntries)
            {
                error = $"Use up to {MaxEntries} inventory entries.";
                return false;
            }
            for (int i = 0; i < items.Count; i++)
            {
                var item = items[i];
                if (item == null || string.IsNullOrWhiteSpace(item.name) || item.name.Length > MaxNameLength ||
                    item.name.Any(char.IsControl) || item.name != item.name.Trim())
                {
                    error = $"Item {i + 1} needs a name of up to {MaxNameLength} characters.";
                    return false;
                }
                if (item.quantity < 1 || item.quantity > MaxQuantity)
                {
                    error = $"Enter a quantity from 1 to {MaxQuantity} for item {i + 1}.";
                    return false;
                }
            }
            error = null;
            return true;
        }
    }

    // Only editable values cross the wire. Neither a filename nor combat state is accepted.
    [Serializable]
    public sealed class SheetEditData
    {
        public static readonly string[] Abilities = { "STR", "DEX", "CON", "INT", "WIS", "CHA" };
        public static readonly DnD5eSkill[] Skills = (DnD5eSkill[])Enum.GetValues(typeof(DnD5eSkill));
        public string characterName, background, alignment, playerName, sheetNotes;
        public List<SheetItem> inventory = new List<SheetItem>();
        public List<SheetSpell> spellbook = new List<SheetSpell>();
        public int[] scores;
        public bool[] saves;
        public int armorClass;
        // Indexed by DnD5eSkill. 0 = untrained, 1 = proficient, 2 = expertise.
        public int[] training;
        public string[] tools, languages, armor, weapons;


        public static SheetEditData FromSheet(DnD5eCharacterData data)
        {
            var trained = data.GetProficientSkills();
            var expertise = data.GetExpertiseSkills();
            return new SheetEditData
            {
                characterName = data.characterName ?? "", background = data.background ?? "",
                alignment = data.alignment ?? "", playerName = data.playerName ?? "",
                sheetNotes = data.sheetNotes ?? "",
                inventory = SheetItem.Copy(data.inventory),
                spellbook = SheetSpell.Copy(data.spellbook),
                scores = new[] { data.strength, data.dexterity, data.constitution,
                    data.intelligence, data.wisdom, data.charisma },
                armorClass = data.armorClass,
                saves = Abilities.Select(a => data.proficientSavingThrows.Contains(a)).ToArray(),
                training = Skills.Select(s => expertise.Contains(s) ? 2 : trained.Contains(s) ? 1 : 0).ToArray(),
                tools = data.proficientTools.ToArray(), languages = data.languages.ToArray(),
                armor = data.proficientArmor.ToArray(), weapons = data.proficientWeapons.ToArray()
            };
        }

        private static bool TextValid(string value) =>
            value != null && value.Length <= 80 && !value.Any(char.IsControl);

        private static bool ListValid(string[] values) =>
            values != null && values.Length <= 32 &&
            values.All(v => TextValid(v) && v.Length > 0 && v == v.Trim() && !v.Contains(";")) &&
            values.Distinct(StringComparer.OrdinalIgnoreCase).Count() == values.Length;

        // One equipped copy remains in a stack until its last item is removed.
        public bool TryChangeStack(string name, int delta, out string error)
        {
            name = name?.Trim();
            var items = SheetItem.Copy(inventory);
            int index = items.FindIndex(s => string.Equals(s.name, name, StringComparison.OrdinalIgnoreCase));
            long count = (index < 0 ? 0L : items[index].quantity) + delta;
            if (delta == 0 || count < 0 || count > 999)
            {
                error = "Choose a quantity from 1 to 999 within the stack limit.";
                return false;
            }
            if (index < 0) items.Add(new SheetItem { name = name, quantity = delta });
            else if (count == 0) items.RemoveAt(index);
            else
            {
                var stack = items[index];
                stack.quantity = (int)count;
                items[index] = stack;
            }
            if (!ValidInventory(items, out error)) return false;
            inventory = items;
            return true;
        }

        public bool TryEquip(string name, bool equipped, out string error)
        {
            int index = inventory.FindIndex(s => s.CanEquip &&
                string.Equals(s.name, name, StringComparison.OrdinalIgnoreCase));
            if (index < 0)
            {
                error = "Choose a carried weapon, focus or shield.";
                return false;
            }
            var items = SheetItem.Copy(inventory);
            items[index].equipped = equipped;
            if (!ValidInventory(items, out error)) return false;
            inventory = items;
            return true;
        }

        private static bool ValidInventory(IReadOnlyList<SheetItem> items, out string error)
        {
            error = null;
            if (items == null || items.Count > 32) error = "Carry up to 32 different items.";
            else if (items.Any(s => !TextValid(s.name) || string.IsNullOrWhiteSpace(s.name) ||
                     s.name != s.name.Trim() || s.name.Length > 48))
                error = "Enter an item name of up to 48 characters.";
            else if (items.Any(s => s.quantity < 1 || s.quantity > 999))
                error = "Each stack must contain 1 to 999 items.";
            else if (items.Count(s => s.equipped && CombatGear.IsWeapon(CombatGear.Weapon(s.RulesName))) > 1)
                error = "Equip one supported weapon from your inventory.";
            else if (items.Count(s => s.equipped && CombatGear.Weapon(s.RulesName) is CombatProp.Wand or CombatProp.Staff) > 1)
                error = "Equip one casting focus.";
            else if (items.Select(s => s.name).Distinct(StringComparer.OrdinalIgnoreCase).Count() != items.Count)
                error = "Combine items with the same name.";
            return error == null;
        }

        public bool Validate(out string error)
        {
            if (!TextValid(characterName) || string.IsNullOrWhiteSpace(characterName) ||
                System.Text.Encoding.UTF8.GetByteCount(characterName) > 120 ||
                !TextValid(background) || !TextValid(alignment) || !TextValid(playerName))
                error = "Enter a name. Use up to 80 characters per identity field and 120 bytes for the name.";
            else if (sheetNotes == null || sheetNotes.Length > 2000)
                error = "Keep the character notes within 2,000 characters.";
            else if (scores?.Length != 6 || scores.Any(n => n < 1 || n > 30))
                error = "Enter six ability scores between 1 and 30.";
            else if (armorClass < 1 || armorClass > 50)
                error = "Enter an armor class between 1 and 50.";
            else if (saves?.Length != 6 || training?.Length != Skills.Length || training.Any(t => t < 0 || t > 2))
                error = "Check your saving throws and skill training.";
            else if (!ListValid(tools) || !ListValid(languages) || !ListValid(armor) || !ListValid(weapons))
                error = "Use up to 32 distinct entries per list, each at most 80 characters.";
            else if (!SheetItem.Validate(inventory, out error) || !ValidInventory(inventory, out error) || !SheetSpell.Validate(spellbook, out error))
                return false;
            else if (Serialize().Length > MaxSerializedLength)
                error = "Sheet too large to save. Shorten notes or remove entries.";
            else { error = null; return true; }
            return false;
        }

        public bool TryApply(DnD5eCharacterData data, out string error)
        {
            if (!Validate(out error)) return false;
            int oldDex = data.dexterityModifier;
            int oldCon = data.constitutionModifier;
            data.characterName = characterName;
            data.background = background;
            data.alignment = alignment;
            data.playerName = playerName;
            data.sheetNotes = sheetNotes;
            data.inventory = SheetItem.Copy(inventory);
            data.spellbook = SheetSpell.Copy(spellbook);
            data.strength = scores[0]; data.dexterity = scores[1]; data.constitution = scores[2];
            data.intelligence = scores[3]; data.wisdom = scores[4]; data.charisma = scores[5];
            data.armorClass = armorClass;
            data.initiative += data.dexterityModifier - oldDex;
            data.proficientSavingThrows = Abilities.Where((_, i) => saves[i]).ToList();
            data.SetProficientSkills(Skills.Where((_, i) => training[i] > 0).ToList());
            data.SetExpertiseSkills(Skills.Where((_, i) => training[i] == 2).ToList());
            data.proficientTools = new List<string>(tools);
            data.languages = new List<string>(languages);
            data.proficientArmor = new List<string>(armor);
            data.proficientWeapons = new List<string>(weapons);
            if (!data.useAuthoredMaxHitPoints && oldCon != data.constitutionModifier)
            {
                data.maxHitPoints = CharacterHitPoints.GetDisplayMaxHp(data);
                data.currentHitPoints = CharacterHitPoints.ClampCurrent(data.currentHitPoints, data.maxHitPoints);
            }
            return true;
        }

        public const int MaxSerializedLength = 24576;
        public string Serialize() => JsonUtility.ToJson(this);
    }

    public interface ISheetEditAuthority
    {
        bool CanEditSheet { get; }
        void RequestSheetEdit(string original, SheetEditData edit, Action<string> completed);
    }
}
