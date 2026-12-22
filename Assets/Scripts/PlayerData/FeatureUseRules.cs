using System;
using System.Collections.Generic;

namespace GameCore.PlayerData
{
    public enum LimitedFeature : byte { BardicInspiration, DivineSense, ChannelDivinity, SecondWind, ActionSurge, LayOnHands, Indomitable, AdrenalineRush }

    // Session counters store expenditure, so a change in maximum does not refill a pool.
    public struct FeatureUses : IEquatable<FeatureUses>
    {
        public byte BardicInspiration, DivineSense, ChannelDivinity, SecondWind, ActionSurge, LayOnHands, Indomitable, AdrenalineRush;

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
            Indomitable == other.Indomitable && AdrenalineRush == other.AdrenalineRush;
        public override bool Equals(object obj) => obj is FeatureUses other && Equals(other);
        public override int GetHashCode() =>
            HashCode.Combine(BardicInspiration, DivineSense, ChannelDivinity, SecondWind, ActionSurge, LayOnHands, Indomitable, AdrenalineRush);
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
            if (sheet.raceId == "race.orc")
                yield return new FeaturePool(LimitedFeature.AdrenalineRush, "Adrenaline Rush", sheet.proficiencyBonus, false);

            // Only single-class sheets provide a reliable class level.
            switch (sheet.characterClass?.Trim().ToLowerInvariant())
            {
                case "bard":
                    yield return new FeaturePool(LimitedFeature.BardicInspiration, "Bardic Inspiration",
                        Math.Max(1, sheet.charismaModifier), sheet.level >= 5);
                    break;
                case "paladin":
                    yield return new FeaturePool(LimitedFeature.LayOnHands, "Lay on Hands", 5 * sheet.level, false);
                    yield return new FeaturePool(LimitedFeature.DivineSense, "Divine Sense",
                        Math.Max(0, 1 + sheet.charismaModifier), false);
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

        public static CharacterCombatState Record(CharacterCombatState state, DnD5eCharacterData sheet,
            LimitedFeature feature, bool refund, bool isDm, bool onTurn, int amount = 1)
        {
            if (amount < 1 || (feature != LimitedFeature.LayOnHands && amount != 1)) return state;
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
