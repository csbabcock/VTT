using System;
using GameCore.PlayerData;
using Unity.Netcode;

namespace GameCore.Networking
{
    /// <summary>Netcode-serializable transport form of <see cref="CharacterCombatState"/>.</summary>
    public struct CharacterCombatStateNetwork : INetworkSerializable, IEquatable<CharacterCombatStateNetwork>
    {
        public int CurrentHitPoints;
        public int TemporaryHitPoints;
        public int HitDiceUsed;
        public FeatureUses Features;
        public int DeathSaveSuccesses;
        public int DeathSaveFailures;
        public uint ConditionFlags;
        public byte ExhaustionLevel;
        public bool HasInspiration;

        public static CharacterCombatStateNetwork FromCore(CharacterCombatState state)
        {
            return new CharacterCombatStateNetwork
            {
                CurrentHitPoints = state.CurrentHitPoints,
                TemporaryHitPoints = state.TemporaryHitPoints,
                HitDiceUsed = state.HitDiceUsed,
                Features = state.Features,
                DeathSaveSuccesses = state.DeathSaveSuccesses,
                DeathSaveFailures = state.DeathSaveFailures,
                ConditionFlags = state.ConditionFlags,
                ExhaustionLevel = state.ExhaustionLevel,
                HasInspiration = state.HasInspiration,
            };
        }

        public CharacterCombatState ToCore()
        {
            return new CharacterCombatState
            {
                CurrentHitPoints = CurrentHitPoints,
                TemporaryHitPoints = TemporaryHitPoints,
                HitDiceUsed = HitDiceUsed,
                Features = Features,
                DeathSaveSuccesses = DeathSaveSuccesses,
                DeathSaveFailures = DeathSaveFailures,
                ConditionFlags = ConditionFlags,
                ExhaustionLevel = ExhaustionLevel,
                HasInspiration = HasInspiration,
            };
        }

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref CurrentHitPoints);
            serializer.SerializeValue(ref TemporaryHitPoints);
            serializer.SerializeValue(ref DeathSaveSuccesses);
            serializer.SerializeValue(ref DeathSaveFailures);
            serializer.SerializeValue(ref ConditionFlags);
            serializer.SerializeValue(ref ExhaustionLevel);
            serializer.SerializeValue(ref HasInspiration);
            serializer.SerializeValue(ref HitDiceUsed);
            serializer.SerializeValue(ref Features.BardicInspiration);
            serializer.SerializeValue(ref Features.DivineSense);
            serializer.SerializeValue(ref Features.ChannelDivinity);
            serializer.SerializeValue(ref Features.SecondWind);
            serializer.SerializeValue(ref Features.ActionSurge);
            serializer.SerializeValue(ref Features.LayOnHands);
            serializer.SerializeValue(ref Features.FirstLevelSlotsSpent);
            serializer.SerializeValue(ref Features.Indomitable);
            serializer.SerializeValue(ref Features.AdrenalineRush);
            serializer.SerializeValue(ref Features.Endurance);
        }

        public bool Equals(CharacterCombatStateNetwork other)
        {
            return CurrentHitPoints == other.CurrentHitPoints
                   && TemporaryHitPoints == other.TemporaryHitPoints
                   && HitDiceUsed == other.HitDiceUsed
                   && Features.Equals(other.Features)
                   && DeathSaveSuccesses == other.DeathSaveSuccesses
                   && DeathSaveFailures == other.DeathSaveFailures
                   && ConditionFlags == other.ConditionFlags
                   && ExhaustionLevel == other.ExhaustionLevel
                   && HasInspiration == other.HasInspiration;
        }

        public override bool Equals(object obj) => obj is CharacterCombatStateNetwork other && Equals(other);

        public override int GetHashCode()
        {
            unchecked
            {
                int hash = CurrentHitPoints;
                hash = (hash * 397) ^ TemporaryHitPoints;
                hash = (hash * 397) ^ HitDiceUsed;
                hash = (hash * 397) ^ Features.GetHashCode();
                hash = (hash * 397) ^ DeathSaveSuccesses;
                hash = (hash * 397) ^ DeathSaveFailures;
                hash = (hash * 397) ^ (int)ConditionFlags;
                hash = (hash * 397) ^ ExhaustionLevel;
                hash = (hash * 397) ^ HasInspiration.GetHashCode();
                return hash;
            }
        }
    }
}
