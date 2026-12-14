namespace GameCore.DmTools
{
    /// <summary>Local-only DM spectate state exposed to UI and camera controllers.</summary>
    public static class DmPlayerSpectateLocator
    {
        public static bool IsSpectating { get; private set; }

        public static ulong SpectatedActorId { get; private set; } = 0;

        public static void SetSpectating(ulong actorId)
        {
            IsSpectating = actorId != 0;
            SpectatedActorId = actorId;
        }

        public static void Clear()
        {
            IsSpectating = false;
            SpectatedActorId = 0;
        }
    }
}
