using System.Collections.Generic;
using GameCore.EncounterMode.Grid;
using UnityEngine;

namespace GameCore.EncounterMode.Services
{
    public static class EncounterSpawnPlacement
    {
        public static bool TryFind(IGridGenerator grid, Vector3 requested, IEnumerable<Vector3> occupied, out Vector3 position)
        {
            position = default;
            if (grid?.Grid == null || !(grid.CellSize > 0)) return false;
            float best = float.PositiveInfinity;
            float clearanceSquared = grid.CellSize * grid.CellSize * 0.25f;
            foreach (var cell in grid.Grid)
            {
                if (cell == null || !cell.IsWalkable) continue;
                bool blocked = false;
                foreach (var other in occupied)
                {
                    var offset = other - cell.WorldPosition;
                    if (offset.x * offset.x + offset.z * offset.z < clearanceSquared)
                    { blocked = true; break; }
                }
                if (blocked) continue;
                float distance = (requested - cell.WorldPosition).sqrMagnitude;
                if (distance >= best) continue;
                best = distance;
                position = cell.WorldPosition;
            }
            return !float.IsInfinity(best);
        }
    }
}
