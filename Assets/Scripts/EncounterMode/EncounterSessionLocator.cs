namespace GameCore.EncounterMode
{
    /// <summary>
    /// Static access to the active <see cref="IEncounterSessionAuthority"/> and the scene's
    /// <see cref="EncounterModeManager"/> (for server-side grid validation).
    /// </summary>
    public static class EncounterSessionLocator
    {
        public static IEncounterSessionAuthority Authority { get; set; }
        public static EncounterModeManager Manager { get; set; }

        // Offline scenes can toggle encounter mode without a spawned session.
        public static bool IsEncounterActive()
        {
            if (Authority != null) return Authority.IsEncounterActive;
            var manager = Manager != null ? Manager : UnityEngine.Object.FindAnyObjectByType<EncounterModeManager>();
            return manager != null && manager.IsEncounterModeActive;
        }

        /// <summary>Clears both references. Call on session teardown to avoid stale statics.</summary>
        public static void Clear()
        {
            Authority = null;
            Manager = null;
        }
    }
}
