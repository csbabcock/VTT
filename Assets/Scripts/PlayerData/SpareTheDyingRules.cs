using System;

namespace GameCore.PlayerData
{
    public interface ISpareTheDyingCaster
    {
        bool CanRequestCast { get; }
        bool HasCastAction { get; }
        void RequestSpareTheDying(Actors.IActor target, Action<string> completed);
    }

    /// <summary>Rules for Joan's authored Spare the Dying cantrip.</summary>
    public static class SpareTheDyingRules
    {
        public const int RangeFeet = 5;

        public static bool HasSpareTheDying(DnD5eCharacterData sheet) =>
            sheet != null && sheet.authoredSpellIds?.Contains("spell.spare-the-dying") == true;

        public static string BlockReason(DnD5eCharacterData sheet, CharacterCombatState state,
            bool onTurn, bool actionAvailable)
        {
            if (!HasSpareTheDying(sheet)) return "Spell not available on this sheet";
            if (!CharacterCombatStateRules.CanMoveAndAct(state)) return "Unable to act";
            if (!onTurn) return "Wait for your turn";
            if (!actionAvailable) return "Action already used";
            return null;
        }

        public static string Resolve(DnD5eCharacterData sheet, ref CharacterCombatState caster,
            ref CharacterCombatState recipient, int maxHp, bool onTurn, bool actionAvailable)
        {
            string blocked = BlockReason(sheet, caster, onTurn, actionAvailable);
            if (blocked != null) return blocked;
            CharacterLifeStatus life = CharacterCombatStateRules.GetLifeStatus(recipient);
            if (life == CharacterLifeStatus.Dead) return "Cannot stabilize a dead creature.";
            if (life != CharacterLifeStatus.Dying) return "Target must be at 0 HP and dying.";

            recipient = CharacterCombatStateRules.Apply(recipient, maxHp, CombatSheetEdit.Stabilize, 0);
            return null;
        }
    }
}
