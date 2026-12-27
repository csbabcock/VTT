using System;
using GameCore.Interaction;
using GameCore.PlayerData;
using Unity.Netcode;
using UnityEngine;

namespace GameCore.Networking
{
    // In-scene NetworkObject. Contents are authored on the scene, never supplied by the client.
    [RequireComponent(typeof(NetworkObject))]
    public sealed class NetworkLootContainer : NetworkBehaviour, IWorldInteraction, IServerInteraction
    {
        [SerializeField] private string _item = "Torch";
        [SerializeField, Min(1)] private int _quantity = 1;
        [SerializeField] private Transform _lid;
        private readonly NetworkVariable<LootState> _state = new();
        private LootTransfer _transfer;

        public Transform Root => transform;
        public string Prompt => _state.Value switch
        {
            LootState.Available => $"Take {_item} × {_quantity}",
            LootState.Empty => "Empty",
            LootState.Saving => "Saving…",
            _ => "Check the owner save with the DM"
        };
        public bool Available => IsSpawned && _state.Value == LootState.Available;

        public override void OnNetworkSpawn()
        {
            if (IsServer)
            {
                _transfer = new LootTransfer();
                _transfer.Changed += Publish;
                Publish(_transfer.State);
            }
            _state.OnValueChanged += ShowState;
            ShowState(default, _state.Value);
            WorldInteractions.Register(this);
        }

        public override void OnNetworkDespawn()
        {
            WorldInteractions.Unregister(this);
            _state.OnValueChanged -= ShowState;
            if (_transfer != null) _transfer.Changed -= Publish;
        }

        private void Publish(LootState state) => _state.Value = state;
        private void ShowState(LootState previous, LootState current)
        {
            if (_lid != null) _lid.localRotation = Quaternion.Euler(current == LootState.Empty ? 75 : 0, 0, 0);
        }

        public void RequestUse(Action<string> complete)
        {
            var actor = NetworkManager.LocalClient?.PlayerObject?.GetComponent<NetworkCharacterIdentity>();
            if (actor == null || !IsSpawned) { complete("No active player."); return; }
            actor.RequestInteraction(NetworkObject, complete);
        }

        public void UseOnServer(Actors.IActor actor, Action<string> complete)
        {
            if (!IsServer || !IsSpawned) { complete("Container unavailable."); return; }
            _transfer.Take(actor.Transform.GetComponent<IInventoryRecipient>(), new ItemStack { name = _item, quantity = _quantity }, complete);
        }
    }
}
