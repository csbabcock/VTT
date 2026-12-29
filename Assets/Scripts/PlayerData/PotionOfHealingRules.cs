using System;
using System.Linq;

namespace GameCore.PlayerData
{
    public interface IPotionOfHealingUser
    {
        bool CanRequestUse { get; }
        bool HasUseAction { get; }
        void RequestPotionOfHealing(Action<string> completed);
    }

    /// <summary>Rules for the party's ordinary Potion of Healing consumable.</summary>
    public static class PotionOfHealingRules
    {
        public const string ItemName = "Potion of Healing";
        public const int HealingDice = 2;
        public const int HealingDie = 4;
        public const int FlatHealing = 2;

        public static int Quantity(DnD5eCharacterData sheet) => sheet?.inventory?.FirstOrDefault(item =>
            item != null && string.Equals(item.name, ItemName, StringComparison.OrdinalIgnoreCase))?.quantity ?? 0;

        public static bool HasPotion(DnD5eCharacterData sheet) => Quantity(sheet) > 0;

        public static string BlockReason(DnD5eCharacterData sheet, CharacterCombatState state,
            int maxHp, bool onTurn, bool actionAvailable)
        {
            if (!HasPotion(sheet)) return "No Potion of Healing available";
            if (!CharacterCombatStateRules.CanMoveAndAct(state)) return "Unable to act";
            if (!onTurn) return "Wait for your turn";
            if (!actionAvailable) return "Action already used";
            if (state.CurrentHitPoints >= maxHp) return "Already at full HP";
            return null;
        }

        public static string Prepare(DnD5eCharacterData sheet, ref CharacterCombatState state,
            SheetEditData edit, int maxHp, bool onTurn, bool actionAvailable, Func<int, int> roll,
            out int healing)
        {
            healing = 0;
            string blocked = BlockReason(sheet, state, maxHp, onTurn, actionAvailable);
            if (blocked != null) return blocked;
            if (edit?.inventory == null) return "Inventory unavailable";

            int index = edit.inventory.FindIndex(item => item != null &&
                string.Equals(item.name, ItemName, StringComparison.OrdinalIgnoreCase));
            if (index < 0 || edit.inventory[index].quantity < 1) return "No Potion of Healing available";

            healing = Math.Max(0, roll(HealingDie) + roll(HealingDie) + FlatHealing);
            edit.inventory[index].quantity--;
            if (edit.inventory[index].quantity == 0) edit.inventory.RemoveAt(index);
            if (!edit.Validate(out string error))
            {
                healing = 0;
                return error;
            }

            state = CharacterCombatStateRules.Apply(state, maxHp, CombatSheetEdit.AdjustHp, healing);
            return null;
        }
    }
}
