using System;
using System.Collections.Generic;
using GameCore.Combat.ActionEconomy;
using GameCore.Combat.Models;
using GameCore.PlayerData;
using GameCore.PlayerData.Rulesets;

namespace GameCore.Combat.Services
{
    /// <summary>
    /// Builds attack and damage modifiers from a character sheet and ruleset weapon data.
    /// </summary>
    public sealed class AttackStatBuilder
    {
        private readonly IRulesetCalculator _calculator;

        public AttackStatBuilder(IRulesetCalculator calculator)
        {
            _calculator = calculator ?? throw new ArgumentNullException(nameof(calculator));
        }

        public bool TryBuild(string weaponName, ICharacterSheet sheet, out AttackStats stats)
        {
            stats = default;
            if (sheet == null)
                return false;

            if (weaponName == Definitions.RangedAttack.FireBolt.DisplayName)
            {
                if (!Definitions.RangedAttack.CanUseFireBolt(sheet)) return false;
                stats = new AttackStats(sheet.GetAbilityModifier("INT") + sheet.ProficiencyBonus, 0,
                    Definitions.RangedAttack.FireDice(sheet.Level), 10, 0, "Fire");
                return true;
            }

            if (weaponName == Definitions.RangedAttack.ChillTouch.DisplayName)
            {
                if (!Definitions.RangedAttack.CanUseChillTouch(sheet)) return false;
                stats = new AttackStats(sheet.GetAbilityModifier("INT") + sheet.ProficiencyBonus, 0,
                    Definitions.RangedAttack.ChillTouchDice(sheet.Level), 8, 0, "Necrotic");
                return true;
            }

            if (weaponName == Definitions.RangedAttack.RayOfFrost.DisplayName)
            {
                if (!Definitions.RangedAttack.CanUseRayOfFrost(sheet)) return false;
                stats = new AttackStats(sheet.GetAbilityModifier("INT") + sheet.ProficiencyBonus, 0,
                    Definitions.RangedAttack.RayOfFrostDice(sheet.Level), 8, 0, "Cold");
                return true;
            }

            if (weaponName == Definitions.RangedAttack.GuidingBolt.DisplayName)
            {
                if (!Definitions.RangedAttack.CanUseGuidingBolt(sheet)) return false;
                stats = new AttackStats(GuidingBoltRules.SpellAttackBonus(sheet as DnD5eCharacterData), 0,
                    GuidingBoltRules.DamageDice, GuidingBoltRules.DamageDie, 0, "Radiant");
                return true;
            }

            var properties = _calculator.GetWeaponProperties(weaponName);
            if (!properties.HasValue)
                return false;

            var props = properties.Value;
            int strengthModifier = sheet.GetAbilityModifier("STR");
            int dexterityModifier = sheet.GetAbilityModifier("DEX");
            int abilityModifier = _calculator.GetWeaponAbilityModifier(
                weaponName,
                strengthModifier,
                dexterityModifier);

            var proficientWeapons = sheet.ProficientWeapons != null
                ? new List<string>(sheet.ProficientWeapons)
                : new List<string>();

            bool isProficient = _calculator.IsProficientWithWeapon(weaponName, proficientWeapons);
            int attackBonus = _calculator.CalculateWeaponAttackBonus(
                weaponName,
                abilityModifier,
                isProficient,
                sheet.Level);
            int damageModifier = _calculator.CalculateWeaponDamageModifier(weaponName, abilityModifier);

            // An unarmed strike always has an intrinsic 1 bludgeoning damage
            // before the attacker's Strength modifier. Keep that rule intact
            // even if a content provider omits the flat-base field.
            int flatBaseDamage = props.FlatBaseDamage;
            if (string.Equals(weaponName, "Unarmed Strike", StringComparison.OrdinalIgnoreCase)
                && props.DamageDice == 0
                && flatBaseDamage <= 0)
            {
                flatBaseDamage = 1;
            }

            stats = new AttackStats(
                attackBonus,
                flatBaseDamage,
                props.DamageDice,
                props.DamageDieType,
                damageModifier,
                props.DamageType);

            return true;
        }

        public readonly struct AttackStats
        {
            public AttackStats(
                int attackBonus,
                int flatBaseDamage,
                int damageDice,
                int damageDieType,
                int damageAbilityModifier,
                string damageType)
            {
                AttackBonus = attackBonus;
                FlatBaseDamage = flatBaseDamage;
                DamageDice = damageDice;
                DamageDieType = damageDieType;
                DamageAbilityModifier = damageAbilityModifier;
                DamageType = damageType ?? string.Empty;
            }

            public int AttackBonus { get; }
            public int FlatBaseDamage { get; }
            public int DamageDice { get; }
            public int DamageDieType { get; }
            public int DamageAbilityModifier { get; }
            public string DamageType { get; }

            public bool UsesFlatDamage => FlatBaseDamage > 0 && DamageDice == 0;
        }
    }
}
