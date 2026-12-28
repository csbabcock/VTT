using GameCore.PlayerData;

namespace GameCore.Combat.Definitions
{
    public sealed class LongswordAttackDefinition : IAttackDefinition
    {
        public const string Id = "longsword";
        public static readonly LongswordAttackDefinition Instance = new();
        public string AttackId => Id;
        public string DisplayName => DnD5eWeaponCalculator.Longsword;
        public string WeaponName => DisplayName;
        public AttackRangeKind RangeKind => AttackRangeKind.Melee5Feet;
        public ActionCostKind Cost => ActionCostKind.Action;

        public static IAttackDefinition ForSheet(ICharacterSheet sheet) =>
            DnD5eWeaponCalculator.HasLongswordEquipped(sheet) ? Instance :
            DnD5eWeaponCalculator.HasShortbowEquipped(sheet) ? RangedAttack.Shortbow : UnarmedStrikeAttackDefinition.Instance;
    }
}
