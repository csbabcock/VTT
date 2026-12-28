namespace GameCore.Networking
{
    /// <summary>
    /// Decides which connected clients receive a player avatar. The host/DM is a
    /// session manager and does not spawn into the world as a player character.
    /// </summary>
    public static class NetworkPlayerSpawnPolicy
    {
        // Prefer a free marker on rejoin. Full scenes retain their round-robin fallback.
        public static int NextMarker(int start, int count, System.Func<int, bool> occupied)
        {
            if (count <= 0) return -1;
            for (int i = 0; i < count; i++)
            {
                int candidate = (start + i) % count;
                if (!occupied(candidate)) return candidate;
            }
            return start % count;
        }

        /// <summary>
        /// Returns true when the given client should receive a spawned player object.
        /// The server client id (host/DM) is excluded.
        /// </summary>
        public static bool ShouldSpawnPlayerObject(ulong clientId, ulong serverClientId)
        {
            return clientId != serverClientId;
        }
    }
}
