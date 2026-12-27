using System;
using System.Collections.Generic;
using UnityEngine;

namespace GameCore.Interaction
{
    // Implementations own their network request and convey the authoritative result.
    public interface IWorldInteraction
    {
        Transform Root { get; }
        string Prompt { get; }
        bool Available { get; }
        void RequestUse(Action<string> completed);
    }

    public static class WorldInteractions
    {
        private static readonly List<IWorldInteraction> Targets = new();
        public static IReadOnlyList<IWorldInteraction> Active => Targets;
        public static void Register(IWorldInteraction target)
        {
            if (!Targets.Contains(target)) Targets.Add(target);
        }
        public static void Unregister(IWorldInteraction target) => Targets.Remove(target);
    }
}
