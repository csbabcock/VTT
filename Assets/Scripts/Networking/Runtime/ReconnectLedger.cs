using System;
using System.Collections.Generic;
using GameCore.PlayerData;
using UnityEngine;

namespace GameCore.Networking
{
    // One ledger per running host. A null snapshot means the seat is occupied.
    public sealed class ReconnectLedger
    {
        private readonly Dictionary<Guid, CharacterCombatState?> _seats = new();

        private readonly Dictionary<Guid, Vector3> _encounterPositions = new();

        public bool TryJoin(Guid key, out CharacterCombatState? previous) =>
            TryJoin(key, out previous, out _);

        public bool TryJoin(Guid key, out CharacterCombatState? previous, out Vector3? position)
        {
            previous = null;
            position = null;
            if (key == Guid.Empty || (_seats.TryGetValue(key, out previous) && !previous.HasValue))
                return false;

            if (_encounterPositions.Remove(key, out var savedPosition))
                position = savedPosition;
            _seats[key] = null;
            return true;
        }

        public void Leave(Guid key, CharacterCombatState state, Vector3? position = null)
        {
            if (!_seats.TryGetValue(key, out var saved) || saved.HasValue) return;
            _seats[key] = state;
            if (position.HasValue) _encounterPositions[key] = position.Value;
        }

        public void ClearEncounterPositions() => _encounterPositions.Clear();

        public void Clear()
        {
            _seats.Clear();
            ClearEncounterPositions();
        }
    }
}
