using GameCore.PlayerData;

namespace GameCore.Combat.Definitions
{
    /// <summary>Attack definition backed by the weapon currently equipped on the sheet.</summary>
    public sealed class EquippedWeaponAttackDefinition : IAttackDefinition
    {
        private readonly string _weaponName;
        private EquippedWeaponAttackDefinition(string weaponName) => _weaponName = weaponName;

        public string AttackId => "weapon:" + _weaponName.ToLowerInvariant().Replace(" ", "-");
        public string DisplayName => _weaponName;
        public string WeaponName => _weaponName;
        public AttackRangeKind RangeKind => AttackRangeKind.Melee5Feet;
        public ActionCostKind Cost => ActionCostKind.Action;

        public static IAttackDefinition ForSheet(ICharacterSheet sheet)
        {
            string weapon = DnD5eWeaponCalculator.GetEquippedWeaponName(sheet);
            if (string.IsNullOrEmpty(weapon)) return UnarmedStrikeAttackDefinition.Instance;
            if (weapon.Equals(DnD5eWeaponCalculator.Longsword, System.StringComparison.OrdinalIgnoreCase))
                return LongswordAttackDefinition.Instance;
            if (weapon.Equals("Longbow", System.StringComparison.OrdinalIgnoreCase)) return RangedAttack.Longbow;
            if (weapon.Equals("Shortbow", System.StringComparison.OrdinalIgnoreCase)) return RangedAttack.Shortbow;
            var properties = DnD5eWeaponCalculator.GetWeaponProperties(weapon);
            if (properties?.isRanged == true) return RangedAttack.ForWeapon(properties.Value.name);
            return new EquippedWeaponAttackDefinition(weapon);
        }

        public static bool Matches(string attackId, ICharacterSheet sheet) =>
            ForSheet(sheet).AttackId == attackId;
    }
}
