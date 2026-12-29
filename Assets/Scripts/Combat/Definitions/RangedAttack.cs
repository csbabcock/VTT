using GameCore.PlayerData;
using UnityEngine;

namespace GameCore.Combat.Definitions
{
    public sealed class RangedAttack : IAttackDefinition
    {
        public static readonly RangedAttack Shortbow = new("shortbow", "Shortbow", 80);
        public static readonly RangedAttack Longbow = new("longbow", "Longbow", 150);
        public static readonly RangedAttack FireBolt = new("fire_bolt", "Fire Bolt", 120);
        public static readonly RangedAttack ChillTouch = new("chill_touch", "Chill Touch", 120);
        public static readonly RangedAttack RayOfFrost = new("ray_of_frost", "Ray of Frost", 60);
        public static readonly RangedAttack GuidingBolt = new("guiding_bolt", "Guiding Bolt", 120);

        // Authored party sheets opt in by stable action ID. Legacy single-class Wizard data keeps its prior behavior.
        public static bool CanUseFireBolt(ICharacterSheet sheet) =>
            sheet is DnD5eCharacterData data && data.level is >= 1 and <= 20 &&
            (data.authoredSpellIds?.Contains("spell.fire-bolt") == true ||
             (!data.HasAuthoredContent && string.Equals(data.characterClass?.Trim(), "Wizard", System.StringComparison.OrdinalIgnoreCase)));

        public static int FireDice(int level) => level >= 17 ? 4 : level >= 11 ? 3 : level >= 5 ? 2 : 1;

        public static bool CanUseChillTouch(ICharacterSheet sheet) =>
            sheet is DnD5eCharacterData data && data.level is >= 1 and <= 20 &&
            data.authoredSpellIds?.Contains("spell.chill-touch") == true;

        public static int ChillTouchDice(int level) => FireDice(level);

        public static bool CanUseRayOfFrost(ICharacterSheet sheet) =>
            sheet is DnD5eCharacterData data && data.level is >= 1 and <= 20 &&
            data.authoredSpellIds?.Contains("spell.ray-of-frost") == true;

        public static int RayOfFrostDice(int level) => FireDice(level);

        public static RangedAttack ForWeapon(string weaponName)
        {
            if (string.IsNullOrWhiteSpace(weaponName)) return null;
            int feet = weaponName.Trim() switch
            {
                "Blowgun" => 25,
                "Dart" => 60,
                "Hand Crossbow" => 30,
                "Heavy Crossbow" => 100,
                "Javelin" => 30,
                "Light Crossbow" => 80,
                "Longbow" => 150,
                "Net" => 15,
                "Shortbow" => 80,
                "Sling" => 30,
                _ => 0
            };
            return feet > 0 ? new RangedAttack("weapon:" + weaponName.Trim().ToLowerInvariant().Replace(" ", "-"), weaponName.Trim(), feet) : null;
        }

        public static bool CanUseGuidingBolt(ICharacterSheet sheet) =>
            sheet is DnD5eCharacterData data && data.level is >= 1 and <= 20 &&
            data.authoredSpellIds?.Contains("spell.guiding-bolt") == true;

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
            id == FireBolt.AttackId ? FireBolt :
            id == ChillTouch.AttackId ? ChillTouch :
            id == RayOfFrost.AttackId ? RayOfFrost :
            id == GuidingBolt.AttackId ? GuidingBolt : null;
    }
}
