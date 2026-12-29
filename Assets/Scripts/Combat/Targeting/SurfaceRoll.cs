using System;
using GameCore.Combat.Definitions;
using GameCore.Combat.Feedback;
using GameCore.Combat.Services;
using GameCore.PlayerData;
using GameCore.PlayerData.Rulesets;
using UnityEngine;

namespace GameCore.Combat.Targeting
{
    // A scenery roll has no recipient, AC, resource spend or HP mutation.
    public static class SurfaceRoll
    {
        public static bool InRange(Vector3 from, Vector3 to, int feet, float cellSize) =>
            feet > 0 && cellSize > 0 && float.IsFinite(cellSize) &&
            Vector3.Distance(from, to) <= feet / 5f * cellSize + .001f;

        public static string Resolve(DnD5eCharacterData sheet, IAttackDefinition attack,
            CombatProp spell, Func<int, int> roll)
        {
            int Dice(int count, int sides, int bonus = 0)
            {
                for (int i = 0; i < count; i++) bonus += roll(sides);
                return Math.Max(0, bonus);
            }

            if (spell == CombatProp.SpareTheDying) return "Stabilize";
            if (spell is CombatProp.CureWounds or CombatProp.HealingWord)
                return $"+{Dice(1, spell == CombatProp.CureWounds ? 8 : 4, sheet.GetAbilityModifier(sheet.cureWoundsAbility))} healing";
            if (spell == CombatProp.Missile)
                return $"{Dice(MagicMissileRules.DartCount, MagicMissileRules.DartDie, MagicMissileRules.FlatDamage)} force";
            if (spell == CombatProp.NecroticWounds)
                return $"{Dice(InflictWoundsRules.DamageDice, InflictWoundsRules.DamageDie)} necrotic";
            if (spell == CombatProp.GuidingBolt)
                return $"{Dice(GuidingBoltRules.DamageDice, GuidingBoltRules.DamageDie)} radiant";
            if (attack == null) return null;
            var builder = new AttackStatBuilder(RulesetCalculatorFactory.GetDefaultCalculator());
            if (!builder.TryBuild(attack.WeaponName, sheet, out var stats)) return null;
            return $"{Dice(stats.DamageDice, stats.DamageDieType, stats.FlatBaseDamage + stats.DamageAbilityModifier)} {stats.DamageType}";
        }
    }
}
