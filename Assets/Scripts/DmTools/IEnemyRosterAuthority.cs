using UnityEngine;

namespace GameCore.DmTools
{
    /// <summary>Host DM encounter authoring, separate from player-owned character submission.</summary>
    public interface IEnemyRosterAuthority
    {
        bool CanManageEnemies { get; }
        bool TrySpawnEnemy(EnemyDefinition definition, Vector3 position, out string error);
        bool TryRemoveEnemy(ulong actorId, out string error);
        bool TryResetEncounter(out string error);
        bool CanControlEnemy(ulong actorId);
    }
}
