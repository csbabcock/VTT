using System;
using GameCore.Combat.Feedback;
using GameCore.PlayerData;

namespace GameCore.Interaction
{
    public interface IWeaponDropper
    {
        void DropWeapon(string name, Action<string> complete);
    }

    public interface IWeaponPickup : IWorldInteraction
    {
        void RequestHold(Action<string> complete);
    }

    public static class WeaponTransfer
    {
        public static bool Supported(SheetItem item) => item != null && item.quantity > 0 &&
            CombatGear.IsWeapon(CombatGear.Weapon(item.RulesName));

        public static bool Drop(SheetEditData draft, string name, out SheetItem weapon, out string error)
        {
            weapon = null;
            error = "Choose a carried weapon.";
            var item = draft.inventory.Find(i => i.name == name);
            if (!Supported(item) || !draft.TryChangeStack(name, -1, out error)) return false;
            weapon = new SheetItem { name = item.name, definitionId = item.definitionId, quantity = 1 };
            return true;
        }

        public static bool Take(SheetEditData draft, SheetItem weapon, bool hold, out string error)
        {
            error = "Weapon unavailable.";
            if (!Supported(weapon)) return false;
            var stack = draft.inventory.Find(i => string.Equals(i.name, weapon.name, StringComparison.OrdinalIgnoreCase));
            if (stack != null && !string.Equals(stack.definitionId, weapon.definitionId, StringComparison.Ordinal))
            {
                error = "A different item has the same name. Rename it first.";
                return false;
            }
            if (!draft.TryChangeStack(weapon.name, 1, out error)) return false;
            foreach (var item in draft.inventory)
            {
                bool match = string.Equals(item.name, weapon.name, StringComparison.OrdinalIgnoreCase);
                if (match) item.definitionId = weapon.definitionId;
                if (hold && Supported(item)) item.equipped = match;
            }
            return true;
        }
    }
}
