using System;
using GameCore.Actors;
using GameCore.Combat.Models;

namespace GameCore.Combat
{
    /// <summary>Network boundary: submit intent and present only the host's eventual result.</summary>
    public interface ICombatAttackClient
    {
        bool IsNetworkCombatActive { get; }
        bool IsAttackPending { get; }
        bool IsActionAvailable { get; }
        void RequestAttack(string attackId, IActor target, Action<CombatActionResult> completed);
    }
}
