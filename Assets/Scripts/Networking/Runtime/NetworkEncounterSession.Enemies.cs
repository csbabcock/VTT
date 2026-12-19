using System.Collections.Generic;
using GameCore.Actors;
using GameCore.DmTools;
using GameCore.EncounterMode.Services;
using GameCore.PlayerData;
using Unity.Netcode;
using Unity.Netcode.Components;
using UnityEngine;

namespace GameCore.Networking
{
    public partial class NetworkEncounterSession : IEnemyRosterAuthority
    {
        private sealed class EnemySnapshot
        {
            public NetworkObject Object;
            public DnD5eCharacterData InitialSheet;
            public Vector3 Position;
            public Quaternion Rotation;
        }

        private readonly Dictionary<ulong, EnemySnapshot> _enemies = new();
        public bool CanManageEnemies => IsSpawned && IsServer && SessionRoleLocator.IsDungeonMaster;

        public bool CanControlEnemy(ulong actorId)
        {
            if (!CanManageEnemies) return false;
            var actor = ActorRegistry.GetById(actorId);
            var identity = actor?.Transform?.GetComponent<NetworkCharacterIdentity>();
            return identity != null && identity.IsSpawned && !identity.NetworkObject.IsPlayerObject
                && identity.OwnerClientId == NetworkManager.ServerClientId && identity.CanMoveAndAct;
        }

        public bool TrySpawnEnemy(EnemyDefinition definition, Vector3 position, out string error)
        {
            error = null;
            if (!CanManageEnemies) { error = "Only the host DM can add enemies."; return false; }
            if (definition == null) { error = "Enter enemy stats first."; return false; }
            if (!definition.TryValidate(out error)) return false;
            if (!IsFinite(position)) { error = "Choose a valid position."; return false; }
            _encounterModeManager?.EnsureGridGenerated();
            var occupied = new List<Vector3>();
            foreach (var registered in ActorRegistry.Actors)
                if (registered.Transform != null) occupied.Add(registered.Transform.position);
            if (!EncounterSpawnPlacement.TryFind(_encounterModeManager?.GridGenerator, position, occupied, out position))
            { error = "No free walkable grid cell is available."; return false; }

            var prefab = NetworkManager.GetComponent<NetworkPlayerSpawner>()?.RegisteredActorPrefab;
            if (prefab == null || prefab.GetComponent<NetworkObject>() == null
                || prefab.GetComponent<PlayerActor>() == null || prefab.GetComponent<NetworkCharacterIdentity>() == null)
            { error = "The session actor prefab is unavailable."; return false; }

            var instance = Instantiate(prefab, position, Quaternion.identity);
            var actor = instance.GetComponent<PlayerActor>();
            actor.SetDataService(new InMemoryPlayerDataService(definition.CreateSheet()));
            instance.GetComponent<NetworkEncounterParticipant>()?.ConfigureEnemySpeed(definition.SpeedFeet);
            var networkObject = instance.GetComponent<NetworkObject>();
            networkObject.SpawnWithOwnership(NetworkManager.ServerClientId);
            _enemies.Add(actor.ActorId, new EnemySnapshot
            {
                Object = networkObject, InitialSheet = definition.CreateSheet(),
                Position = instance.transform.position, Rotation = instance.transform.rotation
            });
            ActorRegistry.NotifyActorUpdated(actor);
            return true;
        }

        public bool TryRemoveEnemy(ulong actorId, out string error)
        {
            error = null;
            if (!CanManageEnemies) { error = "Only the host DM can remove enemies."; return false; }
            var actor = ActorRegistry.GetById(actorId);
            var identity = actor?.Transform?.GetComponent<NetworkCharacterIdentity>();
            if (identity == null || !identity.IsSpawned || identity.NetworkObject.IsPlayerObject
                || identity.OwnerClientId != NetworkManager.ServerClientId)
            { error = "Select a DM-owned enemy to remove."; return false; }
            identity.NetworkObject.Despawn(true);
            return true;
        }

        public bool TryResetEncounter(out string error)
        {
            error = null;
            if (!CanManageEnemies) { error = "Only the host DM can reset the encounter."; return false; }
            _isEncounterActive.Value = false;
            _turnOrderService.Clear();
            _currentTurnActorId.Value = NoTurnActor;
            // Reset authored enemies only. Player HP/resources remain available for DM adjudication.
            foreach (var saved in _enemies.Values)
            {
                if (saved.Object == null || !saved.Object.IsSpawned) continue;
                saved.Object.GetComponent<PlayerController>()?.CancelEncounterGridMovement();
                saved.Object.GetComponent<NetworkCharacterIdentity>()?.ResetEnemySheetServer(saved.InitialSheet);
                var netTransform = saved.Object.GetComponent<NetworkTransform>();
                if (netTransform != null)
                    netTransform.Teleport(saved.Position, saved.Rotation, saved.Object.transform.localScale);
                else saved.Object.transform.SetPositionAndRotation(saved.Position, saved.Rotation);
            }
            ResetAllBudgets();
            return true;
        }

        private void ResetAllBudgets()
        {
            _deathSaveDue.Value = NoTurnActor;
            foreach (var actor in ActorRegistry.Actors)
            {
                actor.Transform?.GetComponent<PlayerController>()?.CancelEncounterGridMovement();
                ResetBudgetsForTurnActor(actor.ActorId);
            }
        }

        private static bool IsFinite(Vector3 value) =>
            !float.IsNaN(value.x) && !float.IsInfinity(value.x)
            && !float.IsNaN(value.y) && !float.IsInfinity(value.y)
            && !float.IsNaN(value.z) && !float.IsInfinity(value.z);
    }
}
