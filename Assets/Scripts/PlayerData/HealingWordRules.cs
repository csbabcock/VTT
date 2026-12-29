using System;

namespace GameCore.PlayerData
{
    public interface IHealingWordCaster
    {
        bool CanRequestCast { get; }
        bool HasCastBonusAction { get; }
        void RequestHealingWord(Actors.IActor target, Action<string> completed);
    }

    /// <summary>Rules for the authored Healing Word party spell slice.</summary>
    public static class HealingWordRules
    {
        public static bool HasHealingWord(DnD5eCharacterData sheet) =>
            sheet != null && sheet.authoredSpellIds?.Contains("spell.healing-word") == true;

        public static int FirstLevelSlots(DnD5eCharacterData sheet) =>
            sheet != null && HasHealingWord(sheet) ? Math.Max(0, sheet.firstLevelSpellSlots) : 0;

        public static string BlockReason(DnD5eCharacterData sheet, CharacterCombatState state,
            bool onTurn, bool bonusActionAvailable)
        {
            if (!HasHealingWord(sheet)) return "Spell not available on this sheet";
            if (!CharacterCombatStateRules.CanMoveAndAct(state)) return "Unable to act";
            if (!onTurn) return "Wait for your turn";
            if (!bonusActionAvailable) return "Bonus action already used";
            if (FirstLevelSlots(sheet) <= state.Features.FirstLevelSlotsSpent) return "No level 1 slots left";
            return null;
        }

        public static string Resolve(DnD5eCharacterData sheet, ref CharacterCombatState caster,
            ref CharacterCombatState recipient, int maxHp, bool onTurn, bool bonusActionAvailable,
            Func<int, int> roll)
        {
            string blocked = BlockReason(sheet, caster, onTurn, bonusActionAvailable);
            if (blocked != null) return blocked;
            if (CharacterCombatStateRules.GetLifeStatus(recipient) == CharacterLifeStatus.Dead)
                return "Cannot heal a dead player.";
            if (recipient.CurrentHitPoints >= maxHp) return "Already at full HP";

            int healing = Math.Max(0, roll(4) + sheet.GetAbilityModifier(sheet.cureWoundsAbility));
            caster.Features.FirstLevelSlotsSpent++;
            recipient = CharacterCombatStateRules.Apply(recipient, maxHp, CombatSheetEdit.AdjustHp, healing);
            return null;
        }
    }
}
