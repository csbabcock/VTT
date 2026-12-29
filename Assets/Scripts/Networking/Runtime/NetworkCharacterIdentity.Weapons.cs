using System;
using GameCore.Combat.Feedback;
using GameCore.EncounterMode;
using GameCore.EncounterMode.Services;
using GameCore.Interaction;
using GameCore.PlayerData;
using Unity.Netcode;
using UnityEngine;

namespace GameCore.Networking
{
    public partial class NetworkCharacterIdentity : IWeaponDropper
    {
        private readonly NetworkVariable<bool> _heldWeapon = new();
        internal void StowWeapon() => _heldWeapon.Value = false;
        private void RefreshHeld(bool previous, bool current) => EquipmentPresentation.SetHeld(transform, current);

        public void DropWeapon(string name, Action<string> complete) => SendTransfer(name, 0, false, complete);
        internal void TakeWeapon(int id, bool hold, Action<string> complete) => SendTransfer("", id, hold, complete);

        private void SendTransfer(string name, int id, bool hold, Action<string> complete)
        {
            if (!IsSpawned || !IsOwner || !NetworkObject.IsPlayerObject || _interactionResult != null)
            {
                complete("Interaction unavailable or already pending.");
                return;
            }
            _interactionResult = complete;
            TransferWeaponRpc(name, id, hold);
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
        private void TransferWeaponRpc(string name, int id, bool hold)
        {
            if (!IsServer || !NetworkObject.IsPlayerObject) return;
            if (EncounterSessionLocator.Authority is not NetworkEncounterSession session || !session.IsSpawned ||
                !_playerActor || !CanMoveAndAct || _pendingSheet != null || _editCallback != null ||
                !EncounterTurnPolicy.CanAct(session.IsEncounterActive, session.CurrentTurnActorId, _playerActor.ActorId) ||
                GetSheetData() is not DnD5eCharacterData sheet)
            {
                InteractionResultRpc("Cannot move a weapon right now.");
                return;
            }
            var draft = SheetEditData.FromSheet(sheet);
            string original = draft.Serialize();
            SheetItem item;
            Vector3 landing = transform.position;
            if (id == 0)
            {
                if (!WeaponTransfer.Drop(draft, name, out item, out string error))
                {
                    InteractionResultRpc(error);
                    return;
                }
                var front = transform.position + transform.forward * .8f;
                if (Physics.Raycast(front + Vector3.up * .6f, Vector3.down, out var hit, 1.2f,
                    Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) && hit.normal.y > .6f)
                    landing = hit.point;
            }
            else
            {
                if (!session.Reserve(id, transform, out item))
                {
                    InteractionResultRpc("Move within 5 ft of an available weapon.");
                    return;
                }
                if (!WeaponTransfer.Take(draft, item, hold, out string error))
                {
                    session.FinishPickup(id, false, false);
                    InteractionResultRpc(error);
                    return;
                }
            }
            _saveUnconfirmed = false;
            BeginSheetSave(original, draft, false, 0, saved =>
            {
                if (!session || !session.IsSpawned) return;
                if (id != 0) session.FinishPickup(id, saved, _saveUnconfirmed);
                else if (saved) session.PublishWeapon(item, landing);
                if (!this || !IsSpawned) return;
                if (saved && id != 0 && hold) _heldWeapon.Value = true;
                InteractionResultRpc(saved ? (id == 0 ? "Dropped " : hold ? "Holding " : "Packed ") + item.name :
                    _saveUnconfirmed ? "Unconfirmed save. Check with the DM." : "Weapon transfer failed.");
            });
        }
    }
}
