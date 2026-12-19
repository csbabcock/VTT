using System;

namespace GameCore.PlayerData
{
    public enum RestKind : byte { SpendHitDie, LongRest, LongRestWithFoodAndWater, ShortRest }

    public static class CharacterRestRules
    {
        // Legacy sheets track one spent count. Spend in authored order and
        // recover the last spent dice first, including across mixed pools.
        public static (int total, int nextSides) HitDice(DnD5eCharacterData sheet, int used)
        {
            if (sheet == null || sheet.level < 1 || sheet.level > 20 ||
                string.IsNullOrWhiteSpace(sheet.hitDice) || sheet.hitDice.Length > 128)
                return default;

            int total = 0, next = 0;
            foreach (string term in sheet.hitDice.Split('+'))
            {
                var parts = term.Split('d', 'D');
                if (parts.Length != 2 || !int.TryParse(parts[0], out int count) ||
                    count < 1 || count > sheet.level - total ||
                    !int.TryParse(parts[1], out int sides) || sides is not (6 or 8 or 10 or 12))
                    return default;
                total += count;
                if (next == 0 && used < total) next = sides;
            }
            return total == sheet.level ? (total, next) : default;
        }

        public static bool CanRest(CharacterCombatState state, bool inEncounter) =>
            !inEncounter && CharacterCombatStateRules.CanMoveAndAct(state);

        public static CharacterCombatState Apply(CharacterCombatState state, DnD5eCharacterData sheet,
            RestKind kind, bool inEncounter, Func<int, int> roll)
        {
            if (sheet == null || !CanRest(state, inEncounter)) return state;

            int maxHp = CharacterHitPoints.GetDisplayMaxHp(sheet);
            var dice = HitDice(sheet, state.HitDiceUsed);
            switch (kind)
            {
                case RestKind.ShortRest:
                    state.Features = FeatureUseRules.RechargeShortRest(state.Features, sheet);
                    return state;
                case RestKind.SpendHitDie:
                    if (dice.nextSides == 0 || state.CurrentHitPoints >= maxHp) return state;
                    int result = roll(dice.nextSides);
                    if (result < 1 || result > dice.nextSides) return state;
                    state.Features = FeatureUseRules.RechargeShortRest(state.Features, sheet);
                    state.HitDiceUsed++;
                    int healing = Math.Max(0, result + sheet.constitutionModifier);
                    return CharacterCombatStateRules.Apply(state, maxHp, CombatSheetEdit.AdjustHp, healing);

                case RestKind.LongRest:
                case RestKind.LongRestWithFoodAndWater:
                    state.Features = default;
                    state.CurrentHitPoints = maxHp;
                    state.TemporaryHitPoints = 0;
                    if (dice.total > 0)
                        state.HitDiceUsed = Math.Max(0, Math.Min(state.HitDiceUsed, dice.total) - Math.Max(1, dice.total / 2));
                    if (kind == RestKind.LongRestWithFoodAndWater && state.ExhaustionLevel > 0)
                        state.ExhaustionLevel--;
                    return state;
                default:
                    return state;
            }
        }
    }
}
