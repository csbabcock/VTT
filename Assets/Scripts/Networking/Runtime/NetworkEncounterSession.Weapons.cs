using System;
using System.Collections.Generic;
using GameCore.Combat.Feedback;
using GameCore.Interaction;
using GameCore.PlayerData;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;

namespace GameCore.Networking
{
    public partial class NetworkEncounterSession
    {
        // Only public display data travels to observers. The host retains the source ID.
        // Netcode's generated serializer runs outside this class under CoreCLR.
        internal struct GroundWeapon : INetworkSerializable, IEquatable<GroundWeapon>
        {
            public int Id;
            public Vector3 Position;
            public FixedString512Bytes Name;
            public CombatProp Shape;
            public void NetworkSerialize<T>(BufferSerializer<T> serializer) where T : IReaderWriter
            {
                serializer.SerializeValue(ref Id);
                serializer.SerializeValue(ref Position);
                serializer.SerializeValue(ref Name);
                serializer.SerializeValue(ref Shape);
            }
            public bool Equals(GroundWeapon other) => Id == other.Id;
        }

        private NetworkList<GroundWeapon> _groundWeapons;
        private readonly Dictionary<int, SheetItem> _dropItems = new();
        private readonly Dictionary<int, Pickup> _pickups = new();
        private readonly HashSet<int> _reserved = new();
        private int _nextDrop;

        private void Awake() => _groundWeapons = new NetworkList<GroundWeapon>();

        private void StartWeaponDrops()
        {
            _groundWeapons.OnListChanged += DropChanged;
            foreach (var drop in _groundWeapons) ShowDrop(drop);
        }

        private void StopWeaponDrops()
        {
            _groundWeapons.OnListChanged -= DropChanged;
            foreach (var view in _pickups.Values) view.Remove();
            _pickups.Clear();
            _dropItems.Clear();
            _reserved.Clear();
            if (IsServer) _groundWeapons.Clear();
        }

        internal void PublishWeapon(SheetItem item, Vector3 position)
        {
            if (!IsServer || !IsSpawned) return;
            int id = ++_nextDrop;
            _dropItems.Add(id, item);
            _groundWeapons.Add(new GroundWeapon { Id = id, Position = position,
                Name = new FixedString512Bytes(item.name), Shape = CombatGear.Weapon(item.RulesName) });
        }

        internal bool Reserve(int id, Transform actor, out SheetItem item)
        {
            item = null;
            if (!IsServer || !_dropItems.TryGetValue(id, out var weapon) || _reserved.Contains(id)) return false;
            foreach (var drop in _groundWeapons)
            {
                if (drop.Id != id) continue;
                float cell = _encounterModeManager ? _encounterModeManager.GridCellSize : 1.524f;
                if (!Combat.Targeting.SurfaceRoll.InRange(actor.position, drop.Position, 5, cell)) return false;
                _reserved.Add(id);
                item = weapon;
                return true;
            }
            return false;
        }

        internal void FinishPickup(int id, bool saved, bool unknown)
        {
            // An ambiguous owner save must never make the same weapon claimable twice.
            if (!saved && unknown) return;
            _reserved.Remove(id);
            if (!saved) return;
            _dropItems.Remove(id);
            for (int i = 0; i < _groundWeapons.Count; i++)
                if (_groundWeapons[i].Id == id) { _groundWeapons.RemoveAt(i); break; }
        }

        private void DropChanged(NetworkListEvent<GroundWeapon> change)
        {
            if (change.Type == NetworkListEvent<GroundWeapon>.EventType.Add) ShowDrop(change.Value);
            else if (change.Type == NetworkListEvent<GroundWeapon>.EventType.RemoveAt &&
                _pickups.Remove(change.Value.Id, out var view)) view.Remove();
        }

        private void ShowDrop(GroundWeapon drop)
        {
            if (!IsClient || _pickups.ContainsKey(drop.Id)) return;
            var model = CombatEffect.Make(drop.Shape, null);
            model.name = drop.Name.ToString();
            var rotation = Quaternion.Euler(90, 30, 0);
            var bounds = model.GetComponent<MeshFilter>().sharedMesh.bounds;
            model.SetPositionAndRotation(drop.Position + Vector3.up * (bounds.extents.z + .015f)
                - rotation * bounds.center, rotation);
            var pickup = new Pickup(this, drop.Id, model);
            _pickups.Add(drop.Id, pickup);
            WorldInteractions.Register(pickup);
        }

        private sealed class Pickup : IWeaponPickup
        {
            private readonly NetworkEncounterSession _session;
            private readonly int _id;
            public Transform Root { get; }
            public bool Available => Root && _session && _session.IsSpawned;
            public string Prompt => "Put in inventory";
            public Pickup(NetworkEncounterSession session, int id, Transform root)
            {
                _session = session;
                _id = id;
                Root = root;
            }
            public void RequestUse(Action<string> complete) => Take(false, complete);
            public void RequestHold(Action<string> complete) => Take(true, complete);
            private void Take(bool hold, Action<string> complete)
            {
                if (!Available) { complete("Weapon unavailable."); return; }
                var actor = _session.NetworkManager.LocalClient?.PlayerObject?.GetComponent<NetworkCharacterIdentity>();
                if (!actor) { complete("No active player."); return; }
                actor.TakeWeapon(_id, hold, complete);
            }
            public void Remove()
            {
                WorldInteractions.Unregister(this);
                if (Root) UnityEngine.Object.Destroy(Root.gameObject);
            }
        }
    }
}
