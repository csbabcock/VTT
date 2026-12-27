using System.Collections.Generic;
using GameCore.Actors;
using GameCore.Interaction.ScreenPick;
using UnityEngine;

namespace GameCore.Combat.Targeting
{
    /// <summary>
    /// Resolves combat targets by picking the actor whose renderers are under the cursor.
    /// </summary>
    public sealed class RendererScreenActorTargetResolver : IActorTargetResolver
    {
        private readonly ScreenSpacePickSettings _settings;
        private readonly IPickableRendererFilter _rendererFilter;

        public RendererScreenActorTargetResolver()
            : this(ScreenSpacePickSettings.Default, PickableRendererFilters.ExcludeCombatOverlays)
        {
        }

        public RendererScreenActorTargetResolver(
            ScreenSpacePickSettings settings,
            IPickableRendererFilter rendererFilter)
        {
            _settings = settings;
            _rendererFilter = rendererFilter ?? PickableRendererFilters.ExcludeCombatOverlays;
        }

        public bool TryResolveTarget(
            Camera camera,
            Vector2 screenPosition,
            IReadOnlyList<IActor> candidates,
            IActor excludeActor,
            out IActor target)
        {
            target = ScreenTargetPicker.Closest(camera, screenPosition, candidates, actor => actor.Transform,
                _settings, _rendererFilter, excludeActor);
            return target != null;
        }
    }
}
