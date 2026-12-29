using System;
using System.Collections;
using GameCore.Actors;
using GameCore.PlayerData;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

namespace GameCore.Networking
{
    public partial class NetworkCharacterIdentity : ISheetEditAuthority
    {
        private Action<string> _editCallback;
        private SheetEditData _pendingSheet;
        private int _editSequence;
        private bool _requestedByOwner;
        private int _localRequest;
        private int _ownerRequest;
        private bool _saveUnconfirmed;
        private Action<bool> _saveCompletion;

        public bool CanEditSheet => IsSpawned && NetworkObject.IsPlayerObject &&
            (IsOwner || (IsServer && SessionRoleLocator.IsDungeonMaster)) && GetSheetData() != null;

        public void RequestSheetEdit(string original, SheetEditData edit, Action<string> completed)
        {
            if (!CanEditSheet || _editCallback != null)
            {
                completed("Sheet unavailable or another edit is in progress.");
                return;
            }
            _editCallback = completed;
            int request = ++_localRequest;
            StartCoroutine(WaitForSheetResult(request));
            if (IsServer) BeginSheetSave(original, edit, false, request);
            else RequestSheetEditRpc(original, edit.Serialize(), request);
        }

        private IEnumerator WaitForSheetResult(int request)
        {
            yield return new WaitForSecondsRealtime(20);
            if (_localRequest == request && _editCallback != null)
                FinishSheetEdit("Save response timed out. Reopen the sheet to check its state.");
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
        private void RequestSheetEditRpc(string original, string json, int request)
        {
            if (!NetworkObject.IsPlayerObject) return;
            BeginSheetSave(original, ParseEdit(json), true, request);
        }

        private static SheetEditData ParseEdit(string json)
        {
            if (string.IsNullOrEmpty(json) || json.Length > SheetEditData.MaxSerializedLength) return null;
            try { return JsonUtility.FromJson<SheetEditData>(json); }
            catch (ArgumentException) { return null; }
        }

        // The host serializes concurrent DM/owner changes. Only the owner receives private fields.
        private void BeginSheetSave(string original, SheetEditData edit, bool fromOwner, int request,
            Action<bool> completion = null)
        {
            var data = GetSheetData();
            string error = "Invalid sheet values.";
            if (_pendingSheet != null) error = "Another edit is being saved. Try again.";
            else if (data == null || SheetEditData.FromSheet(data).Serialize() != original)
                error = "This sheet changed. Reopen it before editing.";
            else if (edit != null && edit.Validate(out error))
            {
                _pendingSheet = edit;
                _saveCompletion = completion;
                _requestedByOwner = fromOwner;
                _ownerRequest = request;
                int sequence = ++_editSequence;
                StartCoroutine(WaitForOwnerSave(sequence));
                SaveSheetOnOwnerRpc(original, edit.Serialize(), sequence);
                return;
            }
            completion?.Invoke(false);
            if (fromOwner) SheetResultRpc(request, error);
            else FinishSheetEdit(error);
        }

        private IEnumerator WaitForOwnerSave(int sequence)
        {
            yield return new WaitForSecondsRealtime(15);
            if (_pendingSheet != null && sequence == _editSequence)
            {
                _saveUnconfirmed = true;
                CompleteSheetSave(false);
            }
        }

        [Rpc(SendTo.Owner, InvokePermission = RpcInvokePermission.Server)]
        private void SaveSheetOnOwnerRpc(string original, string json, int sequence)
        {
            var edit = ParseEdit(json);
            bool saved = IsOwner && NetworkObject.IsPlayerObject && _playerActor.UsesLocalPlayerSheet &&
                edit != null && PlayerDataServiceLocator.Service is JsonPlayerDataService local &&
                local.TrySaveEdit(original, edit, out _);
            SheetSavedRpc(sequence, saved);
        }

        [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
        private void SheetSavedRpc(int sequence, bool saved)
        {
            if (_pendingSheet != null && sequence == _editSequence)
                CompleteSheetSave(saved);
        }

        private void CompleteSheetSave(bool saved)
        {
            var edit = _pendingSheet;
            _pendingSheet = null;
            var completion = _saveCompletion;
            _saveCompletion = null;
            var data = GetSheetData();
            string error = "Could not confirm the save on the player's computer. Check the file and reconnect.";
            bool applied = saved && data != null && edit.TryApply(data, out _);
            if (applied)
            {
                _displayName.Value = new FixedString128Bytes(data.characterName);
                _playerActor.SetDisplayName(data.characterName);
                ApplyCombatStateAuthoritative(CharacterCombatState.FromSheet(data));
                ActorRegistry.NotifyActorUpdated(_playerActor);
                error = "";
            }
            completion?.Invoke(applied);
            if (_requestedByOwner) SheetResultRpc(_ownerRequest, error);
            else FinishSheetEdit(error);
        }

        [Rpc(SendTo.Owner, InvokePermission = RpcInvokePermission.Server)]
        private void SheetResultRpc(int request, string error)
        {
            if (request == _localRequest) FinishSheetEdit(error);
        }

        private void FinishSheetEdit(string error)
        {
            var callback = _editCallback;
            _editCallback = null;
            callback?.Invoke(error);
        }
    }
}
