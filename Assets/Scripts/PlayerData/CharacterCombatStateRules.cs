namespace GameCore.PlayerData
{
    public enum CombatSheetEdit : byte
    {
        SetHp, AdjustHp, SetTemporaryHp, AdjustTemporaryHp, SetDeathSaves,
        ToggleCondition, SetExhaustion, AdjustExhaustion, SetInspiration
    }

    /// <summary>Validation and clamping rules for <see cref="CharacterCombatState"/> fields.</summary>
    public static class CharacterCombatStateRules
    {
        public const int MaxDeathSaveCount = 3;
        public const int MaxExhaustionLevel = 6;

        // Apply one intent to the latest state. Absolute edits are manual corrections.
        public static CharacterCombatState Apply(CharacterCombatState state, int maxHp,
            CombatSheetEdit edit, int value, int secondary = 0)
        {
            switch (edit)
            {
                case CombatSheetEdit.SetHp:
                    state.CurrentHitPoints = CharacterHitPoints.ClampCurrent(value, maxHp);
                    break;
                case CombatSheetEdit.AdjustHp:
                    if (value < 0)
                    {
                        long absorbed = System.Math.Min(state.TemporaryHitPoints, -(long)value);
                        state.TemporaryHitPoints -= (int)absorbed;
                        value += (int)absorbed;
                    }
                    else if (value > 0 && state.CurrentHitPoints == 0)
                    {
                        state.DeathSaveSuccesses = state.DeathSaveFailures = 0;
                    }
                    state.CurrentHitPoints = Adjust(state.CurrentHitPoints, value, maxHp);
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
