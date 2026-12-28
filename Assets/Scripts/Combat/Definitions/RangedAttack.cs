using GameCore.PlayerData;
using UnityEngine;

namespace GameCore.Combat.Definitions
{
    public sealed class RangedAttack : IAttackDefinition
    {
        public static readonly RangedAttack Shortbow = new("shortbow", "Shortbow", 80);
        public static readonly RangedAttack Longbow = new("longbow", "Longbow", 150);
        public static readonly RangedAttack FireBolt = new("fire_bolt", "Fire Bolt", 120);

        // Representative single-class Wizard with Fire Bolt known. Manual spellbook notes grant nothing.
        public static bool CanUseFireBolt(ICharacterSheet sheet) =>
            sheet is DnD5eCharacterData data && data.level is >= 1 and <= 20 &&
            string.Equals(data.characterClass?.Trim(), "Wizard", System.StringComparison.OrdinalIgnoreCase);

        public static int FireDice(int level) => level >= 17 ? 4 : level >= 11 ? 3 : level >= 5 ? 2 : 1;

        public string AttackId { get; }
        public string DisplayName { get; }
        public string WeaponName => DisplayName;
        public int Feet { get; }
        public AttackRangeKind RangeKind => AttackRangeKind.Ranged;
        public ActionCostKind Cost => ActionCostKind.Action;

        private RangedAttack(string id, string name, int feet)
        {
            AttackId = id;
            DisplayName = name;
            Feet = feet;
        }

        public bool InRange(Vector3 from, Vector3 to, float cellSize)
        {
            float limit = Feet / 5f * cellSize;
            return cellSize > 0 && float.IsFinite(limit) && Vector3.Distance(from,to) <= limit + .001f;
        }

        public static RangedAttack Find(string id) => id == Shortbow.AttackId ? Shortbow :
            id == Longbow.AttackId ? Longbow :
            id == FireBolt.AttackId ? FireBolt : null;
    }
}
