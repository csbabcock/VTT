using GameCore.PlayerData;

namespace GameCore.Combat.Feedback
{
    public enum CombatProp : byte { None, Sword, Axe, Bow, Wand, Staff, Shield, Arrow, Spark, Ring, Slash, Bowstring, Bolt, Ember }

    public static class CombatGear
    {
        public static CombatProp Weapon(string name) => name?.Trim().ToLowerInvariant() switch
        {
            "longsword" or "shortsword" or "greatsword" => CombatProp.Sword,
            "battleaxe" or "handaxe" or "greataxe" or "axe" => CombatProp.Axe,
            "longbow" or "shortbow" => CombatProp.Bow,
            "wand" => CombatProp.Wand,
            "staff" or "quarterstaff" => CombatProp.Staff,
            "shield" => CombatProp.Shield,
            _ => CombatProp.None
        };

        public static bool Wears(DnD5eCharacterData sheet, CombatProp prop) =>
            prop != CombatProp.None && sheet?.inventory?.Exists(item =>
                item != null && item.equipped && item.quantity > 0 && Weapon(item.name) == prop) == true;

        public static CombatProp Focus(DnD5eCharacterData sheet) =>
            Wears(sheet, CombatProp.Wand) ? CombatProp.Wand :
            Wears(sheet, CombatProp.Staff) ? CombatProp.Staff : CombatProp.None;
    }
}
