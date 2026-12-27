using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameCore.Interaction.ScreenPick
{
    public static class ScreenTargetPicker
    {
        public static T Closest<T>(Camera camera, Vector2 point, IReadOnlyList<T> candidates,
            Func<T, Transform> root, ScreenSpacePickSettings settings, IPickableRendererFilter filter,
            T exclude = null) where T : class
        {
            if (camera == null || candidates == null) return null;
            T best = null;
            float distance = float.MaxValue;
            for (int i = 0; i < candidates.Count; i++)
            {
                var candidate = candidates[i];
                if (candidate == null || ReferenceEquals(candidate, exclude)) continue;
                if (!RendererScreenPickQuery.TryPickClosest(camera, point, root(candidate),
                        settings, filter, out float hit) || hit >= distance) continue;
                best = candidate;
                distance = hit;
            }
            return best;
        }
    }
}
