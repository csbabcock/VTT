using System;
using GameCore.Actors;
using GameCore.Combat.Feedback;
using GameCore.EncounterMode;
using GameCore.EncounterMode.Services;
using GameCore.PlayerData;
using Unity.Netcode;

namespace GameCore.Networking
{
    public partial class NetworkCharacterIdentity
    {
        private Action<string> _castResult;
        public bool CanRequestCast => IsSpawned && IsOwner && NetworkObject.IsPlayerObject;
        public bool HasCastAction => IsActionAvailable;
        public bool HasCastBonusAction => IsBonusActionAvailable;

        public void RequestCureWounds(IActor target, Action<string> completed)
        {
            var recipient = target?.Transform?.GetComponent<NetworkCharacterIdentity>();
            if (!CanRequestCast || recipient == null || !recipient.IsSpawned || _castResult != null)
            {
                completed?.Invoke("No available target or cast already pending.");
                return;
            }
            _castResult = completed;
            CastCureWoundsRpc(recipient.NetworkObjectId);
        }

        public void RequestHealingWord(IActor target, Action<string> completed)
        {
            var recipient = target?.Transform?.GetComponent<NetworkCharacterIdentity>();
            if (!CanRequestCast || recipient == null || !recipient.IsSpawned || _castResult != null)
            {
                completed?.Invoke("No available target or cast already pending.");
                return;
            }
            _castResult = completed;
            CastHealingWordRpc(recipient.NetworkObjectId);
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
        private void CastCureWoundsRpc(ulong targetId)
        {
            if (IsServer) CastResultRpc(ResolveCureWounds(targetId));
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
        private void CastHealingWordRpc(ulong targetId)
        {
            if (IsServer) CastResultRpc(ResolveHealingWord(targetId));
        }

        private string ResolveCureWounds(ulong targetId)
        {
            var session = EncounterSessionLocator.Authority;
            if (session == null || !NetworkObject.IsPlayerObject || _playerActor == null ||
                !NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(targetId, out var obj) ||
                !obj.IsPlayerObject || !obj.TryGetComponent<NetworkCharacterIdentity>(out var target) ||
                target.GetSheetData() == null) return "Choose a player character.";
            if (target != this && !WithinReach(target.transform)) return "Move within 5 ft.";

            bool active = session.IsEncounterActive;
            bool onTurn = EncounterTurnPolicy.CanAct(active, session.CurrentTurnActorId, _playerActor.ActorId);
            var caster = CombatState;
            var recipient = target.CombatState;
            int before = recipient.CurrentHitPoints;
            string error = CureWoundsRules.Resolve(GetSheetData(), ref caster, ref recipient, target.MaxHitPoints,
                onTurn, !active || Attacks.ActionAvailable, new Combat.UnityRandomSource().RollDie);
            if (error != null) return error;
            if (active && !TrySpendActionServer()) return "Action already used";
            if (target == this) recipient.Features = caster.Features;
            else ApplyCombatStateAuthoritative(caster);
            target.ApplyCombatStateAuthoritative(recipient);
            int restored = recipient.CurrentHitPoints - before;
            if (restored > 0) target.PresentHealingRpc(restored, NetworkObjectId, CombatGear.Focus(GetSheetData()),
                CombatGear.Wears(GetSheetData(), CombatProp.Shield));
            return $"{target.ReplicatedDisplayName} recovered {restored} HP.";
        }

        private string ResolveHealingWord(ulong targetId)
        {
            var session = EncounterSessionLocator.Authority;
            if (session == null || !NetworkObject.IsPlayerObject || _playerActor == null ||
                !NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(targetId, out var obj) ||
                !obj.IsPlayerObject || !obj.TryGetComponent<NetworkCharacterIdentity>(out var target) ||
                target.GetSheetData() == null) return "Choose a player character.";

            float feet = EncounterSessionLocator.Manager?.GridCellSize ?? 1.524f;
            if (target != this && !HealingWordInRange(target.transform, feet)) return "Choose a target within 60 ft.";

            bool active = session.IsEncounterActive;
            bool onTurn = EncounterTurnPolicy.CanAct(active, session.CurrentTurnActorId, _playerActor.ActorId);
            var caster = CombatState;
            var recipient = target.CombatState;
            int before = recipient.CurrentHitPoints;
            string error = HealingWordRules.Resolve(GetSheetData(), ref caster, ref recipient, target.MaxHitPoints,
                onTurn, !active || IsBonusActionAvailable, new Combat.UnityRandomSource().RollDie);
            if (error != null) return error;
            if (active && !TrySpendBonusActionServer()) return "Bonus action already used";
            if (target == this) recipient.Features = caster.Features;
            else ApplyCombatStateAuthoritative(caster);
            target.ApplyCombatStateAuthoritative(recipient);
            int restored = recipient.CurrentHitPoints - before;
            if (restored > 0) target.PresentHealingRpc(restored, NetworkObjectId, CombatGear.Focus(GetSheetData()),
                CombatGear.Wears(GetSheetData(), CombatProp.Shield));
            return $"{target.ReplicatedDisplayName} recovered {restored} HP.";
        }

        private bool HealingWordInRange(UnityEngine.Transform target, float cellSize)
        {
            if (target == null || cellSize <= 0) return false;
            return UnityEngine.Vector3.Distance(transform.position, target.position) <= 12f * cellSize + .001f;
        }

        [Rpc(SendTo.ClientsAndHost, InvokePermission = RpcInvokePermission.Server)]
        private void PresentHealingRpc(int restored, ulong casterId, CombatProp focus, bool shield)
        {
            if (NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(casterId, out var caster))
                CombatGesture.Play(caster.transform, focus, shield, transform, casting: true);
            CombatEffect.Burst(transform, true);
            CombatTextPopup.ShowHealingAbove(transform, restored);
        }

        [Rpc(SendTo.Owner, InvokePermission = RpcInvokePermission.Server)]
        private void CastResultRpc(string result)
        {
            var callback = _castResult;
            _castResult = null;
            callback?.Invoke(result);
        }
    }
}
