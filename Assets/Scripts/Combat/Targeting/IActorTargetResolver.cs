using System.Collections.Generic;
using GameCore.Actors;
using GameCore.Interaction;
using UnityEngine;

namespace GameCore.Combat.Targeting
{
    public static class ActorTargeting
    {
        public static void BeginActor(this TargetingSession session, IActor source,
            IActorTargetResolver resolver, System.Action<IActor> selected)
        {
            session.Begin<IActor>((camera, point) =>
                resolver.TryResolveTarget(camera, point, ActorRegistry.Actors, source, out var actor)
                    ? actor : null, actor => actor.Transform, selected);
        }
    }

    /// <summary>Resolves a screen-space click to a scene actor.</summary>
    public interface IActorTargetResolver
    {
        bool TryResolveTarget(
            Camera camera,
            Vector2 screenPosition,
            IReadOnlyList<IActor> candidates,
            IActor excludeActor,
            out IActor target);
    }
}
