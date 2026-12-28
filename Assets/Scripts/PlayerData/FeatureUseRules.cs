using System;
using System.Collections.Generic;

namespace GameCore.PlayerData
{
    public enum LimitedFeature : byte { BardicInspiration, DivineSense, ChannelDivinity, SecondWind, ActionSurge, LayOnHands, Indomitable, AdrenalineRush, RelentlessEndurance }

    public enum EnduranceState : byte { Ready, Offered, Spent }

    // Session counters store expenditure, so a change in maximum does not refill a pool.
    public struct FeatureUses : IEquatable<FeatureUses>
    {
        public byte BardicInspiration, DivineSense, ChannelDivinity, SecondWind, ActionSurge, LayOnHands, Indomitable, AdrenalineRush;
        public EnduranceState Endurance;
        public byte FirstLevelSlotsSpent;

        public int Spent(LimitedFeature feature) => feature switch
        {
            LimitedFeature.BardicInspiration => BardicInspiration,
            LimitedFeature.DivineSense => DivineSense,
            LimitedFeature.ChannelDivinity => ChannelDivinity,
            LimitedFeature.SecondWind => SecondWind,
            LimitedFeature.ActionSurge => ActionSurge,
            LimitedFeature.LayOnHands => LayOnHands,
            LimitedFeature.Indomitable => Indomitable,
            LimitedFeature.AdrenalineRush => AdrenalineRush,
            LimitedFeature.RelentlessEndurance => Endurance == EnduranceState.Spent ? 1 : 0,
            _ => 0
        };

        internal void Set(LimitedFeature feature, byte spent)
        {
            switch (feature)
            {
                case LimitedFeature.BardicInspiration: BardicInspiration = spent; break;
                case LimitedFeature.DivineSense: DivineSense = spent; break;
                case LimitedFeature.ChannelDivinity: ChannelDivinity = spent; break;
                case LimitedFeature.SecondWind: SecondWind = spent; break;
                case LimitedFeature.ActionSurge: ActionSurge = spent; break;
                case LimitedFeature.LayOnHands: LayOnHands = spent; break;
                case LimitedFeature.Indomitable: Indomitable = spent; break;
                case LimitedFeature.AdrenalineRush: AdrenalineRush = spent; break;
            }
        }

        public bool Equals(FeatureUses other) => BardicInspiration == other.BardicInspiration &&
            DivineSense == other.DivineSense && ChannelDivinity == other.ChannelDivinity &&
            SecondWind == other.SecondWind && ActionSurge == other.ActionSurge && LayOnHands == other.LayOnHands &&
            FirstLevelSlotsSpent == other.FirstLevelSlotsSpent && Indomitable == other.Indomitable && AdrenalineRush == other.AdrenalineRush &&
            Endurance == other.Endurance;
        public override bool Equals(object obj) => obj is FeatureUses other && Equals(other);
        public override int GetHashCode() =>
            HashCode.Combine(BardicInspiration, DivineSense, ChannelDivinity, SecondWind,
                ActionSurge, LayOnHands, Indomitable, HashCode.Combine(AdrenalineRush, Endurance, FirstLevelSlotsSpent));
    }

    public readonly struct FeaturePool
    {
        public readonly LimitedFeature Id;
        public readonly string Name;
        public readonly int Maximum;
        public readonly bool ShortRest;

        public FeaturePool(LimitedFeature id, string name, int maximum, bool shortRest)
        {
            Id = id;
            Name = name;
            Maximum = maximum;
            ShortRest = shortRest;
        }
    }

    public static class FeatureUseRules
    {
        public static IEnumerable<FeaturePool> Pools(DnD5eCharacterData sheet)
        {
            if (sheet == null || sheet.level < 1 || sheet.level > 20) yield break;
            if (HasOrcTraits(sheet))
            {
                yield return new FeaturePool(LimitedFeature.AdrenalineRush, "Adrenaline Rush", sheet.proficiencyBonus, false);
                yield return new FeaturePool(LimitedFeature.RelentlessEndurance, "Relentless Endurance", 1, false);
            }

            // Only single-class sheets provide a reliable class level.
            switch (sheet.characterClass?.Trim().ToLowerInvariant())
            {
                case "bard":
                    yield return new FeaturePool(LimitedFeature.BardicInspiration, "Bardic Inspiration",
                        Math.Max(1, sheet.charismaModifier), sheet.level >= 5);
                    break;
                case "paladin":
                    yield return new FeaturePool(LimitedFeature.DivineSense, "Divine Sense",
                        Math.Max(0, 1 + sheet.charismaModifier), false);
                    yield return new FeaturePool(LimitedFeature.LayOnHands, "Lay on Hands", 5 * sheet.level, false);
                    if (sheet.level >= 3)
                        yield return new FeaturePool(LimitedFeature.ChannelDivinity, "Channel Divinity", 1, true);
                    break;
                case "fighter":
                    yield return new FeaturePool(LimitedFeature.SecondWind, "Second Wind", 1, true);
                    if (sheet.level >= 2)
                        yield return new FeaturePool(LimitedFeature.ActionSurge, "Action Surge", sheet.level >= 17 ? 2 : 1, true);
                    if (sheet.level >= 9)
                        yield return new FeaturePool(LimitedFeature.Indomitable, "Indomitable",
                            sheet.level >= 17 ? 3 : sheet.level >= 13 ? 2 : 1, false);
                    break;
            }
        }

        internal static bool HasOrcTraits(DnD5eCharacterData sheet) =>
            sheet?.raceId == "race.orc" && sheet.level >= 1 && sheet.level <= 20;

        // This choice belongs to the hit, including hits outside the owner's turn.
        private static CharacterCombatState ResolveEndurance(CharacterCombatState state,
            DnD5eCharacterData sheet, bool refund, bool isDm)
        {
            if (!HasOrcTraits(sheet)) return state;
            if (refund)
            {
                if (isDm && state.Features.Endurance == EnduranceState.Spent)
                    state.Features.Endurance = EnduranceState.Ready;
                return state;
            }
            if (state.Features.Endurance != EnduranceState.Offered || state.CurrentHitPoints != 0 ||
                state.DeathSaveFailures != 0 || state.DeathSaveSuccesses != 0) return state;
            state.Features.Endurance = EnduranceState.Spent;
            state.CurrentHitPoints = 1;
            return state;
        }

        public static CharacterCombatState Record(CharacterCombatState state, DnD5eCharacterData sheet,
            LimitedFeature feature, bool refund, bool isDm, bool onTurn, int amount = 1)
        {
            if (amount < 1 || (feature != LimitedFeature.LayOnHands && amount != 1)) return state;
            if (feature == LimitedFeature.RelentlessEndurance)
                return ResolveEndurance(state, sheet, refund, isDm);
            // A DM can reconcile the ledger even after an off-turn reaction or knockout.
            if (!isDm && (refund || !onTurn || !CharacterCombatStateRules.CanMoveAndAct(state))) return state;
            foreach (var pool in Pools(sheet))
            {
                if (pool.Id != feature) continue;
                int spent = state.Features.Spent(feature);
                if (amount <= (refund ? spent : pool.Maximum - spent))
                    state.Features.Set(feature, (byte)(refund ? spent - amount : spent + amount));
                break;
            }
            return state;
        }

        public static FeatureUses RechargeShortRest(FeatureUses uses, DnD5eCharacterData sheet)
        {
            foreach (var pool in Pools(sheet))
                if (pool.ShortRest) uses.Set(pool.Id, 0);
            return uses;
        }
    }
}
