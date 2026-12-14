using System;
using System.Threading;

namespace GameCore.Actors
{
    /// <summary>Session actor IDs. Zero means unresolved; local IDs never overlap network IDs.</summary>
    public static class ActorIdentity
    {
        public const ulong None = 0;
        private const ulong LocalNamespace = 1UL << 63;
        private static long _nextLocalId;

        public static ulong CreateLocal() => LocalNamespace | (ulong)Interlocked.Increment(ref _nextLocalId);

        public static ulong FromNetworkObject(ulong networkObjectId)
        {
            if (networkObjectId >= LocalNamespace - 1)
                throw new ArgumentOutOfRangeException(nameof(networkObjectId));
            return networkObjectId + 1;
        }
    }
}
