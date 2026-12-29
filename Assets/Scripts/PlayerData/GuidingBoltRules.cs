using System;

namespace GameCore.PlayerData
{
    public interface IGuidingBoltCaster
    {
        bool CanRequestCast { get; }
        bool HasCastAction { get; }
        void RequestGuidingBolt(Actors.IActor target, Action<string> completed);
    }

    /// <summary>Rules for the authored Guiding Bolt party spell slice.</summary>
    public static class GuidingBoltRules
    {
        public const int DamageDice = 4;
        public const int DamageDie = 6;
        public const int RangeFeet = 120;

        public static bool HasGuidingBolt(DnD5eCharacterData sheet) =>
            sheet != null && sheet.authoredSpellIds?.Contains("spell.guiding-bolt") == true;

        public static int FirstLevelSlots(DnD5eCharacterData sheet) =>
            sheet != null && HasGuidingBolt(sheet) ? Math.Max(0, sheet.firstLevelSpellSlots) : 0;

        public static int SpellAttackBonus(DnD5eCharacterData sheet) =>
            sheet == null ? 0 : sheet.GetAbilityModifier(sheet.cureWoundsAbility) + sheet.proficiencyBonus;

        public static string BlockReason(DnD5eCharacterData sheet, CharacterCombatState state,
            bool onTurn, bool actionAvailable)
        {
            if (!HasGuidingBolt(sheet)) return "Spell not available on this sheet";
            if (!CharacterCombatStateRules.CanMoveAndAct(state)) return "Unable to act";
            if (!onTurn) return "Wait for your turn";
            if (!actionAvailable) return "Action already used";
            if (FirstLevelSlots(sheet) <= state.Features.FirstLevelSlotsSpent) return "No level 1 slots left";
            return null;
        }

        public static string Resolve(DnD5eCharacterData sheet, ref CharacterCombatState caster,
            ref CharacterCombatState recipient, int maxHp, int targetArmorClass, bool onTurn,
            bool actionAvailable, Func<int, int> roll, out int natural, out int total,
            out bool hit, out int damage, DnD5eCharacterData recipientSheet = null)
        {
            natural = total = damage = 0;
            hit = false;
            string blocked = BlockReason(sheet, caster, onTurn, actionAvailable);
            if (blocked != null) return blocked;
            if (CharacterCombatStateRules.GetLifeStatus(recipient) == CharacterLifeStatus.Dead)
                return "Cannot target a dead creature.";

            natural = roll(20);
            total = natural + SpellAttackBonus(sheet);
            hit = natural != 1 && (natural == 20 || total >= targetArmorClass);
            if (hit)
            {
                int dice = natural == 20 ? DamageDice * 2 : DamageDice;
                for (int i = 0; i < dice; i++)
                    damage += Math.Max(0, roll(DamageDie));
                recipient = CharacterCombatStateRules.ApplyDamage(recipient, maxHp, damage, natural == 20,
                    recipientSheet);
            }

            caster.Features.FirstLevelSlotsSpent++;
            return null;
        }
    }
}
