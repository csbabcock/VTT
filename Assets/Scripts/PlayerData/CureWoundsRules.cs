using System;

namespace GameCore.PlayerData
{
    public interface ICureWoundsCaster
    {
        bool CanRequestCast { get; }
        bool HasCastAction { get; }
        void RequestCureWounds(Actors.IActor target, Action<string> completed);
    }

    // Authored party sheets opt in by stable action ID. Legacy Paladin data keeps its prior behavior.
    public static class CureWoundsRules
    {
        public static bool HasCureWounds(DnD5eCharacterData sheet) =>
            sheet != null && (sheet.authoredSpellIds?.Contains("spell.cure-wounds") == true ||
                (!sheet.HasAuthoredContent && sheet.spellbook?.Exists(spell => spell != null &&
                    string.Equals(spell.name, "Cure Wounds", StringComparison.OrdinalIgnoreCase) && spell.IsPrepared) == true));

        public static int FirstLevelSlots(DnD5eCharacterData sheet)
        {
            if (sheet == null) return 0;
            if (sheet.firstLevelSpellSlots > 0 && HasCureWounds(sheet)) return sheet.firstLevelSpellSlots;
            if (sheet.HasAuthoredContent || sheet.level < 2 || sheet.level > 20 ||
                !string.Equals(sheet.characterClass?.Trim(), "Paladin", StringComparison.OrdinalIgnoreCase)) return 0;
            return sheet.level == 2 ? 2 : sheet.level < 5 ? 3 : 4;
        }

        public static string BlockReason(DnD5eCharacterData sheet, CharacterCombatState state,
            bool onTurn, bool actionAvailable)
        {
            if (!CharacterCombatStateRules.CanMoveAndAct(state)) return "Unable to act";
            if (!onTurn) return "Wait for your turn";
            if (!actionAvailable) return "Action already used";
            if (FirstLevelSlots(sheet) <= state.Features.FirstLevelSlotsSpent) return "No level 1 slots left";
            return null;
        }

        public static string Resolve(DnD5eCharacterData sheet, ref CharacterCombatState caster,
            ref CharacterCombatState recipient, int maxHp, bool onTurn, bool actionAvailable, Func<int, int> roll)
        {
            string blocked = BlockReason(sheet, caster, onTurn, actionAvailable);
            if (blocked != null) return blocked;
            if (CharacterCombatStateRules.GetLifeStatus(recipient) == CharacterLifeStatus.Dead)
                return "Cannot heal a dead player.";
            if (recipient.CurrentHitPoints >= maxHp) return "Already at full HP";
            int healing = Math.Max(0, roll(8) + sheet.GetAbilityModifier(sheet.cureWoundsAbility));
            caster.Features.FirstLevelSlotsSpent++;
            recipient = CharacterCombatStateRules.Apply(recipient, maxHp, CombatSheetEdit.AdjustHp, healing);
            return null;
        }
    }
}
