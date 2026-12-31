using System;
using GameCore.Combat.Feedback;
using GameCore.EncounterMode;
using GameCore.EncounterMode.Services;
using GameCore.PlayerData;
using Unity.Netcode;

namespace GameCore.Networking
{
    public partial class NetworkCharacterIdentity
    {
        private bool _potionUsePending;

        public bool CanRequestUse => IsSpawned && IsOwner && NetworkObject.IsPlayerObject;
        public bool HasUseAction => IsActionAvailable;

        public void RequestPotionOfHealing(Action<string> completed)
        {
            if (!CanRequestUse || _castResult != null || _potionUsePending)
            {
                completed?.Invoke("Potion use unavailable or already pending.");
                return;
            }
            _castResult = completed;
            CastPotionOfHealingRpc();
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
        private void CastPotionOfHealingRpc()
        {
            if (!IsServer) return;
            string error = ResolvePotionOfHealing();
            if (error != null) CastResultRpc(error);
        }

        private string ResolvePotionOfHealing()
        {
            var session = EncounterSessionLocator.Authority;
            var data = GetSheetData();
            if (session == null || !NetworkObject.IsPlayerObject || _playerActor == null || data == null)
                return "Potion use is unavailable.";
            if (_potionUsePending) return "Potion use already pending.";

            bool active = session.IsEncounterActive;
            bool onTurn = EncounterTurnPolicy.CanAct(active, session.CurrentTurnActorId, _playerActor.ActorId);
            var state = CombatState;
            var edit = SheetEditData.FromSheet(data);
            string original = edit.Serialize();
            string error = PotionOfHealingRules.Prepare(data, ref state, edit, MaxHitPoints, onTurn,
                !active || IsActionAvailable, new Combat.UnityRandomSource().RollDie, out int healing);
            if (error != null) return error;

            _potionUsePending = true;
            BeginSheetSave(original, edit, false, 0, saved =>
            {
                _potionUsePending = false;
                if (!saved)
                {
                    CastResultRpc("Could not save the consumed potion.");
                    return;
                }
                if (active && !TrySpendActionServer())
                {
                    CastResultRpc("Action already used");
                    return;
                }
                ApplyCombatStateAuthoritative(state);
                PresentPotionOfHealingRpc(healing, NetworkObjectId, CombatGear.Focus(data),
                    CombatGear.Wears(data, CombatProp.Shield));
                CastResultRpc($"{ReplicatedDisplayName} recovered {healing} HP and used one Potion of Healing.");
            });
            return null;
        }

        [Rpc(SendTo.ClientsAndHost, InvokePermission = RpcInvokePermission.Server)]
        private void PresentPotionOfHealingRpc(int healing, ulong userId, CombatProp focus, bool shield)
        {
            if (NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(userId, out var user))
                CombatGesture.Play(user.transform, focus, shield, transform, casting: true, potion: true);
            CombatEffect.Burst(transform, true, potionOfHealing: true);
            CombatTextPopup.ShowHealingAbove(transform, healing);
        }
    }
}
