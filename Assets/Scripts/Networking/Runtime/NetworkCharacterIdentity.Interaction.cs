using System;
using GameCore.EncounterMode;
using GameCore.EncounterMode.Services;
using GameCore.Interaction;
using GameCore.PlayerData;
using Unity.Netcode;

namespace GameCore.Networking
{
    public interface IServerInteraction
    {
        void UseOnServer(Actors.IActor actor, Action<string> complete);
    }

    public partial class NetworkCharacterIdentity : IInventoryRecipient
    {
        private Action<string> _interactionResult;

        private bool WithinReach(UnityEngine.Transform target)
        {
            var manager = EncounterSessionLocator.Manager;
            return Combat.Targeting.MeleeRangeQuery.IsWithinMeleeReach(transform, target,
                manager?.GridGenerator, manager != null ? manager.GridCellSize : 1.524f);
        }

        internal void RequestInteraction(NetworkObject target, Action<string> complete)
        {
            if (!IsSpawned || !IsOwner || !NetworkObject.IsPlayerObject || _interactionResult != null)
            {
                complete("Interaction unavailable or already pending.");
                return;
            }
            _interactionResult = complete;
            UseObjectRpc(target.NetworkObjectId);
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
        private void UseObjectRpc(ulong targetId)
        {
            if (!IsServer || !NetworkObject.IsPlayerObject) return;
            var session = EncounterSessionLocator.Authority;
            if (session == null || _playerActor == null || !CanMoveAndAct ||
                !EncounterTurnPolicy.CanAct(session.IsEncounterActive, session.CurrentTurnActorId, _playerActor.ActorId))
            {
                InteractionResultRpc("You cannot act right now.");
                return;
            }
            if (!NetworkManager.SpawnManager.SpawnedObjects.TryGetValue(targetId, out var target) ||
                !target.TryGetComponent<IServerInteraction>(out var interaction))
            {
                InteractionResultRpc("That object is unavailable.");
                return;
            }
            if (!WithinReach(target.transform))
            {
                InteractionResultRpc("Move within 5 ft and try again.");
                return;
            }
            interaction.UseOnServer(_playerActor, result =>
            {
                if (this != null && IsSpawned) InteractionResultRpc(result);
            });
        }

        [Rpc(SendTo.Owner, InvokePermission = RpcInvokePermission.Server)]
        private void InteractionResultRpc(string message)
        {
            var callback = _interactionResult;
            _interactionResult = null;
            callback?.Invoke(message);
        }

        void IInventoryRecipient.Grant(string item, int quantity, Action<SaveOutcome, string> complete)
        {
            if (!IsServer || !CanEditSheet || _pendingSheet != null || _editCallback != null)
            {
                complete(SaveOutcome.Rejected, "Sheet busy or unavailable.");
                return;
            }
            var draft = SheetEditData.FromSheet(GetSheetData());
            string original = draft.Serialize();
            if (!draft.TryChangeStack(item, quantity, out string error))
            {
                complete(SaveOutcome.Rejected, error);
                return;
            }
            _saveUnconfirmed = false;
            RequestSheetEdit(original, draft, message => complete(
                string.IsNullOrEmpty(message) ? SaveOutcome.Applied :
                _saveUnconfirmed ? SaveOutcome.Unknown : SaveOutcome.Rejected, message));
        }
    }
}
