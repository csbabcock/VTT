using System;

namespace GameCore.PlayerData
{
    public interface IMagicMissileCaster
    {
        bool CanRequestCast { get; }
        bool HasCastAction { get; }
        void RequestMagicMissile(Actors.IActor target, Action<string> completed);
    }

    /// <summary>Rules for the authored Magic Missile party spell slice.</summary>
    public static class MagicMissileRules
    {
        public const int DartCount = 3;
        public const int DartDie = 4;
        public const int FlatDamage = 3;
        public const int RangeFeet = 120;

        public static bool HasMagicMissile(DnD5eCharacterData sheet) =>
            sheet != null && sheet.authoredSpellIds?.Contains("spell.magic-missile") == true;

        public static int FirstLevelSlots(DnD5eCharacterData sheet) =>
            sheet != null && HasMagicMissile(sheet) ? Math.Max(0, sheet.firstLevelSpellSlots) : 0;

        public static string BlockReason(DnD5eCharacterData sheet, CharacterCombatState state,
            bool onTurn, bool actionAvailable)
        {
            if (!HasMagicMissile(sheet)) return "Spell not available on this sheet";
            if (!CharacterCombatStateRules.CanMoveAndAct(state)) return "Unable to act";
            if (!onTurn) return "Wait for your turn";
            if (!actionAvailable) return "Action already used";
            if (FirstLevelSlots(sheet) <= state.Features.FirstLevelSlotsSpent) return "No level 1 slots left";
            return null;
        }

        public static string Resolve(DnD5eCharacterData sheet, ref CharacterCombatState caster,
            ref CharacterCombatState recipient, int maxHp, bool onTurn, bool actionAvailable,
            Func<int, int> roll, out int damage, DnD5eCharacterData recipientSheet = null)
        {
            damage = 0;
            string blocked = BlockReason(sheet, caster, onTurn, actionAvailable);
            if (blocked != null) return blocked;
            if (CharacterCombatStateRules.GetLifeStatus(recipient) == CharacterLifeStatus.Dead)
                return "Cannot target a dead creature.";

            for (int i = 0; i < DartCount; i++)
                damage += Math.Max(0, roll(DartDie));
            damage += FlatDamage;
            caster.Features.FirstLevelSlotsSpent++;
            recipient = CharacterCombatStateRules.ApplyDamage(recipient, maxHp, damage, false, recipientSheet);
            return null;
        }
    }
}
