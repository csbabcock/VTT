using GameCore.Combat.Models;
using Unity.Netcode;

namespace GameCore.Networking
{
    public struct CombatActionResultNetwork : INetworkSerializable
    {
        public bool Succeeded;
        public CombatFailureReason Failure;
        public bool Hit;
        public bool Critical;
        public int Damage;
        public int Natural;
        public int Total;
        public int ArmorClass;
        public string AttackerName;
        public string TargetName;
        public string AttackName;

        public static CombatActionResultNetwork FromCore(CombatActionResult result) => new()
        {
            Succeeded = result.Succeeded, Failure = result.FailureReason,
            Hit = result.AttackOutcome.DidHit, Critical = result.AttackOutcome.IsCritical,
            Damage = result.AttackOutcome.DamageAmount, Natural = result.AttackOutcome.AttackRollNatural,
            Total = result.AttackOutcome.AttackRollTotal, ArmorClass = result.AttackOutcome.TargetArmorClass,
            AttackerName = result.AttackerName, TargetName = result.TargetName, AttackName = result.AttackDisplayName
        };

        public CombatActionResult ToCore() => Succeeded
            ? CombatActionResult.Completed(Hit
                ? AttackOutcome.Hit(Damage, Critical, Natural, Total, ArmorClass)
                : AttackOutcome.Miss(Natural, Total, ArmorClass), AttackerName, TargetName, AttackName)
            : CombatActionResult.Failed(Failure, AttackerName, TargetName, AttackName);

        public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
        {
            serializer.SerializeValue(ref Succeeded);
            serializer.SerializeValue(ref Failure);
            serializer.SerializeValue(ref Hit);
            serializer.SerializeValue(ref Critical);
            serializer.SerializeValue(ref Damage);
            serializer.SerializeValue(ref Natural);
            serializer.SerializeValue(ref Total);
            serializer.SerializeValue(ref ArmorClass);
            serializer.SerializeValue(ref AttackerName);
            serializer.SerializeValue(ref TargetName);
            serializer.SerializeValue(ref AttackName);
        }
    }
}
