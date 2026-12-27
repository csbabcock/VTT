using System;
using System.Collections.Generic;
using GameCore.PlayerData;

namespace GameCore.Networking
{
    // One ledger per running host. A null snapshot means the seat is occupied.
    public sealed class ReconnectLedger
    {
        private readonly Dictionary<Guid, CharacterCombatState?> _seats = new();

        public bool TryJoin(Guid key, out CharacterCombatState? previous)
        {
            previous = null;
            if (key == Guid.Empty || (_seats.TryGetValue(key, out previous) && !previous.HasValue))
                return false;

            _seats[key] = null;
            return true;
        }

        public void Leave(Guid key, CharacterCombatState state)
        {
            if (_seats.TryGetValue(key, out var saved) && !saved.HasValue)
                _seats[key] = state;
        }

        public void Clear() => _seats.Clear();
    }
}
