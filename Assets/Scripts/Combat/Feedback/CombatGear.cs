using GameCore.PlayerData;

namespace GameCore.Combat.Feedback
{
    public enum CombatProp : byte { None, Sword, Axe, Bow, Hammer, Wand, Staff, Shield, Arrow, Spark, Ring, Slash, Bowstring, Bolt, Ember, Trident, Missile, GuidingBolt, NecroticWounds, ChillTouch, RayOfFrost, FireBolt, CureWounds, HealingWord, SpareTheDying, PotionOfHealing }

    public static class CombatGear
    {
        // Crossbows share the carried model but keep their original firing gesture.
        public static bool UsesBowDraw(string weapon) =>
            weapon?.Trim().ToLowerInvariant() is "shortbow" or "longbow";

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

        // Bit zero was unused. Preserve the other seven wire values.
        private static byte GearBit(CombatProp prop) => prop switch
        {
            CombatProp.Trident => 1,
            >= CombatProp.Sword and <= CombatProp.Shield => (byte)(1 << (int)prop),
            _ => 0
        };

        // One bit per visible family. Never replicate the inventory to observers.
        public static byte VisibleGear(DnD5eCharacterData sheet)
        {
            byte mask = 0;
            if (sheet?.inventory == null) return mask;
            foreach (var item in sheet.inventory)
            {
                if (item == null || !item.equipped || item.quantity <= 0) continue;
                var prop = Weapon(item.RulesName);
                if (prop != CombatProp.None) mask |= GearBit(prop);
            }
            return mask;
        }

        public static bool Includes(byte mask, CombatProp prop) =>
            (mask & GearBit(prop)) != 0;

        public static string MeleeSet(byte mask)
        {
            bool shield = Includes(mask, CombatProp.Shield);
            return Primary(mask) switch
            {
                CombatProp.Sword or CombatProp.Axe or CombatProp.Hammer => shield ? "MeleeShield" : "Melee",
                CombatProp.Trident => shield ? "TridentShield" : "Trident",
                _ => null
            };
        }

        public static CombatProp Primary(byte mask)
        {
            foreach (var prop in new[] { CombatProp.Sword, CombatProp.Axe, CombatProp.Bow, CombatProp.Hammer, CombatProp.Trident, CombatProp.Wand, CombatProp.Staff })
                if (Includes(mask, prop)) return prop;
            return CombatProp.None;
        }

        public static bool Wears(DnD5eCharacterData sheet, CombatProp prop) =>
            prop != CombatProp.None && sheet?.inventory?.Exists(item =>
                item != null && item.equipped && item.quantity > 0 && Weapon(item.RulesName) == prop) == true;

        public static CombatProp Focus(DnD5eCharacterData sheet) =>
            Wears(sheet, CombatProp.Wand) ? CombatProp.Wand :
            Wears(sheet, CombatProp.Staff) ? CombatProp.Staff : CombatProp.None;
    }
}
