using GameCore.PlayerData;

namespace GameCore.Combat.Feedback
{
    public enum CombatProp : byte { None, Sword, Axe, Bow, Hammer, Wand, Staff, Shield, Arrow, Spark, Ring, Slash, Bowstring, Bolt, Ember, Trident, Missile, GuidingBolt, NecroticWounds, ChillTouch, RayOfFrost, FireBolt, CureWounds, HealingWord, SpareTheDying, PotionOfHealing }

    public static class CombatGear
    {
        public static CombatProp Weapon(string name) => name?.Trim().ToLowerInvariant() switch
        {
            "longsword" or "shortsword" or "greatsword" or "rapier" or "scimitar" or "dagger" => CombatProp.Sword,
            "battleaxe" or "handaxe" or "greataxe" or "axe" => CombatProp.Axe,
            "longbow" or "shortbow" or "light crossbow" or "hand crossbow" or "heavy crossbow" => CombatProp.Bow,
            "warhammer" => CombatProp.Hammer,
            "trident" => CombatProp.Trident,
            "wand" => CombatProp.Wand,
            "staff" or "quarterstaff" => CombatProp.Staff,
            "shield" => CombatProp.Shield,
            _ => CombatProp.None
        };

        public static bool IsWeapon(CombatProp prop) =>
        prop is CombatProp.Sword or CombatProp.Axe or CombatProp.Bow or CombatProp.Hammer or CombatProp.Trident;

        // One bit per visible family. Never replicate the inventory to observers.
        public static byte VisibleGear(DnD5eCharacterData sheet)
        {
            byte mask = 0;
            if (sheet?.inventory == null) return mask;
            foreach (var item in sheet.inventory)
            {
                if (item == null || !item.equipped || item.quantity <= 0) continue;
                var prop = Weapon(item.name);
                if (prop != CombatProp.None) mask |= (byte)(1 << (int)prop);
            }
            return mask;
        }

        public static bool Includes(byte mask, CombatProp prop) =>
            prop != CombatProp.None && (mask & (1 << (int)prop)) != 0;

        public static CombatProp Primary(byte mask)
        {
            foreach (var prop in new[] { CombatProp.Sword, CombatProp.Axe, CombatProp.Bow, CombatProp.Hammer, CombatProp.Trident, CombatProp.Wand, CombatProp.Staff })
                if (Includes(mask, prop)) return prop;
            return CombatProp.None;
        }

        public static bool Wears(DnD5eCharacterData sheet, CombatProp prop) =>
            prop != CombatProp.None && sheet?.inventory?.Exists(item =>
                item != null && item.equipped && item.quantity > 0 && Weapon(item.name) == prop) == true;

        public static CombatProp Focus(DnD5eCharacterData sheet) =>
            Wears(sheet, CombatProp.Wand) ? CombatProp.Wand :
            Wears(sheet, CombatProp.Staff) ? CombatProp.Staff : CombatProp.None;
    }
}
