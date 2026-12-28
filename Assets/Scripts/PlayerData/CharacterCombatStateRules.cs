namespace GameCore.PlayerData
{
    public enum CombatSheetEdit : byte
    {
        SetHp, AdjustHp, SetTemporaryHp, AdjustTemporaryHp, SetDeathSaves,
        ToggleCondition, SetExhaustion, AdjustExhaustion, SetInspiration,
        RollDeathSave, Stabilize, Revive
    }

    public enum CharacterLifeStatus { Conscious, Dying, Stable, Dead }

    /// <summary>Validation and clamping rules for <see cref="CharacterCombatState"/> fields.</summary>
    public static class CharacterCombatStateRules
    {
        public const int MaxDeathSaveCount = 3;
        public const int MaxExhaustionLevel = 6;

        // Terminal counts retain the outcome using the existing save/network representation.
        // Manual HP and pip corrections remain independent and take precedence.
        public static CharacterLifeStatus GetLifeStatus(CharacterCombatState state) =>
            state.CurrentHitPoints > 0 ? CharacterLifeStatus.Conscious :
            state.DeathSaveFailures >= 3 ? CharacterLifeStatus.Dead :
            state.DeathSaveSuccesses >= 3 ? CharacterLifeStatus.Stable : CharacterLifeStatus.Dying;

        public static bool CanMoveAndAct(CharacterCombatState state) =>
            GetLifeStatus(state) == CharacterLifeStatus.Conscious &&
            (state.ConditionFlags & (uint)DnD5eConditionFlags.Unconscious) == 0;

        public static bool CanRollDeathSave(CharacterCombatState state, bool encounterActive,
            ulong actorId, ulong currentActorId, ulong dueActorId) =>
            GetLifeStatus(state) == CharacterLifeStatus.Dying &&
            (!encounterActive || (actorId != 0 && actorId == currentActorId && actorId == dueActorId));

        // Apply one intent to the latest state. Absolute edits are manual corrections.
        public static CharacterCombatState Apply(CharacterCombatState state, int maxHp,
            CombatSheetEdit edit, int value, int secondary = 0, DnD5eCharacterData sheet = null)
        {
            if (edit is CombatSheetEdit.SetHp or CombatSheetEdit.SetDeathSaves or CombatSheetEdit.Stabilize ||
                (edit is CombatSheetEdit.AdjustHp or CombatSheetEdit.Revive && value > 0))
                CloseEnduranceOffer(ref state);
            switch (edit)
            {
                case CombatSheetEdit.SetHp:
                    state.CurrentHitPoints = CharacterHitPoints.ClampCurrent(value, maxHp);
                    break;
                case CombatSheetEdit.AdjustHp:
                    if (value < 0)
                        return ApplyDamage(state, maxHp, -(long)value, secondary != 0, sheet);
                    if (value > 0 && GetLifeStatus(state) != CharacterLifeStatus.Dead)
                    {
                        if (state.CurrentHitPoints == 0)
                            state.DeathSaveSuccesses = state.DeathSaveFailures = 0;
                        state.CurrentHitPoints = Adjust(state.CurrentHitPoints, value, maxHp);
                    }
                    break;
                case CombatSheetEdit.RollDeathSave:
                    return ApplyDeathSave(state, maxHp, value);
                case CombatSheetEdit.Stabilize:
                    if (GetLifeStatus(state) == CharacterLifeStatus.Dying)
                    {
                        state.DeathSaveSuccesses = 3;
                        state.DeathSaveFailures = 0;
                    }
                    break;
                case CombatSheetEdit.Revive:
                    if (value > 0 && maxHp > 0)
                    {
                        state.CurrentHitPoints = CharacterHitPoints.ClampCurrent(value, maxHp);
                        state.DeathSaveSuccesses = state.DeathSaveFailures = 0;
                    }
                    break;
                case CombatSheetEdit.SetTemporaryHp:
                    state.TemporaryHitPoints = ClampTemporaryHitPoints(value);
                    break;
                case CombatSheetEdit.AdjustTemporaryHp:
                    state.TemporaryHitPoints = Adjust(state.TemporaryHitPoints, value, int.MaxValue);
                    break;
                case CombatSheetEdit.SetDeathSaves:
                    state.DeathSaveSuccesses = ClampDeathSaveCount(value);
                    state.DeathSaveFailures = ClampDeathSaveCount(secondary);
                    break;
                case CombatSheetEdit.ToggleCondition:
                    if (value > 0 && (value & (value - 1)) == 0 &&
                        System.Enum.IsDefined(typeof(DnD5eConditionFlags), (uint)value))
                        state.ConditionFlags ^= (uint)value;
                    break;
                case CombatSheetEdit.SetExhaustion:
                    state.ExhaustionLevel = ClampExhaustion(value);
                    break;
                case CombatSheetEdit.AdjustExhaustion:
                    state.ExhaustionLevel = (byte)Adjust(state.ExhaustionLevel, value, MaxExhaustionLevel);
                    break;
                case CombatSheetEdit.SetInspiration:
                    state.HasInspiration = value != 0;
                    break;
            }
            return state;
        }

        public static CharacterCombatState ApplyDamage(CharacterCombatState state, int maxHp,
            long amount, bool critical = false, DnD5eCharacterData sheet = null)
        {
            if (amount <= 0 || GetLifeStatus(state) == CharacterLifeStatus.Dead) return state;
            CloseEnduranceOffer(ref state);
            long absorbed = System.Math.Min(state.TemporaryHitPoints, amount);
            state.TemporaryHitPoints -= (int)absorbed;
            amount -= absorbed;
            // Losing temporary HP still means taking damage while already at zero HP.
            if (amount <= 0 && state.CurrentHitPoints > 0) return state;

            int previousHp = state.CurrentHitPoints;
            long remaining = amount - previousHp;
            state.CurrentHitPoints = (int)System.Math.Max(0L, previousHp - amount);
            if (state.CurrentHitPoints > 0) return state;
            if (previousHp > 0 || GetLifeStatus(state) == CharacterLifeStatus.Stable)
                state.DeathSaveSuccesses = state.DeathSaveFailures = 0;
            if (maxHp > 0 && remaining >= maxHp)
                state.DeathSaveFailures = 3;
            else if (previousHp == 0)
                state.DeathSaveFailures = ClampDeathSaveCount(state.DeathSaveFailures + (critical ? 2 : 1));
            else if (state.Features.Endurance == EnduranceState.Ready && FeatureUseRules.HasOrcTraits(sheet))
                state.Features.Endurance = EnduranceState.Offered;
            return state;
        }

        public static CharacterCombatState ApplyDeathSave(CharacterCombatState state, int maxHp, int natural)
        {
            if (GetLifeStatus(state) != CharacterLifeStatus.Dying || natural < 1 || natural > 20)
                return state;
            CloseEnduranceOffer(ref state);
            if (natural == 20)
                return Apply(state, maxHp, CombatSheetEdit.AdjustHp, 1);
            if (natural < 10)
                state.DeathSaveFailures = ClampDeathSaveCount(state.DeathSaveFailures + (natural == 1 ? 2 : 1));
            else
                state.DeathSaveSuccesses = ClampDeathSaveCount(state.DeathSaveSuccesses + 1);
            if (state.DeathSaveSuccesses == 3 && state.DeathSaveFailures < 3)
                state.DeathSaveFailures = 0;
            return state;
        }

        private static void CloseEnduranceOffer(ref CharacterCombatState state)
        {
            if (state.Features.Endurance == EnduranceState.Offered)
                state.Features.Endurance = EnduranceState.Ready;
        }

        private static int Adjust(int current, int delta, int limit) =>
            (int)System.Math.Max(0L, System.Math.Min(limit, (long)current + delta));

        public static int ClampDeathSaveCount(int value)
        {
            if (value < 0)
                return 0;
            return value > MaxDeathSaveCount ? MaxDeathSaveCount : value;
        }

        public static byte ClampExhaustion(int value)
        {
            if (value < 0)
                return 0;
            return (byte)(value > MaxExhaustionLevel ? MaxExhaustionLevel : value);
        }

        public static int ClampTemporaryHitPoints(int value) => value < 0 ? 0 : value;
    }
}
